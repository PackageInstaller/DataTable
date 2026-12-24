namespace VGame.FunctionView
{
	[Event(SceneType.Current)]
	public class TryAutoSwitchNormalEvent : AEvent<Evt_TryAutoSwitchNormal>
	{
		protected override void Run(Scene scene, Evt_TryAutoSwitchNormal evt)
		{
			int num = 1;
			CameraComponent cameraComponent = default;
			while (true)
			{
				switch (num)
				{
				default:
					cameraComponent = ((Entity)(scene)).GetComponent<CameraComponent>();
					if (cameraComponent == null)
					{
						return;
					}
					break;
				case 0:
					((CameraComponent)(cameraComponent)).TrySwitchNormal((evt.UnitId), ((evt.bGoBack ? ((byte)1) : ((byte)0))) != 0, ((evt.bLockPriority ? ((byte)1) : ((byte)0))) != 0, (evt.priority));
					return;
				}
				num = 0;
			}
		}
	}
}
