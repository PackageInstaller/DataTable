namespace VGame.YIUI.BattleAgainstOpening
{
	[Event(SceneType.Client)]
	public class BattleAgainstOpeningCloseEvent : AEvent<Evt_CloseBattleAgainstOpening>
	{
		protected override void Run(Scene scene, Evt_CloseBattleAgainstOpening evt)
		{
			int num = 2;
			BattleAgainstOpeningPanel battleAgainstOpeningPanel = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return;
				case 1:
					((BattleAgainstOpeningPanel)(battleAgainstOpeningPanel)).CloseImmediately();
					return;
				}
				BattleAgainstOpeningPanel battleAgainstOpeningPanel2 = ((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).GetPanel<BattleAgainstOpeningPanel>();
				if (battleAgainstOpeningPanel2 == null)
				{
					battleAgainstOpeningPanel = battleAgainstOpeningPanel2;
					num = 0;
				}
				else
				{
					battleAgainstOpeningPanel = battleAgainstOpeningPanel2;
					num = 1;
				}
			}
		}
	}
}
