namespace VGame.UniScript.Impl
{
	public class AT_DelaySwitchCameraTemplateHandler : ASimpleTaskHandler<AT_DelaySwitchCameraTemplate>
	{
		protected override void OnExecute(AT_DelaySwitchCameraTemplate task)
		{
			int num = 5;
			CameraArgvChangeConf cameraArgvChangeConf = default;
			Scene scene = default;
			CameraComponent cameraComponent = default;
			object obj = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 3:
					obj2 = null;
					goto IL_00df;
				case 6:
					cameraArgvChangeConf = new CameraArgvChangeConf(task);
					if (task.CameraPosType != ECameraTargetType.common)
					{
						num = 0;
						continue;
					}
					goto IL_0084;
				case 0:
					cameraArgvChangeConf.bChangeMinLen = (byte)(0) != 0;
					cameraArgvChangeConf.bChangeMinAngle = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					goto IL_0084;
				case 4:
					obj2 = ((Entity)(scene)).GetComponent<CameraComponent>();
					goto IL_00df;
				case 2:
					cameraComponent = (CameraComponent)obj;
					if (cameraComponent == null)
					{
						return;
					}
					num = 6;
					continue;
				case 1:
					{
						((CameraComponent)(cameraComponent)).DelaySwitchCamera((task.delayframe), (ECameraTemplateType)((int)task.Type), (BattleViewActor.UnitIdOf((IUniAgent)(((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(task)).agent))), (ECameraTargetType)((int)task.CameraPosType), ((task.bLockPriority ? ((byte)1) : ((byte)0))) != 0, (task.priority), (cameraArgvChangeConf));
						return;
					}
					IL_00df:
					obj = obj2;
					num = 2;
					continue;
					IL_0084:
					num = 1;
					continue;
				}
				Scene scene2 = BattleViewActor.Scene;
				if (scene2 == null)
				{
					scene = scene2;
					num = 3;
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
