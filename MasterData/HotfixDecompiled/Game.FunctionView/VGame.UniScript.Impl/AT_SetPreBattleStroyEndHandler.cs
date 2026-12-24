namespace VGame.UniScript.Impl
{
	public class AT_SetPreBattleStroyEndHandler : ASimpleTaskHandler<AT_SetPreBattleStroyEnd>
	{
		protected override void OnExecute(AT_SetPreBattleStroyEnd task)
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
					Evt_SetPreBattleUIHasStory evt_SetPreBattleUIHasStory = new Evt_SetPreBattleUIHasStory
					{
						bHasStory = ((byte)(0) != 0)
					};
					TraceRt.ViewEnter((269929410));
					((ET.EventSystem)(eventSystem)).Publish((Scene)(scene), (evt_SetPreBattleUIHasStory));
					TraceRt.ViewExit();
					return;
				}
				}
				num = 1;
			}
		}
	}
}
