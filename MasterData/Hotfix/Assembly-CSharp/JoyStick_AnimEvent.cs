using UnityEngine;

public class JoyStick_AnimEvent : MonoBehaviour
{
	private static readonly string JOYSTICK_CHARGE_CONTINUOUS_ANIM = "UI_JoyStick_AccumulatorContinuous";

	public Animation anim;

	public void AnimEvent_ChargeContinuous()
	{
		anim.Play(JOYSTICK_CHARGE_CONTINUOUS_ANIM);
	}
}
