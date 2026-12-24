namespace VGame.FunctionView.Player
{
	[Event(SceneType.Client)]
	public class LoginCompletePerformanceEvent : AEvent<Evt_LoginData>
	{
		protected override void Run(Scene scene, Evt_LoginData args)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (args.result != LoginResult.Success)
					{
						return;
					}
					break;
				case 0:
					PerformanceManager.SetCustomSettingApplicationDeferred((PerformanceType)(7), (((byte)(0))) != 0);
					return;
				}
				num = 0;
			}
		}
	}
}
