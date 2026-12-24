namespace VGame.YIUI.ClaimReward
{
	public sealed class Item_ClaimReward : Item_ClaimRewardBase
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <RefreshPropsAsync>d__8 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Item_ClaimReward <>4__this;

			public ClaimRewardItemData data;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Item_ClaimReward item_ClaimReward = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 1 : 3);
					ETTask<YIUIAsyncMatchResult> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 3:
							eTTask = (ETTask<YIUIAsyncMatchResult>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_014f;
						default:
						{
							Item_ClaimReward item_ClaimReward2 = <>4__this;
							bool canClaim = data.State == (EClaimRewardState)(1);
							eTTask = ((ETTask<YIUIAsyncMatchResult>)(YIUIMatchUIElementHelper.MatchAsync((IReadOnlyList<ClaimRewardPropData>)(data.Props), (PooledUIElementCollection<Item_CommonItem_1>)(item_ClaimReward.m_PropItems), (Action<ClaimRewardPropData, Item_CommonItem_1, int>)((Action<ClaimRewardPropData, Item_CommonItem_1, int>)((ClaimRewardPropData prop, Item_CommonItem_1 item, int idx) =>
							{
								int num3 = 1;
								Item_CommonItem_1 item_CommonItem_2 = default;
								Item_CommonItem_1 item_CommonItem_ = default;
								object obj = default;
								while (true)
								{
									Item_CommonItem_1 item_CommonItem_3;
									object obj2;
									switch (num3)
									{
									case 2:
										item_CommonItem_3 = item_CommonItem_2;
										obj2 = new System.Action(item_ClaimReward2.OnClickClaim);
										goto IL_0072;
									case 3:
										item_CommonItem_3 = item_CommonItem_2;
										obj2 = null;
										goto IL_0072;
									default:
										((Item_CommonItem_1)(item)).UpdateRewardData((prop.ItemId), (prop.Count));
										if (!canClaim)
										{
											item_CommonItem_2 = item;
											num3 = 3;
										}
										else
										{
											item_CommonItem_2 = item;
											num3 = 2;
										}
										break;
									case 0:
										{
											((Item_CommonItem_1)(item_CommonItem_)).SetClickOverride((System.Action)(obj));
											return;
										}
										IL_0072:
										obj = obj2;
										item_CommonItem_ = item_CommonItem_3;
										num3 = 0;
										break;
									}
								}
							})), (RectTransform)(((Item_ClaimRewardBase)(item_ClaimReward)).u_ComGameObjectYIUIMatchUIElementSlot.rectTransform), (default)))).GetAwaiter();
							if (!((ETTask<YIUIAsyncMatchResult>)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_014f;
						}
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							{
								((ETTask<YIUIAsyncMatchResult>)(eTTask)).GetResult();
								break;
							}
							IL_014f:
							num2 = 2;
							continue;
						}
						break;
					}
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception ex2 = ex;
					<>1__state = -2;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult();
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		private PooledUIElementCollection<Item_CommonItem_1> m_PropItems;

		private ClaimRewardItemData m_Data;

		private Func<ClaimRewardItemData, ETTask> m_OnClaim;

		private Action<ClaimRewardItemData> m_OnGoTo;

		protected override void Initialize()
		{
			((UnityEngine.Events.UnityEvent)(((Button)(((Item_ClaimRewardBase)(this)).u_ComBtn_ToClaimUIButton)).onClick)).AddListener((UnityAction)(new UnityAction(OnClickClaim)));
			((UnityEngine.Events.UnityEvent)(((Button)(((Item_ClaimRewardBase)(this)).u_ComBtn_GoToUIButton)).onClick)).AddListener((UnityAction)(new UnityAction(OnClickGoTo)));
			m_PropItems = ((YIUIAsyncObjectPoolManager)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).AsyncPoolMgr)).CreateCollection<Item_CommonItem_1>((UIBase)(this));
		}

		protected override void OnDestroy()
		{
						goto __obf_state_837_default;
			__obf_state_837_0:
				((UnityEngine.Events.UnityEvent)(((Button)(((Item_ClaimRewardBase)(this)).u_ComBtn_GoToUIButton)).onClick)).RemoveListener((UnityAction)(new UnityAction(OnClickGoTo)));
				goto IL_0067;
			__obf_state_837_default:
				if ((UnityEngine.Object)(((Item_ClaimRewardBase)(this)).u_ComBtn_ToClaimUIButton) != (UnityEngine.Object)(null))
				{
					goto __obf_state_837_1;
				}
				goto IL_005f;
			__obf_state_837_2:
				if ((UnityEngine.Object)(((Item_ClaimRewardBase)(this)).u_ComBtn_GoToUIButton) != (UnityEngine.Object)(null))
				{
					goto __obf_state_837_0;
				}
				goto IL_0067;
			__obf_state_837_1:
				((UnityEngine.Events.UnityEvent)(((Button)(((Item_ClaimRewardBase)(this)).u_ComBtn_ToClaimUIButton)).onClick)).RemoveListener((UnityAction)(new UnityAction(OnClickClaim)));
				goto IL_005f;
			__obf_state_837_3:
				{
					m_Data = null;
					m_OnClaim = null;
					m_OnGoTo = null;
					return;
				}
			IL_0067:
				goto __obf_state_837_3;
			IL_005f:
				goto __obf_state_837_2;


		}

		public void SetData(ClaimRewardItemData data, Func<ClaimRewardItemData, ETTask> onClaim, Action<ClaimRewardItemData> onGoTo)
		{
			int num = 3;
			TextMeshProUGUI textMeshProUGUI4 = default;
			object obj2 = default;
			object obj = default;
			TextMeshProUGUI textMeshProUGUI2 = default;
			while (true)
			{
				TextMeshProUGUI textMeshProUGUI3;
				string text2;
				TextMeshProUGUI textMeshProUGUI;
				string text;
				switch (num)
				{
				case 2:
					((GameObject)(((UnityEngine.Component)(((Item_ClaimRewardBase)(this)).u_ComNode_ProgressRectTransform)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					goto IL_00f4;
				case 0:
					textMeshProUGUI3 = textMeshProUGUI4;
					text2 = string.Empty;
					goto IL_0147;
				case 6:
					((TMP_Text)(textMeshProUGUI4)).text = (string)(obj2);
					((Item_ClaimRewardBase)(this)).ApplyStateIsClaim((Item_ClaimRewardBase.EIsClaim)((int)Item_ClaimReward.ToState((EClaimRewardState)((int)data.State))));
					if (string.IsNullOrEmpty(data.ProgressText))
					{
						num = 2;
						break;
					}
					goto IL_00f4;
				default:
					m_Data = data;
					m_OnClaim = onClaim;
					m_OnGoTo = onGoTo;
					textMeshProUGUI = ((Item_ClaimRewardBase)(this)).u_ComTxt_DescTextMeshProUGUI;
					text = data.Desc;
					if (text == null)
					{
						obj = text;
						textMeshProUGUI2 = textMeshProUGUI;
						num = 5;
						break;
					}
					goto IL_012c;
				case 1:
					((TMP_Text)(textMeshProUGUI2)).text = (string)(obj);
					textMeshProUGUI3 = ((Item_ClaimRewardBase)(this)).u_ComTxt_ProgressTextMeshProUGUI;
					text2 = data.ProgressText;
					if (text2 == null)
					{
						obj2 = text2;
						textMeshProUGUI4 = textMeshProUGUI3;
						num = 0;
						break;
					}
					goto IL_0147;
				case 5:
					textMeshProUGUI = textMeshProUGUI2;
					text = string.Empty;
					goto IL_012c;
				case 4:
					{
						((ETTask)(((Item_ClaimReward)(this)).RefreshPropsAsync((ClaimRewardItemData)(data)))).Coroutine();
						return;
					}
					IL_0147:
					obj2 = text2;
					textMeshProUGUI4 = textMeshProUGUI3;
					num = 6;
					break;
					IL_012c:
					obj = text;
					textMeshProUGUI2 = textMeshProUGUI;
					num = 1;
					break;
					IL_00f4:
					num = 4;
					break;
				}
			}
		}

		private static EIsClaim ToState(EClaimRewardState state)
		{
			int num = 3;
			while (true)
			{
				switch (num)
				{
				case 2:
					return (EIsClaim)(0);
				default:
					num = ((state != (EClaimRewardState)ExprUtility.Xor((-2097817526), (-2097817525))) ? 1 : 2);
					break;
				case 1:
					if (state != (EClaimRewardState)2)
					{
						num = 0;
						break;
					}
					return (EIsClaim)2;
				case 0:
					return (EIsClaim)(1);
				}
			}
		}

		[AsyncStateMachine(typeof(<RefreshPropsAsync>d__8))]
		private unsafe ETTask RefreshPropsAsync(ClaimRewardItemData data)
		{
			<RefreshPropsAsync>d__8 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.data = data;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void OnClickClaim()
		{
						goto __obf_state_838_default;
			__obf_state_838_0:
				((ETTask)(m_OnClaim(m_Data))).Coroutine();
				return;
			__obf_state_838_2:
				if (m_Data != null)
				{
					goto __obf_state_838_0;
				}
				return;
			__obf_state_838_default:
				if (m_OnClaim != null)
				{
					goto __obf_state_838_2;
				}
				return;


		}

		private void OnClickGoTo()
		{
			int num = 2;
			Action<ClaimRewardItemData> action = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return;
				case 1:
					action(m_Data);
					return;
				default:
					if (m_Data != null)
					{
						num = 3;
						break;
					}
					return;
				case 3:
				{
					Action<ClaimRewardItemData> onGoTo = m_OnGoTo;
					if (onGoTo == null)
					{
						action = onGoTo;
						num = 0;
					}
					else
					{
						action = onGoTo;
						num = 1;
					}
					break;
				}
				}
			}
		}
	}
}
