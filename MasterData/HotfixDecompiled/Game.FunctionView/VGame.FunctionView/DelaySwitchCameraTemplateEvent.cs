namespace VGame.FunctionView
{
	[Event(SceneType.Current)]
	public class DelaySwitchCameraTemplateEvent : AEvent<Evt_DelaySwitchCameraTemplate>
	{
		protected override void Run(Scene scene, Evt_DelaySwitchCameraTemplate evt)
		{
			int num = 0;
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
				case 1:
				{
					CameraArgvChangeConf cameraArgvChangeConf = new CameraArgvChangeConf
					{
						bChangeBlend = ((byte)(1) != 0),
						blendStyle = (CinemachineBlendDefinition.Style)(1),
						blendTime = -1446002369
					};
					((CameraComponent)(cameraComponent)).DelaySwitchCamera((evt.delayframe), (ECameraTemplateType)((int)evt.templateType), (evt.UnitId), (ECameraTargetType)((int)evt.targetType), ((evt.bLockPriority ? ((byte)1) : ((byte)0))) != 0, (evt.priority), (cameraArgvChangeConf));
					return;
				}
				}
				num = 1;
			}
		}
	}
}
