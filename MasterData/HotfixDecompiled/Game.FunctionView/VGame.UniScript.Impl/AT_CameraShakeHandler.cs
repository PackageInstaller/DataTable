namespace VGame.UniScript.Impl
{
	public class AT_CameraShakeHandler : ASimpleTaskHandler<AT_CameraShake>
	{
		protected override void OnExecute(AT_CameraShake task)
		{
			int num = 3;
			CameraComponent cameraComponent = default;
			object obj2 = default;
			Scene scene = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 0:
					obj = null;
					goto IL_006d;
				case 2:
					cameraComponent = (CameraComponent)obj2;
					if (cameraComponent != null)
					{
						num = 1;
						continue;
					}
					return;
				case 4:
					obj = ((Entity)(scene)).GetComponent<CameraComponent>();
					goto IL_006d;
				case 1:
					{
						Log.Info((string)(ZString.Concat((string)("StartShake AT_CameraShake "), (ASimpleTaskHandler<AT_CameraShake>.PresentationOwnerViewId), (string)(" "), (string)(task.duration.ToString()), (string)(" "), (task.dampDuration))));
						((CameraComponent)(cameraComponent)).StartShake((task.duration), (task.dampDuration), (task.amplitudePosX), (task.amplitudePosY), (task.amplitudePosZ), (task.amplitudeRoTX), (task.amplitudeRoTY), (task.amplitudeRoTZ), (NoiseSettings)(((AT_CameraShake)(task)).NoiseProfile));
						return;
					}
					IL_006d:
					obj2 = obj;
					num = 2;
					continue;
				}
				Scene scene2 = BattleViewActor.Scene;
				if (scene2 == null)
				{
					scene = scene2;
					num = 0;
				}
				else
				{
					scene = scene2;
					num = 4;
				}
			}
		}
	}
}
