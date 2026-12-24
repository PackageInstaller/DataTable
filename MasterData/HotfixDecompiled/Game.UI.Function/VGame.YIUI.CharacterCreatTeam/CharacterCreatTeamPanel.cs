namespace VGame.YIUI.CharacterCreatTeam
{
	[PanelEvent]
	public sealed class CharacterCreatTeamPanel : CharacterCreatTeamPanelBase, IYIUIOpen<CharacterCreatTeamParam>, IYIUIOpen
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static YIUILoopScroll<IPCharacterData, RoleItem>.ListItemRelease <>9__34_0;

			public static Comparison<IPCharacterData> <>9__72_0;

			internal void <Initialize>b__34_0(int index, RoleItem item)
			{
				((RoleItem)(item)).ReleaseAnimationState();
			}

			internal int <LoadAllCharacters>b__72_0(IPCharacterData a, IPCharacterData b)
			{
				int num = 4;
				while (true)
				{
					switch (num)
					{
					default:
						num = ((b.Level != a.Level) ? 1 : 3);
						break;
					case 2:
						return b.FavorLevel.CompareTo(a.FavorLevel);
					case 3:
						num = ((b.FavorLevel == a.FavorLevel) ? 0 : 2);
						break;
					case 1:
						return b.Level.CompareTo(a.Level);
					case 0:
						return a.IP.CompareTo(b.IP);
					}
				}
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass74_0
		{
			public IPCharacterData data;

			internal bool <OnRoleItemRenderer>b__0(IPCharacterData x)
			{
				return x.IP == data.IP;
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass75_0
		{
			public IPCharacterData data;

			internal bool <OnSelectRoleItem>b__0(IPCharacterData x)
			{
				return x.IP == data.IP;
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass86_0
		{
			public CharacterCreatTeamPanel <>4__this;

			public List<IPCharacterData> selectedIPs;

			public IPCharacterData newlyAddedCharacter;

			internal void <RefreshTeamerItemsAsync>b__0(int slotIndex, TeamerItem item, int idx)
			{
				((CharacterCreatTeamPanel)(<>4__this)).RegisterTeamerDrag((TeamerItem)(item));
				((CharacterCreatTeamPanel)(<>4__this)).SetTeamerItem((TeamerItem)(item), (slotIndex), (List<IPCharacterData>)(selectedIPs), (IPCharacterData)(newlyAddedCharacter));
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass91_0
		{
			public IPCharacterData data;

			internal bool <RefreshRoleItemMarks>b__0(IPCharacterData x)
			{
				return x.IP == data.IP;
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass92_0
		{
			public CharacterCreatTeamPanel <>4__this;

			public TeamerItem item;

			internal void <RegisterTeamerDrag>b__0(PointerEventData e)
			{
				((CharacterCreatTeamPanel)(<>4__this)).OnTeamerBeginDrag((TeamerItem)(item), (PointerEventData)(e));
			}

			internal void <RegisterTeamerDrag>b__1(PointerEventData e)
			{
				((CharacterCreatTeamPanel)(<>4__this)).OnTeamerDrag((TeamerItem)(item), (PointerEventData)(e));
			}

			internal void <RegisterTeamerDrag>b__2(PointerEventData e)
			{
				((CharacterCreatTeamPanel)(<>4__this)).OnTeamerEndDrag((TeamerItem)(item), (PointerEventData)(e));
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <GuideOpenStatusTipsThenCompleteSwapAsync>d__78 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CharacterCreatTeamPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CharacterCreatTeamPanel characterCreatTeamPanel = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 0 : 1);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							if (characterCreatTeamPanel._leaderStatus != null)
							{
								num2 = 6;
								continue;
							}
							goto IL_006a;
						case 7:
							((CharacterCreatTeamPanel)(characterCreatTeamPanel)).CleanupGuideStatusTips();
							break;
						case 6:
							((CharacterCreatTeamPanel)(characterCreatTeamPanel)).StartListenGuideTipsClose();
							eTTask = ((ETTask)(((CharacterCreatTeamPanel)(characterCreatTeamPanel)).OpenLeaderStatusTipsAsync())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 5;
								continue;
							}
							goto IL_0173;
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0173;
						case 2:
							((ETTask)(eTTask)).GetResult();
							num2 = ((!DungeonNewbieGuide.IsFirstEnterRunning) ? 7 : 3);
							continue;
						case 5:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 3:
							characterCreatTeamPanel._guideStatusTipsShown = (byte)(1) != 0;
							goto IL_006a;
						case 4:
							{
								DungeonNewbieGuide.FireComplete((string)("CharacterCreatTeam_teamerSwap12"));
								break;
							}
							IL_006a:
							num2 = 4;
							continue;
							IL_0173:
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
		private struct <OnCloseTween>d__58 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CharacterCreatTeamPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CharacterCreatTeamPanel CS$<>8__locals2 = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 0 : 3);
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
						default:
							eTTask = ((ETTask)(((CharacterCreatTeamPanel)(CS$<>8__locals2)).PlayRoleListTween((UIAnimationAdapter.UIAnimEvent)(1), (Func<ETTask>)((Func<ETTask>)([DebuggerHidden] () => ((BasePanel)(CS$<>8__locals2)).OnCloseTween()))))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_0106;
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0106;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0106:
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
		private struct <OnOpen>d__48 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public CharacterCreatTeamPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CharacterCreatTeamPanel characterCreatTeamPanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 1 : 3);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_007a;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_007a;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								((CharacterCreatTeamPanel)(characterCreatTeamPanel)).ResetState((CharacterCreatTeamParam)(null));
								((CharacterCreatTeamPanel)(characterCreatTeamPanel)).RefreshTeamerItemsFromTempTeam((IPCharacterData)(null));
								((CharacterCreatTeamPanel)(characterCreatTeamPanel)).RefreshRoleItemMarks();
								((CharacterCreatTeamPanel)(characterCreatTeamPanel)).RefreshTeamInfo();
								((CharacterCreatTeamPanel)(characterCreatTeamPanel)).RefreshRoleList();
								((CharacterCreatTeamPanel)(characterCreatTeamPanel)).RefreshCommissionTips();
								((CharacterCreatTeamPanel)(characterCreatTeamPanel)).RefreshTitle();
								flag = (byte)(1) != 0;
								break;
							}
							IL_007a:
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
		private struct <OnOpen>d__49 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public CharacterCreatTeamPanel <>4__this;

			public CharacterCreatTeamParam param;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CharacterCreatTeamPanel characterCreatTeamPanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num == 0) ? 1 : 0);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00bb;
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_00bb;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								characterCreatTeamPanel._belongSystemType = ((SystemBGMDomainManager)(StandardSingleton<SystemBGMDomainManager>.Instance)).CurSystemTypeDomain;
								((CharacterCreatTeamPanel)(characterCreatTeamPanel)).ResetState((CharacterCreatTeamParam)(param));
								((CharacterCreatTeamPanel)(characterCreatTeamPanel)).RefreshTeamerItemsFromTempTeam((IPCharacterData)(null));
								((CharacterCreatTeamPanel)(characterCreatTeamPanel)).RefreshRoleItemMarks();
								((CharacterCreatTeamPanel)(characterCreatTeamPanel)).RefreshTeamInfo();
								((CharacterCreatTeamPanel)(characterCreatTeamPanel)).RefreshRoleList();
								((CharacterCreatTeamPanel)(characterCreatTeamPanel)).RefreshCommissionTips();
								((CharacterCreatTeamPanel)(characterCreatTeamPanel)).RefreshTitle();
								flag = (byte)(1) != 0;
								break;
							}
							IL_00bb:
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
		private struct <OnOpenTween>d__55 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CharacterCreatTeamPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CharacterCreatTeamPanel CS$<>8__locals10 = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 2 : 13);
					int num3 = default;
					RoleItem roleItem = default;
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 12:
							num3 = ((YIUILoopScroll<IPCharacterData, RoleItem>)(CS$<>8__locals10._roleScroll)).ItemStart;
							goto IL_00bf;
						case 3:
							if (CS$<>8__locals10._roleScroll != null)
							{
								num2 = 12;
								continue;
							}
							goto IL_01f0;
						case 11:
							if (num3 >= ((YIUILoopScroll<IPCharacterData, RoleItem>)(CS$<>8__locals10._roleScroll)).ItemEnd)
							{
								goto IL_01f0;
							}
							num2 = 9;
							continue;
						case 9:
						{
							RoleItem roleItem2 = ((YIUILoopScroll<IPCharacterData, RoleItem>)(CS$<>8__locals10._roleScroll)).GetItemByIndex((num3), (((byte)(0))) != 0);
							if (roleItem2 == null)
							{
								roleItem = roleItem2;
								num2 = 6;
							}
							else
							{
								roleItem = roleItem2;
								num2 = 4;
							}
							continue;
						}
						case 4:
							((RoleItem)(roleItem)).PrepareShowAnimation();
							goto case 6;
						case 5:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01d8;
						case 8:
							CS$<>8__locals10._teamerShowPending = (byte)(1) != 0;
							goto IL_01a0;
						default:
							num2 = ((!CS$<>8__locals10._teamerMatching) ? 7 : 8);
							continue;
						case 6:
							num2 = 0;
							continue;
						case 7:
							((CharacterCreatTeamPanel)(CS$<>8__locals10)).PlayTeamerShowAnimation();
							goto IL_01a0;
						case 0:
							num3 += 1;
							goto IL_00bf;
						case 1:
							CS$<>8__locals10._roleListShowPending = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							eTTask = ((ETTask)(((CharacterCreatTeamPanel)(CS$<>8__locals10)).PlayRoleListTween((UIAnimationAdapter.UIAnimEvent)(0), (Func<ETTask>)((Func<ETTask>)([DebuggerHidden] () => ((BasePanel)(CS$<>8__locals10)).OnOpenTween()))))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 5;
								continue;
							}
							goto IL_01d8;
						case 10:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_01a0:
							num2 = 3;
							continue;
							IL_01d8:
							num2 = 10;
							continue;
							IL_00bf:
							num2 = 11;
							continue;
							IL_01f0:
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
		private struct <OpenLeaderStatusTipsAsync>d__68 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CharacterCreatTeamPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CharacterCreatTeamPanel CS$<>8__locals5 = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 3 : 1);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							if (CS$<>8__locals5._leaderStatus != null)
							{
								num2 = 2;
								continue;
							}
							break;
						case 2:
							eTTask = ((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<LoadPrefabPanel, LoadPrefabData>((LoadPrefabData)(new LoadPrefabData
							{
								ContentPrefabPath = "VGameUI/Common/Prefabs/CommonStatusTips.prefab",
								Position = ((Graphic)(((CharacterCreatTeamPanelBase)(CS$<>8__locals5)).u_ComBtn_StatusImage)).rectTransform,
								UIType = typeof(CommonStatusTips),
								SetupUIAction = (object ui) =>
								{
									int num3 = 0;
									CommonStatusTips commonStatusTips = default;
									while (true)
									{
										switch (num3)
										{
										default:
											commonStatusTips = ui as CommonStatusTips;
											if (commonStatusTips == null)
											{
												return;
											}
											break;
										case 1:
											((CommonStatusTips)(commonStatusTips)).OpenTips((cfg.Cultivation.CCultivationStatus)(CS$<>8__locals5._leaderStatus), (0), (Action<bool>)(null));
											((Animator)(((CommonStatusTipsBase)(commonStatusTips)).u_ComCommonStatusTipsAnimator)).speed = (-1492999995);
											return;
										}
										num3 = 1;
									}
								},
								OnOpenAction = (object ui) =>
								{
									int num3 = 1;
									CommonStatusTips commonStatusTips = default;
									while (true)
									{
										switch (num3)
										{
										default:
											commonStatusTips = ui as CommonStatusTips;
											if (commonStatusTips == null)
											{
												return;
											}
											break;
										case 0:
										{
											RectTransform ownerRectTransform = commonStatusTips.OwnerRectTransform;
											((RectTransform)(ownerRectTransform)).pivot = (new Vector2(1671585825, 1913848805));
											RectTransform rectTransform = ((Graphic)(((CharacterCreatTeamPanelBase)(CS$<>8__locals5)).u_ComBtn_StatusImage)).rectTransform;
											Vector2 vector = ((RectTransform)(ownerRectTransform)).anchoredPosition;
											float x = 1913848805;
											Rect rect = ((RectTransform)(rectTransform)).rect;
											((RectTransform)(ownerRectTransform)).anchoredPosition = ((vector) + (new Vector2(x, ExprUtility.Add((ExprUtility.Multiply((((Rect*)((nint)(&rect)))->height), (1671585825))), (1270270880)))));
											((CommonStatusTips)(commonStatusTips)).SetArrowDir((2));
											CS$<>8__locals5._statusTipsRect = ownerRectTransform;
											return;
										}
										}
										num3 = 0;
									}
								}
							}), (EWindowOpenOption)(ExprUtility.Multiply((-1691519837), (0)))))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_0066;
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0066;
						case 4:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0066:
							num2 = 4;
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
		private struct <PlayRoleListTween>d__59 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CharacterCreatTeamPanel <>4__this;

			public UIAnimationAdapter.UIAnimEvent animEvent;

			public Func<ETTask> playPanelTween;

			private bool <paused>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CharacterCreatTeamPanel characterCreatTeamPanel = <>4__this;
				try
				{
					if (num != 0)
					{
						int num2 = 3;
						ref <PlayRoleListTween>d__59 reference2 = default;
						int num4 = default;
						ref <PlayRoleListTween>d__59 reference3 = default;
						while (true)
						{
							ref <PlayRoleListTween>d__59 reference;
							int num3;
							switch (num2)
							{
							default:
								if (characterCreatTeamPanel._roleScroll != null)
								{
									reference2 = ref this;
									num2 = 2;
								}
								else
								{
									reference2 = ref this;
									num2 = 0;
								}
								continue;
							case 0:
								reference = ref reference2;
								num3 = 0;
								goto IL_00aa;
							case 2:
								reference = ref reference2;
								num3 = (((YIUILoopScroll<IPCharacterData, RoleItem>)(characterCreatTeamPanel._roleScroll)).PauseScroll ? 1 : 0);
								goto IL_00aa;
							case 1:
								break;
								IL_00aa:
								num4 = num3;
								reference3 = ref reference;
								num2 = 1;
								continue;
							}
							break;
						}
						reference3.<paused>5__2 = (byte)num4 != 0;
					}
					try
					{
						int num2 = ((num == 0) ? 5 : 3);
						List<ETTask> list = default;
						ETTask eTTask = default;
						while (true)
						{
							switch (num2)
							{
							default:
								list = new List<ETTask>();
								if (characterCreatTeamPanel._roleScroll != null)
								{
									num2 = 1;
									continue;
								}
								goto IL_021d;
							case 5:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0116;
							case 1:
								((YIUILoopScroll<IPCharacterData, RoleItem>)(characterCreatTeamPanel._roleScroll)).StopMovement();
								((YIUILoopScroll<IPCharacterData, RoleItem>)(characterCreatTeamPanel._roleScroll)).PauseScroll = (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0;
								list.Add(((YIUILoopScroll<IPCharacterData, RoleItem>)(characterCreatTeamPanel._roleScroll)).PlayElementAnimEvent((UIAnimationAdapter.UIAnimEvent)((int)animEvent), (((byte)(1))) != 0));
								goto IL_021d;
							case 2:
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 0:
								list.Add(playPanelTween());
								eTTask = ((ETTask)(ETTaskHelper.WaitAll((List<ETTask>)(list)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 2;
									continue;
								}
								goto IL_0116;
							case 4:
								{
									((ETTask)(eTTask)).GetResult();
									break;
								}
								IL_021d:
								num2 = 0;
								continue;
								IL_0116:
								num2 = 4;
								continue;
							}
							break;
						}
					}
					finally
					{
						int num2 = 1;
						while (true)
						{
							switch (num2)
							{
							default:
								if (num < 0)
								{
									num2 = 2;
									continue;
								}
								break;
							case 0:
								((YIUILoopScroll<IPCharacterData, RoleItem>)(characterCreatTeamPanel._roleScroll)).PauseScroll = ((<paused>5__2 ? ((byte)1) : ((byte)0))) != 0;
								break;
							case 2:
								if (characterCreatTeamPanel._roleScroll != null)
								{
									num2 = 0;
									continue;
								}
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
		private struct <RefreshTeamerItemsAsync>d__86 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CharacterCreatTeamPanel <>4__this;

			public IPCharacterData newlyAddedCharacter;

			private int <serial>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CharacterCreatTeamPanel characterCreatTeamPanel = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 5 : 4);
					ETTask<YIUIAsyncMatchResult> eTTask = default;
					int num3 = default;
					YIUIAsyncMatchResult yIUIAsyncMatchResult = default;
					<>c__DisplayClass86_0 obj = default;
					bool teamerShowPending = default;
					while (true)
					{
						switch (num2)
						{
						case 5:
							eTTask = (ETTask<YIUIAsyncMatchResult>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_02e3;
						case 0:
							characterCreatTeamPanel._teamerSlotData.Add(num3);
							num3 += 1;
							goto IL_012b;
						case 6:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 9:
							((CharacterCreatTeamPanel)(characterCreatTeamPanel)).PlayTeamerShowAnimation();
							break;
						case 3:
							yIUIAsyncMatchResult = ((ETTask<YIUIAsyncMatchResult>)(eTTask)).GetResult();
							if (<serial>5__2 != characterCreatTeamPanel._teamerSerial)
							{
								break;
							}
							num2 = 1;
							continue;
						default:
							obj = new <>c__DisplayClass86_0();
							obj.<>4__this = <>4__this;
							obj.newlyAddedCharacter = newlyAddedCharacter;
							<serial>5__2 = (characterCreatTeamPanel._teamerSerial += 1);
							characterCreatTeamPanel._teamerMatching = (byte)(1) != 0;
							obj.selectedIPs = new List<IPCharacterData>(((CharacterCreatTeamPanel)(characterCreatTeamPanel)).GetSelectedIPs());
							characterCreatTeamPanel._teamerSlotData.Clear();
							num3 = 0;
							goto IL_012b;
						case 8:
							num2 = ((num3 < ExprUtility.Add((2018297415), (-2018297411))) ? 0 : 7);
							continue;
						case 7:
							eTTask = ((ETTask<YIUIAsyncMatchResult>)(YIUIMatchUIElementHelper.MatchAsync((IReadOnlyList<int>)(characterCreatTeamPanel._teamerSlotData), (PooledUIElementCollection<TeamerItem>)(characterCreatTeamPanel._teamerItems), (Action<int, TeamerItem, int>)(new Action<int, TeamerItem, int>(obj.<RefreshTeamerItemsAsync>b__0)), (RectTransform)(((CharacterCreatTeamPanelBase)(characterCreatTeamPanel)).u_ComSlot_TeamYIUIMatchUIElementSlot.rectTransform), (default)))).GetAwaiter();
							if (!((ETTask<YIUIAsyncMatchResult>)(eTTask)).IsCompleted)
							{
								num2 = 6;
								continue;
							}
							goto IL_02e3;
						case 2:
							((CharacterCreatTeamPanel)(characterCreatTeamPanel)).RefreshTeamerSlotVisibility();
							((CharacterCreatTeamPanel)(characterCreatTeamPanel)).BuildSlotRects();
							if (teamerShowPending)
							{
								num2 = 9;
								continue;
							}
							break;
						case 1:
							{
								characterCreatTeamPanel._teamerMatching = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
								teamerShowPending = characterCreatTeamPanel._teamerShowPending;
								characterCreatTeamPanel._teamerShowPending = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
								if (yIUIAsyncMatchResult != YIUIAsyncMatchResult.Committed)
								{
									break;
								}
								num2 = 2;
								continue;
							}
							IL_012b:
							num2 = 8;
							continue;
							IL_02e3:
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
		private struct <RequestNetworkAsync>d__38 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CharacterCreatTeamPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CharacterCreatTeamPanel characterCreatTeamPanel = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 0 : 2);
					ETTask<bool> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							((CharacterCreatTeamPanel)(characterCreatTeamPanel)).LoadAllIpList();
							eTTask = ((ETTask<bool>)(((CharacterComponent)(((Entity)(YIUIComponent.ClientScene)).CharacterComp())).RequestCharacterDetailInfoList((List<int>)(characterCreatTeamPanel._ipList)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_0050;
						case 3:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 0:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0050;
						case 1:
							{
								((ETTask<bool>)(eTTask)).GetResult();
								((CharacterCreatTeamPanel)(characterCreatTeamPanel)).LoadAllCharacters();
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

		public const int DefaultMaxTeamerCount = 4;

		private const int DefaultMinTeamerCount = 3;

		private int _maxTeamCount = ExprUtility.Add((2018297415), (-2018297411));

		private List<IPCharacterData> _allCharacters;

		private List<int> _ipList;

		private YIUILoopScroll<IPCharacterData, RoleItem> _roleScroll;

		private bool _roleListShowPending = (byte)(1) != 0;

		private bool _roleListClosing;

		private bool _roleListDirty;

		private GameObject _roleDragPressGo;

		private float _roleDragBeginTime;

		private int _lastRoleClickFrame = -1;

		private const float RoleClickRescueMaxDistance = 40f;

		private const float RoleClickRescueMaxDuration = 0.3f;

		private const string SfxEnter = "Play_ui_system_charselect_enter";

		private TeamerItem _dragItem;

		private int _dragIndex = -1;

		private readonly List<RectTransform> _slotRects = new List<RectTransform>();

		private readonly int AnimPressedHash = Animator.StringToHash((string)("Pressed"));

		private readonly List<int> _teamerSlotData = new List<int>();

		private PooledUIElementCollection<TeamerItem> _teamerItems;

		private int _teamerSerial;

		private bool _teamerMatching;

		private bool _teamerShowPending;

		private cfg.Cultivation.CCultivationStatus _leaderStatus;

		private RectTransform _statusTipsRect;

		private bool _guideStatusTipsShown;

		private bool _guideTipsListening;

		private int _guideTipsFinishCount;

		private List<IPCharacterData> _selectedIPs = new List<IPCharacterData>();

		private Action<List<IPCharacterData>> _onComplete;

		private bool _closeAfterComplete = (byte)(1) != 0;

		private ESystemType _belongSystemType;

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
			switch (0)
			{
			default:
			{
				((CharacterCreatTeamPanelBase)(this)).GetDependentRes((List<string>)(lstRes), (ParamVo)(paramVo));
				lstRes.Add("VGameUI/Common/Prefabs/Item/Item_OptionCard.prefab");
				List<cfg.ip_character.CIPCharacter>.Enumerator enumerator = ((cfg.ip_character.TbIPCharacter)(((Tables)(CfgManager.tables)).TbIPCharacter)).DataList.GetEnumerator();
				try
				{
					cfg.ip_character.CIPCharacter current = default;
					while (true)
					{
						int num = 0;
						while (true)
						{
							switch (num)
							{
							default:
								current = enumerator.Current;
								if (current != null)
								{
									num = 3;
									continue;
								}
								break;
							case 0:
								if (!enumerator.MoveNext())
								{
									return;
								}
								num = 1;
								continue;
							case 2:
								CharacterIllustrationHelper.AddPath((List<string>)(lstRes), (cfg.ip_character.IPCharacterEnum)((int)((cfg.ip_character.CIPCharacter)(current)).Id));
								break;
							case 3:
								if (((cfg.ip_character.CIPCharacter)(current)).CharacterModuleType == (cfg.ip_character.ECharacterModuleType)ExprUtility.Xor((-2097817526), (-2097817525)))
								{
									num = 2;
									continue;
								}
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

		protected override void Initialize()
		{
			int num = 1;
			YIUILoopScroll<IPCharacterData, RoleItem> yIUILoopScroll = default;
			YIUILoopScroll<IPCharacterData, RoleItem>.ListItemRelease listItemRelease = default;
			while (true)
			{
				YIUILoopScroll<IPCharacterData, RoleItem> yIUILoopScroll2;
				YIUILoopScroll<IPCharacterData, RoleItem>.ListItemRelease listItemRelease2;
				switch (num)
				{
				case 0:
					yIUILoopScroll2 = yIUILoopScroll;
					listItemRelease2 = (<>c.<>9__34_0 = (int index, RoleItem item) =>
					{
						((RoleItem)(item)).ReleaseAnimationState();
					});
					goto IL_00a2;
				default:
					_teamerItems = ((YIUIAsyncObjectPoolManager)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).AsyncPoolMgr)).CreateCollection<TeamerItem>((UIBase)(this));
					_roleScroll = new YIUILoopScroll<IPCharacterData, RoleItem>(((CharacterCreatTeamPanelBase)(this)).u_ComLoopScrollVerticalGroupLoopHorizontalScrollRect, OnRoleItemRenderer);
					yIUILoopScroll2 = _roleScroll;
					listItemRelease2 = <>c.<>9__34_0;
					if (listItemRelease2 == null)
					{
						listItemRelease = listItemRelease2;
						yIUILoopScroll = yIUILoopScroll2;
						num = 0;
						break;
					}
					goto IL_00a2;
				case 2:
					{
						((YIUILoopScroll<IPCharacterData, RoleItem>)(yIUILoopScroll)).AddItemReleaseListener((YIUILoopScroll<IPCharacterData, RoleItem>.ListItemRelease)(listItemRelease));
						((UnityEngine.UI.YIUILoopScrollRect.LoopScrollRectBase)(((CharacterCreatTeamPanelBase)(this)).u_ComLoopScrollVerticalGroupLoopHorizontalScrollRect)).SetOnBeginDragCB((Action<PointerEventData>)(new Action<PointerEventData>(OnRoleListBeginDrag)));
						((UnityEngine.UI.YIUILoopScrollRect.LoopScrollRectBase)(((CharacterCreatTeamPanelBase)(this)).u_ComLoopScrollVerticalGroupLoopHorizontalScrollRect)).SetOnEndDragCB((Action<PointerEventData>)(new Action<PointerEventData>(OnRoleListEndDrag)));
						((Item_AvatarFrame)(((CharacterCreatTeamPanelBase)(this)).u_UIItem_AvatarFrame)).SetClickSwitch((System.Action)(new System.Action(OnClickSwitchTeam)));
						((SwitchTeamPopup)(((CharacterCreatTeamPanelBase)(this)).u_UISwitchTeamPopup)).SetOnConfirm((Action<List<IPCharacterData>>)(new Action<List<IPCharacterData>>(OnSwitchTeamConfirmed)));
						((Btn_Common_Big)(((CharacterCreatTeamPanelBase)(this)).u_UIBtn_Common_Big)).SetBtnName((string)("完成选择"));
						((Btn_Common_Big)(((CharacterCreatTeamPanelBase)(this)).u_UIBtn_Common_Big)).SetBtnState((Btn_Common_Big.EBtn_Cultivation_BigState)(0));
						((Btn_Common_Big)(((CharacterCreatTeamPanelBase)(this)).u_UIBtn_Common_Big)).SetBtnAction((UnityAction)(new UnityAction(OnClickComplete)));
						((Btn_Common_Big)(((CharacterCreatTeamPanelBase)(this)).u_UIBtn_Common_Big)).SetBtnAudio((30014));
						((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_UI_CharacterUnlocked>)(new Action<Evt_UI_CharacterUnlocked>(OnCharacterUnlocked)), (((byte)(0))) != 0);
						((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_UI_OnIncreaseSuccess>)(new Action<Evt_UI_OnIncreaseSuccess>(OnCharacterIncreaseStar)), (((byte)(0))) != 0);
						return;
					}
					IL_00a2:
					listItemRelease = listItemRelease2;
					yIUILoopScroll = yIUILoopScroll2;
					num = 2;
					break;
				}
			}
		}

		private void ClearRoleDragRescue()
		{
			_roleDragPressGo = null;
			_roleDragBeginTime = 1913848805;
		}

		private void OnRoleListBeginDrag(PointerEventData e)
		{
			_roleDragPressGo = ((PointerEventData)(e)).pointerPress;
			_roleDragBeginTime = Time.realtimeSinceStartup;
		}

		private unsafe void OnRoleListEndDrag(PointerEventData e)
		{
			int num = 6;
			GameObject roleDragPressGo = default;
			float num3 = default;
			float num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (!((GameObject)(roleDragPressGo)).activeInHierarchy)
					{
						return;
					}
					num = 0;
					continue;
				case 2:
					if (!_roleListClosing)
					{
						num = 3;
						continue;
					}
					return;
				case 5:
					if (num3 > -1530698754)
					{
						return;
					}
					num = 4;
					continue;
				case 3:
					if ((UnityEngine.Object)(roleDragPressGo) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 1;
					continue;
				case 0:
					if (num2 > 212393557)
					{
						return;
					}
					num = 5;
					continue;
				case 4:
				{
					bool flag = ((PointerEventData)(e)).dragging;
					((PointerEventData)(e)).dragging = (((byte)(0))) != 0;
					try
					{
						switch (0)
						{
						}
						ExecuteEvents.Execute((GameObject)(roleDragPressGo), (BaseEventData)(e), (ExecuteEvents.EventFunction<IPointerClickHandler>)(ExecuteEvents.pointerClickHandler));
						return;
					}
					finally
					{
						switch (0)
						{
						default:
							((PointerEventData)(e)).dragging = ((flag ? ((byte)1) : ((byte)0))) != 0;
							break;
						}
					}
				}
				}
				bool flag2 = _lastRoleClickFrame == Time.frameCount;
				roleDragPressGo = _roleDragPressGo;
				float roleDragBeginTime = _roleDragBeginTime;
				((CharacterCreatTeamPanel)(this)).ClearRoleDragRescue();
				Vector2 vector = (((PointerEventData)(e)).position) - (((PointerEventData)(e)).pressPosition);
				num2 = ((Vector2*)((nint)(&vector)))->sqrMagnitude;
				num3 = ExprUtility.Subtract((Time.realtimeSinceStartup), (roleDragBeginTime));
				if (!flag2)
				{
					num = 2;
					continue;
				}
				return;
			}
		}

		[AsyncStateMachine(typeof(<RequestNetworkAsync>d__38))]
		public unsafe override ETTask RequestNetworkAsync()
		{
			<RequestNetworkAsync>d__38 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void Start()
		{
		}

		protected override void OnEnable()
		{
			_roleListShowPending = (byte)(1) != 0;
			_roleListClosing = (byte)(0) != 0;
			((CharacterCreatTeamPanel)(this)).ClearRoleDragRescue();
			((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).RegisterEvent((Action<Evt_NewbieGuideFindTargetUI>)(new Action<Evt_NewbieGuideFindTargetUI>(OnFindGuideTarget)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
		}

		protected override void OnDisable()
		{
			((CharacterCreatTeamPanel)(this)).ClearRoleDragRescue();
			((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).UnRegisterEvent((Action<Evt_NewbieGuideFindTargetUI>)(new Action<Evt_NewbieGuideFindTargetUI>(OnFindGuideTarget)));
			((CharacterCreatTeamPanel)(this)).CleanupGuideStatusTips();
		}

		protected override void OnDestroy()
		{
			int num = 7;
			List<IPCharacterData> list = default;
			EventDispatcherComponent eventDispatcherComponent = default;
			while (true)
			{
				switch (num)
				{
				default:
					((CharacterCreatTeamPanel)(this)).ClearRoleDragRescue();
					if ((UnityEngine.Object)(((CharacterCreatTeamPanelBase)(this)).u_ComLoopScrollVerticalGroupLoopHorizontalScrollRect) != (UnityEngine.Object)(null))
					{
						num = 2;
						break;
					}
					goto IL_013d;
				case 4:
				{
					((CharacterCreatTeamPanel)(this)).CleanupGuideStatusTips();
					((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_UI_CharacterUnlocked>)(new Action<Evt_UI_CharacterUnlocked>(OnCharacterUnlocked)));
					((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_UI_OnIncreaseSuccess>)(new Action<Evt_UI_OnIncreaseSuccess>(OnCharacterIncreaseStar)));
					List<IPCharacterData> allCharacters = _allCharacters;
					if (allCharacters == null)
					{
						list = allCharacters;
						num = 1;
					}
					else
					{
						list = allCharacters;
						num = 6;
					}
					break;
				}
				case 2:
					((UnityEngine.UI.YIUILoopScrollRect.LoopScrollRectBase)(((CharacterCreatTeamPanelBase)(this)).u_ComLoopScrollVerticalGroupLoopHorizontalScrollRect)).SetOnBeginDragCB((Action<PointerEventData>)(null));
					((UnityEngine.UI.YIUILoopScrollRect.LoopScrollRectBase)(((CharacterCreatTeamPanelBase)(this)).u_ComLoopScrollVerticalGroupLoopHorizontalScrollRect)).SetOnEndDragCB((Action<PointerEventData>)(null));
					goto IL_013d;
				case 1:
					return;
				case 0:
					num = 4;
					break;
				case 3:
				{
					EventDispatcherComponent eventDispatcherComponent2 = YIUIComponent.EventDispatcher;
					if (eventDispatcherComponent2 == null)
					{
						eventDispatcherComponent = eventDispatcherComponent2;
						num = 0;
					}
					else
					{
						eventDispatcherComponent = eventDispatcherComponent2;
						num = 5;
					}
					break;
				}
				case 5:
					((EventDispatcherComponent)(eventDispatcherComponent)).UnRegisterEvent((Action<Evt_NewbieGuideFindTargetUI>)(new Action<Evt_NewbieGuideFindTargetUI>(OnFindGuideTarget)));
					goto case 0;
				case 6:
					{
						list.Clear();
						return;
					}
					IL_013d:
					num = 3;
					break;
				}
			}
		}

		private void OnCharacterUnlocked(Evt_UI_CharacterUnlocked evt)
		{
			((CharacterCreatTeamPanel)(this)).RefreshRoleListOrMarkDirty();
		}

		private void OnCharacterIncreaseStar(Evt_UI_OnIncreaseSuccess evt)
		{
			((CharacterCreatTeamPanel)(this)).RefreshRoleListOrMarkDirty();
		}

		private void RefreshRoleListOrMarkDirty()
		{
						goto __obf_state_858_default;
			__obf_state_858_3:
				if (!((GameObject)(OwnerGameObject)).activeInHierarchy)
				{
					goto IL_0056;
				}
				goto __obf_state_858_1;
			__obf_state_858_0:
				_roleListDirty = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				return;
			__obf_state_858_default:
				if (!_roleListClosing)
				{
					goto __obf_state_858_4;
				}
				goto IL_0056;
			__obf_state_858_4:
				if (!(UnityEngine.Object)(OwnerGameObject) == (UnityEngine.Object)(null))
				{
					goto __obf_state_858_3;
				}
				goto IL_0056;
			__obf_state_858_1:
				{
					_roleListDirty = (byte)(0) != 0;
					((CharacterCreatTeamPanel)(this)).LoadAllCharacters();
					((CharacterCreatTeamPanel)(this)).SyncSelectedCharacters();
					((CharacterCreatTeamPanel)(this)).RefreshRoleList();
					((CharacterCreatTeamPanel)(this)).RefreshRoleItemMarks();
					((SwitchTeamPopup)(((CharacterCreatTeamPanelBase)(this)).u_UISwitchTeamPopup)).RefreshAvailability();
					((CharacterCreatTeamPanel)(this)).RefreshTeamInfo();
					return;
				}
			IL_0056:
				goto __obf_state_858_0;


		}

		private void SyncSelectedCharacters()
		{
			int num = 7;
			IPCharacterData iPCharacterData = default;
			int num3 = default;
			IPCharacterData iPCharacterData3 = default;
			int num2 = default;
			IPCharacterData iPCharacterData2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					iPCharacterData = _allCharacters[num3];
					if (iPCharacterData != null)
					{
						num = 6;
						continue;
					}
					goto IL_0112;
				case 6:
					if (iPCharacterData.IP == iPCharacterData3.IP)
					{
						num = 10;
						continue;
					}
					goto IL_0112;
				case 1:
					if (num3 < _allCharacters.Count)
					{
						num = 3;
						continue;
					}
					goto IL_0044;
				default:
					if (_selectedIPs != null)
					{
						num = 0;
						continue;
					}
					return;
				case 12:
					_selectedIPs[num2] = iPCharacterData2;
					goto IL_0106;
				case 10:
					iPCharacterData2 = iPCharacterData;
					goto IL_0044;
				case 5:
					if (num2 < _selectedIPs.Count)
					{
						num = 9;
						continue;
					}
					return;
				case 2:
					num2 = 0;
					break;
				case 9:
					iPCharacterData3 = _selectedIPs[num2];
					if (iPCharacterData3 != null)
					{
						num = 4;
						continue;
					}
					goto IL_0106;
				case 4:
					iPCharacterData2 = null;
					num3 = 0;
					goto IL_015a;
				case 0:
					if (_allCharacters != null)
					{
						num = 2;
						continue;
					}
					return;
				case 8:
					num3 = ExprUtility.Add((num3), (1));
					goto IL_015a;
				case 11:
					{
						num2 += 1;
						break;
					}
					IL_015a:
					num = 1;
					continue;
					IL_0106:
					num = 11;
					continue;
					IL_0112:
					num = 8;
					continue;
					IL_0044:
					if (iPCharacterData2 != null)
					{
						num = 12;
						continue;
					}
					goto IL_0106;
				}
				num = 5;
			}
		}

		private void FlushDirtyRoleList()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					((CharacterCreatTeamPanel)(this)).RefreshRoleListOrMarkDirty();
					return;
				}
				if (_roleListDirty)
				{
					num = 0;
					continue;
				}
				return;
			}
		}

		[AsyncStateMachine(typeof(<OnOpen>d__48))]
		protected unsafe override ETTask<bool> OnOpen()
		{
			<OnOpen>d__48 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnOpen>d__49))]
		public unsafe ETTask<bool> OnOpen(CharacterCreatTeamParam param)
		{
			<OnOpen>d__49 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.param = param;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void RefreshTitle()
		{
			int num = 5;
			ScenarioComponent scenarioComponent = default;
			int num3 = default;
			TextMeshProUGUI textMeshProUGUI3 = default;
			TextMeshProUGUI textMeshProUGUI = default;
			object obj = default;
			while (true)
			{
				int num2;
				TextMeshProUGUI textMeshProUGUI2;
				string text;
				switch (num)
				{
				case 3:
					num2 = (((ScenarioComponent)(scenarioComponent)).IsMatchCommission() ? 1 : 0);
					goto IL_00b0;
				case 4:
				{
					bool flag = (byte)num3 != 0;
					TextMeshProUGUI textMeshProUGUI4 = ((CharacterCreatTeamPanelBase)(this)).u_ComTxt_TitleTextMeshProUGUI;
					if (!flag)
					{
						textMeshProUGUI3 = textMeshProUGUI4;
						num = 2;
					}
					else
					{
						textMeshProUGUI3 = textMeshProUGUI4;
						num = 1;
					}
					break;
				}
				default:
					scenarioComponent = ((Entity)(YIUIComponent.ClientScene)).ScenarioComp();
					num = ((scenarioComponent != null) ? 3 : 6);
					break;
				case 2:
					textMeshProUGUI2 = textMeshProUGUI3;
					text = "选择至少［3］名选手组建队伍";
					goto IL_00d6;
				case 6:
					num2 = 0;
					goto IL_00b0;
				case 1:
					textMeshProUGUI2 = textMeshProUGUI3;
					text = Lang.GetText((1122181294 ^ 0x42E7B66B), (((byte)(0))) != 0);
					goto IL_00d6;
				case 0:
					{
						((TMP_Text)(textMeshProUGUI)).text = (string)(obj);
						return;
					}
					IL_00d6:
					obj = text;
					textMeshProUGUI = textMeshProUGUI2;
					num = 0;
					break;
					IL_00b0:
					num3 = num2;
					num = 4;
					break;
				}
			}
		}

		private void RefreshCommissionTips()
		{
			CultivationViewUtil.RefreshMatchCommissionTips((RectTransform)(((CharacterCreatTeamPanelBase)(this)).u_ComCommissionTipsRectTransform));
		}

		private void ResetState(CharacterCreatTeamParam param)
		{
			int num = 17;
			CharacterCreatTeamPanel characterCreatTeamPanel10 = default;
			object onComplete = default;
			CharacterCreatTeamPanel characterCreatTeamPanel7 = default;
			CharacterCreatTeamPanel characterCreatTeamPanel5 = default;
			CharacterCreatTeamPanel characterCreatTeamPanel11 = default;
			List<IPCharacterData> list2 = default;
			object obj3 = default;
			object obj4 = default;
			CharacterCreatTeamPanel characterCreatTeamPanel12 = default;
			int closeAfterComplete = default;
			ScenarioComponent scenarioComponent = default;
			CharacterCreatTeamPanel characterCreatTeamPanel3 = default;
			CharacterCreatTeamPanel characterCreatTeamPanel8 = default;
			int maxTeamCount = default;
			CharacterCreatTeamPanel characterCreatTeamPanel = default;
			List<IPCharacterData> selectedIPs = default;
			while (true)
			{
				CharacterCreatTeamPanel characterCreatTeamPanel13;
				CharacterCreatTeamPanel characterCreatTeamPanel9;
				List<IPCharacterData> list;
				CharacterCreatTeamPanel characterCreatTeamPanel4;
				int num2;
				object obj2;
				CharacterCreatTeamPanel characterCreatTeamPanel6;
				int num3;
				CharacterCreatTeamPanel characterCreatTeamPanel2;
				object obj;
				switch (num)
				{
				case 4:
					characterCreatTeamPanel10._onComplete = (Action<List<IPCharacterData>>)onComplete;
					if (param == null)
					{
						characterCreatTeamPanel7 = this;
						num = 7;
					}
					else
					{
						characterCreatTeamPanel7 = this;
						num = 18;
					}
					break;
				case 15:
					characterCreatTeamPanel13 = characterCreatTeamPanel5;
					if (param.MaxTeamCount <= ExprUtility.Multiply((-1691519837), (0)))
					{
						goto IL_0258;
					}
					characterCreatTeamPanel5 = characterCreatTeamPanel13;
					num = 10;
					break;
				case 8:
					characterCreatTeamPanel9 = characterCreatTeamPanel11;
					list = new List<IPCharacterData>(list2);
					goto IL_02c2;
				case 11:
					characterCreatTeamPanel4 = characterCreatTeamPanel5;
					num2 = ExprUtility.Add((2018297415), (-2018297411));
					goto IL_0272;
				case 1:
					obj2 = obj3;
					if (obj2 == null)
					{
						obj4 = obj2;
						num = 3;
						break;
					}
					goto IL_029b;
				case 13:
					((SwitchTeamPopup)(((CharacterCreatTeamPanelBase)(this)).u_UISwitchTeamPopup)).SetMaxTeamCount((_maxTeamCount));
					obj3 = param?.InitialTeam;
					num = 1;
					break;
				case 19:
					_maxTeamCount = TeamEntity.MaxMemberCnt;
					goto IL_0076;
				case 9:
					characterCreatTeamPanel12._closeAfterComplete = (byte)closeAfterComplete != 0;
					characterCreatTeamPanel13 = this;
					if (param != null)
					{
						characterCreatTeamPanel5 = characterCreatTeamPanel13;
						num = 15;
						break;
					}
					goto IL_0258;
				case 18:
					characterCreatTeamPanel6 = characterCreatTeamPanel7;
					num3 = (param.CloseAfterComplete ? 1 : 0);
					goto IL_023c;
				case 0:
					characterCreatTeamPanel9 = characterCreatTeamPanel11;
					list = new List<IPCharacterData>();
					goto IL_02c2;
				case 16:
					list2 = (List<IPCharacterData>)obj4;
					if (list2 == null)
					{
						characterCreatTeamPanel11 = this;
						num = 0;
					}
					else
					{
						characterCreatTeamPanel11 = this;
						num = 8;
					}
					break;
				case 3:
					obj2 = ((ScenarioComponent)(((Entity)(YIUIComponent.ClientScene)).ScenarioComp())).GetStartupIPCharacters();
					goto IL_029b;
				case 6:
					if (((ScenarioComponent)(scenarioComponent)).IsMatchCommission())
					{
						num = 19;
						break;
					}
					goto IL_0076;
				default:
					if (param == null)
					{
						characterCreatTeamPanel3 = this;
						num = 2;
					}
					else
					{
						characterCreatTeamPanel3 = this;
						num = 5;
					}
					break;
				case 5:
					characterCreatTeamPanel2 = characterCreatTeamPanel3;
					obj = param.OnComplete;
					goto IL_0213;
				case 12:
					characterCreatTeamPanel8._maxTeamCount = maxTeamCount;
					scenarioComponent = ((Entity)(YIUIComponent.ClientScene)).ScenarioComp();
					if (scenarioComponent != null)
					{
						num = 6;
						break;
					}
					goto IL_0076;
				case 7:
					characterCreatTeamPanel6 = characterCreatTeamPanel7;
					num3 = 1;
					goto IL_023c;
				case 10:
					characterCreatTeamPanel4 = characterCreatTeamPanel5;
					num2 = param.MaxTeamCount;
					goto IL_0272;
				case 2:
					characterCreatTeamPanel2 = characterCreatTeamPanel3;
					obj = null;
					goto IL_0213;
				case 14:
					{
						characterCreatTeamPanel._selectedIPs = selectedIPs;
						((CharacterCreatTeamPanel)(this)).TrimSelectedTeamToMax();
						return;
					}
					IL_02c2:
					selectedIPs = list;
					characterCreatTeamPanel = characterCreatTeamPanel9;
					num = 14;
					break;
					IL_0213:
					onComplete = obj;
					characterCreatTeamPanel10 = characterCreatTeamPanel2;
					num = 4;
					break;
					IL_029b:
					obj4 = obj2;
					num = 16;
					break;
					IL_0272:
					maxTeamCount = num2;
					characterCreatTeamPanel8 = characterCreatTeamPanel4;
					num = 12;
					break;
					IL_023c:
					closeAfterComplete = num3;
					characterCreatTeamPanel12 = characterCreatTeamPanel6;
					num = 9;
					break;
					IL_0076:
					num = 13;
					break;
					IL_0258:
					characterCreatTeamPanel5 = characterCreatTeamPanel13;
					num = 11;
					break;
				}
			}
		}

		private void TrimSelectedTeamToMax()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (_selectedIPs.Count <= _maxTeamCount)
					{
						return;
					}
					break;
				case 1:
					_selectedIPs.RemoveRange(_maxTeamCount, ExprUtility.Subtract((_selectedIPs.Count), (_maxTeamCount)));
					return;
				}
				num = 1;
			}
		}

		protected override void OnOpenTweenStart()
		{
						goto __obf_state_859_default;
			__obf_state_859_default:
				((BasePanel)(this)).OnOpenTweenStart();
				((CharacterCreatTeamPanel)(this)).FlushDirtyRoleList();
				if (_belongSystemType != ESystemType.Unknown)
				{
					goto __obf_state_859_2;
				}
				goto IL_0066;
			__obf_state_859_2:
				((SystemBGMDomainManager)(StandardSingleton<SystemBGMDomainManager>.Instance)).EnterSystem((ESystemType)((int)_belongSystemType));
				goto IL_0066;
			__obf_state_859_1:
				{
					((VGameAudioManager)(VGameAudioManager.Instance)).Play((SoundType)(0), (string)("Play_ui_system_charselect_enter"), ((ulong)(0)), (((byte)(0))) != 0, (null), (-1), (-1), (GameObject)(null), (string)(null), (((byte)(1))) != 0);
					return;
				}
			IL_0066:
				goto __obf_state_859_1;


		}

		[AsyncStateMachine(typeof(<OnOpenTween>d__55))]
		protected unsafe override ETTask OnOpenTween()
		{
			<OnOpenTween>d__55 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void OnOpenTweenEnd()
		{
			int num = 0;
			int num2 = default;
			RoleItem roleItem = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num2 = ((YIUILoopScroll<IPCharacterData, RoleItem>)(_roleScroll)).ItemStart;
					goto IL_0067;
				default:
					_roleListShowPending = (byte)(0) != 0;
					if (_roleScroll != null)
					{
						num = 2;
						break;
					}
					goto IL_0041;
				case 7:
				{
					RoleItem roleItem2 = ((YIUILoopScroll<IPCharacterData, RoleItem>)(_roleScroll)).GetItemByIndex((num2), (((byte)(0))) != 0);
					if (roleItem2 == null)
					{
						roleItem = roleItem2;
						num = 1;
					}
					else
					{
						roleItem = roleItem2;
						num = 5;
					}
					break;
				}
				case 1:
					num = 4;
					break;
				case 4:
					num2 += 1;
					goto IL_0067;
				case 3:
					if (num2 < ((YIUILoopScroll<IPCharacterData, RoleItem>)(_roleScroll)).ItemEnd)
					{
						num = 7;
						break;
					}
					goto IL_0041;
				case 5:
					((RoleItem)(roleItem)).FinishDeferredShow();
					goto case 1;
				case 6:
					{
						((BasePanel)(this)).OnOpenTweenEnd();
						return;
					}
					IL_0067:
					num = 3;
					break;
					IL_0041:
					num = 6;
					break;
				}
			}
		}

		protected override void OnCloseTweenStart()
		{
			((BasePanel)(this)).OnCloseTweenStart();
			_teamerShowPending = (byte)(0) != 0;
			_roleListClosing = (byte)(1) != 0;
			((CharacterCreatTeamPanel)(this)).ClearRoleDragRescue();
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).FireEvent((default));
		}

		[AsyncStateMachine(typeof(<OnCloseTween>d__58))]
		protected unsafe override ETTask OnCloseTween()
		{
			<OnCloseTween>d__58 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<PlayRoleListTween>d__59))]
		private unsafe ETTask PlayRoleListTween(UIAnimationAdapter.UIAnimEvent animEvent, Func<ETTask> playPanelTween)
		{
			<PlayRoleListTween>d__59 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.animEvent = animEvent;
			obj.playPanelTween = playPanelTween;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void RefreshTeamInfo()
		{
			((Item_AvatarFrame)(((CharacterCreatTeamPanelBase)(this)).u_UIItem_AvatarFrame)).Update((List<IPCharacterData>)(((CharacterCreatTeamPanel)(this)).GetSelectedIPs()));
			((CharacterCreatTeamPanel)(this)).RefreshLeaderStatus();
			((SwitchTeamPopup)(((CharacterCreatTeamPanelBase)(this)).u_UISwitchTeamPopup)).RefreshSelection((List<IPCharacterData>)(((CharacterCreatTeamPanel)(this)).GetSelectedIPs()));
		}

		private void RefreshLeaderStatus()
		{
			int num = 0;
			int num2 = default;
			List<IPCharacterData> list = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					_leaderStatus = ((cfg.Cultivation.TbCultivationStatus)(((Tables)(CfgManager.tables)).TbCultivationStatus)).GetOrDefault((num2));
					if (_leaderStatus != null)
					{
						num = 2;
						continue;
					}
					return;
				case 1:
					if (list.Count != 0)
					{
						num = 4;
						continue;
					}
					return;
				case 4:
					num2 = CharacterCreatTeamPanel.GetLeaderStatusID((cfg.ip_character.IPCharacterEnum)((int)list[0].IP));
					if (num2 <= 0)
					{
						return;
					}
					num = 3;
					continue;
				case 2:
					((Graphic)(((CharacterCreatTeamPanelBase)(this)).u_ComBtn_StatusImage)).color = (Color.white);
					((GameObject)(((UnityEngine.Component)(((CharacterCreatTeamPanelBase)(this)).u_ComBtn_StatusImage)).gameObject)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					((ETTask)(((Image)(((CharacterCreatTeamPanelBase)(this)).u_ComBtn_StatusImage)).SetImageSpriteByIconStr((string)(((cfg.Cultivation.CCultivationStatus)(_leaderStatus)).Icon), (((byte)(0))) != 0, (((byte)(1))) != 0))).Coroutine();
					return;
				}
				_leaderStatus = null;
				((GameObject)(((UnityEngine.Component)(((CharacterCreatTeamPanelBase)(this)).u_ComBtn_StatusImage)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
				list = ((CharacterCreatTeamPanel)(this)).GetSelectedIPs();
				if (list != null)
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		private static int GetLeaderStatusID(cfg.ip_character.IPCharacterEnum ip)
		{
			int num = 6;
			IPCharacterData iPCharacterData = default;
			CharacterComponent characterComponent = default;
			object obj = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 2:
					obj2 = null;
					goto IL_00af;
				case 1:
					if (iPCharacterData.LeaderStatusID > 0)
					{
						num = 0;
						continue;
					}
					goto IL_0032;
				case 0:
					return iPCharacterData.LeaderStatusID;
				case 5:
					obj2 = ((CharacterComponent)(characterComponent)).GetUnlockedIPCharacter((cfg.ip_character.IPCharacterEnum)((int)ip));
					goto IL_00af;
				case 4:
					iPCharacterData = (IPCharacterData)obj;
					if (iPCharacterData != null)
					{
						num = 1;
						continue;
					}
					goto IL_0032;
				case 3:
					{
						return LeaderStatusPreviewHelper.GetPreviewLeaderStatusId((cfg.ip_character.IPCharacterEnum)((int)ip));
					}
					IL_00af:
					obj = obj2;
					num = 4;
					continue;
					IL_0032:
					num = 3;
					continue;
				}
				CharacterComponent characterComponent2 = ((Entity)(YIUIComponent.ClientScene)).CharacterComp();
				if (characterComponent2 == null)
				{
					characterComponent = characterComponent2;
					num = 2;
				}
				else
				{
					characterComponent = characterComponent2;
					num = 5;
				}
			}
		}

		private void OnClickComplete()
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 1:
				{
					string text = Lang.GetText((300757), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					int num3 = 0;
					int num4 = 0;
					TraceRt.ViewEnter((ExprUtility.Add((-418975543), (499651565))));
					UIHelper.ShowTips((string)(text), (TipsMode)(num3), (num4));
					TraceRt.ViewExit();
					return;
				}
				case 3:
				{
					Action<List<IPCharacterData>> onComplete = _onComplete;
					_onComplete = null;
					onComplete(new List<IPCharacterData>(_selectedIPs));
					goto IL_0179;
				}
				case 0:
					DungeonNewbieGuide.FireComplete((string)("CharacterCreatTeam_completeBtn_click"));
					if (_onComplete != null)
					{
						num = 3;
						break;
					}
					goto IL_0179;
				case 5:
					if (_closeAfterComplete)
					{
						num = 4;
						break;
					}
					return;
				default:
				{
					int num2 = Math.Min(3, _maxTeamCount);
					num = ((_selectedIPs.Count >= num2) ? 0 : 1);
					break;
				}
				case 4:
					{
						((ETTask)(((BasePanel)(this)).CloseAsync((((byte)(1))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (EWindowCloseOption)(0)))).Coroutine();
						return;
					}
					IL_0179:
					num = 5;
					break;
				}
			}
		}

		private void OnClickSwitchTeam()
		{
			((ETTask)(((SwitchTeamPopup)(((CharacterCreatTeamPanelBase)(this)).u_UISwitchTeamPopup)).Toggle((List<IPCharacterData>)(((CharacterCreatTeamPanel)(this)).GetSelectedIPs())))).Coroutine();
		}

		private void OnSwitchTeamConfirmed(List<IPCharacterData> members)
		{
			int num = 1;
			CharacterCreatTeamPanel characterCreatTeamPanel2 = default;
			CharacterCreatTeamPanel characterCreatTeamPanel = default;
			List<IPCharacterData> selectedIPs = default;
			while (true)
			{
				CharacterCreatTeamPanel characterCreatTeamPanel3;
				List<IPCharacterData> list;
				switch (num)
				{
				case 3:
					characterCreatTeamPanel3 = characterCreatTeamPanel2;
					list = new List<IPCharacterData>();
					goto IL_004f;
				case 2:
					characterCreatTeamPanel3 = characterCreatTeamPanel2;
					list = new List<IPCharacterData>(members);
					goto IL_004f;
				default:
					if (members == null)
					{
						characterCreatTeamPanel2 = this;
						num = 3;
					}
					else
					{
						characterCreatTeamPanel2 = this;
						num = 2;
					}
					break;
				case 0:
					{
						characterCreatTeamPanel._selectedIPs = selectedIPs;
						((CharacterCreatTeamPanel)(this)).TrimSelectedTeamToMax();
						((CharacterCreatTeamPanel)(this)).RefreshTeamerItemsFromTempTeam((IPCharacterData)(null));
						((CharacterCreatTeamPanel)(this)).RefreshRoleItemMarks();
						((CharacterCreatTeamPanel)(this)).RefreshTeamInfo();
						return;
					}
					IL_004f:
					selectedIPs = list;
					characterCreatTeamPanel = characterCreatTeamPanel3;
					num = 0;
					break;
				}
			}
		}

		private List<IPCharacterData> GetSelectedIPs()
		{
			return _selectedIPs;
		}

		protected override void OnEventBtnStatusAction()
		{
			((ETTask)(((CharacterCreatTeamPanel)(this)).OpenLeaderStatusTipsAsync())).Coroutine();
		}

		[AsyncStateMachine(typeof(<OpenLeaderStatusTipsAsync>d__68))]
		private unsafe ETTask OpenLeaderStatusTipsAsync()
		{
			<OpenLeaderStatusTipsAsync>d__68 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void BuildSlotRects()
		{
			switch (0)
			{
			default:
			{
				_slotRects.Clear();
				using IEnumerator<TeamerItem> enumerator = _teamerItems.GetEnumerator();
				List<RectTransform> list2 = default;
				TeamerItem current = default;
				object item = default;
				List<RectTransform> list3 = default;
				while (true)
				{
					int num = 4;
					while (true)
					{
						List<RectTransform> list;
						object obj;
						switch (num)
						{
						case 2:
							list = list2;
							obj = ((TeamerItemBase)(current)).u_ComNode_TeamRectTransform;
							break;
						case 4:
							if (enumerator.MoveNext())
							{
								num = 1;
								continue;
							}
							return;
						case 0:
							goto end_IL_0039;
						default:
						{
							current = enumerator.Current;
							List<RectTransform> slotRects = _slotRects;
							if (current == null)
							{
								list2 = slotRects;
								num = 3;
							}
							else
							{
								list2 = slotRects;
								num = 2;
							}
							continue;
						}
						case 3:
							list = list2;
							obj = null;
							break;
						}
						item = obj;
						list3 = list;
						num = 0;
						continue;
						end_IL_0039:
						break;
					}
					list3.Add((RectTransform)item);
				}
			}
			}
		}

		private int HitTeamerIndex(Vector2 screenPos, Camera cam)
		{
			RectTransform rectTransform = default;
			int num2 = default;
						goto __obf_state_860_default;
			__obf_state_860_2:
				rectTransform = _slotRects[num2];
				if (!(UnityEngine.Object)(rectTransform) == (UnityEngine.Object)(null))
				{
					goto __obf_state_860_1;
				}
				goto IL_0060;
			__obf_state_860_1:
				if (RectTransformUtility.RectangleContainsScreenPoint((RectTransform)(rectTransform), (screenPos), (Camera)(cam)))
				{
					return num2;
				}
				goto IL_0060;
			__obf_state_860_default:
				num2 = ExprUtility.Multiply((-1691519837), (0));
				goto IL_009f;
			__obf_state_860_3:
				if (num2 < _slotRects.Count)
				{
					goto __obf_state_860_2;
				}
				return -1;
			__obf_state_860_0:
				{
					num2 += 1;
					goto IL_009f;
				}
			IL_0060:
				goto __obf_state_860_0;
			IL_009f:
				goto __obf_state_860_3;


		}

		private void LoadAllIpList()
		{
			int num = 3;
			CharacterComponent characterComponent = default;
			List<IPCharacterData> list = default;
			cfg.ip_character.CIPCharacter cIPCharacter = default;
			IPCharacterData current = default;
			while (true)
			{
				switch (num)
				{
				default:
					characterComponent = ((Entity)(YIUIComponent.ClientScene)).CharacterComp();
					if (characterComponent == null)
					{
						return;
					}
					num = 2;
					break;
				case 1:
					if (list.Count == 0)
					{
						return;
					}
					num = 0;
					break;
				case 2:
					list = ((CharacterComponent)(characterComponent)).GetFullIPCharacters();
					if (list != null)
					{
						num = 1;
						break;
					}
					return;
				case 0:
				{
					_ipList = new List<int>();
					List<IPCharacterData>.Enumerator enumerator = list.GetEnumerator();
					try
					{
						while (true)
						{
							num = 0;
							while (true)
							{
								switch (num)
								{
								case 3:
									if (((cfg.ip_character.CIPCharacter)(cIPCharacter)).CharacterModuleType == (cfg.ip_character.ECharacterModuleType)ExprUtility.Xor((-2097817526), (-2097817525)))
									{
										num = 1;
										continue;
									}
									break;
								case 1:
									_ipList.Add((int)current.IP);
									break;
								default:
									current = enumerator.Current;
									if (current != null)
									{
										num = 4;
										continue;
									}
									break;
								case 4:
									cIPCharacter = ((cfg.ip_character.TbIPCharacter)(((Tables)(CfgManager.tables)).TbIPCharacter)).GetOrDefault((cfg.ip_character.IPCharacterEnum)((int)current.IP));
									if (cIPCharacter != null)
									{
										num = 3;
										continue;
									}
									break;
								case 0:
									if (!enumerator.MoveNext())
									{
										return;
									}
									num = 2;
									continue;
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

		private void LoadAllCharacters()
		{
			int num = 2;
			List<IPCharacterData> list = default;
			CharacterComponent characterComponent = default;
			cfg.ip_character.CIPCharacter cIPCharacter = default;
			IPCharacterData current = default;
			List<IPCharacterData> list2 = default;
			Comparison<IPCharacterData> comparison = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (list.Count == 0)
					{
						return;
					}
					num = 0;
					break;
				case 3:
					list = ((CharacterComponent)(characterComponent)).GetFullIPCharacters();
					if (list == null)
					{
						return;
					}
					num = 1;
					break;
				default:
					characterComponent = ((Entity)(YIUIComponent.ClientScene)).CharacterComp();
					if (characterComponent != null)
					{
						num = 3;
						break;
					}
					return;
				case 0:
				{
					_allCharacters = new List<IPCharacterData>();
					List<IPCharacterData>.Enumerator enumerator = list.GetEnumerator();
					try
					{
						while (true)
						{
							IL_00e7:
							num = 0;
							while (true)
							{
								switch (num)
								{
								case 1:
									if (((cfg.ip_character.CIPCharacter)(cIPCharacter)).CharacterModuleType == (cfg.ip_character.ECharacterModuleType)(1))
									{
										num = 3;
										continue;
									}
									break;
								case 0:
									if (!enumerator.MoveNext())
									{
										goto end_IL_0091;
									}
									num = 4;
									continue;
								case 2:
									cIPCharacter = ((cfg.ip_character.TbIPCharacter)(((Tables)(CfgManager.tables)).TbIPCharacter)).GetOrDefault((cfg.ip_character.IPCharacterEnum)((int)current.IP));
									if (cIPCharacter != null)
									{
										num = 1;
										continue;
									}
									break;
								case 3:
									_allCharacters.Add(current);
									break;
								default:
									current = enumerator.Current;
									if (current != null)
									{
										num = 2;
										continue;
									}
									break;
								}
								goto IL_00e7;
								continue;
								end_IL_0091:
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
					while (true)
					{
						List<IPCharacterData> list3;
						Comparison<IPCharacterData> comparison2;
						switch (num)
						{
						case 0:
							list3 = list2;
							comparison2 = (<>c.<>9__72_0 = (IPCharacterData a, IPCharacterData b) =>
							{
								int num2 = 4;
								while (true)
								{
									switch (num2)
									{
									default:
										num2 = ((b.Level != a.Level) ? 1 : 3);
										break;
									case 2:
										return b.FavorLevel.CompareTo(a.FavorLevel);
									case 3:
										num2 = ((b.FavorLevel == a.FavorLevel) ? 0 : 2);
										break;
									case 1:
										return b.Level.CompareTo(a.Level);
									case 0:
										return a.IP.CompareTo(b.IP);
									}
								}
							});
							goto IL_01df;
						default:
							list3 = _allCharacters;
							comparison2 = <>c.<>9__72_0;
							if (comparison2 == null)
							{
								comparison = comparison2;
								list2 = list3;
								num = 0;
								break;
							}
							goto IL_01df;
						case 1:
							{
								list2.Sort(comparison);
								return;
							}
							IL_01df:
							comparison = comparison2;
							list2 = list3;
							num = 1;
							break;
						}
					}
				}
				}
			}
		}

		private void RefreshRoleList()
		{
						goto __obf_state_861_default;
			__obf_state_861_0:
				if (_allCharacters == null)
				{
					return;
				}
				goto __obf_state_861_2;
			__obf_state_861_default:
				if (_roleScroll != null)
				{
					goto __obf_state_861_0;
				}
				return;
			__obf_state_861_2:
				((CharacterCreatTeamPanel)(this)).ClearRoleDragRescue();
				((YIUILoopScroll<IPCharacterData, RoleItem>)(_roleScroll)).SetDataRefresh((IList<IPCharacterData>)(_allCharacters));
				return;


		}

		private void OnRoleItemRenderer(int index, IPCharacterData data, RoleItem item, bool select)
		{
			int num = 0;
			List<IPCharacterData> list = default;
			<>c__DisplayClass74_0 obj = default;
			int num2 = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				case 3:
					num3 = 0;
					goto IL_00b9;
				case 4:
					if (_roleListClosing)
					{
						return;
					}
					num = 5;
					continue;
				case 2:
					num3 = ((list.Find(obj.<OnRoleItemRenderer>b__0) != null) ? 1 : 0);
					goto IL_00b9;
				case 5:
					list = ((CharacterCreatTeamPanel)(this)).GetSelectedIPs();
					num = ((list != null) ? 2 : 3);
					continue;
				case 1:
					{
						bool flag = (byte)num2 != 0;
						((RoleItem)(item)).SetCharacterData((IPCharacterData)(obj.data), (Action<IPCharacterData>)(new Action<IPCharacterData>(OnSelectRoleItem)), ((flag ? ((byte)1) : ((byte)0))) != 0, ((_roleListShowPending ? ((byte)1) : ((byte)0))) != 0);
						return;
					}
					IL_00b9:
					num2 = num3;
					num = 1;
					continue;
				}
				obj = new <>c__DisplayClass74_0();
				obj.data = data;
				if (obj.data == null || item == null)
				{
					return;
				}
				num = 4;
			}
		}

		private void OnSelectRoleItem(IPCharacterData data)
		{
			int num = 2;
			int num2 = default;
			<>c__DisplayClass75_0 obj = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					_selectedIPs.RemoveAt(num2);
					((CharacterCreatTeamPanel)(this)).RefreshTeamerItemsFromTempTeam((IPCharacterData)(null));
					((CharacterCreatTeamPanel)(this)).RefreshRoleItemMarks();
					((CharacterCreatTeamPanel)(this)).RefreshTeamInfo();
					return;
				case 4:
					if (_selectedIPs.Count >= _maxTeamCount)
					{
						return;
					}
					num = 3;
					continue;
				case 0:
					num2 = _selectedIPs.FindIndex(obj.<OnSelectRoleItem>b__0);
					num = ((num2 >= ExprUtility.Multiply((-1691519837), (0))) ? 1 : 4);
					continue;
				case 3:
					_selectedIPs.Add(obj.data);
					((CharacterCreatTeamPanel)(this)).RefreshTeamerItemsFromTempTeam((IPCharacterData)(obj.data));
					((CharacterCreatTeamPanel)(this)).RefreshRoleItemMarks();
					((CharacterCreatTeamPanel)(this)).RefreshTeamInfo();
					((CharacterCreatTeamPanel)(this)).CheckGuideTopRolesSelected();
					return;
				}
				obj = new <>c__DisplayClass75_0();
				obj.data = data;
				_lastRoleClickFrame = Time.frameCount;
				if (obj.data != null)
				{
					num = 0;
					continue;
				}
				return;
			}
		}

		private void OnFindGuideTarget(Evt_NewbieGuideFindTargetUI evt)
		{
			int num = 9;
			object obj6 = default;
			object obj7 = default;
			EGuideSpecialTargetType eGuideSpecialTargetType = default;
			int result = default;
			RectTransform rectTransform = default;
			YIUILoopScroll<IPCharacterData, RoleItem> yIUILoopScroll = default;
			RectTransform rectTransform2 = default;
			object obj2 = default;
			object obj4 = default;
			TeamerItem teamerItem2 = default;
			while (true)
			{
				object obj8;
				object obj;
				object obj3;
				switch (num)
				{
				case 0:
				{
					object obj5 = obj6;
					if (obj5 == null)
					{
						obj7 = obj5;
						num = 20;
					}
					else
					{
						obj7 = obj5;
						num = 10;
					}
					break;
				}
				case 15:
					if (eGuideSpecialTargetType != (EGuideSpecialTargetType)300102)
					{
						return;
					}
					num = 12;
					break;
				case 14:
					if (result <= 0)
					{
						return;
					}
					num = 4;
					break;
				case 1:
					evt.Result = rectTransform;
					return;
				case 19:
					obj8 = ((YIUILoopScroll<IPCharacterData, RoleItem>)(yIUILoopScroll)).GetItemByIndex((result - (1)), (((byte)(0))) != 0);
					goto IL_02af;
				case 8:
					if (!int.TryParse(evt.Param, out result))
					{
						return;
					}
					num = 14;
					break;
				case 4:
					eGuideSpecialTargetType = evt.Type;
					num = ((eGuideSpecialTargetType == (EGuideSpecialTargetType)(300101)) ? 11 : 15);
					break;
				case 20:
					obj = null;
					goto IL_02d9;
				default:
					if ((UnityEngine.Object)(evt.Result) != (UnityEngine.Object)(null))
					{
						return;
					}
					num = 8;
					break;
				case 3:
					obj8 = null;
					goto IL_02af;
				case 16:
					if (((GameObject)(((UnityEngine.Component)(rectTransform2)).gameObject)).activeInHierarchy)
					{
						num = 5;
						break;
					}
					return;
				case 12:
					if (result <= ((PooledUIElementCollection<TeamerItem>)(_teamerItems)).Count)
					{
						num = 6;
						break;
					}
					return;
				case 10:
					obj = ((UIBase)obj7).OwnerRectTransform;
					goto IL_02d9;
				case 2:
					rectTransform2 = (RectTransform)obj2;
					if ((UnityEngine.Object)(rectTransform2) != (UnityEngine.Object)(null))
					{
						num = 16;
						break;
					}
					return;
				case 17:
					rectTransform = (RectTransform)obj4;
					if ((UnityEngine.Object)(rectTransform) != (UnityEngine.Object)(null))
					{
						num = 7;
						break;
					}
					return;
				case 5:
					evt.Result = rectTransform2;
					return;
				case 7:
					if (((GameObject)(((UnityEngine.Component)(rectTransform)).gameObject)).activeInHierarchy)
					{
						num = 1;
						break;
					}
					return;
				case 13:
					obj3 = null;
					goto IL_0303;
				case 18:
					obj3 = teamerItem2.OwnerRectTransform;
					goto IL_0303;
				case 11:
				{
					YIUILoopScroll<IPCharacterData, RoleItem> roleScroll = _roleScroll;
					if (roleScroll == null)
					{
						yIUILoopScroll = roleScroll;
						num = 3;
					}
					else
					{
						yIUILoopScroll = roleScroll;
						num = 19;
					}
					break;
				}
				case 6:
					{
						TeamerItem teamerItem = ((PooledUIElementCollection<TeamerItem>)(_teamerItems))[(result - (1))];
						if (teamerItem == null)
						{
							teamerItem2 = teamerItem;
							num = 13;
						}
						else
						{
							teamerItem2 = teamerItem;
							num = 18;
						}
						break;
					}
					IL_02d9:
					obj2 = obj;
					num = 2;
					break;
					IL_0303:
					obj4 = obj3;
					num = 17;
					break;
					IL_02af:
					obj6 = obj8;
					num = 0;
					break;
				}
			}
		}

		public bool TryGetGuideStatusRects(out RectTransform btnRect, out RectTransform tipsRect)
		{
			int num = 6;
			ref RectTransform reference2 = default;
			ref RectTransform reference = default;
			object obj = default;
			while (true)
			{
				ref RectTransform reference3;
				object obj2;
				switch (num)
				{
				case 7:
					reference3 = ref reference2;
					obj2 = null;
					goto IL_0112;
				case 3:
					reference3 = ref reference2;
					obj2 = ((Graphic)(((CharacterCreatTeamPanelBase)(this)).u_ComBtn_StatusImage)).rectTransform;
					goto IL_0112;
				case 5:
					return ((GameObject)(((UnityEngine.Component)(tipsRect)).gameObject)).activeInHierarchy;
				case 0:
					if ((UnityEngine.Object)(tipsRect) != (UnityEngine.Object)(null))
					{
						num = 5;
						break;
					}
					goto IL_0058;
				default:
					if (!(UnityEngine.Object)(((CharacterCreatTeamPanelBase)(this)).u_ComBtn_StatusImage) != (UnityEngine.Object)(null))
					{
						reference2 = ref btnRect;
						num = 7;
					}
					else
					{
						reference2 = ref btnRect;
						num = 3;
					}
					break;
				case 1:
					if (((GameObject)(((UnityEngine.Component)(btnRect)).gameObject)).activeInHierarchy)
					{
						num = 0;
						break;
					}
					goto IL_0058;
				case 4:
					reference = (RectTransform)obj;
					tipsRect = _statusTipsRect;
					if ((UnityEngine.Object)(btnRect) != (UnityEngine.Object)(null))
					{
						num = 1;
						break;
					}
					goto IL_0058;
				case 2:
					{
						return (byte)(0) != 0;
					}
					IL_0058:
					num = 2;
					break;
					IL_0112:
					obj = obj2;
					reference = ref reference3;
					num = 4;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<GuideOpenStatusTipsThenCompleteSwapAsync>d__78))]
		private unsafe ETTask GuideOpenStatusTipsThenCompleteSwapAsync()
		{
			<GuideOpenStatusTipsThenCompleteSwapAsync>d__78 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void StartListenGuideTipsClose()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (_guideTipsListening)
					{
						return;
					}
					break;
				case 1:
					_guideTipsListening = (byte)(1) != 0;
					_guideTipsFinishCount = 0;
					((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).RegisterEvent((Action<Evt_NewbieGuideNotifyFinish>)(new Action<Evt_NewbieGuideNotifyFinish>(OnGuideStepFinish)), (((byte)(0))) != 0);
					((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).RegisterEvent((Action<Evt_NewbieGuideNotifyFailure>)(new Action<Evt_NewbieGuideNotifyFailure>(OnGuideStepFailure)), (((byte)(0))) != 0);
					return;
				}
				num = 1;
			}
		}

		private void StopListenGuideTipsClose()
		{
			int num = 5;
			EventDispatcherComponent eventDispatcherComponent = default;
			EventDispatcherComponent eventDispatcherComponent2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
				{
					EventDispatcherComponent eventDispatcherComponent4 = YIUIComponent.EventDispatcher;
					if (eventDispatcherComponent4 == null)
					{
						eventDispatcherComponent = eventDispatcherComponent4;
						num = 2;
					}
					else
					{
						eventDispatcherComponent = eventDispatcherComponent4;
						num = 0;
					}
					break;
				}
				case 2:
					return;
				case 1:
					((EventDispatcherComponent)(eventDispatcherComponent2)).UnRegisterEvent((Action<Evt_NewbieGuideNotifyFinish>)(new Action<Evt_NewbieGuideNotifyFinish>(OnGuideStepFinish)));
					goto case 4;
				case 6:
				{
					_guideTipsListening = (byte)(0) != 0;
					EventDispatcherComponent eventDispatcherComponent3 = YIUIComponent.EventDispatcher;
					if (eventDispatcherComponent3 == null)
					{
						eventDispatcherComponent2 = eventDispatcherComponent3;
						num = 4;
					}
					else
					{
						eventDispatcherComponent2 = eventDispatcherComponent3;
						num = 1;
					}
					break;
				}
				case 4:
					num = 3;
					break;
				default:
					if (!_guideTipsListening)
					{
						return;
					}
					num = 6;
					break;
				case 0:
					((EventDispatcherComponent)(eventDispatcherComponent)).UnRegisterEvent((Action<Evt_NewbieGuideNotifyFailure>)(new Action<Evt_NewbieGuideNotifyFailure>(OnGuideStepFailure)));
					return;
				}
			}
		}

		private void OnGuideStepFailure(Evt_NewbieGuideNotifyFailure evt)
		{
			((CharacterCreatTeamPanel)(this)).CleanupGuideStatusTips();
		}

		private void OnGuideStepFinish(Evt_NewbieGuideNotifyFinish evt)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if ((_guideTipsFinishCount = ExprUtility.Add((_guideTipsFinishCount), (ExprUtility.Xor((-2097817526), (-2097817525))))) < 2)
					{
						return;
					}
					break;
				case 0:
					((CharacterCreatTeamPanel)(this)).CleanupGuideStatusTips();
					return;
				}
				num = 0;
			}
		}

		private void CleanupGuideStatusTips()
		{
						goto __obf_state_862_default;
			__obf_state_862_1:
				_guideStatusTipsShown = (byte)(0) != 0;
				_statusTipsRect = null;
				if (YIUIFramework.Singleton<PanelMgr>.Inst != null)
				{
					goto __obf_state_862_3;
				}
				return;
			__obf_state_862_3:
				if (((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).HasOpened<LoadPrefabPanel>((((byte)(1))) != 0))
				{
					goto __obf_state_862_0;
				}
				return;
			__obf_state_862_0:
				((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).ClosePanel<LoadPrefabPanel>((((byte)(1))) != 0, (((byte)(0))) != 0, (EWindowCloseOption)(0));
				return;
			__obf_state_862_default:
				((CharacterCreatTeamPanel)(this)).StopListenGuideTipsClose();
				if (!_guideStatusTipsShown)
				{
					return;
				}
				goto __obf_state_862_1;


		}

		private void CheckGuideTopRolesSelected()
		{
			int num = 3;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					if (_allCharacters.Count < 3)
					{
						return;
					}
					num = 7;
					break;
				case 7:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0045;
				case 1:
					num = ((num2 < 3) ? 4 : 2);
					break;
				default:
					if (!DungeonNewbieGuide.IsFirstEnterRunning)
					{
						return;
					}
					num = 6;
					break;
				case 0:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0045;
				case 6:
					if (_allCharacters != null)
					{
						num = 5;
						break;
					}
					return;
				case 4:
				{
					cfg.ip_character.IPCharacterEnum ip = _allCharacters[num2].IP;
					if (_selectedIPs.FindIndex((IPCharacterData x) => x.IP == ip) >= ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 0;
						break;
					}
					return;
				}
				case 2:
					{
						DungeonNewbieGuide.FireComplete((string)("CharacterCreatTeam_top3Roles_selected"));
						return;
					}
					IL_0045:
					num = 1;
					break;
				}
			}
		}

		public void RefreshTeamerItemsFromTempTeam(IPCharacterData newlyAddedCharacter = null)
		{
			((ETTask)(((CharacterCreatTeamPanel)(this)).RefreshTeamerItemsAsync((IPCharacterData)(newlyAddedCharacter)))).Coroutine();
		}

		[AsyncStateMachine(typeof(<RefreshTeamerItemsAsync>d__86))]
		private unsafe ETTask RefreshTeamerItemsAsync(IPCharacterData newlyAddedCharacter)
		{
			<RefreshTeamerItemsAsync>d__86 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.newlyAddedCharacter = newlyAddedCharacter;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void PlayTeamerShowAnimation()
		{
			switch (0)
			{
			default:
			{
				using IEnumerator<TeamerItem> enumerator = _teamerItems.GetEnumerator();
				TeamerItem teamerItem = default;
				while (true)
				{
					int num = 0;
					while (true)
					{
						switch (num)
						{
						case 2:
							break;
						case 1:
							((TeamerItem)(teamerItem)).PlayShowAnimation();
							break;
						case 0:
							if (!enumerator.MoveNext())
							{
								return;
							}
							num = 3;
							continue;
						default:
						{
							TeamerItem current = enumerator.Current;
							if (current == null)
							{
								teamerItem = current;
								num = 2;
							}
							else
							{
								teamerItem = current;
								num = 1;
							}
							continue;
						}
						}
						break;
					}
				}
			}
			}
		}

		private void RefreshTeamerSlotVisibility()
		{
			int num = 5;
			TeamerItem teamerItem = default;
			int num2 = default;
			object obj = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					teamerItem = ((PooledUIElementCollection<TeamerItem>)(_teamerItems))[(num2)];
					obj = teamerItem?.OwnerRectTransform;
					num = 0;
					continue;
				case 1:
					((GameObject)(((UnityEngine.Component)(teamerItem.OwnerRectTransform)).gameObject)).SetActive((((num2 < _maxTeamCount) ? ((byte)1) : ((byte)0))) != 0);
					goto IL_0068;
				case 0:
					if (!(UnityEngine.Object)(obj) == (UnityEngine.Object)(null))
					{
						num = 1;
						continue;
					}
					goto IL_0068;
				case 3:
					if (num2 < ((PooledUIElementCollection<TeamerItem>)(_teamerItems)).Count)
					{
						num = 2;
						continue;
					}
					return;
				default:
					num2 = 0;
					break;
				case 4:
					{
						num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
						break;
					}
					IL_0068:
					num = 4;
					continue;
				}
				num = 3;
			}
		}

		private void SetTeamerItem(TeamerItem item, int slotIndex, List<IPCharacterData> selectedIPs, IPCharacterData newlyAddedCharacter)
		{
			if (item == null)
			{
				return;
			}
			int num;
			if (selectedIPs != null)
			{
				num = 0;
				goto IL_000b;
			}
			goto IL_00a0;
			IL_000b:
			IPCharacterData iPCharacterData = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					((ETTask)(((Animator)(((TeamerItemBase)(item)).u_ComMaskAnimator)).PlayAndWaitAnimation((UIAnimNameDefine.ShowHash), (1913848805), (1908845755), (ExprUtility.Multiply((-1691519837), (0))), (ExprUtility.Multiply((-1691519837), (0))), (0), (((byte)(0))) != 0))).Coroutine();
					return;
				case 5:
					iPCharacterData = selectedIPs[slotIndex];
					((TeamerItem)(item)).SetCharacter((cfg.ip_character.IPCharacterEnum)((int)iPCharacterData.IP), (slotIndex), (Action<int>)(new Action<int>(OnRemoveTeamerItem)));
					((TeamerItem)(item)).SnapIconToFrame();
					if (newlyAddedCharacter != null)
					{
						num = 4;
						continue;
					}
					return;
				case 2:
					((TeamerItem)(item)).SetEmpty();
					((TeamerItem)(item)).SnapIconToFrame();
					return;
				case 4:
					if (iPCharacterData.IP == newlyAddedCharacter.IP)
					{
						num = 1;
						continue;
					}
					return;
				case 1:
					if ((UnityEngine.Object)(((TeamerItemBase)(item)).u_ComMaskAnimator) != (UnityEngine.Object)(null))
					{
						num = 3;
						continue;
					}
					return;
				}
				if (slotIndex >= selectedIPs.Count)
				{
					break;
				}
				num = 5;
			}
			goto IL_00a0;
			IL_00a0:
			num = 2;
			goto IL_000b;
		}

		private void OnRemoveTeamerItem(int index)
		{
						goto __obf_state_863_default;
			__obf_state_863_3:
				if (index < 0)
				{
					return;
				}
				goto __obf_state_863_0;
			__obf_state_863_0:
				if (index >= _selectedIPs.Count)
				{
					return;
				}
				goto __obf_state_863_2;
			__obf_state_863_default:
				if (DungeonNewbieGuide.IsFirstEnterRunning)
				{
					return;
				}
				goto __obf_state_863_3;
			__obf_state_863_2:
				_selectedIPs.RemoveAt(index);
				((CharacterCreatTeamPanel)(this)).RefreshTeamerItemsFromTempTeam((IPCharacterData)(null));
				((CharacterCreatTeamPanel)(this)).RefreshRoleItemMarks();
				((CharacterCreatTeamPanel)(this)).RefreshTeamInfo();
				return;


		}

		private void RefreshRoleItemMarks()
		{
			int num2 = default;
			<>c__DisplayClass91_0 obj2 = default;
			RoleItem roleItem = default;
			object obj = default;
			List<IPCharacterData> list = default;
						goto __obf_state_864_default;
			__obf_state_864_6:
				num2 += ExprUtility.Xor((-2097817526), (-2097817525));
				goto IL_0040;
			__obf_state_864_default:
				if (_roleScroll != null)
				{
					goto __obf_state_864_0;
				}
				return;
			__obf_state_864_7:
				obj2 = new <>c__DisplayClass91_0();
				roleItem = ((YIUILoopScroll<IPCharacterData, RoleItem>)(_roleScroll)).GetItemByIndex((num2), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
				obj = roleItem?.OwnerGameObject;
				goto __obf_state_864_5;
			__obf_state_864_5:
				if (!(UnityEngine.Object)(obj) == (UnityEngine.Object)(null))
				{
					goto __obf_state_864_1;
				}
				goto IL_0158;
			__obf_state_864_1:
				if (((GameObject)(roleItem.OwnerGameObject)).activeInHierarchy)
				{
					goto __obf_state_864_8;
				}
				goto IL_0158;
			__obf_state_864_3:
				if (num2 >= ((YIUILoopScroll<IPCharacterData, RoleItem>)(_roleScroll)).ItemEnd)
				{
					return;
				}
				goto __obf_state_864_7;
			__obf_state_864_10:
				list = ((CharacterCreatTeamPanel)(this)).GetSelectedIPs();
				num2 = ((YIUILoopScroll<IPCharacterData, RoleItem>)(_roleScroll)).ItemStart;
				goto IL_0040;
			__obf_state_864_2:
				((RoleItem)(roleItem)).ShowMark();
				goto IL_0158;
			__obf_state_864_8:
				obj2.data = ((RoleItem)(roleItem)).GetCharacterData();
				if (obj2.data != null)
				{
					if (list != null)
					{
						goto __obf_state_864_9;
					}
					goto IL_007d;
				}
				goto IL_0158;
			__obf_state_864_9:
				if (list.Exists(obj2.<RefreshRoleItemMarks>b__0))
				{
					goto __obf_state_864_2;
				}
				goto IL_007d;
			__obf_state_864_4:
				((RoleItem)(roleItem)).HideMark();
				goto IL_0158;
			__obf_state_864_0:
				{
					if (!_roleListClosing)
					{
						goto __obf_state_864_10;
					}
					return;
				}
			IL_0158:
				goto __obf_state_864_6;
			IL_007d:
				goto __obf_state_864_4;
			IL_0040:
				goto __obf_state_864_3;


		}

		private void RegisterTeamerDrag(TeamerItem item)
		{
			int num = 1;
			GameObject gameObject = default;
			<>c__DisplayClass92_0 obj = default;
			DragCallback dragCallback = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					gameObject = ((UnityEngine.Component)(((TeamerItemBase)(obj.item)).u_ComIconRectTransform)).gameObject;
					dragCallback = ((GameObject)(gameObject)).GetComponent<DragCallback>();
					if ((UnityEngine.Object)(dragCallback) == (UnityEngine.Object)(null))
					{
						num = 3;
						continue;
					}
					goto IL_001e;
				case 3:
					dragCallback = ((GameObject)(gameObject)).AddComponent<DragCallback>();
					goto IL_001e;
				case 0:
					{
						((DragCallback)(dragCallback)).SetOnBeginDrag((Action<PointerEventData>)(new Action<PointerEventData>(obj.<RegisterTeamerDrag>b__0)));
						((DragCallback)(dragCallback)).SetOnDrag((Action<PointerEventData>)(new Action<PointerEventData>(obj.<RegisterTeamerDrag>b__1)));
						((DragCallback)(dragCallback)).SetOnEndDrag((Action<PointerEventData>)(new Action<PointerEventData>(obj.<RegisterTeamerDrag>b__2)));
						return;
					}
					IL_001e:
					num = 0;
					continue;
				}
				obj = new <>c__DisplayClass92_0();
				obj.<>4__this = this;
				obj.item = item;
				if (obj.item != null)
				{
					num = 2;
					continue;
				}
				return;
			}
		}

		private void OnTeamerBeginDrag(TeamerItem item, PointerEventData eventData)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (((TeamerItem)(item)).teamIndex < ExprUtility.Multiply((-1691519837), (0)))
					{
						return;
					}
					break;
				case 0:
					_dragItem = item;
					_dragIndex = ((TeamerItem)(item)).teamIndex;
					((TeamerItem)(item)).SetDragging((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					((ETTask)(((Animator)(((TeamerItemBase)(item)).u_ComMaskAnimator)).PlayAndWaitAnimation((AnimPressedHash), (1913848805), (1908845755), (0), (ExprUtility.Multiply((-1691519837), (0))), (ExprUtility.Multiply((-1691519837), (0))), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).Coroutine();
					return;
				}
				num = 0;
			}
		}

		private unsafe void OnTeamerDrag(TeamerItem item, PointerEventData eventData)
		{
			RectTransform rectTransform = default;
			Vector2 vector = default;
						goto __obf_state_865_default;
			__obf_state_865_0:
				if (RectTransformUtility.ScreenPointToLocalPointInRectangle((RectTransform)(rectTransform), (((PointerEventData)(eventData)).position), (Camera)(((PointerEventData)(eventData)).pressEventCamera), out vector))
				{
					goto __obf_state_865_2;
				}
				return;
			__obf_state_865_2:
				((RectTransform)(((TeamerItemBase)(item)).u_ComIconRectTransform)).anchoredPosition = (vector);
				return;
			__obf_state_865_default:
				if (_dragItem != item)
				{
					return;
				}
				goto __obf_state_865_3;
			__obf_state_865_3:
				rectTransform = ((Transform)(((TeamerItemBase)(item)).u_ComIconRectTransform)).parent as RectTransform;
				if ((UnityEngine.Object)(rectTransform) != (UnityEngine.Object)(null))
				{
					goto __obf_state_865_0;
				}
				return;


		}

		private void OnTeamerEndDrag(TeamerItem item, PointerEventData eventData)
		{
			int num = 6;
			bool flag = default;
			int dragIndex = default;
			int num2 = default;
			bool flag2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					((TeamerItem)(item)).SnapIconToFrame();
					((TeamerItem)(item)).SetDragging((((byte)(0))) != 0);
					_dragItem = null;
					_dragIndex = -1;
					((CharacterCreatTeamPanel)(this)).RefreshTeamerItemsFromTempTeam((IPCharacterData)(null));
					((CharacterCreatTeamPanel)(this)).RefreshRoleItemMarks();
					((CharacterCreatTeamPanel)(this)).RefreshTeamInfo();
					if (flag)
					{
						num = 4;
						continue;
					}
					return;
				case 7:
					if (CharacterCreatTeamPanel.IsGuideSwapPair((dragIndex), (num2)))
					{
						break;
					}
					goto IL_0235;
				case 2:
					_selectedIPs.RemoveAt(_dragIndex);
					goto IL_0235;
				case 4:
					((ETTask)(((CharacterCreatTeamPanel)(this)).GuideOpenStatusTipsThenCompleteSwapAsync())).Coroutine();
					return;
				case 9:
				{
					List<IPCharacterData> selectedIPs = _selectedIPs;
					int dragIndex2 = _dragIndex;
					List<IPCharacterData> selectedIPs2 = _selectedIPs;
					int index = num2;
					IPCharacterData iPCharacterData = _selectedIPs[num2];
					IPCharacterData iPCharacterData2 = _selectedIPs[_dragIndex];
					IPCharacterData iPCharacterData3 = (selectedIPs[dragIndex2] = iPCharacterData);
					iPCharacterData3 = (selectedIPs2[index] = iPCharacterData2);
					flag = flag2;
					goto IL_0235;
				}
				case 0:
					if (num2 >= 0)
					{
						num = 5;
						continue;
					}
					if (!flag2)
					{
						num = 2;
						continue;
					}
					goto IL_0235;
				case 5:
					if (num2 != _dragIndex)
					{
						num = 8;
						continue;
					}
					goto IL_0235;
				case 8:
					if (num2 < _selectedIPs.Count)
					{
						if (flag2)
						{
							num = 7;
							continue;
						}
						break;
					}
					goto IL_0235;
				case 1:
				{
					Camera camera = ((PointerEventData)(eventData)).pressEventCamera;
					num2 = ((CharacterCreatTeamPanel)(this)).HitTeamerIndex((((PointerEventData)(eventData)).position), (Camera)(camera));
					dragIndex = _dragIndex;
					flag2 = DungeonNewbieGuide.IsFirstEnterRunning;
					flag = (byte)(0) != 0;
					if (_dragIndex >= 0)
					{
						num = 10;
						continue;
					}
					goto IL_0235;
				}
				default:
					if (_dragItem == item)
					{
						num = 1;
						continue;
					}
					return;
				case 10:
					{
						if (_dragIndex < _selectedIPs.Count)
						{
							num = 0;
							continue;
						}
						goto IL_0235;
					}
					IL_0235:
					num = 3;
					continue;
				}
				num = 9;
			}
		}

		private static bool IsGuideSwapPair(int a, int b)
		{
			int num = 5;
			int num3 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num = ((a == num3) ? 0 : 2);
					break;
				case 0:
					return b == num2;
				case 4:
					if (b != num3)
					{
						goto IL_004f;
					}
					num = 1;
					break;
				case 2:
					return (byte)(0) != 0;
				default:
					num2 = 0;
					num3 = 1;
					if (a == num2)
					{
						num = 4;
						break;
					}
					goto IL_004f;
				case 1:
					{
						return (byte)(1) != 0;
					}
					IL_004f:
					num = 3;
					break;
				}
			}
		}
	}
}
