namespace VGame.FunctionView
{
	[Event(SceneType.Client)]
	public class LogicLateFixedUpdateEvent : AEvent<Evt_LateFixedUpdate>
	{
		protected override void Run(Scene scene, Evt_LateFixedUpdate evt)
		{
			int num = 0;
			CameraComponent cameraComponent = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return;
				case 2:
					((CameraComponent)(cameraComponent)).LateEnterFrame();
					return;
				}
				CameraComponent cameraComponent2 = ((Entity)(((Scene)(scene)).CurrentScene())).GetComponent<CameraComponent>();
				if (cameraComponent2 == null)
				{
					cameraComponent = cameraComponent2;
					num = 1;
				}
				else
				{
					cameraComponent = cameraComponent2;
					num = 2;
				}
			}
		}
	}
}
