namespace VGame.YIUI.Common
{
	public sealed class Item_Currency : Item_CurrencyBase
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnEventAddCurrencyClickAction>d__0 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Item_Currency <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Item_Currency item_Currency = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 2 : 7);
					Action<int> action = default;
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
						{
							Action<int> action2 = item_Currency._action;
							if (action2 == null)
							{
								action = action2;
								num2 = 3;
							}
							else
							{
								action = action2;
								num2 = 6;
							}
							continue;
						}
						case 0:
							if (item_Currency._itemId == 0)
							{
								break;
							}
							num2 = 1;
							continue;
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_015d;
						case 4:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 5:
							((ETTask)(eTTask)).GetResult();
							if (item_Currency._action == null)
							{
								break;
							}
							num2 = 0;
							continue;
						case 7:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_015d;
						case 3:
							break;
						case 6:
							{
								action(item_Currency._itemId);
								break;
							}
							IL_015d:
							num2 = 5;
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

		private int _itemId;

		private Action<int> _action;

		[AsyncStateMachine(typeof(<OnEventAddCurrencyClickAction>d__0))]
		protected unsafe override ETTask OnEventAddCurrencyClickAction()
		{
			<OnEventAddCurrencyClickAction>d__0 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void OnEventClickItemIconAction()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (_itemId == 0)
					{
						return;
					}
					break;
				case 1:
					UITipsPanelHelper.ShowItemTips((RectTransform)(((Item_CurrencyBase)(this)).u_ComImg_ResIconRectTransform), (_itemId), (TipsAlignCorner)(1), (TipsAlignDir)(0), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (default));
					return;
				}
				num = 1;
			}
		}

		public void SetInfo(int itemId, bool showAdd, Action<int> action = null)
		{
			int num = 2;
			CItemConf cItemConf = default;
			string text = default;
			object obj = default;
			while (true)
			{
				string text2;
				switch (num)
				{
				default:
					_itemId = itemId;
					cItemConf = ((TbItemConf)(((Tables)(CfgManager.tables)).TbItemConf)).GetOrDefault((itemId));
					if (cItemConf != null)
					{
						num = 6;
						break;
					}
					goto IL_0032;
				case 1:
					text = (string)obj;
					if (!string.IsNullOrEmpty(text))
					{
						num = 5;
						break;
					}
					goto IL_0032;
				case 0:
					text2 = ((CItemConf)(cItemConf)).CurrencySmallIconName;
					goto IL_0113;
				case 6:
					num = (string.IsNullOrEmpty(((CItemConf)(cItemConf)).CurrencySmallIconName) ? 4 : 0);
					break;
				case 4:
					text2 = ((CItemConf)(cItemConf)).ItemIconName;
					goto IL_0113;
				case 5:
					((ETTask)(((Image)(((Item_CurrencyBase)(this)).u_ComImg_ResIconImage)).SetImageSpriteByIconStr((string)(text), (((byte)(0))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0))).Coroutine();
					goto IL_0032;
				case 3:
					{
						((GameObject)(((UnityEngine.Component)(((Item_CurrencyBase)(this)).u_ComNode_BtnRectTransform)).gameObject)).SetActive(((showAdd ? ((byte)1) : ((byte)0))) != 0);
						_action = action;
						return;
					}
					IL_0032:
					num = 3;
					break;
					IL_0113:
					obj = text2;
					num = 1;
					break;
				}
			}
		}

		public void UpdateCount(int num)
		{
			((TMP_Text)(((Item_CurrencyBase)(this)).u_ComTxt_NumTextMeshProUGUI)).SetText((string)(ZString.Format((string)("{0}"), (num))), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
		}

		public void UpdateCount(long oldNum, long newNum, float duration = 1f)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 0:
					((Item_Currency)(this)).UpdateCount((newNum));
					return;
				default:
					num = ((newNum > oldNum) ? 1 : 0);
					break;
				case 1:
					NumberAnimationManager.StartNumberAnimationWithDuration((TextMeshProUGUI)(((Item_CurrencyBase)(this)).u_ComTxt_NumTextMeshProUGUI), (oldNum), (newNum), (duration), (string)("F0"));
					((Item_Currency)(this)).PlayAddEffect();
					return;
				}
			}
		}

		public void UpdateCount(long num)
		{
			((TMP_Text)(((Item_CurrencyBase)(this)).u_ComTxt_NumTextMeshProUGUI)).SetText((string)(ZString.Format((string)("{0}"), (num))), (((byte)(1))) != 0);
		}

		public void PlayAddEffect()
		{
			((Animator)(((Item_CurrencyBase)(this)).u_ComItem_CurrencyAnimator)).Play((string)("Effect_Show"));
		}
	}
}
