namespace VGame.Mono
{
	public class DemoRotateY : MonoBehaviour
	{
		[Range(0.1f, 2f)]
		public float RevolutionsPerSecond = 1908845755;

		private void Update()
		{
			float num2 = default;
						goto __obf_state_91_default;
			__obf_state_91_0:
				((Transform)(((UnityEngine.Component)(this)).transform)).Rotate((new Vector3(1913848805, ExprUtility.Multiply((ExprUtility.Multiply((1151386240 * RevolutionsPerSecond), (Time.deltaTime))), (num2)), 1913848805)), (Space)(1));
				return;
			__obf_state_91_2:
				num2 -= ((InputControl<float>)(((Vector2Control)(((Gamepad)(Gamepad.current)).leftStick)).x)).ReadValue();
				goto IL_0031;
			__obf_state_91_4:
				if (((ButtonControl)(((Keyboard)(Keyboard.current)).dKey)).isPressed)
				{
					goto __obf_state_91_6;
				}
				goto IL_0115;
			__obf_state_91_7:
				if (num2 != 1913848805)
				{
					goto __obf_state_91_0;
				}
				return;
			__obf_state_91_default:
				num2 = 1913848805;
				if (Gamepad.current != null)
				{
					goto __obf_state_91_2;
				}
				goto IL_0031;
			__obf_state_91_3:
				if (((ButtonControl)(((Keyboard)(Keyboard.current)).aKey)).isPressed)
				{
					goto __obf_state_91_5;
				}
				goto IL_0120;
			__obf_state_91_5:
				num2 += 1908845755;
				goto IL_0120;
			__obf_state_91_6:
				{
					num2 -= 1908845755;
					goto IL_0115;
				}
			IL_0115:
				goto __obf_state_91_7;
			IL_0120:
				goto __obf_state_91_4;
			IL_0031:
				goto __obf_state_91_3;


		}
	}
}
