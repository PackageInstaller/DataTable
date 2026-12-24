namespace VGame.YIUI.Common
{
	public sealed class MatchRecordDetailContent : MatchRecordDetailContentBase
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass27_0
		{
			public bool[] visibleFlags;

			internal void <MatchStatusIconsAsync>b__0(MemoryCardStatusData data, TeamIconItem item, int index)
			{
				if (data != null && item != null)
				{
					switch (0)
					{
					}
					visibleFlags[index] = ((TeamIconItem)(item)).SetTeamIcon((MemoryCardStatusData)(data), (((byte)(1))) != 0);
				}
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <MatchStatusIconsAsync>d__27 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public MatchRecordDetailContent <>4__this;

			private <>c__DisplayClass27_0 <>8__1;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				MatchRecordDetailContent matchRecordDetailContent = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 8 : 7);
					int num5 = default;
					ETTask<YIUIAsyncMatchResult> eTTask = default;
					TeamIconItem teamIconItem = default;
					GameObject gameObject3 = default;
					GameObject gameObject = default;
					int num3 = default;
					while (true)
					{
						GameObject gameObject2;
						int num4;
						switch (num2)
						{
						case 11:
							if (num5 >= ((PooledUIElementCollection<TeamIconItem>)(matchRecordDetailContent._iconItems)).Count)
							{
								goto end_IL_0037;
							}
							num2 = 15;
							continue;
						case 1:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 3:
						{
							GameObject ownerGameObject = teamIconItem.OwnerGameObject;
							if (num5 < <>8__1.visibleFlags.Length)
							{
								gameObject3 = ownerGameObject;
								num2 = 10;
							}
							else
							{
								gameObject3 = ownerGameObject;
								num2 = 13;
							}
							continue;
						}
						case 6:
							num5 = ExprUtility.Multiply((-1691519837), (0));
							goto IL_0171;
						case 14:
							if (((ETTask<YIUIAsyncMatchResult>)(eTTask)).GetResult() != YIUIAsyncMatchResult.Committed)
							{
								goto end_IL_0037;
							}
							num2 = 2;
							continue;
						case 0:
							if (!(UnityEngine.Object)(teamIconItem.OwnerGameObject) == (UnityEngine.Object)(null))
							{
								num2 = 3;
								continue;
							}
							goto IL_00d7;
						case 9:
							if (!(UnityEngine.Object)(matchRecordDetailContent.OwnerGameObject) == (UnityEngine.Object)(null))
							{
								num2 = 6;
								continue;
							}
							goto end_IL_0037;
						case 4:
							num5 = ExprUtility.Add((num5), (1));
							goto IL_0171;
						case 2:
							if (matchRecordDetailContent._iconItems != null)
							{
								num2 = 9;
								continue;
							}
							goto end_IL_0037;
						default:
							<>8__1 = new <>c__DisplayClass27_0();
							if (matchRecordDetailContent._iconItems != null)
							{
								num2 = 5;
								continue;
							}
							goto end_IL_0037;
						case 5:
							<>8__1.visibleFlags = new bool[matchRecordDetailContent._memoryCardStatusDatas.Count];
							eTTask = ((ETTask<YIUIAsyncMatchResult>)(YIUIMatchUIElementHelper.MatchAsync((IReadOnlyList<MemoryCardStatusData>)(matchRecordDetailContent._memoryCardStatusDatas), (PooledUIElementCollection<TeamIconItem>)(matchRecordDetailContent._iconItems), (Action<MemoryCardStatusData, TeamIconItem, int>)((Action<MemoryCardStatusData, TeamIconItem, int>)((MemoryCardStatusData data, TeamIconItem item, int index) =>
							{
								if (data != null && item != null)
								{
									switch (0)
									{
									default:
										<>8__1.visibleFlags[index] = ((TeamIconItem)(item)).SetTeamIcon((MemoryCardStatusData)(data), (((byte)(1))) != 0);
										break;
									}
								}
							})), (RectTransform)(((MatchRecordDetailContentBase)(matchRecordDetailContent)).u_ComSlot_IconlistRectTransform), (default)))).GetAwaiter();
							if (!((ETTask<YIUIAsyncMatchResult>)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_02f5;
						case 7:
							eTTask = (ETTask<YIUIAsyncMatchResult>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_02f5;
						case 13:
							gameObject2 = gameObject3;
							num4 = 0;
							break;
						case 15:
							teamIconItem = ((PooledUIElementCollection<TeamIconItem>)(matchRecordDetailContent._iconItems))[(num5)];
							if (teamIconItem != null)
							{
								num2 = 0;
								continue;
							}
							goto IL_00d7;
						case 10:
							gameObject2 = gameObject3;
							num4 = (<>8__1.visibleFlags[num5] ? 1 : 0);
							break;
						case 12:
							{
								((GameObject)(gameObject)).SetActive((((byte)num3)) != 0);
								goto IL_00d7;
							}
							IL_02f5:
							num2 = 14;
							continue;
							IL_0171:
							num2 = 11;
							continue;
							IL_00d7:
							num2 = 4;
							continue;
						}
						num3 = num4;
						gameObject = gameObject2;
						num2 = 12;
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
					<>8__1 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<>8__1 = null;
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
		private struct <OpenFixPanel>d__29 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public MatchRecordDetailContent <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				MatchRecordDetailContent matchRecordDetailContent = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 1 : 0);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							if (matchRecordDetailContent._cardData == null)
							{
								break;
							}
							num2 = 4;
							continue;
						case 4:
							eTTask = ((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<MatchRecordFixDurablityPanel, MemoryCardBriefData>((MemoryCardBriefData)(matchRecordDetailContent._cardData), (EWindowOpenOption)(0)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_0128;
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0128;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0128:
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
		private struct <RefreshBonusNextFrame>d__23 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public MatchRecordDetailContent <>4__this;

			private MemoryCardBriefData <data>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				MatchRecordDetailContent matchRecordDetailContent = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 5 : 3);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 5:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00dd;
						case 4:
							((ETTask)(eTTask)).GetResult();
							if ((UnityEngine.Object)(matchRecordDetailContent.OwnerGameObject) == (UnityEngine.Object)(null))
							{
								break;
							}
							num2 = 1;
							continue;
						default:
							<data>5__2 = matchRecordDetailContent._cardData;
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitFrameAsync((ETCancellationToken)(null)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_00dd;
						case 1:
							if (matchRecordDetailContent._cardData != <data>5__2)
							{
								break;
							}
							num2 = 2;
							continue;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							{
								((YIUILoopScroll<(int, int), BonusItem>)(matchRecordDetailContent.loopScroll)).RefreshCells();
								break;
							}
							IL_00dd:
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
					<data>5__2 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<data>5__2 = null;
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
		private struct <SendCardIsCollect>d__28 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public MatchRecordDetailContent <>4__this;

			private MemoryCardBriefData <data>5__2;

			private bool <isCollect>5__3;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				MatchRecordDetailContent matchRecordDetailContent = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 13 : 3);
					UIAnimationAdapter uIAnimationAdapter3 = default;
					ETTask eTTask = default;
					UIAnimationAdapter uIAnimationAdapter = default;
					object obj = default;
					ETTask<bool> eTTask2 = default;
					MemoryCardBriefData memoryCardBriefData2 = default;
					MemoryCardBriefData memoryCardBriefData3 = default;
					int num4 = default;
					while (true)
					{
						UIAnimationAdapter uIAnimationAdapter2;
						string text;
						MemoryCardBriefData memoryCardBriefData;
						int num3;
						switch (num2)
						{
						case 4:
							uIAnimationAdapter2 = uIAnimationAdapter3;
							text = "UI_FindDetailsView_NoCollect_Switch";
							break;
						case 12:
						{
							UIAnimationAdapter uIAnimationAdapter4 = ((MatchRecordDetailContentBase)(matchRecordDetailContent)).u_ComFindDetailsViewUIAnimationAdapter;
							if (!<isCollect>5__3)
							{
								uIAnimationAdapter3 = uIAnimationAdapter4;
								num2 = 14;
							}
							else
							{
								uIAnimationAdapter3 = uIAnimationAdapter4;
								num2 = 4;
							}
							continue;
						}
						default:
							num2 = ((num == (1)) ? 10 : 5);
							continue;
						case 14:
							uIAnimationAdapter2 = uIAnimationAdapter3;
							text = "UI_FindDetailsView_Collect_Switch";
							break;
						case 6:
							eTTask = ((ETTask)(((UIAnimationAdapter)(uIAnimationAdapter)).Play((string)(obj), (((byte)(1))) != 0, (0), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (0), (ETCancellationToken)(null), (1913848805), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_0354;
						case 15:
							if (matchRecordDetailContent._cardData == <data>5__2)
							{
								num2 = 12;
								continue;
							}
							goto IL_00bf;
						case 9:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
							return;
						case 3:
							eTTask2 = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00b3;
						case 7:
							((ETTask)(eTTask)).GetResult();
							goto IL_00bf;
						case 1:
							if (((ETTask<bool>)(eTTask2)).GetResult())
							{
								num2 = 17;
								continue;
							}
							goto end_IL_0037;
						case 17:
						{
							MemoryCardBriefData memoryCardBriefData4 = <data>5__2;
							if (!<isCollect>5__3)
							{
								memoryCardBriefData2 = memoryCardBriefData4;
								num2 = 8;
							}
							else
							{
								memoryCardBriefData2 = memoryCardBriefData4;
								num2 = 18;
							}
							continue;
						}
						case 16:
						{
							MemoryCardComponent memoryCardComponent = ((Entity)(YIUIComponent.ClientScene)).MemoryCardComp();
							<isCollect>5__3 = ((((MemoryCardBriefData)(<data>5__2)).IsFavorited == (1)) ? 1 : 0) == 0;
							eTTask2 = ((ETTask<bool>)(((MemoryCardComponent)(memoryCardComponent)).RequestMemoryCardCollect((((MemoryCardBriefData)(<data>5__2)).CardID), ((<isCollect>5__3 ? ((byte)1) : ((byte)0))) != 0))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask2)).IsCompleted)
							{
								num2 = 9;
								continue;
							}
							goto IL_00b3;
						}
						case 0:
							num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 11:
							((MemoryCardBriefData)(memoryCardBriefData3)).IsFavorited = (num4);
							if ((UnityEngine.Object)(matchRecordDetailContent.OwnerGameObject) != (UnityEngine.Object)(null))
							{
								num2 = 15;
								continue;
							}
							goto IL_00bf;
						case 10:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0354;
						case 18:
							memoryCardBriefData = memoryCardBriefData2;
							num3 = 1;
							goto IL_0453;
						case 2:
							((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).FireEvent((new Evt_MatchRecordIsCollect
							{
								CardId = ((MemoryCardBriefData)(<data>5__2)).CardID,
								IsCollect = <isCollect>5__3
							}));
							goto end_IL_0037;
						case 5:
							<data>5__2 = matchRecordDetailContent._cardData;
							if (<data>5__2 == null)
							{
								goto end_IL_0037;
							}
							num2 = 16;
							continue;
						case 8:
							{
								memoryCardBriefData = memoryCardBriefData2;
								num3 = ExprUtility.Multiply((-1691519837), (0));
								goto IL_0453;
							}
							IL_00bf:
							num2 = 2;
							continue;
							IL_0453:
							num4 = num3;
							memoryCardBriefData3 = memoryCardBriefData;
							num2 = 11;
							continue;
							IL_0354:
							num2 = 7;
							continue;
							IL_00b3:
							num2 = 1;
							continue;
						}
						obj = text;
						uIAnimationAdapter = uIAnimationAdapter2;
						num2 = 6;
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
					<data>5__2 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<data>5__2 = null;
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
		private struct <SendRename>d__33 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public MatchRecordDetailContent <>4__this;

			public string text;

			private MemoryCardBriefData <data>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				MatchRecordDetailContent matchRecordDetailContent = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 9 : 10);
					ETTask<string> eTTask = default;
					TextMeshProUGUI textMeshProUGUI3 = default;
					string text = default;
					TextMeshProUGUI textMeshProUGUI = default;
					object obj = default;
					while (true)
					{
						TextMeshProUGUI textMeshProUGUI2;
						string text2;
						switch (num2)
						{
						case 8:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 11:
							if (matchRecordDetailContent._cardData == <data>5__2)
							{
								num2 = 2;
								continue;
							}
							goto IL_00cd;
						case 7:
							textMeshProUGUI2 = textMeshProUGUI3;
							text2 = ZString.Format((string)("{0}{1}"), (string)(text.Substring(0, 14)), (string)("..."));
							break;
						case 2:
						{
							matchRecordDetailContent.DisplayName = text;
							TextMeshProUGUI textMeshProUGUI4 = ((MatchRecordDetailContentBase)(matchRecordDetailContent)).u_ComTxt_NumTextMeshProUGUI;
							if (text.Length <= ExprUtility.Add((1343776737), (-1343776723)))
							{
								textMeshProUGUI3 = textMeshProUGUI4;
								num2 = 1;
							}
							else
							{
								textMeshProUGUI3 = textMeshProUGUI4;
								num2 = 7;
							}
							continue;
						}
						case 5:
							((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).FireEvent((new Evt_MatchRecordRename
							{
								CardId = ((MemoryCardBriefData)(<data>5__2)).CardID,
								CardName = text
							}));
							goto end_IL_0037;
						case 10:
							eTTask = (ETTask<string>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01bb;
						case 1:
							textMeshProUGUI2 = textMeshProUGUI3;
							text2 = text;
							break;
						case 6:
							eTTask = ((ETTask<string>)(((MemoryCardComponent)(((Entity)(YIUIComponent.ClientScene)).MemoryCardComp())).RequestMemoryCardRename((((MemoryCardBriefData)(<data>5__2)).CardID), (string)(this.text)))).GetAwaiter();
							if (!((ETTask<string>)(eTTask)).IsCompleted)
							{
								num2 = 8;
								continue;
							}
							goto IL_01bb;
						case 3:
							text = ((ETTask<string>)(eTTask)).GetResult();
							if (text != null)
							{
								num2 = 0;
								continue;
							}
							goto end_IL_0037;
						default:
							<data>5__2 = matchRecordDetailContent._cardData;
							if (<data>5__2 != null)
							{
								num2 = 6;
								continue;
							}
							goto end_IL_0037;
						case 4:
							((TMP_Text)(textMeshProUGUI)).text = (string)(obj);
							goto IL_00cd;
						case 0:
							{
								((MemoryCardBriefData)(<data>5__2)).CustomName = (string)(text);
								if ((UnityEngine.Object)(matchRecordDetailContent.OwnerGameObject) != (UnityEngine.Object)(null))
								{
									num2 = 11;
									continue;
								}
								goto IL_00cd;
							}
							IL_00cd:
							num2 = 5;
							continue;
							IL_01bb:
							num2 = 3;
							continue;
						}
						obj = text2;
						textMeshProUGUI = textMeshProUGUI2;
						num2 = 4;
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
					<data>5__2 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<data>5__2 = null;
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
		private struct <UpdateMemoryCard>d__24 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public MatchRecordDetailContent <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				MatchRecordDetailContent matchRecordDetailContent = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 1 : 0);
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
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							eTTask = ((ETTask)(((MemoryCardComponent)(((Entity)(YIUIComponent.ClientScene)).MemoryCardComp())).SetMemoryCardImageForCycleScript((RawImage)(((MatchRecordDetailContentBase)(matchRecordDetailContent)).u_ComImg_PictureRawImage), (MemoryCardBriefData)(matchRecordDetailContent._cardData), (RectTransform)(((MatchRecordDetailContentBase)(matchRecordDetailContent)).u_ComMask_PicRectTransform), (Func<bool>)(null)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_0050;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0050:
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

		public System.Action OnCloseRequested;

		public Action<MemoryCardBriefData> OnExpandScreenRequested;

		private MemoryCardBriefData _cardData;

		private List<MemoryCardStatusData> _memoryCardStatusDatas = new List<MemoryCardStatusData>();

		private PooledUIElementCollection<TeamIconItem> _iconItems;

		private YIUILoopScroll<(int type, int value), BonusItem> loopScroll;

		private List<(int type, int value)> _bonusDatas = new List<(int, int)>();

		private const int NameMaxLength = 15;

		private string DisplayName = "";

		protected override void Initialize()
		{
			loopScroll = new YIUILoopScroll<(int, int), BonusItem>(((MatchRecordDetailContentBase)(this)).u_ComLoopVerticalScrollRect, ItemRenderer);
			_iconItems = ((YIUIAsyncObjectPoolManager)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).AsyncPoolMgr)).CreateCollection<TeamIconItem>((UIBase)(this));
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_MatchRecordFixDurablity>)(new Action<Evt_MatchRecordFixDurablity>(UpdateMatchRecordDurablity)), (((byte)(0))) != 0);
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_MatchRecordRecycle>)(new Action<Evt_MatchRecordRecycle>(UpdateRecycleMatchRecord)), (((byte)(0))) != 0);
		}

		protected override void OnEnable()
		{
						goto __obf_state_1290_default;
			__obf_state_1290_default:
				if (_iconItems == null)
				{
					return;
				}
				goto __obf_state_1290_3;
			__obf_state_1290_0:
				if (_memoryCardStatusDatas.Count == 0)
				{
					return;
				}
				goto __obf_state_1290_4;
			__obf_state_1290_2:
				if (_cardData != null)
				{
					goto __obf_state_1290_0;
				}
				return;
			__obf_state_1290_3:
				if (((PooledUIElementCollection<TeamIconItem>)(_iconItems)).Count > ExprUtility.Multiply((-1691519837), (0)))
				{
					return;
				}
				goto __obf_state_1290_2;
			__obf_state_1290_4:
				((ETTask)(((MatchRecordDetailContent)(this)).MatchStatusIconsAsync())).Coroutine();
				return;


		}

		protected override void OnDisable()
		{
			int num = 2;
			PooledUIElementCollection<TeamIconItem> pooledUIElementCollection = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return;
				case 1:
					((PooledUIElementCollection<TeamIconItem>)(pooledUIElementCollection)).Clear();
					return;
				}
				PooledUIElementCollection<TeamIconItem> iconItems = _iconItems;
				if (iconItems == null)
				{
					pooledUIElementCollection = iconItems;
					num = 0;
				}
				else
				{
					pooledUIElementCollection = iconItems;
					num = 1;
				}
			}
		}

		protected override void OnDestroy()
		{
			int num = 2;
			PooledUIElementCollection<TeamIconItem> pooledUIElementCollection = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					((PooledUIElementCollection<TeamIconItem>)(pooledUIElementCollection)).Dispose();
					goto case 1;
				case 1:
					num = 3;
					continue;
				case 3:
					_iconItems = null;
					return;
				}
				((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_MatchRecordFixDurablity>)(new Action<Evt_MatchRecordFixDurablity>(UpdateMatchRecordDurablity)));
				((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_MatchRecordRecycle>)(new Action<Evt_MatchRecordRecycle>(UpdateRecycleMatchRecord)));
				OnCloseRequested = null;
				OnExpandScreenRequested = null;
				_memoryCardStatusDatas.Clear();
				PooledUIElementCollection<TeamIconItem> iconItems = _iconItems;
				if (iconItems == null)
				{
					pooledUIElementCollection = iconItems;
					num = 1;
				}
				else
				{
					pooledUIElementCollection = iconItems;
					num = 0;
				}
			}
		}

		protected override void OnEventClickCloseAction()
		{
			int num = 1;
			System.Action action = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return;
				case 2:
					action();
					return;
				}
				System.Action onCloseRequested = OnCloseRequested;
				if (onCloseRequested == null)
				{
					action = onCloseRequested;
					num = 0;
				}
				else
				{
					action = onCloseRequested;
					num = 2;
				}
			}
		}

		protected override void OnEventClickExpandScreenAction()
		{
			int num = 0;
			Action<MemoryCardBriefData> action = default;
			while (true)
			{
				switch (num)
				{
				case 2:
				{
					Action<MemoryCardBriefData> onExpandScreenRequested = OnExpandScreenRequested;
					if (onExpandScreenRequested == null)
					{
						action = onExpandScreenRequested;
						num = 1;
					}
					else
					{
						action = onExpandScreenRequested;
						num = 3;
					}
					break;
				}
				default:
					if (_cardData != null)
					{
						num = 2;
						break;
					}
					return;
				case 1:
					return;
				case 3:
					action(_cardData);
					return;
				}
			}
		}

		protected override void OnEventClickCollectAction()
		{
			((ETTask)(((MatchRecordDetailContent)(this)).SendCardIsCollect())).Coroutine();
		}

		protected override void OnEventClickModifyNameAction()
		{
			((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<SmallPopupPanel, SmallPopupParam>((SmallPopupParam)(new SmallPopupParam
			{
				Mode = (ESmallPopupMode)(1),
				Background = (ESmallPopupBackground)ExprUtility.Xor((-2097817526), (-2097817525)),
				Title = "修改参赛记录标题",
				MaxLength = (0x7FE0CA88 ^ 2145438343),
				InitialText = DisplayName,
				OnInputConfirm = (string text) =>
				{
					((MatchRecordDetailContent)(this)).OnNameConfirm((string)(text));
				}
			}), (EWindowOpenOption)(ExprUtility.Multiply((-1691519837), (0)))))).Coroutine();
		}

		protected override void OnEventClickFixAction()
		{
			((ETTask)(((MatchRecordDetailContent)(this)).OpenFixPanel())).Coroutine();
		}

		protected override void OnEventClickRecycleAction()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<MatchRecordRecyclePanel, MemoryCardBriefData>((MemoryCardBriefData)(_cardData), (EWindowOpenOption)(0)))).Coroutine();
					return;
				}
				if (_cardData != null)
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		public void SetData(MemoryCardBriefData data)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					_cardData = data;
					if (data == null)
					{
						return;
					}
					break;
				case 0:
					((MatchRecordDetailContent)(this)).InitCardDetailsInfo();
					return;
				}
				num = 0;
			}
		}

		public void ClearData()
		{
			int num = 1;
			PooledUIElementCollection<TeamIconItem> pooledUIElementCollection = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return;
				case 2:
					((PooledUIElementCollection<TeamIconItem>)(pooledUIElementCollection)).Clear();
					return;
				}
				_cardData = null;
				_memoryCardStatusDatas.Clear();
				PooledUIElementCollection<TeamIconItem> iconItems = _iconItems;
				if (iconItems == null)
				{
					pooledUIElementCollection = iconItems;
					num = 0;
				}
				else
				{
					pooledUIElementCollection = iconItems;
					num = 2;
				}
			}
		}

		public void SetManageNodesVisible(bool visible)
		{
			((GameObject)(((UnityEngine.Component)(((MatchRecordDetailContentBase)(this)).u_ComBtn_RecycleRectTransform)).gameObject)).SetActive(((visible ? ((byte)1) : ((byte)0))) != 0);
			((GameObject)(((UnityEngine.Component)(((MatchRecordDetailContentBase)(this)).u_ComBtn_FixRectTransform)).gameObject)).SetActive(((visible ? ((byte)1) : ((byte)0))) != 0);
			((GameObject)(((UnityEngine.Component)(((MatchRecordDetailContentBase)(this)).u_ComNode_CollectRectTransform)).gameObject)).SetActive(((visible ? ((byte)1) : ((byte)0))) != 0);
			((GameObject)(((UnityEngine.Component)(((MatchRecordDetailContentBase)(this)).u_ComBtn_ModifyRectTransform)).gameObject)).SetActive(((visible ? ((byte)1) : ((byte)0))) != 0);
			((GameObject)(((UnityEngine.Component)(((MatchRecordDetailContentBase)(this)).u_ComNode_StaminaRectTransform)).gameObject)).SetActive(((visible ? ((byte)1) : ((byte)0))) != 0);
		}

		private void InitCardDetailsInfo()
		{
			int num = 14;
			UIAnimationAdapter uIAnimationAdapter8 = default;
			object obj3 = default;
			TextMeshProUGUI textMeshProUGUI2 = default;
			string text = default;
			UIAnimationAdapter uIAnimationAdapter2 = default;
			UIAnimationAdapter uIAnimationAdapter5 = default;
			bool flag = default;
			UIAnimationAdapter uIAnimationAdapter3 = default;
			object obj = default;
			TextMeshProUGUI textMeshProUGUI4 = default;
			object obj2 = default;
			object displayName = default;
			while (true)
			{
				string text3;
				TextMeshProUGUI textMeshProUGUI3;
				string text4;
				UIAnimationAdapter uIAnimationAdapter;
				string text2;
				UIAnimationAdapter uIAnimationAdapter6;
				string text5;
				switch (num)
				{
				case 0:
				{
					((ETTask)(((UIAnimationAdapter)(uIAnimationAdapter8)).Play((string)(obj3), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (ExprUtility.Multiply((-1691519837), (0))), (((byte)(0))) != 0, (ExprUtility.Multiply((-1691519837), (0))), (ETCancellationToken)(null), (1913848805), (((byte)(0))) != 0))).Coroutine();
					((TMP_Text)(((MatchRecordDetailContentBase)(this)).u_ComTxt_NumTextMeshProUGUI_1)).text = (string)(ZString.Format((string)("印象：{0}/{1}"), (((MemoryCardBriefData)(_cardData)).Durability), (((MemoryCardBriefData)(_cardData)).MaxDurability)));
					string text6 = TimeZoneInfo.ConvertTimeFromUtc(DateTimeOffset.FromUnixTimeSeconds(((MemoryCardBriefData)(_cardData)).Timestamp).UtcDateTime, TimeZoneInfo.Local).ToString("yyyy-MM-dd  HH:mm");
					((TMP_Text)(((MatchRecordDetailContentBase)(this)).u_ComTxt_TiemTextMeshProUGUI)).text = (string)(ZString.Format((string)("{0}"), (string)(text6)));
					((TMP_Text)(((MatchRecordDetailContentBase)(this)).u_ComTxt_PlaceInfoTextMeshProUGUI)).text = (string)(CultivationViewUtil.GetScriptName((((MemoryCardBriefData)(_cardData)).ScriptID)));
					num = ((!string.IsNullOrEmpty(((MemoryCardBriefData)(_cardData)).CustomName)) ? 3 : 10);
					break;
				}
				case 3:
					text3 = ((MemoryCardBriefData)(_cardData)).CustomName;
					goto IL_04a4;
				case 12:
					textMeshProUGUI3 = textMeshProUGUI2;
					text4 = text;
					goto IL_04ce;
				case 4:
					uIAnimationAdapter = uIAnimationAdapter2;
					text2 = "Collect_Switch";
					goto IL_0468;
				case 8:
					_memoryCardStatusDatas.AddRange(((MemoryCardBriefData)(_cardData)).Statuses);
					goto IL_01db;
				case 11:
					uIAnimationAdapter6 = uIAnimationAdapter5;
					text5 = "UI_FindDetailsView_Collect_Switch";
					goto IL_0494;
				case 13:
					uIAnimationAdapter = uIAnimationAdapter2;
					text2 = "NoCollect_Switch";
					goto IL_0468;
				default:
				{
					((Item_CultivationScore)(((MatchRecordDetailContentBase)(this)).u_UIItem_CultivationScore)).SetItemData((((MemoryCardBriefData)(_cardData)).Rating.Score), (string)(Lang.GetText((((MemoryCardBriefData)(_cardData)).Rating.NameTextID), (((byte)(0))) != 0)), (((MemoryCardBriefData)(_cardData)).Rating.Level), (((MemoryCardBriefData)(_cardData)).ScriptID));
					flag = ((MemoryCardBriefData)(_cardData)).IsFavorited == ExprUtility.Xor((-2097817526), (-2097817525));
					UIAnimationAdapter uIAnimationAdapter7 = ((MatchRecordDetailContentBase)(this)).u_ComFindDetailsViewUIAnimationAdapter;
					if (!flag)
					{
						uIAnimationAdapter2 = uIAnimationAdapter7;
						num = 4;
					}
					else
					{
						uIAnimationAdapter2 = uIAnimationAdapter7;
						num = 13;
					}
					break;
				}
				case 7:
					uIAnimationAdapter6 = uIAnimationAdapter5;
					text5 = "UI_FindDetailsView_NoCollect_Switch";
					goto IL_0494;
				case 2:
				{
					((UIAnimationAdapter)(uIAnimationAdapter3)).SampleCustomAnimEvent((string)(obj), (1908845755));
					UIAnimationAdapter uIAnimationAdapter4 = ((MatchRecordDetailContentBase)(this)).u_ComFindDetailsViewUIAnimationAdapter;
					if (!flag)
					{
						uIAnimationAdapter5 = uIAnimationAdapter4;
						num = 11;
					}
					else
					{
						uIAnimationAdapter5 = uIAnimationAdapter4;
						num = 7;
					}
					break;
				}
				case 6:
					((TMP_Text)(textMeshProUGUI4)).text = (string)(obj2);
					((TMP_Text)(((MatchRecordDetailContentBase)(this)).u_ComTxt_NameTextMeshProUGUI)).text = (string)(CultivationViewUtil.GetMemoryCardLeaderName((MemoryCardBriefData)(_cardData)));
					((ETTask)(((MatchRecordDetailContent)(this)).UpdateMemoryCard())).Coroutine();
					_memoryCardStatusDatas.Clear();
					if (((MemoryCardBriefData)(_cardData)).Statuses != null)
					{
						num = 8;
						break;
					}
					goto IL_01db;
				case 1:
					textMeshProUGUI3 = textMeshProUGUI2;
					text4 = ZString.Format((string)("{0}{1}"), (string)(text.Substring(0, 14)), (string)("..."));
					goto IL_04ce;
				case 10:
					text3 = ZString.Format((string)("{0}-{1}"), (string)(CultivationViewUtil.GetScriptName((((MemoryCardBriefData)(_cardData)).ScriptID))), (string)(Lang.GetText((((MemoryCardBriefData)(_cardData)).ResultName), (((byte)(0))) != 0)));
					goto IL_04a4;
				case 9:
				{
					text = (DisplayName = (string)displayName);
					TextMeshProUGUI textMeshProUGUI = ((MatchRecordDetailContentBase)(this)).u_ComTxt_NumTextMeshProUGUI;
					if (text.Length <= 14)
					{
						textMeshProUGUI2 = textMeshProUGUI;
						num = 12;
					}
					else
					{
						textMeshProUGUI2 = textMeshProUGUI;
						num = 1;
					}
					break;
				}
				case 5:
					{
						((ETTask)(((MatchRecordDetailContent)(this)).MatchStatusIconsAsync())).Coroutine();
						List<MemoryCardBriefData> list = new List<MemoryCardBriefData>();
						list.Add(_cardData);
						_bonusDatas = CultivationViewUtil.GetMemoryCardSumValues((IEnumerable<MemoryCardBriefData>)(list));
						((YIUILoopScroll<(int, int), BonusItem>)(loopScroll)).SetDataRefresh((IList<(int, int)>)(_bonusDatas));
						((ETTask)(((MatchRecordDetailContent)(this)).RefreshBonusNextFrame())).Coroutine();
						((MatchRecordDetailContent)(this)).SetShowConfirmState();
						return;
					}
					IL_0468:
					obj = text2;
					uIAnimationAdapter3 = uIAnimationAdapter;
					num = 2;
					break;
					IL_04ce:
					obj2 = text4;
					textMeshProUGUI4 = textMeshProUGUI3;
					num = 6;
					break;
					IL_04a4:
					displayName = text3;
					num = 9;
					break;
					IL_0494:
					obj3 = text5;
					uIAnimationAdapter8 = uIAnimationAdapter6;
					num = 0;
					break;
					IL_01db:
					num = 5;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<RefreshBonusNextFrame>d__23))]
		private unsafe ETTask RefreshBonusNextFrame()
		{
			<RefreshBonusNextFrame>d__23 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<UpdateMemoryCard>d__24))]
		private unsafe ETTask UpdateMemoryCard()
		{
			<UpdateMemoryCard>d__24 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void SetShowConfirmState()
		{
			int num = 1;
			MatchRecordDetailContent matchRecordDetailContent3 = default;
			MatchRecordDetailContent matchRecordDetailContent = default;
			int num2 = default;
			while (true)
			{
				MatchRecordDetailContent matchRecordDetailContent4;
				int num3;
				MatchRecordDetailContent matchRecordDetailContent2;
				switch (num)
				{
				case 2:
					matchRecordDetailContent4 = matchRecordDetailContent3;
					num3 = 2;
					goto IL_00a3;
				default:
					matchRecordDetailContent2 = this;
					if (_memoryCardStatusDatas.Count <= 0)
					{
						matchRecordDetailContent3 = matchRecordDetailContent2;
						num = 0;
						break;
					}
					goto IL_008b;
				case 3:
					matchRecordDetailContent4 = matchRecordDetailContent3;
					num3 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_00a3;
				case 0:
					matchRecordDetailContent2 = matchRecordDetailContent3;
					if (_bonusDatas.Count > 0)
					{
						goto IL_008b;
					}
					matchRecordDetailContent3 = matchRecordDetailContent2;
					num = 2;
					break;
				case 4:
					{
						((MatchRecordDetailContentBase)(matchRecordDetailContent)).ApplyStateShowConfirm((MatchRecordDetailContentBase.EShowConfirm)(num2));
						return;
					}
					IL_00a3:
					num2 = num3;
					matchRecordDetailContent = matchRecordDetailContent4;
					num = 4;
					break;
					IL_008b:
					matchRecordDetailContent3 = matchRecordDetailContent2;
					num = 3;
					break;
				}
			}
		}

		private void ItemRenderer(int index, (int type, int value) pair, BonusItem item, bool select)
		{
			int item2 = pair.type;
			int item3 = pair.value;
			string text = CultivationViewUtil.GetMemoryCardEffectName((Cfg.Memorycard.StateEffectType)(item2));
			string text2 = CultivationViewUtil.GetMemoryCardEffectSignedValue((Cfg.Memorycard.StateEffectType)(item2), (item3), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
			((BonusItem)(item)).UpdateData((string)(text), (string)(text2));
		}

		[AsyncStateMachine(typeof(<MatchStatusIconsAsync>d__27))]
		private unsafe ETTask MatchStatusIconsAsync()
		{
			<MatchStatusIconsAsync>d__27 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<SendCardIsCollect>d__28))]
		private unsafe ETTask SendCardIsCollect()
		{
			<SendCardIsCollect>d__28 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OpenFixPanel>d__29))]
		private unsafe ETTask OpenFixPanel()
		{
			<OpenFixPanel>d__29 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void UpdateMatchRecordDurablity(Evt_MatchRecordFixDurablity evt)
		{
						goto __obf_state_1291_default;
			__obf_state_1291_default:
				if (_cardData != null)
				{
					goto __obf_state_1291_1;
				}
				return;
			__obf_state_1291_1:
				if (((MemoryCardBriefData)(_cardData)).CardID == evt.CardId)
				{
					goto __obf_state_1291_2;
				}
				return;
			__obf_state_1291_2:
				((MemoryCardBriefData)(_cardData)).Durability = (evt.Durablity);
				((TMP_Text)(((MatchRecordDetailContentBase)(this)).u_ComTxt_NumTextMeshProUGUI_1)).text = (string)(ZString.Format((string)("耐久：{0}/{1}"), (((MemoryCardBriefData)(_cardData)).Durability), (((MemoryCardBriefData)(_cardData)).MaxDurability)));
				return;


		}

		private void UpdateRecycleMatchRecord(Evt_MatchRecordRecycle evt)
		{
			int num = 4;
			System.Action action = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					action();
					return;
				case 1:
				{
					System.Action onCloseRequested = OnCloseRequested;
					if (onCloseRequested == null)
					{
						action = onCloseRequested;
						num = 3;
					}
					else
					{
						action = onCloseRequested;
						num = 2;
					}
					break;
				}
				case 3:
					return;
				case 0:
					if (evt.CardId == ((MemoryCardBriefData)(_cardData)).CardID)
					{
						num = 1;
						break;
					}
					return;
				default:
					if (_cardData != null)
					{
						num = 0;
						break;
					}
					return;
				}
			}
		}

		private void OnNameConfirm(string text)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					((ETTask)(((MatchRecordDetailContent)(this)).SendRename((string)(text)))).Coroutine();
					return;
				}
				if (!string.IsNullOrEmpty(text))
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		[AsyncStateMachine(typeof(<SendRename>d__33))]
		private unsafe ETTask SendRename(string text)
		{
			<SendRename>d__33 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.text = text;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
