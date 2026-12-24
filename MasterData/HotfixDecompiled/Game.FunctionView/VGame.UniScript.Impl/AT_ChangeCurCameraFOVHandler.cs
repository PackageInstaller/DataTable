namespace VGame.UniScript.Impl
{
	public class AT_ChangeCurCameraFOVHandler : ASimpleTaskHandler<AT_ChangeCurCameraFOV>
	{
		protected override void OnExecute(AT_ChangeCurCameraFOV task)
		{
			int num = 0;
			Scene scene = default;
			CameraComponent cameraComponent = default;
			object obj = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 2:
					obj2 = ((Entity)(scene)).GetComponent<CameraComponent>();
					goto IL_006d;
				case 1:
					obj2 = null;
					goto IL_006d;
				case 3:
					cameraComponent = (CameraComponent)obj;
					if (cameraComponent == null)
					{
						return;
					}
					num = 4;
					continue;
				case 4:
					{
						((CameraComponent)(cameraComponent)).SetChangeFOV((task.fovDelta), (task.frame));
						return;
					}
					IL_006d:
					obj = obj2;
					num = 3;
					continue;
				}
				Scene scene2 = BattleViewActor.Scene;
				if (scene2 == null)
				{
					scene = scene2;
					num = 1;
				}
				else
				{
					scene = scene2;
					num = 2;
				}
			}
		}
	}
}
