namespace VGame.YIUI.BoardEditorPanel
{
	[PanelEvent]
	public sealed class BoardEditorPanelPanel : BoardEditorPanelPanelBase, IYIUIOpen<TeamSaveData, int, VGame.Battle.Model.TeamExtraBuildData, eBoardEditorOpenMode, string>, IYIUIOpen, IYIUIOpen<TeamSaveData, int, VGame.Battle.Model.TeamExtraBuildData, eBoardEditorOpenMode, BoardEditorRegionIconContext>
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <CloseTacticPanel_Async>d__53 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public BoardEditorPanelPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				BoardEditorPanelPanel boardEditorPanelPanel = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 3 : 2);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							((UnityEventBase)(((Button)(((BoardEditorPanelPanelBase)(boardEditorPanelPanel)).u_ComTipsRootButton)).onClick)).RemoveAllListeners();
							eTTask = ((ETTask)(((StrategyDetailsTips)(((BoardEditorPanelPanelBase)(boardEditorPanelPanel)).u_UIStrategyDetailsTips)).CloseAnime())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_0050;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0050;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								((GameObject)(((UnityEngine.Component)(((BoardEditorPanelPanelBase)(boardEditorPanelPanel)).u_ComTipsRootButton)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
								((GameObject)(((UnityEngine.Component)(((BoardEditorPanelPanelBase)(boardEditorPanelPanel)).u_ComTips_StrategyDetailsRectTransform)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
								break;
							}
							IL_0050:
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
		private struct <DoClose>d__29 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public BoardEditorPanelPanel <>4__this;

			private PanelMgr <panelMgr>5__2;

			private int? <blockCode>5__3;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				BoardEditorPanelPanel boardEditorPanelPanel = <>4__this;
				try
				{
					int num2 = 2;
					ref <DoClose>d__29 reference = default;
					EventDispatcherComponent eventDispatcherComponent2 = default;
					ref <DoClose>d__29 reference3 = default;
					int? num4 = default;
					while (true)
					{
						ref <DoClose>d__29 reference2;
						int? num3;
						switch (num2)
						{
						case 4:
							((LogicTimerComponent)(ET.Singleton<LogicTimerComponent>.Instance)).Remove(ref boardEditorPanelPanel.GuideTimer);
							goto IL_009c;
						case 1:
							reference2 = ref reference;
							num3 = ((PanelMgr)(<panelMgr>5__2)).BanLayerOptionForever();
							goto IL_019e;
						case 6:
							reference2 = ref reference;
							num3 = null;
							goto IL_019e;
						default:
							if ((uint)num > (uint)ExprUtility.Xor((-2097817526), (-2097817525)))
							{
								num2 = 7;
								continue;
							}
							break;
						case 9:
							((EventDispatcherComponent)(eventDispatcherComponent2)).FireEvent((default));
							goto case 5;
						case 8:
							if (boardEditorPanelPanel.GuideTimer != 0L)
							{
								num2 = 4;
								continue;
							}
							goto IL_009c;
						case 7:
						{
							<panelMgr>5__2 = boardEditorPanelPanel.m_PanelMgr;
							EventDispatcherComponent eventDispatcherComponent = ((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>();
							if (eventDispatcherComponent == null)
							{
								eventDispatcherComponent2 = eventDispatcherComponent;
								num2 = 5;
							}
							else
							{
								eventDispatcherComponent2 = eventDispatcherComponent;
								num2 = 9;
							}
							continue;
						}
						case 3:
							reference3.<blockCode>5__3 = num4;
							break;
						case 5:
							num2 = 8;
							continue;
						case 0:
							{
								boardEditorPanelPanel.GuideTimer = -1;
								if (!boardEditorPanelPanel.bNeedGuide)
								{
									reference = ref this;
									num2 = 6;
								}
								else
								{
									reference = ref this;
									num2 = 1;
								}
								continue;
							}
							IL_009c:
							num2 = 0;
							continue;
							IL_019e:
							num4 = num3;
							reference3 = ref reference2;
							num2 = 3;
							continue;
						}
						break;
					}
					try
					{
						num2 = ((num == 0) ? 3 : 6);
						ETTask eTTask = default;
						PVPArenaComponent pVPArenaComponent = default;
						while (true)
						{
							switch (num2)
							{
							case 10:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_02b0;
							case 8:
								num = (<>1__state = 1);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 3:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_02a4;
							case 5:
								((ETTask)(eTTask)).GetResult();
								goto end_IL_01bb;
							default:
								num2 = ((num != ExprUtility.Xor((-2097817526), (-2097817525))) ? 2 : 10);
								break;
							case 9:
								eTTask = ((ETTask)(((PanelMgr)(<panelMgr>5__2)).OpenPanelAsync<PVPTreasureChestPanel>((EWindowOpenOption)(ExprUtility.Multiply((-1691519837), (0)))))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 4;
									break;
								}
								goto IL_02a4;
							case 0:
							{
								bool flag = GuideTriggerService.RunningGuideId == 2000031;
								eTTask = ((ETTask)(((BasePanel)(boardEditorPanelPanel)).CloseAsync((((byte)(1))) != 0, ((flag ? ((byte)1) : ((byte)0))) != 0, (EWindowCloseOption)(0)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 8;
									break;
								}
								goto IL_02b0;
							}
							case 2:
								pVPArenaComponent = ((Entity)(YIUIComponent.ClientScene)).PVPArenaComp();
								if (pVPArenaComponent != null)
								{
									num2 = 1;
									break;
								}
								goto IL_024c;
							case 7:
								((ETTask)(eTTask)).GetResult();
								((BasePanel)(boardEditorPanelPanel)).Close((((byte)(1))) != 0, (((byte)(0))) != 0, (EWindowCloseOption)(ExprUtility.Multiply((-1691519837), (0))));
								goto end_IL_01bb;
							case 1:
								if (((PVPArenaComponent)(pVPArenaComponent)).IsPVPMain())
								{
									num2 = 9;
									break;
								}
								goto IL_024c;
							case 4:
								{
									num = (<>1__state = 0);
									<>u__1 = eTTask;
									((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
									return;
								}
								IL_024c:
								num2 = 0;
								break;
								IL_02a4:
								num2 = 7;
								break;
								IL_02b0:
								num2 = 5;
								break;
							}
							continue;
							end_IL_01bb:
							break;
						}
					}
					finally
					{
						num2 = 2;
						while (true)
						{
							switch (num2)
							{
							case 0:
								if (<blockCode>5__3.HasValue)
								{
									num2 = 1;
									continue;
								}
								break;
							default:
								if (num < ExprUtility.Multiply((-1691519837), (0)))
								{
									num2 = 0;
									continue;
								}
								break;
							case 1:
								((PanelMgr)(<panelMgr>5__2)).RecoverLayerOptionForever((<blockCode>5__3.Value));
								break;
							}
							break;
						}
					}
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception ex2 = ex;
					<>1__state = -2;
					<panelMgr>5__2 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				<panelMgr>5__2 = null;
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
		private struct <InitBoard>d__30 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public BoardEditorPanelPanel <>4__this;

			public BoardData data;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				BoardEditorPanelPanel boardEditorPanelPanel = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 1 : 3);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0050;
						default:
							((SkillBoard)(((BoardViewItemBase)(((BoardEditorPanelPanelBase)(boardEditorPanelPanel)).u_UIBoardViewItem)).u_ComBoardSkillBoard)).ShowCoreLinksForSelection = (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0;
							((UnityEvent<ChessPiece>)(((SkillBoard)(((BoardViewItemBase)(((BoardEditorPanelPanelBase)(boardEditorPanelPanel)).u_UIBoardViewItem)).u_ComBoardSkillBoard)).OnSelectChessChange)).AddListener((UnityAction<ChessPiece>)(new UnityAction<ChessPiece>(boardEditorPanelPanel.OnBoardSelectChessChange)));
							((UnityEngine.Events.UnityEvent)(((SkillBoard)(((BoardViewItemBase)(((BoardEditorPanelPanelBase)(boardEditorPanelPanel)).u_UIBoardViewItem)).u_ComBoardSkillBoard)).OnSwitchCharacterDetailEvt)).AddListener((UnityAction)(new UnityAction(boardEditorPanelPanel.OnSwitchCharacterDetail)));
							boardEditorPanelPanel.curBoardData = data;
							((BoardEditorPanelPanelBase)(boardEditorPanelPanel)).u_UIBoardViewItem.bInOpen = (byte)(1) != 0;
							((BoardViewItem)(((BoardEditorPanelPanelBase)(boardEditorPanelPanel)).u_UIBoardViewItem)).Init((ChessBackUp)(((BoardEditorPanelPanelBase)(boardEditorPanelPanel)).u_UIChessBackUp), (FeatureList)(((BoardEditorPanelPanelBase)(boardEditorPanelPanel)).u_UIFeatureList), (Button)(((BoardEditorPanelPanelBase)(boardEditorPanelPanel)).u_ComTipsRootButton), (Image)(((BoardEditorPanelPanelBase)(boardEditorPanelPanel)).u_ComImg_StyleMaskImage));
							((UnityEngine.Events.UnityEvent)(((BoardViewItem)(((BoardEditorPanelPanelBase)(boardEditorPanelPanel)).u_UIBoardViewItem)).OnBoardBuild)).AddListener((UnityAction)(new UnityAction(boardEditorPanelPanel.OnBoardBuild)));
							((BoardViewItem)(((BoardEditorPanelPanelBase)(boardEditorPanelPanel)).u_UIBoardViewItem)).SetEmptyBtn((Button)(((BoardEditorPanelPanelBase)(boardEditorPanelPanel)).u_ComEmptyBtnYIUIButton));
							((StrategyDetailsTips)(((BoardEditorPanelPanelBase)(boardEditorPanelPanel)).u_UIStrategyDetailsTips)).Init((BoardData)(boardEditorPanelPanel.curBoardData), (BattleBuildConf)(boardEditorPanelPanel.curBattleConf), (TeamSaveData)(null), (boardEditorPanelPanel.teamId), (Action<Item_Tactic>)(null), (BoardViewItem)(((BoardEditorPanelPanelBase)(boardEditorPanelPanel)).u_UIBoardViewItem));
							eTTask = ((ETTask)(((BoardViewItem)(((BoardEditorPanelPanelBase)(boardEditorPanelPanel)).u_UIBoardViewItem)).SetData((BoardData)(boardEditorPanelPanel.curBoardData), (VGame.Battle.Model.TeamExtraBuildData)(boardEditorPanelPanel.extraData), (BattleBuildConf)(boardEditorPanelPanel.curBattleConf), (boardEditorPanelPanel.teamId), (EBoardEditeMode)(2)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_0050;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								((BoardEditorPanelPanelBase)(boardEditorPanelPanel)).u_UIBoardViewItem.bInOpen = (byte)(0) != 0;
								break;
							}
							IL_0050:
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnCloseGuideMsg>d__61 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public BoardEditorPanelPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				BoardEditorPanelPanel boardEditorPanelPanel = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 2 : 0);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 5:
							((ETTask)(eTTask)).GetResult();
							if (boardEditorPanelPanel.GuideTimer < 0)
							{
								break;
							}
							num2 = 1;
							continue;
						default:
							if (boardEditorPanelPanel.GuideTimer >= 0)
							{
								num2 = 4;
								continue;
							}
							break;
						case 4:
						{
							ETTask eTTask2 = ETTask.Create((((byte)(1))) != 0);
							boardEditorPanelPanel.GuideTimer = ((LogicTimerComponent)(ET.Singleton<LogicTimerComponent>.Instance)).NewOnceWaitTimer(((FP)(3)), (0), (eTTask2));
							eTTask = ((ETTask)(eTTask2)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_00a2;
						}
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00a2;
						case 1:
							{
								boardEditorPanelPanel.GuideTimer = ExprUtility.Multiply((-1691519837), (0));
								((BoardEditorPanelPanel)(boardEditorPanelPanel)).OnClickGuideCover();
								break;
							}
							IL_00a2:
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnCloseTween>d__28 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public BoardEditorPanelPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				BoardEditorPanelPanel boardEditorPanelPanel = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 0 : 2);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
						{
							((ETTask)(((BoardViewItem)(((BoardEditorPanelPanelBase)(boardEditorPanelPanel)).u_UIBoardViewItem)).CloseAnime())).Coroutine();
							((ETTask)(((ChessBackUp)(((BoardEditorPanelPanelBase)(boardEditorPanelPanel)).u_UIChessBackUp)).CloseAnime())).Coroutine();
							((ETTask)(((FeatureList)(((BoardEditorPanelPanelBase)(boardEditorPanelPanel)).u_UIFeatureList)).CloseAnime())).Coroutine();
							((ETTask)(((StyleViewComponent)(((BoardEditorPanelPanelBase)(boardEditorPanelPanel)).u_UIStyleViewComponent)).CloseAnime())).Coroutine();
							((Behaviour)(((BoardEditorPanelPanelBase)(boardEditorPanelPanel)).u_ComBoardEditorPanelPanelAnimator)).enabled = (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0;
							CanvasGroup canvasGroup = YIUIFramework.GameObjectExtensions.GetOrAddComponent<CanvasGroup>((GameObject)(boardEditorPanelPanel.OwnerGameObject));
							((CanvasGroup)(canvasGroup)).interactable = (((byte)(0))) != 0;
							((CanvasGroup)(canvasGroup)).blocksRaycasts = (((byte)(0))) != 0;
							eTTask = ((ETTask)(((Animator)(((BoardEditorPanelPanelBase)(boardEditorPanelPanel)).u_ComBoardEditorPanelPanelAnimator)).PlayAndWaitAnimationEnd((Animator.StringToHash((string)("Hide"))), (1913848805), (1908845755), (0)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_01ef;
						}
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01ef;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								((Behaviour)(((BoardEditorPanelPanelBase)(boardEditorPanelPanel)).u_ComBoardEditorPanelPanelAnimator)).enabled = (((byte)(0))) != 0;
								break;
							}
							IL_01ef:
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
		private struct <OnOpen>d__22 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public BoardEditorPanelPanel <>4__this;

			public TeamSaveData saveData;

			public int team;

			public VGame.Battle.Model.TeamExtraBuildData extraBuildData;

			public eBoardEditorOpenMode openMode;

			public string originPanel;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				BoardEditorPanelPanel boardEditorPanelPanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num == 0) ? 3 : 2);
					ETTask<bool> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							eTTask = ((ETTask<bool>)(((BoardEditorPanelPanel)(boardEditorPanelPanel)).OpenBoard((TeamSaveData)(saveData), (team), (VGame.Battle.Model.TeamExtraBuildData)(extraBuildData), (eBoardEditorOpenMode)((int)openMode), (string)(originPanel), (IReadOnlyDictionary<Vector2_Int, (string IconName, Color Color, int FeatureId)>)(null)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_0102;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 3:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0102;
						case 1:
							{
								flag = ((ETTask<bool>)(eTTask)).GetResult();
								break;
							}
							IL_0102:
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
		private struct <OnOpenTween>d__26 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public BoardEditorPanelPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				BoardEditorPanelPanel boardEditorPanelPanel = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 4 : 3);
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
						case 1:
							((Behaviour)(((BoardEditorPanelPanelBase)(boardEditorPanelPanel)).u_ComBoardEditorPanelPanelAnimator)).enabled = (((byte)(0))) != 0;
							goto end_IL_0034;
						case 0:
						{
							((ETTask)(eTTask)).GetResult();
							AnimatorStateInfo animatorStateInfo = ((Animator)(((BoardEditorPanelPanelBase)(boardEditorPanelPanel)).u_ComBoardEditorPanelPanelAnimator)).GetCurrentAnimatorStateInfo((0));
							if (((AnimatorStateInfo*)((nint)(&animatorStateInfo)))->shortNameHash == Animator.StringToHash((string)("Show")))
							{
								num2 = 1;
								break;
							}
							goto end_IL_0034;
						}
						default:
							((ETTask)(((BoardViewItem)(((BoardEditorPanelPanelBase)(boardEditorPanelPanel)).u_UIBoardViewItem)).ShowAnime())).Coroutine();
							((ETTask)(((ChessBackUp)(((BoardEditorPanelPanelBase)(boardEditorPanelPanel)).u_UIChessBackUp)).ShowAnime())).Coroutine();
							((ETTask)(((FeatureList)(((BoardEditorPanelPanelBase)(boardEditorPanelPanel)).u_UIFeatureList)).ShowAnime())).Coroutine();
							((Behaviour)(((BoardEditorPanelPanelBase)(boardEditorPanelPanel)).u_ComBoardEditorPanelPanelAnimator)).enabled = (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0;
							eTTask = ((ETTask)(((Animator)(((BoardEditorPanelPanelBase)(boardEditorPanelPanel)).u_ComBoardEditorPanelPanelAnimator)).PlayAndWaitAnimationEnd((Animator.StringToHash((string)("Show"))), (1913848805), (1908845755), (0)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								break;
							}
							goto IL_0054;
						case 4:
							{
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0054;
							}
							IL_0054:
							num2 = 0;
							break;
						}
						continue;
						end_IL_0034:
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
		private struct <OpenBoard>d__24 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public BoardEditorPanelPanel <>4__this;

			public string originPanel;

			public TeamSaveData saveData;

			public int team;

			public VGame.Battle.Model.TeamExtraBuildData extraBuildData;

			public IReadOnlyDictionary<Vector2_Int, (string IconName, Color Color, int FeatureId)> regionIcons;

			public eBoardEditorOpenMode openMode;

			private BoardData <boardData>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				BoardEditorPanelPanel boardEditorPanelPanel = <>4__this;
				bool flag;
				try
				{
					int num2 = num switch
					{
						0 => 26, 
						1 => 23, 
						2 => 31, 
						_ => 20, 
					};
					BoardData boardData = default;
					SkillBoard skillBoard2 = default;
					ETTask eTTask = default;
					SkillBoard skillBoard3 = default;
					BattleWorldSnapshot battleWorldSnapshot = default;
					CDungeonConf cDungeonConf = default;
					SkillBoard skillBoard5 = default;
					int? num4 = default;
					List<ChessBoardData> list = default;
					DataAnalysisComponent dataAnalysisComponent = default;
					while (true)
					{
						SkillBoard skillBoard4;
						int? num3;
						switch (num2)
						{
						case 10:
							((BoardEditorPanelPanel)(boardEditorPanelPanel)).OnClickOpenShop();
							goto IL_050e;
						case 24:
						{
							boardEditorPanelPanel.curSaveData = saveData;
							boardEditorPanelPanel.teamId = team;
							boardEditorPanelPanel.extraData = extraBuildData;
							boardEditorPanelPanel.presetSys = ((Entity)(YIUIComponent.ClientScene)).GetComponent<TeamPresetComponent>();
							((SkillBoard)(((BoardViewItemBase)(((BoardEditorPanelPanelBase)(boardEditorPanelPanel)).u_UIBoardViewItem)).u_ComBoardSkillBoard)).RegionIcons = (IReadOnlyDictionary<Vector2_Int, (string IconName, Color Color, int FeatureId)>)(regionIcons);
							TeamSaveData curSaveData = boardEditorPanelPanel.curSaveData;
							VGame.Battle.Model.TeamExtraBuildData extraData = boardEditorPanelPanel.extraData;
							TraceRt.ViewEnter((194091475));
							BoardData boardData2 = ((TeamSaveData)(curSaveData)).GetCurBoardData((VGame.Battle.Model.TeamExtraBuildData)(extraData), (BoardData)(null));
							TraceRt.ViewExit();
							<boardData>5__2 = boardData2;
							SkillBoard skillBoard6 = ((BoardViewItemBase)(((BoardEditorPanelPanelBase)(boardEditorPanelPanel)).u_UIBoardViewItem)).u_ComBoardSkillBoard;
							BoardData boardData3 = <boardData>5__2;
							if (boardData3 == null)
							{
								boardData = boardData3;
								skillBoard2 = skillBoard6;
								num2 = 17;
							}
							else
							{
								boardData = boardData3;
								skillBoard2 = skillBoard6;
								num2 = 28;
							}
							continue;
						}
						case 2:
							if (((Entity)(YIUIComponent.ClientScene)).ReflectionCardShopComp() == null)
							{
								num2 = 18;
								continue;
							}
							goto IL_04ea;
						case 18:
							openMode = (eBoardEditorOpenMode)(0);
							goto IL_04ea;
						case 31:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_09a1;
						case 11:
							if (((PlayerComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<PlayerComponent>())).bFromLogin)
							{
								num2 = 8;
								continue;
							}
							goto IL_0a41;
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 22;
								continue;
							}
							goto IL_08bd;
						case 3:
							skillBoard4 = skillBoard3;
							num3 = null;
							goto IL_0b5b;
						case 14:
						{
							((ETTask)(eTTask)).GetResult();
							((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30080), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (GameObject)(null), (-1));
							boardEditorPanelPanel.bInClosing = (byte)(0) != 0;
							((GameObject)(((BoardEditorPanelPanelBase)(boardEditorPanelPanel)).u_UIStyleViewComponent.OwnerGameObject)).SetActive((((byte)(0))) != 0);
							((GameObject)(((BoardEditorPanelPanelBase)(boardEditorPanelPanel)).u_UICardShop.OwnerGameObject)).SetActive((((byte)(0))) != 0);
							((GameObject)(((UnityEngine.Component)(((BoardEditorPanelPanelBase)(boardEditorPanelPanel)).u_ComBtn_ShopUIButton)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
							((GameObject)(((UnityEngine.Component)(((BoardEditorPanelPanelBase)(boardEditorPanelPanel)).u_ComGuideCover0UIButton)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
							Scene scene = ((Scene)(YIUIComponent.ClientScene)).CurrentScene();
							TraceRt.ViewEnter((47850491));
							BattleWorldSnapshot battleWorldSnapshot2 = BattleWorldView.Read((Scene)(scene));
							TraceRt.ViewExit();
							battleWorldSnapshot = battleWorldSnapshot2;
							if (battleWorldSnapshot != null)
							{
								num2 = 7;
								continue;
							}
							goto IL_04f6;
						}
						case 5:
							if (((CDungeonConf)(cDungeonConf)).Type == (EDungeonType)(4))
							{
								num2 = 6;
								continue;
							}
							goto IL_04f6;
						case 25:
							((GameObject)(((UnityEngine.Component)(((BoardEditorPanelPanelBase)(boardEditorPanelPanel)).u_ComBtn_ShopUIButton)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
							((GameObject)(((BoardEditorPanelPanelBase)(boardEditorPanelPanel)).u_UICardShop.OwnerGameObject)).SetActive((((byte)(0))) != 0);
							goto IL_050e;
						case 21:
						{
							SkillBoard skillBoard7 = skillBoard5;
							int? num5 = num4;
							eTTask = ((ETTask)(((SkillBoard)(skillBoard7)).PrewarmChessAsync((num5.GetValueOrDefault()), (<boardData>5__2.size.x * <boardData>5__2.size.y)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 16;
								continue;
							}
							goto IL_045c;
						}
						case 30:
							skillBoard4 = skillBoard3;
							num3 = list.Count;
							goto IL_0b5b;
						case 0:
							((StyleViewComponent)(((BoardEditorPanelPanelBase)(boardEditorPanelPanel)).u_UIStyleViewComponent)).InitSetting((((byte)(1))) != 0, (StyleViewType)(ExprUtility.Xor((-2097817526), (-2097817525))), (Button)(((BoardEditorPanelPanelBase)(boardEditorPanelPanel)).u_ComTipsRootButton), (Action<int, int>)(new Action<int, int>(boardEditorPanelPanel.OnStyleViewStyleChanged)));
							((GameObject)(((BoardEditorPanelPanelBase)(boardEditorPanelPanel)).u_UIStyleViewComponent.OwnerGameObject)).SetActive((((byte)(0))) != 0);
							((UnityEvent<StyleViewComponent.StyleViewState>)(((StyleViewComponent)(((BoardEditorPanelPanelBase)(boardEditorPanelPanel)).u_UIStyleViewComponent)).OnStateChange)).AddListener((UnityAction<StyleViewComponent.StyleViewState>)(new UnityAction<StyleViewComponent.StyleViewState>(boardEditorPanelPanel.OnStyleViewStateChange)));
							((UnityEngine.Events.UnityEvent)(((Button)(((BoardEditorPanelPanelBase)(boardEditorPanelPanel)).u_ComBtn_ChrIdxButton)).onClick)).AddListener((UnityAction)(new UnityAction(boardEditorPanelPanel.OnClickBack)));
							((UnityEngine.Events.UnityEvent)(((Button)(((BoardEditorPanelPanelBase)(boardEditorPanelPanel)).u_ComBtn_TacticButton)).onClick)).AddListener((UnityAction)(new UnityAction(boardEditorPanelPanel.OpenTacticPanel)));
							((UnityEngine.Events.UnityEvent)(((Button)(((Btn_Battle_CommonBigBase)(((StrategyDetailsTipsBase)(((BoardEditorPanelPanelBase)(boardEditorPanelPanel)).u_UIStrategyDetailsTips)).u_UIBtn_Sequence)).u_ComClickUIButton)).onClick)).AddListener((UnityAction)(new UnityAction(boardEditorPanelPanel.CloseTacticPanel)));
							((UnityEngine.Events.UnityEvent)(((Button)(((BoardEditorPanelPanelBase)(boardEditorPanelPanel)).u_ComBtn_BackYIUIButton)).onClick)).AddListener((UnityAction)(new UnityAction(boardEditorPanelPanel.OnClickBackNoSave)));
							num2 = ((openMode != eBoardEditorOpenMode.Normal) ? 19 : 25);
							continue;
						case 19:
							((GameObject)(((UnityEngine.Component)(((BoardEditorPanelPanelBase)(boardEditorPanelPanel)).u_ComBtn_ShopUIButton)).gameObject)).SetActive((((byte)(1))) != 0);
							((GameObject)(((BoardEditorPanelPanelBase)(boardEditorPanelPanel)).u_UICardShop.OwnerGameObject)).SetActive((((byte)(0))) != 0);
							((CardShop)(((BoardEditorPanelPanelBase)(boardEditorPanelPanel)).u_UICardShop)).Init((BoardViewItem)(((BoardEditorPanelPanelBase)(boardEditorPanelPanel)).u_UIBoardViewItem), (GameObject)(((UnityEngine.Component)(((BoardEditorPanelPanelBase)(boardEditorPanelPanel)).u_ComRed_PointRectTransform)).gameObject), (Button)(((BoardEditorPanelPanelBase)(boardEditorPanelPanel)).u_ComTipsRootButton), (UIStateBinder)(((BoardEditorPanelPanelBase)(boardEditorPanelPanel)).u_ComBtnState), (System.Action)(new System.Action(boardEditorPanelPanel.ShowFeatureList)), (Image)(((BoardEditorPanelPanelBase)(boardEditorPanelPanel)).u_ComImg_StyleMaskImage));
							((UnityEngine.Events.UnityEvent)(((Button)(((BoardEditorPanelPanelBase)(boardEditorPanelPanel)).u_ComBtn_ShopUIButton)).onClick)).AddListener((UnityAction)(new UnityAction(boardEditorPanelPanel.OnClickOpenShop)));
							((UIButton)(((BoardEditorPanelPanelBase)(boardEditorPanelPanel)).u_ComTipsRootButton)).OnClickEvent -= (Action<BaseEventData>)(new Action<BaseEventData>(boardEditorPanelPanel.OnTipsRootClickPassToShop));
							((UIButton)(((BoardEditorPanelPanelBase)(boardEditorPanelPanel)).u_ComTipsRootButton)).OnClickEvent += (Action<BaseEventData>)(new Action<BaseEventData>(boardEditorPanelPanel.OnTipsRootClickPassToShop));
							if (openMode == (eBoardEditorOpenMode)2)
							{
								num2 = 10;
								continue;
							}
							goto IL_050e;
						case 16:
							num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 26:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_08bd;
						case 1:
							eTTask = ((ETTask)(((BoardEditorPanelPanel)(boardEditorPanelPanel)).InitBoard((BoardData)(<boardData>5__2)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 15;
								continue;
							}
							goto IL_09a1;
						case 9:
							((DataAnalysisComponent)(dataAnalysisComponent)).OpenSpecialPanelNumberLog((string)("BoardEditorPanelPanel"), (string)(originPanel));
							goto IL_0a41;
						case 13:
							((ETTask)(eTTask)).GetResult();
							num2 = ((!(UnityEngine.Object)(boardEditorPanelPanel.OwnerGameObject) == (UnityEngine.Object)(null)) ? 2 : 27);
							continue;
						case 23:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_045c;
						case 7:
							cDungeonConf = ((TbDungeonConf)(((Tables)(CfgManager.tables)).TbDungeonConf)).GetOrDefault((((BattleWorldSnapshot)(battleWorldSnapshot)).BattleId));
							if (cDungeonConf != null)
							{
								num2 = 5;
								continue;
							}
							goto IL_04f6;
						case 22:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 12:
							((ETTask)(eTTask)).GetResult();
							num2 = ((!(UnityEngine.Object)(boardEditorPanelPanel.OwnerGameObject) == (UnityEngine.Object)(null)) ? 1 : 4);
							continue;
						case 6:
							boardEditorPanelPanel.bNeedGuide = (byte)(1) != 0;
							((GameObject)(((UnityEngine.Component)(((BoardEditorPanelPanelBase)(boardEditorPanelPanel)).u_ComGuideCover0UIButton)).gameObject)).SetActive((((byte)(1))) != 0);
							((UnityEngine.Events.UnityEvent)(((Button)(((BoardEditorPanelPanelBase)(boardEditorPanelPanel)).u_ComGuideCover0UIButton)).onClick)).AddListener((UnityAction)(new UnityAction(boardEditorPanelPanel.OnClickGuideCover)));
							goto IL_04f6;
						case 27:
							flag = (byte)(0) != 0;
							break;
						case 17:
							skillBoard4 = skillBoard2;
							num3 = null;
							goto IL_0b5b;
						case 4:
							flag = (byte)(0) != 0;
							break;
						case 28:
						{
							SkillBoard skillBoard = skillBoard2;
							List<ChessBoardData> chessData = boardData.ChessData;
							if (chessData == null)
							{
								list = chessData;
								skillBoard3 = skillBoard;
								num2 = 3;
							}
							else
							{
								list = chessData;
								skillBoard3 = skillBoard;
								num2 = 30;
							}
							continue;
						}
						case 8:
							dataAnalysisComponent = ((Entity)(YIUIComponent.ClientScene)).DataAnalysisComp();
							((DataAnalysisComponent)(dataAnalysisComponent)).OpenPanelTimeLog();
							if (originPanel != null)
							{
								num2 = 9;
								continue;
							}
							goto IL_0a41;
						case 15:
							num = (<>1__state = 2);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 29:
							{
								boardEditorPanelPanel._openMode = openMode;
								flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
								break;
							}
							IL_04f6:
							num2 = 11;
							continue;
							IL_0b5b:
							num4 = num3;
							skillBoard5 = skillBoard4;
							num2 = 21;
							continue;
							IL_08bd:
							num2 = 14;
							continue;
							IL_0a41:
							num2 = 24;
							continue;
							IL_09a1:
							num2 = 13;
							continue;
							IL_045c:
							num2 = 12;
							continue;
							IL_050e:
							num2 = 29;
							continue;
							IL_04ea:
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
					<>1__state = -2;
					<boardData>5__2 = null;
					((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				<boardData>5__2 = null;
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
		private struct <OpenTacticPanel_Async>d__51 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public BoardEditorPanelPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				BoardEditorPanelPanel boardEditorPanelPanel = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 3 : 1);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0172;
						default:
							((UnityEventBase)(((Button)(((BoardEditorPanelPanelBase)(boardEditorPanelPanel)).u_ComTipsRootButton)).onClick)).RemoveAllListeners();
							((GameObject)(((UnityEngine.Component)(((BoardEditorPanelPanelBase)(boardEditorPanelPanel)).u_ComTipsRootButton)).gameObject)).SetActive((((byte)(1))) != 0);
							((GameObject)(((UnityEngine.Component)(((BoardEditorPanelPanelBase)(boardEditorPanelPanel)).u_ComTips_StrategyDetailsRectTransform)).gameObject)).SetActive((((byte)(1))) != 0);
							eTTask = ((ETTask)(((StrategyDetailsTips)(((BoardEditorPanelPanelBase)(boardEditorPanelPanel)).u_UIStrategyDetailsTips)).ShowAnime())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_0172;
						case 0:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0172:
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

		protected int teamId;

		protected VGame.Battle.Model.TeamExtraBuildData extraData;

		protected TeamSaveData curSaveData;

		protected BoardData curBoardData;

		protected BattleBuildConf curBattleConf = new BattleBuildConf();

		protected bool bNeedGuide;

		protected int guideTextIdx;

		protected int[] guideTextIDList1;

		protected FP guideVolumeTime;

		private long GuideTimer;

		protected TeamPresetComponent presetSys;

		protected Transform styleRoot;

		private int styleRootIndex;

		private Image styleInputArea;

		private float styleMaskLeftOffset;

		private eBoardEditorOpenMode _openMode;

		private bool bShowCharacterDetail;

		private int skipSaveTextID;

		private bool bInClosing;

		private readonly List<RaycastResult> tipsRootPassRaycastResults;

		protected override void Initialize()
		{
			int num = 0;
			EventDispatcherComponent eventDispatcherComponent = default;
			while (true)
			{
				switch (num)
				{
				default:
				{
					EventDispatcherComponent eventDispatcherComponent2 = ((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>();
					if (eventDispatcherComponent2 == null)
					{
						eventDispatcherComponent = eventDispatcherComponent2;
						num = 1;
					}
					else
					{
						eventDispatcherComponent = eventDispatcherComponent2;
						num = 2;
					}
					break;
				}
				case 2:
					((EventDispatcherComponent)(eventDispatcherComponent)).RegisterEvent((Action<Evt_TeamRebuildFinish>)(new Action<Evt_TeamRebuildFinish>(OnTeamRebuildFinish)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					goto case 1;
				case 1:
					num = 3;
					break;
				case 3:
					styleRoot = ((BoardEditorPanelPanelBase)(this)).u_ComGameObjectYIUIPrefabSlot.rectTransform;
					styleRootIndex = ((Transform)(styleRoot)).GetSiblingIndex();
					styleInputArea = ((GameObject)(((UnityEngine.Component)(styleRoot)).gameObject)).AddComponent<Image>();
					((Graphic)(styleInputArea)).color = (Color.clear);
					((Graphic)(styleInputArea)).raycastTarget = (((byte)(0))) != 0;
					styleMaskLeftOffset = ((RectTransform)(((BoardEditorPanelPanelBase)(this)).u_ComImg_StyleMaskRectTransform)).offsetMin.x;
					YIUIUpdateHelper.ListenUpdate((GameObject)(OwnerGameObject), (System.Action)(new System.Action(UpdateOpenStyleMask)));
					return;
				}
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
		}

		protected override void OnDestroy()
		{
			int num = 0;
			EventDispatcherComponent eventDispatcherComponent = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return;
				case 2:
					((EventDispatcherComponent)(eventDispatcherComponent)).UnRegisterEvent((Action<Evt_TeamRebuildFinish>)(new Action<Evt_TeamRebuildFinish>(OnTeamRebuildFinish)));
					return;
				}
				YIUIUpdateHelper.UnListenUpdate((GameObject)(OwnerGameObject), (System.Action)(new System.Action(UpdateOpenStyleMask)));
				EventDispatcherComponent eventDispatcherComponent2 = ((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>();
				if (eventDispatcherComponent2 == null)
				{
					eventDispatcherComponent = eventDispatcherComponent2;
					num = 1;
				}
				else
				{
					eventDispatcherComponent = eventDispatcherComponent2;
					num = 2;
				}
			}
		}

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
			((BoardEditorPanelPanelBase)(this)).GetDependentRes((List<string>)(lstRes), (ParamVo)(paramVo));
			lstRes.Add("VGameUI/BoardEditorPanel/Prefabs/ChessSlotItem.prefab");
			lstRes.Add("VGameUI/BoardEditorPanel/Prefabs/Item_Chess.prefab");
			lstRes.Add("VGameUI/BoardEditorPanel/Prefabs/Item_MoveFrame.prefab");
			lstRes.Add("VGameUI/BoardEditorPanel/Prefabs/Item_Unlockable.prefab");
			lstRes.Add("VGameUI/Common/Prefabs/Item/Item_CoreBox_2.prefab");
			lstRes.Add("VGameUI/BoardEditorPanel/Prefabs/Item_ChatererSeqCard.prefab");
			lstRes.Add("VGameUI/BoardEditorPanel/Prefabs/Item_Feature.prefab");
			lstRes.Add("VGameUI/BoardEditorPanel/Prefabs/Item_FeatureDesc.prefab");
		}

		[AsyncStateMachine(typeof(<OnOpen>d__22))]
		public unsafe ETTask<bool> OnOpen(TeamSaveData saveData, int team, VGame.Battle.Model.TeamExtraBuildData extraBuildData, eBoardEditorOpenMode openMode, string originPanel = null)
		{
			<OnOpen>d__22 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.saveData = saveData;
			obj.team = team;
			obj.extraBuildData = extraBuildData;
			obj.openMode = openMode;
			obj.originPanel = originPanel;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		ETTask<bool> IYIUIOpen<TeamSaveData, int, VGame.Battle.Model.TeamExtraBuildData, eBoardEditorOpenMode, BoardEditorRegionIconContext>.OnOpen(TeamSaveData saveData, int team, VGame.Battle.Model.TeamExtraBuildData extraBuildData, eBoardEditorOpenMode openMode, BoardEditorRegionIconContext regionContext)
		{
			return ((BoardEditorPanelPanel)(this)).OpenBoard((TeamSaveData)(saveData), (team), (VGame.Battle.Model.TeamExtraBuildData)(extraBuildData), (eBoardEditorOpenMode)((int)openMode), (string)(((BoardEditorRegionIconContext)(regionContext)).OriginPanel), (IReadOnlyDictionary<Vector2_Int, (string IconName, Color Color, int FeatureId)>)(((BoardEditorRegionIconContext)(regionContext)).Icons));
		}

		[AsyncStateMachine(typeof(<OpenBoard>d__24))]
		private unsafe ETTask<bool> OpenBoard(TeamSaveData saveData, int team, VGame.Battle.Model.TeamExtraBuildData extraBuildData, eBoardEditorOpenMode openMode, string originPanel, IReadOnlyDictionary<Vector2_Int, (string IconName, Color Color, int FeatureId)> regionIcons)
		{
			<OpenBoard>d__24 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.saveData = saveData;
			obj.team = team;
			obj.extraBuildData = extraBuildData;
			obj.openMode = openMode;
			obj.originPanel = originPanel;
			obj.regionIcons = regionIcons;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void OnClose()
		{
			((UIButton)(((BoardEditorPanelPanelBase)(this)).u_ComTipsRootButton)).OnClickEvent -= (Action<BaseEventData>)(new Action<BaseEventData>(OnTipsRootClickPassToShop));
			((BoardEditorPanelPanel)(this)).OnStyleViewStateChange((StyleViewComponent.StyleViewState)(0));
			((SkillBoard)(((BoardViewItemBase)(((BoardEditorPanelPanelBase)(this)).u_UIBoardViewItem)).u_ComBoardSkillBoard)).RegionIcons = (IReadOnlyDictionary<Vector2_Int, (string IconName, Color Color, int FeatureId)>)(null);
			((BoardViewItem)(((BoardEditorPanelPanelBase)(this)).u_UIBoardViewItem)).Uninit();
		}

		[AsyncStateMachine(typeof(<OnOpenTween>d__26))]
		protected unsafe override ETTask OnOpenTween()
		{
			<OnOpenTween>d__26 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void OnOpenTweenEnd()
		{
			int num = 0;
			NewbieGuideComponent newbieGuideComponent = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					((NewbieGuideComponent)(newbieGuideComponent)).TryStarSwitchCoreBoxGuide();
					return;
				}
				newbieGuideComponent = ((Entity)(YIUIComponent.ClientScene)).NewbieGuideComp();
				if (_openMode != (eBoardEditorOpenMode)2)
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		[AsyncStateMachine(typeof(<OnCloseTween>d__28))]
		protected unsafe override ETTask OnCloseTween()
		{
			<OnCloseTween>d__28 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<DoClose>d__29))]
		public unsafe ETTask DoClose()
		{
			<DoClose>d__29 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<InitBoard>d__30))]
		public unsafe ETTask InitBoard(BoardData data)
		{
			<InitBoard>d__30 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.data = data;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public void OnShowCharacterDetail()
		{
			int num = 1;
			int num3 = default;
			cfg.Board.CChess cChess = default;
			Dictionary<cfg.numeric.ENumericId, FP> value = default;
			FP value2 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 7:
					num3 = ((TeamSaveData)(curSaveData)).GetCharacterCurVtype((cfg.ip_character.IPCharacterEnum)(((cfg.Board.CChessInfo)(((cfg.Board.CChessLevel)(((cfg.Board.CChess)(cChess)).DefaultLevel)).BaseInfo)).CharacterID), (curSaveData.selectBoardIdx), (0));
					goto IL_02fd;
				case 3:
					bShowCharacterDetail = (byte)(1) != 0;
					num3 = ExprUtility.Multiply((-1691519837), (0));
					num = ((((cfg.Board.CChess)(cChess)).Type == (cfg.Board.ECellType)6) ? 5 : 7);
					break;
				case 6:
					if (value.TryGetValue((cfg.numeric.ENumericId)(125), out value2))
					{
						num = 2;
						break;
					}
					goto IL_013d;
				default:
				{
					ChessSaveInfo curSelectedChess = ((BoardViewItemBase)(((BoardEditorPanelPanelBase)(this)).u_UIBoardViewItem)).u_ComBoardSkillBoard.CurSelectedChess;
					cChess = ((cfg.Board.TbChess)(((Tables)(CfgManager.tables)).TbChess)).GetOrDefault((curSelectedChess.id));
					if (cChess != null)
					{
						num = 0;
						break;
					}
					return;
				}
				case 2:
					num2 = (int)(long)(value2);
					goto IL_013d;
				case 8:
					((CardShop)(((BoardEditorPanelPanelBase)(this)).u_UICardShop)).AsyncClose();
					((GameObject)(((BoardEditorPanelPanelBase)(this)).u_UIStyleViewComponent.OwnerGameObject)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					((GameObject)(((BoardEditorPanelPanelBase)(this)).u_UIFeatureList.OwnerGameObject)).SetActive((((byte)(0))) != 0);
					((BoardEditorPanelPanel)(this)).OnStyleViewStateChange((StyleViewComponent.StyleViewState)(0));
					((StyleViewComponent)(((BoardEditorPanelPanelBase)(this)).u_UIStyleViewComponent)).SetData((num3), (TeamSaveData)(curSaveData), (VGame.Battle.Model.TeamExtraBuildData)(extraData), (num2), (0), (((byte)(0))) != 0, (IList<int>)(null));
					return;
				case 5:
					num3 = ((cfg.Board.CMercenary)(((cfg.Board.TbMercenary)(((Tables)(CfgManager.tables)).TbMercenary)).GetOrDefault((((cfg.Board.CChessInfo)(((cfg.Board.CChessLevel)(((cfg.Board.CChess)(cChess)).DefaultLevel)).BaseInfo)).CharacterID)))).VTypeID;
					goto IL_02fd;
				case 4:
				{
					TeamPresetComponent teamPresetComponent = presetSys;
					BattleBuildConf battleBuildConf = curBattleConf;
					TraceRt.ViewEnter((15745894));
					TeamAttrBuildReult teamAttrBuildReult = BattleAPI.GetAttrData((TeamPresetComponent)(teamPresetComponent), (BattleBuildConf)(battleBuildConf));
					TraceRt.ViewExit();
					Dictionary<int, Dictionary<cfg.numeric.ENumericId, FP>> result = teamAttrBuildReult.result;
					num2 = 0;
					if (result.TryGetValue(num3, out value))
					{
						num = 6;
						break;
					}
					goto IL_013d;
				}
				case 0:
					{
						if (TeamSaveData.GetBackUpSlotType((cfg.Board.ECellType)((int)((cfg.Board.CChess)(cChess)).Type)) == (cfg.Board.ECellType)(1))
						{
							num = 3;
							break;
						}
						return;
					}
					IL_013d:
					num = 8;
					break;
					IL_02fd:
					num = 4;
					break;
				}
			}
		}

		public void ShowFeatureList()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (!((GameObject)(((BoardEditorPanelPanelBase)(this)).u_UIFeatureList.OwnerGameObject)).activeSelf)
					{
						break;
					}
					return;
				case 1:
					bShowCharacterDetail = (byte)(0) != 0;
					((CardShop)(((BoardEditorPanelPanelBase)(this)).u_UICardShop)).AsyncClose();
					((GameObject)(((BoardEditorPanelPanelBase)(this)).u_UIStyleViewComponent.OwnerGameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					((GameObject)(((BoardEditorPanelPanelBase)(this)).u_UIFeatureList.OwnerGameObject)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					((ETTask)(((FeatureList)(((BoardEditorPanelPanelBase)(this)).u_UIFeatureList)).ShowAnime())).Coroutine();
					return;
				}
				num = 1;
			}
		}

		public void OnBoardSelectChessChange(ChessPiece chess)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (((BoardViewItemBase)(((BoardEditorPanelPanelBase)(this)).u_UIBoardViewItem)).u_ComBoardSkillBoard.BShowCharacterDetail)
					{
						break;
					}
					return;
				case 1:
					((BoardEditorPanelPanel)(this)).OnShowCharacterDetail();
					return;
				}
				num = 1;
			}
		}

		public void OnSwitchCharacterDetail()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 2:
					((BoardEditorPanelPanel)(this)).ShowFeatureList();
					return;
				case 0:
					((BoardEditorPanelPanel)(this)).OnShowCharacterDetail();
					return;
				default:
					num = ((!((BoardViewItemBase)(((BoardEditorPanelPanelBase)(this)).u_UIBoardViewItem)).u_ComBoardSkillBoard.BShowCharacterDetail) ? 3 : 0);
					break;
				case 3:
					if (bShowCharacterDetail)
					{
						num = 2;
						break;
					}
					return;
				}
			}
		}

		public void OnBoardBuild()
		{
			((StrategyDetailsTips)(((BoardEditorPanelPanelBase)(this)).u_UIStrategyDetailsTips)).FreshDate();
		}

		public void OnClickBackNoSave()
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				default:
					num = (((SkillBoard)(((BoardViewItemBase)(((BoardEditorPanelPanelBase)(this)).u_UIBoardViewItem)).u_ComBoardSkillBoard)).HasChessNeedBuyOrSell() ? 4 : 1);
					break;
				case 0:
				{
					string text = Lang.GetText((skipSaveTextID), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					Action<CommonPopupCallbackData> action = (CommonPopupCallbackData callbackData) =>
					{
						((BoardEditorPanelPanel)(this)).CloseCallBack((CommonPopupCallbackData)(callbackData));
					};
					int num2 = 3;
					int num3 = 0;
					int num4 = 0;
					TraceRt.ViewEnter((334738301));
					UIHelper.ShowBattleMessagePopup((string)(text), (Action<CommonPopupCallbackData>)(action), (MessageBoxStyle)(num2), (string)("提示"), (string)("确 认"), (string)("取 消"), (string)(""), (((byte)num3)) != 0, (null), (CommonPopupState)(num4));
					TraceRt.ViewExit();
					return;
				}
				case 1:
					num = (((BoardViewItem)(((BoardEditorPanelPanelBase)(this)).u_UIBoardViewItem)).HasChange() ? 0 : 3);
					break;
				case 4:
					((CardShop)(((BoardEditorPanelPanelBase)(this)).u_UICardShop)).OnExitWithSettlement((System.Action)(new System.Action(NoSaveAndClose)), (System.Action)(new System.Action(CloseAction)), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					return;
				case 3:
					((BoardEditorPanelPanel)(this)).NoSaveAndClose();
					return;
				}
			}
		}

		public void CloseCallBack(CommonPopupCallbackData messageBoxCallbackData)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (messageBoxCallbackData.style == (MessageBoxStyle)ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						break;
					}
					return;
				case 1:
					((BoardEditorPanelPanel)(this)).NoSaveAndClose();
					return;
				}
				num = 1;
			}
		}

		public void OnClickBack()
		{
			int num = 0;
			NewbieGuideComponent newbieGuideComponent2 = default;
			Scene scene = default;
			while (true)
			{
				switch (num)
				{
				case 7:
					num = ((!((SkillBoard)(((BoardViewItemBase)(((BoardEditorPanelPanelBase)(this)).u_UIBoardViewItem)).u_ComBoardSkillBoard)).HasChessNeedBuyOrSell()) ? 5 : 2);
					continue;
				case 4:
				case 6:
					num = 7;
					continue;
				case 3:
					((NewbieGuideComponent)(newbieGuideComponent2)).FireWait((string)("ClickBoardSaveAndExit"));
					goto case 4;
				case 2:
					((CardShop)(((BoardEditorPanelPanelBase)(this)).u_UICardShop)).OnExitWithSettlement((System.Action)(new System.Action(NoSaveAndClose)), (System.Action)(new System.Action(CloseAction)), (((byte)(0))) != 0);
					return;
				case 1:
				{
					NewbieGuideComponent newbieGuideComponent = ((Entity)(scene)).NewbieGuideComp();
					if (newbieGuideComponent == null)
					{
						newbieGuideComponent2 = newbieGuideComponent;
						num = 4;
					}
					else
					{
						newbieGuideComponent2 = newbieGuideComponent;
						num = 3;
					}
					continue;
				}
				case 5:
					((BoardEditorPanelPanel)(this)).SaveAndClose();
					return;
				}
				((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30063), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)(0))) != 0, (GameObject)(null), (-1));
				Scene clientScene = YIUIComponent.ClientScene;
				if (clientScene == null)
				{
					scene = clientScene;
					num = 6;
				}
				else
				{
					scene = clientScene;
					num = 1;
				}
			}
		}

		public void NoSaveAndClose()
		{
			((BoardViewItem)(((BoardEditorPanelPanelBase)(this)).u_UIBoardViewItem)).ResetBoardData((((byte)(0))) != 0);
			((BoardEditorPanelPanel)(this)).DoClose();
		}

		public void SaveAndClose()
		{
						goto __obf_state_904_default;
			__obf_state_904_4:
				((BoardEditorPanelPanel)(this)).DoClose();
				return;
			__obf_state_904_3:
				BattleLineupGate.ApplyTeamData((Scene)(((Scene)(YIUIComponent.ClientScene)).CurrentScene()), (teamId), (TeamSaveData)(curSaveData), (EBattleTeamApply)(((byte)ExprUtility.Add((-201418147), (201418157)))));
				goto IL_00d5;
			__obf_state_904_1:
				if (!bInClosing)
				{
					goto __obf_state_904_0;
				}
				return;
			__obf_state_904_default:
				if (((BoardViewItem)(((BoardEditorPanelPanelBase)(this)).u_UIBoardViewItem)).CheckBoardData())
				{
					goto __obf_state_904_1;
				}
				return;
			__obf_state_904_0:
				{
					bInClosing = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					((BoardViewItem)(((BoardEditorPanelPanelBase)(this)).u_UIBoardViewItem)).SaveCurBoard();
					if (teamId != 0)
					{
						goto __obf_state_904_3;
					}
					goto IL_00d5;
				}
			IL_00d5:
				goto __obf_state_904_4;


		}

		public void CloseAction()
		{
						goto __obf_state_905_default;
			__obf_state_905_default:
				if (((BoardViewItem)(((BoardEditorPanelPanelBase)(this)).u_UIBoardViewItem)).CheckBoardData())
				{
					goto __obf_state_905_2;
				}
				return;
			__obf_state_905_2:
				if (!bInClosing)
				{
					goto __obf_state_905_1;
				}
				return;
			__obf_state_905_1:
				bInClosing = (byte)(1) != 0;
				if (teamId != 0)
				{
					goto __obf_state_905_3;
				}
				goto IL_0056;
			__obf_state_905_0:
				((BoardEditorPanelPanel)(this)).DoClose();
				return;
			__obf_state_905_3:
				{
					BattleLineupGate.ApplyTeamData((Scene)(((Scene)(YIUIComponent.ClientScene)).CurrentScene()), (teamId), (TeamSaveData)(curSaveData), (EBattleTeamApply)(((byte)(10))));
					goto IL_0056;
				}
			IL_0056:
				goto __obf_state_905_0;


		}

		protected void OnClickOpenShop()
		{
			int num = 2;
			NewbieGuideComponent newbieGuideComponent2 = default;
			Scene scene = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					if (((BoardViewItemBase)(((BoardEditorPanelPanelBase)(this)).u_UIBoardViewItem)).u_ComBoardSkillBoard.BShowCharacterDetail)
					{
						num = 0;
						continue;
					}
					goto IL_0054;
				case 1:
				case 6:
					num = 4;
					continue;
				case 0:
					((SkillBoard)(((BoardViewItemBase)(((BoardEditorPanelPanelBase)(this)).u_UIBoardViewItem)).u_ComBoardSkillBoard)).SwitchCharacterDetail();
					goto IL_0054;
				case 7:
					((NewbieGuideComponent)(newbieGuideComponent2)).FireWait((string)("CellBoardClickCardShopBtn"));
					goto case 1;
				case 3:
				{
					NewbieGuideComponent newbieGuideComponent = ((Entity)(scene)).NewbieGuideComp();
					if (newbieGuideComponent == null)
					{
						newbieGuideComponent2 = newbieGuideComponent;
						num = 1;
					}
					else
					{
						newbieGuideComponent2 = newbieGuideComponent;
						num = 7;
					}
					continue;
				}
				case 5:
					{
						bool flag = ((GameObject)(((BoardEditorPanelPanelBase)(this)).u_UIStyleViewComponent.OwnerGameObject)).activeSelf;
						((BoardEditorPanelPanel)(this)).CloseTipsRootForShop(((flag ? ((byte)1) : ((byte)0))) != 0);
						((GameObject)(((BoardEditorPanelPanelBase)(this)).u_UIStyleViewComponent.OwnerGameObject)).SetActive((((byte)(0))) != 0);
						((GameObject)(((BoardEditorPanelPanelBase)(this)).u_UIFeatureList.OwnerGameObject)).SetActive((((byte)(0))) != 0);
						((CardShop)(((BoardEditorPanelPanelBase)(this)).u_UICardShop)).Open();
						return;
					}
					IL_0054:
					num = 5;
					continue;
				}
				((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((9999), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)(0))) != 0, (GameObject)(null), (-1));
				bShowCharacterDetail = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				Scene clientScene = YIUIComponent.ClientScene;
				if (clientScene == null)
				{
					scene = clientScene;
					num = 6;
				}
				else
				{
					scene = clientScene;
					num = 3;
				}
			}
		}

		private void CloseTipsRootForShop(bool styleViewActive)
		{
			int num;
			if (styleViewActive)
			{
				num = 4;
				goto IL_000b;
			}
			goto IL_0062;
			IL_0062:
			num = 3;
			goto IL_000b;
			IL_000b:
			EventDispatcherComponent eventDispatcherComponent = default;
			UIButton uIButton = default;
			while (true)
			{
				switch (num)
				{
				default:
				{
					EventDispatcherComponent eventDispatcherComponent2 = ((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>();
					if (eventDispatcherComponent2 == null)
					{
						eventDispatcherComponent = eventDispatcherComponent2;
						num = 8;
					}
					else
					{
						eventDispatcherComponent = eventDispatcherComponent2;
						num = 6;
					}
					continue;
				}
				case 8:
					break;
				case 0:
					if (((GameObject)(((UnityEngine.Component)(((BoardEditorPanelPanelBase)(this)).u_ComTips_StrategyDetailsRectTransform)).gameObject)).activeSelf)
					{
						num = 1;
						continue;
					}
					if (!styleViewActive)
					{
						num = 7;
						continue;
					}
					goto IL_0183;
				case 2:
					((BoardEditorPanelPanel)(this)).OnStyleViewStateChange((StyleViewComponent.StyleViewState)(0));
					return;
				case 1:
					((ETTask)(((BoardEditorPanelPanel)(this)).CloseTacticPanel_Async())).Coroutine();
					return;
				case 5:
					((UnityEventBase)(((Button)(uIButton)).onClick)).RemoveAllListeners();
					((GameObject)(((UnityEngine.Component)(uIButton)).gameObject)).SetActive((((byte)(0))) != 0);
					if (styleViewActive)
					{
						num = 2;
						continue;
					}
					return;
				case 3:
					uIButton = ((BoardEditorPanelPanelBase)(this)).u_ComTipsRootButton;
					if (!((GameObject)(((UnityEngine.Component)(uIButton)).gameObject)).activeSelf)
					{
						return;
					}
					num = 0;
					continue;
				case 6:
					((EventDispatcherComponent)(eventDispatcherComponent)).FireEvent((default));
					break;
				case 7:
					{
						((UnityEngine.Events.UnityEvent)(((Button)(uIButton)).onClick)).Invoke();
						goto IL_0183;
					}
					IL_0183:
					num = 5;
					continue;
				}
				break;
			}
			goto IL_0062;
		}

		private unsafe void OnTipsRootClickPassToShop(BaseEventData eventData)
		{
			PointerEventData pointerEventData = default;
			UIButton uIButton = default;
						goto __obf_state_906_default;
			__obf_state_906_0:
				{
					GameObject gameObject = ((UnityEngine.Component)(((BoardEditorPanelPanelBase)(this)).u_ComTipsRootButton)).gameObject;
					RaycastResult raycastResult = ((PointerEventData)(pointerEventData)).pointerPressRaycast;
					if ((UnityEngine.Object)(((RaycastResult*)((nint)(&raycastResult)))->gameObject) != (UnityEngine.Object)(gameObject))
					{
						return;
					}
					goto __obf_state_906_8;
				}
			__obf_state_906_5:
				if (!((BoardEditorPanelPanel)(this)).IsShopButtonDirectlyUnderTipsRoot((((PointerEventData)(pointerEventData)).position), (GameObject)(((UnityEngine.Component)(uIButton)).gameObject)))
				{
					return;
				}
				goto __obf_state_906_4;
			__obf_state_906_7:
				if (((GameObject)(((UnityEngine.Component)(uIButton)).gameObject)).activeInHierarchy)
				{
					goto __obf_state_906_3;
				}
				return;
			__obf_state_906_1:
				uIButton = ((BoardEditorPanelPanelBase)(this)).u_ComBtn_ShopUIButton;
				if ((UnityEngine.Object)(uIButton) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_906_7;
			__obf_state_906_8:
				if (((GameObject)(((BoardEditorPanelPanelBase)(this)).u_UICardShop.OwnerGameObject)).activeSelf)
				{
					return;
				}
				goto __obf_state_906_2;
			__obf_state_906_2:
				if (((GameObject)(((UnityEngine.Component)(((BoardEditorPanelPanelBase)(this)).u_ComTips_StrategyDetailsRectTransform)).gameObject)).activeSelf)
				{
					return;
				}
				goto __obf_state_906_1;
			__obf_state_906_default:
				pointerEventData = eventData as PointerEventData;
				if (pointerEventData == null)
				{
					return;
				}
				goto __obf_state_906_0;
			__obf_state_906_3:
				if (!((Selectable)(uIButton)).IsInteractable())
				{
					return;
				}
				goto __obf_state_906_5;
			__obf_state_906_4:
				((UnityEngine.Events.UnityEvent)(((Button)(uIButton)).onClick)).Invoke();
				return;


		}

		private unsafe bool IsShopButtonDirectlyUnderTipsRoot(Vector2 screenPos, GameObject shopBtnGo)
		{
			int num = 1;
			UnityEngine.EventSystems.EventSystem eventSystem2 = default;
			GameObject gameObject2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					eventSystem2 = UnityEngine.EventSystems.EventSystem.current;
					num = ((!(UnityEngine.Object)(eventSystem2) == (UnityEngine.Object)(null)) ? 0 : 2);
					break;
				case 2:
					return (byte)(0) != 0;
				case 0:
				{
					Transform transform = ((UnityEngine.Component)(((BoardEditorPanelPanelBase)(this)).u_ComTipsRootButton)).transform;
					List<RaycastResult> list = tipsRootPassRaycastResults;
					list.Clear();
					UnityEngine.EventSystems.EventSystem eventSystem = eventSystem2;
					PointerEventData pointerEventData = new PointerEventData(eventSystem2);
					((PointerEventData)(pointerEventData)).position = (screenPos);
					((UnityEngine.EventSystems.EventSystem)(eventSystem)).RaycastAll((PointerEventData)(pointerEventData), (List<RaycastResult>)(list));
					GameObject gameObject = null;
					List<RaycastResult>.Enumerator enumerator = list.GetEnumerator();
					try
					{
						while (true)
						{
							IL_00f3:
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
									goto end_IL_00b2;
								default:
								{
									RaycastResult current = enumerator.Current;
									gameObject2 = ((RaycastResult*)((nint)(&current)))->gameObject;
									if (!(UnityEngine.Object)(gameObject2) == (UnityEngine.Object)(null))
									{
										num = 2;
										continue;
									}
									break;
								}
								case 3:
									gameObject = gameObject2;
									goto end_IL_00b2;
								case 2:
									if (!((Transform)(((GameObject)(gameObject2)).transform)).IsChildOf((Transform)(transform)))
									{
										num = 3;
										continue;
									}
									break;
								}
								goto IL_00f3;
								continue;
								end_IL_00b2:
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
					num = 0;
					while (true)
					{
						switch (num)
						{
						case 2:
							return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
						case 1:
							return (UnityEngine.Object)(ExecuteEvents.GetEventHandler<IPointerClickHandler>((GameObject)(gameObject))) == (UnityEngine.Object)(shopBtnGo);
						}
						list.Clear();
						num = ((UnityEngine.Object)(gameObject) == (UnityEngine.Object)(null) ? 2 : 1);
					}
				}
				}
			}
		}

		public void OpenTacticPanel()
		{
			((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30063), (HashSet<ulong>)(null), ((ulong)ExprUtility.Multiply((-1691519837), (0))), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (GameObject)(null), (-1));
			((ETTask)(((BoardEditorPanelPanel)(this)).OpenTacticPanel_Async())).Coroutine();
		}

		[AsyncStateMachine(typeof(<OpenTacticPanel_Async>d__51))]
		public unsafe ETTask OpenTacticPanel_Async()
		{
			<OpenTacticPanel_Async>d__51 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public void CloseTacticPanel()
		{
			((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30063), (HashSet<ulong>)(null), ((ulong)ExprUtility.Multiply((-1691519837), (0))), (((byte)(0))) != 0, (GameObject)(null), (-1));
			((ETTask)(((BoardEditorPanelPanel)(this)).CloseTacticPanel_Async())).Coroutine();
		}

		[AsyncStateMachine(typeof(<CloseTacticPanel_Async>d__53))]
		public unsafe ETTask CloseTacticPanel_Async()
		{
			<CloseTacticPanel_Async>d__53 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public void OnStyleViewStateChange(StyleViewComponent.StyleViewState state)
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num2 = ((Transform)(((UnityEngine.Component)(((BoardEditorPanelPanelBase)(this)).u_ComTipsRootButton)).transform)).GetSiblingIndex();
					if (((Transform)(styleRoot)).GetSiblingIndex() < num2)
					{
						num = 3;
						break;
					}
					return;
				default:
				{
					bool flag = (uint)state > (uint)(0);
					((BoardEditorPanelPanel)(this)).UpdateStyleMask(((flag ? ((byte)1) : ((byte)0))) != 0);
					((Graphic)(styleInputArea)).raycastTarget = ((flag ? ((byte)1) : ((byte)0))) != 0;
					num = ((!flag) ? 1 : 2);
					break;
				}
				case 1:
					((Transform)(styleRoot)).SetSiblingIndex((styleRootIndex));
					return;
				case 3:
					((Transform)(styleRoot)).SetSiblingIndex((num2));
					return;
				}
			}
		}

		private void UpdateOpenStyleMask()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					((BoardEditorPanelPanel)(this)).UpdateStyleMask((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					return;
				}
				if (((Graphic)(styleInputArea)).raycastTarget)
				{
					num = 0;
					continue;
				}
				return;
			}
		}

		private unsafe void UpdateStyleMask(bool hasPopup)
		{
			RectTransform rectTransform = default;
			float num2 = default;
			Vector2 vector = default;
						goto __obf_state_907_default;
			__obf_state_907_default:
				rectTransform = ((BoardEditorPanelPanelBase)(this)).u_ComImg_StyleMaskRectTransform;
				num2 = styleMaskLeftOffset;
				if (hasPopup)
				{
					goto __obf_state_907_2;
				}
				goto IL_0029;
			__obf_state_907_2:
				{
					RectTransform rectTransform2 = ((BoardEditorPanelPanelBase)(this)).u_ComBg_WhiteRectTransform;
					Rect rect = ((RectTransform)(rectTransform2)).rect;
					Vector3 vector2 = ((Transform)(rectTransform2)).TransformPoint((new Vector3(((Rect*)((nint)(&rect)))->xMax, 1913848805, 1913848805)));
					RectTransform rectTransform3 = (RectTransform)((Transform)(rectTransform)).parent;
					Rect rect2 = ((RectTransform)(rectTransform3)).rect;
					float num3 = Mathf.LerpUnclamped((((Rect*)((nint)(&rect2)))->xMin), (((Rect*)((nint)(&rect2)))->xMax), (((RectTransform)(rectTransform)).anchorMin.x));
					num2 = ((Transform)(rectTransform3)).InverseTransformPoint((vector2)).x - num3;
					goto IL_0029;
				}
			__obf_state_907_3:
				vector.x = num2;
				((RectTransform)(rectTransform)).offsetMin = (vector);
				return;
			__obf_state_907_1:
				{
					vector = ((RectTransform)(rectTransform)).offsetMin;
					if (!Mathf.Approximately((vector.x), (num2)))
					{
						goto __obf_state_907_3;
					}
					return;
				}
			IL_0029:
				goto __obf_state_907_1;


		}

		private void OnStyleViewStyleChanged(int configID, int styleID)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					((BoardViewItem)(((BoardEditorPanelPanelBase)(this)).u_UIBoardViewItem)).OnBackUpChessCntChange();
					return;
				}
				((BoardViewItem)(((BoardEditorPanelPanelBase)(this)).u_UIBoardViewItem)).RebuildBoard((((byte)(0))) != 0);
				if (((BoardViewItemBase)(((BoardEditorPanelPanelBase)(this)).u_UIBoardViewItem)).u_ComBoardSkillBoard.EditeChessType == (cfg.Board.ECellType)(1))
				{
					num = 0;
					continue;
				}
				return;
			}
		}

		private void OnTeamRebuildFinish(Evt_TeamRebuildFinish evt)
		{
			((BoardEditorPanelPanel)(this)).OnBoardBuild();
		}

		private unsafe void OnClickGuideCover()
		{
			int num = 4;
			bool flag = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					((BoardEditorPanelPanel)(this)).ShowPostProcess();
					return;
				case 1:
					Lang.GetText((guideTextIDList1[guideTextIdx]), (((byte)(0))) != 0);
					((IList<bool>)(((TbConstant)(((Tables)(CfgManager.tables)).TbConstant)).CHAR0BoardTipsEffect)).TryGet((guideTextIdx), out flag);
					num = ((guideTextIdx + (1) < guideTextIDList1.Length) ? 5 : 0);
					break;
				case 2:
					((LogicTimerComponent)(ET.Singleton<LogicTimerComponent>.Instance)).Remove(ref GuideTimer);
					goto IL_01bb;
				case 0:
				{
					int num3 = guideTextIDList1[guideTextIdx];
					System.Action action2 = () =>
					{
						((BoardEditorPanelPanel)(this)).OnClickBack();
					};
					TraceRt.ViewEnter((ExprUtility.Multiply((-1561801331), (-703893566))));
					UIHelper.ShowGuideLevelMessagePopup((num3), (System.Action)(action2));
					TraceRt.ViewExit();
					goto IL_0143;
				}
				default:
					if (GuideTimer != 0L)
					{
						num = 2;
						break;
					}
					goto IL_01bb;
				case 5:
					{
						int num2 = guideTextIDList1[guideTextIdx];
						System.Action action = () =>
						{
							((ETTask)(((BoardEditorPanelPanel)(this)).OnCloseGuideMsg())).Coroutine();
						};
						TraceRt.ViewEnter((316452428));
						UIHelper.ShowGuideLevelMessagePopup((num2), (System.Action)(action));
						TraceRt.ViewExit();
						guideTextIdx = ExprUtility.Add((guideTextIdx), (1));
						goto IL_0143;
					}
					IL_0143:
					if (flag)
					{
						num = 3;
						break;
					}
					return;
					IL_01bb:
					num = 1;
					break;
				}
			}
		}

		public void ShowPostProcess()
		{
			ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
			Scene scene = ((Scene)(YIUIComponent.ClientScene)).CurrentScene();
			Evt_ShowPostProcess evt_ShowPostProcess = new Evt_ShowPostProcess
			{
				Duration = guideVolumeTime,
				PathType = (VolumeAssetPathType)3
			};
			TraceRt.ViewEnter((279916057));
			((ET.EventSystem)(eventSystem)).Publish((Scene)(scene), (evt_ShowPostProcess));
			TraceRt.ViewExit();
		}

		[AsyncStateMachine(typeof(<OnCloseGuideMsg>d__61))]
		private unsafe ETTask OnCloseGuideMsg()
		{
			<OnCloseGuideMsg>d__61 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public BoardEditorPanelPanel()
		{
			int[] arr = new int[5];
			EncryptionService<DefaultStaticEncryptionScope>.DecryptInitializeArray(arr, __ldtoken(<PrivateImplementationDetails>.B2C0857906F30E5B612ADCCD08592906C2381511573A89AD88DC3C243CF6D573), 20, 103, 1275851929);
			guideTextIDList1 = arr;
			guideVolumeTime = (FP)(148753800);
			skipSaveTextID = 300174;
			tipsRootPassRaycastResults = new List<RaycastResult>();
			base..ctor();
		}
	}
}
