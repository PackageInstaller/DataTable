namespace VGame.Battle.Function
{
	[Event(SceneType.Current)]
	public class PVPSyncErrorEvent : AEvent<Evt_PVPSyncError>
	{
		protected override void Run(Scene scene, Evt_PVPSyncError args)
		{
			int num = 1;
			LockStepComponent lockStepComponent = default;
			while (true)
			{
				switch (num)
				{
				default:
					lockStepComponent = ((Entity)(scene)).GetComponent<LockStepComponent>();
					if (lockStepComponent != null)
					{
						break;
					}
					return;
				case 0:
					((LockStepComponent)(lockStepComponent)).OnVKeyPVPSyncError((args.incident));
					return;
				}
				num = 0;
			}
		}
	}
}
