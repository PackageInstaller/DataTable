namespace VGame.UniScript.Impl
{
	public class AT_SwitchCameraTemplateHandler : ASimpleTaskHandler<AT_SwitchCameraTemplate>
	{
		protected override void OnExecute(AT_SwitchCameraTemplate task)
		{
			CameraArgvChangeConf cameraArgvChangeConf = default;
			Scene scene = default;
			CameraComponent cameraComponent = default;
						goto __obf_state_35_default;
			__obf_state_35_1:
				cameraArgvChangeConf = new CameraArgvChangeConf(task);
				if (task.CameraPosType != ECameraTargetType.common)
				{
					goto __obf_state_35_4;
				}
				goto IL_0037;
			__obf_state_35_default:
				scene = BattleViewActor.Scene;
				if (scene == null)
				{
					return;
				}
				goto __obf_state_35_2;
			__obf_state_35_4:
				cameraArgvChangeConf.bChangeMinLen = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				cameraArgvChangeConf.bChangeMinAngle = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				goto IL_0037;
			__obf_state_35_2:
				cameraComponent = ((Entity)(scene)).GetComponent<CameraComponent>();
				if (cameraComponent == null)
				{
					return;
				}
				goto __obf_state_35_1;
			__obf_state_35_0:
				{
					((CameraComponent)(cameraComponent)).SwitchCamera((ECameraTemplateType)((int)task.Type), (BattleViewActor.UnitIdOf((IUniAgent)(((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(task)).agent))), (ECameraTargetType)((int)task.CameraPosType), ((task.bLockPriority ? ((byte)1) : ((byte)0))) != 0, (task.priority), (((byte)(1))) != 0, (cameraArgvChangeConf), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (((byte)(0))) != 0);
					return;
				}
			IL_0037:
				goto __obf_state_35_0;


		}
	}
}
