/***
 * Author HNB-RaBear - 2026
 ***/

namespace RCore
{
	/// <summary>
	/// State of the Editor Offline Mode (RCore/Tools/Offline Mode, Windows only), which blocks this Unity.exe
	/// in Windows Firewall. Game code reads <see cref="IsOn"/> to skip SDKs that cannot survive blocked
	/// connections in the Editor, e.g. the Firebase desktop SDK freezes or crashes the Editor.
	/// Always false in builds.
	/// </summary>
	public static class EditorOffline
	{
		public const string PREF_KEY = "RCore.EditorOfflineMode.On";

		public static bool IsOn
		{
			get
			{
#if UNITY_EDITOR
				return UnityEditor.EditorPrefs.GetBool(PREF_KEY);
#else
				return false;
#endif
			}
		}
	}
}
