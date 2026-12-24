namespace VGame.UniScript.Impl
{
	public class AT_SetPreBattleUIStateHandler : ASimpleTaskHandler<AT_SetPreBattleUIState>
	{
		protected override void OnExecute(AT_SetPreBattleUIState task)
		{
			int num = 0;
			Scene scene2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					scene2 = BattleViewActor.Scene;
					if (scene2 == null)
					{
						return;
					}
					break;
				case 1:
				{
					ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
					Scene scene = scene2;
					Evt_PreBattleUIStateChange evt_PreBattleUIStateChange = new Evt_PreBattleUIStateChange
					{
						state = task.state
					};
					TraceRt.ViewEnter((ExprUtility.Add((761535765), (-453111571))));
					((ET.EventSystem)(eventSystem)).Publish((Scene)(scene), (evt_PreBattleUIStateChange));
					TraceRt.ViewExit();
					return;
				}
				}
				num = 1;
			}
		}
	}
}
