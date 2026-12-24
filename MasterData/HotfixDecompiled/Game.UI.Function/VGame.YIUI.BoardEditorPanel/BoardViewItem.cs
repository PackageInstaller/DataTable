namespace VGame.YIUI.BoardEditorPanel
{
	public sealed class BoardViewItem : BoardViewItemBase
	{
		public class OnBoardBuildEvent : UnityEngine.Events.UnityEvent
		{
		}

		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<TextParagraph, string> <>9__52_6;

			public static Action<TextParagraph, Item_Info_Content, int> <>9__52_1;

			public static Func<ChessStarTrace, (ChessStarTrace Trace, cfg.Board.CChess Config)> <>9__52_2;

			public static Func<(ChessStarTrace Trace, cfg.Board.CChess Config), cfg.Board.ERarityType> <>9__52_3;

			public static Func<(ChessStarTrace Trace, cfg.Board.CChess Config), Vector2_Int> <>9__52_4;

			public static Func<BattleCharacterConf, string> <>9__52_5;

			public static Func<StarSourceContribution, int> <>9__52_7;

			internal string <RenderStarTips>b__52_6(TextParagraph paragraph)
			{
				return paragraph.Content;
			}

			internal void <RenderStarTips>b__52_1(TextParagraph paragraph, Item_Info_Content item, int _)
			{
				((GameObject)(((UnityEngine.Component)(((Item_Info_ContentBase)(item)).u_ComTxt_ContentTextMeshProUGUI)).gameObject)).SetActive(((((string.IsNullOrEmpty(paragraph.Content) ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0);
				((Item_Info_Content)(item)).SetData((string)(paragraph.Title), (string)(paragraph.Content), (ETextStyle)(2), (new Color(1908845755, 1908845755, 1908845755, 1852678144)));
			}

			internal (ChessStarTrace Trace, cfg.Board.CChess Config) <RenderStarTips>b__52_2(ChessStarTrace card)
			{
				return (Trace: card, Config: ((cfg.Board.TbChess)(((Tables)(CfgManager.tables)).TbChess)).Get((card.ChessID)));
			}

			internal cfg.Board.ERarityType <RenderStarTips>b__52_3((ChessStarTrace Trace, cfg.Board.CChess Config) card)
			{
				return ((cfg.Board.CChess)(card.Config)).Rarity;
			}

			internal Vector2_Int <RenderStarTips>b__52_4((ChessStarTrace Trace, cfg.Board.CChess Config) card)
			{
				return card.Trace.Position;
			}

			internal string <RenderStarTips>b__52_5(BattleCharacterConf character)
			{
				return ((cfg.ip_character.CIPCharacter)(((CCharacter)(((TbCharacter)(((Tables)(CfgManager.tables)).TbCharacter)).GetCharacterById((((BattleCharacterConf)(character)).ID)))).IpId_Ref)).Name;
			}

			internal int <RenderStarTips>b__52_7(StarSourceContribution source)
			{
				int num = 2;
				while (true)
				{
					switch (num)
					{
					case 1:
						return 1;
					case 0:
						return 0;
					}
					num = ((source.Kind == StarSourceKind.Card) ? 0 : 1);
				}
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass86_0
		{
			public BoardViewItem <>4__this;

			public Vector2_Int pos;

			internal void <StartReqUnlockCell>b__0(CommonPopupCallbackData callbackData)
			{
				((BoardViewItem)(<>4__this)).UnLockCallBack((CommonPopupCallbackData)(callbackData), (pos));
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <ASyncCloseStarTips>d__60 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public BoardViewItem <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				BoardViewItem boardViewItem = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 6 : 0);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							eTTask = ((ETTask)(((Animator)(((BoardViewItemBase)(boardViewItem)).u_ComTips_HlepDetailAnimator)).PlayAndWaitAnimationEnd((Animator.StringToHash((string)("UI_BoardViewItem_Tips_Hide"))), (1913848805), (1908845755), (0)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 5;
								continue;
							}
							goto IL_00f8;
						case 1:
							if ((UnityEngine.Object)(((Transform)(((BoardViewItemBase)(boardViewItem)).u_ComTips_HlepDetailRectTransform)).parent) != (UnityEngine.Object)(((UnityEngine.Component)(boardViewItem.tipsRootBtn)).transform))
							{
								break;
							}
							num2 = 3;
							continue;
						case 4:
							((ETTask)(eTTask)).GetResult();
							if (boardViewItem.bShowStarTips)
							{
								break;
							}
							num2 = 2;
							continue;
						case 2:
							if ((UnityEngine.Object)(boardViewItem.tipsRootBtn) == (UnityEngine.Object)(null))
							{
								break;
							}
							num2 = 1;
							continue;
						case 5:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 6:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00f8;
						case 3:
							{
								((BoardViewItem)(boardViewItem)).ResetStarTips();
								break;
							}
							IL_00f8:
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
		private struct <ASyncOnCloseUnlockTips>d__65 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public BoardViewItem <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				BoardViewItem boardViewItem = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 1 : 3);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 4:
							((ETTask)(eTTask)).GetResult();
							if (boardViewItem.bShowUnlockTips)
							{
								break;
							}
							num2 = 0;
							continue;
						case 2:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							eTTask = ((ETTask)(((Animator)(((BoardViewItemBase)(boardViewItem)).u_ComCoreUnlockRootAnimator)).PlayAndWaitAnimationEnd((Animator.StringToHash((string)("UI_BoardViewItem_CoreUnlockRoot_Hide"))), (1913848805), (1908845755), (ExprUtility.Multiply((-1691519837), (0)))))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_012b;
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_012b;
						case 0:
							{
								((Transform)(((GameObject)(((UnityEngine.Component)(((BoardViewItemBase)(boardViewItem)).u_ComCoreUnlockRootRectTransform)).gameObject)).transform)).SetParent((Transform)(((Transform)(((UnityEngine.Component)(((BoardViewItemBase)(boardViewItem)).u_ComBtn_UnlockTipsYIUIButton)).transform)).parent));
								((GameObject)(((UnityEngine.Component)(((BoardViewItemBase)(boardViewItem)).u_ComCoreUnlockRootRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
								((GameObject)(((UnityEngine.Component)(boardViewItem.tipsRootBtn)).gameObject)).SetActive((((byte)(0))) != 0);
								((UnityEventBase)(((Button)(boardViewItem.tipsRootBtn)).onClick)).RemoveAllListeners();
								((Behaviour)(boardViewItem.tipsStyleMask)).enabled = (((byte)(1))) != 0;
								break;
							}
							IL_012b:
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
		private struct <BuildTask>d__75 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public BoardViewItem <>4__this;

			public bool bShowChangeAnime;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				BoardViewItem boardViewItem = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 7 : 4);
					int totalStar = default;
					ETTask<bool> eTTask = default;
					int num8 = default;
					int current = default;
					int num10 = default;
					Image[] array4 = default;
					int num9 = default;
					while (true)
					{
						switch (num2)
						{
						case 11:
							totalStar = boardViewItem.curBattleConf.TotalStar;
							num2 = (bShowChangeAnime ? 0 : 3);
							continue;
						case 6:
							((ETTask)(((Animator)(((BoardViewItemBase)(boardViewItem)).u_ComBg_CoreAnimator)).PlayAndWaitAnimationEnd((Animator.StringToHash((string)("UI_BoardViewItem_Down"))), (1913848805), (1908845755), (0)))).Coroutine();
							((BoardViewItem)(boardViewItem)).DelaySetStarNum();
							goto IL_02e8;
						case 2:
							((ETTask)(((Animator)(((BoardViewItemBase)(boardViewItem)).u_ComBg_CoreAnimator)).PlayAndWaitAnimationEnd((Animator.StringToHash((string)("UI_BoardViewItem_Up"))), (1913848805), (1908845755), (0)))).Coroutine();
							((BoardViewItem)(boardViewItem)).DelaySetStarNum();
							goto IL_02e8;
						case 0:
							num2 = ((boardViewItem.oldStar >= totalStar) ? 5 : 2);
							continue;
						case 5:
							if (boardViewItem.oldStar > totalStar)
							{
								num2 = 6;
								continue;
							}
							goto IL_02e8;
						default:
							if (boardViewItem.bInOpen)
							{
								num2 = 9;
								continue;
							}
							goto IL_017f;
						case 1:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 3:
							((TMP_Text)(((BoardViewItemBase)(boardViewItem)).u_ComTxt_StarNumTextMeshProUGUI)).SetText((totalStar));
							goto IL_02e8;
						case 8:
							((ETTask<bool>)(eTTask)).GetResult();
							goto IL_017f;
						case 9:
						{
							cfg.Board.CBoard cBoard2 = ((cfg.Board.TbBoard)(((Tables)(CfgManager.tables)).TbBoard)).GetOrDefault((boardViewItem.curBattleConf.boardID));
							List<int> list2 = ((cfg.Board.CBoardUnlock)(((cfg.Board.TbBoardUnlock)(((Tables)(CfgManager.tables)).TbBoardUnlock)).GetOrDefault((((cfg.Board.CBoard)(cBoard2)).UnlockID)))).NeedPerception;
							((BoardViewItem)(boardViewItem)).RefreshCellUnlockAvailability((List<int>)(list2), (boardViewItem.curBattleConf.TotalPerception));
							LogicTimerComponent logicTimerComponent = ET.Singleton<LogicTimerComponent>.Instance;
							TraceRt.ViewEnter((14229036));
							ETTask<bool> eTTask2 = ((LogicTimerComponent)(logicTimerComponent)).WaitFrameAsync((ETCancellationToken)(null));
							TraceRt.ViewExit();
							eTTask = ((ETTask<bool>)(eTTask2)).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_0323;
						}
						case 4:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0323;
						case 10:
							{
								boardViewItem.oldStar = totalStar;
								int num3 = ((BoardData)(boardViewItem.curBoardData)).GetFreeCellCnt();
								int num4 = ((BoardData)(boardViewItem.curBoardData)).GetCellCnt();
								int totalPerception = boardViewItem.curBattleConf.TotalPerception;
								cfg.Board.CBoard cBoard = ((cfg.Board.TbBoard)(((Tables)(CfgManager.tables)).TbBoard)).GetOrDefault((boardViewItem.curBattleConf.boardID));
								List<int> list = ((cfg.Board.CBoardUnlock)(((cfg.Board.TbBoardUnlock)(((Tables)(CfgManager.tables)).TbBoardUnlock)).GetOrDefault((((cfg.Board.CBoard)(cBoard)).UnlockID)))).NeedPerception;
								((BoardViewItem)(boardViewItem)).RefreshCellUnlockAvailability((List<int>)(list), (totalPerception));
								int num5 = num3 + boardViewItem.curBoardData.ReleaseList.Count;
								((TMP_Text)(((BoardViewItemBase)(boardViewItem)).u_ComCellUnlockInfoTextMeshProUGUI)).SetText((string)(ZString.Format((string)("{0}/{1}"), (num3 + boardViewItem.curBoardData.ReleaseList.Count), (num4))), (((byte)(1))) != 0);
								((TMP_Text)(((BoardViewItemBase)(boardViewItem)).u_ComTotalUnlockValueTextMeshProUGUI)).SetText((totalPerception));
								RectTransform[] array = new RectTransform[3];
								array[0] = ((BoardViewItemBase)(boardViewItem)).u_ComNextUnlockInfo1RectTransform;
								array[1] = ((BoardViewItemBase)(boardViewItem)).u_ComNextUnlockInfo2RectTransform;
								array[2] = ((BoardViewItemBase)(boardViewItem)).u_ComNextUnlockInfo3RectTransform;
								RectTransform[] array2 = array;
								int num6 = 0;
								int num7 = 1;
								List<int>.Enumerator enumerator = list.GetEnumerator();
								try
								{
									while (true)
									{
										IL_0523:
										num2 = 1;
										while (true)
										{
											switch (num2)
											{
											case 3:
												if (num8 > num5)
												{
													num2 = 5;
													continue;
												}
												goto IL_054d;
											case 4:
												break;
											case 0:
												if (num6 < array2.Length)
												{
													num2 = 4;
													continue;
												}
												goto end_IL_04d6;
											case 1:
												if (enumerator.MoveNext())
												{
													num2 = 2;
													continue;
												}
												goto end_IL_04d6;
											default:
												current = enumerator.Current;
												num8 = num7 + num3;
												if (num8 <= num4)
												{
													num2 = 3;
													continue;
												}
												goto end_IL_04d6;
											case 5:
												{
													RectTransform obj = array2[num6];
													((GameObject)(((UnityEngine.Component)(obj)).gameObject)).SetActive((((byte)(1))) != 0);
													((TMP_Text)(((UnityEngine.Component)(((Transform)(obj)).Find((string)("txt_MaxGrid")))).GetComponent<TextMeshProUGUI>())).SetText((string)(num8.ToString()), (((byte)(1))) != 0);
													((TMP_Text)(((UnityEngine.Component)(((Transform)(obj)).Find((string)("txt_TeamPerception")))).GetComponent<TextMeshProUGUI>())).SetText((current));
													num6 += 1;
													goto IL_054d;
												}
												IL_054d:
												num2 = 0;
												continue;
											}
											num7 = ExprUtility.Add((num7), (1));
											goto IL_0523;
											continue;
											end_IL_04d6:
											break;
										}
										break;
									}
								}
								finally
								{
									num2 = 1;
									while (true)
									{
										switch (num2)
										{
										case 0:
											((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
											break;
										default:
											if (num < ExprUtility.Multiply((-1691519837), (0)))
											{
												num2 = 0;
												continue;
											}
											break;
										}
										break;
									}
								}
								num2 = 4;
								while (true)
								{
									switch (num2)
									{
									case 15:
										num10 += ExprUtility.Xor((-2097817526), (-2097817525));
										goto IL_099a;
									case 8:
										((GameObject)(((UnityEngine.Component)(((BoardViewItemBase)(boardViewItem)).u_ComList_BoxNumRectTransform)).gameObject)).SetActive((((num6 > 0) ? ((byte)1) : ((byte)0))) != 0);
										if (boardViewItem.featureView != null)
										{
											num2 = 9;
											continue;
										}
										goto IL_0874;
									case 10:
										num2 = ((num10 >= array4.Length) ? 6 : 5);
										continue;
									case 11:
										((MaskableGraphic)(array4[num10])).SetAlpha((-1116974225));
										goto IL_0868;
									case 14:
									{
										Image[] array3 = new Image[3];
										array3[ExprUtility.Multiply((-1691519837), (0))] = ((BoardViewItemBase)(boardViewItem)).u_ComImg_Member_1Image;
										array3[ExprUtility.Xor((-2097817526), (-2097817525))] = ((BoardViewItemBase)(boardViewItem)).u_ComImg_Member_2Image;
										array3[2] = ((BoardViewItemBase)(boardViewItem)).u_ComImg_Member_3Image;
										array4 = array3;
										num10 = 0;
										goto IL_099a;
									}
									case 13:
										((MaskableGraphic)(array4[num10])).SetAlpha((1908845755));
										goto IL_0868;
									case 3:
										((FeatureList)(boardViewItem.featureView)).UpdateData();
										goto IL_0874;
									case 9:
										num2 = ((!bShowChangeAnime) ? 0 : 3);
										continue;
									case 0:
										((FeatureList)(boardViewItem.featureView)).FreshList((((byte)(0))) != 0);
										goto IL_0874;
									case 1:
										((GameObject)(((UnityEngine.Component)(array4[num10])).gameObject)).SetActive((((byte)(0))) != 0);
										goto IL_0868;
									case 5:
										num2 = ((num10 < ((cfg.Board.CBoard)(cBoard)).MaxMember) ? 12 : 1);
										continue;
									case 12:
										((GameObject)(((UnityEngine.Component)(array4[num10])).gameObject)).SetActive((((byte)(1))) != 0);
										num2 = ((num10 >= boardViewItem.curBattleConf.CharacterConfs.Count) ? 11 : 13);
										continue;
									case 2:
										num2 = ((num9 >= array2.Length) ? 8 : 7);
										continue;
									case 7:
										((GameObject)(((UnityEngine.Component)(array2[num9])).gameObject)).SetActive((((byte)(0))) != 0);
										num9 = ExprUtility.Add((num9), (ExprUtility.Xor((-2097817526), (-2097817525))));
										goto IL_076a;
									default:
										num9 = num6;
										goto IL_076a;
									case 6:
										{
											((UnityEngine.Events.UnityEvent)(boardViewItem.m_OnBoardBuild)).Invoke();
											break;
										}
										IL_076a:
										num2 = 2;
										continue;
										IL_0868:
										num2 = 15;
										continue;
										IL_0874:
										num2 = 14;
										continue;
										IL_099a:
										num2 = 10;
										continue;
									}
									break;
								}
								break;
							}
							IL_02e8:
							num2 = 10;
							continue;
							IL_0323:
							num2 = 8;
							continue;
							IL_017f:
							num2 = 11;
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
		private struct <CloseAnime>d__35 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public BoardViewItem <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				BoardViewItem boardViewItem = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 2 : 0);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 3:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00c2;
						default:
							((Behaviour)(((BoardViewItemBase)(boardViewItem)).u_ComBoardViewItemAnimator)).enabled = (((byte)(1))) != 0;
							eTTask = ((ETTask)(((Animator)(((BoardViewItemBase)(boardViewItem)).u_ComBoardViewItemAnimator)).PlayAndWaitAnimationEnd((Animator.StringToHash((string)("Hide"))), (1913848805), (1908845755), (ExprUtility.Multiply((-1691519837), (0)))))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_00c2;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								((Behaviour)(((BoardViewItemBase)(boardViewItem)).u_ComBoardViewItemAnimator)).enabled = (((byte)(0))) != 0;
								break;
							}
							IL_00c2:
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
		private struct <DelaySetStarNum>d__74 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public BoardViewItem <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				BoardViewItem boardViewItem = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 1 : 0);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitAsync((200), (ETCancellationToken)(null), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_00d5;
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00d5;
						case 3:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								((TMP_Text)(((BoardViewItemBase)(boardViewItem)).u_ComTxt_StarNumTextMeshProUGUI)).SetText((boardViewItem.curBattleConf.TotalStar));
								break;
							}
							IL_00d5:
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
		private struct <SetData>d__40 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public BoardViewItem <>4__this;

			public BoardData data;

			public VGame.Battle.Model.TeamExtraBuildData teamExtraData;

			public BattleBuildConf battleConf;

			public int _teamId;

			public EBoardEditeMode editeMode;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				BoardViewItem boardViewItem = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 0 : 5);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
						{
							boardViewItem.curBoardData = data;
							boardViewItem.extraData = teamExtraData;
							boardViewItem.curSaveData = data.parent;
							boardViewItem.curBattleConf = battleConf;
							boardViewItem.teamId = _teamId;
							boardViewItem.SaveData_BackUp = new TeamSaveData();
							TeamSaveData saveData_BackUp = boardViewItem.SaveData_BackUp;
							TeamSaveData curSaveData = boardViewItem.curSaveData;
							TraceRt.ViewEnter((102597929));
							((TeamSaveData)(saveData_BackUp)).CopyFrom((TeamSaveData)(curSaveData));
							TraceRt.ViewExit();
							if (boardViewItem.backUpView != null)
							{
								num2 = 1;
								continue;
							}
							goto IL_01a3;
						}
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							boardViewItem.backUpView.curBoard = ((BoardViewItemBase)(boardViewItem)).u_ComBoardSkillBoard;
							goto IL_01a3;
						case 2:
							if (boardViewItem.featureView != null)
							{
								num2 = 7;
								continue;
							}
							goto IL_00f7;
						case 5:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0060;
						case 7:
							((FeatureList)(boardViewItem.featureView)).InitData((BoardData)(data), (BattleBuildConf)(battleConf), (BoardViewItem)(boardViewItem));
							goto IL_00f7;
						case 6:
							((BoardViewItemBase)(boardViewItem)).u_ComBoardSkillBoard.curBattleConf = boardViewItem.curBattleConf;
							((BoardViewItemBase)(boardViewItem)).u_ComBoardSkillBoard.EditeMode = editeMode;
							((SkillBoard)(((BoardViewItemBase)(boardViewItem)).u_ComBoardSkillBoard)).UseMutedBuffIcon = (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0;
							eTTask = ((ETTask)(((SkillBoard)(((BoardViewItemBase)(boardViewItem)).u_ComBoardSkillBoard)).LoadData((BoardData)(boardViewItem.curBoardData), (VGame.Battle.Model.TeamExtraBuildData)(boardViewItem.extraData)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_0060;
						case 4:
							{
								((ETTask)(eTTask)).GetResult();
								((SkillBoard)(((BoardViewItemBase)(boardViewItem)).u_ComBoardSkillBoard)).SetEditeMode((EBoardEditeMode)((int)editeMode));
								cfg.Board.CBoard cBoard = ((cfg.Board.TbBoard)(((Tables)(CfgManager.tables)).TbBoard)).GetOrDefault((boardViewItem.curBoardData.BoardID));
								((TMP_Text)(((BoardViewItemBase)(boardViewItem)).u_ComTxt_BoardNameTextMeshProUGUI)).SetText((string)(((cfg.Board.CBoard)(cBoard)).BoardDisplayName), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
								((GameObject)(((UnityEngine.Component)(((BoardViewItemBase)(boardViewItem)).u_ComBtn_BoardSwitchYIUIButton)).gameObject)).SetActive(((((SkillBoard)(((BoardViewItemBase)(boardViewItem)).u_ComBoardSkillBoard)).bCanEdite ? ((byte)1) : ((byte)0))) != 0);
								((GameObject)(((UnityEngine.Component)(((BoardViewItemBase)(boardViewItem)).u_ComPnl_UnlockCellRootRectTransform)).gameObject)).SetActive(((((SkillBoard)(((BoardViewItemBase)(boardViewItem)).u_ComBoardSkillBoard)).bCanEdite ? ((byte)1) : ((byte)0))) != 0);
								break;
							}
							IL_0060:
							num2 = 4;
							continue;
							IL_01a3:
							num2 = 2;
							continue;
							IL_00f7:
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
		private struct <ShowAnime>d__34 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public BoardViewItem <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				BoardViewItem boardViewItem = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 0 : 1);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							((Behaviour)(((BoardViewItemBase)(boardViewItem)).u_ComBoardViewItemAnimator)).enabled = (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0;
							eTTask = ((ETTask)(((Animator)(((BoardViewItemBase)(boardViewItem)).u_ComBoardViewItemAnimator)).PlayAndWaitAnimationEnd((Animator.StringToHash((string)("Show"))), (1913848805), (1908845755), (0)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_010f;
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_010f;
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								((Behaviour)(((BoardViewItemBase)(boardViewItem)).u_ComBoardViewItemAnimator)).enabled = (((byte)(0))) != 0;
								break;
							}
							IL_010f:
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
		private struct <StartReqCleanCell>d__78 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public BoardViewItem <>4__this;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				BoardViewItem CS$<>8__locals1 = <>4__this;
				try
				{
					switch (0)
					{
					default:
					{
						string text = ZString.Concat((string)(Lang.GetText((300173), (((byte)(0))) != 0)));
						Action<CommonPopupCallbackData> action = (CommonPopupCallbackData callbackData) =>
						{
							((BoardViewItem)(CS$<>8__locals1)).CleanCallBack((CommonPopupCallbackData)(callbackData));
						};
						int num = 3;
						int num2 = 0;
						int num3 = 0;
						TraceRt.ViewEnter((137668932));
						UIHelper.ShowBattleMessagePopup((string)(text), (Action<CommonPopupCallbackData>)(action), (MessageBoxStyle)(num), (string)("提示"), (string)("确定"), (string)("取消"), (string)(""), (((byte)num2)) != 0, (null), (CommonPopupState)(num3));
						TraceRt.ViewExit();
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
		private struct <StartReqUnlockCell>d__86 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public BoardViewItem <>4__this;

			public Vector2_Int pos;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				BoardViewItem boardViewItem = <>4__this;
				try
				{
					int num = 5;
					<>c__DisplayClass86_0 obj = default;
					LocalStorageComponent localStorageComponent = default;
					int count2 = default;
					string text2 = default;
					int num2 = default;
					while (true)
					{
						bool flag;
						switch (num)
						{
						case 1:
							((BoardViewItem)(boardViewItem)).UnlockCell((obj.pos));
							break;
						case 3:
							flag = (byte)(0) != 0;
							localStorageComponent = ((Entity)(YIUIComponent.ClientScene)).LocalStorageComp();
							if (localStorageComponent != null)
							{
								num = 2;
								continue;
							}
							goto IL_0054;
						default:
							obj = new <>c__DisplayClass86_0();
							obj.<>4__this = <>4__this;
							obj.pos = pos;
							count2 = ((BoardViewItemBase)(boardViewItem)).u_ComBoardSkillBoard.ReleaseList.Count;
							if (!((BoardViewItemBase)(boardViewItem)).u_ComBoardSkillBoard.ReleaseList.Contains(obj.pos))
							{
								num = 7;
								continue;
							}
							break;
						case 2:
							flag = ((LocalStorageComponent)(localStorageComponent)).GetIntAccountPref((string)("SkipUnlockMsgBox"), (0)) > 0;
							goto IL_0054;
						case 0:
						{
							string text3 = ZString.Concat((string)(text2));
							int num6 = ExprUtility.Xor((-2097817526), (-2097817525));
							int num7 = 0;
							int num8 = 0;
							TraceRt.ViewEnter((467474169));
							UIHelper.ShowBattleMessagePopup((string)(text3), (Action<CommonPopupCallbackData>)(null), (MessageBoxStyle)(num6), (string)("提示"), (string)("确定"), (string)("取 消"), (string)(""), (((byte)num7)) != 0, (null), (CommonPopupState)(num8));
							TraceRt.ViewExit();
							break;
						}
						case 6:
						{
							int totalPerception = boardViewItem.curBattleConf.TotalPerception;
							text2 = ((BoardViewItem)(boardViewItem)).GetPopUpContent((num2), (totalPerception));
							num = ((num2 <= totalPerception) ? 3 : 0);
							continue;
						}
						case 4:
						{
							string text = ZString.Concat((string)(text2));
							Action<CommonPopupCallbackData> action = obj.<StartReqUnlockCell>b__0;
							int num3 = 11;
							int num4 = 0;
							int num5 = 0;
							TraceRt.ViewEnter((ExprUtility.Xor((465062516), (456771471))));
							UIHelper.ShowBattleMessagePopup((string)(text), (Action<CommonPopupCallbackData>)(action), (MessageBoxStyle)(num3), (string)("提示"), (string)("确定"), (string)("取消"), (string)("SkipUnlockMsgBox"), (((byte)num4)) != 0, (null), (CommonPopupState)(num5));
							TraceRt.ViewExit();
							break;
						}
						case 7:
							{
								int count = ((BoardViewItemBase)(boardViewItem)).u_ComBoardSkillBoard.ReleaseList.Count;
								num2 = ((TeamSaveData)(boardViewItem.curSaveData)).GetNextUnlockCellCost((((BoardViewItemBase)(boardViewItem)).u_ComBoardSkillBoard.boardData.BoardIdx));
								if (count == count2)
								{
									num = 6;
									continue;
								}
								break;
							}
							IL_0054:
							num = ((!flag) ? 4 : 1);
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

		private const int UnlockCellTextID = 300175;

		private const int UnlockCellUnvaildTextID = 300176;

		private const int CleanCellTextID = 300173;

		private const int MissingRequiredCharacterTextID = 201043;

		private const int StarTipsTextID = 300064;

		private const int StarTipsExplanationTitleTextID = 600015;

		private const int StarTipsBreakdownTitleTextID = 600016;

		private const int StarTipsRoleTextID = 600017;

		private const int StarTipsOwnStarsTextID = 600018;

		private const int StarTipsMaxStarTextID = 600020;

		protected TeamSaveData SaveData_BackUp;

		protected TeamSaveData curSaveData;

		protected VGame.Battle.Model.TeamExtraBuildData extraData;

		protected BoardData curBoardData;

		protected BattleBuildConf curBattleConf;

		protected int teamId;

		public bool bInOpen;

		protected TeamPresetComponent presetSys;

		protected ChessBackUp backUpView;

		protected FeatureList featureView;

		private OnBoardBuildEvent m_OnBoardBuild = new OnBoardBuildEvent();

		private Button tipsRootBtn;

		private Image tipsStyleMask;

		private readonly List<Item_Info_Content> _starTipsItems = new List<Item_Info_Content>();

		private readonly List<BoardStarTipsRow> starTipsRows = new List<BoardStarTipsRow>();

		private RectTransform starTipsHome;

		private Vector2 starTipsHomeAnchor;

		private Vector2 starTipsHomePosition;

		private Vector3 starTipsHomeScale;

		private float starTipsWidth;

		private bool bShowStarTips;

		private bool bShowUnlockTips;

		protected int oldStar;

		private const float ChessTipsMinDuration = 1f;

		private const int CharacterDragTipTextId = 201037;

		private const int FeatureDragTipTextId = 201038;

		private Tween memberIconFlash;

		private Tween chessTipsDelay;

		private bool chessPointerDown;

		private bool characterLimitPreview;

		public OnBoardBuildEvent OnBoardBuild
		{
			get
			{
				return m_OnBoardBuild;
			}
			set
			{
				m_OnBoardBuild = value;
			}
		}

		protected override void Start()
		{
		}

		protected override void OnEnable()
		{
			((SkillBoard)(((BoardViewItemBase)(this)).u_ComBoardSkillBoard)).CharacterLimitReached += (System.Action)(new System.Action(FlashMemberIcons));
			((SkillBoard)(((BoardViewItemBase)(this)).u_ComBoardSkillBoard)).CharacterLimitPreviewChanged += (Action<bool>)(new Action<bool>(OnCharacterLimitPreviewChanged));
			((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).RegisterEvent((Action<Evt_NewbieGuideFindTargetUI>)(new Action<Evt_NewbieGuideFindTargetUI>(OnFindGuideTarget)), (((byte)(0))) != 0);
		}

		protected override void OnDisable()
		{
			int num = 6;
			Tween tween3 = default;
			Tween tween = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					((Tween)(tween3)).Kill((((byte)(0))) != 0);
					goto case 0;
				case 1:
					if ((UnityEngine.Object)(((Transform)(((BoardViewItemBase)(this)).u_ComTips_HlepDetailRectTransform)).parent) == (UnityEngine.Object)(((UnityEngine.Component)(tipsRootBtn)).transform))
					{
						num = 3;
						break;
					}
					return;
				case 8:
					((Tween)(tween)).Kill((((byte)(0))) != 0);
					goto case 2;
				default:
				{
					((SkillBoard)(((BoardViewItemBase)(this)).u_ComBoardSkillBoard)).CharacterLimitReached -= (System.Action)(new System.Action(FlashMemberIcons));
					((SkillBoard)(((BoardViewItemBase)(this)).u_ComBoardSkillBoard)).CharacterLimitPreviewChanged -= (Action<bool>)(new Action<bool>(OnCharacterLimitPreviewChanged));
					Tween tween4 = memberIconFlash;
					if (tween4 == null)
					{
						tween = tween4;
						num = 2;
					}
					else
					{
						tween = tween4;
						num = 8;
					}
					break;
				}
				case 0:
					num = 4;
					break;
				case 7:
				{
					((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).UnRegisterEvent((Action<Evt_NewbieGuideFindTargetUI>)(new Action<Evt_NewbieGuideFindTargetUI>(OnFindGuideTarget)));
					chessPointerDown = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					Tween tween2 = chessTipsDelay;
					if (tween2 == null)
					{
						tween3 = tween2;
						num = 0;
					}
					else
					{
						tween3 = tween2;
						num = 5;
					}
					break;
				}
				case 3:
					((BoardViewItem)(this)).ResetStarTips();
					return;
				case 4:
					chessTipsDelay = null;
					((GameObject)(((UnityEngine.Component)(((BoardViewItemBase)(this)).u_ComTipsRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
					if ((UnityEngine.Object)(tipsRootBtn) != (UnityEngine.Object)(null))
					{
						num = 1;
						break;
					}
					return;
				case 2:
					num = 7;
					break;
				}
			}
		}

		protected override void OnDestroy()
		{
		}

		private void OnFindGuideTarget(Evt_NewbieGuideFindTargetUI evt)
		{
			int num = 3;
			while (true)
			{
				switch (num)
				{
				case 4:
					evt.Result = ((BoardViewItem)(this)).FindBoxCellRect((string)(evt.Param));
					return;
				default:
					if (!(UnityEngine.Object)(evt.Result) != (UnityEngine.Object)(null))
					{
						num = 1;
						break;
					}
					return;
				case 2:
					if (evt.Type == (EGuideSpecialTargetType)3)
					{
						num = 0;
						break;
					}
					return;
				case 1:
					num = ((evt.Type == (EGuideSpecialTargetType)(4)) ? 4 : 2);
					break;
				case 0:
					evt.Result = ((BoardViewItem)(this)).FindChessPieceRect((string)(evt.Param));
					return;
				}
			}
		}

		private RectTransform FindChessPieceRect(string param)
		{
			int num = 14;
			int num2 = default;
			ChessPiece chessPiece = default;
			bool flag = default;
			int num3 = default;
			int result2 = default;
			int result3 = default;
			int result = default;
			ChessPiece[] array = default;
			string[] array2 = default;
			while (true)
			{
				int num4;
				switch (num)
				{
				case 3:
					if (string.IsNullOrEmpty(param))
					{
						goto IL_0156;
					}
					num = 8;
					break;
				case 17:
					num2 += 1;
					goto IL_032a;
				case 0:
					return ((Graphic)(chessPiece)).rectTransform;
				case 5:
					if (((UIBehaviour)(chessPiece)).IsActive())
					{
						num = ((!flag) ? 6 : 18);
						break;
					}
					goto IL_02fb;
				case 16:
					return ((Graphic)(chessPiece)).rectTransform;
				case 7:
					if (num3 == 0)
					{
						return null;
					}
					goto IL_0071;
				case 8:
					flag = int.TryParse(param.Trim(), out result2);
					result3 = 0;
					result = ExprUtility.Multiply((-1691519837), (0));
					if (!flag)
					{
						num = 15;
						break;
					}
					goto IL_0071;
				case 11:
					chessPiece = array[num2];
					if (!(UnityEngine.Object)(chessPiece) == (UnityEngine.Object)(null))
					{
						num = 5;
						break;
					}
					goto IL_02fb;
				default:
					if (!(UnityEngine.Object)(((BoardViewItemBase)(this)).u_ComBoardSkillBoard) == (UnityEngine.Object)(null))
					{
						num = 3;
						break;
					}
					goto IL_0156;
				case 1:
					array = ((UnityEngine.Component)(((BoardViewItemBase)(this)).u_ComBoardSkillBoard)).GetComponentsInChildren<ChessPiece>((((byte)(0))) != 0);
					num2 = 0;
					goto IL_032a;
				case 4:
					num4 = (int.TryParse(array2[1].Trim(), out result) ? 1 : 0);
					goto IL_0336;
				case 15:
					array2 = param.Split((char)(44), (StringSplitOptions)(0));
					if (array2.Length == 2)
					{
						num = 13;
						break;
					}
					goto IL_02ef;
				case 12:
					if (chessPiece.holdInfo.pos.x == result3)
					{
						num = 10;
						break;
					}
					goto IL_02fb;
				case 6:
					if (chessPiece.holdInfo.type == (EChessHoldType)(1))
					{
						num = 12;
						break;
					}
					goto IL_02fb;
				case 13:
					if (int.TryParse(array2[0].Trim(), out result3))
					{
						num = 4;
						break;
					}
					goto IL_02ef;
				case 18:
					if (((ChessPiece)(chessPiece)).confID == result2)
					{
						num = 0;
						break;
					}
					goto IL_02fb;
				case 9:
					num4 = 0;
					goto IL_0336;
				case 2:
					if (num2 < array.Length)
					{
						num = 11;
						break;
					}
					return null;
				case 10:
					{
						if (chessPiece.holdInfo.pos.y == result)
						{
							num = 16;
							break;
						}
						goto IL_02fb;
					}
					IL_0071:
					num = 1;
					break;
					IL_032a:
					num = 2;
					break;
					IL_02ef:
					num = 9;
					break;
					IL_0336:
					num3 = num4;
					num = 7;
					break;
					IL_0156:
					return null;
					IL_02fb:
					num = 17;
					break;
				}
			}
		}

		private RectTransform FindBoxCellRect(string param)
		{
			SlotCell slotCell = default;
			int result = default;
			int result2 = default;
			SkillBoard skillBoard = default;
			List<SlotCell> cells = default;
			int num2 = default;
			string[] array = default;
						goto __obf_state_908_default;
			__obf_state_908_6:
				if (slotCell.Index.x == result)
				{
					goto __obf_state_908_12;
				}
				goto IL_0218;
			__obf_state_908_9:
				if (result2 >= ((SkillBoard)(skillBoard)).Size.y)
				{
					goto IL_0053;
				}
				goto __obf_state_908_5;
			__obf_state_908_5:
				cells = skillBoard.Cells;
				num2 = ExprUtility.Add((result * ((SkillBoard)(skillBoard)).Size.y), (result2));
				if (cells != null)
				{
					goto __obf_state_908_2;
				}
				goto IL_0296;
			__obf_state_908_0:
				if (result < ((SkillBoard)(skillBoard)).Size.x)
				{
					goto __obf_state_908_15;
				}
				goto IL_0053;
			__obf_state_908_1:
				array = param.Split((char)ExprUtility.Xor((-1719841873), (-1719841917)), (StringSplitOptions)ExprUtility.Multiply((-1691519837), (0)));
				if (array.Length == 2)
				{
					goto __obf_state_908_7;
				}
				goto IL_0161;
			__obf_state_908_15:
				if (result2 >= ExprUtility.Multiply((-1691519837), (0)))
				{
					goto __obf_state_908_9;
				}
				goto IL_0053;
			__obf_state_908_4:
				slotCell = cells[num2];
				if (!(UnityEngine.Object)(slotCell) == (UnityEngine.Object)(null))
				{
					goto __obf_state_908_10;
				}
				goto IL_019a;
			__obf_state_908_10:
				if (((UIBehaviour)(slotCell)).IsActive())
				{
					goto __obf_state_908_6;
				}
				goto IL_019a;
			__obf_state_908_11:
				if (!int.TryParse(array[ExprUtility.Xor((-2097817526), (-2097817525))].Trim(), out result2))
				{
					goto IL_0161;
				}
				goto __obf_state_908_14;
			__obf_state_908_2:
				if (num2 < cells.Count)
				{
					goto __obf_state_908_4;
				}
				goto IL_0296;
			__obf_state_908_default:
				if (!(UnityEngine.Object)(((BoardViewItemBase)(this)).u_ComBoardSkillBoard) == (UnityEngine.Object)(null))
				{
					goto __obf_state_908_3;
				}
				goto IL_015f;
			__obf_state_908_7:
				if (int.TryParse(array[ExprUtility.Multiply((-1691519837), (0))].Trim(), out result))
				{
					goto __obf_state_908_11;
				}
				goto IL_0161;
			__obf_state_908_3:
				if (!string.IsNullOrEmpty(param))
				{
					goto __obf_state_908_1;
				}
				goto IL_015f;
			__obf_state_908_12:
				if (slotCell.Index.y == result2)
				{
					goto __obf_state_908_13;
				}
				goto IL_0218;
			__obf_state_908_14:
				skillBoard = ((BoardViewItemBase)(this)).u_ComBoardSkillBoard;
				if (result >= 0)
				{
					goto __obf_state_908_0;
				}
				goto IL_0053;
			__obf_state_908_13:
				{
					return ((Graphic)(slotCell)).rectTransform;
				}
			IL_0053:
				return null;
			IL_0161:
				return null;
			IL_015f:
				return null;
			IL_0218:
				return null;
			IL_0296:
				return null;
			IL_019a:
				return null;


		}

		[AsyncStateMachine(typeof(<ShowAnime>d__34))]
		public unsafe ETTask ShowAnime()
		{
			<ShowAnime>d__34 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<CloseAnime>d__35))]
		public unsafe ETTask CloseAnime()
		{
			<CloseAnime>d__35 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public void Init(ChessBackUp _backUpView, FeatureList _featureView, Button tipsRoot, Image styleMask = null)
		{
						goto __obf_state_909_default;
			__obf_state_909_0:
				if (backUpView != null)
				{
					goto __obf_state_909_3;
				}
				goto IL_0069;
			__obf_state_909_default:
				presetSys = ((Entity)(YIUIComponent.ClientScene)).GetComponent<TeamPresetComponent>();
				backUpView = _backUpView;
				featureView = _featureView;
				if (featureView != null)
				{
					goto __obf_state_909_2;
				}
				goto IL_0094;
			__obf_state_909_3:
				backUpView.tipsRoot = tipsRoot;
				backUpView.tipsStyleMask = styleMask;
				goto IL_0069;
			__obf_state_909_2:
				featureView.tipsRoot = tipsRoot;
				goto IL_0094;
			__obf_state_909_1:
				{
					tipsRootBtn = tipsRoot;
					tipsStyleMask = styleMask;
					((UnityEvent<Vector2_Int>)(((BoardViewItemBase)(this)).u_ComBoardSkillBoard.onClickLockCell)).AddListener((UnityAction<Vector2_Int>)(new UnityAction<Vector2_Int>(onClickLockCell)));
					((UnityEvent<bool>)(((SkillBoard)(((BoardViewItemBase)(this)).u_ComBoardSkillBoard)).OnChessFreshed)).AddListener((UnityAction<bool>)(new UnityAction<bool>(OnBoardChessFreshed)));
					((UnityEvent<int>)(((SkillBoard)(((BoardViewItemBase)(this)).u_ComBoardSkillBoard)).OnStarChanged)).AddListener((UnityAction<int>)(new UnityAction<int>(OnBoardStarChanged)));
					((UnityEngine.Events.UnityEvent)(((SkillBoard)(((BoardViewItemBase)(this)).u_ComBoardSkillBoard)).OnBackUpChessFreshed)).AddListener((UnityAction)(new UnityAction(OnBackUpChessCntChange)));
					((UnityEngine.Events.UnityEvent)(((SkillBoard)(((BoardViewItemBase)(this)).u_ComBoardSkillBoard)).EditeChessTypeChange)).AddListener((UnityAction)(new UnityAction(OnBackUpChessCntChange)));
					((UnityEvent<ChessPiece>)(((SkillBoard)(((BoardViewItemBase)(this)).u_ComBoardSkillBoard)).OnChessPointerDownEvt)).AddListener((UnityAction<ChessPiece>)(new UnityAction<ChessPiece>(OnChessPointerDown)));
					((UnityEngine.Events.UnityEvent)(((SkillBoard)(((BoardViewItemBase)(this)).u_ComBoardSkillBoard)).OnChessPointerUpEvt)).AddListener((UnityAction)(new UnityAction(OnChessPointerUp)));
					((UnityEngine.Events.UnityEvent)(((Button)(((BoardViewItemBase)(this)).u_ComBtn_UnlockTipsYIUIButton)).onClick)).AddListener((UnityAction)(new UnityAction(OnOpenUnlockTips)));
					((TMP_Text)(((BoardViewItemBase)(this)).u_ComTxt_StarTipsTitleTextMeshProUGUI)).SetText((string)(Lang.GetText((ExprUtility.Xor((451429579), (451730211))), (((byte)(0))) != 0)), (((byte)(1))) != 0);
					((UnityEngine.Events.UnityEvent)(((Button)(((BoardViewItemBase)(this)).u_ComBg_CoreYIUIButton)).onClick)).AddListener((UnityAction)(new UnityAction(OnOpenStarTips)));
					((UnityEngine.Events.UnityEvent)(((Button)(((BoardViewItemBase)(this)).u_ComBtn_BoardSwitchYIUIButton)).onClick)).AddListener((UnityAction)(new UnityAction(OnClickCleanCellBtn)));
					return;
				}
			IL_0069:
				goto __obf_state_909_1;
			IL_0094:
				goto __obf_state_909_0;


		}

		public void Uninit()
		{
		}

		public void SetEmptyBtn(Button btn)
		{
			((UnityEngine.Events.UnityEvent)(((Button)(btn)).onClick)).AddListener((UnityAction)(new UnityAction(ClearSelected)));
		}

		public void ClearSelected()
		{
			((SkillBoard)(((BoardViewItemBase)(this)).u_ComBoardSkillBoard)).SetSelectedChess((ChessPiece)(null));
		}

		[AsyncStateMachine(typeof(<SetData>d__40))]
		public unsafe ETTask SetData(BoardData data, VGame.Battle.Model.TeamExtraBuildData teamExtraData, BattleBuildConf battleConf, int _teamId, EBoardEditeMode editeMode)
		{
			<SetData>d__40 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.data = data;
			obj.teamExtraData = teamExtraData;
			obj.battleConf = battleConf;
			obj._teamId = _teamId;
			obj.editeMode = editeMode;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public void OnOpenStarTips()
		{
			BoardData boardData = default;
			Scene clientScene = default;
						goto __obf_state_910_default;
			__obf_state_910_default:
				((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30061), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)(0))) != 0, (GameObject)(null), (-1));
				boardData = ((BoardViewItemBase)(this)).u_ComBoardSkillBoard.boardData;
				clientScene = YIUIComponent.ClientScene;
				if (bShowStarTips || boardData == null || clientScene == null)
				{
					return;
				}
				goto __obf_state_910_2;
			__obf_state_910_3:
				((Behaviour)(tipsStyleMask)).enabled = (((byte)(0))) != 0;
				return;
			__obf_state_910_1:
				{
					BattleBuildConf battleBuildConf = BoardViewItem.BuildStarTips((Entity)(clientScene), (BoardData)(boardData), (VGame.Battle.Model.TeamExtraBuildData)(((BoardViewItemBase)(this)).u_ComBoardSkillBoard.extraBuildData));
					((BoardViewItem)(this)).RememberStarTipsOrigin();
					RectTransform rectTransform = ((BoardViewItemBase)(this)).u_ComTips_HlepDetailRectTransform;
					((Transform)(rectTransform)).SetParent((Transform)(((UnityEngine.Component)(tipsRootBtn)).transform), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					((GameObject)(((UnityEngine.Component)(tipsRootBtn)).gameObject)).SetActive((((byte)(1))) != 0);
					((GameObject)(((UnityEngine.Component)(rectTransform)).gameObject)).SetActive((((byte)(1))) != 0);
					((BoardViewItem)(this)).RenderStarTips((BattleBuildConf)(battleBuildConf));
					bShowStarTips = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					((Animator)(((BoardViewItemBase)(this)).u_ComTips_HlepDetailAnimator)).PlayAndWaitAnimationEnd((Animator.StringToHash((string)("UI_BoardViewItem_Tips_Show"))), (1913848805), (1908845755), (0));
					((UnityEventBase)(((Button)(tipsRootBtn)).onClick)).RemoveAllListeners();
					((UnityEngine.Events.UnityEvent)(((Button)(tipsRootBtn)).onClick)).AddListener((UnityAction)(new UnityAction(CloseStarTips)));
					if ((UnityEngine.Object)(tipsStyleMask) != (UnityEngine.Object)(null))
					{
						goto __obf_state_910_3;
					}
					return;
				}
			__obf_state_910_2:
				if (!((Entity)(clientScene)).IsDisposed)
				{
					goto __obf_state_910_1;
				}
				return;


		}

		private static BattleBuildConf BuildStarTips(Entity owner, BoardData board, VGame.Battle.Model.TeamExtraBuildData teamExtraData)
		{
			int num = 2;
			BoardData boardData2 = default;
			while (true)
			{
				switch (num)
				{
				default:
				{
					boardData2 = new BoardData();
					BoardData boardData3 = boardData2;
					TraceRt.ViewEnter((98651935));
					((BoardData)(boardData3)).DeepCopy((BoardData)(board));
					TraceRt.ViewExit();
					if (board.parent != null)
					{
						num = 1;
						break;
					}
					goto IL_001c;
				}
				case 1:
				{
					boardData2.parent = new TeamSaveData();
					TeamSaveData parent = boardData2.parent;
					TeamSaveData parent2 = board.parent;
					TraceRt.ViewEnter((ExprUtility.Add((-1921676654), (2025000535))));
					((TeamSaveData)(parent)).CopyFrom((TeamSaveData)(parent2));
					TraceRt.ViewExit();
					goto IL_001c;
				}
				case 0:
					{
						BattleBuildConf battleBuildConf = new BattleBuildConf
						{
							StarTrace = new BoardStarTrace()
						};
						int num2 = 0;
						TraceRt.ViewEnter((271817741));
						TeamPresetComponent teamPresetComponent = ((Entity)(owner)).AddChild<TeamPresetComponent>((((byte)num2)) != 0);
						TraceRt.ViewExit();
						using TeamPresetComponent teamPresetComponent2 = teamPresetComponent;
						switch (0)
						{
						default:
						{
							BoardData boardData = boardData2;
							TraceRt.ViewEnter((ExprUtility.Add((-523145787), (930136973))));
							BattleAPI.BuildBoardData((TeamPresetComponent)(teamPresetComponent2), (BattleBuildConf)(battleBuildConf), (BoardData)(boardData), (VGame.Battle.Model.TeamExtraBuildData)(teamExtraData), (List<ChessBuildResult>)(null));
							TraceRt.ViewExit();
							return battleBuildConf;
						}
						}
					}
					IL_001c:
					num = 0;
					break;
				}
			}
		}

		private unsafe void RememberStarTipsOrigin()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(starTipsHome) != (UnityEngine.Object)(null))
					{
						return;
					}
					break;
				case 0:
				{
					RectTransform rectTransform = ((BoardViewItemBase)(this)).u_ComTips_HlepDetailRectTransform;
					starTipsHome = (RectTransform)((Transform)(rectTransform)).parent;
					starTipsHomeAnchor = ((RectTransform)(rectTransform)).anchorMin;
					starTipsHomePosition = ((RectTransform)(rectTransform)).anchoredPosition;
					starTipsHomeScale = ((Transform)(rectTransform)).localScale;
					Rect rect = ((RectTransform)(rectTransform)).rect;
					starTipsWidth = ((Rect*)((nint)(&rect)))->width;
					return;
				}
				}
				num = 0;
			}
		}

		private void RenderStarTips(BattleBuildConf build)
		{
			int num = 3;
			TextMeshProUGUI textMeshProUGUI4 = default;
			object obj5 = default;
			int num2 = default;
			ChessStarTrace chessStarTrace = default;
			StringBuilder stringBuilder = default;
			Func<StarSourceContribution, int> func = default;
			List<StarSourceContribution> list = default;
			TextMeshProUGUI textMeshProUGUI2 = default;
			object obj6 = default;
			string text6 = default;
			int num4 = default;
			List<(ChessStarTrace, cfg.Board.CChess)> list6 = default;
			int num3 = default;
			cfg.Board.CChess cChess = default;
			BoardStarTipsRow boardStarTipsRow = default;
			string text2 = default;
			IEnumerable<(ChessStarTrace, cfg.Board.CChess)> enumerable = default;
			Func<(ChessStarTrace, cfg.Board.CChess), cfg.Board.ERarityType> func2 = default;
			Func<(ChessStarTrace, cfg.Board.CChess), Vector2_Int> func4 = default;
			IOrderedEnumerable<(ChessStarTrace, cfg.Board.CChess)> orderedEnumerable2 = default;
			List<TextParagraph> list2 = default;
			List<Item_Info_Content> list3 = default;
			Func<int, Item_Info_Content> func6 = default;
			RectTransform rectTransform = default;
			RectTransform rectTransform2 = default;
			TextParagraph item = default;
			Func<TextParagraph, string> func12 = default;
			List<TextParagraph> list12 = default;
			object obj4 = default;
			ref TextParagraph reference2 = default;
			List<TextParagraph> list10 = default;
			List<TextParagraph> list8 = default;
			List<ChessStarTrace> list5 = default;
			Func<ChessStarTrace, (ChessStarTrace, cfg.Board.CChess)> func8 = default;
			string text4 = default;
			object obj2 = default;
			IEnumerable<BattleCharacterConf> enumerable3 = default;
			Func<BattleCharacterConf, string> func9 = default;
			Action<TextParagraph, Item_Info_Content, int> action = default;
			StarSourceContribution current = default;
			int num5 = default;
			while (true)
			{
				List<StarSourceContribution> list18;
				Func<StarSourceContribution, int> func14;
				TextMeshProUGUI textMeshProUGUI;
				string text;
				IOrderedEnumerable<(ChessStarTrace, cfg.Board.CChess)> orderedEnumerable;
				Func<(ChessStarTrace Trace, cfg.Board.CChess Config), Vector2_Int> func3;
				List<TextParagraph> list13;
				List<Item_Info_Content> list16;
				Func<int, Item_Info_Content> func13;
				Action<TextParagraph, Item_Info_Content, int> action2;
				List<TextParagraph> list7;
				List<TextParagraph> list9;
				ref TextParagraph reference;
				object obj3;
				List<TextParagraph> list11;
				Func<TextParagraph, string> func11;
				List<ChessStarTrace> list4;
				Func<ChessStarTrace, (ChessStarTrace Trace, cfg.Board.CChess Config)> func7;
				IEnumerable<(ChessStarTrace, cfg.Board.CChess)> enumerable4;
				Func<(ChessStarTrace Trace, cfg.Board.CChess Config), cfg.Board.ERarityType> func10;
				string text3;
				object obj;
				IEnumerable<BattleCharacterConf> enumerable2;
				Func<BattleCharacterConf, string> func5;
				switch (num)
				{
				case 24:
					((TMP_Text)(textMeshProUGUI4)).SetText((string)(obj5), (((byte)(1))) != 0);
					num2 = chessStarTrace.BaseStar;
					stringBuilder = new StringBuilder();
					list18 = chessStarTrace.Sources;
					func14 = <>c.<>9__52_7;
					if (func14 == null)
					{
						func = func14;
						list = list18;
						num = 15;
						continue;
					}
					break;
				case 26:
					textMeshProUGUI = textMeshProUGUI2;
					text = $"{chessStarTrace.FinalStar}";
					goto IL_096a;
				case 2:
				{
					string text5 = (string)obj6;
					text6 = Lang.GetText((600017), (((byte)(0))) != 0) + text5;
					num4 = (1) + list6.Count;
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0c9f;
				}
				case 0:
				{
					(chessStarTrace, cChess) = list6[ExprUtility.Subtract((num3), (1))];
					((Behaviour)(((BoardStarTipsRow)(boardStarTipsRow)).CardIcon)).enabled = (((byte)(0))) != 0;
					((ETTask)(((Image)(((BoardStarTipsRow)(boardStarTipsRow)).CardIcon)).SetImageSpriteByIconStr((string)(((cfg.Board.CChess)(cChess)).Icon), (((byte)(0))) != 0, (((byte)(1))) != 0))).Coroutine();
					text2 = BoardViewItem.StarTipsAgainstIcon((cfg.Board.CChess)(cChess));
					bool flag = (string.IsNullOrEmpty(text2) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));
					((GameObject)(((UnityEngine.Component)(((BoardStarTipsRow)(boardStarTipsRow)).AgainstIcon)).gameObject)).SetActive(((flag ? ((byte)1) : ((byte)0))) != 0);
					if (flag)
					{
						num = 22;
						continue;
					}
					goto IL_0503;
				}
				case 23:
					orderedEnumerable = ((IEnumerable<(ChessStarTrace, cfg.Board.CChess)>)(enumerable)).OrderByDescending((Func<(ChessStarTrace, cfg.Board.CChess), cfg.Board.ERarityType>)(func2));
					func3 = <>c.<>9__52_4;
					if (func3 == null)
					{
						func4 = func3;
						orderedEnumerable2 = orderedEnumerable;
						num = 11;
						continue;
					}
					goto IL_090c;
				case 15:
					list18 = list;
					func14 = (<>c.<>9__52_7 = (StarSourceContribution source) =>
					{
						int num6 = 2;
						while (true)
						{
							switch (num6)
							{
							default:
								num6 = ((source.Kind == StarSourceKind.Card) ? 0 : 1);
								break;
							case 1:
								return 1;
							case 0:
								return 0;
							}
						}
					});
					break;
				case 16:
					list13 = list2;
					list16 = list3;
					func13 = func6;
					action2 = (<>c.<>9__52_1 = (TextParagraph paragraph, Item_Info_Content item_Info_Content, int _) =>
					{
						((GameObject)(((UnityEngine.Component)(((Item_Info_ContentBase)(item_Info_Content)).u_ComTxt_ContentTextMeshProUGUI)).gameObject)).SetActive(((((string.IsNullOrEmpty(paragraph.Content) ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0);
						((Item_Info_Content)(item_Info_Content)).SetData((string)(paragraph.Title), (string)(paragraph.Content), (ETextStyle)(2), (new Color(1908845755, 1908845755, 1908845755, 1852678144)));
					});
					goto IL_08a8;
				case 22:
					((Behaviour)(((BoardStarTipsRow)(boardStarTipsRow)).AgainstIcon)).enabled = (((byte)(0))) != 0;
					((ETTask)(((Image)(((BoardStarTipsRow)(boardStarTipsRow)).AgainstIcon)).SetImageSpriteByIconStr((string)(text2), (((byte)(0))) != 0, (((byte)(1))) != 0))).Coroutine();
					goto IL_0503;
				case 11:
					orderedEnumerable = orderedEnumerable2;
					func3 = (<>c.<>9__52_4 = ((ChessStarTrace Trace, cfg.Board.CChess Config) card) => card.Trace.Position);
					goto IL_090c;
				case 20:
					if (num3 == starTipsRows.Count)
					{
						num = 25;
						continue;
					}
					goto IL_052f;
				default:
				{
					((BoardViewItem)(this)).RememberStarTipsOrigin();
					rectTransform = ((BoardViewItemBase)(this)).u_ComTips_HlepDetailRectTransform;
					rectTransform2 = (RectTransform)((Transform)(rectTransform)).parent;
					Canvas.ForceUpdateCanvases();
					((TMP_Text)(((BoardViewItemBase)(this)).u_ComTotalStarTextMeshProUGUI)).SetText((string)($"<sprite name=\"icon_star\">{build.TotalStar}"), (((byte)(1))) != 0);
					List<TextParagraph> list17 = FeatureList.GetHelpParagraphs((string)(Lang.GetText((300064), (((byte)(0))) != 0)));
					list7 = new List<TextParagraph>();
					list9 = list7;
					item = new TextParagraph
					{
						Title = Lang.GetText((0x398C8948 ^ 965062279), (((byte)(0))) != 0)
					};
					reference = ref item;
					obj3 = "\n";
					list11 = list17;
					func11 = <>c.<>9__52_6;
					if (func11 == null)
					{
						func12 = func11;
						list12 = list11;
						obj4 = obj3;
						reference2 = ref reference;
						list10 = list9;
						list8 = list7;
						num = 8;
						continue;
					}
					goto IL_087c;
				}
				case 25:
				{
					BoardStarTipsRow boardStarTipsRow2 = UnityEngine.Object.Instantiate((BoardStarTipsRow)(((BoardViewItemBase)(this)).u_ComStarCardTemplateBoardStarTipsRow), (Transform)(((ScrollRect)(((BoardViewItemBase)(this)).u_ComStarBreakdownScrollRect)).content), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					((UnityEngine.Object)(boardStarTipsRow2)).name = (string)("StarCard");
					starTipsRows.Add(boardStarTipsRow2);
					goto IL_052f;
				}
				case 13:
					((TMP_Text)(((BoardStarTipsRow)(boardStarTipsRow)).Sources)).SetText((string)(((string)(text6)).ToStyle((ETextStyle)(2), (((byte)(0))) != 0)), (((byte)(1))) != 0);
					((TMP_Text)(((BoardStarTipsRow)(boardStarTipsRow)).Result)).SetText((string)($"{build.BoardStarBonus}"), (((byte)(1))) != 0);
					goto IL_0ccf;
				case 12:
					list4 = list5;
					func7 = (<>c.<>9__52_2 = (ChessStarTrace card) => (Trace: card, Config: ((cfg.Board.TbChess)(((Tables)(CfgManager.tables)).TbChess)).Get((card.ChessID))));
					goto IL_08cc;
				case 6:
					enumerable4 = ((IEnumerable<ChessStarTrace>)(list5)).Select((Func<ChessStarTrace, (ChessStarTrace, cfg.Board.CChess)>)(func8));
					func10 = <>c.<>9__52_3;
					if (func10 == null)
					{
						func2 = func10;
						enumerable = enumerable4;
						num = 1;
						continue;
					}
					goto IL_08ec;
				case 9:
					text4 = string.Join((string)obj2, ((IEnumerable<BattleCharacterConf>)(enumerable3)).Select((Func<BattleCharacterConf, string>)(func9)));
					if (text4.Length != 0)
					{
						num = 19;
						continue;
					}
					text3 = string.Empty;
					goto IL_0940;
				case 21:
				{
					boardStarTipsRow = starTipsRows[num3];
					((GameObject)(((UnityEngine.Component)(boardStarTipsRow)).gameObject)).SetActive((((byte)(1))) != 0);
					bool flag2 = num3 < ExprUtility.Xor((-2097817526), (-2097817525));
					((GameObject)(((UnityEngine.Component)(((BoardStarTipsRow)(boardStarTipsRow)).CardHeader)).gameObject)).SetActive(((((flag2 ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0);
					num = ((!flag2) ? 0 : 13);
					continue;
				}
				case 14:
				{
					list13 = list8;
					List<TextParagraph> list14 = list10;
					reference2.Content = string.Join((string)obj4, ((IEnumerable<TextParagraph>)(list12)).Select((Func<TextParagraph, string>)(func12)));
					list14.Add(item);
					List<TextParagraph> list15 = list13;
					item = new TextParagraph
					{
						Title = Lang.GetText((ExprUtility.Multiply((559377427), (1072403184))), (((byte)(0))) != 0),
						Content = string.Empty
					};
					list15.Add(item);
					list16 = _starTipsItems;
					func13 = (int index) =>
					{
						Item_Info_Content item_Info_Content = YIUIFactory.Instantiate<Item_Info_Content>((RectTransform)(((BoardViewItemBase)(this)).u_ComStarTipsListRectTransform));
						((Transform)(item_Info_Content.OwnerRectTransform)).SetSiblingIndex((index));
						return item_Info_Content;
					};
					action2 = <>c.<>9__52_1;
					if (action2 == null)
					{
						action = action2;
						func6 = func13;
						list3 = list16;
						list2 = list13;
						num = 16;
						continue;
					}
					goto IL_08a8;
				}
				case 19:
					text3 = "（" + text4 + "）";
					goto IL_0940;
				case 10:
				{
					((TMP_Text)(((BoardStarTipsRow)(boardStarTipsRow)).CardName)).SetText((string)(BoardViewItem.StarTipsCardName((cfg.Board.CChess)(cChess))), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					TextMeshProUGUI textMeshProUGUI3 = ((BoardStarTipsRow)(boardStarTipsRow)).Result;
					if (chessStarTrace.FinalStar != chessStarTrace.MaxStar)
					{
						textMeshProUGUI2 = textMeshProUGUI3;
						num = 26;
					}
					else
					{
						textMeshProUGUI2 = textMeshProUGUI3;
						num = 5;
					}
					continue;
				}
				case 8:
					list7 = list8;
					list9 = list10;
					reference = ref reference2;
					obj3 = obj4;
					list11 = list12;
					func11 = (<>c.<>9__52_6 = (TextParagraph paragraph) => paragraph.Content);
					goto IL_087c;
				case 1:
					enumerable4 = enumerable;
					func10 = (<>c.<>9__52_3 = ((ChessStarTrace Trace, cfg.Board.CChess Config) card) => ((cfg.Board.CChess)(card.Config)).Rarity);
					goto IL_08ec;
				case 18:
					list6 = ((IEnumerable<(ChessStarTrace, cfg.Board.CChess)>)(((IOrderedEnumerable<(ChessStarTrace, cfg.Board.CChess)>)(orderedEnumerable2)).ThenBy((Func<(ChessStarTrace, cfg.Board.CChess), Vector2_Int>)(func4), (IComparer<Vector2_Int>)(default(CompareVector2Int))))).ToList();
					obj = "、";
					enumerable2 = ((IEnumerable<BattleCharacterConf>)(build.CharacterConfs)).Take((3));
					func5 = <>c.<>9__52_5;
					if (func5 == null)
					{
						func9 = func5;
						enumerable3 = enumerable2;
						obj2 = obj;
						num = 4;
						continue;
					}
					goto IL_092e;
				case 17:
					YIUIMatchUIElementHelper.MatchUIElement((List<TextParagraph>)(list2), (List<Item_Info_Content>)(list3), (Func<int, Item_Info_Content>)(func6), (Action<TextParagraph, Item_Info_Content, int>)(action), (RectTransform)(null));
					list4 = build.StarTrace.Cards;
					func7 = <>c.<>9__52_2;
					if (func7 == null)
					{
						func8 = func7;
						list5 = list4;
						num = 12;
						continue;
					}
					goto IL_08cc;
				case 4:
					obj = obj2;
					enumerable2 = enumerable3;
					func5 = (<>c.<>9__52_5 = (BattleCharacterConf character) => ((cfg.ip_character.CIPCharacter)(((CCharacter)(((TbCharacter)(((Tables)(CfgManager.tables)).TbCharacter)).GetCharacterById((((BattleCharacterConf)(character)).ID)))).IpId_Ref)).Name);
					goto IL_092e;
				case 5:
					textMeshProUGUI = textMeshProUGUI2;
					text = ZString.Format((string)(Lang.GetText((600020), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0)), (chessStarTrace.FinalStar));
					goto IL_096a;
				case 7:
					{
						using (IEnumerator<StarSourceContribution> enumerator = ((IEnumerable<StarSourceContribution>)(list)).OrderBy((Func<StarSourceContribution, int>)(func)).GetEnumerator())
						{
							while (true)
							{
								IL_0ae3:
								num = 8;
								while (true)
								{
									switch (num)
									{
									case 0:
										stringBuilder.Append((char)(43));
										goto IL_0a64;
									case 4:
										stringBuilder.Append(" · ").Append(BoardViewItem.StarTipsSourceName((StarSourceContribution)(current))).Append((char)32);
										if (current.Delta > ExprUtility.Multiply((-1691519837), (0)))
										{
											num = 0;
											continue;
										}
										goto IL_0a64;
									case 2:
										if (current.Delta != 0)
										{
											num = 4;
											continue;
										}
										break;
									case 3:
										stringBuilder.Append(current.Delta);
										break;
									case 8:
										if (!enumerator.MoveNext())
										{
											goto end_IL_09bb;
										}
										num = 5;
										continue;
									case 1:
										if ((current.SourcePosition) == (chessStarTrace.Position))
										{
											num = 7;
											continue;
										}
										goto IL_0a58;
									default:
										current = enumerator.Current;
										if (current.Kind == StarSourceKind.Card)
										{
											num = 6;
											continue;
										}
										goto IL_0a58;
									case 6:
										if (current.SourceID == chessStarTrace.ChessID)
										{
											num = 1;
											continue;
										}
										goto IL_0a58;
									case 7:
										{
											num2 += current.Delta;
											break;
										}
										IL_0a58:
										num = 2;
										continue;
										IL_0a64:
										num = 3;
										continue;
									}
									goto IL_0ae3;
									continue;
									end_IL_09bb:
									break;
								}
								break;
							}
						}
						num = 3;
						goto IL_0b57;
					}
					IL_090c:
					func4 = func3;
					orderedEnumerable2 = orderedEnumerable;
					num = 18;
					continue;
					IL_092e:
					func9 = func5;
					enumerable3 = enumerable2;
					obj2 = obj;
					num = 9;
					continue;
					IL_096a:
					obj5 = text;
					textMeshProUGUI4 = textMeshProUGUI;
					num = 24;
					continue;
					IL_0503:
					num = 10;
					continue;
					IL_0c9f:
					num = 2;
					goto IL_0b57;
					IL_0b57:
					while (true)
					{
						switch (num)
						{
						case 5:
							goto IL_0bfd;
						case 0:
							goto IL_0c1d;
						case 2:
							goto IL_0c41;
						case 4:
							((GameObject)(((UnityEngine.Component)(starTipsRows[num5])).gameObject)).SetActive((((byte)(0))) != 0);
							num5 = ExprUtility.Add((num5), (1));
							goto IL_0cb7;
						case 1:
							num5 = num4;
							goto IL_0cb7;
						case 6:
							{
								((BoardViewItem)(this)).FitStarTips((RectTransform)(rectTransform), (RectTransform)(rectTransform2), (num4));
								return;
							}
							IL_0cb7:
							num = 5;
							continue;
						}
						break;
						IL_0c41:
						if (num3 >= num4)
						{
							num = 1;
							continue;
						}
						goto IL_031a;
						IL_0bfd:
						num = ((num5 < starTipsRows.Count) ? 4 : 6);
					}
					((TMP_Text)(((BoardStarTipsRow)(boardStarTipsRow)).Sources)).SetText((string)(stringBuilder.Insert(0, ZString.Format((string)(Lang.GetText((600018), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0)), (string)($"{num2:+0;-0;+0}"))).ToString()), (((byte)(1))) != 0);
					goto IL_0ccf;
					IL_031a:
					num = 20;
					continue;
					IL_0940:
					obj6 = text3;
					num = 2;
					continue;
					IL_0c1d:
					num3 = ExprUtility.Add((num3), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_0c9f;
					IL_08ec:
					func2 = func10;
					enumerable = enumerable4;
					num = 23;
					continue;
					IL_08cc:
					func8 = func7;
					list5 = list4;
					num = 6;
					continue;
					IL_087c:
					func12 = func11;
					list12 = list11;
					obj4 = obj3;
					reference2 = ref reference;
					list10 = list9;
					list8 = list7;
					num = 14;
					continue;
					IL_0ccf:
					num = 0;
					goto IL_0b57;
					IL_052f:
					num = 21;
					continue;
					IL_08a8:
					action = action2;
					func6 = func13;
					list3 = list16;
					list2 = list13;
					num = 17;
					continue;
				}
				func = func14;
				list = list18;
				num = 7;
			}
		}

		private unsafe void FitStarTips(RectTransform popup, RectTransform viewport, int cardCount)
		{
			int num = 13;
			float num8 = default;
			float num3 = default;
			Rect rect2 = default;
			ScrollRect scrollRect4 = default;
			ScrollRect scrollRect2 = default;
			GameObject gameObject3 = default;
			LayoutElement layoutElement = default;
			RectTransform rectTransform2 = default;
			Canvas canvas = default;
			float num11 = default;
			float num10 = default;
			bool flag = default;
			GameObject gameObject = default;
			int num4 = default;
			ScrollRect scrollRect = default;
			int num2 = default;
			while (true)
			{
				ScrollRect scrollRect5;
				Rect rect;
				int num6;
				GameObject gameObject2;
				int num12;
				switch (num)
				{
				case 9:
				{
					Vector3 vector9 = ((Transform)(viewport)).InverseTransformVector((((Transform)(popup)).TransformVector((Vector3.right))));
					num8 = ((Vector3*)((nint)(&vector9)))->magnitude;
					vector9 = ((Transform)(viewport)).InverseTransformVector((((Transform)(popup)).TransformVector((Vector3.up))));
					num3 = ((Vector3*)((nint)(&vector9)))->magnitude;
					if (!(((Rect*)((nint)(&rect2)))->width <= 1913848805))
					{
						num = 2;
						break;
					}
					return;
				}
				case 14:
				{
					scrollRect5 = scrollRect4;
					rect = ((RectTransform)(((ScrollRect)(scrollRect2)).content)).rect;
					float num5 = ((Rect*)((nint)(&rect)))->height;
					rect = ((RectTransform)(((ScrollRect)(scrollRect2)).viewport)).rect;
					num6 = ((num5 > ExprUtility.Add((((Rect*)((nint)(&rect)))->height), (755033775))) ? 1 : 0);
					goto IL_055d;
				}
				case 11:
					gameObject2 = gameObject3;
					num12 = ((((LayoutElement)(layoutElement)).preferredHeight > 1913848805) ? 1 : 0);
					goto IL_0531;
				case 12:
					scrollRect5 = scrollRect4;
					num6 = 0;
					goto IL_055d;
				case 5:
					if (!(num8 <= 1913848805))
					{
						num = 8;
						break;
					}
					return;
				case 2:
					if (((Rect*)((nint)(&rect2)))->height <= 1913848805)
					{
						return;
					}
					num = 5;
					break;
				case 0:
					rectTransform2 = ((UnityEngine.Component)(((Canvas)(canvas)).rootCanvas)).transform as RectTransform;
					if ((object)rectTransform2 != null)
					{
						num = 4;
						break;
					}
					goto IL_0202;
				default:
					rect2 = ((RectTransform)(viewport)).rect;
					canvas = ((UnityEngine.Component)(popup)).GetComponentInParent<Canvas>();
					if ((UnityEngine.Object)(canvas) != (UnityEngine.Object)(null))
					{
						num = 0;
						break;
					}
					goto IL_0202;
				case 7:
				{
					float num13 = num11;
					LayoutElement layoutElement2 = layoutElement;
					float num14 = 1913848805;
					float[] array = new float[3];
					array[0] = num10;
					array[ExprUtility.Xor((-2097817526), (-2097817525))] = num13;
					int num15 = 2;
					rect = ((RectTransform)(((ScrollRect)(scrollRect2)).content)).rect;
					array[num15] = ((Rect*)((nint)(&rect)))->height;
					((LayoutElement)(layoutElement2)).preferredHeight = (Mathf.Max((num14), (Mathf.Min((array)))));
					GameObject gameObject4 = ((UnityEngine.Component)(scrollRect2)).gameObject;
					if (flag)
					{
						gameObject3 = gameObject4;
						num = 11;
					}
					else
					{
						gameObject3 = gameObject4;
						num = 3;
					}
					break;
				}
				case 3:
					gameObject2 = gameObject3;
					num12 = 0;
					goto IL_0531;
				case 8:
					if (num3 <= 1913848805)
					{
						return;
					}
					num = 1;
					break;
				case 4:
				{
					RectTransform rectTransform = rectTransform2;
					rect = ((RectTransform)(rectTransform2)).rect;
					Vector3 vector7 = ((Transform)(viewport)).InverseTransformPoint((((Transform)(rectTransform)).TransformPoint(((Vector3)(((Rect*)((nint)(&rect)))->min)))));
					RectTransform rectTransform3 = rectTransform2;
					rect = ((RectTransform)(rectTransform2)).rect;
					Vector3 vector8 = ((Transform)(viewport)).InverseTransformPoint((((Transform)(rectTransform3)).TransformPoint(((Vector3)(((Rect*)((nint)(&rect)))->max)))));
					((Rect*)((nint)(&rect2)))->min = (Vector2.Max((((Rect*)((nint)(&rect2)))->min), ((Vector2)(vector7))));
					((Rect*)((nint)(&rect2)))->max = (Vector2.Min((((Rect*)((nint)(&rect2)))->max), ((Vector2)(vector8))));
					goto IL_0202;
				}
				case 1:
				{
					float num7 = Mathf.Max((1908845755), (Mathf.Min((starTipsWidth), (ExprUtility.Divide((((Rect*)((nint)(&rect2)))->width - -1992317619), (num8))))));
					((RectTransform)(popup)).SetSizeWithCurrentAnchors((RectTransform.Axis)(ExprUtility.Multiply((-1691519837), (0))), (num7));
					scrollRect2 = ((BoardViewItemBase)(this)).u_ComStarBreakdownScrollRect;
					layoutElement = ((BoardViewItemBase)(this)).u_ComStarBreakdownLayoutElement;
					flag = cardCount > 0;
					((GameObject)(((UnityEngine.Component)(scrollRect2)).gameObject)).SetActive(((flag ? ((byte)1) : ((byte)0))) != 0);
					((LayoutElement)(layoutElement)).preferredHeight = (1913848805);
					LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)(popup));
					float num9 = (((Rect*)((nint)(&rect2)))->height - -1992317619) / num3 - -21897952;
					rect = ((RectTransform)(popup)).rect;
					num10 = num9 - ((Rect*)((nint)(&rect)))->height;
					num11 = ((cardCount <= 8) ? -753627653 : -809928008);
					num = 7;
					break;
				}
				case 10:
				{
					((GameObject)(gameObject)).SetActive((((byte)num4)) != 0);
					LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)(popup));
					ScrollRect scrollRect3 = scrollRect2;
					if (((GameObject)(((UnityEngine.Component)(scrollRect2)).gameObject)).activeSelf)
					{
						scrollRect4 = scrollRect3;
						num = 14;
					}
					else
					{
						scrollRect4 = scrollRect3;
						num = 12;
					}
					break;
				}
				case 6:
					{
						((ScrollRect)(scrollRect)).vertical = (((byte)num2)) != 0;
						Canvas.ForceUpdateCanvases();
						((ScrollRect)(scrollRect2)).StopMovement();
						((RectTransform)(((ScrollRect)(scrollRect2)).content)).anchoredPosition = (Vector2.zero);
						rect = ((RectTransform)(popup)).rect;
						Vector2 vector = (Vector2)(((Transform)(viewport)).InverseTransformPoint((((Transform)(popup)).TransformPoint(((Vector3)(((Rect*)((nint)(&rect)))->min))))));
						rect = ((RectTransform)(popup)).rect;
						Vector2 vector2 = (Vector2)(((Transform)(viewport)).InverseTransformPoint((((Transform)(popup)).TransformPoint(((Vector3)(((Rect*)((nint)(&rect)))->max))))));
						Vector2 vector3 = new Vector2(Mathf.Min((Mathf.Max((1913848805), (ExprUtility.Subtract((ExprUtility.Add((((Rect*)((nint)(&rect2)))->xMin), (1270270880))), (vector.x))))), (((Rect*)((nint)(&rect2)))->xMax - 1270270880 - vector2.x)), Mathf.Min((Mathf.Max((1913848805), (((Rect*)((nint)(&rect2)))->yMin + 1270270880 - vector.y))), (ExprUtility.Subtract((((Rect*)((nint)(&rect2)))->yMax - 1270270880 - -21897952 * num3), (vector2.y)))));
						Rect rect3 = ((RectTransform)(viewport)).rect;
						Vector2 vector4 = (((Vector2)(((Transform)(viewport)).InverseTransformPoint((((Transform)(popup)).position)))) + (vector3)) - (starTipsHomePosition);
						Vector2 vector5 = new Vector2((vector4.x - ((Rect*)((nint)(&rect3)))->xMin) / ((Rect*)((nint)(&rect3)))->width, (vector4.y - ((Rect*)((nint)(&rect3)))->yMin) / ((Rect*)((nint)(&rect3)))->height);
						Vector2 vector6;
						((RectTransform)(popup)).anchorMax = (vector6 = vector5);
						((RectTransform)(popup)).anchorMin = (vector6);
						((RectTransform)(popup)).anchoredPosition = (starTipsHomePosition);
						return;
					}
					IL_0202:
					num = 9;
					break;
					IL_055d:
					num2 = num6;
					scrollRect = scrollRect5;
					num = 6;
					break;
					IL_0531:
					num4 = num12;
					gameObject = gameObject2;
					num = 10;
					break;
				}
			}
		}

		private static string StarTipsAgainstIcon(cfg.Board.CChess card)
		{
			switch (0)
			{
			default:
			{
				List<cfg.Board.CChessTag>.Enumerator enumerator = ((cfg.Board.CChess)(card)).Tags.GetEnumerator();
				try
				{
					cfg.Board.EChessTag eChessTag = default;
					cfg.Board.CChessTag current = default;
					while (true)
					{
						IL_010e:
						int num = 3;
						while (true)
						{
							switch (num)
							{
							case 1:
								if (eChessTag != (cfg.Board.EChessTag)3)
								{
									num = 2;
									continue;
								}
								goto IL_0126;
							case 2:
								if (eChessTag != (cfg.Board.EChessTag)(4))
								{
									goto IL_010e;
								}
								goto IL_0126;
							default:
								current = enumerator.Current;
								eChessTag = ((cfg.Board.CChessTag)(current)).Tag;
								if (eChessTag != (cfg.Board.EChessTag)ExprUtility.Xor((-2097817526), (-2097817525)))
								{
									num = 0;
									continue;
								}
								goto IL_0126;
							case 0:
								if (eChessTag != (cfg.Board.EChessTag)2)
								{
									num = 1;
									continue;
								}
								goto IL_0126;
							case 4:
								return ((cfg.Board.CChessTagConf)(((cfg.Board.TbChessTagConf)(((Tables)(CfgManager.tables)).TbChessTagConf)).Get((cfg.Board.EChessTag)((int)((cfg.Board.CChessTag)(current)).Tag)))).BG;
							case 3:
								{
									if (enumerator.MoveNext())
									{
										num = 5;
										continue;
									}
									break;
								}
								IL_0126:
								num = 4;
								continue;
							}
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
				return null;
			}
			}
		}

		private static string StarTipsCardName(cfg.Board.CChess card)
		{
			return BoardViewItem.StarTipsQualityName((string)(((cfg.Board.CChess)(card)).Name), (cfg.Board.ERarityType)((int)((cfg.Board.CChess)(card)).Rarity));
		}

		private static string StarTipsSourceName(StarSourceContribution source)
		{
			int num = 3;
			StarSourceKind kind = default;
			string result = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					<PrivateImplementationDetails>.ThrowSwitchExpressionException((kind));
					return result;
				case 1:
					return BoardViewItem.StarTipsCardName((cfg.Board.CChess)(((cfg.Board.TbChess)(((Tables)(CfgManager.tables)).TbChess)).Get((source.SourceID))));
				case 0:
					return BoardViewItem.StarTipsFeatureName((source.SourceID));
				case 4:
					return ((cfg.Board.CCellBuff)(((cfg.Board.TbCellBuff)(((Tables)(CfgManager.tables)).TbCellBuff)).Get((cfg.Board.ECellBuff)(source.SourceID)))).Name;
				}
				kind = source.Kind;
				num = kind switch
				{
					StarSourceKind.Feature => 0, 
					StarSourceKind.Cell => 4, 
					StarSourceKind.Card => 1, 
					_ => 2, 
				};
			}
		}

		private static string StarTipsFeatureName(int id)
		{
			CFeature cFeature = ((TBFeature)(((Tables)(CfgManager.tables)).TBFeature)).Get((id));
			return BoardViewItem.StarTipsQualityName((string)(((CFeature)(cFeature)).Name), (cfg.Board.ERarityType)((int)((CFeature)(cFeature)).Rarity));
		}

		private unsafe static string StarTipsQualityName(string name, cfg.Board.ERarityType rarity)
		{
			Color color = default;
			UnityEngine.ColorUtility.TryParseHtmlString((string)(((CRarityColor)(((TbRarityColor)(((Tables)(CfgManager.tables)).TbRarityColor)).Get((cfg.Board.ERarityType)((int)rarity)))).TextColor), out color);
			string[] array = new string[5];
			array[ExprUtility.Multiply((-1691519837), (0))] = "<color=#";
			array[1] = UnityEngine.ColorUtility.ToHtmlStringRGBA((color));
			array[2] = ">";
			array[3] = name;
			array[ExprUtility.Add((2018297415), (-2018297411))] = "</color>";
			return string.Concat(array);
		}

		public void CloseStarTips()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (!bShowStarTips)
					{
						return;
					}
					break;
				case 1:
					bShowStarTips = (byte)(0) != 0;
					((ETTask)(((BoardViewItem)(this)).ASyncCloseStarTips())).Coroutine();
					return;
				}
				num = 1;
			}
		}

		[AsyncStateMachine(typeof(<ASyncCloseStarTips>d__60))]
		public unsafe ETTask ASyncCloseStarTips()
		{
			<ASyncCloseStarTips>d__60 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void ResetStarTips()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
				{
					bShowStarTips = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					RectTransform rectTransform = ((BoardViewItemBase)(this)).u_ComTips_HlepDetailRectTransform;
					((GameObject)(((UnityEngine.Component)(rectTransform)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					((Transform)(rectTransform)).SetParent((Transform)(starTipsHome), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					Vector2 vector;
					((RectTransform)(rectTransform)).anchorMax = (vector = starTipsHomeAnchor);
					((RectTransform)(rectTransform)).anchorMin = (vector);
					((RectTransform)(rectTransform)).anchoredPosition = (starTipsHomePosition);
					((Transform)(rectTransform)).localScale = (starTipsHomeScale);
					((GameObject)(((UnityEngine.Component)(tipsRootBtn)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					((UnityEngine.Events.UnityEvent)(((Button)(tipsRootBtn)).onClick)).RemoveListener((UnityAction)(new UnityAction(CloseStarTips)));
					if ((UnityEngine.Object)(tipsStyleMask) != (UnityEngine.Object)(null))
					{
						break;
					}
					return;
				}
				case 0:
					((Behaviour)(tipsStyleMask)).enabled = (((byte)(1))) != 0;
					return;
				}
				num = 0;
			}
		}

		public void OnOpenUnlockTips()
		{
			((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30061), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (GameObject)(null), (-1));
			bShowUnlockTips = (byte)(1) != 0;
			((GameObject)(((UnityEngine.Component)(((BoardViewItemBase)(this)).u_ComCoreUnlockRootRectTransform)).gameObject)).SetActive((((byte)(1))) != 0);
			((Animator)(((BoardViewItemBase)(this)).u_ComCoreUnlockRootAnimator)).PlayAndWaitAnimationEnd((Animator.StringToHash((string)("UI_BoardViewItem_CoreUnlockRoot_Show"))), (1913848805), (1908845755), (ExprUtility.Multiply((-1691519837), (0))));
			((Transform)(((GameObject)(((UnityEngine.Component)(((BoardViewItemBase)(this)).u_ComCoreUnlockRootRectTransform)).gameObject)).transform)).SetParent((Transform)(((UnityEngine.Component)(tipsRootBtn)).transform));
			((GameObject)(((UnityEngine.Component)(tipsRootBtn)).gameObject)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
			((UnityEventBase)(((Button)(tipsRootBtn)).onClick)).RemoveAllListeners();
			((UnityEngine.Events.UnityEvent)(((Button)(tipsRootBtn)).onClick)).AddListener((UnityAction)(new UnityAction(OnCloseUnlockTips)));
			((Behaviour)(tipsStyleMask)).enabled = (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0;
		}

		public void OnCloseUnlockTips()
		{
			bShowUnlockTips = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			((ETTask)(((BoardViewItem)(this)).ASyncOnCloseUnlockTips())).Coroutine();
		}

		[AsyncStateMachine(typeof(<ASyncOnCloseUnlockTips>d__65))]
		public unsafe ETTask ASyncOnCloseUnlockTips()
		{
			<ASyncOnCloseUnlockTips>d__65 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public void ChangeSelectedIdx(int idx)
		{
			BoardData boardData = curBoardData;
			TraceRt.ViewEnter((29233887));
			((BoardData)(boardData)).FreashSaveData();
			TraceRt.ViewExit();
			TeamSaveData teamSaveData = curSaveData;
			TraceRt.ViewEnter((ExprUtility.Multiply((-1105019859), (1624206498))));
			((TeamSaveData)(teamSaveData)).ChangeSelectIdx((idx));
			TraceRt.ViewExit();
			SkillBoard skillBoard = ((BoardViewItemBase)(this)).u_ComBoardSkillBoard;
			TeamSaveData teamSaveData2 = curSaveData;
			VGame.Battle.Model.TeamExtraBuildData teamExtraBuildData = extraData;
			BoardData boardData2 = curBoardData;
			TraceRt.ViewEnter((391867984));
			BoardData boardData3 = ((TeamSaveData)(teamSaveData2)).GetCurBoardData((VGame.Battle.Model.TeamExtraBuildData)(teamExtraBuildData), (BoardData)(boardData2));
			TraceRt.ViewExit();
			((SkillBoard)(skillBoard)).LoadData((BoardData)(boardData3), (VGame.Battle.Model.TeamExtraBuildData)(extraData));
			cfg.Board.CBoard cBoard = ((cfg.Board.TbBoard)(((Tables)(CfgManager.tables)).TbBoard)).GetOrDefault((curBoardData.BoardID));
			((TMP_Text)(((BoardViewItemBase)(this)).u_ComTxt_BoardNameTextMeshProUGUI)).SetText((string)(((cfg.Board.CBoard)(cBoard)).BoardDisplayName), (((byte)(1))) != 0);
		}

		public void SaveCurBoard()
		{
						goto __obf_state_911_default;
			__obf_state_911_default:
				{
					BoardData boardData = curBoardData;
					TraceRt.ViewEnter((336848971));
					((BoardData)(boardData)).FreashSaveData();
					TraceRt.ViewExit();
					TeamSaveData teamSaveData3 = curSaveData;
					TraceRt.ViewEnter((219843681));
					((TeamSaveData)(teamSaveData3)).SaveData();
					TraceRt.ViewExit();
					if (teamId != 0)
					{
						goto __obf_state_911_1;
					}
					goto IL_00cf;
				}
			__obf_state_911_1:
				{
					Scene scene = ((Scene)(YIUIComponent.ClientScene)).CurrentScene();
					int num2 = teamId;
					TeamSaveData teamSaveData2 = curSaveData;
					int num3 = 1;
					TraceRt.ViewEnter((453627024));
					BattleAPI.ApplyTeamData((Scene)(scene), (num2), (TeamSaveData)(teamSaveData2), (EBattleTeamApply)(((byte)num3)));
					TraceRt.ViewExit();
					goto IL_00cf;
				}
			__obf_state_911_0:
				{
					TeamSaveData saveData_BackUp = SaveData_BackUp;
					TeamSaveData teamSaveData = curSaveData;
					TraceRt.ViewEnter((ExprUtility.Multiply((1851833051), (265502755))));
					((TeamSaveData)(saveData_BackUp)).CopyFrom((TeamSaveData)(teamSaveData));
					TraceRt.ViewExit();
					return;
				}
			IL_00cf:
				goto __obf_state_911_0;


		}

		public unsafe bool CheckBoardData()
		{
			int num = 2;
			cfg.ip_character.CIPCharacter cIPCharacter = default;
			object obj2 = default;
			while (true)
			{
				string text;
				switch (num)
				{
				case 0:
				{
					int num4 = 1;
					int num5 = 0;
					TraceRt.ViewEnter((434757996));
					UIHelper.ShowTips((string)("至少需要一个上场角色"), (TipsMode)(num4), (num5));
					TraceRt.ViewExit();
					return (byte)(0) != 0;
				}
				case 3:
					if (!((BoardData)(curBoardData)).CheckCharactersForceOnStage((VGame.Battle.Model.TeamExtraBuildData)(extraData), out cIPCharacter))
					{
						if (cIPCharacter != null)
						{
							num = 5;
							break;
						}
						text = "不符合强制上场要求";
						goto IL_0175;
					}
					num = 1;
					break;
				case 5:
					text = ZString.Format((string)(Lang.GetText((ExprUtility.Xor((2126852460), (2126913599))), (((byte)(0))) != 0)), (string)(((cfg.ip_character.CIPCharacter)(cIPCharacter)).Name));
					goto IL_0175;
				default:
					num = ((((BoardData)(curBoardData)).GetChessCntOnBoard() == 0) ? 0 : 3);
					break;
				case 4:
				{
					object obj = obj2;
					int num2 = 1;
					int num3 = 0;
					TraceRt.ViewEnter((193132845));
					UIHelper.ShowTips((string)(obj), (TipsMode)(num2), (num3));
					TraceRt.ViewExit();
					return (byte)(0) != 0;
				}
				case 1:
					{
						return (byte)(1) != 0;
					}
					IL_0175:
					obj2 = text;
					num = 4;
					break;
				}
			}
		}

		public void RebuildBoard(bool bShowChangeAnime)
		{
			((SkillBoard)(((BoardViewItemBase)(this)).u_ComBoardSkillBoard)).RebuildBoard(((bShowChangeAnime ? ((byte)1) : ((byte)0))) != 0);
		}

		public void OnBoardStarChanged(int delta)
		{
			int num = ((delta != 0) ? 2 : 3);
			while (true)
			{
				switch (num)
				{
				case 2:
					num = ((delta > 0) ? 0 : 1);
					break;
				default:
					((GameObject)(((UnityEngine.Component)(((BoardViewItemBase)(this)).u_ComTxt_StarNum_AddTextMeshProUGUI)).gameObject)).SetActive((((byte)(0))) != 0);
					((GameObject)(((UnityEngine.Component)(((BoardViewItemBase)(this)).u_ComTxt_StarNum_ReduceTextMeshProUGUI)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					return;
				case 0:
					((GameObject)(((UnityEngine.Component)(((BoardViewItemBase)(this)).u_ComTxt_StarNum_AddTextMeshProUGUI)).gameObject)).SetActive((((byte)(1))) != 0);
					((GameObject)(((UnityEngine.Component)(((BoardViewItemBase)(this)).u_ComTxt_StarNum_ReduceTextMeshProUGUI)).gameObject)).SetActive((((byte)(0))) != 0);
					((TMP_Text)(((BoardViewItemBase)(this)).u_ComTxt_StarNum_AddTextMeshProUGUI)).SetText((string)(ZString.Format((string)("+{0}"), (delta))), (((byte)(1))) != 0);
					return;
				case 1:
					((GameObject)(((UnityEngine.Component)(((BoardViewItemBase)(this)).u_ComTxt_StarNum_AddTextMeshProUGUI)).gameObject)).SetActive((((byte)(0))) != 0);
					((GameObject)(((UnityEngine.Component)(((BoardViewItemBase)(this)).u_ComTxt_StarNum_ReduceTextMeshProUGUI)).gameObject)).SetActive((((byte)(1))) != 0);
					((TMP_Text)(((BoardViewItemBase)(this)).u_ComTxt_StarNum_ReduceTextMeshProUGUI)).SetText((string)(ZString.Format((string)("{0}"), (delta))), (((byte)(1))) != 0);
					return;
				}
			}
		}

		public void OnBoardChessFreshed(bool bShowChangeAnime)
		{
			if (ClientSceneManagerComponent.Instance != null && YIUIComponent.ClientScene != null)
			{
				switch (0)
				{
				}
				((ETTask)(((BoardViewItem)(this)).BuildTask(((bShowChangeAnime ? ((byte)1) : ((byte)0))) != 0))).Coroutine();
			}
		}

		private void RefreshCellUnlockAvailability(List<int> unlockThresholds, int totalPerception)
		{
			switch (0)
			{
			}
			int num = 0;
			List<int>.Enumerator enumerator = unlockThresholds.GetEnumerator();
			try
			{
				while (true)
				{
					IL_0082:
					int num2 = 2;
					while (true)
					{
						switch (num2)
						{
						case 2:
							if (!enumerator.MoveNext())
							{
								goto end_IL_0035;
							}
							num2 = 0;
							continue;
						default:
							if (enumerator.Current <= totalPerception)
							{
								num2 = 1;
								continue;
							}
							break;
						case 1:
							num += 1;
							break;
						}
						goto IL_0082;
						continue;
						end_IL_0035:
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
			num = Math.Clamp(num - curBoardData.ReleaseList.Count, 0, ((BoardData)(curBoardData)).GetRemainingLockedCellCnt());
			((TMP_Text)(((BoardViewItemBase)(this)).u_ComTxt_UnlockNumTextMeshProUGUI)).SetText((num));
			((SkillBoard)(((BoardViewItemBase)(this)).u_ComBoardSkillBoard)).SetCellUnlockAvailability((((num > 0) ? ((byte)1) : ((byte)0))) != 0);
		}

		[AsyncStateMachine(typeof(<DelaySetStarNum>d__74))]
		private unsafe ETTask DelaySetStarNum()
		{
			<DelaySetStarNum>d__74 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<BuildTask>d__75))]
		public unsafe ETTask BuildTask(bool bShowChangeAnime)
		{
			<BuildTask>d__75 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.bShowChangeAnime = bShowChangeAnime;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public void OnBackUpChessCntChange()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					((ChessBackUp)(backUpView)).FreshBackUpList(((bInOpen ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
				if (backUpView != null)
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		public void OnClickCleanCellBtn()
		{
			int num = 3;
			NewbieGuideComponent newbieGuideComponent = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num = 1;
					continue;
				case 0:
					((NewbieGuideComponent)(newbieGuideComponent)).FireWait((string)("ClickReset_3014001"));
					goto case 2;
				case 1:
					((ETTask)(((BoardViewItem)(this)).StartReqCleanCell())).Coroutine();
					return;
				}
				((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30061), (HashSet<ulong>)(null), ((ulong)ExprUtility.Multiply((-1691519837), (0))), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (GameObject)(null), (-1));
				NewbieGuideComponent newbieGuideComponent2 = ((Entity)(YIUIComponent.ClientScene)).NewbieGuideComp();
				if (newbieGuideComponent2 == null)
				{
					newbieGuideComponent = newbieGuideComponent2;
					num = 2;
				}
				else
				{
					newbieGuideComponent = newbieGuideComponent2;
					num = 0;
				}
			}
		}

		[AsyncStateMachine(typeof(<StartReqCleanCell>d__78))]
		public unsafe ETTask StartReqCleanCell()
		{
			<StartReqCleanCell>d__78 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public void CleanCallBack(CommonPopupCallbackData messageBoxCallbackData)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					((BoardViewItem)(this)).CleanCell();
					return;
				}
				if (messageBoxCallbackData.style == (MessageBoxStyle)(1))
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		public bool HasChange()
		{
						goto __obf_state_912_default;
			__obf_state_912_3:
				return ((TeamSaveData)(curSaveData)).HasDiff((TeamSaveData)(SaveData_BackUp), (((byte)(1))) != 0, (((byte)(0))) != 0);
			__obf_state_912_2:
				if (!((BoardData)(((BoardViewItemBase)(this)).u_ComBoardSkillBoard.boardData)).HasChange((((byte)(0))) != 0))
				{
					goto __obf_state_912_3;
				}
				goto IL_00a8;
			__obf_state_912_default:
				if (((BoardViewItemBase)(this)).u_ComBoardSkillBoard.sellList.Count == 0)
				{
					goto __obf_state_912_2;
				}
				goto IL_00a8;
			__obf_state_912_1:
				{
					return (byte)(1) != 0;
				}
			IL_00a8:
				goto __obf_state_912_1;


		}

		public bool HasDiffData()
		{
						goto __obf_state_913_default;
			__obf_state_913_default:
				if (((BoardViewItemBase)(this)).u_ComBoardSkillBoard.sellList.Count == 0)
				{
					goto __obf_state_913_3;
				}
				goto IL_0068;
			__obf_state_913_3:
				if (!((BoardData)(((BoardViewItemBase)(this)).u_ComBoardSkillBoard.boardData)).HasChange((((byte)(0))) != 0))
				{
					goto __obf_state_913_0;
				}
				goto IL_0068;
			__obf_state_913_0:
				return ((TeamSaveData)(curSaveData)).HasDiff((TeamSaveData)(SaveData_BackUp), (((byte)(0))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
			__obf_state_913_2:
				{
					return (byte)(1) != 0;
				}
			IL_0068:
				goto __obf_state_913_2;


		}

		public void ResetBoardData(bool bFresh = true)
		{
			int num = 1;
			int boardIdx = default;
			while (true)
			{
				switch (num)
				{
				default:
				{
					boardIdx = ((BoardViewItemBase)(this)).u_ComBoardSkillBoard.boardData.BoardIdx;
					TeamSaveData teamSaveData2 = curSaveData;
					TeamSaveData saveData_BackUp = SaveData_BackUp;
					TraceRt.ViewEnter((271346128));
					((TeamSaveData)(teamSaveData2)).CopyFrom((TeamSaveData)(saveData_BackUp));
					TraceRt.ViewExit();
					if (bFresh)
					{
						break;
					}
					return;
				}
				case 0:
				{
					TeamSaveData teamSaveData = curSaveData;
					int num2 = boardIdx;
					TraceRt.ViewEnter((416356513));
					((TeamSaveData)(teamSaveData)).ChangeSelectIdx((num2));
					TraceRt.ViewExit();
					((BoardViewItem)(this)).FreshCurBoard();
					return;
				}
				}
				num = 0;
			}
		}

		public void CleanCell()
		{
			TeamSaveData teamSaveData = curSaveData;
			int boardIdx = ((BoardViewItemBase)(this)).u_ComBoardSkillBoard.boardData.BoardIdx;
			VGame.Battle.Model.TeamExtraBuildData teamExtraBuildData = extraData;
			TraceRt.ViewEnter((309787702));
			((TeamSaveData)(teamSaveData)).ReInitBoard((boardIdx), (VGame.Battle.Model.TeamExtraBuildData)(teamExtraBuildData));
			TraceRt.ViewExit();
			((BoardViewItem)(this)).FreshCurBoard();
		}

		public void FreshCurBoard()
		{
			SkillBoard skillBoard = ((BoardViewItemBase)(this)).u_ComBoardSkillBoard;
			TeamSaveData teamSaveData = curSaveData;
			VGame.Battle.Model.TeamExtraBuildData teamExtraBuildData = extraData;
			BoardData boardData = curBoardData;
			TraceRt.ViewEnter((430717092));
			BoardData boardData2 = ((TeamSaveData)(teamSaveData)).GetCurBoardData((VGame.Battle.Model.TeamExtraBuildData)(teamExtraBuildData), (BoardData)(boardData));
			TraceRt.ViewExit();
			((SkillBoard)(skillBoard)).LoadData((BoardData)(boardData2), (VGame.Battle.Model.TeamExtraBuildData)(extraData));
		}

		public void onClickLockCell(Vector2_Int pos)
		{
			int num = 3;
			Scene scene = default;
			NewbieGuideComponent newbieGuideComponent = default;
			while (true)
			{
				switch (num)
				{
				case 1:
				{
					NewbieGuideComponent newbieGuideComponent2 = ((Entity)(scene)).NewbieGuideComp();
					if (newbieGuideComponent2 == null)
					{
						newbieGuideComponent = newbieGuideComponent2;
						num = 5;
					}
					else
					{
						newbieGuideComponent = newbieGuideComponent2;
						num = 0;
					}
					continue;
				}
				case 0:
					((NewbieGuideComponent)(newbieGuideComponent)).FireWait((string)("ClickBoardCell"));
					goto case 2;
				case 2:
				case 5:
					num = 4;
					continue;
				case 4:
					((ETTask)(((BoardViewItem)(this)).StartReqUnlockCell((pos)))).Coroutine();
					return;
				}
				((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30061), (HashSet<ulong>)(null), ((ulong)ExprUtility.Multiply((-1691519837), (0))), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (GameObject)(null), (-1));
				Scene clientScene = YIUIComponent.ClientScene;
				if (clientScene == null)
				{
					scene = clientScene;
					num = 2;
				}
				else
				{
					scene = clientScene;
					num = 1;
				}
			}
		}

		[AsyncStateMachine(typeof(<StartReqUnlockCell>d__86))]
		public unsafe ETTask StartReqUnlockCell(Vector2_Int pos)
		{
			<StartReqUnlockCell>d__86 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.pos = pos;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public string GetPopUpContent(int cost, int total)
		{
			int num = 6;
			string text = default;
			Scene scene = default;
			ReflectionCardShopComponent reflectionCardShopComponent = default;
			object obj2 = default;
			int num5 = default;
			int num3 = default;
			while (true)
			{
				int num2;
				int num4;
				object obj;
				switch (num)
				{
				default:
				{
					text = string.Empty;
					Scene clientScene = YIUIComponent.ClientScene;
					if (clientScene == null)
					{
						scene = clientScene;
						num = 3;
					}
					else
					{
						scene = clientScene;
						num = 7;
					}
					break;
				}
				case 1:
					reflectionCardShopComponent = (ReflectionCardShopComponent)obj2;
					num = ((reflectionCardShopComponent != null) ? 4 : 9);
					break;
				case 4:
					num2 = ((((ReflectionCardShopComponent)(reflectionCardShopComponent)).GetShopType() == (EReflectionCardShopType)2) ? 1 : 0);
					goto IL_01a0;
				case 10:
					text = ZString.Format((string)(Lang.GetText((num5), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0)), (cost), (total));
					goto IL_003a;
				case 5:
					num4 = 0x7D483007 ^ 2102176707;
					goto IL_01ad;
				case 0:
				{
					bool flag = (byte)num3 != 0;
					if (cost <= total)
					{
						num = 2;
						break;
					}
					if (!flag)
					{
						num4 = 300176;
						goto IL_01ad;
					}
					num = 5;
					break;
				}
				case 2:
					text = ZString.Format((string)(Lang.GetText((ExprUtility.Xor((-1803763192), (-1804052857))), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0)), (cost), (total));
					goto IL_003a;
				case 9:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_01a0;
				case 3:
					obj = null;
					goto IL_0193;
				case 7:
					obj = ((Entity)(scene)).ReflectionCardShopComp();
					goto IL_0193;
				case 8:
					{
						return ((string)(text)).ToStyle((ETextStyle)(2), (((byte)(0))) != 0);
					}
					IL_0193:
					obj2 = obj;
					num = 1;
					break;
					IL_01a0:
					num3 = num2;
					num = 0;
					break;
					IL_01ad:
					num5 = num4;
					num = 10;
					break;
					IL_003a:
					num = 8;
					break;
				}
			}
		}

		public void UnLockCallBack(CommonPopupCallbackData messageBoxCallbackData, Vector2_Int pos)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (messageBoxCallbackData.style == (MessageBoxStyle)(1))
					{
						break;
					}
					return;
				case 1:
					((BoardViewItem)(this)).UnlockCell((pos));
					return;
				}
				num = 1;
			}
		}

		public void UnlockCell(Vector2_Int pos)
		{
			int num = 4;
			Scene scene = default;
			EventDispatcherComponent eventDispatcherComponent = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					return;
				case 0:
				{
					EventDispatcherComponent eventDispatcherComponent2 = ((Entity)(scene)).GetComponent<EventDispatcherComponent>();
					if (eventDispatcherComponent2 == null)
					{
						eventDispatcherComponent = eventDispatcherComponent2;
						num = 3;
					}
					else
					{
						eventDispatcherComponent = eventDispatcherComponent2;
						num = 2;
					}
					continue;
				}
				case 1:
					return;
				case 2:
					((EventDispatcherComponent)(eventDispatcherComponent)).FireEvent((default));
					return;
				}
				((SkillBoard)(((BoardViewItemBase)(this)).u_ComBoardSkillBoard)).UnLockCell((pos));
				Scene clientScene = YIUIComponent.ClientScene;
				if (clientScene == null)
				{
					scene = clientScene;
					num = 1;
				}
				else
				{
					scene = clientScene;
					num = 0;
				}
			}
		}

		private bool IsSkipUnlockPopup()
		{
			int num = 2;
			LocalStorageComponent localStorageComponent = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return ((LocalStorageComponent)(localStorageComponent)).GetIntAccountPref((string)("SkipUnlockMsgBox"), (ExprUtility.Multiply((-1691519837), (0)))) > 0;
				case 0:
					return (byte)(0) != 0;
				}
				localStorageComponent = ((Entity)(YIUIComponent.ClientScene)).LocalStorageComp();
				num = ((localStorageComponent != null) ? 1 : 0);
			}
		}

		public void FreshCharacterChessIdx(Dictionary<int, int> idxDic)
		{
			((SkillBoard)(((BoardViewItemBase)(this)).u_ComBoardSkillBoard)).FreshCharacterChessIdx((Dictionary<int, int>)(idxDic));
		}

		private void FlashMemberIcons()
		{
			int num = 1;
			Tween tween = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num = 2;
					continue;
				case 3:
					((Tween)(tween)).Kill((((byte)(0))) != 0);
					goto case 0;
				case 2:
					memberIconFlash = ((Tweener)(((Tweener)(((Tweener)(DOVirtual.Float((1908845755), (-300083321), (1414372032), (TweenCallback<float>)(new TweenCallback<float>(SetMemberIconFlashAlpha))))).SetLoops((6), (LoopType)(1)))).SetUpdate((((byte)(1))) != 0))).OnKill((TweenCallback)((TweenCallback)(() =>
					{
						((BoardViewItem)(this)).SetMemberIconFlashAlpha((1908845755));
						memberIconFlash = null;
					})));
					return;
				}
				Tween tween2 = memberIconFlash;
				if (tween2 == null)
				{
					tween = tween2;
					num = 0;
				}
				else
				{
					tween = tween2;
					num = 3;
				}
			}
		}

		private void SetMemberIconFlashAlpha(float alpha)
		{
			((CanvasRenderer)(((Graphic)(((BoardViewItemBase)(this)).u_ComImg_Member_1Image)).canvasRenderer)).SetAlpha((alpha));
			((CanvasRenderer)(((Graphic)(((BoardViewItemBase)(this)).u_ComImg_Member_2Image)).canvasRenderer)).SetAlpha((alpha));
			((CanvasRenderer)(((Graphic)(((BoardViewItemBase)(this)).u_ComImg_Member_3Image)).canvasRenderer)).SetAlpha((alpha));
		}

		public void OnChessPointerDown(ChessPiece chess)
		{
			int num = 8;
			bool flag = default;
			int num6 = default;
			TextMeshProUGUI textMeshProUGUI4 = default;
			TextMeshProUGUI textMeshProUGUI2 = default;
			int num3 = default;
			TextMeshProUGUI textMeshProUGUI7 = default;
			int num10 = default;
			int num9 = default;
			TextMeshProUGUI textMeshProUGUI5 = default;
			int num7 = default;
			object obj = default;
			Tween tween = default;
			while (true)
			{
				TextMeshProUGUI textMeshProUGUI;
				int num2;
				int num4;
				TextMeshProUGUI textMeshProUGUI6;
				int num8;
				string text;
				switch (num)
				{
				default:
				{
					characterLimitPreview = (byte)(0) != 0;
					flag = TeamSaveData.GetBackUpSlotType((cfg.Board.ECellType)((int)((ChessPiece)(chess)).CellType)) == (cfg.Board.ECellType)(1);
					TextMeshProUGUI textMeshProUGUI8 = ((BoardViewItemBase)(this)).u_ComTxt_ChessTipsTextMeshProUGUI;
					int num11 = 2;
					if (((ChessPiece)(chess)).CanOnStage)
					{
						num6 = num11;
						textMeshProUGUI4 = textMeshProUGUI8;
						num = 4;
					}
					else
					{
						num6 = num11;
						textMeshProUGUI4 = textMeshProUGUI8;
						num = 1;
					}
					break;
				}
				case 0:
					textMeshProUGUI = textMeshProUGUI2;
					num2 = num3;
					num4 = 201037;
					goto IL_0177;
				case 6:
					textMeshProUGUI6 = textMeshProUGUI7;
					num8 = num10;
					text = Lang.GetText((num9), (((byte)(0))) != 0);
					goto IL_0195;
				case 9:
				{
					((TMP_Text)(textMeshProUGUI5)).SetTextWithStyle((ETextStyle)(num7), (string)(obj), (((byte)(1))) != 0);
					chessPointerDown = (byte)(1) != 0;
					Tween tween2 = chessTipsDelay;
					if (tween2 == null)
					{
						tween = tween2;
						num = 3;
					}
					else
					{
						tween = tween2;
						num = 7;
					}
					break;
				}
				case 1:
					textMeshProUGUI6 = textMeshProUGUI4;
					num8 = num6;
					text = "该机体当前无法上场";
					goto IL_0195;
				case 4:
				{
					TextMeshProUGUI textMeshProUGUI3 = textMeshProUGUI4;
					int num5 = num6;
					if (!flag)
					{
						num3 = num5;
						textMeshProUGUI2 = textMeshProUGUI3;
						num = 2;
					}
					else
					{
						num3 = num5;
						textMeshProUGUI2 = textMeshProUGUI3;
						num = 0;
					}
					break;
				}
				case 2:
					textMeshProUGUI = textMeshProUGUI2;
					num2 = num3;
					num4 = 201038;
					goto IL_0177;
				case 3:
					num = 5;
					break;
				case 7:
					((Tween)(tween)).Kill((((byte)(0))) != 0);
					goto case 3;
				case 5:
					{
						((GameObject)(((UnityEngine.Component)(((BoardViewItemBase)(this)).u_ComTipsRectTransform)).gameObject)).SetActive((((byte)(1))) != 0);
						chessTipsDelay = DOVirtual.DelayedCall((1908845755), (TweenCallback)((TweenCallback)(() =>
						{
							int num12 = 1;
							while (true)
							{
								switch (num12)
								{
								default:
									chessTipsDelay = null;
									if (chessPointerDown)
									{
										return;
									}
									break;
								case 0:
									((GameObject)(((UnityEngine.Component)(((BoardViewItemBase)(this)).u_ComTipsRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
									return;
								}
								num12 = 0;
							}
						})), (((byte)(1))) != 0);
						return;
					}
					IL_0195:
					obj = text;
					num7 = num8;
					textMeshProUGUI5 = textMeshProUGUI6;
					num = 9;
					break;
					IL_0177:
					num9 = num4;
					num10 = num2;
					textMeshProUGUI7 = textMeshProUGUI;
					num = 6;
					break;
				}
			}
		}

		private void OnCharacterLimitPreviewChanged(bool limitReached)
		{
			int num = 4;
			TextMeshProUGUI textMeshProUGUI3 = default;
			int num5 = default;
			TextMeshProUGUI textMeshProUGUI = default;
			int num2 = default;
			int num3 = default;
			while (true)
			{
				TextMeshProUGUI textMeshProUGUI4;
				int num7;
				int num6;
				switch (num)
				{
				case 5:
					textMeshProUGUI4 = textMeshProUGUI3;
					num7 = num5;
					num6 = 201039;
					goto IL_00a2;
				default:
					if (chessPointerDown)
					{
						num = 3;
						break;
					}
					return;
				case 3:
					if (characterLimitPreview != limitReached)
					{
						num = 0;
						break;
					}
					return;
				case 1:
					textMeshProUGUI4 = textMeshProUGUI3;
					num7 = num5;
					num6 = 201037;
					goto IL_00a2;
				case 0:
				{
					characterLimitPreview = limitReached;
					TextMeshProUGUI textMeshProUGUI2 = ((BoardViewItemBase)(this)).u_ComTxt_ChessTipsTextMeshProUGUI;
					int num4 = 2;
					if (!limitReached)
					{
						num5 = num4;
						textMeshProUGUI3 = textMeshProUGUI2;
						num = 1;
					}
					else
					{
						num5 = num4;
						textMeshProUGUI3 = textMeshProUGUI2;
						num = 5;
					}
					break;
				}
				case 2:
					{
						((TMP_Text)(textMeshProUGUI)).SetTextWithStyle((ETextStyle)(num2), (string)(Lang.GetText((num3), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0)), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
						return;
					}
					IL_00a2:
					num3 = num6;
					num2 = num7;
					textMeshProUGUI = textMeshProUGUI4;
					num = 2;
					break;
				}
			}
		}

		public void OnChessPointerUp()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					((GameObject)(((UnityEngine.Component)(((BoardViewItemBase)(this)).u_ComTipsRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
					return;
				}
				((BoardViewItem)(this)).OnCharacterLimitPreviewChanged((((byte)(0))) != 0);
				chessPointerDown = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				if (chessTipsDelay == null)
				{
					num = 0;
					continue;
				}
				return;
			}
		}
	}
}
