namespace VGame.Mono
{
	public class WorldMono : MonoBehaviour
	{
		private void OpenTeamPresetEditorPanel()
		{
			((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync((string)("TeamPresetEditorPanel"), (EWindowOpenOption)(ExprUtility.Multiply((-1691519837), (0)))))).Coroutine();
		}
	}
}
