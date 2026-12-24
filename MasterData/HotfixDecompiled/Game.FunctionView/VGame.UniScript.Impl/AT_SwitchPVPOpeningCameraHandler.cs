namespace VGame.UniScript.Impl
{
	public class AT_SwitchPVPOpeningCameraHandler : ASimpleTaskHandler<AT_SwitchPVPOpeningCamera>
	{
		protected override void OnExecute(AT_SwitchPVPOpeningCamera task)
		{
			int num = 1;
			CameraComponent cameraComponent = default;
			Scene scene = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					cameraComponent = ((Entity)(scene)).GetComponent<CameraComponent>();
					if (cameraComponent == null)
					{
						return;
					}
					num = 0;
					break;
				case 0:
					num = ((!task.bEnable) ? 4 : 3);
					break;
				case 3:
					((CameraComponent)(cameraComponent)).SwitchToPvpOpeningMode();
					return;
				default:
					scene = BattleViewActor.Scene;
					if (scene != null)
					{
						num = 2;
						break;
					}
					return;
				case 4:
					((CameraComponent)(cameraComponent)).SwitchToDefaultMode();
					return;
				}
			}
		}
	}
}
