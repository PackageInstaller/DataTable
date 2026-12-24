namespace VGame.YIUI.CultivationMenuMain
{
	[PanelEvent]
	public sealed class CultivationMenuMainPanel : CultivationMenuMainPanelBase
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <DefaultHomeAction>d__13 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num == 0) ? 2 : 0);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_013a;
						default:
						{
							ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
							Scene clientScene = YIUIComponent.ClientScene;
							TraceRt.ViewEnter((528026491));
							((ET.EventSystem)(eventSystem)).Publish((Scene)(clientScene), (default));
							TraceRt.ViewExit();
							Scene clientScene2 = YIUIComponent.ClientScene;
							TraceRt.ViewEnter((282273945));
							ETTask eTTask2 = SystemDomainChangeHelper.GotoLobbyAsync((Scene)(clientScene2), (string)(""));
							TraceRt.ViewExit();
							eTTask = ((ETTask)(eTTask2)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_013a;
						}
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
							IL_013a:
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnOpen>d__5 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 0 : 1);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00a1;
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_00a1;
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								flag = (byte)(1) != 0;
								break;
							}
							IL_00a1:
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
					((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult(((flag ? ((byte)1) : ((byte)0))) != 0);
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OpenStoryRecapFromCurrentScriptAsync>d__18 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CultivationMenuMainPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivationMenuMainPanel cultivationMenuMainPanel = <>4__this;
				try
				{
					if (num == 0)
					{
						goto IL_014e;
					}
					int num2 = 3;
					int num5 = default;
					while (true)
					{
						switch (num2)
						{
						default:
							if (cultivationMenuMainPanel._openingPlotRecap)
							{
								goto end_IL_0037;
							}
							num2 = 2;
							continue;
						case 0:
							cultivationMenuMainPanel._openingPlotRecap = (byte)(1) != 0;
							break;
						case 2:
							num5 = ((CultivationComponent)(((Entity)(YIUIComponent.ClientScene)).CultivationComp())).GetScriptID((((byte)(1))) != 0);
							num2 = ((num5 > 0) ? 0 : 1);
							continue;
						case 1:
						{
							string text = Lang.GetText((cultivationMenuMainPanel._tipsTextId), (((byte)(0))) != 0);
							int num3 = ExprUtility.Multiply((-1691519837), (0));
							int num4 = 0;
							TraceRt.ViewEnter((507302063));
							UIHelper.ShowTips((string)(text), (TipsMode)(num3), (num4));
							TraceRt.ViewExit();
							goto end_IL_0037;
						}
						}
						goto IL_014e;
						continue;
						end_IL_0037:
						break;
					}
					goto end_IL_002b;
					IL_014e:
					try
					{
						num2 = ((num == 0) ? 3 : 1);
						PlotRecapComponent plotRecapComponent2 = default;
						ETTask eTTask = default;
						while (true)
						{
							switch (num2)
							{
							case 4:
								num2 = 5;
								continue;
							case 6:
								((PlotRecapComponent)(plotRecapComponent2)).SetPendingOssEnterChannel((EOssPlotRecapEnterChannel)(3));
								goto case 4;
							case 0:
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 5:
								eTTask = ((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<PlotRecapPanel, int, Cfg.Cultivation.EScriptType>((num5), (Cfg.Cultivation.EScriptType)(1), (EWindowOpenOption)(0)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 0;
									continue;
								}
								goto IL_0240;
							default:
							{
								PlotRecapComponent plotRecapComponent = ((Entity)(YIUIComponent.ClientScene)).PlotRecapComp();
								if (plotRecapComponent == null)
								{
									plotRecapComponent2 = plotRecapComponent;
									num2 = 4;
								}
								else
								{
									plotRecapComponent2 = plotRecapComponent;
									num2 = 6;
								}
								continue;
							}
							case 3:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0240;
							case 2:
								{
									((ETTask)(eTTask)).GetResult();
									break;
								}
								IL_0240:
								num2 = 2;
								continue;
							}
							break;
						}
					}
					finally
					{
						num2 = 0;
						while (true)
						{
							switch (num2)
							{
							default:
								if (num < 0)
								{
									goto IL_02f8;
								}
								break;
							case 1:
								cultivationMenuMainPanel._openingPlotRecap = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
								break;
							}
							break;
							IL_02f8:
							num2 = 1;
						}
					}
					end_IL_002b:;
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

		private readonly int _tipsTextId = 301003;

		private bool _openingPlotRecap;

		protected override void Initialize()
		{
			switch (0)
			{
			}
			((Btn_Common_Big)(((CultivationMenuMainPanelBase)(this)).u_UIBtn_Back)).SetBtnAction((UnityAction)(new UnityAction(ClosePanel)));
			((CultivationMenuMainPanel)(this)).InitText();
			((CultivationMenuMainPanel)(this)).InitMenuBtns();
			List<Item_MenuMainBtn>.Enumerator enumerator = ((CultivationMenuMainPanelBase)(this)).Item_MenuMainBtnList.GetEnumerator();
			try
			{
				UIButton uIButton = default;
				while (true)
				{
					IL_007e:
					int num = 2;
					while (true)
					{
						switch (num)
						{
						case 1:
							uIButton.btnAudioId = 30014;
							break;
						default:
							uIButton = ((UnityEngine.Component)(enumerator.Current.OwnerRectTransform)).GetComponentInChildren<UIButton>();
							if ((UnityEngine.Object)(uIButton) != (UnityEngine.Object)(null))
							{
								num = 1;
								continue;
							}
							break;
						case 2:
							if (!enumerator.MoveNext())
							{
								goto end_IL_006a;
							}
							num = 0;
							continue;
						}
						goto IL_007e;
						continue;
						end_IL_006a:
						break;
					}
					break;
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
			switch (0)
			{
			}
			((Btn_Common_Big)(((CultivationMenuMainPanelBase)(this)).u_UIBtn_Back)).SetBtnAudio((9999));
		}

		protected override void OnEnable()
		{
			((CultivationMenuMainPanel)(this)).RefreshSubMenuBtnActive();
			((CultivationMenuMainPanel)(this)).RefreshMainMenuBtnActive();
		}

		protected override void OnDestroy()
		{
			((Btn_Common_Big)(((CultivationMenuMainPanelBase)(this)).u_UIBtn_Back)).RemoveBtnAction((UnityAction)(new UnityAction(ClosePanel)));
		}

		[AsyncStateMachine(typeof(<OnOpen>d__5))]
		protected unsafe override ETTask<bool> OnOpen()
		{
			<OnOpen>d__5 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void OnOpenTweenStart()
		{
			((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30038), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (GameObject)(null), (-1));
			((BasePanel)(this)).OnOpenTweenStart();
		}

		protected override void OnCloseTweenStart()
		{
			((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30039), (HashSet<ulong>)(null), ((ulong)ExprUtility.Multiply((-1691519837), (0))), (((byte)(0))) != 0, (GameObject)(null), (-1));
			((BasePanel)(this)).OnCloseTweenStart();
		}

		private void InitText()
		{
			((TMP_Text)(((CultivationMenuMainPanelBase)(this)).u_ComTxt_MenuTitle)).text = (string)(Lang.GetText((ExprUtility.Add((-664155580), (664455719))), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0));
			((TMP_Text)(((CultivationMenuMainPanelBase)(this)).u_ComTxt_MenuLeague)).text = (string)(Lang.GetText((300140), (((byte)(0))) != 0));
			((TMP_Text)(((CultivationMenuMainPanelBase)(this)).u_ComTxt_MenuInfo)).text = (string)(Lang.GetText((300141), (((byte)(0))) != 0));
			((Btn_Common_Big)(((CultivationMenuMainPanelBase)(this)).u_UIBtn_Back)).SetBtnName((string)(Lang.GetText((ExprUtility.Xor((1638539404), (1638839551))), (((byte)(0))) != 0)));
		}

		private void InitMenuBtns()
		{
			((Item_MenuMainBtn)(((CultivationMenuMainPanelBase)(this)).u_UIBtn_Menu_Back)).SetData((string)(Lang.GetText((300142), (((byte)(0))) != 0)), (System.Action)(new System.Action(OnEventGoHomeAction)), (Item_MenuMainBtnBase.EBtnColor)(0));
			((Item_MenuMainBtn)(((CultivationMenuMainPanelBase)(this)).u_UIBtn_Menu_GiveUp)).SetData((string)(Lang.GetText((300143), (((byte)(0))) != 0)), (System.Action)(new System.Action(OnEventBackOutAction)), (Item_MenuMainBtnBase.EBtnColor)(ExprUtility.Xor((-2097817526), (-2097817525))));
			((Item_MenuSubBtn)(((CultivationMenuMainPanelBase)(this)).u_UIBtn_SubMenu_Story)).SetData((string)(Lang.GetText((300144), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0)), (System.Action)(new System.Action(OnEventStoryRecapAction)), (Item_MenuSubBtnBase.EBtnColor)(2));
		}

		private void RefreshSubMenuBtnActive()
		{
			int num = 0;
			cfg.Cultivation.EScriptType eScriptType = default;
			int num2 = default;
			while (true)
			{
				int num4;
				switch (num)
				{
				case 3:
					num4 = ((((eScriptType == (cfg.Cultivation.EScriptType)(1)) ? 1 : 0) == 0) ? 1 : 0);
					goto IL_00b0;
				case 1:
					num4 = 1;
					goto IL_00b0;
				default:
				{
					int num3 = ((CultivationComponent)(((Entity)(YIUIComponent.ClientScene)).CultivationComp())).GetScriptID((((byte)(1))) != 0);
					eScriptType = ((CultivationComponent)(((Entity)(YIUIComponent.ClientScene)).CultivationComp())).GetScriptType();
					num = ((num3 <= 0) ? 1 : 3);
					break;
				}
				case 2:
					{
						bool flag = (byte)num2 != 0;
						bool flag2 = flag;
						((UIBase)(((CultivationMenuMainPanelBase)(this)).u_UIBtn_SubMenu_Story)).SetActive(((((flag ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0))) ? ((byte)1) : ((byte)0))) != 0);
						((GameObject)(((UnityEngine.Component)(((CultivationMenuMainPanelBase)(this)).u_ComMenuTitle_2UIAnimationAdapter)).gameObject)).SetActive(((((flag2 ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0);
						return;
					}
					IL_00b0:
					num2 = num4;
					num = 2;
					break;
				}
			}
		}

		private void RefreshMainMenuBtnActive()
		{
			((UIBase)(((CultivationMenuMainPanelBase)(this)).u_UIBtn_Menu_GiveUp)).SetActive((((byte)(0))) != 0);
			bool flag = CultivationCancelPopupUtil.CanAbandonAsync();
			((UIBase)(((CultivationMenuMainPanelBase)(this)).u_UIBtn_Menu_GiveUp)).SetActive(((flag ? ((byte)1) : ((byte)0))) != 0);
		}

		protected override void OnEventCloseMenuAction()
		{
			((BasePanel)(this)).Close((((byte)(1))) != 0, (((byte)(0))) != 0, (EWindowCloseOption)(ExprUtility.Multiply((-1691519837), (0))));
		}

		[AsyncStateMachine(typeof(<DefaultHomeAction>d__13))]
		private unsafe ETTask DefaultHomeAction()
		{
			<DefaultHomeAction>d__13 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void OnEventBackOutAction()
		{
			((ETTask)(CultivationCancelPopupUtil.ShowAbandonConfirmPopupAsync((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0))).Coroutine();
			((BasePanel)(this)).Close((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (((byte)(0))) != 0, (EWindowCloseOption)(0));
			ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
			Scene clientScene = YIUIComponent.ClientScene;
			TraceRt.ViewEnter((120432229));
			((ET.EventSystem)(eventSystem)).Publish((Scene)(clientScene), (default));
			TraceRt.ViewExit();
		}

		private void OnEventGoHomeAction()
		{
			((ETTask)(((CultivationMenuMainPanel)(this)).DefaultHomeAction())).Coroutine();
		}

		private void OnEventStoryRecapAction()
		{
			((ETTask)(((CultivationMenuMainPanel)(this)).OpenStoryRecapFromCurrentScriptAsync())).Coroutine();
		}

		private void ClosePanel()
		{
			((BasePanel)(this)).Close((((byte)(1))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (EWindowCloseOption)(ExprUtility.Multiply((-1691519837), (0))));
		}

		[AsyncStateMachine(typeof(<OpenStoryRecapFromCurrentScriptAsync>d__18))]
		private unsafe ETTask OpenStoryRecapFromCurrentScriptAsync()
		{
			<OpenStoryRecapFromCurrentScriptAsync>d__18 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
