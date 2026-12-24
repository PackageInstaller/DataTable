namespace VGame.YIUI.IntelReport
{
	[PanelEvent]
	public sealed class IntelReportPanel : IntelReportPanelBase, IYIUIOpen<int>, IYIUIOpen
	{
		private sealed class IntelTab
		{
			[StructLayout(LayoutKind.Auto)]
			[CompilerGenerated]
			private struct <WaitDeselectEnd>d__21 : IAsyncStateMachine
			{
				public int <>1__state;

				public ETAsyncTaskMethodBuilder <>t__builder;

				public IntelTab <>4__this;

				private ETCancellationToken <token>5__2;

				private object <>u__1;

				private unsafe void MoveNext()
				{
					switch (0)
					{
					}
					int num = <>1__state;
					IntelTab intelTab = <>4__this;
					try
					{
						int num2 = ((num != 0) ? 1 : 0);
						ETTask eTTask = default;
						while (true)
						{
							switch (num2)
							{
							case 5:
								((ETTask)(eTTask)).GetResult();
								if (((ETCancellationToken)(<token>5__2)).IsDispose())
								{
									break;
								}
								num2 = 2;
								continue;
							case 2:
								intelTab._deselectToken = null;
								if (intelTab._hover)
								{
									num2 = 4;
									continue;
								}
								break;
							default:
								<token>5__2 = new ETCancellationToken();
								intelTab._deselectToken = <token>5__2;
								eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitAsync((intelTab._deselectMs), (ETCancellationToken)(<token>5__2), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 3;
									continue;
								}
								goto IL_0162;
							case 4:
								((IntelReportPanel.IntelTab)(intelTab)).CrossFade((string)("Highlighted"));
								break;
							case 3:
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 0:
								{
									eTTask = (ETTask)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_0162;
								}
								IL_0162:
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
						<token>5__2 = null;
						((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
						return;
					}
					switch (0)
					{
					}
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					<token>5__2 = null;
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

			private const string StateHighlighted = "Highlighted";

			private const string StatePressed = "Pressed";

			private const string StateDeselect = "Selectd";

			private const string DeselectClipName = "UI_ItemTab_Selectd";

			private const float FadeTime = 0.1f;

			private readonly UIButton _button;

			private readonly Animator _animator;

			private readonly long _deselectMs;

			private bool _hover;

			private ETCancellationToken _deselectToken;

			public bool IsSelected { get; private set; }

			private bool IsDeselecting => _deselectToken != null;

			public IntelTab(UIButton button, Animator animator)
			{
				_button = button;
				_animator = animator;
				_deselectMs = IntelReportPanel.IntelTab.GetClipMs((Animator)(_animator), (string)("UI_ItemTab_Selectd"));
				((UIButton)(_button)).OnPointerEnterEvent += (System.Action)(new System.Action(OnPointerEnter));
				((UIButton)(_button)).OnPointerExitEvent += (System.Action)(new System.Action(OnPointerExit));
			}

			public void Dispose()
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						((IntelReportPanel.IntelTab)(this)).CancelDeselect();
						if ((UnityEngine.Object)(_button) != (UnityEngine.Object)(null))
						{
							break;
						}
						return;
					case 0:
						((UIButton)(_button)).OnPointerEnterEvent -= (System.Action)(new System.Action(OnPointerEnter));
						((UIButton)(_button)).OnPointerExitEvent -= (System.Action)(new System.Action(OnPointerExit));
						return;
					}
					num = 0;
				}
			}

			public void Select(bool playAnim)
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 2:
						((IntelReportPanel.IntelTab)(this)).PlayFromStart((string)("Pressed"));
						return;
					case 0:
						((IntelReportPanel.IntelTab)(this)).PlayAtEnd((string)("Pressed"));
						return;
					}
					((IntelReportPanel.IntelTab)(this)).CancelDeselect();
					((IntelReportPanel.IntelTab)(this)).IsSelected = (((byte)(1))) != 0;
					num = ((!playAnim) ? 0 : 2);
				}
			}

			public void Deselect(bool playAnim)
			{
								goto __obf_state_568_default;
				__obf_state_568_0:
					if (((IntelReportPanel.IntelTab)(this)).IsAnimatorReady())
					{
						goto __obf_state_568_2;
					}
					goto IL_002a;
				__obf_state_568_2:
					((IntelReportPanel.IntelTab)(this)).CrossFade((string)("Selectd"));
					((ETTask)(((IntelReportPanel.IntelTab)(this)).WaitDeselectEnd())).Coroutine();
					return;
				__obf_state_568_4:
					if (_deselectMs > ExprUtility.Multiply((-1691519837), (0)))
					{
						goto __obf_state_568_0;
					}
					goto IL_002a;
				__obf_state_568_default:
					((IntelReportPanel.IntelTab)(this)).CancelDeselect();
					((IntelReportPanel.IntelTab)(this)).IsSelected = (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0;
					if (playAnim)
					{
						goto __obf_state_568_4;
					}
					goto IL_002a;
				__obf_state_568_3:
					{
						((IntelReportPanel.IntelTab)(this)).PlayAtEnd((string)("Selectd"));
						return;
					}
				IL_002a:
					goto __obf_state_568_3;


			}

			public void CancelDeselect()
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (_deselectToken == null)
						{
							return;
						}
						break;
					case 0:
					{
						ETCancellationToken deselectToken = _deselectToken;
						_deselectToken = null;
						((ETCancellationToken)(deselectToken)).Cancel();
						return;
					}
					}
					num = 0;
				}
			}

			[AsyncStateMachine(typeof(<WaitDeselectEnd>d__21))]
			private unsafe ETTask WaitDeselectEnd()
			{
				<WaitDeselectEnd>d__21 obj = default;
				obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
				obj.<>4__this = this;
				obj.<>1__state = -1;
				((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
				return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
			}

			private void OnPointerEnter()
			{
				int num = 2;
				while (true)
				{
					switch (num)
					{
					case 1:
						((IntelReportPanel.IntelTab)(this)).CrossFade((string)("Highlighted"));
						return;
					case 0:
						if (!((IntelReportPanel.IntelTab)(this)).IsDeselecting)
						{
							num = 1;
							continue;
						}
						return;
					}
					_hover = (byte)(1) != 0;
					if (!((IntelReportPanel.IntelTab)(this)).IsSelected)
					{
						num = 0;
						continue;
					}
					return;
				}
			}

			private void OnPointerExit()
			{
				int num = 2;
				while (true)
				{
					switch (num)
					{
					case 0:
						if (!((IntelReportPanel.IntelTab)(this)).IsDeselecting)
						{
							num = 1;
							continue;
						}
						return;
					case 1:
						((IntelReportPanel.IntelTab)(this)).CrossFadeAtEnd((string)("Selectd"));
						return;
					}
					_hover = (byte)(0) != 0;
					if (!((IntelReportPanel.IntelTab)(this)).IsSelected)
					{
						num = 0;
						continue;
					}
					return;
				}
			}

			private bool IsAnimatorReady()
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 2:
						return ((Behaviour)(_animator)).isActiveAndEnabled;
					case 0:
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
					num = ((!(UnityEngine.Object)(_animator) != (UnityEngine.Object)(null)) ? 0 : 2);
				}
			}

			private void CrossFade(string state)
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					default:
						if (((IntelReportPanel.IntelTab)(this)).IsAnimatorReady())
						{
							break;
						}
						return;
					case 1:
						((Animator)(_animator)).CrossFadeInFixedTime((string)(state), (1657413863), (0), (1913848805));
						return;
					}
					num = 1;
				}
			}

			private void PlayFromStart(string state)
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					default:
						if (((IntelReportPanel.IntelTab)(this)).IsAnimatorReady())
						{
							break;
						}
						return;
					case 1:
						((Animator)(_animator)).Play((string)(state), (ExprUtility.Multiply((-1691519837), (0))), (1913848805));
						return;
					}
					num = 1;
				}
			}

			private void PlayAtEnd(string state)
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 1:
						((Animator)(_animator)).Play((string)(state), (0), (1908845755));
						return;
					}
					if (((IntelReportPanel.IntelTab)(this)).IsAnimatorReady())
					{
						num = 1;
						continue;
					}
					return;
				}
			}

			private void CrossFadeAtEnd(string state)
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 1:
						((Animator)(_animator)).CrossFadeInFixedTime((string)(state), (1657413863), (0), (1908845755));
						return;
					}
					if (((IntelReportPanel.IntelTab)(this)).IsAnimatorReady())
					{
						num = 1;
						continue;
					}
					return;
				}
			}

			private static long GetClipMs(Animator animator, string clipName)
			{
				int num = 2;
				RuntimeAnimatorController runtimeAnimatorController = default;
				object obj2 = default;
				AnimationClip animationClip = default;
				int num2 = default;
				AnimationClip[] array = default;
				while (true)
				{
					object obj;
					switch (num)
					{
					case 10:
						runtimeAnimatorController = (RuntimeAnimatorController)obj2;
						num = ((UnityEngine.Object)(runtimeAnimatorController) == (UnityEngine.Object)(null) ? 1 : 8);
						break;
					case 7:
						return Mathf.CeilToInt((((AnimationClip)(animationClip)).length * 474423589));
					case 1:
						return 0;
					case 6:
						num = ((num2 >= array.Length) ? 3 : 0);
						break;
					default:
						if ((UnityEngine.Object)(animator) != (UnityEngine.Object)(null))
						{
							num = 5;
							break;
						}
						obj = null;
						goto IL_0184;
					case 5:
						obj = ((Animator)(animator)).runtimeAnimatorController;
						goto IL_0184;
					case 9:
						num2 += ExprUtility.Xor((-2097817526), (-2097817525));
						goto IL_0178;
					case 0:
						animationClip = array[num2];
						if ((UnityEngine.Object)(animationClip) != (UnityEngine.Object)(null))
						{
							num = 4;
							break;
						}
						goto IL_00e0;
					case 8:
						array = ((RuntimeAnimatorController)(runtimeAnimatorController)).animationClips;
						num2 = 0;
						goto IL_0178;
					case 4:
						if (((UnityEngine.Object)(animationClip)).name == clipName)
						{
							num = 7;
							break;
						}
						goto IL_00e0;
					case 3:
						{
							Log.Warning((string)(ZString.Format((string)("[IntelReportPanel] {0} 上未找到动画片段 {1}"), (string)(((UnityEngine.Object)(animator)).name), (string)(clipName))));
							return 0;
						}
						IL_00e0:
						num = 9;
						break;
						IL_0178:
						num = 6;
						break;
						IL_0184:
						obj2 = obj;
						num = 10;
						break;
					}
				}
			}
		}

		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Comparison<CultivationScriptBoardPreviewData> <>9__21_0;

			public static Comparison<CultivationScriptAchievementPreviewData> <>9__23_0;

			public static Func<cfg.Cultivation.CCultivationChapter, int> <>9__37_0;

			internal int <UpdateChipBoxData>b__21_0(CultivationScriptBoardPreviewData a, CultivationScriptBoardPreviewData b)
			{
				return ((CultivationScriptBoardPreviewData)(b)).Unlocked.CompareTo(((CultivationScriptBoardPreviewData)(a)).Unlocked);
			}

			internal int <UpdateAchievementData>b__23_0(CultivationScriptAchievementPreviewData x, CultivationScriptAchievementPreviewData y)
			{
				return ((CultivationScriptAchievementPreviewData)(y)).CompeteTimestamp.CompareTo(((CultivationScriptAchievementPreviewData)(x)).CompeteTimestamp);
			}

			internal int <GetCoreBoxUnlockConditionText>b__37_0(cfg.Cultivation.CCultivationChapter chapter)
			{
				return ((cfg.Cultivation.CCultivationChapter)(chapter)).Order;
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass21_0
		{
			public int boardId;

			internal bool <UpdateChipBoxData>b__1(CultivationScriptBoardPreviewData board)
			{
				return ((CultivationScriptBoardPreviewData)(board)).BoardID == boardId;
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass21_1
		{
			public HashSet<int> obtainableBoardIds;

			internal bool <UpdateChipBoxData>b__2(CultivationScriptBoardPreviewData board)
			{
				return ((HashSet<int>)(obtainableBoardIds)).Contains((((CultivationScriptBoardPreviewData)(board)).BoardID));
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass27_0
		{
			public IntelReportPanel <>4__this;

			public int index;

			internal void <ReflectionCardItemRender>b__0(Item_ExpCard_Origin cardItem, Item_ExpCard_OriginData d)
			{
				((IntelReportPanel)(<>4__this)).ClickTipsCall((index), (Item_ExpCard_Origin)(cardItem), (Item_ExpCard_OriginData)(d));
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass38_0
		{
			public int scriptId;

			public int chessBoxID;

			public Func<cfg.Cultivation.InquiryRewardBase, bool> <>9__1;

			internal bool <FindCoreBoxInquiryUnlockText>b__0(cfg.Cultivation.CInquiryStory story)
			{
				int num = 4;
				List<cfg.Cultivation.InquiryRewardBase> list = default;
				Func<cfg.Cultivation.InquiryRewardBase, bool> func = default;
				while (true)
				{
					List<cfg.Cultivation.InquiryRewardBase> list2;
					Func<cfg.Cultivation.InquiryRewardBase, bool> func2;
					switch (num)
					{
					case 0:
						list2 = list;
						func2 = (<>9__1 = (cfg.Cultivation.InquiryRewardBase reward) =>
						{
							int num2 = 0;
							cfg.Cultivation.UnlockBoard unlockBoard = default;
							while (true)
							{
								switch (num2)
								{
								default:
									unlockBoard = reward as cfg.Cultivation.UnlockBoard;
									num2 = ((unlockBoard == null) ? 2 : 1);
									break;
								case 1:
									return ((cfg.Cultivation.UnlockBoard)(unlockBoard)).BoardID == chessBoxID;
								case 2:
									return (byte)(0) != 0;
								}
							}
						});
						goto IL_0099;
					case 2:
						list2 = ((cfg.Cultivation.CInquiryStory)(story)).InquiryRewardList;
						func2 = <>9__1;
						if (func2 == null)
						{
							func = func2;
							list = list2;
							num = 0;
							break;
						}
						goto IL_0099;
					default:
						num = ((((cfg.Cultivation.CInquiryStory)(story)).ScriptID != scriptId) ? 3 : 2);
						break;
					case 1:
						return ((IEnumerable<cfg.Cultivation.InquiryRewardBase>)(list)).Any((Func<cfg.Cultivation.InquiryRewardBase, bool>)(func));
					case 3:
						{
							return (byte)(0) != 0;
						}
						IL_0099:
						func = func2;
						list = list2;
						num = 1;
						break;
					}
				}
			}

			internal bool <FindCoreBoxInquiryUnlockText>b__1(cfg.Cultivation.InquiryRewardBase reward)
			{
				int num = 0;
				cfg.Cultivation.UnlockBoard unlockBoard = default;
				while (true)
				{
					switch (num)
					{
					case 1:
						return ((cfg.Cultivation.UnlockBoard)(unlockBoard)).BoardID == chessBoxID;
					case 2:
						return (byte)(0) != 0;
					}
					unlockBoard = reward as cfg.Cultivation.UnlockBoard;
					num = ((unlockBoard == null) ? 2 : 1);
				}
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnOpen>d__52 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public IntelReportPanel <>4__this;

			public int scriptId;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				IntelReportPanel intelReportPanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num == 0) ? 0 : 6);
					CultivationCycleScriptDetailData cultivationCycleScriptDetailData = default;
					ETTask eTTask = default;
					ScenarioComponent scenarioComponent = default;
					while (true)
					{
						switch (num2)
						{
						case 3:
							intelReportPanel._previewdata = cultivationCycleScriptDetailData;
							num2 = ((intelReportPanel._previewdata == null) ? 8 : 5);
							continue;
						case 9:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 10:
							cultivationCycleScriptDetailData = ((ScenarioComponent)(scenarioComponent)).GetGrandSlamScript((scriptId));
							goto IL_014c;
						case 2:
							((UIStateBinder)(((IntelReportPanelBase)(intelReportPanel)).u_ComTabState)).ApplyState((intelReportPanel._currentTabIndex));
							goto IL_02a3;
						case 8:
							Log.Error((string)(ZString.Format((string)("{0}剧本ID错误"), (scriptId))));
							flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							break;
						case 1:
							((IntelReportPanel)(intelReportPanel)).PlayCurrentListShow();
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 9;
								continue;
							}
							goto IL_0140;
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0140;
						default:
							((IntelReportPanel)(intelReportPanel)).StopListAnimations();
							scenarioComponent = ((Entity)(YIUIComponent.ClientScene)).ScenarioComp();
							cultivationCycleScriptDetailData = ((ScenarioComponent)(scenarioComponent)).GetCycleScript((scriptId));
							if (cultivationCycleScriptDetailData == null)
							{
								num2 = 10;
								continue;
							}
							goto IL_014c;
						case 7:
							cultivationCycleScriptDetailData = ((IntelReportPanel)(intelReportPanel)).CreatePreviewFromStory((CultivationStoryScriptDetailData)(((ScenarioComponent)(scenarioComponent)).GetStoryScript((scriptId))));
							goto IL_02c7;
						case 5:
							intelReportPanel._currentTabIndex = 0;
							((IntelReportPanel)(intelReportPanel)).UpdateListVisibility();
							((IntelReportPanel)(intelReportPanel)).UpdateData((0));
							((IntelReportPanel)(intelReportPanel)).ResetTabs((ExprUtility.Multiply((-1691519837), (0))));
							if ((UnityEngine.Object)(((IntelReportPanelBase)(intelReportPanel)).u_ComTabState) != (UnityEngine.Object)(null))
							{
								num2 = 2;
								continue;
							}
							goto IL_02a3;
						case 4:
							{
								((ETTask)(eTTask)).GetResult();
								flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
								break;
							}
							IL_02c7:
							num2 = 3;
							continue;
							IL_0140:
							num2 = 4;
							continue;
							IL_02a3:
							num2 = 1;
							continue;
							IL_014c:
							if (cultivationCycleScriptDetailData == null)
							{
								num2 = 7;
								continue;
							}
							goto IL_02c7;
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
		private struct <PlayListShowAsync>d__42<TData, TItem> : IAsyncStateMachine where TItem : UIBase
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public int delayFrame;

			public int intervalFrame;

			public ETCancellationToken token;

			public IntelReportPanel <>4__this;

			public List<(TItem Item, int Index, int Version)> items;

			public YIUILoopScroll<TData, TItem> loop;

			private int <i>5__2;

			private long <targetMs>5__3;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				int num = <>1__state;
				IntelReportPanel intelReportPanel = <>4__this;
				try
				{
					try
					{
						long num2;
						if (num != 0)
						{
							num2 = 0;
							<i>5__2 = ExprUtility.Multiply((-1691519837), (0));
							goto IL_02c8;
						}
						ETTask awaiter = (ETTask)<>u__1;
						<>u__1 = null;
						num = (<>1__state = -1);
						goto IL_0125;
						IL_0131:
						if (!((ETCancellationToken)(token)).IsDispose() && !(UnityEngine.Object)(intelReportPanel.OwnerGameObject) == (UnityEngine.Object)(null) && ((GameObject)(intelReportPanel.OwnerGameObject)).activeInHierarchy)
						{
							num2 = <targetMs>5__3;
							(TItem, int, int) tuple = items[<i>5__2];
							UIAnimationAdapter uIAnimationAdapter = default;
							UnityEngine.Animation animation = default;
							UIAnimEventItem uIAnimEventItem = default;
							if (!(UnityEngine.Object)(tuple.Item1.OwnerGameObject) == (UnityEngine.Object)(null) && ((GameObject)(tuple.Item1.OwnerGameObject)).activeInHierarchy && intelReportPanel._itemRenderVersions.TryGetValue(tuple.Item1, out var value) && value == tuple.Item3 && loop.GetItemIndex(tuple.Item1) == tuple.Item2 && IntelReportPanel.TryGetListShow((UIBase)(tuple.Item1), out uIAnimationAdapter, out animation, out uIAnimEventItem))
							{
								((UnityEngine.AnimationState)(((UnityEngine.Animation)(animation))[(string)(uIAnimEventItem.ClipName)])).time = (1913848805);
								((ETTask)(((UIAnimationAdapter)(uIAnimationAdapter)).Play((string)(uIAnimEventItem.ClipName), (((byte)(0))) != 0, (0), (((byte)(0))) != 0, (uIAnimEventItem.layer), (ETCancellationToken)(null), (1913848805), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).Coroutine();
							}
							int num3 = <i>5__2;
							<i>5__2 = num3 + (1);
							goto IL_02c8;
						}
						goto end_IL_0011;
						IL_0125:
						((ETTask)(awaiter)).GetResult();
						goto IL_0131;
						IL_02c8:
						if (<i>5__2 < items.Count)
						{
							<targetMs>5__3 = (delayFrame + (long)<i>5__2 * (long)intervalFrame) * (1000) / (0x23965891 ^ 597055631);
							if (<targetMs>5__3 > num2)
							{
								awaiter = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitAsync((<targetMs>5__3 - num2), (ETCancellationToken)(token), (((byte)(0))) != 0))).GetAwaiter();
								if (!((ETTask)(awaiter)).IsCompleted)
								{
									num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
									<>u__1 = awaiter;
									<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
									return;
								}
								goto IL_0125;
							}
							goto IL_0131;
						}
						end_IL_0011:;
					}
					finally
					{
						if (num < ExprUtility.Multiply((-1691519837), (0)) && intelReportPanel._listShowToken == token)
						{
							intelReportPanel._listShowToken = null;
						}
					}
				}
				catch (Exception ex)
				{
					<>1__state = -2;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex));
					return;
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

		private CultivationCycleScriptDetailData _previewdata;

		private int _currentTabIndex = -1;

		private IntelTab[] _tabs = Array.Empty<IntelTab>();

		private List<int> _rewardTypeList = new List<int>();

		private YIUILoopScroll<int, Item_Goods_4> _rewardLoop;

		private const int ListAnimationFps = 30;

		private const int Play_ui_common_close = 30010;

		private bool _preparingList;

		private ETCancellationToken _listShowToken;

		private readonly Dictionary<UIBase, int> _itemRenderVersions = new Dictionary<UIBase, int>();

		private readonly HashSet<UnityEngine.Animation> _itemAnimations = new HashSet<UnityEngine.Animation>();

		private YIUILoopScroll<CultivationScriptSchedulePreviewData, Item_Schedule> _scheduleLoop;

		private YIUILoopScroll<CultivationScriptAchievementPreviewData, Item_Achievement_1> _achievementLoop;

		private YIUILoopScroll<CultivationScriptBoardPreviewData, Item_CoreBox> _coreBoxLoop;

		private YIUILoopScroll<Item_ExpCard_OriginData, Item_ExpCard_Origin> _reflectionCardLoop;

		private readonly List<Item_ExpCard_OriginData> _reflectionCardOriginList = new List<Item_ExpCard_OriginData>();

		private readonly List<CultivationScriptChessPreviewData> _reflectionCardPreviews = new List<CultivationScriptChessPreviewData>();

		private const int CoreBoxLocalNumberedInquiryTextId = 303084;

		private const int CoreBoxChapterNumberedInquiryTextId = 303085;

		private const int CoreBoxLocalInquiryTextId = 303086;

		private const int CoreBoxChapterInquiryTextId = 303087;

		private const int CoreBoxLockedTextId = 303088;

		private void UpdateScheduleData()
		{
			((YIUILoopScroll<CultivationScriptSchedulePreviewData, Item_Schedule>)(_scheduleLoop)).SetDataRefresh((IList<CultivationScriptSchedulePreviewData>)(((CultivationCycleScriptDetailData)(_previewdata)).SchedulePreviews));
		}

		private void ScheduleItemRender(int index, CultivationScriptSchedulePreviewData data, Item_Schedule item, bool select)
		{
			((Item_Schedule)(item)).UpdateData((CultivationScriptSchedulePreviewData)(data));
			((IntelReportPanel)(this)).PrepareListItem((UIBase)(item));
		}

		private void UpdateReflectionData()
		{
			switch (0)
			{
			}
			((CultivationCycleScriptDetailData)(_previewdata)).ChessPreviews.Sort(CompareCultivationChess);
			_reflectionCardOriginList.Clear();
			_reflectionCardPreviews.Clear();
			List<CultivationScriptChessPreviewData>.Enumerator enumerator = ((CultivationCycleScriptDetailData)(_previewdata)).ChessPreviews.GetEnumerator();
			try
			{
				CultivationScriptChessPreviewData current = default;
				cfg.Board.CChess cChess = default;
				while (true)
				{
					IL_0087:
					int num = 0;
					while (true)
					{
						switch (num)
						{
						case 0:
							if (!enumerator.MoveNext())
							{
								goto end_IL_006f;
							}
							num = 3;
							continue;
						case 2:
							Log.LogWarning((string)("[IntelReportPanel] 心得卡 ChessID={0} 无对应 Chess 配置，跳过"), (((CultivationScriptChessPreviewData)(current)).ChessID));
							break;
						default:
							current = enumerator.Current;
							cChess = ItemHelper.GetChessCfgByItemID((((CultivationScriptChessPreviewData)(current)).ChessID));
							num = ((cChess == null) ? 2 : 1);
							continue;
						case 1:
							_reflectionCardOriginList.Add(new Item_ExpCard_OriginData
							{
								confID = ((cfg.Board.CChess)(cChess)).Id,
								lv = (1),
								rarity = (int)((CultivationScriptChessPreviewData)(current)).ChessRarity
							});
							_reflectionCardPreviews.Add(current);
							break;
						}
						goto IL_0087;
						continue;
						end_IL_006f:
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
			((YIUILoopScroll<Item_ExpCard_OriginData, Item_ExpCard_Origin>)(_reflectionCardLoop)).SetDataRefresh((IList<Item_ExpCard_OriginData>)(_reflectionCardOriginList));
		}

		private int CompareCultivationChess(CultivationScriptChessPreviewData a, CultivationScriptChessPreviewData b)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 2:
					return ((CultivationScriptChessPreviewData)(b)).ChessRarity.CompareTo(((CultivationScriptChessPreviewData)(a)).ChessRarity);
				case 4:
					return ((CultivationScriptChessPreviewData)(b)).Unlocked.CompareTo(((CultivationScriptChessPreviewData)(a)).Unlocked);
				case 3:
					num = ((((CultivationScriptChessPreviewData)(a)).ChessRarity != ((CultivationScriptChessPreviewData)(b)).ChessRarity) ? 2 : 1);
					break;
				default:
					num = ((((CultivationScriptChessPreviewData)(a)).Unlocked != ((CultivationScriptChessPreviewData)(b)).Unlocked) ? 4 : 3);
					break;
				case 1:
					return 0;
				}
			}
		}

		private void UpdateChipBoxData()
		{
			int num = 1;
			cfg.Cultivation.CCultivationScript cCultivationScript = default;
			bool flag = default;
			<>c__DisplayClass21_1 obj2 = default;
			cfg.Cultivation.CInquiryStory current = default;
			cfg.Cultivation.UnlockBoard unlockBoard = default;
			<>c__DisplayClass21_0 obj = default;
			CultivationScriptBoardPreviewData item = default;
			List<CultivationScriptBoardPreviewData> list3 = default;
			int num2 = default;
			CultivationScriptBoardPreviewData cultivationScriptBoardPreviewData3 = default;
			ScenarioComponent scenarioComponent = default;
			Comparison<CultivationScriptBoardPreviewData> comparison = default;
			List<CultivationScriptBoardPreviewData> list4 = default;
			while (true)
			{
				List<CultivationScriptBoardPreviewData> list;
				switch (num)
				{
				case 2:
					((YIUILoopScroll<CultivationScriptBoardPreviewData, Item_CoreBox>)(_coreBoxLoop)).SetDataRefresh((IList<CultivationScriptBoardPreviewData>)(Array.Empty<CultivationScriptBoardPreviewData>()));
					return;
				default:
					cCultivationScript = ((cfg.Cultivation.TbCultivationScript)(((Tables)(CfgManager.tables)).TbCultivationScript)).GetOrDefault((((CultivationCycleScriptDetailData)(_previewdata)).ScriptID));
					num = ((cCultivationScript == null) ? 2 : 0);
					break;
				case 0:
				{
					flag = ((CultivationCycleScriptDetailData)(_previewdata)).ScriptType == (cfg.Cultivation.EScriptType)2;
					list = ((CultivationCycleScriptDetailData)(_previewdata)).BoardPreviews;
					if (((cfg.Cultivation.CCultivationScript)(cCultivationScript)).PreviewBoard.Count > 0)
					{
						num = 3;
						break;
					}
					num = ((!flag) ? 2 : 1);
					while (true)
					{
						switch (num)
						{
						case 2:
							break;
						default:
							goto IL_027f;
						case 0:
							goto end_IL_0238;
						}
						if (((CultivationCycleScriptDetailData)(_previewdata)).ScriptType == cfg.Cultivation.EScriptType.Cultivation)
						{
							num = 0;
							continue;
						}
						goto IL_04d7;
						IL_027f:
						list = new List<CultivationScriptBoardPreviewData>(list);
						goto IL_04d7;
						continue;
						end_IL_0238:
						break;
					}
					obj2 = new <>c__DisplayClass21_1();
					obj2.obtainableBoardIds = new HashSet<int>(((cfg.Cultivation.CCultivationScript)(cCultivationScript)).UnlockBoard);
					List<cfg.Cultivation.CInquiryStory>.Enumerator enumerator2 = ((cfg.Cultivation.TbInquiryStory)(((Tables)(CfgManager.tables)).TbInquiryStory)).DataList.GetEnumerator();
					try
					{
						while (true)
						{
							switch (0)
							{
							default:
								if (!enumerator2.MoveNext())
								{
									break;
								}
								num = 0;
								while (true)
								{
									switch (num)
									{
									default:
										current = enumerator2.Current;
										if (((cfg.Cultivation.CInquiryStory)(current)).ScriptID == ((CultivationCycleScriptDetailData)(_previewdata)).ScriptID)
										{
											goto IL_02f2;
										}
										break;
									case 1:
									{
										List<cfg.Cultivation.InquiryRewardBase>.Enumerator enumerator3 = ((cfg.Cultivation.CInquiryStory)(current)).InquiryRewardList.GetEnumerator();
										try
										{
											while (true)
											{
												IL_0375:
												num = 0;
												while (true)
												{
													switch (num)
													{
													default:
														unlockBoard = enumerator3.Current as cfg.Cultivation.UnlockBoard;
														if (unlockBoard != null)
														{
															num = 2;
															continue;
														}
														break;
													case 2:
														((HashSet<int>)(obj2.obtainableBoardIds)).Add((((cfg.Cultivation.UnlockBoard)(unlockBoard)).BoardID));
														break;
													case 0:
														if (enumerator3.MoveNext())
														{
															num = 1;
															continue;
														}
														goto end_IL_034c;
													}
													goto IL_0375;
													continue;
													end_IL_034c:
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
												((IDisposable)enumerator3/*cast due to constrained. prefix*/).Dispose();
												break;
											}
										}
										break;
									}
									}
									break;
									IL_02f2:
									num = 1;
								}
								continue;
							}
							break;
						}
					}
					finally
					{
						switch (0)
						{
						default:
							((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
							break;
						}
					}
					num = 6;
					goto IL_044c;
				}
				case 3:
					{
						list = new List<CultivationScriptBoardPreviewData>(((cfg.Cultivation.CCultivationScript)(cCultivationScript)).PreviewBoard.Count);
						List<int>.Enumerator enumerator = ((cfg.Cultivation.CCultivationScript)(cCultivationScript)).PreviewBoard.GetEnumerator();
						try
						{
							while (true)
							{
								IL_01c8:
								num = 0;
								while (true)
								{
									List<CultivationScriptBoardPreviewData> list2;
									CultivationScriptBoardPreviewData cultivationScriptBoardPreviewData2;
									switch (num)
									{
									default:
									{
										obj = new <>c__DisplayClass21_0();
										obj.boardId = enumerator.Current;
										CultivationScriptBoardPreviewData cultivationScriptBoardPreviewData = ((CultivationCycleScriptDetailData)(_previewdata)).BoardPreviews.Find(obj.<UpdateChipBoxData>b__1);
										list2 = list;
										cultivationScriptBoardPreviewData2 = cultivationScriptBoardPreviewData;
										if (cultivationScriptBoardPreviewData2 == null)
										{
											item = cultivationScriptBoardPreviewData2;
											list3 = list2;
											num = 3;
											continue;
										}
										break;
									}
									case 3:
										list2 = list3;
										cultivationScriptBoardPreviewData2 = new CultivationScriptBoardPreviewData();
										((CultivationScriptBoardPreviewData)(cultivationScriptBoardPreviewData2)).BoardID = (obj.boardId);
										((CultivationScriptBoardPreviewData)(cultivationScriptBoardPreviewData2)).Unlocked = ((((cfg.Cultivation.CCultivationScript)(cCultivationScript)).UnlockBoard.Contains(obj.boardId) ? ((byte)1) : ((byte)0))) != 0;
										break;
									case 0:
										if (enumerator.MoveNext())
										{
											num = 1;
											continue;
										}
										goto end_IL_010f;
									case 2:
										goto IL_01d4;
									}
									item = cultivationScriptBoardPreviewData2;
									list3 = list2;
									num = 2;
									continue;
									IL_01d4:
									list3.Add(item);
									goto IL_01c8;
									continue;
									end_IL_010f:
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
						goto IL_04d7;
					}
					IL_044c:
					while (true)
					{
						List<CultivationScriptBoardPreviewData> list5;
						Comparison<CultivationScriptBoardPreviewData> comparison2;
						switch (num)
						{
						case 3:
							break;
						case 1:
						{
							List<CultivationScriptBoardPreviewData> list6 = list;
							int index = num2;
							CultivationScriptBoardPreviewData cultivationScriptBoardPreviewData4 = new CultivationScriptBoardPreviewData();
							((CultivationScriptBoardPreviewData)(cultivationScriptBoardPreviewData4)).BoardID = (((CultivationScriptBoardPreviewData)(cultivationScriptBoardPreviewData3)).BoardID);
							((CultivationScriptBoardPreviewData)(cultivationScriptBoardPreviewData4)).Unlocked = (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0;
							list6[index] = cultivationScriptBoardPreviewData4;
							goto IL_0540;
						}
						case 7:
							scenarioComponent = ((Entity)(YIUIComponent.ClientScene)).ScenarioComp();
							num2 = ExprUtility.Multiply((-1691519837), (0));
							goto IL_05a8;
						case 4:
							list5 = list;
							comparison2 = <>c.<>9__21_0;
							if (comparison2 == null)
							{
								comparison = comparison2;
								list4 = list5;
								num = 5;
								continue;
							}
							goto IL_0619;
						default:
							goto end_IL_044c;
						case 2:
							if (((ScenarioComponent)(scenarioComponent)).IsBoardUnlockedInChapterCycleScripts((((CultivationScriptBoardPreviewData)(cultivationScriptBoardPreviewData3)).BoardID)))
							{
								num = 1;
								continue;
							}
							goto IL_0540;
						case 8:
							num2 = ExprUtility.Add((num2), (1));
							goto IL_05a8;
						case 5:
							list5 = list4;
							comparison2 = (<>c.<>9__21_0 = (CultivationScriptBoardPreviewData a, CultivationScriptBoardPreviewData b) => ((CultivationScriptBoardPreviewData)(b)).Unlocked.CompareTo(((CultivationScriptBoardPreviewData)(a)).Unlocked));
							goto IL_0619;
						case 0:
							cultivationScriptBoardPreviewData3 = list[num2];
							if (!((CultivationScriptBoardPreviewData)(cultivationScriptBoardPreviewData3)).Unlocked)
							{
								num = 2;
								continue;
							}
							goto IL_0540;
						case 9:
							{
								list4.Sort(comparison);
								((YIUILoopScroll<CultivationScriptBoardPreviewData, Item_CoreBox>)(_coreBoxLoop)).SetDataRefresh((IList<CultivationScriptBoardPreviewData>)(list));
								return;
							}
							IL_05a8:
							num = 3;
							continue;
							IL_0540:
							num = 8;
							continue;
							IL_0619:
							comparison = comparison2;
							list4 = list5;
							num = 9;
							continue;
						}
						if (num2 >= list.Count)
						{
							goto IL_05c0;
						}
						num = 0;
						continue;
						end_IL_044c:
						break;
					}
					list = list.FindAll(obj2.<UpdateChipBoxData>b__2);
					goto IL_04d7;
					IL_05c0:
					num = 4;
					goto IL_044c;
					IL_04d7:
					if (flag)
					{
						num = 7;
						goto IL_044c;
					}
					goto IL_05c0;
				}
			}
		}

		private void CoreBoxItemRender(int index, CultivationScriptBoardPreviewData data, Item_CoreBox item, bool select)
		{
			((Item_CoreBoxBase)(item)).u_ComClickableUIButton.btnAudioId = 30040;
			((Item_CoreBox)(item)).SetData((((CultivationScriptBoardPreviewData)(data)).BoardID), ((((CultivationScriptBoardPreviewData)(data)).Unlocked ? ((byte)1) : ((byte)0))) != 0, (Action<RectTransform, int>)((Action<RectTransform, int>)((RectTransform itemRect, int boardId) =>
			{
				((IntelReportPanel)(this)).ShowCoreBoxTips((RectTransform)(itemRect), (boardId), ((((CultivationScriptBoardPreviewData)(data)).Unlocked ? ((byte)1) : ((byte)0))) != 0);
			})), (Action<RectTransform, int, bool>)(new Action<RectTransform, int, bool>(CoreBoxClickCallback)));
			((IntelReportPanel)(this)).PrepareListItem((UIBase)(item));
		}

		private void UpdateAchievementData()
		{
			int num = 1;
			Comparison<CultivationScriptAchievementPreviewData> comparison = default;
			List<CultivationScriptAchievementPreviewData> list = default;
			while (true)
			{
				List<CultivationScriptAchievementPreviewData> list2;
				Comparison<CultivationScriptAchievementPreviewData> comparison2;
				switch (num)
				{
				default:
					list2 = ((CultivationCycleScriptDetailData)(_previewdata)).AchievementPreviews;
					comparison2 = <>c.<>9__23_0;
					if (comparison2 == null)
					{
						comparison = comparison2;
						list = list2;
						num = 0;
						break;
					}
					goto IL_0061;
				case 0:
					list2 = list;
					comparison2 = (<>c.<>9__23_0 = (CultivationScriptAchievementPreviewData x, CultivationScriptAchievementPreviewData y) => ((CultivationScriptAchievementPreviewData)(y)).CompeteTimestamp.CompareTo(((CultivationScriptAchievementPreviewData)(x)).CompeteTimestamp));
					goto IL_0061;
				case 2:
					{
						list.Sort(comparison);
						((YIUILoopScroll<CultivationScriptAchievementPreviewData, Item_Achievement_1>)(_achievementLoop)).SetDataRefresh((IList<CultivationScriptAchievementPreviewData>)(((CultivationCycleScriptDetailData)(_previewdata)).AchievementPreviews));
						return;
					}
					IL_0061:
					comparison = comparison2;
					list = list2;
					num = 2;
					break;
				}
			}
		}

		private void AchievementItemRender(int index, CultivationScriptAchievementPreviewData data, Item_Achievement_1 item, bool select)
		{
			((Item_Achievement_1)(item)).UpdateData((CultivationScriptAchievementPreviewData)(data));
			((IntelReportPanel)(this)).PrepareListItem((UIBase)(item));
		}

		private void UpdateRewardData()
		{
			switch (0)
			{
			}
			_rewardTypeList = new List<int>();
			List<int>.Enumerator enumerator = ((CultivationCycleScriptDetailData)(_previewdata)).DropRewardTypes.GetEnumerator();
			try
			{
				while (true)
				{
					IL_0074:
					int num = 1;
					while (true)
					{
						switch (num)
						{
						case 1:
							if (!enumerator.MoveNext())
							{
								goto end_IL_0043;
							}
							num = 0;
							continue;
						}
						int current = enumerator.Current;
						_rewardTypeList.Add(current);
						goto IL_0074;
						continue;
						end_IL_0043:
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
			((YIUILoopScroll<int, Item_Goods_4>)(_rewardLoop)).SetDataRefresh((IList<int>)(_rewardTypeList));
		}

		private void RewardItemRender(int index, int data, Item_Goods_4 reward, bool select)
		{
			((Item_Goods_4)(reward)).UpdateData((data));
		}

		private void ReflectionCardItemRender(int index, Item_ExpCard_OriginData data, Item_ExpCard_Origin item, bool select)
		{
			int num = 2;
			<>c__DisplayClass27_0 obj = default;
			int num2 = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				case 1:
					num3 = (((CultivationScriptChessPreviewData)(_reflectionCardPreviews[obj.index])).Unlocked ? 1 : 0);
					goto IL_00ee;
				case 3:
					num3 = 0;
					goto IL_00ee;
				case 4:
					if (obj.index < _reflectionCardPreviews.Count)
					{
						num = 1;
						break;
					}
					goto IL_0022;
				default:
					obj = new <>c__DisplayClass27_0();
					obj.<>4__this = this;
					obj.index = index;
					((Item_ExpCard_Origin)(item)).UpdateData((Item_ExpCard_OriginData)(data));
					((Behaviour)(((Item_ExpCard_OriginBase)(item)).u_ComClickableUIPointerEventCapture)).enabled = (((byte)(0))) != 0;
					if (obj.index >= ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 4;
						break;
					}
					goto IL_0022;
				case 0:
					{
						bool flag = (byte)num2 != 0;
						((Item_ExpCard_Origin)(item)).SetLockState(((((flag ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0);
						((Item_ExpCard_Origin)(item)).SetClickCallback((Action<Item_ExpCard_Origin, Item_ExpCard_OriginData>)(new Action<Item_ExpCard_Origin, Item_ExpCard_OriginData>(obj.<ReflectionCardItemRender>b__0)));
						((IntelReportPanel)(this)).PrepareListItem((UIBase)(item));
						return;
					}
					IL_00ee:
					num2 = num3;
					num = 0;
					break;
					IL_0022:
					num = 3;
					break;
				}
			}
		}

		private void UpdateData(int index)
		{
			switch (0)
			{
			default:
				_preparingList = (byte)(1) != 0;
				try
				{
					int num;
					switch (index)
					{
					default:
						num = 3;
						goto IL_0033;
					case 1:
						num = 1;
						goto IL_0033;
					case 2:
						num = 2;
						goto IL_0033;
					case 3:
						num = 0;
						goto IL_0033;
					case 0:
						{
							num = 4;
							goto IL_0033;
						}
						IL_0033:
						switch (num)
						{
						case 2:
							((IntelReportPanel)(this)).UpdateChipBoxData();
							break;
						case 1:
							((IntelReportPanel)(this)).UpdateAchievementData();
							break;
						default:
							((IntelReportPanel)(this)).UpdateScheduleData();
							break;
						case 0:
							((IntelReportPanel)(this)).UpdateReflectionData();
							break;
						case 3:
							((IntelReportPanel)(this)).UpdateRewardData();
							return;
						}
						goto default;
					}
				}
				finally
				{
					switch (0)
					{
					default:
						_preparingList = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
						break;
					}
				}
			}
		}

		private void ClickTipsCall(int index, Item_ExpCard_Origin cardItem, Item_ExpCard_OriginData data)
		{
			int num = 7;
			CultivationInquiryInfo cultivationInquiryInfo2 = default;
			List<CultivationInquiryBigStoryInfo> list = default;
			object obj2 = default;
			CultivationInquiryStoryInfo cultivationInquiryStoryInfo = default;
			int scriptID = default;
			cfg.Cultivation.TbInquiryStory tbInquiryStory = default;
			int num3 = default;
			CultivationInquiryBigStoryInfo cultivationInquiryBigStoryInfo = default;
			CultivationScriptChessPreviewData cultivationScriptChessPreviewData = default;
			string text2 = default;
			Cfg.Cultivation.InquiryRewardBase current = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 5:
				{
					CultivationInquiryInfo cultivationInquiryInfo = ((CultivationCycleScriptDetailData)(_previewdata)).InquiryInfo;
					if (cultivationInquiryInfo == null)
					{
						cultivationInquiryInfo2 = cultivationInquiryInfo;
						num = 0;
					}
					else
					{
						cultivationInquiryInfo2 = cultivationInquiryInfo;
						num = 4;
					}
					continue;
				}
				case 9:
					list = (List<CultivationInquiryBigStoryInfo>)obj2;
					if (list != null)
					{
						num = 1;
						continue;
					}
					goto IL_03f1;
				case 4:
				{
					CultivationInquiryStoryInfo storyInfo = cultivationInquiryInfo2.StoryInfo;
					if (storyInfo == null)
					{
						cultivationInquiryStoryInfo = storyInfo;
						num = 8;
					}
					else
					{
						cultivationInquiryStoryInfo = storyInfo;
						num = 10;
					}
					continue;
				}
				case 1:
					scriptID = ((CultivationCycleScriptDetailData)(_previewdata)).InquiryInfo.StoryInfo.ScriptID;
					tbInquiryStory = ((Tables)(CfgManager.tables)).TbInquiryStory;
					num3 = 0;
					goto IL_03fa;
				case 2:
					cultivationInquiryBigStoryInfo = list[num3];
					if (cultivationInquiryBigStoryInfo.RewardList != null)
					{
						num = 11;
						continue;
					}
					goto IL_03e8;
				case 0:
					obj = null;
					break;
				case 3:
					if (index < _reflectionCardPreviews.Count)
					{
						num = 6;
						continue;
					}
					goto IL_03f1;
				case 8:
					obj = null;
					break;
				case 10:
					obj = cultivationInquiryStoryInfo.BigStoryInfo;
					break;
				case 6:
					cultivationScriptChessPreviewData = _reflectionCardPreviews[index];
					if (!((CultivationScriptChessPreviewData)(cultivationScriptChessPreviewData)).Unlocked)
					{
						num = 5;
						continue;
					}
					goto IL_03f1;
				default:
					((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30040), (HashSet<ulong>)(null), ((ulong)ExprUtility.Multiply((-1691519837), (0))), (((byte)(0))) != 0, (GameObject)(null), (-1));
					text2 = "";
					if (index >= ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 3;
						continue;
					}
					goto IL_03f1;
				case 11:
					{
						List<Cfg.Cultivation.InquiryRewardBase>.Enumerator enumerator = cultivationInquiryBigStoryInfo.RewardList.GetEnumerator();
						try
						{
							while (true)
							{
								IL_0306:
								num = 2;
								while (true)
								{
									switch (num)
									{
									case 1:
									{
										int num2 = ExprUtility.Add((num3), (ExprUtility.Xor((-2097817526), (-2097817525))));
										string text = Lang.GetText((((cfg.Cultivation.CInquiryStory)(((cfg.Cultivation.TbInquiryStory)(tbInquiryStory)).Get((scriptID), (cultivationInquiryBigStoryInfo.InquiryStoryID)))).StoryTextID), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
										text2 = ZString.Format((string)("完成调查任务0{0}{1}后可解锁"), (num2), (string)(text));
										goto end_IL_0248;
									}
									case 2:
										if (!enumerator.MoveNext())
										{
											goto end_IL_0248;
										}
										num = 0;
										continue;
									default:
										current = enumerator.Current;
										if (((Cfg.Cultivation.InquiryRewardBase)(current)).ValueCase == (Cfg.Cultivation.InquiryRewardBase.ValueOneofCase)3)
										{
											num = 3;
											continue;
										}
										break;
									case 3:
										if (((RepeatedField<int>)(((Cfg.Cultivation.StoreNewCard)(((Cfg.Cultivation.InquiryRewardBase)(current)).StoreNewCard)).CardID)).Contains((((CultivationScriptChessPreviewData)(cultivationScriptChessPreviewData)).ChessID)))
										{
											num = 1;
											continue;
										}
										break;
									}
									goto IL_0306;
									continue;
									end_IL_0248:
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
						num = 2;
						goto IL_039b;
					}
					IL_03fa:
					num = 1;
					goto IL_039b;
					IL_03f1:
					num = 0;
					goto IL_039b;
					IL_039b:
					switch (num)
					{
					case 3:
						break;
					default:
						goto IL_03cf;
					case 1:
						goto IL_03d9;
					case 0:
						((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<Popup_ExpCardPanel, Popup_ExpCardPanelData>((Popup_ExpCardPanelData)(new Popup_ExpCardPanelData
						{
							confID = data.confID,
							lv = data.lv,
							rarity = data.rarity,
							rt = cardItem.OwnerRectTransform,
							unlockConditionText = text2,
							IsClickPenetration = ((byte)(1) != 0),
							ShowStars = ((byte)(0) != 0)
						}), (EWindowOpenOption)(ExprUtility.Multiply((-1691519837), (0)))))).Coroutine();
						return;
					}
					num3 += 1;
					goto IL_03fa;
					IL_03d9:
					if (num3 < list.Count)
					{
						num = 2;
						continue;
					}
					goto IL_03f1;
					IL_03cf:
					if (string.IsNullOrEmpty(text2))
					{
						goto IL_03e8;
					}
					goto IL_03f1;
					IL_03e8:
					num = 3;
					goto IL_039b;
				}
				obj2 = obj;
				num = 9;
			}
		}

		private void CoreBoxClickCallback(RectTransform itemRect, int coreBoxID, bool unlocked)
		{
			if (!unlocked)
			{
				switch (0)
				{
				}
				((IntelReportPanel)(this)).ShowCoreBoxTips((RectTransform)(itemRect), (coreBoxID), (((byte)(0))) != 0);
			}
		}

		private void ShowCoreBoxTips(RectTransform itemRect, int chessBoxID, bool unlocked)
		{
			int num = 1;
			RectTransform rectTransform3 = default;
			int num4 = default;
			RectTransform rectTransform = default;
			int num2 = default;
			object obj = default;
			while (true)
			{
				RectTransform rectTransform2;
				int num3;
				string text;
				switch (num)
				{
				case 3:
					rectTransform2 = rectTransform3;
					num3 = num4;
					text = ((IntelReportPanel)(this)).GetCoreBoxUnlockConditionText((chessBoxID));
					goto IL_005a;
				case 2:
					rectTransform2 = rectTransform3;
					num3 = num4;
					text = string.Empty;
					goto IL_005a;
				case 0:
					{
						UITipsPanelHelper.ShowCoreBoxTips((RectTransform)(rectTransform), (num2), (string)(obj), (TipsAlignCorner)(5), (TipsAlignDir)(1));
						return;
					}
					IL_005a:
					obj = text;
					num2 = num3;
					rectTransform = rectTransform2;
					num = 0;
					continue;
				}
				if (!unlocked)
				{
					num4 = chessBoxID;
					rectTransform3 = itemRect;
					num = 3;
				}
				else
				{
					num4 = chessBoxID;
					rectTransform3 = itemRect;
					num = 2;
				}
			}
		}

		private string GetCoreBoxUnlockConditionText(int chessBoxID)
		{
			int num = 0;
			string text = default;
			List<cfg.Cultivation.CCultivationChapter> list = default;
			ScenarioComponent scenarioComponent = default;
			Func<cfg.Cultivation.CCultivationChapter, int> func = default;
			cfg.Cultivation.CCultivationChapter current = default;
			int num2 = default;
			while (true)
			{
				List<cfg.Cultivation.CCultivationChapter> list2;
				Func<cfg.Cultivation.CCultivationChapter, int> func2;
				switch (num)
				{
				default:
					text = IntelReportPanel.FindCoreBoxInquiryUnlockText((chessBoxID), (((CultivationCycleScriptDetailData)(_previewdata)).ScriptID), (CultivationCycleScriptDetailData)(_previewdata), (string)(string.Empty));
					if (string.IsNullOrEmpty(text))
					{
						num = 3;
						break;
					}
					return text;
				case 1:
					list2 = list;
					func2 = (<>c.<>9__37_0 = (cfg.Cultivation.CCultivationChapter chapter) => ((cfg.Cultivation.CCultivationChapter)(chapter)).Order);
					goto IL_00ca;
				case 3:
					scenarioComponent = ((Entity)(YIUIComponent.ClientScene)).ScenarioComp();
					list2 = ((cfg.Cultivation.TbCultivationChapter)(((Tables)(CfgManager.tables)).TbCultivationChapter)).DataList;
					func2 = <>c.<>9__37_0;
					if (func2 == null)
					{
						func = func2;
						list = list2;
						num = 1;
						break;
					}
					goto IL_00ca;
				case 2:
					{
						using (IEnumerator<cfg.Cultivation.CCultivationChapter> enumerator = ((IEnumerable<cfg.Cultivation.CCultivationChapter>)(list)).OrderBy((Func<cfg.Cultivation.CCultivationChapter, int>)(func)).GetEnumerator())
						{
							while (true)
							{
								IL_0218:
								num = 0;
								while (true)
								{
									switch (num)
									{
									case 2:
										return text;
									default:
										current = enumerator.Current;
										num2 = ((cfg.Cultivation.CCultivationChapter)(current)).CultivationScriptID;
										if (num2 != ((CultivationCycleScriptDetailData)(_previewdata)).ScriptID)
										{
											num = 5;
											continue;
										}
										break;
									case 5:
										if (((CultivationCycleScriptDetailData)(_previewdata)).ScriptType != (cfg.Cultivation.EScriptType)2)
										{
											num = 4;
											continue;
										}
										goto IL_012c;
									case 1:
										text = IntelReportPanel.FindCoreBoxInquiryUnlockText((chessBoxID), (num2), (CultivationCycleScriptDetailData)(((ScenarioComponent)(scenarioComponent)).GetCycleScript((num2))), (string)(Lang.GetText((((cfg.Cultivation.CCultivationChapter)(current)).NameTextID), (((byte)(0))) != 0)));
										if (!string.IsNullOrEmpty(text))
										{
											num = 2;
											continue;
										}
										break;
									case 4:
										if (((cfg.Cultivation.CCultivationChapter)(current)).StoryScriptID != ((CultivationCycleScriptDetailData)(_previewdata)).ScriptID)
										{
											break;
										}
										goto IL_012c;
									case 0:
										{
											if (enumerator.MoveNext())
											{
												num = 3;
												continue;
											}
											goto end_IL_00fa;
										}
										IL_012c:
										num = 1;
										continue;
									}
									goto IL_0218;
									continue;
									end_IL_00fa:
									break;
								}
								break;
							}
						}
						switch (0)
						{
						default:
							Log.Warning((string)(ZString.Format((string)("[IntelReportPanel] 未找到芯盒解锁来源，芯盒ID={0}"), (chessBoxID))));
							return Lang.GetText((303088), (((byte)(0))) != 0);
						}
					}
					IL_00ca:
					func = func2;
					list = list2;
					num = 2;
					break;
				}
			}
		}

		private static string FindCoreBoxInquiryUnlockText(int chessBoxID, int scriptId, CultivationCycleScriptDetailData preview, string chapterName)
		{
			int num = 6;
			object obj5 = default;
			CultivationInquiryBigStoryInfo cultivationInquiryBigStoryInfo = default;
			List<CultivationInquiryBigStoryInfo> list = default;
			int num2 = default;
			CultivationInquiryStoryInfo cultivationInquiryStoryInfo = default;
			object obj6 = default;
			<>c__DisplayClass38_0 obj = default;
			bool flag = default;
			object obj4 = default;
			CultivationInquiryInfo cultivationInquiryInfo = default;
			string text2 = default;
			cfg.Cultivation.CInquiryStory cInquiryStory = default;
			Cfg.Cultivation.InquiryRewardBase current = default;
			object result = default;
			int num4 = default;
			string text3 = default;
			cfg.Cultivation.CInquiryStory cInquiryStory2 = default;
			while (true)
			{
				List<Cfg.Cultivation.InquiryRewardBase> list2;
				object obj3;
				object obj2;
				switch (num)
				{
				case 7:
					if (obj5 != null)
					{
						num = 5;
						continue;
					}
					goto IL_0465;
				case 9:
					cultivationInquiryBigStoryInfo = list[num2];
					list2 = cultivationInquiryBigStoryInfo?.RewardList;
					break;
				case 10:
					num2 = 0;
					goto IL_0486;
				case 3:
					cultivationInquiryStoryInfo = (CultivationInquiryStoryInfo)obj6;
					if (cultivationInquiryStoryInfo != null)
					{
						num = 0;
						continue;
					}
					goto IL_010b;
				default:
					obj = new <>c__DisplayClass38_0();
					obj.scriptId = scriptId;
					obj.chessBoxID = chessBoxID;
					flag = (string.IsNullOrEmpty(chapterName) ? 1 : 0) == 0;
					if (preview == null)
					{
						obj3 = null;
						goto IL_0166;
					}
					num = 8;
					continue;
				case 1:
					obj3 = null;
					goto IL_0166;
				case 4:
					list = (List<CultivationInquiryBigStoryInfo>)obj4;
					if (list != null)
					{
						num = 10;
						continue;
					}
					goto IL_0527;
				case 8:
				{
					CultivationInquiryInfo cultivationInquiryInfo2 = ((CultivationCycleScriptDetailData)(preview)).InquiryInfo;
					if (cultivationInquiryInfo2 == null)
					{
						cultivationInquiryInfo = cultivationInquiryInfo2;
						num = 1;
					}
					else
					{
						cultivationInquiryInfo = cultivationInquiryInfo2;
						num = 2;
					}
					continue;
				}
				case 2:
					obj3 = cultivationInquiryInfo.StoryInfo;
					goto IL_0166;
				case 0:
					if (cultivationInquiryStoryInfo.ScriptID == obj.scriptId)
					{
						obj2 = cultivationInquiryStoryInfo.BigStoryInfo;
						goto IL_0174;
					}
					goto IL_010b;
				case 5:
					{
						List<Cfg.Cultivation.InquiryRewardBase>.Enumerator enumerator = cultivationInquiryBigStoryInfo.RewardList.GetEnumerator();
						try
						{
							while (true)
							{
								IL_0275:
								num = 4;
								while (true)
								{
									string text;
									int num3;
									switch (num)
									{
									case 10:
										text2 = Lang.GetText((((cfg.Cultivation.CInquiryStory)(cInquiryStory)).StoryTextID), (((byte)(0))) != 0);
										num = ((!flag) ? 3 : 0);
										continue;
									case 3:
										text = ZString.Format((string)(Lang.GetText((303084), (((byte)(0))) != 0)), (num2 + (1)), (string)(text2));
										goto IL_03c5;
									case 8:
										if (((Cfg.Cultivation.UnlockBoard)(((Cfg.Cultivation.InquiryRewardBase)(current)).UnlockBoard)).BoardID == obj.chessBoxID)
										{
											num = 7;
											continue;
										}
										break;
									case 0:
										text = ZString.Format((string)(Lang.GetText((303085), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0)), (string)(chapterName), (num2 + (1)), (string)(text2));
										goto IL_03c5;
									case 6:
										num3 = 1;
										goto IL_03b7;
									case 4:
										if (enumerator.MoveNext())
										{
											num = 9;
											continue;
										}
										goto end_IL_01aa;
									case 5:
										return (string)result;
									case 1:
										if (num4 == 0)
										{
											num = 8;
											continue;
										}
										break;
									default:
										current = enumerator.Current;
										num = ((current == null) ? 6 : 2);
										continue;
									case 2:
										num3 = ((((((Cfg.Cultivation.InquiryRewardBase)(current)).ValueCase == (Cfg.Cultivation.InquiryRewardBase.ValueOneofCase)(4)) ? 1 : 0) == 0) ? 1 : 0);
										goto IL_03b7;
									case 7:
										{
											cInquiryStory = ((cfg.Cultivation.TbInquiryStory)(((Tables)(CfgManager.tables)).TbInquiryStory)).Get((obj.scriptId), (cultivationInquiryBigStoryInfo.InquiryStoryID));
											if (cInquiryStory != null)
											{
												num = 10;
												continue;
											}
											break;
										}
										IL_03c5:
										result = text;
										num = 5;
										continue;
										IL_03b7:
										num4 = num3;
										num = 1;
										continue;
									}
									goto IL_0275;
									continue;
									end_IL_01aa:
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
						goto IL_0465;
					}
					IL_0551:
					if (num2 < list.Count)
					{
						num = 9;
						continue;
					}
					goto IL_0527;
					IL_0527:
					num = 0;
					goto IL_040a;
					IL_0486:
					num = 2;
					goto IL_040a;
					IL_0166:
					obj6 = obj3;
					num = 3;
					continue;
					IL_0465:
					num = 5;
					goto IL_040a;
					IL_040a:
					while (true)
					{
						switch (num)
						{
						case 0:
							break;
						case 1:
							return ZString.Format((string)(Lang.GetText((303086), (((byte)(0))) != 0)), (string)(text3));
						case 3:
							return ZString.Format((string)(Lang.GetText((303087), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0)), (string)(chapterName), (string)(text3));
						case 4:
							goto IL_04fc;
						default:
							goto end_IL_040a;
						case 2:
							goto IL_0551;
						}
						cInquiryStory2 = ((cfg.Cultivation.TbInquiryStory)(((Tables)(CfgManager.tables)).TbInquiryStory)).DataList.Find(obj.<FindCoreBoxInquiryUnlockText>b__0);
						if (cInquiryStory2 != null)
						{
							num = 4;
							continue;
						}
						return string.Empty;
						IL_04fc:
						text3 = Lang.GetText((((cfg.Cultivation.CInquiryStory)(cInquiryStory2)).StoryTextID), (((byte)(0))) != 0);
						num = ((!flag) ? 1 : 3);
						continue;
						end_IL_040a:
						break;
					}
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0486;
					IL_010b:
					obj2 = null;
					goto IL_0174;
					IL_0174:
					obj4 = obj2;
					num = 4;
					continue;
				}
				obj5 = list2;
				num = 7;
			}
		}

		protected override void Initialize()
		{
			((IntelReportPanelBase)(this)).u_ComBgClose1Button.btnAudioId = ExprUtility.Multiply((-1877788179), (-1575855390));
			((IntelReportPanelBase)(this)).u_ComItemTab_0UIButton.btnAudioId = 30043;
			((IntelReportPanelBase)(this)).u_ComItemTab_1UIButton.btnAudioId = 30043;
			((IntelReportPanelBase)(this)).u_ComItemTab_2UIButton.btnAudioId = 30043;
			((IntelReportPanelBase)(this)).u_ComItemTab_3UIButton.btnAudioId = 30043;
			_rewardLoop = new YIUILoopScroll<int, Item_Goods_4>(((IntelReportPanelBase)(this)).u_ComLoopScrollHorizontalLoopHorizontalScrollRect, RewardItemRender);
			_scheduleLoop = new YIUILoopScroll<CultivationScriptSchedulePreviewData, Item_Schedule>(((UnityEngine.Component)(((IntelReportPanelBase)(this)).u_ComScheduleLIstRectTransform)).GetComponent<UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect>(), ScheduleItemRender);
			((YIUILoopScroll<CultivationScriptSchedulePreviewData, Item_Schedule>)(_scheduleLoop)).AddItemReleaseListener((YIUILoopScroll<CultivationScriptSchedulePreviewData, Item_Schedule>.ListItemRelease)((YIUILoopScroll<CultivationScriptSchedulePreviewData, Item_Schedule>.ListItemRelease)((int index, Item_Schedule item) =>
			{
				((IntelReportPanel)(this)).ReleaseListItem((UIBase)(item));
			})));
			_achievementLoop = new YIUILoopScroll<CultivationScriptAchievementPreviewData, Item_Achievement_1>(((UnityEngine.Component)(((IntelReportPanelBase)(this)).u_ComAchievementListRectTransform)).GetComponent<UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect>(), AchievementItemRender);
			((YIUILoopScroll<CultivationScriptAchievementPreviewData, Item_Achievement_1>)(_achievementLoop)).AddItemReleaseListener((YIUILoopScroll<CultivationScriptAchievementPreviewData, Item_Achievement_1>.ListItemRelease)((YIUILoopScroll<CultivationScriptAchievementPreviewData, Item_Achievement_1>.ListItemRelease)((int index, Item_Achievement_1 item) =>
			{
				((IntelReportPanel)(this)).ReleaseListItem((UIBase)(item));
				((Item_Achievement_1)(item)).Recycle();
			})));
			_coreBoxLoop = new YIUILoopScroll<CultivationScriptBoardPreviewData, Item_CoreBox>(((UnityEngine.Component)(((IntelReportPanelBase)(this)).u_ComCoreBoxLIstRectTransform)).GetComponent<UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect>(), CoreBoxItemRender);
			((YIUILoopScroll<CultivationScriptBoardPreviewData, Item_CoreBox>)(_coreBoxLoop)).AddItemReleaseListener((YIUILoopScroll<CultivationScriptBoardPreviewData, Item_CoreBox>.ListItemRelease)((YIUILoopScroll<CultivationScriptBoardPreviewData, Item_CoreBox>.ListItemRelease)((int index, Item_CoreBox item) =>
			{
				((IntelReportPanel)(this)).ReleaseListItem((UIBase)(item));
			})));
			_reflectionCardLoop = new YIUILoopScroll<Item_ExpCard_OriginData, Item_ExpCard_Origin>(((IntelReportPanelBase)(this)).u_ComReflectionCardListLoopVerticalScrollRect, ReflectionCardItemRender);
			((YIUILoopScroll<Item_ExpCard_OriginData, Item_ExpCard_Origin>)(_reflectionCardLoop)).AddItemReleaseListener((YIUILoopScroll<Item_ExpCard_OriginData, Item_ExpCard_Origin>.ListItemRelease)((YIUILoopScroll<Item_ExpCard_OriginData, Item_ExpCard_Origin>.ListItemRelease)((int index, Item_ExpCard_Origin item) =>
			{
				((IntelReportPanel)(this)).ReleaseListItem((UIBase)(item));
			})));
			_currentTabIndex = -1;
			IntelTab[] array = new IntelTab[4];
			array[0] = IntelReportPanel.CreateTab((UIButton)(((IntelReportPanelBase)(this)).u_ComItemTab_0UIButton), (Animator)(((IntelReportPanelBase)(this)).u_ComItemTab_0Animator));
			array[1] = IntelReportPanel.CreateTab((UIButton)(((IntelReportPanelBase)(this)).u_ComItemTab_1UIButton), (Animator)(((IntelReportPanelBase)(this)).u_ComItemTab_1Animator));
			array[2] = IntelReportPanel.CreateTab((UIButton)(((IntelReportPanelBase)(this)).u_ComItemTab_2UIButton), (Animator)(((IntelReportPanelBase)(this)).u_ComItemTab_2Animator));
			array[3] = IntelReportPanel.CreateTab((UIButton)(((IntelReportPanelBase)(this)).u_ComItemTab_3UIButton), (Animator)(((IntelReportPanelBase)(this)).u_ComItemTab_3Animator));
			_tabs = array;
		}

		private void PlayCurrentListShow()
		{
			int num = 4;
			while (true)
			{
				switch (num)
				{
				case 2:
					((IntelReportPanel)(this)).ScheduleListShow<CultivationScriptAchievementPreviewData, Item_Achievement_1>((YIUILoopScroll<CultivationScriptAchievementPreviewData, Item_Achievement_1>)(_achievementLoop));
					return;
				case 3:
					((IntelReportPanel)(this)).ScheduleListShow<CultivationScriptSchedulePreviewData, Item_Schedule>((YIUILoopScroll<CultivationScriptSchedulePreviewData, Item_Schedule>)(_scheduleLoop));
					return;
				case 1:
					((IntelReportPanel)(this)).ScheduleListShow<CultivationScriptBoardPreviewData, Item_CoreBox>((YIUILoopScroll<CultivationScriptBoardPreviewData, Item_CoreBox>)(_coreBoxLoop));
					return;
				case 0:
					((IntelReportPanel)(this)).ScheduleListShow<Item_ExpCard_OriginData, Item_ExpCard_Origin>((YIUILoopScroll<Item_ExpCard_OriginData, Item_ExpCard_Origin>)(_reflectionCardLoop));
					return;
				}
				switch (_currentTabIndex)
				{
				case 0:
					num = 3;
					break;
				case 2:
					num = 1;
					break;
				default:
					return;
				case 1:
					num = 2;
					break;
				case 3:
					num = 0;
					break;
				}
			}
		}

		private unsafe void ScheduleListShow<TData, TItem>(YIUILoopScroll<TData, TItem> loop) where TItem : UIBase
		{
			List<(TItem, int, int)> list = new List<(TItem, int, int)>();
			int num = Mathf.Max((0), (loop.ItemStart));
			int num2 = Mathf.Min((loop.ItemEnd), (loop.ItemCount));
			UIAnimationAdapter uIAnimationAdapter = default;
			UnityEngine.Animation animation = default;
			UIAnimEventItem uIAnimEventItem = default;
			for (int i = num; i < num2; i += 1)
			{
				TItem itemByIndex = loop.GetItemByIndex(i, (byte)(0) != 0);
				if (!(UnityEngine.Object)(itemByIndex?.OwnerGameObject) == (UnityEngine.Object)(null) && ((GameObject)(itemByIndex.OwnerGameObject)).activeInHierarchy && IntelReportPanel.TryGetListShow((UIBase)(itemByIndex), out uIAnimationAdapter, out animation, out uIAnimEventItem))
				{
					((UnityEngine.Animation)(animation)).Stop();
					((AnimationClip)(((UnityEngine.Animation)(animation)).GetClip((string)(uIAnimEventItem.ClipName)))).SampleAnimation((GameObject)(itemByIndex.OwnerGameObject), (1913848805));
					_itemRenderVersions.TryGetValue(itemByIndex, out var value);
					list.Add((itemByIndex, i, value));
				}
			}
			if (list.Count != 0)
			{
				int delayFrame = 1;
				int intervalFrame = 2;
				YIUIMultipleElementAnimEvent yIUIMultipleElementAnimEvent = ((UnityEngine.Component)(loop.GetScrollRect())).GetComponent<YIUIMultipleElementAnimEvent>();
				YIUIMultipleElementAnimEventSetting yIUIMultipleElementAnimEventSetting = default;
				if ((UnityEngine.Object)(yIUIMultipleElementAnimEvent) != (UnityEngine.Object)(null) && ((YIUISerializedDictionary<UIAnimationAdapter.UIAnimEvent, YIUIMultipleElementAnimEventSetting>)(yIUIMultipleElementAnimEvent.MultipleElementAnimEventSetting)).TryGetValue((UIAnimationAdapter.UIAnimEvent)(0), out yIUIMultipleElementAnimEventSetting) && yIUIMultipleElementAnimEventSetting != null)
				{
					delayFrame = Mathf.Max((0), (yIUIMultipleElementAnimEventSetting.DelayFrame));
					intervalFrame = Mathf.Max((0), (yIUIMultipleElementAnimEventSetting.IntervalFrame));
				}
				((ETTask)(PlayListShowAsync(loop, list, delayFrame, intervalFrame, _listShowToken = new ETCancellationToken()))).Coroutine();
			}
		}

		[AsyncStateMachine(typeof(<PlayListShowAsync>d__42<, >))]
		private unsafe ETTask PlayListShowAsync<TData, TItem>(YIUILoopScroll<TData, TItem> loop, List<(TItem Item, int Index, int Version)> items, int delayFrame, int intervalFrame, ETCancellationToken token) where TItem : UIBase
		{
			<PlayListShowAsync>d__42<TData, TItem> stateMachine = default;
			stateMachine.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			stateMachine.<>4__this = this;
			stateMachine.loop = loop;
			stateMachine.items = items;
			stateMachine.delayFrame = delayFrame;
			stateMachine.intervalFrame = intervalFrame;
			stateMachine.token = token;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&stateMachine.<>t__builder)))->Task;
		}

		private unsafe static bool TryGetListShow(UIBase item, out UIAnimationAdapter adapter, out UnityEngine.Animation animation, out UIAnimEventItem show)
		{
			object obj = default;
						goto __obf_state_569_default;
			__obf_state_569_7:
				return (UnityEngine.Object)(((UnityEngine.Animation)(animation)).GetClip((string)(show.ClipName))) != (UnityEngine.Object)(null);
			__obf_state_569_default:
				adapter = null;
				animation = null;
				show = null;
				obj = item?.OwnerGameObject;
				goto __obf_state_569_9;
			__obf_state_569_9:
				if ((UnityEngine.Object)(obj) != (UnityEngine.Object)(null))
				{
					goto __obf_state_569_3;
				}
				goto IL_0113;
			__obf_state_569_2:
				if (!string.IsNullOrEmpty(show.ClipName))
				{
					goto __obf_state_569_7;
				}
				goto IL_0113;
			__obf_state_569_1:
				if ((UnityEngine.Object)(adapter.animSetting) != (UnityEngine.Object)(null))
				{
					goto __obf_state_569_0;
				}
				goto IL_0113;
			__obf_state_569_3:
				if (((GameObject)(item.OwnerGameObject)).TryGetComponent(out adapter))
				{
					goto __obf_state_569_8;
				}
				goto IL_0113;
			__obf_state_569_8:
				if (((GameObject)(item.OwnerGameObject)).TryGetComponent(out animation))
				{
					goto __obf_state_569_1;
				}
				goto IL_0113;
			__obf_state_569_5:
				if (show != null)
				{
					goto __obf_state_569_2;
				}
				goto IL_0113;
			__obf_state_569_0:
				if (adapter.animSetting.animationEventMappings.TryGetValue((UIAnimationAdapter.UIAnimEvent)ExprUtility.Multiply((-1691519837), (0)), out show))
				{
					goto __obf_state_569_5;
				}
				goto IL_0113;
			__obf_state_569_4:
				{
					return (byte)(0) != 0;
				}
			IL_0113:
				goto __obf_state_569_4;


		}

		private unsafe void PrepareListItem(UIBase item)
		{
			int num = 3;
			AnimationClip animationClip4 = default;
			GameObject gameObject2 = default;
			AnimationClip animationClip2 = default;
			UIAnimationAdapter uIAnimationAdapter = default;
			UnityEngine.Animation animation = default;
			UIAnimEventItem uIAnimEventItem = default;
			AnimationClip animationClip = default;
			GameObject gameObject = default;
			float num2 = default;
			while (true)
			{
				AnimationClip animationClip5;
				GameObject gameObject3;
				float num3;
				switch (num)
				{
				case 2:
					animationClip5 = animationClip4;
					gameObject3 = gameObject2;
					num3 = ((AnimationClip)(animationClip2)).length;
					goto IL_00cc;
				case 1:
					animationClip5 = animationClip4;
					gameObject3 = gameObject2;
					num3 = 1913848805;
					goto IL_00cc;
				default:
					((IntelReportPanel)(this)).ReleaseListItem((UIBase)(item));
					if (!IntelReportPanel.TryGetListShow((UIBase)(item), out uIAnimationAdapter, out animation, out uIAnimEventItem))
					{
						return;
					}
					num = 0;
					break;
				case 0:
				{
					((HashSet<UnityEngine.Animation>)(_itemAnimations)).Add((UnityEngine.Animation)(animation));
					animationClip2 = ((UnityEngine.Animation)(animation)).GetClip((string)(uIAnimEventItem.ClipName));
					AnimationClip animationClip3 = animationClip2;
					GameObject ownerGameObject = item.OwnerGameObject;
					if (!_preparingList)
					{
						gameObject2 = ownerGameObject;
						animationClip4 = animationClip3;
						num = 2;
					}
					else
					{
						gameObject2 = ownerGameObject;
						animationClip4 = animationClip3;
						num = 1;
					}
					break;
				}
				case 4:
					{
						((AnimationClip)(animationClip)).SampleAnimation((GameObject)(gameObject), (num2));
						return;
					}
					IL_00cc:
					num2 = num3;
					gameObject = gameObject3;
					animationClip = animationClip5;
					num = 4;
					break;
				}
			}
		}

		private unsafe void ReleaseListItem(UIBase item)
		{
			if (item == null)
			{
				return;
			}
			int num = 0;
			UnityEngine.Animation animation = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (((GameObject)(item.OwnerGameObject)).TryGetComponent(out animation))
					{
						num = 2;
						continue;
					}
					return;
				case 2:
					((UnityEngine.Animation)(animation)).Stop();
					return;
				}
				_itemRenderVersions.TryGetValue(item, out var value);
				_itemRenderVersions[item] = value + (1);
				if ((UnityEngine.Object)(item.OwnerGameObject) != (UnityEngine.Object)(null))
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		private unsafe void StopListAnimations()
		{
			int num = 1;
			ETCancellationToken eTCancellationToken = default;
			UnityEngine.Animation animation = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num = 0;
					break;
				case 3:
					((ETCancellationToken)(eTCancellationToken)).Cancel();
					goto case 2;
				default:
				{
					ETCancellationToken listShowToken = _listShowToken;
					_listShowToken = null;
					if (listShowToken == null)
					{
						eTCancellationToken = listShowToken;
						num = 2;
					}
					else
					{
						eTCancellationToken = listShowToken;
						num = 3;
					}
					break;
				}
				case 0:
				{
					HashSet<UnityEngine.Animation>.Enumerator enumerator = _itemAnimations.GetEnumerator();
					try
					{
						while (true)
						{
							num = 1;
							while (true)
							{
								switch (num)
								{
								case 1:
									if (!((HashSet<UnityEngine.Animation>.Enumerator*)((nint)(&enumerator)))->MoveNext())
									{
										return;
									}
									num = 2;
									continue;
								default:
									animation = ((HashSet<UnityEngine.Animation>.Enumerator*)((nint)(&enumerator)))->Current;
									if ((UnityEngine.Object)(animation) != (UnityEngine.Object)(null))
									{
										num = 0;
										continue;
									}
									break;
								case 0:
									((UnityEngine.Animation)(animation)).Stop();
									break;
								}
								break;
							}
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

		private static IntelTab CreateTab(UIButton button, Animator animator)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (!(UnityEngine.Object)(button) != (UnityEngine.Object)(null))
					{
						return null;
					}
					break;
				case 0:
					return new IntelTab(button, animator);
				}
				num = 0;
			}
		}

		private void UpdateTabs()
		{
			int num = 4;
			int num2 = default;
			IntelTab intelTab = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					num2 += 1;
					goto IL_0069;
				case 1:
					((IntelReportPanel.IntelTab)(intelTab)).Deselect((((byte)(1))) != 0);
					goto IL_009c;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0069;
				case 2:
					if (num2 >= _tabs.Length)
					{
						return;
					}
					num = 3;
					break;
				case 5:
				{
					bool flag = num2 == _currentTabIndex;
					if (flag != ((IntelReportPanel.IntelTab)(intelTab)).IsSelected)
					{
						num = (flag ? 0 : 1);
						break;
					}
					goto IL_009c;
				}
				case 0:
					((IntelReportPanel.IntelTab)(intelTab)).Select((((byte)(1))) != 0);
					goto IL_009c;
				case 3:
					{
						intelTab = _tabs[num2];
						if (intelTab != null)
						{
							num = 5;
							break;
						}
						goto IL_009c;
					}
					IL_009c:
					num = 6;
					break;
					IL_0069:
					num = 2;
					break;
				}
			}
		}

		private void ResetTabs(int tabIndex)
		{
			int num = 1;
			IntelTab intelTab = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					((IntelReportPanel.IntelTab)(intelTab)).Select((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					goto IL_0097;
				case 2:
					((IntelReportPanel.IntelTab)(intelTab)).Deselect((((byte)(0))) != 0);
					goto IL_0097;
				case 6:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_005e;
				case 0:
					num = ((num2 == tabIndex) ? 3 : 2);
					break;
				case 5:
					intelTab = _tabs[num2];
					if (intelTab != null)
					{
						num = 0;
						break;
					}
					goto IL_0097;
				case 4:
					if (num2 < _tabs.Length)
					{
						num = 5;
						break;
					}
					return;
				default:
					{
						num2 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_005e;
					}
					IL_005e:
					num = 4;
					break;
					IL_0097:
					num = 6;
					break;
				}
			}
		}

		private CultivationCycleScriptDetailData CreatePreviewFromStory(CultivationStoryScriptDetailData story)
		{
			if (story != null)
			{
				List<CultivationScriptBoardPreviewData> list4 = default;
				List<CultivationScriptSchedulePreviewData> list2 = default;
				List<int> list = default;
				List<CultivationScriptChessPreviewData> list5 = default;
				List<CultivationScriptAchievementPreviewData> list3 = default;
								goto __obf_state_570_default;
				__obf_state_570_2:
					list4 = ((CultivationStoryScriptDetailData)(story)).BoardPreviews;
					if (list4 == null)
					{
						list4 = new List<CultivationScriptBoardPreviewData>();
					}
					goto __obf_state_570_5;
				__obf_state_570_3:
					list2 = ((CultivationStoryScriptDetailData)(story)).SchedulePreviews;
					if (list2 == null)
					{
						list2 = new List<CultivationScriptSchedulePreviewData>();
					}
					goto __obf_state_570_1;
				__obf_state_570_default:
					list = ((CultivationStoryScriptDetailData)(story)).DropRewardTypes;
					if (list == null)
					{
						list = new List<int>();
					}
					goto __obf_state_570_3;
				__obf_state_570_5:
					list5 = ((CultivationStoryScriptDetailData)(story)).ChessPreviews;
					if (list5 == null)
					{
						list5 = new List<CultivationScriptChessPreviewData>();
					}
					goto __obf_state_570_0;
				__obf_state_570_1:
					list3 = ((CultivationStoryScriptDetailData)(story)).AchievementPreviews;
					if (list3 == null)
					{
						list3 = new List<CultivationScriptAchievementPreviewData>();
					}
					goto __obf_state_570_2;
				__obf_state_570_0:
					{
						CultivationCycleScriptDetailData cultivationCycleScriptDetailData = new CultivationCycleScriptDetailData();
						((CultivationCycleScriptDetailData)(cultivationCycleScriptDetailData)).ScriptID = (((CultivationStoryScriptDetailData)(story)).ScriptID);
						((CultivationCycleScriptDetailData)(cultivationCycleScriptDetailData)).ScriptType = (cfg.Cultivation.EScriptType)((int)((CultivationStoryScriptDetailData)(story)).ScriptType);
						((CultivationCycleScriptDetailData)(cultivationCycleScriptDetailData)).ScriptStatus = (EnumCultivateScriptStatus)((int)((CultivationStoryScriptDetailData)(story)).ScriptStatus);
						((CultivationCycleScriptDetailData)(cultivationCycleScriptDetailData)).ShowOrder = (((CultivationStoryScriptDetailData)(story)).ShowOrder);
						((CultivationCycleScriptDetailData)(cultivationCycleScriptDetailData)).UnlockTaskId = (((CultivationStoryScriptDetailData)(story)).UnlockTaskId);
						((CultivationCycleScriptDetailData)(cultivationCycleScriptDetailData)).StartCount = (((CultivationStoryScriptDetailData)(story)).StartCount);
						((CultivationCycleScriptDetailData)(cultivationCycleScriptDetailData)).DropRewardTypes = (List<int>)(list);
						((CultivationCycleScriptDetailData)(cultivationCycleScriptDetailData)).SchedulePreviews = (List<CultivationScriptSchedulePreviewData>)(list2);
						((CultivationCycleScriptDetailData)(cultivationCycleScriptDetailData)).AchievementPreviews = (List<CultivationScriptAchievementPreviewData>)(list3);
						((CultivationCycleScriptDetailData)(cultivationCycleScriptDetailData)).BoardPreviews = (List<CultivationScriptBoardPreviewData>)(list4);
						((CultivationCycleScriptDetailData)(cultivationCycleScriptDetailData)).ChessPreviews = (List<CultivationScriptChessPreviewData>)(list5);
						((CultivationCycleScriptDetailData)(cultivationCycleScriptDetailData)).InquiryInfo = (CultivationInquiryInfo)(((CultivationStoryScriptDetailData)(story)).InquiryInfo);
						return cultivationCycleScriptDetailData;
					}


			}
			return null;
		}

		[AsyncStateMachine(typeof(<OnOpen>d__52))]
		public unsafe ETTask<bool> OnOpen(int scriptId)
		{
			<OnOpen>d__52 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.scriptId = scriptId;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void OnCloseTweenStart()
		{
			((IntelReportPanel)(this)).StopListAnimations();
			((BasePanel)(this)).OnCloseTweenStart();
		}

		protected override void OnDisable()
		{
			int num = 1;
			int num2 = default;
			IntelTab[] tabs = default;
			IntelTab intelTab = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num2 += 1;
					goto IL_003a;
				case 0:
					if (num2 >= tabs.Length)
					{
						return;
					}
					num = 2;
					continue;
				case 2:
				{
					IntelTab obj = tabs[num2];
					if (obj == null)
					{
						intelTab = obj;
						num = 5;
					}
					else
					{
						intelTab = obj;
						num = 4;
					}
					continue;
				}
				default:
					((IntelReportPanel)(this)).StopListAnimations();
					_currentTabIndex = -1;
					tabs = _tabs;
					num2 = 0;
					goto IL_003a;
				case 5:
					break;
				case 4:
					{
						((IntelReportPanel.IntelTab)(intelTab)).CancelDeselect();
						break;
					}
					IL_003a:
					num = 0;
					continue;
				}
				num = 3;
			}
		}

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
			((IntelReportPanelBase)(this)).GetDependentRes((List<string>)(lstRes), (ParamVo)(paramVo));
			lstRes.Add("VGameUI/Common/Prefabs/Item/Item_ExpCard_Origin.prefab");
			lstRes.Add("VGameUI/Common/Prefabs/Item/Item_CoreBox.prefab");
			lstRes.Add("VGameUI/Common/Prefabs/Item/Item_Achievement_1.prefab");
			lstRes.Add("VGameUI/ReflectionCardShop/Prefabs/DependentRes/Item/Item_BasicContentText.prefab");
		}

		protected override void OnDestroy()
		{
			int num = 1;
			IntelTab intelTab = default;
			IntelTab[] tabs = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num = 2;
					break;
				case 0:
					((IntelReportPanel.IntelTab)(intelTab)).Dispose();
					goto case 3;
				case 5:
				{
					IntelTab obj = tabs[num2];
					if (obj == null)
					{
						intelTab = obj;
						num = 3;
					}
					else
					{
						intelTab = obj;
						num = 0;
					}
					break;
				}
				default:
					((IntelReportPanel)(this)).StopListAnimations();
					_itemRenderVersions.Clear();
					((HashSet<UnityEngine.Animation>)(_itemAnimations)).Clear();
					tabs = _tabs;
					num2 = 0;
					goto IL_0032;
				case 2:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_0032;
				case 6:
					num = ((num2 < tabs.Length) ? 5 : 4);
					break;
				case 4:
					{
						_previewdata = null;
						_rewardTypeList.Clear();
						return;
					}
					IL_0032:
					num = 6;
					break;
				}
			}
		}

		protected override void OnEventCloseTipsAction()
		{
		}

		protected override void OnEventBackAction()
		{
			((BasePanel)(this)).Close((((byte)(1))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (EWindowCloseOption)(ExprUtility.Multiply((-1691519837), (0))));
		}

		protected override void OnEventHomeAction()
		{
			Scene clientScene = YIUIComponent.ClientScene;
			TraceRt.ViewEnter((343057493));
			ETTask eTTask = SystemDomainChangeHelper.GotoLobbyAsync((Scene)(clientScene), (string)(""));
			TraceRt.ViewExit();
			((ETTask)(eTTask)).Coroutine();
		}

		private void UpdateListVisibility()
		{
						goto __obf_state_571_default;
			__obf_state_571_1:
				((GameObject)(((UnityEngine.Component)(((IntelReportPanelBase)(this)).u_ComAchievementListRectTransform)).gameObject)).SetActive((((_currentTabIndex == (1)) ? ((byte)1) : ((byte)0))) != 0);
				goto IL_01a2;
			__obf_state_571_default:
				if ((UnityEngine.Object)(((IntelReportPanelBase)(this)).u_ComScheduleLIstRectTransform) != (UnityEngine.Object)(null))
				{
					goto __obf_state_571_6;
				}
				goto IL_0065;
			__obf_state_571_2:
				if ((UnityEngine.Object)(((IntelReportPanelBase)(this)).u_ComAchievementListRectTransform) != (UnityEngine.Object)(null))
				{
					goto __obf_state_571_1;
				}
				goto IL_01a2;
			__obf_state_571_0:
				((GameObject)(((UnityEngine.Component)(((IntelReportPanelBase)(this)).u_ComReflectionCardListRectTransform)).gameObject)).SetActive((((_currentTabIndex == 3) ? ((byte)1) : ((byte)0))) != 0);
				return;
			__obf_state_571_6:
				((GameObject)(((UnityEngine.Component)(((IntelReportPanelBase)(this)).u_ComScheduleLIstRectTransform)).gameObject)).SetActive((((_currentTabIndex == 0) ? ((byte)1) : ((byte)0))) != 0);
				goto IL_0065;
			__obf_state_571_7:
				if ((UnityEngine.Object)(((IntelReportPanelBase)(this)).u_ComCoreBoxLIstRectTransform) != (UnityEngine.Object)(null))
				{
					goto __obf_state_571_5;
				}
				goto IL_00e6;
			__obf_state_571_5:
				((GameObject)(((UnityEngine.Component)(((IntelReportPanelBase)(this)).u_ComCoreBoxLIstRectTransform)).gameObject)).SetActive((((_currentTabIndex == 2) ? ((byte)1) : ((byte)0))) != 0);
				goto IL_00e6;
			__obf_state_571_4:
				{
					if ((UnityEngine.Object)(((IntelReportPanelBase)(this)).u_ComReflectionCardListRectTransform) != (UnityEngine.Object)(null))
					{
						goto __obf_state_571_0;
					}
					return;
				}
			IL_01a2:
				goto __obf_state_571_7;
			IL_0065:
				goto __obf_state_571_2;
			IL_00e6:
				goto __obf_state_571_4;


		}

		private void OnTabClick(int tabIndex)
		{
						goto __obf_state_572_default;
			__obf_state_572_4:
				if (tabIndex >= ExprUtility.Multiply((-1691519837), (0)))
				{
					goto __obf_state_572_3;
				}
				return;
			__obf_state_572_1:
				((IntelReportPanel)(this)).StopListAnimations();
				_currentTabIndex = tabIndex;
				((IntelReportPanel)(this)).UpdateListVisibility();
				((IntelReportPanel)(this)).UpdateData((tabIndex));
				((IntelReportPanel)(this)).UpdateTabs();
				if ((UnityEngine.Object)(((IntelReportPanelBase)(this)).u_ComTabState) != (UnityEngine.Object)(null))
				{
					goto __obf_state_572_2;
				}
				goto IL_002d;
			__obf_state_572_0:
				if (_currentTabIndex != tabIndex)
				{
					goto __obf_state_572_1;
				}
				return;
			__obf_state_572_default:
				if (_previewdata != null)
				{
					goto __obf_state_572_4;
				}
				return;
			__obf_state_572_2:
				((UIStateBinder)(((IntelReportPanelBase)(this)).u_ComTabState)).ApplyState((_currentTabIndex));
				goto IL_002d;
			__obf_state_572_3:
				if (tabIndex < _tabs.Length)
				{
					goto __obf_state_572_0;
				}
				return;
			__obf_state_572_6:
				{
					((IntelReportPanel)(this)).PlayCurrentListShow();
					return;
				}
			IL_002d:
				goto __obf_state_572_6;


		}

		protected override void OnEventU_ComItemTab_0ButtonAction()
		{
			((IntelReportPanel)(this)).OnTabClick((0));
			Log.Info((string)("点击了Tab0 日程列表"));
		}

		protected override void OnEventU_ComItemTab_1ButtonAction()
		{
			((IntelReportPanel)(this)).OnTabClick((ExprUtility.Xor((-2097817526), (-2097817525))));
			Log.Info((string)("点击了Tab1 成就列表"));
		}

		protected override void OnEventU_ComItemTab_2ButtonAction()
		{
			((IntelReportPanel)(this)).OnTabClick((2));
			Log.Info((string)("点击了Tab2 芯盒列表"));
		}

		protected override void OnEventU_ComItemTab_3ButtonAction()
		{
			((IntelReportPanel)(this)).OnTabClick((3));
			Log.Info((string)("点击了Tab3 心得卡列表"));
		}

		protected override void OnEventU_ComBgClose1ButtonAction()
		{
			((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).ClosePanel<IntelReportPanel>((((byte)(1))) != 0, (((byte)(0))) != 0, (EWindowCloseOption)(ExprUtility.Multiply((-1691519837), (0))));
		}

		protected override void OnEventTabSwitchAction(int p1)
		{
		}
	}
}
