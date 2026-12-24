namespace VGame.YIUI.LobbyCultivate
{
	public sealed class LobbyCultivate_SmallItem : LobbyCultivate_SmallItemBase
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnEventClickAction>d__15 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public LobbyCultivate_SmallItem <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				LobbyCultivate_SmallItem lobbyCultivate_SmallItem = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 0 : 8);
					SystemEntryComponent systemEntryComponent = default;
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 11:
							if (((SystemEntryComponent)(systemEntryComponent)).GetSystemEntryStatus((ESystemType)((int)lobbyCultivate_SmallItem.m_SystemType)) == ESystemEntryStatus.Show)
							{
								num2 = 2;
								break;
							}
							goto IL_0228;
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0234;
						case 5:
							systemEntryComponent = ((Entity)(YIUIComponent.ClientScene)).SystemEntryComp();
							if (systemEntryComponent != null)
							{
								num2 = 11;
								break;
							}
							goto IL_0228;
						case 3:
							((ETTask)(eTTask)).GetResult();
							goto end_IL_0037;
						case 10:
							((LobbyCultivate_SmallItem)(lobbyCultivate_SmallItem)).RefreshState();
							goto end_IL_0037;
						case 2:
							((ETTask)(((LobbyCultivate_SmallItem)(lobbyCultivate_SmallItem)).PlayClickAnimation())).Coroutine();
							num2 = ((!((LobbyCultivate_SmallItem)(lobbyCultivate_SmallItem)).IsSystemUnlocked()) ? 4 : 6);
							break;
						case 7:
							eTTask = ((ETTask)(lobbyCultivate_SmallItem.m_OnClick())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 9;
								break;
							}
							goto IL_0234;
						case 6:
							if (lobbyCultivate_SmallItem.m_OnClick != null)
							{
								num2 = 7;
								break;
							}
							goto end_IL_0037;
						case 9:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 4:
							((LobbyCultivate_SmallItem)(lobbyCultivate_SmallItem)).ShowLockTips();
							((LobbyCultivate_SmallItem)(lobbyCultivate_SmallItem)).RefreshState();
							goto end_IL_0037;
						case 1:
							Log.Error((string)("[LobbyCultivate][SmallItem] 点击时入口数据未初始化"));
							goto end_IL_0037;
						default:
							{
								num2 = (lobbyCultivate_SmallItem.m_HasData ? 5 : 1);
								break;
							}
							IL_0228:
							num2 = 10;
							break;
							IL_0234:
							num2 = 3;
							break;
						}
						continue;
						end_IL_0037:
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
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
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
		private struct <PlayClickAnimation>d__25 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public LobbyCultivate_SmallItem <>4__this;

			private int <version>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				LobbyCultivate_SmallItem lobbyCultivate_SmallItem = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 5 : 2);
					UIAnimationAdapter uIAnimationAdapter = default;
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 4:
							((UIAnimationAdapter)(uIAnimationAdapter)).Stop((string)("UI_Item_Click_Pressed"));
							lobbyCultivate_SmallItem.m_PlayingClick = (byte)(1) != 0;
							<version>5__2 = (lobbyCultivate_SmallItem.m_ClickVersion += 1);
							eTTask = ((ETTask)(((UIAnimationAdapter)(uIAnimationAdapter)).PlayByCustomAnimEvent((string)("ClickPressed")))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_011e;
						case 0:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							lobbyCultivate_SmallItem.m_PlayingClick = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							((LobbyCultivate_SmallItem)(lobbyCultivate_SmallItem)).RefreshPointerAnimation();
							break;
						default:
							uIAnimationAdapter = ((LobbyCultivate_SmallItemBase)(lobbyCultivate_SmallItem)).u_ComLobbyCultivate_SmallItemUIAnimationAdapter;
							if ((UnityEngine.Object)(uIAnimationAdapter) == (UnityEngine.Object)(null))
							{
								break;
							}
							num2 = 3;
							continue;
						case 3:
							if (!((Behaviour)(uIAnimationAdapter)).isActiveAndEnabled)
							{
								break;
							}
							num2 = 4;
							continue;
						case 6:
							((ETTask)(eTTask)).GetResult();
							if (<version>5__2 == lobbyCultivate_SmallItem.m_ClickVersion)
							{
								num2 = 1;
								continue;
							}
							break;
						case 5:
							{
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_011e;
							}
							IL_011e:
							num2 = 6;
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
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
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
		private struct <PlayShow>d__19 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public LobbyCultivate_SmallItem <>4__this;

			private UIAnimationAdapter <adapter>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				LobbyCultivate_SmallItem lobbyCultivate_SmallItem = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 5 : 6);
					ETTask eTTask = default;
					string text = default;
					while (true)
					{
						switch (num2)
						{
						case 4:
							eTTask = ((ETTask)(((UIAnimationAdapter)(<adapter>5__2)).Play((string)(text), (((byte)(1))) != 0, (((UIAnimationAdapter)(<adapter>5__2)).GetPlayDelayFrame((UIAnimationAdapter.UIAnimEvent)(0), (0))), (((byte)(1))) != 0, (0), (ETCancellationToken)(null), (1913848805), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_01df;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 3:
							if (!((GameObject)(lobbyCultivate_SmallItem.OwnerGameObject)).activeSelf)
							{
								break;
							}
							num2 = 2;
							continue;
						case 6:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01df;
						default:
							<adapter>5__2 = ((LobbyCultivate_SmallItemBase)(lobbyCultivate_SmallItem)).u_ComLobbyCultivate_SmallItemUIAnimationAdapter;
							if ((UnityEngine.Object)(<adapter>5__2) == (UnityEngine.Object)(null))
							{
								break;
							}
							num2 = 3;
							continue;
						case 2:
							text = "UI_Item_Record_Show";
							if (((LobbyCultivate_SmallItem)(lobbyCultivate_SmallItem)).IsSystemUnlocked())
							{
								text = "UI_Item_Record_Unlock_Show";
							}
							num2 = 4;
							continue;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								((ETTask)(((UIAnimationAdapter)(<adapter>5__2)).Play((string)("UI_Item_Record_Loop"), (((byte)(1))) != 0, (ExprUtility.Multiply((-1691519837), (0))), (((byte)(0))) != 0, (0), (ETCancellationToken)(null), (1913848805), (((byte)(0))) != 0))).Coroutine();
								break;
							}
							IL_01df:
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
					<>1__state = -2;
					<adapter>5__2 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<adapter>5__2 = null;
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

		private const string ClipUnlockShow = "UI_Item_Record_Unlock_Show";

		private const string ClipLockShow = "UI_Item_Record_Show";

		private const string ClipLoop = "UI_Item_Record_Loop";

		private ESystemType m_SystemType;

		private Func<ETTask> m_OnClick;

		private bool m_HasData;

		private bool m_PointerInside;

		private bool m_PlayingClick;

		private int m_ClickVersion;

		private bool m_RedDotHiddenByLock;

		protected override void Initialize()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					((CEdgeDetect)(((LobbyCultivate_SmallItemBase)(this)).u_ComLobbyCultivate_SmallItemCEdgeDetect)).SetInteract((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					((CEdgeDetect)(((LobbyCultivate_SmallItemBase)(this)).u_ComLobbyCultivate_SmallItemCEdgeDetect)).OnEnterArea += (System.Action)(new System.Action(OnPointerEnter));
					((CEdgeDetect)(((LobbyCultivate_SmallItemBase)(this)).u_ComLobbyCultivate_SmallItemCEdgeDetect)).OnExitArea += (System.Action)(new System.Action(OnPointerExit));
					return;
				}
				if ((UnityEngine.Object)(((LobbyCultivate_SmallItemBase)(this)).u_ComLobbyCultivate_SmallItemCEdgeDetect) != (UnityEngine.Object)(null))
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		protected override void Start()
		{
		}

		protected override void OnEnable()
		{
		}

		protected override void OnDisable()
		{
			((LobbyCultivate_SmallItem)(this)).ResetClickAnimation();
		}

		protected override void OnDestroy()
		{
						goto __obf_state_558_default;
			__obf_state_558_default:
				if ((UnityEngine.Object)(((LobbyCultivate_SmallItemBase)(this)).u_ComLobbyCultivate_SmallItemCEdgeDetect) != (UnityEngine.Object)(null))
				{
					goto __obf_state_558_1;
				}
				goto IL_0034;
			__obf_state_558_1:
				((CEdgeDetect)(((LobbyCultivate_SmallItemBase)(this)).u_ComLobbyCultivate_SmallItemCEdgeDetect)).OnEnterArea -= (System.Action)(new System.Action(OnPointerEnter));
				((CEdgeDetect)(((LobbyCultivate_SmallItemBase)(this)).u_ComLobbyCultivate_SmallItemCEdgeDetect)).OnExitArea -= (System.Action)(new System.Action(OnPointerExit));
				goto IL_0034;
			__obf_state_558_0:
				{
					((LobbyCultivate_SmallItem)(this)).ResetClickAnimation();
					m_OnClick = null;
					return;
				}
			IL_0034:
				goto __obf_state_558_0;


		}

		[AsyncStateMachine(typeof(<OnEventClickAction>d__15))]
		protected unsafe override ETTask OnEventClickAction()
		{
			<OnEventClickAction>d__15 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public void SetData(ESystemType systemType, EMemory style, Func<ETTask> onClick)
		{
			m_SystemType = systemType;
			m_OnClick = onClick;
			m_HasData = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
			((LobbyCultivate_SmallItemBase)(this)).ApplyStateMemory((LobbyCultivate_SmallItemBase.EMemory)((int)style));
			((LobbyCultivate_SmallItem)(this)).RefreshText();
			((LobbyCultivate_SmallItem)(this)).RefreshState();
		}

		public void RefreshState()
		{
			int num = 1;
			bool flag = default;
			ESystemEntryStatus eSystemEntryStatus = default;
			SystemEntryComponent systemEntryComponent = default;
			int num3 = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 7:
					flag = ((LobbyCultivate_SmallItem)(this)).IsSystemUnlocked();
					((LobbyCultivate_SmallItem)(this)).RefreshRedDotVisibility(((flag ? ((byte)1) : ((byte)0))) != 0);
					num = ((eSystemEntryStatus != (ESystemEntryStatus)2) ? 5 : 9);
					break;
				case 5:
					num2 = (((flag ? 1 : 0) == 0) ? 1 : 0);
					goto IL_01cb;
				case 6:
					systemEntryComponent = ((Entity)(YIUIComponent.ClientScene)).SystemEntryComp();
					num = ((systemEntryComponent != null) ? 2 : 0);
					break;
				case 2:
				{
					eSystemEntryStatus = ((SystemEntryComponent)(systemEntryComponent)).GetSystemEntryStatus((ESystemType)((int)m_SystemType));
					((LobbyCultivate_SmallItem)(this)).SetClickAnimationInteract((((eSystemEntryStatus == (ESystemEntryStatus)(0)) ? ((byte)1) : ((byte)0))) != 0);
					bool flag2 = ((eSystemEntryStatus == (ESystemEntryStatus)(1)) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));
					((GameObject)(OwnerGameObject)).SetActive(((flag2 ? ((byte)1) : ((byte)0))) != 0);
					if (flag2)
					{
						num = 7;
						break;
					}
					return;
				}
				case 3:
					num = ((num3 != 0) ? 4 : 8);
					break;
				default:
					if (!m_HasData)
					{
						return;
					}
					num = 6;
					break;
				case 4:
					((LobbyCultivate_SmallItemBase)(this)).ApplyStateLock((LobbyCultivate_SmallItemBase.ELock)(1));
					return;
				case 9:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_01cb;
				case 0:
					((LobbyCultivate_SmallItem)(this)).SetClickAnimationInteract((((byte)(0))) != 0);
					Log.Error((string)("[LobbyCultivate][SmallItem] SystemEntryComp 为空，无法刷新入口状态"));
					return;
				case 8:
					{
						((LobbyCultivate_SmallItemBase)(this)).ApplyStateLock((LobbyCultivate_SmallItemBase.ELock)(0));
						return;
					}
					IL_01cb:
					num3 = num2;
					num = 3;
					break;
				}
			}
		}

		private void RefreshRedDotVisibility(bool unlocked)
		{
						goto __obf_state_559_default;
			__obf_state_559_default:
				if ((UnityEngine.Object)(((LobbyCultivate_SmallItemBase)(this)).u_ComItem_RedPointUIAnimationAdapter) == (UnityEngine.Object)(null))
				{
					return;
				}
				if (!unlocked)
				{
					goto __obf_state_559_1;
				}
				goto IL_0048;
			__obf_state_559_0:
				m_RedDotHiddenByLock = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				((GameObject)(((UnityEngine.Component)(((LobbyCultivate_SmallItemBase)(this)).u_ComItem_RedPointUIAnimationAdapter)).gameObject)).SetActive((((byte)(0))) != 0);
				return;
			__obf_state_559_4:
				m_RedDotHiddenByLock = (byte)(0) != 0;
				((GameObject)(((UnityEngine.Component)(((LobbyCultivate_SmallItemBase)(this)).u_ComItem_RedPointUIAnimationAdapter)).gameObject)).SetActive((((byte)(1))) != 0);
				return;
			__obf_state_559_1:
				if (((GameObject)(((UnityEngine.Component)(((LobbyCultivate_SmallItemBase)(this)).u_ComItem_RedPointUIAnimationAdapter)).gameObject)).activeSelf)
				{
					goto __obf_state_559_0;
				}
				goto IL_0048;
			__obf_state_559_3:
				{
					if (m_RedDotHiddenByLock)
					{
						goto __obf_state_559_4;
					}
					return;
				}
			IL_0048:
				if (unlocked)
				{
					goto __obf_state_559_3;
				}
				return;


		}

		[AsyncStateMachine(typeof(<PlayShow>d__19))]
		public unsafe ETTask PlayShow()
		{
			<PlayShow>d__19 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void SetClickAnimationInteract(bool interact)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(((LobbyCultivate_SmallItemBase)(this)).u_ComLobbyCultivate_SmallItemCEdgeDetect) != (UnityEngine.Object)(null))
					{
						num = 0;
						continue;
					}
					break;
				case 1:
					((LobbyCultivate_SmallItem)(this)).ResetClickAnimation();
					return;
				case 0:
					((CEdgeDetect)(((LobbyCultivate_SmallItemBase)(this)).u_ComLobbyCultivate_SmallItemCEdgeDetect)).SetInteract(((interact ? ((byte)1) : ((byte)0))) != 0);
					break;
				}
				if (!interact)
				{
					num = 1;
					continue;
				}
				break;
			}
		}

		private void OnPointerEnter()
		{
			((LobbyCultivate_SmallItem)(this)).SetPointerInside((((byte)(1))) != 0);
		}

		private void OnPointerExit()
		{
			((LobbyCultivate_SmallItem)(this)).SetPointerInside((((byte)(0))) != 0);
		}

		private void SetPointerInside(bool inside)
		{
			m_PointerInside = inside;
			((LobbyCultivate_SmallItem)(this)).RefreshPointerAnimation();
		}

		private void RefreshPointerAnimation()
		{
			int num = 3;
			UIAnimationAdapter uIAnimationAdapter = default;
			UIAnimationAdapter uIAnimationAdapter4 = default;
			UIAnimationAdapter uIAnimationAdapter2 = default;
			object obj = default;
			while (true)
			{
				UIAnimationAdapter uIAnimationAdapter5;
				string text;
				switch (num)
				{
				case 4:
					if ((UnityEngine.Object)(uIAnimationAdapter) != (UnityEngine.Object)(null))
					{
						num = 2;
						break;
					}
					return;
				case 0:
					uIAnimationAdapter5 = uIAnimationAdapter4;
					text = "ClickNormal";
					goto IL_00ce;
				case 6:
					((ETTask)(((UIAnimationAdapter)(uIAnimationAdapter2)).PlayByCustomAnimEvent((string)(obj)))).Coroutine();
					return;
				case 2:
					if (((Behaviour)(uIAnimationAdapter)).isActiveAndEnabled)
					{
						num = 1;
						break;
					}
					return;
				case 5:
					uIAnimationAdapter5 = uIAnimationAdapter4;
					text = "ClickHighlighted";
					goto IL_00ce;
				case 1:
				{
					UIAnimationAdapter uIAnimationAdapter3 = uIAnimationAdapter;
					if (!m_PointerInside)
					{
						uIAnimationAdapter4 = uIAnimationAdapter3;
						num = 0;
					}
					else
					{
						uIAnimationAdapter4 = uIAnimationAdapter3;
						num = 5;
					}
					break;
				}
				default:
					{
						uIAnimationAdapter = ((LobbyCultivate_SmallItemBase)(this)).u_ComLobbyCultivate_SmallItemUIAnimationAdapter;
						if (!m_PlayingClick)
						{
							num = 4;
							break;
						}
						return;
					}
					IL_00ce:
					obj = text;
					uIAnimationAdapter2 = uIAnimationAdapter5;
					num = 6;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<PlayClickAnimation>d__25))]
		private unsafe ETTask PlayClickAnimation()
		{
			<PlayClickAnimation>d__25 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void ResetClickAnimation()
		{
			UIAnimationAdapter uIAnimationAdapter = default;
						goto __obf_state_560_default;
			__obf_state_560_1:
				if ((UnityEngine.Object)(((LobbyCultivate_SmallItemBase)(this)).u_ComUI_ClickCanvasGroup) != (UnityEngine.Object)(null))
				{
					goto __obf_state_560_3;
				}
				return;
			__obf_state_560_3:
				((CanvasGroup)(((LobbyCultivate_SmallItemBase)(this)).u_ComUI_ClickCanvasGroup)).alpha = (1913848805);
				return;
			__obf_state_560_2:
				((UIAnimationAdapter)(uIAnimationAdapter)).Stop((string)("UI_Item_Click_Highlighted"));
				((UIAnimationAdapter)(uIAnimationAdapter)).Stop((string)("UI_Item_Click_Pressed"));
				((UIAnimationAdapter)(uIAnimationAdapter)).Stop((string)("UI_Item_Click_Normal"));
				goto IL_005d;
			__obf_state_560_default:
				{
					m_ClickVersion = ExprUtility.Add((m_ClickVersion), (1));
					m_PlayingClick = (byte)(0) != 0;
					m_PointerInside = (byte)(0) != 0;
					uIAnimationAdapter = ((LobbyCultivate_SmallItemBase)(this)).u_ComLobbyCultivate_SmallItemUIAnimationAdapter;
					if ((UnityEngine.Object)(uIAnimationAdapter) != (UnityEngine.Object)(null))
					{
						goto __obf_state_560_2;
					}
					goto IL_005d;
				}
			IL_005d:
				goto __obf_state_560_1;


		}

		private void RefreshText()
		{
			int num = 1;
			CSystemOpenConf cSystemOpenConf = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					Log.Error((string)(ZString.Concat((string)("[LobbyCultivate][SmallItem] 系统开放配置不存在 SystemType="), (string)(m_SystemType.ToString()))));
					return;
				case 3:
					if ((UnityEngine.Object)(((LobbyCultivate_SmallItemBase)(this)).u_ComTxt_TitleTextMeshProUGUI) != (UnityEngine.Object)(null))
					{
						num = 5;
						break;
					}
					goto IL_00eb;
				case 0:
					((TMP_Text)(((LobbyCultivate_SmallItemBase)(this)).u_ComTxt_Tip_ExplanationTextMeshProUGUI)).text = (string)(Lang.GetText((((CSystemOpenConf)(cSystemOpenConf)).DescTextID), (((byte)(0))) != 0));
					return;
				default:
					cSystemOpenConf = ((TbSystemOpenConf)(((Tables)(CfgManager.tables)).TbSystemOpenConf)).GetOrDefault((ESystemType)((int)m_SystemType));
					num = ((cSystemOpenConf == null) ? 2 : 3);
					break;
				case 4:
					if ((UnityEngine.Object)(((LobbyCultivate_SmallItemBase)(this)).u_ComTxt_Tip_ExplanationTextMeshProUGUI) != (UnityEngine.Object)(null))
					{
						num = 0;
						break;
					}
					return;
				case 5:
					{
						((TMP_Text)(((LobbyCultivate_SmallItemBase)(this)).u_ComTxt_TitleTextMeshProUGUI)).text = (string)(Lang.GetText((((CSystemOpenConf)(cSystemOpenConf)).NameTextID), (((byte)(0))) != 0));
						goto IL_00eb;
					}
					IL_00eb:
					num = 4;
					break;
				}
			}
		}

		private bool IsSystemUnlocked()
		{
			int num = 2;
			FunctionUnlockComponent functionUnlockComponent = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					return ((FunctionUnlockComponent)(functionUnlockComponent)).IsSystemUnlocked((ESystemType)((int)m_SystemType));
				}
				functionUnlockComponent = ((Entity)(YIUIComponent.ClientScene)).FunctionUnlockComp();
				num = ((functionUnlockComponent == null) ? 0 : 1);
			}
		}

		private void ShowLockTips()
		{
			int num = 1;
			CSystemUnlockConf cSystemUnlockConf = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					Log.Error((string)(ZString.Concat((string)("[LobbyCultivate][SmallItem] 系统解锁配置不存在 SystemType="), (string)(m_SystemType.ToString()))));
					return;
				default:
					cSystemUnlockConf = ((TbSystemUnlockConf)(((Tables)(CfgManager.tables)).TbSystemUnlockConf)).GetOrDefault((ESystemType)((int)m_SystemType));
					num = ((cSystemUnlockConf == null) ? 0 : 2);
					break;
				case 2:
				{
					string text = Lang.GetText((((CSystemUnlockConf)(cSystemUnlockConf)).LockTextID), (((byte)(0))) != 0);
					int num2 = ExprUtility.Multiply((-1691519837), (0));
					int num3 = 0;
					TraceRt.ViewEnter((474613375));
					UIHelper.ShowTips((string)(text), (TipsMode)(num2), (num3));
					TraceRt.ViewExit();
					return;
				}
				}
			}
		}
	}
}
