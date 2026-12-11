#if UNITY_EDITOR_WIN
/***
 * Author HNB-RaBear - 2026
 ***/

using System.ComponentModel;
using System.Diagnostics;
using UnityEditor;
using UnityEngine;
using Debug = UnityEngine.Debug;

namespace RCore.Editor.Tool
{
	/// <summary>
	/// Blocks outbound network for this Unity.exe only (Windows Firewall rule), so offline flows can be
	/// tested in Play mode while the rest of the PC stays online. Loopback is not affected.
	/// Game code checks <see cref="EditorOffline.IsOn"/> to skip SDKs that break on blocked connections (Firebase).
	/// </summary>
	[InitializeOnLoad]
	public static class EditorOfflineMode
	{
		private const string MENU_ROOT = "RCore/Tools/Offline Mode/";
		private const string RULE_NAME = "Unity Offline Test";

		static EditorOfflineMode()
		{
			if (EditorOffline.IsOn)
				Debug.LogWarning($"[OfflineMode] Unity.exe network is blocked ({MENU_ROOT}Off to restore).");
		}

		[MenuItem(MENU_ROOT + "On", priority = 140)]
		internal static void TurnOn()
		{
			string exe = EditorApplication.applicationPath.Replace('/', '\\');
			int code = RunNetsh($"advfirewall firewall add rule name=\"{RULE_NAME}\" dir=out action=block program=\"{exe}\" enable=yes");
			if (code == 0)
			{
				EditorPrefs.SetBool(EditorOffline.PREF_KEY, true);
				Debug.LogWarning("[OfflineMode] On. If you pressed Play earlier in this Editor session, restart Unity first: SDK listeners from that session (e.g. Firebase) survive and can crash the Editor on the next Play.");
			}
			else if (code > 0)
				Debug.LogError($"[OfflineMode] netsh add rule failed, exit code {code}.");
		}

		[MenuItem(MENU_ROOT + "Off", priority = 141)]
		internal static void TurnOff()
		{
			int code = RunNetsh($"advfirewall firewall delete rule name=\"{RULE_NAME}\"");
			// Exit code 1 = no such rule: already off.
			if (code == 0 || code == 1)
			{
				EditorPrefs.DeleteKey(EditorOffline.PREF_KEY);
				Debug.Log("[OfflineMode] Off. Unity.exe network restored.");
			}
			else if (code > 0)
				Debug.LogError($"[OfflineMode] netsh delete rule failed, exit code {code}.");
		}

		/// <summary>Runs netsh elevated (one UAC prompt). Returns its exit code, or -1 if the prompt was cancelled.</summary>
		private static int RunNetsh(string args)
		{
			var info = new ProcessStartInfo("netsh", args)
			{
				Verb = "runas",
				UseShellExecute = true,
				WindowStyle = ProcessWindowStyle.Hidden,
			};
			try
			{
				using var process = Process.Start(info);
				process.WaitForExit();
				return process.ExitCode;
			}
			catch (Win32Exception e) when (e.NativeErrorCode == 1223)
			{
				Debug.Log("[OfflineMode] Cancelled at the admin prompt. Nothing changed.");
				return -1;
			}
		}
	}

	/// <summary>RCore Tools Hub card for <see cref="EditorOfflineMode"/>.</summary>
	public class HubOfflineModeTool : RCoreHubTool
	{
		public override string Name => "Offline Mode";
		public override string Category => "Debug";
		public override string Description => "Block this Unity.exe in Windows Firewall to test offline flows in Play mode. One admin prompt per toggle.";
		public override bool IsQuickAction => true;

		public override void DrawCard()
		{
			bool on = EditorOffline.IsOn;
			EditorGUILayout.HelpBox(on ? "ON: Unity.exe network is blocked." : "OFF: network is normal.", on ? MessageType.Warning : MessageType.Info);
			if (GUILayout.Button(on ? "Turn Off" : "Turn On", GUILayout.Height(30)))
			{
				if (on) EditorOfflineMode.TurnOff();
				else EditorOfflineMode.TurnOn();
			}
		}
	}
}
#endif
