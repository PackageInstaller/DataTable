namespace VGame.UniScript.Impl
{
	public class AT_SwitchCamerInSequenceHandler : ASimpleTaskHandler<AT_SwitchCamerInSequence>
	{
		protected override void OnExecute(AT_SwitchCamerInSequence task)
		{
			CameraComponent cameraComponent = default;
			Scene scene = default;
						goto __obf_state_36_default;
			__obf_state_36_1:
				cameraComponent = ((Entity)(scene)).GetComponent<CameraComponent>();
				if (cameraComponent == null)
				{
					return;
				}
				goto __obf_state_36_2;
			__obf_state_36_default:
				scene = BattleViewActor.Scene;
				if (scene == null)
				{
					return;
				}
				goto __obf_state_36_1;
			__obf_state_36_2:
				if (task.bRand)
				{
					goto __obf_state_36_0;
				}
				goto IL_005e;
			__obf_state_36_0:
				((CameraComponent)(cameraComponent)).SetCameraSequence((task.id));
				goto IL_005e;
			__obf_state_36_3:
				{
					((CameraComponent)(cameraComponent)).SwitchCameraInSequence((task.id), (task.idx), (BattleViewActor.UnitIdOf((IUniAgent)(((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(task)).agent))), ((task.bLockPriority ? ((byte)1) : ((byte)0))) != 0, (task.priority));
					return;
				}
			IL_005e:
				goto __obf_state_36_3;


		}
	}
}
