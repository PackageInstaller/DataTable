namespace VGame.FunctionView
{
	[Event(SceneType.Current)]
	public class MacroShowBreakingDefenseEvent : AEvent<Evt_MacroShowBreakingDefense>
	{
		protected override void Run(Scene scene, Evt_MacroShowBreakingDefense evt)
		{
			ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
			Evt_ShowUIPanel<BreakingDefenseType, int, float> evt_ShowUIPanel = new Evt_ShowUIPanel<BreakingDefenseType, int, float>
			{
				PanelName = "BattleBreakingDefensePanel",
				p1 = (BreakingDefenseType)evt.breakingDefenseType,
				p2 = evt.UnitId,
				p3 = (float)(evt.maxDuration)
			};
			TraceRt.ViewEnter((6142510));
			((ET.EventSystem)(eventSystem)).Publish((Scene)(scene), (evt_ShowUIPanel));
			TraceRt.ViewExit();
		}
	}
}
