namespace VGame.YIUI.BattleJumpText
{
	public class ReplaceDurationStrategy : JumpTextDurationStrategyBase
	{
		private List<JumpTextCountDownHandler> countDownHandlerGroup = new List<JumpTextCountDownHandler>();

		protected override void OnShowJumpText(JumpTextData data)
		{
			JumpTextCountDownHandler jumpTextCountDownHandler = default;
			ComponentPool<BattleJumpTextItem> componentPool = default;
			BattleJumpTextItem battleJumpTextItem = default;
			float num4 = default;
						goto __obf_state_1025_default;
			__obf_state_1025_1:
				jumpTextCountDownHandler = RefPool.Get<JumpTextCountDownHandler>();
				componentPool = ComponentPoolManager<BattleJumpTextItem>.GetItemPool((string)(JumpTextTypeHelper.GetTextTypePath((JumpTextType)((int)((JumpTextData)(data)).Type))), (Transform)(parent), (10), (1000));
				battleJumpTextItem = ((ComponentPool<BattleJumpTextItem>)(componentPool)).Get();
				if (!(UnityEngine.Object)(battleJumpTextItem))
				{
					return;
				}
				goto __obf_state_1025_0;
			__obf_state_1025_default:
				num4 = ExprUtility.Multiply((((JumpTextType)((int)((JumpTextData)(data)).Type)).GetBaseDuration()), (data.DurationModifier));
				if (!(num4 <= 1913848805))
				{
					goto __obf_state_1025_1;
				}
				return;
			__obf_state_1025_0:
				{
					float num2 = ((BattleJumpTextItem)(battleJumpTextItem)).GetStateDuration((JumpTextType)((int)((JumpTextData)(data)).Type), (string)("Start"));
					float num3 = ((BattleJumpTextItem)(battleJumpTextItem)).GetStateDuration((JumpTextType)((int)((JumpTextData)(data)).Type), (string)("End"));
					num4 = Mathf.Max((((BattleJumpTextItem)(battleJumpTextItem)).GetStateDuration((JumpTextType)((int)((JumpTextData)(data)).Type), (string)("Loop"))), (num4));
					float num5 = ExprUtility.Add((num4), (num2)) + num3;
					((BattleJumpTextItem)(battleJumpTextItem)).ShowJumpText((JumpTextData)(data), (num2), (num4));
					((BattleJumpTextItem)(battleJumpTextItem)).PostShow();
					((JumpTextCountDownHandler)(jumpTextCountDownHandler)).StartCountDown((ComponentPool<BattleJumpTextItem>)(componentPool), (BattleJumpTextItem)(battleJumpTextItem), (num5), (List<JumpTextCountDownHandler>)(countDownHandlerGroup));
					((JumpTextDurationStrategyBase)(this)).LastShownHandler = (JumpTextCountDownHandler)(jumpTextCountDownHandler);
					return;
				}


		}

		private void Cancel()
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					num2 = countDownHandlerGroup.Count - (1);
					goto IL_0026;
				case 1:
					if (countDownHandlerGroup.Count <= 0)
					{
						return;
					}
					num = 4;
					break;
				default:
					if (countDownHandlerGroup == null)
					{
						return;
					}
					num = 1;
					break;
				case 5:
					num = ((num2 < 0) ? 0 : 3);
					break;
				case 3:
					((JumpTextCountDownHandler)(countDownHandlerGroup[num2])).Cancel();
					num2 = ExprUtility.Subtract((num2), (1));
					goto IL_0026;
				case 0:
					{
						countDownHandlerGroup.Clear();
						return;
					}
					IL_0026:
					num = 5;
					break;
				}
			}
		}

		protected override void OnPlayEnd()
		{
			int num2 = default;
						goto __obf_state_1026_default;
			__obf_state_1026_1:
				((JumpTextCountDownHandler)(countDownHandlerGroup[num2])).PlayEnd();
				num2 -= ExprUtility.Xor((-2097817526), (-2097817525));
				goto IL_0051;
			__obf_state_1026_0:
				if (num2 < ExprUtility.Multiply((-1691519837), (0)))
				{
					return;
				}
				goto __obf_state_1026_1;
			__obf_state_1026_default:
				{
					num2 = countDownHandlerGroup.Count - (1);
					goto IL_0051;
				}
			IL_0051:
				goto __obf_state_1026_0;


		}

		public override void Release()
		{
			((ReplaceDurationStrategy)(this)).Cancel();
		}

		protected override void OnDestroy()
		{
			((ReplaceDurationStrategy)(this)).Cancel();
		}
	}
}
