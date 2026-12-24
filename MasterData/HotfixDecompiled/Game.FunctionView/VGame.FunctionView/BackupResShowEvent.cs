namespace VGame.FunctionView
{
	[Event(SceneType.Current)]
	public class BackupResShowEvent : AEvent<Evt_SetGoShowState_View>
	{
		protected override void Run(Scene scene, Evt_SetGoShowState_View argv)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (!argv.bShow)
					{
						return;
					}
					break;
				case 0:
					BattleBackupResComponentSystem.OnWantShow((Scene)(scene), (argv.OwnerId));
					return;
				}
				num = 0;
			}
		}
	}
}
