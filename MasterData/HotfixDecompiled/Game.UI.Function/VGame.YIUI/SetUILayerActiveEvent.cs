namespace VGame.YIUI
{
	[Event(SceneType.Client)]
	public class SetUILayerActiveEvent : AEvent<Evt_SetUILayerActive>
	{
		protected override void Run(Scene scene, Evt_SetUILayerActive a)
		{
			((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).SetLayerActive((EPanelLayer)(a.layer), ((a.value ? ((byte)1) : ((byte)0))) != 0);
		}
	}
}
