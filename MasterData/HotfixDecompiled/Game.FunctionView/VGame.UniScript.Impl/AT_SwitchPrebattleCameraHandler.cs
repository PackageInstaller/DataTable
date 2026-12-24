namespace VGame.UniScript.Impl
{
	public class AT_SwitchPrebattleCameraHandler : ASimpleTaskHandler<AT_SwitchPrebattleCamera>
	{
		protected override void OnExecute(AT_SwitchPrebattleCamera task)
		{
			CameraComponent cameraComponent = default;
			Scene scene = default;
						goto __obf_state_37_default;
			__obf_state_37_1:
				cameraComponent = ((Entity)(scene)).GetComponent<CameraComponent>();
				if (cameraComponent != null)
				{
					goto __obf_state_37_2;
				}
				return;
			__obf_state_37_default:
				scene = BattleViewActor.Scene;
				if (scene != null)
				{
					goto __obf_state_37_1;
				}
				return;
			__obf_state_37_2:
				((CameraComponent)(cameraComponent)).SwitchPrebattleCamera();
				return;


		}
	}
}
