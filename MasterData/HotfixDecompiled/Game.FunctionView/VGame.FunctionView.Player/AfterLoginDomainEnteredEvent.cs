namespace VGame.FunctionView.Player
{
	[Event(SceneType.Client)]
	public class AfterLoginDomainEnteredEvent : AEvent<Evt_AfterLoginDomainEntered>
	{
		protected override void Run(Scene scene, Evt_AfterLoginDomainEntered evt)
		{
			if (Index.Define.GMEnable)
			{
				switch (0)
				{
				}
				ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
				Evt_ShowUIPanel evt_ShowUIPanel = new Evt_ShowUIPanel
				{
					PanelName = "GMEntryPanel"
				};
				TraceRt.ViewEnter((10970984));
				((ET.EventSystem)(eventSystem)).Publish((Scene)(scene), (evt_ShowUIPanel));
				TraceRt.ViewExit();
			}
		}
	}
}
