namespace VGame.Function
{
	[Event(SceneType.Client)]
	public class SaveTeamDataEvent : AEvent<Evt_SaveTeamDataEvent>
	{
		protected override void Run(Scene scene, Evt_SaveTeamDataEvent argv)
		{
			int num = 2;
			TeamPresetComponent teamPresetComponent = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					((ETTask<bool>)(((TeamPresetComponent)(teamPresetComponent)).SendSaveDataByPVPNetwork((TeamSaveData)(argv.data)))).Coroutine();
					return;
				case 0:
					((ETTask<bool>)(((TeamPresetComponent)(teamPresetComponent)).SendSaveDataByNetwork((TeamSaveData)(argv.data)))).Coroutine();
					return;
				case 1:
					((ETTask<bool>)(((TeamPresetComponent)(teamPresetComponent)).SendSaveDataByGloryMemoryNetwork((TeamSaveData)(argv.data)))).Coroutine();
					return;
				}
				teamPresetComponent = ((Entity)(scene)).GetComponent<TeamPresetComponent>();
				ESaveDataSource dataSource = argv.data.dataSource;
				switch (ExprUtility.Subtract(((int)dataSource), (2)))
				{
				case 2:
					num = 1;
					break;
				default:
					return;
				case 1:
					num = 3;
					break;
				case 0:
					num = 0;
					break;
				}
			}
		}
	}
}
