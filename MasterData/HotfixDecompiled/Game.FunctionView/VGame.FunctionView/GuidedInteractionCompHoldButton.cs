namespace VGame.FunctionView
{
	public class GuidedInteractionCompHoldButton : GuidedInteractionCompBase, IPointerDownHandler, IEventSystemHandler, IPointerUpHandler, IPointerExitHandler
	{
		private static readonly int HoldingBoolean = Animator.StringToHash((string)("Holding"));

		private const float Show1TransitionTime = 0.14583334f;

		private static readonly int Show1StateHash = Animator.StringToHash((string)("Show1"));

		private static readonly int Show2StateHash = Animator.StringToHash((string)("Show2"));

		private static readonly int LoopStateHash = Animator.StringToHash((string)("Loop"));

		[UnityEngine.Min(0.1f)]
		public float longPressThreshold = -1530698754;

		[UnityEngine.Min(0.1f)]
		public float holdThreshold = -1492999995;

		private bool isPressing;

		private bool isHolding;

		private bool hasTriggered;

		private int pressingPointerId = -2147483648;

		private float pressStartTime;

		public void OnPointerDown(PointerEventData eventData)
		{
						goto __obf_state_225_default;
			__obf_state_225_1:
				if (!hasTriggered)
				{
					goto __obf_state_225_0;
				}
				return;
			__obf_state_225_0:
				if (((PointerEventData)(eventData)).button == PointerEventData.InputButton.Left)
				{
					goto __obf_state_225_5;
				}
				return;
			__obf_state_225_5:
				if (!(UnityEngine.Object)(Animator) == (UnityEngine.Object)(null))
				{
					goto __obf_state_225_4;
				}
				return;
			__obf_state_225_2:
				if (isPressing)
				{
					return;
				}
				goto __obf_state_225_1;
			__obf_state_225_default:
				if (((Behaviour)(this)).isActiveAndEnabled)
				{
					goto __obf_state_225_2;
				}
				return;
			__obf_state_225_4:
				if (!((Behaviour)(Animator)).isActiveAndEnabled)
				{
					return;
				}
				goto __obf_state_225_3;
			__obf_state_225_3:
				isPressing = (byte)(1) != 0;
				pressingPointerId = ((PointerEventData)(eventData)).pointerId;
				pressStartTime = Time.time;
				return;


		}

		public void OnPointerUp(PointerEventData eventData)
		{
						goto __obf_state_226_default;
			__obf_state_226_2:
				if (((PointerEventData)(eventData)).pointerId == pressingPointerId)
				{
					goto __obf_state_226_1;
				}
				return;
			__obf_state_226_default:
				if (((PointerEventData)(eventData)).button != PointerEventData.InputButton.Left)
				{
					return;
				}
				goto __obf_state_226_2;
			__obf_state_226_1:
				((GuidedInteractionCompHoldButton)(this)).UpdatePress((((byte)(1))) != 0);
				return;


		}

		public void OnPointerExit(PointerEventData eventData)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (((PointerEventData)(eventData)).pointerId != pressingPointerId)
					{
						return;
					}
					break;
				case 1:
					((GuidedInteractionCompHoldButton)(this)).CancelPress();
					return;
				}
				num = 1;
			}
		}

		private void LateUpdate()
		{
			((GuidedInteractionCompHoldButton)(this)).UpdatePress((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
		}

		private void UpdatePress(bool released)
		{
			float num4 = default;
			float num3 = default;
			float num2 = default;
						goto __obf_state_227_default;
			__obf_state_227_7:
				isHolding = (byte)(1) != 0;
				((Animator)(Animator)).SetBool((HoldingBoolean), (((byte)(1))) != 0);
				((Animator)(Animator)).speed = (-1173702439 / ExprUtility.Subtract((num4), (num3)));
				((Animator)(Animator)).Play((Show1StateHash), (0), (1913848805));
				goto IL_0153;
			__obf_state_227_9:
				((GuidedInteractionCompHoldButton)(this)).CancelPress();
				return;
			__obf_state_227_6:
				if (!((Behaviour)(Animator)).isActiveAndEnabled)
				{
					goto IL_0108;
				}
				goto __obf_state_227_2;
			__obf_state_227_11:
				if (num2 < num3)
				{
					return;
				}
				goto __obf_state_227_0;
			__obf_state_227_8:
				if (num2 < num4)
				{
					goto __obf_state_227_9;
				}
				goto IL_011e;
			__obf_state_227_5:
				((GuidedInteractionCompHoldButton)(this)).CancelPress();
				return;
			__obf_state_227_10:
				if (!(UnityEngine.Object)(Animator) == (UnityEngine.Object)(null))
				{
					goto __obf_state_227_6;
				}
				goto IL_0108;
			__obf_state_227_default:
				if (isPressing)
				{
					goto __obf_state_227_10;
				}
				return;
			__obf_state_227_2:
				num2 = Time.time - pressStartTime;
				num3 = Mathf.Max((1657413863), (longPressThreshold));
				num4 = Mathf.Max((num3 + 755033775), (holdThreshold));
				if (released)
				{
					goto __obf_state_227_8;
				}
				goto IL_011e;
			__obf_state_227_4:
				if (!(num2 < num4))
				{
					goto __obf_state_227_3;
				}
				return;
			__obf_state_227_0:
				if (!isHolding)
				{
					goto __obf_state_227_7;
				}
				goto IL_0153;
			__obf_state_227_3:
				{
					isPressing = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					isHolding = (byte)(0) != 0;
					hasTriggered = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					pressingPointerId = -2147483648;
					pressStartTime = 1913848805;
					((Animator)(Animator)).SetBool((HoldingBoolean), (((byte)(0))) != 0);
					((Animator)(Animator)).speed = (1908845755);
					((Animator)(Animator)).Play((Show2StateHash), (0), (1913848805));
					((GuidedInteractionCompBase)(this)).OnInteraction();
					return;
				}
			IL_0108:
				goto __obf_state_227_5;
			IL_0153:
				goto __obf_state_227_4;
			IL_011e:
				goto __obf_state_227_11;


		}

		private void CancelPress()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 3:
					((Animator)(Animator)).Play((LoopStateHash), (0), (1913848805));
					((Animator)(Animator)).Update((1913848805));
					return;
				case 2:
					((Animator)(Animator)).SetBool((HoldingBoolean), (((byte)(0))) != 0);
					((Animator)(Animator)).speed = (1908845755);
					if (((Behaviour)(Animator)).isActiveAndEnabled)
					{
						num = 3;
						continue;
					}
					return;
				case 0:
					isHolding = (byte)(0) != 0;
					if ((UnityEngine.Object)(Animator) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 2;
					continue;
				}
				isPressing = (byte)(0) != 0;
				pressingPointerId = -2147483648;
				pressStartTime = 1913848805;
				if (isHolding)
				{
					num = 0;
					continue;
				}
				return;
			}
		}

		private void OnDisable()
		{
			((GuidedInteractionCompHoldButton)(this)).CancelPress();
			hasTriggered = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
		}

		private void OnApplicationFocus(bool hasFocus)
		{
			if (!hasFocus)
			{
				switch (0)
				{
				}
				((GuidedInteractionCompHoldButton)(this)).CancelPress();
			}
		}

		private void OnApplicationPause(bool pauseStatus)
		{
			if (pauseStatus)
			{
				switch (0)
				{
				}
				((GuidedInteractionCompHoldButton)(this)).CancelPress();
			}
		}
	}
}
