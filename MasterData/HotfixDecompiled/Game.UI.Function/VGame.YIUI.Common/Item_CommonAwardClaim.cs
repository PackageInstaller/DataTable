namespace VGame.YIUI.Common
{
	public sealed class Item_CommonAwardClaim : Item_CommonAwardClaimBase
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <PlayHideAnimation>d__12 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Item_CommonAwardClaim <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Item_CommonAwardClaim item_CommonAwardClaim = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 1 : 3);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0148;
						default:
							eTTask = ((ETTask)(((UIAnimationAdapter)(((Item_CommonAwardClaimBase)(item_CommonAwardClaim)).u_ComUIAnimationAdapter)).Play((string)("UI_AwardItem_Hide"), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (0), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (ExprUtility.Multiply((-1691519837), (0))), (ETCancellationToken)(null), (1913848805), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_0148;
						case 0:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0148:
							num2 = 0;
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
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <PlayShowAnimation>d__11 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Item_CommonAwardClaim <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Item_CommonAwardClaim item_CommonAwardClaim = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 3 : 1);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							eTTask = ((ETTask)(((UIAnimationAdapter)(((Item_CommonAwardClaimBase)(item_CommonAwardClaim)).u_ComUIAnimationAdapter)).Play((string)("UI_AwardItem_Show"), (((byte)(1))) != 0, (0), (((byte)(1))) != 0, (ExprUtility.Multiply((-1691519837), (0))), (ETCancellationToken)(null), (1913848805), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_0106;
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0106;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0106:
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

		private const string ShowAnim = "UI_AwardItem_Show";

		private const string HideAnim = "UI_AwardItem_Hide";

		private ProgressRewardShowData _showData;

		private Action<ProgressRewardShowData> _onRewardClick;

		private UIEventHandleP0 _iconClickHandle;

		private UnityEngine.UI.Slider _sliderProgress;

		protected override void Initialize()
		{
			_iconClickHandle = ((UIEventP0)(((Item_CommonItem_1Base)(((Item_CommonAwardClaimBase)(this)).u_UIItem_CommonItem_1)).u_EventImg_ItemBtn)).Add((UIEventDelegate)(new UIEventDelegate(OnIconClickAction)));
			_sliderProgress = ((UnityEngine.Component)(OwnerRectTransform)).GetComponentInChildren<UnityEngine.UI.Slider>((((byte)(1))) != 0);
		}

		protected override void Start()
		{
		}

		protected override void OnEnable()
		{
		}

		protected override void OnDisable()
		{
		}

		protected override void OnDestroy()
		{
						goto __obf_state_1226_default;
			__obf_state_1226_0:
				if (((Item_CommonAwardClaimBase)(this)).u_UIItem_CommonItem_1 != null)
				{
					goto __obf_state_1226_2;
				}
				goto IL_0065;
			__obf_state_1226_2:
				((UIEventP0)(((Item_CommonItem_1Base)(((Item_CommonAwardClaimBase)(this)).u_UIItem_CommonItem_1)).u_EventImg_ItemBtn)).Remove((UIEventHandleP0)(_iconClickHandle));
				goto IL_0065;
			__obf_state_1226_default:
				if (_iconClickHandle != null)
				{
					goto __obf_state_1226_0;
				}
				goto IL_0065;
			__obf_state_1226_3:
				{
					_iconClickHandle = null;
					return;
				}
			IL_0065:
				goto __obf_state_1226_3;


		}

		[AsyncStateMachine(typeof(<PlayShowAnimation>d__11))]
		public unsafe ETTask PlayShowAnimation()
		{
			<PlayShowAnimation>d__11 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<PlayHideAnimation>d__12))]
		public unsafe ETTask PlayHideAnimation()
		{
			<PlayHideAnimation>d__12 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void OnEventClickAction()
		{
			((Item_CommonAwardClaim)(this)).HandleAwardClick();
		}

		public void SetRewardClickHandler(Action<ProgressRewardShowData> onRewardClick)
		{
			_onRewardClick = onRewardClick;
		}

		public void UpdateData(ProgressRewardShowData data, bool isEnd)
		{
			int num = 4;
			Item_CommonAwardClaim item_CommonAwardClaim8 = default;
			Item_CommonAwardClaim item_CommonAwardClaim2 = default;
			Item_CommonAwardClaim item_CommonAwardClaim3 = default;
			Item_CommonAwardClaim item_CommonAwardClaim9 = default;
			int num7 = default;
			Item_CommonAwardClaim item_CommonAwardClaim6 = default;
			int num5 = default;
			Item_CommonAwardClaim item_CommonAwardClaim5 = default;
			int num4 = default;
			while (true)
			{
				Item_CommonAwardClaim item_CommonAwardClaim7;
				int num6;
				Item_CommonAwardClaim item_CommonAwardClaim;
				int num2;
				Item_CommonAwardClaim item_CommonAwardClaim4;
				int num3;
				switch (num)
				{
				case 7:
					item_CommonAwardClaim7 = item_CommonAwardClaim8;
					num6 = ExprUtility.Add((2018297415), (-2018297411));
					goto IL_02ea;
				case 1:
					item_CommonAwardClaim = item_CommonAwardClaim2;
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0298;
				case 5:
					item_CommonAwardClaim4 = item_CommonAwardClaim3;
					num3 = 2;
					goto IL_02c1;
				case 2:
					item_CommonAwardClaim = item_CommonAwardClaim2;
					num2 = 3;
					goto IL_0298;
				case 12:
					item_CommonAwardClaim4 = item_CommonAwardClaim3;
					num3 = 5;
					goto IL_02c1;
				case 13:
					((GameObject)(((UnityEngine.Component)(((Item_CommonAwardClaimBase)(this)).u_ComNode_MaskRectTransform)).gameObject)).SetActive((((byte)(1))) != 0);
					if (!isEnd)
					{
						item_CommonAwardClaim8 = this;
						num = 9;
					}
					else
					{
						item_CommonAwardClaim8 = this;
						num = 7;
					}
					break;
				case 11:
					((GameObject)(((UnityEngine.Component)(((Item_CommonAwardClaimBase)(this)).u_ComNode_MaskRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
					if (!isEnd)
					{
						item_CommonAwardClaim2 = this;
						num = 1;
					}
					else
					{
						item_CommonAwardClaim2 = this;
						num = 2;
					}
					break;
				case 0:
					((Item_CommonAwardClaimBase)(item_CommonAwardClaim9)).ApplyStatetextcolor((Item_CommonAwardClaimBase.Etextcolor)(num7));
					goto IL_01f9;
				case 9:
					item_CommonAwardClaim7 = item_CommonAwardClaim8;
					num6 = 0;
					goto IL_02ea;
				case 8:
				{
					_showData = data;
					bool flag = ((data.Status == (EProgressRewardStatus)ExprUtility.Xor((-2097817526), (-2097817525))) ? 1 : 0) == 0;
					((Item_CommonItem_1)(((Item_CommonAwardClaimBase)(this)).u_UIItem_CommonItem_1)).UpdateDormFavorData((data.ItemId), (data.Count), ((flag ? ((byte)1) : ((byte)0))) != 0, (((byte)(0))) != 0);
					((TMP_Text)(((Item_CommonAwardClaimBase)(this)).u_ComTxt_NumTextMeshProUGUI)).text = (string)(data.Progress.ToString());
					switch (data.Status)
					{
					case EProgressRewardStatus.Claimed:
						num = 13;
						goto end_IL_0007;
					case EProgressRewardStatus.CanClaim:
						num = 6;
						goto end_IL_0007;
					case EProgressRewardStatus.Locked:
						num = 11;
						goto end_IL_0007;
					}
					goto IL_01f9;
				}
				case 10:
					((Item_CommonAwardClaimBase)(item_CommonAwardClaim6)).ApplyStatetextcolor((Item_CommonAwardClaimBase.Etextcolor)(num5));
					goto IL_01f9;
				case 3:
					((Item_CommonAwardClaimBase)(item_CommonAwardClaim5)).ApplyStatetextcolor((Item_CommonAwardClaimBase.Etextcolor)(num4));
					goto IL_01f9;
				case 6:
					((GameObject)(((UnityEngine.Component)(((Item_CommonAwardClaimBase)(this)).u_ComNode_MaskRectTransform)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					if (!isEnd)
					{
						item_CommonAwardClaim3 = this;
						num = 5;
					}
					else
					{
						item_CommonAwardClaim3 = this;
						num = 12;
					}
					break;
				default:
					if (data.ItemId > 0)
					{
						num = 8;
						break;
					}
					return;
				case 14:
					{
						((Item_CommonAwardClaim)(this)).RefreshClaimProgressFill(((isEnd ? ((byte)1) : ((byte)0))) != 0);
						return;
					}
					IL_02c1:
					num4 = num3;
					item_CommonAwardClaim5 = item_CommonAwardClaim4;
					num = 3;
					break;
					IL_01f9:
					num = 14;
					break;
					IL_0298:
					num5 = num2;
					item_CommonAwardClaim6 = item_CommonAwardClaim;
					num = 10;
					break;
					IL_02ea:
					num7 = num6;
					item_CommonAwardClaim9 = item_CommonAwardClaim7;
					num = 0;
					break;
					end_IL_0007:
					break;
				}
			}
		}

		private void OnIconClickAction()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (_showData.Status != (EProgressRewardStatus)ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						return;
					}
					break;
				case 1:
					((Item_CommonAwardClaim)(this)).TryClaimReward();
					return;
				}
				num = 1;
			}
		}

		private void HandleAwardClick()
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 3:
					num = ((_showData.Status != (EProgressRewardStatus)(1)) ? 1 : 0);
					continue;
				case 0:
					((Item_CommonAwardClaim)(this)).TryClaimReward();
					return;
				case 1:
					((Item_CommonItem_1)(((Item_CommonAwardClaimBase)(this)).u_UIItem_CommonItem_1)).ShowItemTips();
					return;
				}
				if (_showData.ItemId > ExprUtility.Multiply((-1691519837), (0)))
				{
					num = 3;
					continue;
				}
				return;
			}
		}

		private void TryClaimReward()
		{
			int num = 0;
			Action<ProgressRewardShowData> action = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return;
				case 1:
					action(_showData);
					return;
				}
				Action<ProgressRewardShowData> onRewardClick = _onRewardClick;
				if (onRewardClick == null)
				{
					action = onRewardClick;
					num = 2;
				}
				else
				{
					action = onRewardClick;
					num = 1;
				}
			}
		}

		private void RefreshClaimProgressFill(bool isEnd)
		{
			int num = 3;
			int progress = default;
			int nextProgress = default;
			float num3 = default;
			while (true)
			{
				float num4;
				switch (num)
				{
				default:
					if (!(UnityEngine.Object)(_sliderProgress) == (UnityEngine.Object)(null))
					{
						num = 4;
						break;
					}
					return;
				case 2:
					num4 = Mathf.Clamp01(((float)(_showData.CurProgress - progress) / (float)(nextProgress - progress)));
					goto IL_00d4;
				case 0:
					progress = _showData.Progress;
					nextProgress = _showData.NextProgress;
					if (nextProgress > progress)
					{
						num = 2;
						break;
					}
					num4 = 1908845755;
					goto IL_00d4;
				case 4:
					if (!((((_showData.Status == (EProgressRewardStatus)(1)) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0))) | isEnd))
					{
						num = 0;
						break;
					}
					return;
				case 1:
					{
						float num2 = num3;
						((UnityEngine.UI.Slider)(_sliderProgress)).minValue = (1913848805);
						((UnityEngine.UI.Slider)(_sliderProgress)).maxValue = (1908845755);
						((UnityEngine.UI.Slider)(_sliderProgress)).value = (num2);
						return;
					}
					IL_00d4:
					num3 = num4;
					num = 1;
					break;
				}
			}
		}
	}
}
