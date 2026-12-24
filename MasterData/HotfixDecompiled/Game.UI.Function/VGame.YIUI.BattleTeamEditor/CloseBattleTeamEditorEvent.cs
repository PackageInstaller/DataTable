namespace VGame.YIUI.BattleTeamEditor
{
	[Event(SceneType.Client)]
	public class CloseBattleTeamEditorEvent : AEvent<Evt_CloseBattleTeamEditor>
	{
		protected override void Run(Scene scene, Evt_CloseBattleTeamEditor evt)
		{
			((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).ClosePanelAsync<BattleTeamEditorPanel>((((byte)(1))) != 0, (((byte)(0))) != 0, (EWindowCloseOption)(0)))).Coroutine();
		}
	}
}
