namespace VGame.YIUI.Common
{
	public sealed class Item_SkillCard : Item_SkillCardBase, IUIElement<Item_SkillCardData>
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass7_0
		{
			public Item_SkillCard <>4__this;

			public UnityAction action;

			internal void <OnPointUpAddListener>b__0()
			{
				int num = 1;
				UnityAction unityAction = default;
				while (true)
				{
					switch (num)
					{
					case 0:
						return;
					case 2:
						unityAction();
						return;
					}
					((GameObject)(((UnityEngine.Component)(((Item_SkillCardBase)(<>4__this)).u_ComImg_SelectFrameRectTransform)).gameObject)).SetActive((((byte)(1))) != 0);
					UnityAction unityAction2 = action;
					if (unityAction2 == null)
					{
						unityAction = unityAction2;
						num = 0;
					}
					else
					{
						unityAction = unityAction2;
						num = 2;
					}
				}
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass8_0
		{
			public Item_SkillCard <>4__this;

			public Action<Item_SkillCard> action;

			internal void <OnPointDownAddListener>b__0()
			{
				int num = 1;
				Action<Item_SkillCard> action = default;
				while (true)
				{
					switch (num)
					{
					case 0:
						return;
					case 2:
						action(<>4__this);
						return;
					}
					((GameObject)(((UnityEngine.Component)(((Item_SkillCardBase)(<>4__this)).u_ComImg_SelectFrameRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
					Action<Item_SkillCard> action2 = this.action;
					if (action2 == null)
					{
						action = action2;
						num = 0;
					}
					else
					{
						action = action2;
						num = 2;
					}
				}
			}

			internal void <OnPointDownAddListener>b__1()
			{
				action(<>4__this);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <PlayHideAnimationAsync>d__11 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Item_SkillCard <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Item_SkillCard item_SkillCard = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 2 : 0);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							eTTask = ((ETTask)(((Animator)(((Item_SkillCardBase)(item_SkillCard)).u_ComItem_SkillCardAnimator)).PlayAndWaitAnimation((UIAnimNameDefine.HideHash), (1913848805), (1908845755), (ExprUtility.Multiply((-1691519837), (0))), (0), (0), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_005e;
						case 1:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_005e;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_005e:
							num2 = 3;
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <PlayShowAnimationAsync>d__10 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Item_SkillCard <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Item_SkillCard item_SkillCard = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 2 : 0);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0081;
						default:
							((UIBase)(item_SkillCard)).SetActive((((byte)(1))) != 0);
							eTTask = ((ETTask)(((Animator)(((Item_SkillCardBase)(item_SkillCard)).u_ComItem_SkillCardAnimator)).PlayAndWaitAnimation((UIAnimNameDefine.ShowHash), (1913848805), (1908845755), (0), (0), (ExprUtility.Multiply((-1691519837), (0))), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_0081;
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0081:
							num2 = 1;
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

		protected override void Initialize()
		{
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
		}

		public void SetData(Item_SkillCardData data, int idx)
		{
			((GameObject)(((UnityEngine.Component)(((Item_SkillCardBase)(this)).u_ComLockedImage)).gameObject)).SetActive(((data.isLock ? ((byte)1) : ((byte)0))) != 0);
			((ETTask)(((Image)(((Item_SkillCardBase)(this)).u_ComBg_CardImage)).SetImageSpriteByIconStr((string)(data.BG), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (((byte)(0))) != 0))).Coroutine();
			((ETTask)(((Image)(((Item_SkillCardBase)(this)).u_ComImg_IconImage)).SetImageSpriteByIconStr((string)(data.Icon), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (((byte)(1))) != 0))).Coroutine();
			((GameObject)(((UnityEngine.Component)(((Item_SkillCardBase)(this)).u_ComPlus_IconRectTransform)).gameObject)).SetActive((((data.Level > (1)) ? ((byte)1) : ((byte)0))) != 0);
			((Item_SkillCard)(this)).SetSelectState((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
		}

		public void SetSelectState(bool selected)
		{
			((GameObject)(((UnityEngine.Component)(((Item_SkillCardBase)(this)).u_ComImg_SelectFrameRectTransform)).gameObject)).SetActive(((selected ? ((byte)1) : ((byte)0))) != 0);
		}

		public void OnPointUpAddListener(UnityAction action, bool autoShowSelectFrame = true)
		{
			int num = 0;
			<>c__DisplayClass7_0 obj = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (obj.action != null)
					{
						num = 3;
						break;
					}
					return;
				default:
					obj = new <>c__DisplayClass7_0();
					obj.<>4__this = this;
					obj.action = action;
					((UnityEventBase)(((PressBtn)(((Item_SkillCardBase)(this)).u_ComPressBtnPressBtn)).OnPointUp)).RemoveAllListeners();
					num = ((!autoShowSelectFrame) ? 1 : 2);
					break;
				case 3:
					((UnityEngine.Events.UnityEvent)(((PressBtn)(((Item_SkillCardBase)(this)).u_ComPressBtnPressBtn)).OnPointUp)).AddListener((UnityAction)(obj.action));
					return;
				case 2:
					((UnityEngine.Events.UnityEvent)(((PressBtn)(((Item_SkillCardBase)(this)).u_ComPressBtnPressBtn)).OnPointUp)).AddListener((UnityAction)(new UnityAction(obj.<OnPointUpAddListener>b__0)));
					return;
				}
			}
		}

		public void OnPointDownAddListener(Action<Item_SkillCard> action, bool autoHideSelectFrame = true)
		{
			int num = 1;
			<>c__DisplayClass8_0 obj = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					((UnityEngine.Events.UnityEvent)(((PressBtn)(((Item_SkillCardBase)(this)).u_ComPressBtnPressBtn)).OnPointDown)).AddListener((UnityAction)(new UnityAction(obj.<OnPointDownAddListener>b__1)));
					return;
				default:
					obj = new <>c__DisplayClass8_0();
					obj.<>4__this = this;
					obj.action = action;
					((UnityEventBase)(((PressBtn)(((Item_SkillCardBase)(this)).u_ComPressBtnPressBtn)).OnPointDown)).RemoveAllListeners();
					num = (autoHideSelectFrame ? 2 : 3);
					break;
				case 2:
					((UnityEngine.Events.UnityEvent)(((PressBtn)(((Item_SkillCardBase)(this)).u_ComPressBtnPressBtn)).OnPointDown)).AddListener((UnityAction)(new UnityAction(obj.<OnPointDownAddListener>b__0)));
					return;
				case 3:
					if (obj.action != null)
					{
						num = 0;
						break;
					}
					return;
				}
			}
		}

		public void OnClickAddListener(Action<Item_SkillCard> action)
		{
			((UnityEventBase)(((Button)(((Item_SkillCardBase)(this)).u_ComPressBtnPressBtn)).onClick)).RemoveAllListeners();
			((UnityEngine.Events.UnityEvent)(((Button)(((Item_SkillCardBase)(this)).u_ComPressBtnPressBtn)).onClick)).AddListener((UnityAction)((UnityAction)(() =>
			{
				int num = 0;
				Action<Item_SkillCard> action2 = default;
				while (true)
				{
					switch (num)
					{
					default:
					{
						Action<Item_SkillCard> action3 = action;
						if (action3 == null)
						{
							action2 = action3;
							num = 2;
						}
						else
						{
							action2 = action3;
							num = 1;
						}
						break;
					}
					case 2:
						return;
					case 1:
						action2(this);
						return;
					}
				}
			})));
		}

		[AsyncStateMachine(typeof(<PlayShowAnimationAsync>d__10))]
		public unsafe ETTask PlayShowAnimationAsync()
		{
			<PlayShowAnimationAsync>d__10 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<PlayHideAnimationAsync>d__11))]
		public unsafe ETTask PlayHideAnimationAsync()
		{
			<PlayHideAnimationAsync>d__11 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
