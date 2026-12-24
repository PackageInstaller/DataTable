namespace VGame.YIUI.BattleJumpText
{
	public class InheritDurationStrategy : JumpTextDurationStrategyBase
	{
		private List<JumpTextCountDownHandler> countDownHandlerGroup = new List<JumpTextCountDownHandler>();

		protected override void OnShowJumpText(JumpTextData data)
		{
			JumpTextCountDownHandler jumpTextCountDownHandler = default;
			ComponentPool<BattleJumpTextItem> componentPool = default;
			BattleJumpTextItem battleJumpTextItem = default;
			float num4 = default;
						goto __obf_state_1017_default;
			__obf_state_1017_2:
				((InheritDurationStrategy)(this)).SyncGroupTime();
				jumpTextCountDownHandler = RefPool.Get<JumpTextCountDownHandler>();
				componentPool = ComponentPoolManager<BattleJumpTextItem>.GetItemPool((string)(JumpTextTypeHelper.GetTextTypePath((JumpTextType)((int)((JumpTextData)(data)).Type))), (Transform)(parent), (10), (1000));
				battleJumpTextItem = ((ComponentPool<BattleJumpTextItem>)(componentPool)).Get();
				if ((UnityEngine.Object)(battleJumpTextItem))
				{
					goto __obf_state_1017_0;
				}
				return;
			__obf_state_1017_default:
				num4 = ExprUtility.Multiply((((JumpTextType)((int)((JumpTextData)(data)).Type)).GetBaseDuration()), (data.DurationModifier));
				if (!(num4 <= 1913848805))
				{
					goto __obf_state_1017_2;
				}
				return;
			__obf_state_1017_0:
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

		private void SyncGroupTime()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (countDownHandlerGroup.Count <= ExprUtility.Multiply((-1691519837), (0)))
					{
						return;
					}
					num = 1;
					break;
				default:
					if (countDownHandlerGroup != null)
					{
						num = 2;
						break;
					}
					return;
				case 1:
				{
					List<JumpTextCountDownHandler>.Enumerator enumerator = countDownHandlerGroup.GetEnumerator();
					try
					{
						while (true)
						{
							num = 0;
							while (true)
							{
								switch (num)
								{
								case 0:
									if (enumerator.MoveNext())
									{
										num = 1;
										continue;
									}
									return;
								}
								break;
							}
							((JumpTextCountDownHandler)(enumerator.Current)).RestartCountDown();
						}
					}
					finally
					{
						switch (0)
						{
						default:
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
							break;
						}
					}
				}
				}
			}
		}

		protected override void OnPlayEnd()
		{
			int num2 = default;
						goto __obf_state_1018_default;
			__obf_state_1018_default:
				num2 = countDownHandlerGroup.Count - (1);
				goto IL_001a;
			__obf_state_1018_0:
				((JumpTextCountDownHandler)(countDownHandlerGroup[num2])).PlayEnd();
				num2 -= 1;
				goto IL_001a;
			__obf_state_1018_1:
				{
					if (num2 >= 0)
					{
						goto __obf_state_1018_0;
					}
					return;
				}
			IL_001a:
				goto __obf_state_1018_1;


		}

		private void Cancel()
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					((JumpTextCountDownHandler)(countDownHandlerGroup[num2])).Cancel();
					num2 -= ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0026;
				default:
					if (countDownHandlerGroup != null)
					{
						num = 4;
						break;
					}
					return;
				case 3:
					num2 = countDownHandlerGroup.Count - (1);
					goto IL_0026;
				case 0:
					num = ((num2 < 0) ? 2 : 5);
					break;
				case 4:
					if (countDownHandlerGroup.Count > 0)
					{
						num = 3;
						break;
					}
					return;
				case 2:
					{
						countDownHandlerGroup.Clear();
						return;
					}
					IL_0026:
					num = 0;
					break;
				}
			}
		}

		public override void Release()
		{
			((InheritDurationStrategy)(this)).Cancel();
		}

		protected override void OnDestroy()
		{
			((InheritDurationStrategy)(this)).Cancel();
		}
	}
}
