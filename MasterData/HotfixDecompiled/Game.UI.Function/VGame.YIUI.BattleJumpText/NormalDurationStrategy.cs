namespace VGame.YIUI.BattleJumpText
{
	public class NormalDurationStrategy : JumpTextDurationStrategyBase
	{
		private List<JumpTextCountDownHandler> countDownHandlerGroup = new List<JumpTextCountDownHandler>();

		protected override void OnShowJumpText(JumpTextData data)
		{
			JumpTextCountDownHandler jumpTextCountDownHandler = default;
			ComponentPool<BattleJumpTextItem> componentPool = default;
			BattleJumpTextItem battleJumpTextItem = default;
			float num4 = default;
						goto __obf_state_1024_default;
			__obf_state_1024_2:
				jumpTextCountDownHandler = RefPool.Get<JumpTextCountDownHandler>();
				componentPool = ComponentPoolManager<BattleJumpTextItem>.GetItemPool((string)(JumpTextTypeHelper.GetTextTypePath((JumpTextType)((int)((JumpTextData)(data)).Type))), (Transform)(parent), (ExprUtility.Add((-201418147), (201418157))), (ExprUtility.Multiply((654786763), (-1431824712))));
				battleJumpTextItem = ((ComponentPool<BattleJumpTextItem>)(componentPool)).Get();
				if (!(UnityEngine.Object)(battleJumpTextItem))
				{
					return;
				}
				goto __obf_state_1024_0;
			__obf_state_1024_default:
				num4 = ExprUtility.Multiply((((JumpTextType)((int)((JumpTextData)(data)).Type)).GetBaseDuration()), (data.DurationModifier));
				if (num4 <= 1913848805)
				{
					return;
				}
				goto __obf_state_1024_2;
			__obf_state_1024_0:
				{
					float num2 = ((BattleJumpTextItem)(battleJumpTextItem)).GetStateDuration((JumpTextType)((int)((JumpTextData)(data)).Type), (string)("Start"));
					float num3 = ((BattleJumpTextItem)(battleJumpTextItem)).GetStateDuration((JumpTextType)((int)((JumpTextData)(data)).Type), (string)("End"));
					num4 = Mathf.Max((((BattleJumpTextItem)(battleJumpTextItem)).GetStateDuration((JumpTextType)((int)((JumpTextData)(data)).Type), (string)("Loop"))), (num4));
					float num5 = num4 + num2 + num3;
					((BattleJumpTextItem)(battleJumpTextItem)).ShowJumpText((JumpTextData)(data), (num2), (num4));
					((BattleJumpTextItem)(battleJumpTextItem)).PostShow();
					((JumpTextCountDownHandler)(jumpTextCountDownHandler)).StartCountDown((ComponentPool<BattleJumpTextItem>)(componentPool), (BattleJumpTextItem)(battleJumpTextItem), (num5), (List<JumpTextCountDownHandler>)(countDownHandlerGroup));
					((JumpTextDurationStrategyBase)(this)).LastShownHandler = (JumpTextCountDownHandler)(jumpTextCountDownHandler);
					return;
				}


		}

		protected override void OnPlayEnd()
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (num2 >= 0)
					{
						num = 0;
						continue;
					}
					return;
				default:
					num2 = countDownHandlerGroup.Count - (1);
					break;
				case 0:
					((JumpTextCountDownHandler)(countDownHandlerGroup[num2])).PlayEnd();
					num2 -= ExprUtility.Xor((-2097817526), (-2097817525));
					break;
				}
				num = 2;
			}
		}

		private void Cancel()
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (countDownHandlerGroup.Count <= ExprUtility.Multiply((-1691519837), (0)))
					{
						return;
					}
					num = 4;
					break;
				case 5:
					((JumpTextCountDownHandler)(countDownHandlerGroup[num2])).Cancel();
					num2 = ExprUtility.Subtract((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_009d;
				case 4:
					num2 = countDownHandlerGroup.Count - (1);
					goto IL_009d;
				default:
					if (countDownHandlerGroup == null)
					{
						return;
					}
					num = 2;
					break;
				case 3:
					num = ((num2 < 0) ? 0 : 5);
					break;
				case 0:
					{
						countDownHandlerGroup.Clear();
						return;
					}
					IL_009d:
					num = 3;
					break;
				}
			}
		}

		protected override void OnRelease()
		{
			((NormalDurationStrategy)(this)).Cancel();
		}

		protected override void OnDestroy()
		{
			((NormalDurationStrategy)(this)).Cancel();
		}
	}
}
