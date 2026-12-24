namespace VGame.YIUI.MatchRecord
{
	public sealed class MatchRecordView : MatchRecordViewBase, IYIUIOpen<MatchRecordPanelMode>, IYIUIOpen, IYIUIOpen<MatchRecordPanelMode, int>, IYIUIOpen<MatchRecordPanelMode, int, List<MemoryCardBriefData>>, IYIUIOpen<MatchRecordPanelMode, int, List<MemoryCardBriefData>, int, int>, IYIUIOpen<MatchRecordPanelMode, int, Action<MemoryCardDetailData>, int>, IYIUIOpen<MatchRecordSelectParam>
	{
		private enum FilterCondition
		{
			MemoryCardScore,
			Rare,
			Durablity,
			Favorited
		}

		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Comparison<cfg.Cultivation.CCultivationScript> <>9__43_0;

			internal int <Initialize>b__43_0(cfg.Cultivation.CCultivationScript a, cfg.Cultivation.CCultivationScript b)
			{
				return ((cfg.Cultivation.CCultivationScript)(a)).Order.CompareTo(((cfg.Cultivation.CCultivationScript)(b)).Order);
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass109_0
		{
			public Evt_MatchRecordRecycle evt;

			internal bool <UpdateMatchRecordRecrcle>b__0(MemoryCardBriefData x)
			{
				return ((MemoryCardBriefData)(x)).CardID == evt.CardId;
			}

			internal bool <UpdateMatchRecordRecrcle>b__1(MemoryCardBriefData x)
			{
				return ((MemoryCardBriefData)(x)).CardID == evt.CardId;
			}

			internal bool <UpdateMatchRecordRecrcle>b__2(MemoryCardBriefData x)
			{
				return ((MemoryCardBriefData)(x)).CardID == evt.CardId;
			}

			internal bool <UpdateMatchRecordRecrcle>b__3(MemoryCardBriefData x)
			{
				return ((MemoryCardBriefData)(x)).CardID == evt.CardId;
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass110_0
		{
			public MemoryCardBriefData selectedData;

			internal bool <InitSelectedData>b__0(MemoryCardBriefData x)
			{
				return ((x != null) ? 1 : 0) switch
				{
					0 => (byte)ExprUtility.Multiply((-1691519837), (0)) != 0, 
					_ => ((MemoryCardBriefData)(x)).CardID == ((MemoryCardBriefData)(selectedData)).CardID, 
				};
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass112_0
		{
			public MemoryCardBriefData data;

			internal bool <CanKeepSelectedOnOtherTab>b__0(cfg.Cultivation.CCultivationScript t)
			{
				return ((cfg.Cultivation.CCultivationScript)(t)).ID == ((MemoryCardBriefData)(data)).ScriptID;
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass114_0
		{
			public MemoryCardBriefData data;

			internal bool <HandleSelectionModeClick>b__0(MemoryCardBriefData x)
			{
				return ((x == null) ? 0 : 1) switch
				{
					0 => (byte)(0) != 0, 
					_ => ((MemoryCardBriefData)(x)).CardID == ((MemoryCardBriefData)(data)).CardID, 
				};
			}

			internal bool <HandleSelectionModeClick>b__1(MemoryCardBriefData x)
			{
				return ((x == null) ? 1 : 0) switch
				{
					1 => (byte)(0) != 0, 
					_ => ((MemoryCardBriefData)(x)).CardID == ((MemoryCardBriefData)(data)).CardID, 
				};
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass58_0
		{
			public MatchRecordSelectParam param;

			public MatchRecordView <>4__this;

			internal bool <OnOpen>b__0(cfg.Cultivation.CCultivationScript x)
			{
				return param.ScriptIDs.Contains(((cfg.Cultivation.CCultivationScript)(x)).ID);
			}

			internal bool <OnOpen>b__1(MemoryCardBriefData x)
			{
				return <>4__this._displayTabs.Exists((cfg.Cultivation.CCultivationScript t) => ((cfg.Cultivation.CCultivationScript)(t)).ID == ((MemoryCardBriefData)(x)).ScriptID);
			}

			internal bool <OnOpen>b__3(MemoryCardBriefData x)
			{
				return <>4__this._displayTabs.Exists((cfg.Cultivation.CCultivationScript t) => ((cfg.Cultivation.CCultivationScript)(t)).ID == ((MemoryCardBriefData)(x)).ScriptID);
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass70_0
		{
			public MemoryCardBriefData data;

			internal bool <FindFirstUnselectedMatchRecordItem>b__0(MemoryCardBriefData x)
			{
				return ((x == null) ? 0 : 1) switch
				{
					0 => (byte)ExprUtility.Multiply((-1691519837), (0)) != 0, 
					_ => ((MemoryCardBriefData)(x)).CardID == ((MemoryCardBriefData)(data)).CardID, 
				};
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass83_0
		{
			public FilterCondition condition;

			public int sortBy;

			internal int <SortData>b__0(MemoryCardBriefData x, MemoryCardBriefData y)
			{
				int num = 39;
				int num3 = default;
				ref int reference6 = default;
				CultivationRatingData cultivationRatingData11 = default;
				CultivationRatingData cultivationRatingData18 = default;
				int num18 = default;
				CultivationRatingData cultivationRatingData15 = default;
				ref int reference14 = default;
				CultivationRatingData cultivationRatingData9 = default;
				ref int reference4 = default;
				CultivationRatingData cultivationRatingData3 = default;
				CultivationRatingData cultivationRatingData14 = default;
				ref int reference7 = default;
				int value2 = default;
				CultivationRatingData cultivationRatingData7 = default;
				CultivationRatingData cultivationRatingData5 = default;
				ref int reference9 = default;
				int value4 = default;
				ref int reference11 = default;
				CultivationRatingData cultivationRatingData23 = default;
				ref int reference15 = default;
				CultivationRatingData cultivationRatingData17 = default;
				int num17 = default;
				CultivationRatingData cultivationRatingData12 = default;
				int num13 = default;
				CultivationRatingData cultivationRatingData = default;
				ref int reference2 = default;
				ref int reference17 = default;
				int value6 = default;
				int num15 = default;
				ref int reference12 = default;
				int value5 = default;
				ref int reference8 = default;
				int value3 = default;
				int num11 = default;
				int num6 = default;
				ref int reference3 = default;
				int value = default;
				while (true)
				{
					ref int reference5;
					int num7;
					int num5;
					int num8;
					ref int reference16;
					int num16;
					int num4;
					int num9;
					ref int reference10;
					int num12;
					int num20;
					ref int reference18;
					int num21;
					ref int reference13;
					int num14;
					int num19;
					int num10;
					ref int reference;
					int num2;
					switch (num)
					{
					case 32:
						num3 = ((MemoryCardBriefData)(x)).Timestamp.CompareTo(((MemoryCardBriefData)(y)).Timestamp);
						goto IL_00fc;
					case 7:
						reference5 = ref reference6;
						num7 = cultivationRatingData11.Level;
						goto IL_0680;
					case 19:
						num5 = ((MemoryCardBriefData)(x)).Durability;
						num3 = num5.CompareTo(((MemoryCardBriefData)(y)).Durability);
						if (num3 == 0)
						{
							num = 36;
							continue;
						}
						goto IL_018f;
					case 47:
					{
						CultivationRatingData cultivationRatingData22 = ((MemoryCardBriefData)(x)).Rating;
						if (cultivationRatingData22 == null)
						{
							cultivationRatingData18 = cultivationRatingData22;
							num = 3;
						}
						else
						{
							cultivationRatingData18 = cultivationRatingData22;
							num = 42;
						}
						continue;
					}
					case 41:
					{
						num5 = num18;
						CultivationRatingData cultivationRatingData20 = ((MemoryCardBriefData)(y)).Rating;
						if (cultivationRatingData20 == null)
						{
							cultivationRatingData15 = cultivationRatingData20;
							reference14 = ref num5;
							num = 2;
						}
						else
						{
							cultivationRatingData15 = cultivationRatingData20;
							reference14 = ref num5;
							num = 20;
						}
						continue;
					}
					case 30:
						num8 = cultivationRatingData9.Score;
						goto IL_0760;
					case 23:
						reference16 = ref reference4;
						num16 = cultivationRatingData3.Score;
						goto IL_0626;
					case 31:
						num4 = cultivationRatingData14.Score;
						goto IL_07ba;
					case 40:
						num5 = ((MemoryCardBriefData)(x)).CardID;
						num3 = num5.CompareTo(((MemoryCardBriefData)(y)).CardID);
						goto IL_04cf;
					case 46:
						num3 = reference7.CompareTo(value2);
						goto IL_018f;
					case 13:
						num9 = cultivationRatingData7.Level;
						goto IL_0652;
					case 34:
						num8 = 0;
						goto IL_0760;
					case 45:
					{
						CultivationRatingData cultivationRatingData4 = ((MemoryCardBriefData)(x)).Rating;
						if (cultivationRatingData4 == null)
						{
							cultivationRatingData5 = cultivationRatingData4;
							num = 29;
						}
						else
						{
							cultivationRatingData5 = cultivationRatingData4;
							num = 28;
						}
						continue;
					}
					case 18:
						reference5 = ref reference6;
						num7 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_0680;
					case 1:
						num3 = reference9.CompareTo(value4);
						goto IL_013c;
					case 17:
						num5 = ((MemoryCardBriefData)(x)).MaxDurability;
						num3 = num5.CompareTo(((MemoryCardBriefData)(y)).MaxDurability);
						goto IL_00fc;
					case 14:
						reference10 = ref reference11;
						num12 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_078e;
					case 22:
						num20 = 0;
						goto IL_05f8;
					case 44:
					{
						CultivationRatingData cultivationRatingData24 = ((MemoryCardBriefData)(x)).Rating;
						if (cultivationRatingData24 == null)
						{
							cultivationRatingData23 = cultivationRatingData24;
							num = 22;
						}
						else
						{
							cultivationRatingData23 = cultivationRatingData24;
							num = 38;
						}
						continue;
					}
					case 24:
						reference18 = ref reference15;
						num21 = cultivationRatingData17.Score;
						goto IL_0734;
					case 37:
						reference18 = ref reference15;
						num21 = 0;
						goto IL_0734;
					case 38:
						num20 = cultivationRatingData23.Score;
						goto IL_05f8;
					case 2:
						reference13 = ref reference14;
						num14 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_06da;
					case 28:
						num19 = cultivationRatingData5.Level;
						goto IL_06ac;
					case 43:
						if (sortBy == 0)
						{
							num = 5;
							continue;
						}
						break;
					case 0:
					{
						num5 = num17;
						CultivationRatingData cultivationRatingData21 = ((MemoryCardBriefData)(y)).Rating;
						if (cultivationRatingData21 == null)
						{
							cultivationRatingData12 = cultivationRatingData21;
							reference11 = ref num5;
							num = 14;
						}
						else
						{
							cultivationRatingData12 = cultivationRatingData21;
							reference11 = ref num5;
							num = 33;
						}
						continue;
					}
					case 29:
						num19 = 0;
						goto IL_06ac;
					case 16:
						reference16 = ref reference4;
						num16 = 0;
						goto IL_0626;
					case 4:
					{
						num5 = num13;
						CultivationRatingData cultivationRatingData19 = ((MemoryCardBriefData)(y)).Rating;
						if (cultivationRatingData19 == null)
						{
							cultivationRatingData = cultivationRatingData19;
							reference2 = ref num5;
							num = 21;
						}
						else
						{
							cultivationRatingData = cultivationRatingData19;
							reference2 = ref num5;
							num = 11;
						}
						continue;
					}
					case 25:
						num3 = reference17.CompareTo(value6);
						if (num3 == 0)
						{
							num = 47;
							continue;
						}
						goto IL_00fc;
					case 5:
						num3 = -num3;
						break;
					case 42:
						num10 = cultivationRatingData18.Score;
						goto IL_0706;
					case 49:
					{
						num5 = num15;
						CultivationRatingData cultivationRatingData16 = ((MemoryCardBriefData)(y)).Rating;
						if (cultivationRatingData16 == null)
						{
							cultivationRatingData17 = cultivationRatingData16;
							reference15 = ref num5;
							num = 37;
						}
						else
						{
							cultivationRatingData17 = cultivationRatingData16;
							reference15 = ref num5;
							num = 24;
						}
						continue;
					}
					case 20:
						reference13 = ref reference14;
						num14 = cultivationRatingData15.Level;
						goto IL_06da;
					case 48:
					{
						CultivationRatingData cultivationRatingData13 = ((MemoryCardBriefData)(x)).Rating;
						if (cultivationRatingData13 == null)
						{
							cultivationRatingData14 = cultivationRatingData13;
							num = 8;
						}
						else
						{
							cultivationRatingData14 = cultivationRatingData13;
							num = 31;
						}
						continue;
					}
					case 6:
						num3 = reference12.CompareTo(value5);
						goto IL_00fc;
					case 33:
						reference10 = ref reference11;
						num12 = cultivationRatingData12.Score;
						goto IL_078e;
					case 21:
						reference = ref reference2;
						num2 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_07e8;
					case 12:
						num3 = reference8.CompareTo(value3);
						if (num3 == 0)
						{
							num = 35;
							continue;
						}
						goto IL_00fc;
					case 10:
					{
						num5 = num11;
						CultivationRatingData cultivationRatingData10 = ((MemoryCardBriefData)(y)).Rating;
						if (cultivationRatingData10 == null)
						{
							cultivationRatingData11 = cultivationRatingData10;
							reference6 = ref num5;
							num = 18;
						}
						else
						{
							cultivationRatingData11 = cultivationRatingData10;
							reference6 = ref num5;
							num = 7;
						}
						continue;
					}
					case 27:
						num9 = 0;
						goto IL_0652;
					case 3:
						num10 = 0;
						goto IL_0706;
					case 36:
					{
						CultivationRatingData cultivationRatingData8 = ((MemoryCardBriefData)(x)).Rating;
						if (cultivationRatingData8 == null)
						{
							cultivationRatingData9 = cultivationRatingData8;
							num = 34;
						}
						else
						{
							cultivationRatingData9 = cultivationRatingData8;
							num = 30;
						}
						continue;
					}
					case 35:
					{
						CultivationRatingData cultivationRatingData6 = ((MemoryCardBriefData)(x)).Rating;
						if (cultivationRatingData6 == null)
						{
							cultivationRatingData7 = cultivationRatingData6;
							num = 27;
						}
						else
						{
							cultivationRatingData7 = cultivationRatingData6;
							num = 13;
						}
						continue;
					}
					case 15:
					{
						num5 = num6;
						CultivationRatingData cultivationRatingData2 = ((MemoryCardBriefData)(y)).Rating;
						if (cultivationRatingData2 == null)
						{
							cultivationRatingData3 = cultivationRatingData2;
							reference4 = ref num5;
							num = 16;
						}
						else
						{
							cultivationRatingData3 = cultivationRatingData2;
							reference4 = ref num5;
							num = 23;
						}
						continue;
					}
					case 26:
						num5 = ((MemoryCardBriefData)(x)).IsFavorited;
						num3 = num5.CompareTo(((MemoryCardBriefData)(y)).IsFavorited);
						if (num3 == 0)
						{
							num = 48;
							continue;
						}
						goto IL_013c;
					case 8:
						num4 = 0;
						goto IL_07ba;
					case 9:
						num3 = reference3.CompareTo(value);
						goto IL_00fc;
					default:
						num3 = 0;
						switch (condition)
						{
						case FilterCondition.Durablity:
							num = 19;
							continue;
						case FilterCondition.Rare:
							num = 45;
							continue;
						case FilterCondition.MemoryCardScore:
							num = 44;
							continue;
						case FilterCondition.Favorited:
							num = 26;
							continue;
						}
						goto IL_00fc;
					case 11:
						{
							reference = ref reference2;
							num2 = cultivationRatingData.Score;
							goto IL_07e8;
						}
						IL_00fc:
						if (num3 == 0)
						{
							num = 40;
							continue;
						}
						goto IL_04cf;
						IL_018f:
						if (num3 == 0)
						{
							num = 17;
							continue;
						}
						goto IL_00fc;
						IL_0652:
						num11 = num9;
						num = 10;
						continue;
						IL_07e8:
						value4 = num2;
						reference9 = ref reference;
						num = 1;
						continue;
						IL_07ba:
						num13 = num4;
						num = 4;
						continue;
						IL_0626:
						value3 = num16;
						reference8 = ref reference16;
						num = 12;
						continue;
						IL_0706:
						num15 = num10;
						num = 49;
						continue;
						IL_0760:
						num17 = num8;
						num = 0;
						continue;
						IL_04cf:
						num = 43;
						continue;
						IL_06ac:
						num18 = num19;
						num = 41;
						continue;
						IL_06da:
						value6 = num14;
						reference17 = ref reference13;
						num = 25;
						continue;
						IL_0734:
						value = num21;
						reference3 = ref reference18;
						num = 9;
						continue;
						IL_0680:
						value5 = num7;
						reference12 = ref reference5;
						num = 6;
						continue;
						IL_05f8:
						num6 = num20;
						num = 15;
						continue;
						IL_078e:
						value2 = num12;
						reference7 = ref reference10;
						num = 46;
						continue;
						IL_013c:
						if (num3 == 0)
						{
							num = 32;
							continue;
						}
						goto IL_00fc;
					}
					break;
				}
				return num3;
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass89_0
		{
			public int cardId;

			internal bool <TurnOffPreviewHighLight>b__0(MemoryCardBriefData x)
			{
				return ((x == null) ? 0 : 1) switch
				{
					0 => (byte)(0) != 0, 
					_ => ((MemoryCardBriefData)(x)).CardID == cardId, 
				};
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <ChangeScriptData>d__116 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public MatchRecordView <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				MatchRecordView matchRecordView = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 4 : 9);
					ETTask<bool> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							((MatchRecordView)(matchRecordView)).FilterAllDatasByCurrentScript();
							goto IL_0224;
						case 3:
							if (matchRecordView.currentMode == (MatchRecordPanelMode)(1))
							{
								num2 = 0;
								continue;
							}
							goto IL_0224;
						case 6:
							((MatchRecordView)(matchRecordView)).SortData((MatchRecordView.FilterCondition)(0), (ExprUtility.Multiply((-1691519837), (0))), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
							goto IL_0230;
						case 7:
							Log.LogWarning((string)("[MemoryCardSelectPanel] 请求结算数据失败，将使用本地数据"));
							goto IL_010d;
						case 2:
							if (!((ETTask<bool>)(eTTask)).GetResult())
							{
								num2 = 7;
								continue;
							}
							goto IL_010d;
						default:
							eTTask = ((ETTask<bool>)(((MatchRecordView)(matchRecordView)).RequestSelectDataAsync())).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 5;
								continue;
							}
							goto IL_009c;
						case 5:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 8:
							((MatchRecordView)(matchRecordView)).ApplyExcludeFilter();
							matchRecordView.operateDataList = matchRecordView.allDatas;
							if (!((MatchRecordView)(matchRecordView)).RefreshWithFilterAndSort((List<FilterOptions>)(((BindableProperty<List<FilterOptions>>)(matchRecordView.panel_FilterData.SelectOptionsBP)).Value), (((BindableProperty<int>)(matchRecordView.panel_FilterData.SortBy)).Value)))
							{
								num2 = 6;
								continue;
							}
							goto IL_0230;
						case 4:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_009c;
						case 1:
							{
								((MatchRecordView)(matchRecordView)).SetEmptyTipsVisible();
								((ETTask)(((YIUILoopScroll<MemoryCardBriefData, MatchRecordInfoItem>)(matchRecordView.loopScroll)).PlayElementAnimEvent((UIAnimationAdapter.UIAnimEvent)(0), (((byte)(0))) != 0))).Coroutine();
								break;
							}
							IL_0224:
							num2 = 8;
							continue;
							IL_009c:
							num2 = 2;
							continue;
							IL_010d:
							num2 = 3;
							continue;
							IL_0230:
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
		private struct <OnEventSelectCompleteAction>d__119 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncVoidMethodBuilder <>t__builder;

			public MatchRecordView <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				MatchRecordView matchRecordView = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 15 : 17);
					MatchRecordPanel matchRecordPanel = default;
					ETTask<MemoryCardDetailData> awaiter = default;
					MemoryCardDetailData memoryCardDetailData = default;
					MemoryCardComponent memoryCardComponent = default;
					int num3 = default;
					while (true)
					{
						switch (num2)
						{
						case 9:
						{
							DungeonNewbieGuide.FireComplete((string)("MatchRecord_confirmBtn_click"));
							Action<List<MemoryCardBriefData>> selectCompleteAction = matchRecordView._selectCompleteAction;
							matchRecordView._selectCompleteAction = null;
							selectCompleteAction(new List<MemoryCardBriefData>(matchRecordView.currentSelectDataList));
							goto IL_03fe;
						}
						case 6:
							((BasePanel)(matchRecordPanel)).Close((((byte)(1))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (EWindowCloseOption)(ExprUtility.Multiply((-1691519837), (0))));
							goto end_IL_0037;
						case 4:
							if (matchRecordView._storyId > 0)
							{
								num2 = 1;
								continue;
							}
							goto IL_01bd;
						case 5:
							Log.LogWarning((string)("[MatchRecordView] 界面尚未打开完成，忽略确认点击"));
							goto end_IL_0037;
						case 8:
							num = (<>1__state = 0);
							<>u__1 = awaiter;
							<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						case 12:
							matchRecordView._action(memoryCardDetailData);
							goto end_IL_0037;
						case 18:
							if (matchRecordView._selectCompleteAction != null)
							{
								num2 = 14;
								continue;
							}
							goto IL_03fe;
						case 3:
							matchRecordPanel = ((BaseView)(matchRecordView)).Owner as MatchRecordPanel;
							if (matchRecordPanel != null)
							{
								num2 = 6;
								continue;
							}
							goto end_IL_0037;
						case 0:
							memoryCardDetailData = ((ETTask<MemoryCardDetailData>)(awaiter)).GetResult();
							if (memoryCardDetailData == null)
							{
								goto end_IL_0037;
							}
							num2 = 12;
							continue;
						case 14:
							num2 = ((!(((BaseView)(matchRecordView)).Owner is MatchRecordPanel)) ? 5 : 9);
							continue;
						default:
							if (matchRecordView.currentMode == (MatchRecordPanelMode)ExprUtility.Xor((-2097817526), (-2097817525)))
							{
								num2 = 2;
								continue;
							}
							break;
						case 7:
							memoryCardComponent = ((Entity)(YIUIComponent.ClientScene)).MemoryCardComp();
							if (matchRecordView._action != null)
							{
								num2 = 16;
								continue;
							}
							goto IL_03a7;
						case 16:
							if (matchRecordView.currentSelectDataList.Count > ExprUtility.Multiply((-1691519837), (0)))
							{
								num2 = 11;
								continue;
							}
							goto IL_03a7;
						case 13:
						{
							int num4 = 2000;
							int num5 = 0;
							TraceRt.ViewEnter((92672543));
							UIHelper.ShowCommonTips((string)("请选择参赛记录"), (num4), (string)(""), (CommonTipsPanelType)(num5));
							TraceRt.ViewExit();
							goto end_IL_0037;
						}
						case 10:
							CultivationViewUtil.ShowMatchRecordDurabilityNotEnoughTips((num3));
							goto end_IL_0037;
						case 11:
							awaiter = ((ETTask<MemoryCardDetailData>)(((MemoryCardComponent)(memoryCardComponent)).RequestMemoryCardDetail((((MemoryCardBriefData)(matchRecordView.currentSelectDataList[ExprUtility.Multiply((-1691519837), (0))])).ScriptID), (((MemoryCardBriefData)(matchRecordView.currentSelectDataList[0])).CardID)))).GetAwaiter();
							if (!((ETTask<MemoryCardDetailData>)(awaiter)).IsCompleted)
							{
								num2 = 8;
								continue;
							}
							goto IL_0199;
						case 2:
							if (!CultivationViewUtil.CheckMatchRecordDurability((List<MemoryCardBriefData>)(matchRecordView.currentSelectDataList), out num3))
							{
								num2 = 10;
								continue;
							}
							break;
						case 15:
							awaiter = (ETTask<MemoryCardDetailData>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0199;
						case 1:
							{
								if (matchRecordView.currentSelectDataList.Count == 0)
								{
									num2 = 13;
									continue;
								}
								goto IL_01bd;
							}
							IL_0199:
							num2 = 0;
							continue;
							IL_03a7:
							num2 = 18;
							continue;
							IL_03fe:
							num2 = 3;
							continue;
							IL_01bd:
							num2 = 7;
							continue;
						}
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
					Exception exception = ex;
					<>1__state = -2;
					<>t__builder.SetException(exception);
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<>t__builder.SetResult();
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				<>t__builder.SetStateMachine(stateMachine);
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnOpen>d__53 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public MatchRecordView <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				MatchRecordView matchRecordView = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 7 : 0);
					ETTask eTTask = default;
					ETTask<bool> eTTask2 = default;
					while (true)
					{
						switch (num2)
						{
						case 4:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_007a;
						default:
							num2 = ((num == ExprUtility.Xor((-2097817526), (-2097817525))) ? 4 : 6);
							continue;
						case 9:
							((YIUILoopScroll<cfg.Cultivation.CCultivationScript, Item_Tab>)(matchRecordView.tabLoopScroll)).ChangeMaxClickCount((ExprUtility.Xor((-2097817526), (-2097817525))), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
							((YIUILoopScroll<cfg.Cultivation.CCultivationScript, Item_Tab>)(matchRecordView.tabLoopScroll)).SetDataRefresh((IList<cfg.Cultivation.CCultivationScript>)(matchRecordView.tabDatas), (((MatchRecordView)(matchRecordView)).GetTabIndex()));
							matchRecordView.operateDataList = matchRecordView.allDatas;
							((MatchRecordView)(matchRecordView)).SortData((MatchRecordView.FilterCondition)(ExprUtility.Multiply((-1691519837), (0))), (ExprUtility.Multiply((-1691519837), (0))), (((byte)(1))) != 0);
							((MatchRecordView)(matchRecordView)).SetEmptyTipsVisible();
							((ETTask)(((YIUILoopScroll<MemoryCardBriefData, MatchRecordInfoItem>)(matchRecordView.loopScroll)).PlayElementAnimEvent((UIAnimationAdapter.UIAnimEvent)(0), (((byte)(0))) != 0))).Coroutine();
							((ETTask)(((YIUILoopScroll<cfg.Cultivation.CCultivationScript, Item_Tab>)(matchRecordView.tabLoopScroll)).PlayElementAnimEvent((UIAnimationAdapter.UIAnimEvent)(0), (((byte)(0))) != 0))).Coroutine();
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_007a;
						case 5:
							Log.LogWarning((string)("[MemoryCardSelectPanel] 请求结算数据失败，将使用本地数据"));
							goto IL_00a6;
						case 6:
							((MatchRecordView)(matchRecordView)).ResetOpenState();
							matchRecordView.scriptId = ((cfg.Cultivation.CCultivationScript)(matchRecordView.tabDatas[0])).ID;
							matchRecordView.currentMode = (MatchRecordPanelMode)ExprUtility.Multiply((-1691519837), (0));
							((MatchRecordView)(matchRecordView)).InitializeByMode();
							eTTask2 = ((ETTask<bool>)(((MatchRecordView)(matchRecordView)).RequestSelectDataAsync())).GetAwaiter();
							if (!((ETTask<bool>)(eTTask2)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_0377;
						case 2:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 0:
							eTTask2 = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0377;
						case 3:
							if (!((ETTask<bool>)(eTTask2)).GetResult())
							{
								num2 = 5;
								continue;
							}
							goto IL_00a6;
						case 1:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
							return;
						case 8:
							{
								((ETTask)(eTTask)).GetResult();
								flag = (byte)(1) != 0;
								break;
							}
							IL_0377:
							num2 = 3;
							continue;
							IL_00a6:
							num2 = 9;
							continue;
							IL_007a:
							num2 = 8;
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
		private struct <OnOpen>d__54 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public MatchRecordView <>4__this;

			public MatchRecordPanelMode mode;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				MatchRecordView matchRecordView = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num == 0) ? 2 : 4);
					ETTask<bool> eTTask2 = default;
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							num2 = ((num != ExprUtility.Xor((-2097817526), (-2097817525))) ? 6 : 3);
							continue;
						case 6:
							((MatchRecordView)(matchRecordView)).ResetOpenState();
							matchRecordView.scriptId = ((cfg.Cultivation.CCultivationScript)(matchRecordView.tabDatas[ExprUtility.Multiply((-1691519837), (0))])).ID;
							matchRecordView.currentMode = mode;
							((MatchRecordView)(matchRecordView)).InitializeByMode();
							eTTask2 = ((ETTask<bool>)(((MatchRecordView)(matchRecordView)).RequestSelectDataAsync())).GetAwaiter();
							if (!((ETTask<bool>)(eTTask2)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_0359;
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0087;
						case 2:
							eTTask2 = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0359;
						case 9:
							num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							((YIUILoopScroll<cfg.Cultivation.CCultivationScript, Item_Tab>)(matchRecordView.tabLoopScroll)).ChangeMaxClickCount((ExprUtility.Xor((-2097817526), (-2097817525))), (((byte)(1))) != 0);
							((YIUILoopScroll<cfg.Cultivation.CCultivationScript, Item_Tab>)(matchRecordView.tabLoopScroll)).SetDataRefresh((IList<cfg.Cultivation.CCultivationScript>)(matchRecordView.tabDatas), (((MatchRecordView)(matchRecordView)).GetTabIndex()));
							matchRecordView.operateDataList = matchRecordView.allDatas;
							((MatchRecordView)(matchRecordView)).SortData((MatchRecordView.FilterCondition)(0), (ExprUtility.Multiply((-1691519837), (0))), (((byte)(1))) != 0);
							((MatchRecordView)(matchRecordView)).SetEmptyTipsVisible();
							((ETTask)(((YIUILoopScroll<MemoryCardBriefData, MatchRecordInfoItem>)(matchRecordView.loopScroll)).PlayElementAnimEvent((UIAnimationAdapter.UIAnimEvent)(ExprUtility.Multiply((-1691519837), (0))), (((byte)(0))) != 0))).Coroutine();
							((ETTask)(((YIUILoopScroll<cfg.Cultivation.CCultivationScript, Item_Tab>)(matchRecordView.tabLoopScroll)).PlayElementAnimEvent((UIAnimationAdapter.UIAnimEvent)(0), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).Coroutine();
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 9;
								continue;
							}
							goto IL_0087;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
							return;
						case 5:
							if (!((ETTask<bool>)(eTTask2)).GetResult())
							{
								num2 = 7;
								continue;
							}
							goto IL_013e;
						case 7:
							Log.LogWarning((string)("[MemoryCardSelectPanel] 请求结算数据失败，将使用本地数据"));
							goto IL_013e;
						case 8:
							{
								((ETTask)(eTTask)).GetResult();
								flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
								break;
							}
							IL_013e:
							num2 = 1;
							continue;
							IL_0359:
							num2 = 5;
							continue;
							IL_0087:
							num2 = 8;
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
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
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
		private struct <OnOpen>d__55 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public MatchRecordView <>4__this;

			public int scriptID;

			public MatchRecordPanelMode mode;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				MatchRecordView matchRecordView = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 4 : 5);
					ETTask eTTask = default;
					ETTask<bool> eTTask2 = default;
					while (true)
					{
						switch (num2)
						{
						case 7:
							((YIUILoopScroll<cfg.Cultivation.CCultivationScript, Item_Tab>)(matchRecordView.tabLoopScroll)).ChangeMaxClickCount((1), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
							((YIUILoopScroll<cfg.Cultivation.CCultivationScript, Item_Tab>)(matchRecordView.tabLoopScroll)).SetDataRefresh((IList<cfg.Cultivation.CCultivationScript>)(matchRecordView.tabDatas), (((MatchRecordView)(matchRecordView)).GetTabIndex()));
							matchRecordView.operateDataList = matchRecordView.allDatas;
							((MatchRecordView)(matchRecordView)).SortData((MatchRecordView.FilterCondition)(ExprUtility.Multiply((-1691519837), (0))), (0), (((byte)(1))) != 0);
							((MatchRecordView)(matchRecordView)).SetEmptyTipsVisible();
							((ETTask)(((YIUILoopScroll<MemoryCardBriefData, MatchRecordInfoItem>)(matchRecordView.loopScroll)).PlayElementAnimEvent((UIAnimationAdapter.UIAnimEvent)(0), (((byte)(0))) != 0))).Coroutine();
							((ETTask)(((YIUILoopScroll<cfg.Cultivation.CCultivationScript, Item_Tab>)(matchRecordView.tabLoopScroll)).PlayElementAnimEvent((UIAnimationAdapter.UIAnimEvent)(0), (((byte)(0))) != 0))).Coroutine();
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_01e5;
						case 1:
							num = (<>1__state = 0);
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
							return;
						case 3:
							Log.LogWarning((string)("[MemoryCardSelectPanel] 请求结算数据失败，将使用本地数据"));
							goto IL_006b;
						default:
							num2 = ((num == ExprUtility.Xor((-2097817526), (-2097817525))) ? 2 : 6);
							continue;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01e5;
						case 9:
							if (!((ETTask<bool>)(eTTask2)).GetResult())
							{
								num2 = 3;
								continue;
							}
							goto IL_006b;
						case 0:
							num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 6:
							((MatchRecordView)(matchRecordView)).ResetOpenState();
							matchRecordView.scriptId = scriptID;
							matchRecordView._isLimitTab = (uint)scriptID > (uint)ExprUtility.Multiply((-1691519837), (0));
							matchRecordView.currentMode = mode;
							((MatchRecordView)(matchRecordView)).InitializeByMode();
							eTTask2 = ((ETTask<bool>)(((MatchRecordView)(matchRecordView)).RequestSelectDataAsync())).GetAwaiter();
							if (!((ETTask<bool>)(eTTask2)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_0365;
						case 5:
							eTTask2 = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0365;
						case 8:
							{
								((ETTask)(eTTask)).GetResult();
								flag = (byte)(1) != 0;
								break;
							}
							IL_006b:
							num2 = 7;
							continue;
							IL_0365:
							num2 = 9;
							continue;
							IL_01e5:
							num2 = 8;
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
		private struct <OnOpen>d__56 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public MatchRecordView <>4__this;

			public int scriptID;

			public MatchRecordPanelMode mode;

			public List<MemoryCardBriefData> selectedDatas;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				MatchRecordView matchRecordView = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num == 0) ? 9 : 8);
					ETTask eTTask = default;
					ETTask<bool> eTTask2 = default;
					while (true)
					{
						switch (num2)
						{
						case 4:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 9:
							eTTask2 = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00de;
						case 1:
							if (!((ETTask<bool>)(eTTask2)).GetResult())
							{
								num2 = 3;
								continue;
							}
							goto IL_006b;
						case 3:
							Log.LogWarning((string)("[MemoryCardSelectPanel] 请求结算数据失败，将使用本地数据"));
							goto IL_006b;
						case 2:
							((MatchRecordView)(matchRecordView)).ResetOpenState();
							matchRecordView.scriptId = scriptID;
							matchRecordView._isLimitTab = (uint)scriptID > (uint)ExprUtility.Multiply((-1691519837), (0));
							matchRecordView.currentMode = mode;
							((MatchRecordView)(matchRecordView)).InitializeByMode();
							eTTask2 = ((ETTask<bool>)(((MatchRecordView)(matchRecordView)).RequestSelectDataAsync())).GetAwaiter();
							if (!((ETTask<bool>)(eTTask2)).IsCompleted)
							{
								num2 = 5;
								continue;
							}
							goto IL_00de;
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_012b;
						case 6:
							((YIUILoopScroll<cfg.Cultivation.CCultivationScript, Item_Tab>)(matchRecordView.tabLoopScroll)).ChangeMaxClickCount((ExprUtility.Xor((-2097817526), (-2097817525))), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
							((YIUILoopScroll<cfg.Cultivation.CCultivationScript, Item_Tab>)(matchRecordView.tabLoopScroll)).SetDataRefresh((IList<cfg.Cultivation.CCultivationScript>)(matchRecordView.tabDatas), (((MatchRecordView)(matchRecordView)).GetTabIndex()));
							matchRecordView.operateDataList = matchRecordView.allDatas;
							((MatchRecordView)(matchRecordView)).InitSelectedData((List<MemoryCardBriefData>)(selectedDatas));
							((MatchRecordView)(matchRecordView)).SortData((MatchRecordView.FilterCondition)(ExprUtility.Multiply((-1691519837), (0))), (0), (((byte)(1))) != 0);
							((MatchRecordView)(matchRecordView)).SetEmptyTipsVisible();
							((ETTask)(((YIUILoopScroll<MemoryCardBriefData, MatchRecordInfoItem>)(matchRecordView.loopScroll)).PlayElementAnimEvent((UIAnimationAdapter.UIAnimEvent)(ExprUtility.Multiply((-1691519837), (0))), (((byte)(0))) != 0))).Coroutine();
							((ETTask)(((YIUILoopScroll<cfg.Cultivation.CCultivationScript, Item_Tab>)(matchRecordView.tabLoopScroll)).PlayElementAnimEvent((UIAnimationAdapter.UIAnimEvent)(0), (((byte)(0))) != 0))).Coroutine();
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_012b;
						case 5:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
							return;
						default:
							num2 = ((num != ExprUtility.Xor((-2097817526), (-2097817525))) ? 2 : 0);
							continue;
						case 7:
							{
								((ETTask)(eTTask)).GetResult();
								flag = (byte)(1) != 0;
								break;
							}
							IL_006b:
							num2 = 6;
							continue;
							IL_012b:
							num2 = 7;
							continue;
							IL_00de:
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
		private struct <OnOpen>d__57 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public MatchRecordView <>4__this;

			public int scriptID;

			public int maxSelectCount;

			public int selectCount;

			public MatchRecordPanelMode mode;

			public List<MemoryCardBriefData> selectedDatas;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				MatchRecordView matchRecordView = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 12 : 0);
					ETTask<bool> eTTask2 = default;
					ETTask eTTask = default;
					MatchRecordView matchRecordView3 = default;
					MatchRecordView matchRecordView2 = default;
					int scriptId = default;
					while (true)
					{
						MatchRecordView matchRecordView4;
						int num3;
						switch (num2)
						{
						case 0:
							eTTask2 = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0123;
						case 11:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0389;
						case 8:
							((MatchRecordView)(matchRecordView)).ResetOpenState();
							matchRecordView._isLimitTab = (uint)scriptID > (uint)(0);
							matchRecordView._maxSelectCount = maxSelectCount;
							if (scriptID != 0)
							{
								matchRecordView3 = matchRecordView;
								num2 = 7;
							}
							else
							{
								matchRecordView3 = matchRecordView;
								num2 = 4;
							}
							continue;
						case 4:
							matchRecordView4 = matchRecordView3;
							num3 = ((cfg.Cultivation.CCultivationScript)(matchRecordView.tabDatas[0])).ID;
							goto IL_041e;
						case 6:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
							return;
						case 5:
							if (!((ETTask<bool>)(eTTask2)).GetResult())
							{
								num2 = 3;
								continue;
							}
							goto IL_0349;
						case 2:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 9:
							((MatchRecordView)(matchRecordView)).FilterAllDatasByCurrentScript();
							((YIUILoopScroll<cfg.Cultivation.CCultivationScript, Item_Tab>)(matchRecordView.tabLoopScroll)).ChangeMaxClickCount((1), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
							((YIUILoopScroll<cfg.Cultivation.CCultivationScript, Item_Tab>)(matchRecordView.tabLoopScroll)).SetDataRefresh((IList<cfg.Cultivation.CCultivationScript>)(matchRecordView.tabDatas), (((MatchRecordView)(matchRecordView)).GetTabIndex()));
							matchRecordView.operateDataList = matchRecordView.allDatas;
							((MatchRecordView)(matchRecordView)).InitSelectedData((List<MemoryCardBriefData>)(selectedDatas));
							((MatchRecordView)(matchRecordView)).SortData((MatchRecordView.FilterCondition)(0), (0), (((byte)(1))) != 0);
							((MatchRecordView)(matchRecordView)).SetEmptyTipsVisible();
							((ETTask)(((YIUILoopScroll<MemoryCardBriefData, MatchRecordInfoItem>)(matchRecordView.loopScroll)).PlayElementAnimEvent((UIAnimationAdapter.UIAnimEvent)(0), (((byte)(0))) != 0))).Coroutine();
							((ETTask)(((YIUILoopScroll<cfg.Cultivation.CCultivationScript, Item_Tab>)(matchRecordView.tabLoopScroll)).PlayElementAnimEvent((UIAnimationAdapter.UIAnimEvent)(ExprUtility.Multiply((-1691519837), (0))), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).Coroutine();
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_0389;
						case 3:
							Log.LogWarning((string)("[MemoryCardSelectPanel] 请求结算数据失败，将使用本地数据"));
							goto IL_0349;
						default:
							num2 = ((num == ExprUtility.Xor((-2097817526), (-2097817525))) ? 11 : 8);
							continue;
						case 7:
							matchRecordView4 = matchRecordView3;
							num3 = scriptID;
							goto IL_041e;
						case 10:
							matchRecordView2.scriptId = scriptId;
							matchRecordView._selectCount = selectCount;
							matchRecordView.currentMode = mode;
							((MatchRecordView)(matchRecordView)).InitializeByMode();
							eTTask2 = ((ETTask<bool>)(((MatchRecordView)(matchRecordView)).RequestSelectDataAsync())).GetAwaiter();
							if (!((ETTask<bool>)(eTTask2)).IsCompleted)
							{
								num2 = 6;
								continue;
							}
							goto IL_0123;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								flag = (byte)(1) != 0;
								break;
							}
							IL_0123:
							num2 = 5;
							continue;
							IL_0389:
							num2 = 1;
							continue;
							IL_0349:
							num2 = 9;
							continue;
							IL_041e:
							scriptId = num3;
							matchRecordView2 = matchRecordView4;
							num2 = 10;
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
		private struct <OnOpen>d__58 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public MatchRecordSelectParam param;

			public MatchRecordView <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				MatchRecordView matchRecordView = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num == 0) ? 16 : 15);
					<>c__DisplayClass58_0 obj = default;
					MatchRecordView matchRecordView7 = default;
					MatchRecordView matchRecordView2 = default;
					MatchRecordView matchRecordView10 = default;
					MatchRecordView matchRecordView4 = default;
					MatchRecordView matchRecordView6 = default;
					ETTask<bool> eTTask2 = default;
					MemoryCardBriefData memoryCardBriefData2 = default;
					MatchRecordView matchRecordView14 = default;
					int selectCount = default;
					MatchRecordView matchRecordView12 = default;
					int scriptId2 = default;
					ETTask eTTask = default;
					MemoryCardBriefData memoryCardBriefData = default;
					MatchRecordView matchRecordView9 = default;
					int maxSelectCount = default;
					MatchRecordView matchRecordView3 = default;
					int scriptId = default;
					while (true)
					{
						MatchRecordView matchRecordView13;
						int num5;
						MatchRecordView matchRecordView15;
						int num6;
						MatchRecordView matchRecordView11;
						int num4;
						MatchRecordView matchRecordView8;
						int num3;
						switch (num2)
						{
						case 11:
							if (obj.param.ScriptIDs.Count > 0)
							{
								num2 = 8;
								continue;
							}
							goto IL_034a;
						case 3:
							matchRecordView13 = matchRecordView7;
							num5 = ((cfg.Cultivation.CCultivationScript)(matchRecordView.tabDatas[ExprUtility.Multiply((-1691519837), (0))])).ID;
							goto IL_086e;
						case 12:
							Log.Error((string)("[MatchRecordView] 未请求到数据"));
							flag = (byte)(0) != 0;
							break;
						case 25:
							matchRecordView._selectCompleteAction = obj.param.OnComplete;
							if (obj.param.MaxSelectCount > ExprUtility.Multiply((-1691519837), (0)))
							{
								matchRecordView2 = matchRecordView;
								num2 = 20;
							}
							else
							{
								matchRecordView2 = matchRecordView;
								num2 = 1;
							}
							continue;
						case 26:
							matchRecordView15 = matchRecordView10;
							num6 = 1;
							goto IL_07fa;
						case 21:
							matchRecordView._isLimitTab = (uint)obj.param.ScriptID > (uint)(0);
							matchRecordView._displayTabs = matchRecordView.tabDatas;
							num2 = ((obj.param.ScriptID != 0) ? 13 : 0);
							continue;
						case 20:
							matchRecordView11 = matchRecordView2;
							num4 = obj.param.MaxSelectCount;
							goto IL_07ce;
						case 30:
						{
							MatchRecordView matchRecordView5 = matchRecordView4;
							if (matchRecordView._displayTabs.Count <= ExprUtility.Multiply((-1691519837), (0)))
							{
								matchRecordView6 = matchRecordView5;
								num2 = 9;
							}
							else
							{
								matchRecordView6 = matchRecordView5;
								num2 = 31;
							}
							continue;
						}
						case 27:
							num2 = ((!((ETTask<bool>)(eTTask2)).GetResult()) ? 12 : 19);
							continue;
						default:
							num2 = ((num != ExprUtility.Xor((-2097817526), (-2097817525))) ? 6 : 10);
							continue;
						case 17:
							matchRecordView13 = matchRecordView7;
							num5 = ((MemoryCardBriefData)(memoryCardBriefData2)).ScriptID;
							goto IL_086e;
						case 2:
							matchRecordView15 = matchRecordView10;
							num6 = obj.param.SelectCount;
							goto IL_07fa;
						case 24:
							matchRecordView14._selectCount = selectCount;
							matchRecordView._excludeCardIds = obj.param.ExcludeCardIDs;
							matchRecordView._externalSelectedDatas = obj.param.ExternalSelectedDatas;
							matchRecordView.currentMode = obj.param.Mode;
							((MatchRecordView)(matchRecordView)).InitializeByMode();
							((MatchRecordView)(matchRecordView)).InitSelectedData((List<MemoryCardBriefData>)(obj.param.SelectedDatas));
							((MatchRecordView)(matchRecordView)).RefreshSelectCardCountContent();
							if (obj.param.ScriptIDs != null)
							{
								num2 = 11;
								continue;
							}
							goto IL_034a;
						case 7:
							matchRecordView12.scriptId = scriptId2;
							goto IL_076d;
						case 13:
							matchRecordView.scriptId = obj.param.ScriptID;
							goto IL_076d;
						case 14:
							Log.LogError((string)("[MatchRecordView] MatchRecordSelectParam 不能为空"));
							flag = (byte)(0) != 0;
							break;
						case 1:
							matchRecordView11 = matchRecordView2;
							num4 = 1;
							goto IL_07ce;
						case 4:
							eTTask2 = ((ETTask<bool>)(((MatchRecordView)(matchRecordView)).RequestSelectDataAsync())).GetAwaiter();
							if (!((ETTask<bool>)(eTTask2)).IsCompleted)
							{
								num2 = 18;
								continue;
							}
							goto IL_06d9;
						case 31:
							matchRecordView8 = matchRecordView6;
							num3 = ((cfg.Cultivation.CCultivationScript)(matchRecordView._displayTabs[0])).ID;
							goto IL_0842;
						case 19:
							((MatchRecordView)(matchRecordView)).FilterAllDatasByCurrentScript();
							((MatchRecordView)(matchRecordView)).ApplyExcludeFilter();
							((YIUILoopScroll<cfg.Cultivation.CCultivationScript, Item_Tab>)(matchRecordView.tabLoopScroll)).ChangeMaxClickCount((ExprUtility.Xor((-2097817526), (-2097817525))), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
							((YIUILoopScroll<cfg.Cultivation.CCultivationScript, Item_Tab>)(matchRecordView.tabLoopScroll)).SetDataRefresh((IList<cfg.Cultivation.CCultivationScript>)(matchRecordView._displayTabs), (((MatchRecordView)(matchRecordView)).GetTabIndex()));
							matchRecordView.operateDataList = matchRecordView.allDatas;
							((MatchRecordView)(matchRecordView)).SortData((MatchRecordView.FilterCondition)(ExprUtility.Multiply((-1691519837), (0))), (0), (((byte)(1))) != 0);
							((MatchRecordView)(matchRecordView)).SetEmptyTipsVisible();
							((ETTask)(((YIUILoopScroll<MemoryCardBriefData, MatchRecordInfoItem>)(matchRecordView.loopScroll)).PlayElementAnimEvent((UIAnimationAdapter.UIAnimEvent)(0), (((byte)(0))) != 0))).Coroutine();
							((ETTask)(((YIUILoopScroll<cfg.Cultivation.CCultivationScript, Item_Tab>)(matchRecordView.tabLoopScroll)).PlayElementAnimEvent((UIAnimationAdapter.UIAnimEvent)(0), (((byte)(0))) != 0))).Coroutine();
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 23;
								continue;
							}
							goto IL_0203;
						case 18:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
							return;
						case 29:
							matchRecordView8 = matchRecordView4;
							num3 = ((MemoryCardBriefData)(memoryCardBriefData)).ScriptID;
							goto IL_0842;
						case 22:
							matchRecordView9._maxSelectCount = maxSelectCount;
							if (obj.param.SelectCount > ExprUtility.Multiply((-1691519837), (0)))
							{
								matchRecordView10 = matchRecordView;
								num2 = 2;
							}
							else
							{
								matchRecordView10 = matchRecordView;
								num2 = 26;
							}
							continue;
						case 16:
							eTTask2 = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_06d9;
						case 9:
							matchRecordView8 = matchRecordView6;
							num3 = obj.param.ScriptIDs[ExprUtility.Multiply((-1691519837), (0))];
							goto IL_0842;
						case 10:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0203;
						case 23:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 0:
							memoryCardBriefData2 = ((IEnumerable<MemoryCardBriefData>)(matchRecordView.currentSelectDataList)).FirstOrDefault((Func<MemoryCardBriefData, bool>)(new Func<MemoryCardBriefData, bool>(obj.<OnOpen>b__3)));
							if (memoryCardBriefData2 == null)
							{
								matchRecordView7 = matchRecordView;
								num2 = 3;
							}
							else
							{
								matchRecordView7 = matchRecordView;
								num2 = 17;
							}
							continue;
						case 8:
							matchRecordView._isLimitTab = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							matchRecordView._displayTabs = ((IEnumerable<cfg.Cultivation.CCultivationScript>)(((IEnumerable<cfg.Cultivation.CCultivationScript>)(matchRecordView.tabDatas)).Where((Func<cfg.Cultivation.CCultivationScript, bool>)(new Func<cfg.Cultivation.CCultivationScript, bool>(obj.<OnOpen>b__0))))).ToList();
							memoryCardBriefData = ((IEnumerable<MemoryCardBriefData>)(matchRecordView.currentSelectDataList)).FirstOrDefault((Func<MemoryCardBriefData, bool>)(new Func<MemoryCardBriefData, bool>(obj.<OnOpen>b__1)));
							if (memoryCardBriefData == null)
							{
								matchRecordView4 = matchRecordView;
								num2 = 30;
							}
							else
							{
								matchRecordView4 = matchRecordView;
								num2 = 29;
							}
							continue;
						case 28:
							matchRecordView3.scriptId = scriptId;
							goto IL_076d;
						case 6:
							obj = new <>c__DisplayClass58_0();
							obj.param = param;
							obj.<>4__this = <>4__this;
							((MatchRecordView)(matchRecordView)).ResetOpenState();
							num2 = ((obj.param != null) ? 25 : 14);
							continue;
						case 5:
							{
								((ETTask)(eTTask)).GetResult();
								flag = (byte)(1) != 0;
								break;
							}
							IL_034a:
							num2 = 21;
							continue;
							IL_07ce:
							maxSelectCount = num4;
							matchRecordView9 = matchRecordView11;
							num2 = 22;
							continue;
							IL_0203:
							num2 = 5;
							continue;
							IL_0842:
							scriptId2 = num3;
							matchRecordView12 = matchRecordView8;
							num2 = 7;
							continue;
							IL_06d9:
							num2 = 27;
							continue;
							IL_076d:
							num2 = 4;
							continue;
							IL_086e:
							scriptId = num5;
							matchRecordView3 = matchRecordView13;
							num2 = 28;
							continue;
							IL_07fa:
							selectCount = num6;
							matchRecordView14 = matchRecordView15;
							num2 = 24;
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
		private struct <OnOpen>d__59 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public MatchRecordView <>4__this;

			public int scriptID;

			public MatchRecordPanelMode mode;

			public Action<MemoryCardDetailData> action;

			public int storyId;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				MatchRecordView matchRecordView = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 6 : 3);
					ETTask eTTask = default;
					ETTask<bool> eTTask2 = default;
					while (true)
					{
						switch (num2)
						{
						case 4:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							matchRecordView._action = action;
							matchRecordView._storyId = storyId;
							((YIUILoopScroll<cfg.Cultivation.CCultivationScript, Item_Tab>)(matchRecordView.tabLoopScroll)).ChangeMaxClickCount((1), (((byte)(1))) != 0);
							((YIUILoopScroll<cfg.Cultivation.CCultivationScript, Item_Tab>)(matchRecordView.tabLoopScroll)).SetDataRefresh((IList<cfg.Cultivation.CCultivationScript>)(matchRecordView.tabDatas), (((MatchRecordView)(matchRecordView)).GetTabIndex()));
							matchRecordView.operateDataList = matchRecordView.allDatas;
							((MatchRecordView)(matchRecordView)).FiltrateMemoryCardList((storyId));
							((YIUILoopScroll<MemoryCardBriefData, MatchRecordInfoItem>)(matchRecordView.loopScroll)).SetDataRefresh((IList<MemoryCardBriefData>)(matchRecordView.operateDataList));
							((MatchRecordView)(matchRecordView)).SetEmptyTipsVisible();
							((ETTask)(((YIUILoopScroll<MemoryCardBriefData, MatchRecordInfoItem>)(matchRecordView.loopScroll)).PlayElementAnimEvent((UIAnimationAdapter.UIAnimEvent)(ExprUtility.Multiply((-1691519837), (0))), (((byte)(0))) != 0))).Coroutine();
							((ETTask)(((YIUILoopScroll<cfg.Cultivation.CCultivationScript, Item_Tab>)(matchRecordView.tabLoopScroll)).PlayElementAnimEvent((UIAnimationAdapter.UIAnimEvent)(0), (((byte)(0))) != 0))).Coroutine();
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_0318;
						case 9:
							if (!((ETTask<bool>)(eTTask2)).GetResult())
							{
								num2 = 5;
								continue;
							}
							goto IL_0242;
						default:
							num2 = ((num != ExprUtility.Xor((-2097817526), (-2097817525))) ? 2 : 7);
							continue;
						case 7:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0318;
						case 2:
							((MatchRecordView)(matchRecordView)).ResetOpenState();
							matchRecordView._isLimitTab = (uint)scriptID > (uint)(0);
							matchRecordView.scriptId = scriptID;
							matchRecordView.currentMode = mode;
							((MatchRecordView)(matchRecordView)).InitializeByMode();
							eTTask2 = ((ETTask<bool>)(((MatchRecordView)(matchRecordView)).RequestSelectDataAsync())).GetAwaiter();
							if (!((ETTask<bool>)(eTTask2)).IsCompleted)
							{
								num2 = 8;
								continue;
							}
							goto IL_00b0;
						case 8:
							num = (<>1__state = 0);
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
							return;
						case 3:
							eTTask2 = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00b0;
						case 5:
							Log.LogWarning((string)("[MemoryCardSelectPanel] 请求结算数据失败，将使用本地数据"));
							goto IL_0242;
						case 0:
							{
								((ETTask)(eTTask)).GetResult();
								flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
								break;
							}
							IL_0242:
							num2 = 1;
							continue;
							IL_00b0:
							num2 = 9;
							continue;
							IL_0318:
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
					((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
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
		private struct <PlayByAnimEventHide>d__48 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public MatchRecordView <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				MatchRecordView matchRecordView = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 0 : 1);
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
						{
							matchRecordView._listsHidByHideAnim = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
							ETTask[] array = new ETTask[2];
							array[0] = ((MatchRecordView)(matchRecordView)).<>n__1();
							array[1] = ((MatchRecordView)(matchRecordView)).PlayListElementAnim((UIAnimationAdapter.UIAnimEvent)(1));
							eTTask = ((ETTask)(ETTaskHelper.WaitAll((array)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_012e;
						}
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_012e;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_012e:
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
		private struct <PlayByAnimEventShow>d__47 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public MatchRecordView <>4__this;

			private UIAnimSetting <savedSetting>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				MatchRecordView matchRecordView = <>4__this;
				try
				{
					if (num == 0)
					{
						goto IL_0158;
					}
					int num2 = 0;
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							matchRecordView._listsHidByHideAnim = (byte)(0) != 0;
							((ETTask)(((MatchRecordView)(matchRecordView)).PlayListElementAnim((UIAnimationAdapter.UIAnimEvent)(ExprUtility.Multiply((-1691519837), (0)))))).Coroutine();
							goto IL_00f1;
						case 5:
							if (matchRecordView._listsHidByHideAnim)
							{
								num2 = 2;
								continue;
							}
							goto IL_00f1;
						default:
							if (num != ExprUtility.Xor((-2097817526), (-2097817525)))
							{
								num2 = 5;
								continue;
							}
							num2 = 0;
							goto IL_02ee;
						case 1:
							if (matchRecordView.currentMode == MatchRecordPanelMode.Browse)
							{
								num2 = 3;
								continue;
							}
							goto IL_0310;
						case 4:
							<savedSetting>5__2 = ((MatchRecordViewBase)(matchRecordView)).u_ComNode_BottomUIAnimationAdapter.animSetting;
							((MatchRecordViewBase)(matchRecordView)).u_ComNode_BottomUIAnimationAdapter.animSetting = null;
							break;
						case 3:
							{
								if ((UnityEngine.Object)(((MatchRecordViewBase)(matchRecordView)).u_ComNode_BottomUIAnimationAdapter) != (UnityEngine.Object)(null))
								{
									num2 = 4;
									continue;
								}
								goto IL_0310;
							}
							IL_02ee:
							while (true)
							{
								switch (num2)
								{
								default:
									eTTask = ((ETTask)(((MatchRecordView)(matchRecordView)).<>n__0())).GetAwaiter();
									if (!((ETTask)(eTTask)).IsCompleted)
									{
										num2 = 1;
										continue;
									}
									goto IL_0307;
								case 0:
									eTTask = (ETTask)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_0307;
								case 1:
									num = (<>1__state = 1);
									<>u__1 = eTTask;
									((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
									return;
								case 3:
									{
										((ETTask)(eTTask)).GetResult();
										break;
									}
									IL_0307:
									num2 = 3;
									continue;
								}
								break;
							}
							goto end_IL_0037;
							IL_0310:
							num2 = 2;
							goto IL_02ee;
							IL_00f1:
							num2 = 1;
							continue;
						}
						goto IL_0158;
						continue;
						end_IL_0037:
						break;
					}
					goto end_IL_002b;
					IL_0158:
					try
					{
						num2 = ((num == 0) ? 2 : 3);
						while (true)
						{
							switch (num2)
							{
							case 2:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_01e1;
							default:
								eTTask = ((ETTask)(((MatchRecordView)(matchRecordView)).<>n__0())).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 0;
									continue;
								}
								goto IL_01e1;
							case 0:
								num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 1:
								{
									((ETTask)(eTTask)).GetResult();
									break;
								}
								IL_01e1:
								num2 = 1;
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
							case 1:
								((GameObject)(((UnityEngine.Component)(((MatchRecordViewBase)(matchRecordView)).u_ComNode_BottomRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
								break;
							case 2:
								((MatchRecordViewBase)(matchRecordView)).u_ComNode_BottomUIAnimationAdapter.animSetting = <savedSetting>5__2;
								if ((UnityEngine.Object)(((MatchRecordViewBase)(matchRecordView)).u_ComNode_BottomRectTransform) != (UnityEngine.Object)(null))
								{
									num2 = 1;
									continue;
								}
								break;
							default:
								if (num < 0)
								{
									num2 = 2;
									continue;
								}
								break;
							}
							break;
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
		private struct <PlayListElementAnim>d__49 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public MatchRecordView <>4__this;

			public UIAnimationAdapter.UIAnimEvent animEvent;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				MatchRecordView matchRecordView = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 1 : 7);
					ETTask eTTask7 = default;
					ETTask eTTask5 = default;
					ETTask eTTask4 = default;
					ETTask eTTask = default;
					while (true)
					{
						ETTask eTTask2;
						ETTask eTTask3;
						switch (num2)
						{
						case 0:
							eTTask7 = eTTask5;
							num2 = ((matchRecordView.tabLoopScroll != null) ? 4 : 9);
							continue;
						case 3:
							eTTask2 = ((YIUILoopScroll<MemoryCardBriefData, MatchRecordInfoItem>)(matchRecordView.loopScroll)).PlayElementAnimEvent((UIAnimationAdapter.UIAnimEvent)((int)animEvent), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
							goto IL_0211;
						case 2:
						{
							ETTask eTTask6 = eTTask4;
							ETTask[] array = new ETTask[2];
							array[ExprUtility.Multiply((-1691519837), (0))] = eTTask7;
							array[ExprUtility.Xor((-2097817526), (-2097817525))] = eTTask6;
							eTTask = ((ETTask)(ETTaskHelper.WaitAll((array)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 8;
								continue;
							}
							goto IL_0095;
						}
						default:
							num2 = ((matchRecordView.loopScroll != null) ? 3 : 5);
							continue;
						case 9:
							eTTask3 = ETTask.CompletedTask;
							goto IL_021f;
						case 4:
							eTTask3 = ((YIUILoopScroll<cfg.Cultivation.CCultivationScript, Item_Tab>)(matchRecordView.tabLoopScroll)).PlayElementAnimEvent((UIAnimationAdapter.UIAnimEvent)((int)animEvent), (((byte)(0))) != 0);
							goto IL_021f;
						case 7:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0095;
						case 5:
							eTTask2 = ETTask.CompletedTask;
							goto IL_0211;
						case 8:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 6:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_021f:
							eTTask4 = eTTask3;
							num2 = 2;
							continue;
							IL_0211:
							eTTask5 = eTTask2;
							num2 = 0;
							continue;
							IL_0095:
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
		private struct <PrefetchDetails>d__127 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public MatchRecordView <>4__this;

			private int <version>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				MatchRecordView matchRecordView = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 1 : 7);
					ETTask<bool> eTTask = default;
					List<int> list = default;
					while (true)
					{
						switch (num2)
						{
						case 3:
							eTTask = ((ETTask<bool>)(((MatchRecordView)(matchRecordView)).RequestBatch((List<int>)(list), (<version>5__2)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 6;
								continue;
							}
							goto IL_00f8;
						case 4:
							list = ((MatchRecordView)(matchRecordView)).TakeNextBatch();
							if (list.Count != 0)
							{
								num2 = 3;
								continue;
							}
							goto IL_00ad;
						case 10:
							if (!((MatchRecordView)(matchRecordView)).HasPendingInWindow())
							{
								break;
							}
							num2 = 5;
							continue;
						case 1:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00f8;
						case 0:
							matchRecordView._isRequesting = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							break;
						case 5:
							matchRecordView._isRequesting = (byte)(1) != 0;
							<version>5__2 = matchRecordView._detailVersion;
							goto IL_00cc;
						case 9:
							if (!((ETTask<bool>)(eTTask)).GetResult())
							{
								goto IL_00ad;
							}
							goto IL_00cc;
						case 8:
							if (<version>5__2 == matchRecordView._detailVersion)
							{
								num2 = 0;
								continue;
							}
							break;
						case 2:
							if (<version>5__2 != matchRecordView._detailVersion)
							{
								goto IL_00ad;
							}
							num2 = 4;
							continue;
						default:
							if (((MatchRecordView)(matchRecordView)).CanPrefetch())
							{
								num2 = 10;
								continue;
							}
							break;
						case 6:
							{
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							}
							IL_00f8:
							num2 = 9;
							continue;
							IL_00ad:
							num2 = 8;
							continue;
							IL_00cc:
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
		private struct <RequestBatch>d__129 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public MatchRecordView <>4__this;

			public List<int> cardIds;

			public int version;

			private List<MemoryCardBriefData> <details>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				MatchRecordView matchRecordView = <>4__this;
				bool flag;
				try
				{
					if (num != 0)
					{
						switch (0)
						{
						}
						<details>5__2 = null;
					}
					int num2;
					try
					{
						num2 = ((num != 0) ? 0 : 3);
						ETTask<List<MemoryCardBriefData>> eTTask = default;
						while (true)
						{
							switch (num2)
							{
							case 3:
								eTTask = (ETTask<List<MemoryCardBriefData>>)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0147;
							default:
								eTTask = ((ETTask<List<MemoryCardBriefData>>)(((MemoryCardComponent)(((Entity)(YIUIComponent.ClientScene)).MemoryCardComp())).RequestMemoryCardDetails((matchRecordView.scriptId), (IEnumerable<int>)(cardIds)))).GetAwaiter();
								if (!((ETTask<List<MemoryCardBriefData>>)(eTTask)).IsCompleted)
								{
									num2 = 1;
									continue;
								}
								goto IL_0147;
							case 1:
								num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 2:
								{
									List<MemoryCardBriefData> list = ((ETTask<List<MemoryCardBriefData>>)(eTTask)).GetResult();
									<details>5__2 = list;
									break;
								}
								IL_0147:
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
						default:
						{
							Exception ex2 = ex;
							Log.LogError((string)("[MatchRecordView] 预加载详情请求异常: {0}"), (string)(ex2.Message));
							break;
						}
						}
					}
					num2 = 6;
					int current = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							flag = (byte)(0) != 0;
							break;
						default:
							num2 = ((version == matchRecordView._detailVersion) ? 3 : 0);
							continue;
						case 2:
							matchRecordView._detailCooldownUntil = 1913848805;
							matchRecordView._batchLimit = Mathf.Min((9), (matchRecordView._batchLimit + 2));
							if (<details>5__2.Count > 0)
							{
								num2 = 5;
								continue;
							}
							goto IL_025b;
						case 3:
							num2 = ((<details>5__2 != null) ? 2 : 4);
							continue;
						case 4:
							matchRecordView._detailCooldownUntil = Time.realtimeSinceStartup + 479382049;
							matchRecordView._batchLimit = Mathf.Max((1), (ExprUtility.Divide((cardIds.Count), (2))));
							flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							break;
						case 5:
							((MatchRecordView)(matchRecordView)).AppendDetailsKeepingOrder((List<MemoryCardBriefData>)(<details>5__2));
							goto IL_025b;
						case 1:
							{
								List<int>.Enumerator enumerator = cardIds.GetEnumerator();
								try
								{
									while (true)
									{
										IL_039a:
										num2 = 0;
										while (true)
										{
											switch (num2)
											{
											default:
												current = enumerator.Current;
												if (!((HashSet<int>)(matchRecordView._loadedDetailIds)).Contains((current)))
												{
													num2 = 1;
													continue;
												}
												break;
											case 1:
												((HashSet<int>)(matchRecordView._noDetailIds)).Add((current));
												break;
											case 0:
												if (enumerator.MoveNext())
												{
													num2 = 2;
													continue;
												}
												goto end_IL_0334;
											}
											goto IL_039a;
											continue;
											end_IL_0334:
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
										default:
											if (num < 0)
											{
												goto IL_03bf;
											}
											break;
										case 0:
											((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
											break;
										}
										break;
										IL_03bf:
										num2 = 0;
									}
								}
								switch (0)
								{
								default:
									((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).FireEvent((new Evt_MatchRecordDetailsLoaded
									{
										CardIds = cardIds
									}));
									flag = (byte)(1) != 0;
									break;
								}
								break;
							}
							IL_025b:
							num2 = 1;
							continue;
						}
						break;
					}
				}
				catch (Exception ex3)
				{
					switch (0)
					{
					}
					Exception ex4 = ex3;
					<>1__state = -2;
					<details>5__2 = null;
					((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex4));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<details>5__2 = null;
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
		private struct <RequestSelectDataAsync>d__73 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public MatchRecordView <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				MatchRecordView matchRecordView = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 5 : 7);
					MatchRecordView matchRecordView5 = default;
					MemoryCardBriefInfoResult memoryCardBriefInfoResult = default;
					ETTask<MemoryCardBriefInfoResult> eTTask = default;
					MatchRecordView matchRecordView4 = default;
					List<MemoryCardBriefData> allDatas = default;
					MatchRecordView matchRecordView2 = default;
					int num3 = default;
					while (true)
					{
						MatchRecordView matchRecordView6;
						List<MemoryCardBriefData> list;
						MatchRecordView matchRecordView3;
						int num4;
						switch (num2)
						{
						case 3:
							matchRecordView6 = matchRecordView5;
							list = new List<MemoryCardBriefData>();
							goto IL_02b1;
						case 6:
							memoryCardBriefInfoResult = ((ETTask<MemoryCardBriefInfoResult>)(eTTask)).GetResult();
							num2 = ((memoryCardBriefInfoResult != null) ? 8 : 4);
							continue;
						case 4:
							Log.LogWarning((string)("[MemoryCardSelectPanel] 没有可用的回忆卡"));
							flag = (byte)(0) != 0;
							break;
						case 0:
							matchRecordView3 = matchRecordView4;
							num4 = 1;
							goto IL_02dd;
						case 7:
							eTTask = (ETTask<MemoryCardBriefInfoResult>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_009b;
						case 8:
							matchRecordView._totalCount = memoryCardBriefInfoResult.TotalCount;
							((TMP_Text)(((MatchRecordViewBase)(matchRecordView)).u_ComTxt_DataTextMeshProUGUI)).text = (string)(((BackpackComponent)(((Entity)(YIUIComponent.ClientScene)).BackpackComp())).GetDurabilityCount().ToString());
							((MatchRecordView)(matchRecordView)).ResetDetailState();
							matchRecordView6 = matchRecordView;
							list = memoryCardBriefInfoResult.IndexList;
							if (list == null)
							{
								allDatas = list;
								matchRecordView5 = matchRecordView6;
								num2 = 3;
								continue;
							}
							goto IL_02b1;
						case 9:
							matchRecordView5.allDatas = allDatas;
							((MatchRecordView)(matchRecordView)).NormalizeLoadedDetails((List<MemoryCardBriefData>)(memoryCardBriefInfoResult.List));
							((TMP_Text)(((MatchRecordViewBase)(matchRecordView)).u_ComTxt_RoecordDataTextMeshProUGUI)).text = (string)(ZString.Format((string)("[{0}/{1}]"), (matchRecordView.allDatas.Count), (matchRecordView._totalCount)));
							if (matchRecordView.allDatas.Count <= 0)
							{
								matchRecordView4 = matchRecordView;
								num2 = 0;
							}
							else
							{
								matchRecordView4 = matchRecordView;
								num2 = 10;
							}
							continue;
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							eTTask = ((ETTask<MemoryCardBriefInfoResult>)(((MemoryCardComponent)(((Entity)(YIUIComponent.ClientScene)).MemoryCardComp())).RequestMemoryCardList((matchRecordView.scriptId), (ZoneMemoryCardSortType)(ExprUtility.Xor((-2097817526), (-2097817525))), (-1)))).GetAwaiter();
							if (!((ETTask<MemoryCardBriefInfoResult>)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_009b;
						case 10:
							matchRecordView3 = matchRecordView4;
							num4 = 0;
							goto IL_02dd;
						case 1:
							{
								((MatchRecordViewBase)(matchRecordView2)).ApplyStateContentshow((MatchRecordViewBase.EContentshow)(num3));
								matchRecordView.operateDataList = matchRecordView.allDatas;
								flag = (byte)(1) != 0;
								break;
							}
							IL_02b1:
							allDatas = list;
							matchRecordView5 = matchRecordView6;
							num2 = 9;
							continue;
							IL_009b:
							num2 = 6;
							continue;
							IL_02dd:
							num3 = num4;
							matchRecordView2 = matchRecordView3;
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
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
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

		private YIUILoopScroll<MemoryCardBriefData, MatchRecordInfoItem> loopScroll;

		private YIUILoopScroll<cfg.Cultivation.CCultivationScript, Item_Tab> tabLoopScroll;

		private bool _listsHidByHideAnim;

		private bool _skipItemAnimReset;

		private List<MemoryCardBriefData> operateDataList = new List<MemoryCardBriefData>();

		private List<MemoryCardBriefData> currentSelectDataList = new List<MemoryCardBriefData>();

		private int _detailSelectCardId;

		private List<MemoryCardBriefData> allDatas = new List<MemoryCardBriefData>();

		private List<MemoryCardBriefData> _detailList = new List<MemoryCardBriefData>();

		private HashSet<int> _loadedDetailIds = new HashSet<int>();

		private int _totalCount;

		private HashSet<int> _noDetailIds = new HashSet<int>();

		private bool _isRequesting;

		private int _detailVersion;

		private float _detailCooldownUntil;

		private const int PRELOAD_AHEAD = 9;

		private const int MAX_REQUEST_BATCH_SIZE = 9;

		private const float FAIL_RETRY_COOLDOWN = 30f;

		private int _batchLimit = 9;

		private List<cfg.Cultivation.CCultivationScript> tabDatas = new List<cfg.Cultivation.CCultivationScript>();

		private List<cfg.Cultivation.CCultivationScript> _displayTabs = new List<cfg.Cultivation.CCultivationScript>();

		private int scriptId;

		private const int RED_POINT_MEMORY_CARD_FULL = 53;

		private HashSet<int> _excludeCardIds;

		private List<MemoryCardBriefData> _externalSelectedDatas;

		private MatchRecordPanelMode currentMode;

		private int _storyId = -1;

		private int _selectCount = ExprUtility.Xor((-2097817526), (-2097817525));

		private bool _isLimitTab;

		private int _maxSelectCount = ExprUtility.Xor((-2097817526), (-2097817525));

		private bool _isInit;

		private const int GuideDurabilityThreshold = 20;

		private const int TabLimitTipsID = 300183;

		private Panel_FilterData panel_FilterData = new Panel_FilterData();

		private Action<MemoryCardDetailData> _action;

		private Action<List<MemoryCardBriefData>> _selectCompleteAction;

		private MemoryCardBriefData _guideDetailSourceData;

		private float _fixDurabilityGuideNotifyTime;

		private const float FixDurabilityGuidePendingTime = 2f;

		private const float FixDurabilityGuideScrollTime = 0.25f;

		private const float GuideCardFullyVisibleTolerance = 0.5f;

		private static readonly Vector3[] s_guideCardCorners = new Vector3[ExprUtility.Add((2018297415), (-2018297411))];

		protected override void Initialize()
		{
			switch (0)
			{
			default:
			{
				((Btn_Common_Big)(((MatchRecordViewBase)(this)).u_UIBtn_Common_Big)).SetBtnAction((UnityAction)(new UnityAction(OnEventSelectCompleteAction)));
				((Btn_Common_Big)(((MatchRecordViewBase)(this)).u_UIBtn_Common_Big)).SetBtnName((string)("确认选择"));
				loopScroll = new YIUILoopScroll<MemoryCardBriefData, MatchRecordInfoItem>(((MatchRecordViewBase)(this)).u_ComLoopScrollHorizontalGroupLoopVerticalScrollRect, ItemRenderer);
				((YIUILoopScroll<MemoryCardBriefData, MatchRecordInfoItem>)(loopScroll)).SetOnClickInfo((string)("u_EventClickItem"), (YIUILoopScroll<MemoryCardBriefData, MatchRecordInfoItem>.OnClickItemEvent)(new YIUILoopScroll<MemoryCardBriefData, MatchRecordInfoItem>.OnClickItemEvent(MatchRecordItemClick)));
				((YIUILoopScroll<MemoryCardBriefData, MatchRecordInfoItem>)(loopScroll)).AddItemReleaseListener((YIUILoopScroll<MemoryCardBriefData, MatchRecordInfoItem>.ListItemRelease)(new YIUILoopScroll<MemoryCardBriefData, MatchRecordInfoItem>.ListItemRelease(OnItemRelease)));
				tabLoopScroll = new YIUILoopScroll<cfg.Cultivation.CCultivationScript, Item_Tab>(((MatchRecordViewBase)(this)).u_ComLoopScrollVerticalLoopVerticalScrollRect, TabItemRenderer);
				((YIUILoopScroll<cfg.Cultivation.CCultivationScript, Item_Tab>)(tabLoopScroll)).SetOnClickInfo((string)("u_EventClickTab"), (YIUILoopScroll<cfg.Cultivation.CCultivationScript, Item_Tab>.OnClickItemEvent)(new YIUILoopScroll<cfg.Cultivation.CCultivationScript, Item_Tab>.OnClickItemEvent(TabItemClick)));
				((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_MatchRecordIsCollect>)(new Action<Evt_MatchRecordIsCollect>(UpdateMatchRecordCollectState)), (((byte)(0))) != 0);
				((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_MatchRecordRename>)(new Action<Evt_MatchRecordRename>(UpdateMatechRecordCustomName)), (((byte)(0))) != 0);
				((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_MatchRecordFixDurablity>)(new Action<Evt_MatchRecordFixDurablity>(UpdateMatchRecordDurablity)), (((byte)(0))) != 0);
				((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_MatchRecordRecycle>)(new Action<Evt_MatchRecordRecycle>(UpdateMatchRecordRecrcle)), (((byte)(0))) != 0);
				((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_MatchRecordDetailsLoaded>)(new Action<Evt_MatchRecordDetailsLoaded>(UpdateMatchRecordDetailsLoaded)), (((byte)(0))) != 0);
				((UnityEvent<Vector2>)(((UnityEngine.UI.YIUILoopScrollRect.LoopScrollRectBase)(((YIUILoopScroll<MemoryCardBriefData, MatchRecordInfoItem>)(loopScroll)).GetScrollRect())).onValueChanged)).AddListener((UnityAction<Vector2>)(new UnityAction<Vector2>(OnLoopScrollValueChanged)));
				List<cfg.Cultivation.CCultivationScript>.Enumerator enumerator = ((cfg.Cultivation.TbCultivationScript)(((Tables)(CfgManager.tables)).TbCultivationScript)).DataList.GetEnumerator();
				int num;
				try
				{
					cfg.Cultivation.CCultivationScript current = default;
					while (true)
					{
						IL_02c3:
						num = 0;
						while (true)
						{
							switch (num)
							{
							case 0:
								if (!enumerator.MoveNext())
								{
									goto end_IL_0247;
								}
								num = 1;
								continue;
							default:
								current = enumerator.Current;
								if (((cfg.Cultivation.CCultivationScript)(current)).Type == cfg.Cultivation.EScriptType.Cultivation)
								{
									num = 3;
									continue;
								}
								break;
							case 2:
								tabDatas.Add(current);
								break;
							case 3:
								if (((cfg.Cultivation.CCultivationScript)(current)).Visiable == (1))
								{
									num = 2;
									continue;
								}
								break;
							}
							goto IL_02c3;
							continue;
							end_IL_0247:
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
				List<cfg.Cultivation.CCultivationScript> list2 = default;
				Comparison<cfg.Cultivation.CCultivationScript> comparison2 = default;
				while (true)
				{
					List<cfg.Cultivation.CCultivationScript> list;
					Comparison<cfg.Cultivation.CCultivationScript> comparison;
					switch (num)
					{
					case 4:
						((UnityEngine.Events.UnityEvent)(((Button)(((MatchRecordViewBase)(this)).u_ComTopBarUIButton)).onClick)).AddListener((UnityAction)(new UnityAction(ClickTips)));
						if ((UnityEngine.Object)(((MatchRecordViewBase)(this)).u_ComTxt_TitleTextMeshProUGUI) != (UnityEngine.Object)(null))
						{
							num = 0;
							continue;
						}
						return;
					case 3:
						((GameObject)(((UnityEngine.Component)(((MatchRecordViewBase)(this)).u_ComNode_BottomRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
						goto IL_0549;
					case 5:
						list2.Sort(comparison2);
						_displayTabs = tabDatas;
						panel_FilterData.FilterOptionsBP = (BindableProperty<List<FilterOptions>>)(new BindableProperty<List<FilterOptions>>(new List<FilterOptions>
						{
							new FilterOptions
							{
								id = ExprUtility.Multiply((-1691519837), (0)),
								name = "分数",
								isSelect = new BindableProperty<bool>((byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0)
							},
							new FilterOptions
							{
								id = (1),
								name = "稀有度"
							},
							new FilterOptions
							{
								id = 2,
								name = "耐久度"
							},
							new FilterOptions
							{
								id = 3,
								name = "收藏"
							}
						}));
						panel_FilterData.MaxSelectCount = ExprUtility.Xor((-2097817526), (-2097817525));
						panel_FilterData.MinSelectCount = ExprUtility.Xor((-2097817526), (-2097817525));
						((Panel_Filter)(((MatchRecordViewBase)(this)).u_UIPanel_Filter)).Init((Panel_FilterData)(panel_FilterData));
						((BindableProperty<List<FilterOptions>>)(panel_FilterData.SelectOptionsBP)).Register((Action<List<FilterOptions>>)(new Action<List<FilterOptions>>(OnFilterOptionsChange)));
						((BindableProperty<int>)(panel_FilterData.SortBy)).Register((Action<int>)(new Action<int>(OnSortByChange)));
						if ((UnityEngine.Object)(((MatchRecordViewBase)(this)).u_ComNode_BottomRectTransform) != (UnityEngine.Object)(null))
						{
							num = 3;
							continue;
						}
						goto IL_0549;
					case 1:
						list = list2;
						comparison = (<>c.<>9__43_0 = (cfg.Cultivation.CCultivationScript a, cfg.Cultivation.CCultivationScript b) => ((cfg.Cultivation.CCultivationScript)(a)).Order.CompareTo(((cfg.Cultivation.CCultivationScript)(b)).Order));
						break;
					default:
						list = tabDatas;
						comparison = <>c.<>9__43_0;
						if (comparison == null)
						{
							comparison2 = comparison;
							list2 = list;
							num = 1;
							continue;
						}
						break;
					case 0:
						{
							((TMP_Text)(((MatchRecordViewBase)(this)).u_ComTxt_TitleTextMeshProUGUI)).text = (string)(Lang.GetText((300893), (((byte)(0))) != 0));
							return;
						}
						IL_0549:
						num = 4;
						continue;
					}
					comparison2 = comparison;
					list2 = list;
					num = 5;
				}
			}
			}
		}

		protected override void Start()
		{
		}

		protected override void OnEnable()
		{
			int num = 2;
			RedPointComponent redPointComponent2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
				{
					RedPointComponent redPointComponent = redPointComponent2;
					System.Action action = OnMemoryCardFullRedPointChanged;
					int[] array = new int[ExprUtility.Xor((-2097817526), (-2097817525))];
					array[ExprUtility.Multiply((-1691519837), (0))] = ExprUtility.Xor((-913963586), (-913963637));
					((RedPointComponent)(redPointComponent)).SubscribeRedPointChange((System.Action)(action), (array));
					goto case 0;
				}
				case 0:
					num = 1;
					continue;
				case 1:
					((MatchRecordView)(this)).RefreshTabFullTags();
					return;
				}
				((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).RegisterEvent((Action<Evt_NewbieGuideFindTargetUI>)(new Action<Evt_NewbieGuideFindTargetUI>(OnFindGuideTarget)), (((byte)(0))) != 0);
				RedPointComponent redPointComponent3 = ((Entity)(YIUIComponent.ClientScene)).RedPointComp();
				if (redPointComponent3 == null)
				{
					redPointComponent2 = redPointComponent3;
					num = 0;
				}
				else
				{
					redPointComponent2 = redPointComponent3;
					num = 3;
				}
			}
		}

		protected override void OnDisable()
		{
			int num = 2;
			RedPointComponent redPointComponent = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return;
				case 1:
					((RedPointComponent)(redPointComponent)).UnSubscribeRedPointChange((System.Action)(new System.Action(OnMemoryCardFullRedPointChanged)));
					return;
				}
				((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).UnRegisterEvent((Action<Evt_NewbieGuideFindTargetUI>)(new Action<Evt_NewbieGuideFindTargetUI>(OnFindGuideTarget)));
				RedPointComponent redPointComponent2 = ((Entity)(YIUIComponent.ClientScene)).RedPointComp();
				if (redPointComponent2 == null)
				{
					redPointComponent = redPointComponent2;
					num = 0;
				}
				else
				{
					redPointComponent = redPointComponent2;
					num = 1;
				}
			}
		}

		[AsyncStateMachine(typeof(<PlayByAnimEventShow>d__47))]
		public unsafe override ETTask PlayByAnimEventShow()
		{
			<PlayByAnimEventShow>d__47 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<PlayByAnimEventHide>d__48))]
		public unsafe override ETTask PlayByAnimEventHide()
		{
			<PlayByAnimEventHide>d__48 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<PlayListElementAnim>d__49))]
		private unsafe ETTask PlayListElementAnim(UIAnimationAdapter.UIAnimEvent animEvent)
		{
			<PlayListElementAnim>d__49 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.animEvent = animEvent;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void OnDestroy()
		{
			UnityEngine.UI.YIUILoopScrollRect.LoopScrollRect loopScrollRect = default;
						goto __obf_state_532_default;
			__obf_state_532_default:
				((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_MatchRecordIsCollect>)(new Action<Evt_MatchRecordIsCollect>(UpdateMatchRecordCollectState)));
				((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_MatchRecordFixDurablity>)(new Action<Evt_MatchRecordFixDurablity>(UpdateMatchRecordDurablity)));
				((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_MatchRecordRecycle>)(new Action<Evt_MatchRecordRecycle>(UpdateMatchRecordRecrcle)));
				((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_MatchRecordDetailsLoaded>)(new Action<Evt_MatchRecordDetailsLoaded>(UpdateMatchRecordDetailsLoaded)));
				((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_MatchRecordRename>)(new Action<Evt_MatchRecordRename>(UpdateMatechRecordCustomName)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
				if (loopScroll != null)
				{
					goto __obf_state_532_2;
				}
				goto IL_001e;
			__obf_state_532_0:
				((UnityEvent<Vector2>)(((UnityEngine.UI.YIUILoopScrollRect.LoopScrollRectBase)(loopScrollRect)).onValueChanged)).RemoveListener((UnityAction<Vector2>)(new UnityAction<Vector2>(OnLoopScrollValueChanged)));
				goto IL_001e;
			__obf_state_532_2:
				loopScrollRect = ((YIUILoopScroll<MemoryCardBriefData, MatchRecordInfoItem>)(loopScroll)).GetScrollRect();
				if ((UnityEngine.Object)(loopScrollRect) != (UnityEngine.Object)(null))
				{
					goto __obf_state_532_0;
				}
				goto IL_001e;
			__obf_state_532_3:
				{
					((MatchRecordView)(this)).ResetDetailState();
					((HashSet<int>)(_loadedDetailIds)).Clear();
					((BindableProperty<List<FilterOptions>>)(panel_FilterData.SelectOptionsBP)).UnRegister((Action<List<FilterOptions>>)(new Action<List<FilterOptions>>(OnFilterOptionsChange)));
					((BindableProperty<int>)(panel_FilterData.SortBy)).UnRegister((Action<int>)(new Action<int>(OnSortByChange)));
					((Btn_Common_Big)(((MatchRecordViewBase)(this)).u_UIBtn_Common_Big)).RemoveBtnAction((UnityAction)(new UnityAction(OnEventSelectCompleteAction)));
					return;
				}
			IL_001e:
				goto __obf_state_532_3;


		}

		private void ResetOpenState()
		{
			int num = 3;
			YIUILoopScroll<cfg.Cultivation.CCultivationScript, Item_Tab> yIUILoopScroll = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					((YIUILoopScroll<cfg.Cultivation.CCultivationScript, Item_Tab>)(yIUILoopScroll)).ClearSelect((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					goto case 0;
				case 0:
					num = 1;
					continue;
				case 1:
					MatchRecordView.SampleListInitHide<MemoryCardBriefData, MatchRecordInfoItem>((YIUILoopScroll<MemoryCardBriefData, MatchRecordInfoItem>)(loopScroll));
					((MatchRecordView)(this)).ResetDetailState();
					MatchRecordView.SampleListInitHide<cfg.Cultivation.CCultivationScript, Item_Tab>((YIUILoopScroll<cfg.Cultivation.CCultivationScript, Item_Tab>)(tabLoopScroll));
					return;
				}
				_listsHidByHideAnim = (byte)(0) != 0;
				_action = null;
				_selectCompleteAction = null;
				_storyId = -1;
				_isLimitTab = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				_isInit = (byte)(0) != 0;
				_selectCount = 1;
				_maxSelectCount = ExprUtility.Xor((-2097817526), (-2097817525));
				_excludeCardIds = null;
				_externalSelectedDatas = null;
				currentSelectDataList.Clear();
				_detailSelectCardId = 0;
				_guideDetailSourceData = null;
				_fixDurabilityGuideNotifyTime = 1913848805;
				_displayTabs = tabDatas;
				YIUILoopScroll<cfg.Cultivation.CCultivationScript, Item_Tab> yIUILoopScroll2 = tabLoopScroll;
				if (yIUILoopScroll2 == null)
				{
					yIUILoopScroll = yIUILoopScroll2;
					num = 0;
				}
				else
				{
					yIUILoopScroll = yIUILoopScroll2;
					num = 2;
				}
			}
		}

		private static void SampleListInitHide<TData, TItem>(YIUILoopScroll<TData, TItem> scroll) where TItem : UIBase
		{
			if (scroll == null)
			{
				return;
			}
			for (int i = scroll.ItemStart; i < scroll.ItemEnd; i += ExprUtility.Xor((-2097817526), (-2097817525)))
			{
				TItem itemByIndex = scroll.GetItemByIndex(i, (byte)ExprUtility.Multiply((-1691519837), (0)) != 0);
				if (itemByIndex != null && !(UnityEngine.Object)(itemByIndex.OwnerGameObject) == (UnityEngine.Object)(null))
				{
					UIAnimationAdapter uIAnimationAdapter = ((GameObject)(itemByIndex.OwnerGameObject)).GetComponent<UIAnimationAdapter>();
					if ((UnityEngine.Object)(uIAnimationAdapter) != (UnityEngine.Object)(null))
					{
						((UIAnimationAdapter)(uIAnimationAdapter)).SampleInitHide();
					}
				}
			}
		}

		[AsyncStateMachine(typeof(<OnOpen>d__53))]
		protected unsafe override ETTask<bool> OnOpen()
		{
			<OnOpen>d__53 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnOpen>d__54))]
		public unsafe ETTask<bool> OnOpen(MatchRecordPanelMode mode)
		{
			<OnOpen>d__54 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.mode = mode;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnOpen>d__55))]
		public unsafe ETTask<bool> OnOpen(MatchRecordPanelMode mode, int scriptID)
		{
			<OnOpen>d__55 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.mode = mode;
			obj.scriptID = scriptID;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnOpen>d__56))]
		public unsafe ETTask<bool> OnOpen(MatchRecordPanelMode mode, int scriptID, List<MemoryCardBriefData> selectedDatas)
		{
			<OnOpen>d__56 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.mode = mode;
			obj.scriptID = scriptID;
			obj.selectedDatas = selectedDatas;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnOpen>d__57))]
		public unsafe ETTask<bool> OnOpen(MatchRecordPanelMode mode, int scriptID, List<MemoryCardBriefData> selectedDatas, int selectCount, int maxSelectCount)
		{
			<OnOpen>d__57 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.mode = mode;
			obj.scriptID = scriptID;
			obj.selectedDatas = selectedDatas;
			obj.selectCount = selectCount;
			obj.maxSelectCount = maxSelectCount;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnOpen>d__58))]
		public unsafe ETTask<bool> OnOpen(MatchRecordSelectParam param)
		{
			<OnOpen>d__58 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.param = param;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnOpen>d__59))]
		public unsafe ETTask<bool> OnOpen(MatchRecordPanelMode mode, int scriptID, Action<MemoryCardDetailData> action, int storyId)
		{
			<OnOpen>d__59 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.mode = mode;
			obj.scriptID = scriptID;
			obj.action = action;
			obj.storyId = storyId;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void ClickTips()
		{
			((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<Panel_SmallTipsPanel, Panel_SmallTipsPanelData>((Panel_SmallTipsPanelData)(new Panel_SmallTipsPanelData
			{
				target = ((MatchRecordViewBase)(this)).u_ComBgRectTransform,
				desc = Lang.GetText((300810), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0),
				title = Lang.GetText((0x15EA47B2 ^ 367972539), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0),
				corner = (TipsAlignCorner)2,
				dir = (TipsAlignDir)2,
				pivotOnVisualCorner = ((byte)(1) != 0),
				offset = new Vector2(1913848805, 1819999228)
			}), (EWindowOpenOption)(0)))).Coroutine();
		}

		private void OnFindGuideTarget(Evt_NewbieGuideFindTargetUI evt)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 3:
					if (evt.Type != (EGuideSpecialTargetType)13)
					{
						num = 10;
						break;
					}
					goto IL_00bc;
				case 7:
					evt.Result = ((MatchRecordView)(this)).FindMatchRecordCellDurabilityRect((string)(evt.Param));
					return;
				case 2:
					num = ((evt.Type == (EGuideSpecialTargetType)13) ? 9 : 8);
					break;
				case 10:
					if (evt.Type != (EGuideSpecialTargetType)(14))
					{
						return;
					}
					goto IL_00bc;
				case 9:
					evt.Result = ((MatchRecordView)(this)).FindMatchRecordCellDetailRect((string)(evt.Param));
					return;
				case 0:
					evt.Result = ((MatchRecordView)(this)).FindMatchRecordItemByOrder((string)(evt.Param));
					return;
				case 6:
					num = ((evt.Type == (EGuideSpecialTargetType)300107) ? 4 : 3);
					break;
				case 8:
					if (evt.Type == (EGuideSpecialTargetType)(14))
					{
						num = 7;
						break;
					}
					return;
				default:
					if ((UnityEngine.Object)(evt.Result) != (UnityEngine.Object)(null))
					{
						return;
					}
					num = 5;
					break;
				case 4:
					evt.Result = ((MatchRecordView)(this)).FindFirstUnselectedMatchRecordItem();
					return;
				case 5:
					{
						num = ((evt.Type != (EGuideSpecialTargetType)300103) ? 6 : 0);
						break;
					}
					IL_00bc:
					num = 2;
					break;
				}
			}
		}

		public RectTransform FindMatchRecordCellDetailRect(string param)
		{
			return ((MatchRecordView)(this)).FindVisibleMatchRecordCellRect((string)(param), (((byte)(0))) != 0);
		}

		public RectTransform FindMatchRecordCellDurabilityRect(string param)
		{
			return ((MatchRecordView)(this)).FindVisibleMatchRecordCellRect((string)(param), (((byte)(1))) != 0);
		}

		private RectTransform FindVisibleMatchRecordCellRect(string param, bool stamina)
		{
			int num = 7;
			MatchRecordInfoItem matchRecordInfoItem = default;
			int num2 = default;
			object obj = default;
			RectTransform rectTransform = default;
			MemoryCardBriefData memoryCardBriefData = default;
			int result = default;
			UnityEngine.UI.YIUILoopScrollRect.LoopScrollRect loopScrollRect = default;
			while (true)
			{
				RectTransform rectTransform2;
				object obj2;
				switch (num)
				{
				case 11:
					matchRecordInfoItem = ((YIUILoopScroll<MemoryCardBriefData, MatchRecordInfoItem>)(loopScroll)).GetItemByIndex((num2), (((byte)(0))) != 0);
					if (matchRecordInfoItem != null)
					{
						num = (stamina ? 8 : 12);
						break;
					}
					goto IL_00d5;
				case 6:
					if ((UnityEngine.Object)(obj) != (UnityEngine.Object)(null))
					{
						num = 0;
						break;
					}
					goto IL_010a;
				case 3:
				{
					RectTransform rectTransform3 = rectTransform;
					if (MatchRecordView.IsValidGuideTarget((RectTransform)(rectTransform3)))
					{
						return rectTransform3;
					}
					goto IL_00d5;
				}
				case 4:
					Canvas.ForceUpdateCanvases();
					num2 = ((YIUILoopScroll<MemoryCardBriefData, MatchRecordInfoItem>)(loopScroll)).ItemStart;
					goto IL_00e1;
				case 8:
					rectTransform2 = ((MatchRecordInfoItem)(matchRecordInfoItem)).GetStaminaRectTransform((((MemoryCardBriefData)(memoryCardBriefData)).CardID), (result));
					goto IL_0257;
				case 5:
					obj2 = ((UnityEngine.UI.YIUILoopScrollRect.LoopScrollRectBase)(loopScrollRect)).content;
					goto IL_0249;
				case 10:
					loopScrollRect = ((YIUILoopScroll<MemoryCardBriefData, MatchRecordInfoItem>)(loopScroll)).GetScrollRect();
					if ((object)loopScrollRect == null)
					{
						obj2 = null;
						goto IL_0249;
					}
					num = 5;
					break;
				default:
					if (loopScroll != null)
					{
						num = 13;
						break;
					}
					goto IL_0202;
				case 1:
					if (num2 < ((YIUILoopScroll<MemoryCardBriefData, MatchRecordInfoItem>)(loopScroll)).ItemEnd)
					{
						num = 11;
						break;
					}
					return null;
				case 12:
					rectTransform2 = ((MatchRecordInfoItem)(matchRecordInfoItem)).GetDetailRectTransform((((MemoryCardBriefData)(memoryCardBriefData)).CardID), (result));
					goto IL_0257;
				case 0:
					LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)(((UnityEngine.UI.YIUILoopScrollRect.LoopScrollRectBase)(loopScrollRect)).content));
					goto IL_010a;
				case 13:
					if (int.TryParse(param, out result))
					{
						num = 9;
						break;
					}
					goto IL_0202;
				case 2:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_00e1;
				case 9:
					{
						memoryCardBriefData = ((MatchRecordView)(this)).GetFixDurabilityGuideTargetCard();
						if (memoryCardBriefData != null)
						{
							num = 10;
							break;
						}
						return null;
					}
					IL_0257:
					rectTransform = rectTransform2;
					num = 3;
					break;
					IL_00e1:
					num = 1;
					break;
					IL_0202:
					return null;
					IL_00d5:
					num = 2;
					break;
					IL_010a:
					num = 4;
					break;
					IL_0249:
					obj = obj2;
					num = 6;
					break;
				}
			}
		}

		private MemoryCardBriefData GetFixDurabilityGuideTargetCard()
		{
			int num = 0;
			MemoryCardBriefData result = default;
			while (true)
			{
				MemoryCardBriefData memoryCardBriefData;
				switch (num)
				{
				case 1:
					memoryCardBriefData = ((MatchRecordView)(this)).GetFixDurabilityGuideSourceData();
					goto IL_005b;
				default:
					memoryCardBriefData = ((IEnumerable<MemoryCardBriefData>)(currentSelectDataList)).LastOrDefault((Func<MemoryCardBriefData, bool>)((Func<MemoryCardBriefData, bool>)((MemoryCardBriefData data) =>
					{
						int num2;
						if (data != null)
						{
							num2 = 1;
							goto IL_0008;
						}
						goto IL_0085;
						IL_0085:
						num2 = 0;
						goto IL_0008;
						IL_0008:
						while (true)
						{
							switch (num2)
							{
							case 2:
								return ((((MatchRecordView)(this)).IndexOfCardId((((MemoryCardBriefData)(data)).CardID)) < ExprUtility.Multiply((-1691519837), (0))) ? 1 : 0) == 0;
							case 0:
								return (byte)(0) != 0;
							}
							if (((MemoryCardBriefData)(data)).Durability > 20)
							{
								break;
							}
							num2 = 2;
						}
						goto IL_0085;
					})));
					if (memoryCardBriefData == null)
					{
						result = memoryCardBriefData;
						num = 1;
						break;
					}
					goto IL_005b;
				case 2:
					{
						return result;
					}
					IL_005b:
					result = memoryCardBriefData;
					num = 2;
					break;
				}
			}
		}

		private MemoryCardBriefData GetFixDurabilityGuideSourceData()
		{
						goto __obf_state_533_default;
			__obf_state_533_0:
				if (((MemoryCardBriefData)(_guideDetailSourceData)).Durability > 20)
				{
					goto IL_0053;
				}
				goto __obf_state_533_2;
			__obf_state_533_default:
				if (_guideDetailSourceData != null)
				{
					goto __obf_state_533_0;
				}
				goto IL_0053;
			__obf_state_533_2:
				{
					return _guideDetailSourceData;
				}
			IL_0053:
				return null;


		}

		private unsafe bool IsGuideCardFullyVisible(MatchRecordInfoItem item)
		{
			int num;
			if (item != null)
			{
				num = 9;
				goto IL_000c;
			}
			goto IL_0251;
			IL_0251:
			num = 5;
			goto IL_000c;
			IL_000c:
			UnityEngine.UI.YIUILoopScrollRect.LoopScrollRect loopScrollRect = default;
			RectTransform rectTransform = default;
			float y2 = default;
			object obj3 = default;
			object obj4 = default;
			YIUILoopScroll<MemoryCardBriefData, MatchRecordInfoItem> yIUILoopScroll = default;
			object obj2 = default;
			while (true)
			{
				object obj6;
				Rect rect;
				object obj5;
				object obj;
				switch (num)
				{
				case 3:
					obj6 = ((Transform)(((UnityEngine.UI.YIUILoopScrollRect.LoopScrollRectBase)(loopScrollRect)).content)).parent as RectTransform;
					goto IL_02c5;
				case 6:
					return (byte)(0) != 0;
				case 5:
					return (byte)(0) != 0;
				case 0:
				{
					((RectTransform)(((MatchRecordViewBase)(this)).u_ComNode_BottomRectTransform)).GetWorldCorners((s_guideCardCorners));
					rect = ((RectTransform)(rectTransform)).rect;
					float num2 = Mathf.Max((((Rect*)((nint)(&rect)))->yMin), (((Transform)(rectTransform)).InverseTransformPoint((s_guideCardCorners[1])).y));
					((RectTransform)(item.OwnerRectTransform)).GetWorldCorners((s_guideCardCorners));
					float y = ((Transform)(rectTransform)).InverseTransformPoint((s_guideCardCorners[ExprUtility.Multiply((-1691519837), (0))])).y;
					y2 = ((Transform)(rectTransform)).InverseTransformPoint((s_guideCardCorners[2])).y;
					num = ((y >= num2 - 1671585825) ? 10 : 2);
					continue;
				}
				case 11:
					rectTransform = (RectTransform)obj3;
					num = ((UnityEngine.Object)(rectTransform) == (UnityEngine.Object)(null) ? 6 : 0);
					continue;
				case 13:
					if (!(UnityEngine.Object)(obj4) != (UnityEngine.Object)(null))
					{
						obj6 = null;
						goto IL_02c5;
					}
					num = 3;
					continue;
				case 10:
				{
					float num3 = y2;
					rect = ((RectTransform)(rectTransform)).rect;
					return ((!(num3 <= ExprUtility.Add((((Rect*)((nint)(&rect)))->yMax), (1671585825)))) ? 1 : 0) == 0;
				}
				case 1:
					obj5 = null;
					goto IL_02a9;
				case 12:
				{
					YIUILoopScroll<MemoryCardBriefData, MatchRecordInfoItem> yIUILoopScroll2 = loopScroll;
					if (yIUILoopScroll2 == null)
					{
						yIUILoopScroll = yIUILoopScroll2;
						num = 1;
					}
					else
					{
						yIUILoopScroll = yIUILoopScroll2;
						num = 4;
					}
					continue;
				}
				case 4:
					obj5 = ((YIUILoopScroll<MemoryCardBriefData, MatchRecordInfoItem>)(yIUILoopScroll)).GetScrollRect();
					goto IL_02a9;
				case 8:
					loopScrollRect = (UnityEngine.UI.YIUILoopScrollRect.LoopScrollRect)obj2;
					if ((object)loopScrollRect != null)
					{
						num = 7;
						continue;
					}
					obj = null;
					goto IL_02b7;
				case 7:
					obj = ((UnityEngine.UI.YIUILoopScrollRect.LoopScrollRectBase)(loopScrollRect)).content;
					goto IL_02b7;
				case 2:
					{
						return (byte)(0) != 0;
					}
					IL_02b7:
					obj4 = obj;
					num = 13;
					continue;
					IL_02a9:
					obj2 = obj5;
					num = 8;
					continue;
					IL_02c5:
					obj3 = obj6;
					num = 11;
					continue;
				}
				if (!(UnityEngine.Object)(item.OwnerRectTransform) == (UnityEngine.Object)(null))
				{
					num = 12;
					continue;
				}
				break;
			}
			goto IL_0251;
		}

		private static bool IsValidGuideTarget(RectTransform rectTransform)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 2:
					return ((GameObject)(((UnityEngine.Component)(rectTransform)).gameObject)).activeInHierarchy;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
				num = ((!(UnityEngine.Object)(rectTransform) != (UnityEngine.Object)(null)) ? 1 : 2);
			}
		}

		private RectTransform FindMatchRecordItemByOrder(string param)
		{
			int num = 2;
			object obj = default;
			int result = default;
			MatchRecordInfoItem matchRecordInfoItem2 = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 4:
				{
					RectTransform rectTransform = (RectTransform)obj;
					if (!MatchRecordView.IsValidGuideTarget((RectTransform)(rectTransform)))
					{
						return null;
					}
					return rectTransform;
				}
				case 5:
					if (int.TryParse(param, out result))
					{
						num = 6;
						continue;
					}
					goto IL_0052;
				case 6:
					if (result > 0)
					{
						num = 3;
						continue;
					}
					goto IL_0052;
				case 0:
					obj2 = matchRecordInfoItem2.OwnerRectTransform;
					break;
				case 1:
					obj2 = null;
					break;
				case 3:
				{
					MatchRecordInfoItem matchRecordInfoItem = ((YIUILoopScroll<MemoryCardBriefData, MatchRecordInfoItem>)(loopScroll)).GetItemByIndex((result - (1)), (((byte)(0))) != 0);
					if (matchRecordInfoItem == null)
					{
						matchRecordInfoItem2 = matchRecordInfoItem;
						num = 1;
					}
					else
					{
						matchRecordInfoItem2 = matchRecordInfoItem;
						num = 0;
					}
					continue;
				}
				default:
					{
						if (loopScroll != null)
						{
							num = 5;
							continue;
						}
						goto IL_0052;
					}
					IL_0052:
					return null;
				}
				obj = obj2;
				num = 4;
			}
		}

		private RectTransform FindFirstUnselectedMatchRecordItem()
		{
			int num = 4;
			<>c__DisplayClass70_0 obj = default;
			int num2 = default;
			MatchRecordInfoItem matchRecordInfoItem2 = default;
			object obj2 = default;
			while (true)
			{
				object obj3;
				switch (num)
				{
				case 14:
					if (!currentSelectDataList.Exists(obj.<FindFirstUnselectedMatchRecordItem>b__0))
					{
						num = 1;
						continue;
					}
					goto IL_01de;
				case 10:
					obj = new <>c__DisplayClass70_0();
					obj.data = operateDataList[num2];
					if (obj.data != null)
					{
						num = 14;
						continue;
					}
					goto IL_01de;
				case 7:
					obj3 = null;
					goto IL_0244;
				case 1:
					if (!((MatchRecordView)(this)).IsMemoryCardOccupiedByCommission((MemoryCardBriefData)(obj.data)))
					{
						num = 6;
						continue;
					}
					goto IL_01de;
				case 3:
					num2 = ((YIUILoopScroll<MemoryCardBriefData, MatchRecordInfoItem>)(loopScroll)).ItemStart;
					goto IL_016b;
				case 12:
					if (((MatchRecordView)(this)).CountSelectedInCurrentList() < _selectCount)
					{
						num = 3;
						continue;
					}
					return null;
				case 0:
					if (operateDataList == null)
					{
						goto IL_01dc;
					}
					num = 12;
					continue;
				case 13:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_016b;
				case 8:
					obj3 = matchRecordInfoItem2.OwnerRectTransform;
					goto IL_0244;
				case 11:
				{
					RectTransform rectTransform = (RectTransform)obj2;
					if (MatchRecordView.IsValidGuideTarget((RectTransform)(rectTransform)))
					{
						return rectTransform;
					}
					goto IL_01de;
				}
				case 5:
					if (currentMode == (MatchRecordPanelMode)(1))
					{
						num = 0;
						continue;
					}
					goto IL_01dc;
				case 9:
					if (num2 < ((YIUILoopScroll<MemoryCardBriefData, MatchRecordInfoItem>)(loopScroll)).ItemEnd)
					{
						num = 2;
						continue;
					}
					break;
				case 2:
					if (num2 < operateDataList.Count)
					{
						num = 10;
						continue;
					}
					break;
				case 6:
				{
					MatchRecordInfoItem matchRecordInfoItem = ((YIUILoopScroll<MemoryCardBriefData, MatchRecordInfoItem>)(loopScroll)).GetItemByIndex((num2), (((byte)(0))) != 0);
					if (matchRecordInfoItem == null)
					{
						matchRecordInfoItem2 = matchRecordInfoItem;
						num = 7;
					}
					else
					{
						matchRecordInfoItem2 = matchRecordInfoItem;
						num = 8;
					}
					continue;
				}
				default:
					{
						if (loopScroll != null)
						{
							num = 5;
							continue;
						}
						goto IL_01dc;
					}
					IL_01de:
					num = 13;
					continue;
					IL_016b:
					num = 9;
					continue;
					IL_01dc:
					return null;
					IL_0244:
					obj2 = obj3;
					num = 11;
					continue;
				}
				break;
			}
			return null;
		}

		private void FilterAllDatasByCurrentScript()
		{
						goto __obf_state_534_default;
			__obf_state_534_4:
				if (allDatas.RemoveAll((MemoryCardBriefData x) => ((x == null) ? 0 : 1) switch
				{
					0 => (byte)(1) != 0, 
					_ => ((((MemoryCardBriefData)(x)).ScriptID == scriptId) ? 1 : 0) == 0, 
				}) > 0)
				{
					goto __obf_state_534_3;
				}
				goto IL_0050;
			__obf_state_534_1:
				if (allDatas == null)
				{
					return;
				}
				goto __obf_state_534_4;
			__obf_state_534_3:
				((TMP_Text)(((MatchRecordViewBase)(this)).u_ComTxt_RoecordDataTextMeshProUGUI)).text = (string)(ZString.Format((string)("[{0}/{1}]"), (allDatas.Count), (_totalCount)));
				goto IL_0050;
			__obf_state_534_default:
				if (scriptId > 0)
				{
					goto __obf_state_534_1;
				}
				return;
			__obf_state_534_0:
				{
					Log.Info((string)(ZString.Concat((string)("【回忆卡】选卡按剧本ScriptID过滤，ScriptID="), (scriptId), (string)("，过滤后数量="), (allDatas.Count))));
					return;
				}
			IL_0050:
				goto __obf_state_534_0;


		}

		private void ApplyExcludeFilter()
		{
			int num = 3;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					if (((HashSet<int>)(_excludeCardIds)).Count == 0)
					{
						return;
					}
					num = 7;
					continue;
				case 7:
					num2 = allDatas.Count - (1);
					break;
				case 0:
					if (allDatas[num2] != null)
					{
						num = 6;
						continue;
					}
					goto IL_00a7;
				case 1:
					if (num2 < 0)
					{
						return;
					}
					num = 0;
					continue;
				default:
					if (_excludeCardIds == null)
					{
						return;
					}
					num = 4;
					continue;
				case 6:
					if (((HashSet<int>)(_excludeCardIds)).Contains((((MemoryCardBriefData)(allDatas[num2])).CardID)))
					{
						num = 5;
						continue;
					}
					goto IL_00a7;
				case 5:
					allDatas.RemoveAt(num2);
					goto IL_00a7;
				case 2:
					{
						num2 = ExprUtility.Subtract((num2), (1));
						break;
					}
					IL_00a7:
					num = 2;
					continue;
				}
				num = 1;
			}
		}

		[AsyncStateMachine(typeof(<RequestSelectDataAsync>d__73))]
		private unsafe ETTask<bool> RequestSelectDataAsync()
		{
			<RequestSelectDataAsync>d__73 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void NormalizeLoadedDetails(List<MemoryCardBriefData> details)
		{
			int num = 2;
			Dictionary<int, MemoryCardBriefData> dictionary = default;
			int capacity = default;
			MemoryCardBriefData current = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				default:
					_detailList.Clear();
					((HashSet<int>)(_loadedDetailIds)).Clear();
					if (allDatas == null)
					{
						return;
					}
					if (details != null)
					{
						num2 = details.Count;
						goto IL_008e;
					}
					num = 3;
					continue;
				case 1:
					dictionary = new Dictionary<int, MemoryCardBriefData>(capacity);
					if (details != null)
					{
						num = 0;
						continue;
					}
					break;
				case 3:
					num2 = 0;
					goto IL_008e;
				case 0:
					{
						List<MemoryCardBriefData>.Enumerator enumerator = details.GetEnumerator();
						try
						{
							while (true)
							{
								IL_00ee:
								num = 0;
								while (true)
								{
									switch (num)
									{
									case 3:
										dictionary[((MemoryCardBriefData)(current)).CardID] = current;
										break;
									case 2:
										if (((MemoryCardBriefData)(current)).CardID > 0)
										{
											num = 3;
											continue;
										}
										break;
									default:
										current = enumerator.Current;
										if (current != null)
										{
											num = 2;
											continue;
										}
										break;
									case 0:
										if (enumerator.MoveNext())
										{
											num = 1;
											continue;
										}
										goto end_IL_00af;
									}
									goto IL_00ee;
									continue;
									end_IL_00af:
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
						break;
					}
					IL_008e:
					capacity = num2;
					num = 1;
					continue;
				}
				break;
			}
			switch (0)
			{
			default:
			{
				List<MemoryCardBriefData>.Enumerator enumerator = allDatas.GetEnumerator();
				try
				{
					MemoryCardBriefData current2 = default;
					MemoryCardBriefData value = default;
					while (true)
					{
						num = 1;
						while (true)
						{
							switch (num)
							{
							default:
								current2 = enumerator.Current;
								if (dictionary.TryGetValue(((MemoryCardBriefData)(current2)).CardID, out value))
								{
									num = 0;
									continue;
								}
								break;
							case 1:
								if (!enumerator.MoveNext())
								{
									return;
								}
								num = 2;
								continue;
							case 0:
								MatchRecordView.CopyDetailOnlyFields((MemoryCardBriefData)(value), (MemoryCardBriefData)(current2));
								((HashSet<int>)(_loadedDetailIds)).Add((((MemoryCardBriefData)(current2)).CardID));
								_detailList.Add(current2);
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

		private static void CopyDetailOnlyFields(MemoryCardBriefData from, MemoryCardBriefData to)
		{
			((MemoryCardBriefData)(to)).TeamID = (((MemoryCardBriefData)(from)).TeamID);
			((MemoryCardBriefData)(to)).ResultName = (((MemoryCardBriefData)(from)).ResultName);
			((MemoryCardBriefData)(to)).Statuses = (List<MemoryCardStatusData>)(((MemoryCardBriefData)(from)).Statuses);
			((MemoryCardBriefData)(to)).Timestamp = (((MemoryCardBriefData)(from)).Timestamp);
			((MemoryCardBriefData)(to)).CustomName = (string)(((MemoryCardBriefData)(from)).CustomName);
			((MemoryCardBriefData)(to)).PictureMd5 = (string)(((MemoryCardBriefData)(from)).PictureMd5);
			((MemoryCardBriefData)(to)).PictureFileSize = (((MemoryCardBriefData)(from)).PictureFileSize);
			((MemoryCardBriefData)(to)).PictureUrl = (string)(((MemoryCardBriefData)(from)).PictureUrl);
			((MemoryCardBriefData)(to)).IpIdList = (List<int>)(((MemoryCardBriefData)(from)).IpIdList);
			((MemoryCardBriefData)(to)).FinalSuccess = ((((MemoryCardBriefData)(from)).FinalSuccess ? ((byte)1) : ((byte)0))) != 0;
		}

		private void InitializeByMode()
		{
			int num = 3;
			MatchRecordPanelMode matchRecordPanelMode = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					((RectOffset)(((LayoutGroup)(((MatchRecordViewBase)(this)).u_ComContentGridLayoutGroup)).padding)).bottom = (0);
					((GameObject)(((UnityEngine.Component)(((MatchRecordViewBase)(this)).u_ComNode_BottomRectTransform)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					((YIUILoopScroll<MemoryCardBriefData, MatchRecordInfoItem>)(loopScroll)).ChangeMaxClickCount((1), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					((YIUILoopScroll<MemoryCardBriefData, MatchRecordInfoItem>)(loopScroll)).ChangeRepetitionCancel((((byte)(0))) != 0);
					((YIUILoopScroll<MemoryCardBriefData, MatchRecordInfoItem>)(loopScroll)).ChangeAutoCancelLast((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					goto IL_01fd;
				case 0:
					if (matchRecordPanelMode != (MatchRecordPanelMode)(1))
					{
						goto IL_01fd;
					}
					num = 4;
					break;
				case 4:
					((RectOffset)(((LayoutGroup)(((MatchRecordViewBase)(this)).u_ComContentGridLayoutGroup)).padding)).bottom = (125);
					((GameObject)(((UnityEngine.Component)(((MatchRecordViewBase)(this)).u_ComNode_BottomRectTransform)).gameObject)).SetActive((((byte)(1))) != 0);
					((YIUILoopScroll<MemoryCardBriefData, MatchRecordInfoItem>)(loopScroll)).ChangeMaxClickCount((_selectCount), (((byte)(1))) != 0);
					((YIUILoopScroll<MemoryCardBriefData, MatchRecordInfoItem>)(loopScroll)).ChangeRepetitionCancel((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					((Btn_Common_BigBase)(((MatchRecordViewBase)(this)).u_UIBtn_Common_Big)).ApplyStateWithNumber((Btn_Common_BigBase.EWithNumber)(1));
					goto IL_01fd;
				default:
					matchRecordPanelMode = currentMode;
					num = ((matchRecordPanelMode == MatchRecordPanelMode.Browse) ? 1 : 0);
					break;
				case 2:
					{
						((MatchRecordView)(this)).RefreshCommissionTips();
						return;
					}
					IL_01fd:
					num = 2;
					break;
				}
			}
		}

		private void RefreshCommissionTips()
		{
			CultivationViewUtil.RefreshMatchCommissionTips((RectTransform)(((MatchRecordViewBase)(this)).u_ComCommissionTipsRectTransform));
		}

		private void SetEmptyTipsVisible()
		{
			int num = 3;
			MatchRecordView matchRecordView3 = default;
			MatchRecordView matchRecordView = default;
			int num2 = default;
			while (true)
			{
				MatchRecordView matchRecordView2;
				int num3;
				switch (num)
				{
				case 1:
					matchRecordView2 = matchRecordView3;
					num3 = 0;
					goto IL_0078;
				case 2:
					matchRecordView2 = matchRecordView3;
					num3 = 1;
					goto IL_0078;
				case 0:
					{
						((MatchRecordViewBase)(matchRecordView)).ApplyStateContentshow((MatchRecordViewBase.EContentshow)(num2));
						return;
					}
					IL_0078:
					num2 = num3;
					matchRecordView = matchRecordView2;
					num = 0;
					continue;
				}
				if (operateDataList.Count <= ExprUtility.Multiply((-1691519837), (0)))
				{
					matchRecordView3 = this;
					num = 2;
				}
				else
				{
					matchRecordView3 = this;
					num = 1;
				}
			}
		}

		public override void ApplyStateContentshow(EContentshow stateEnum)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					((MatchRecordViewBase)(this)).ApplyStateContentshow((MatchRecordViewBase.EContentshow)((int)stateEnum));
					if ((UnityEngine.Object)(((MatchRecordViewBase)(this)).u_ComNode_BottomRectTransform) != (UnityEngine.Object)(null))
					{
						break;
					}
					return;
				case 0:
					((GameObject)(((UnityEngine.Component)(((MatchRecordViewBase)(this)).u_ComNode_BottomRectTransform)).gameObject)).SetActive((((currentMode == (MatchRecordPanelMode)(1)) ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
				num = 0;
			}
		}

		private void LoopScrollRefresh()
		{
						goto __obf_state_535_default;
			__obf_state_535_3:
				((MatchRecordView)(this)).RestoreSelectedData();
				goto IL_00d2;
			__obf_state_535_0:
				((MatchRecordView)(this)).RefreshSelectCardCountContent();
				if (((MatchRecordView)(this)).CanPrefetch())
				{
					goto __obf_state_535_5;
				}
				return;
			__obf_state_535_default:
				_detailSelectCardId = 0;
				((YIUILoopScroll<MemoryCardBriefData, MatchRecordInfoItem>)(loopScroll)).ClearSelect((((byte)(0))) != 0);
				if (currentMode == (MatchRecordPanelMode)(1))
				{
					goto __obf_state_535_4;
				}
				goto IL_00c7;
			__obf_state_535_2:
				((YIUILoopScroll<MemoryCardBriefData, MatchRecordInfoItem>)(loopScroll)).SetDataRefresh((IList<MemoryCardBriefData>)(operateDataList));
				goto IL_00d2;
			__obf_state_535_4:
				if (currentSelectDataList.Count > 0)
				{
					goto __obf_state_535_3;
				}
				goto IL_00c7;
			__obf_state_535_5:
				{
					((ETTask)(((MatchRecordView)(this)).PrefetchDetails())).Coroutine();
					return;
				}
			IL_00d2:
				goto __obf_state_535_0;
			IL_00c7:
				goto __obf_state_535_2;


		}

		private void RefreshCellsDataOnly()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (loopScroll == null)
					{
						return;
					}
					break;
				case 1:
					_skipItemAnimReset = (byte)(1) != 0;
					try
					{
						switch (0)
						{
						}
						((YIUILoopScroll<MemoryCardBriefData, MatchRecordInfoItem>)(loopScroll)).RefreshCells();
						return;
					}
					finally
					{
						switch (0)
						{
						default:
							_skipItemAnimReset = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							break;
						}
					}
				}
				num = 1;
			}
		}

		private void OnItemRelease(int index, MatchRecordInfoItem item)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (_skipItemAnimReset)
					{
						return;
					}
					break;
				case 1:
					((MatchRecordInfoItem)(item)).ResetAnimationState();
					return;
				}
				num = 1;
			}
		}

		private void SortData(FilterCondition condition, int sortBy, bool refresh = true)
		{
			int num = 1;
			<>c__DisplayClass83_0 obj = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					operateDataList.Sort(obj.<SortData>b__0);
					((MatchRecordView)(this)).ReorderDetailListByAllDatas();
					if (refresh)
					{
						num = 0;
						continue;
					}
					return;
				case 0:
					((MatchRecordView)(this)).LoopScrollRefresh();
					return;
				}
				obj = new <>c__DisplayClass83_0();
				obj.condition = condition;
				obj.sortBy = sortBy;
				if (operateDataList != null)
				{
					num = 2;
					continue;
				}
				return;
			}
		}

		private void ItemRenderer(int index, MemoryCardBriefData data, MatchRecordInfoItem item, bool select)
		{
			int num = 2;
			MatchRecordInfoItem matchRecordInfoItem2 = default;
			MemoryCardBriefData memoryCardBriefData2 = default;
			int num3 = default;
			MatchRecordInfoItem matchRecordInfoItem = default;
			MemoryCardBriefData memoryCardBriefData = default;
			int num2 = default;
			while (true)
			{
				MatchRecordInfoItem matchRecordInfoItem3;
				MemoryCardBriefData memoryCardBriefData3;
				int num4;
				int num5;
				switch (num)
				{
				case 6:
					matchRecordInfoItem3 = matchRecordInfoItem2;
					memoryCardBriefData3 = memoryCardBriefData2;
					num4 = ((((MemoryCardBriefData)(data)).CardID == _detailSelectCardId) ? 1 : 0);
					goto IL_0133;
				default:
					num = (((HashSet<int>)(_loadedDetailIds)).Contains((((MemoryCardBriefData)(data)).CardID)) ? 5 : 3);
					break;
				case 4:
					matchRecordInfoItem3 = matchRecordInfoItem2;
					memoryCardBriefData3 = memoryCardBriefData2;
					num4 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0133;
				case 3:
					num5 = (((((HashSet<int>)(_noDetailIds)).Contains((((MemoryCardBriefData)(data)).CardID)) ? 1 : 0) == 0) ? 1 : 0);
					goto IL_010b;
				case 5:
					num5 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_010b;
				case 0:
				{
					bool flag = (byte)num3 != 0;
					((MatchRecordInfoItem)(item)).SetLoading(((flag ? ((byte)1) : ((byte)0))) != 0);
					((MatchRecordInfoItem)(item)).SetOpenDetailAction((Action<MemoryCardBriefData>)(new Action<MemoryCardBriefData>(OpenItemDetail)));
					if (!select)
					{
						memoryCardBriefData2 = data;
						matchRecordInfoItem2 = item;
						num = 6;
					}
					else
					{
						memoryCardBriefData2 = data;
						matchRecordInfoItem2 = item;
						num = 4;
					}
					break;
				}
				case 1:
					{
						((MatchRecordInfoItem)(matchRecordInfoItem)).UpdateData((MemoryCardBriefData)(memoryCardBriefData), (((byte)num2)) != 0, (((currentMode == (MatchRecordPanelMode)(1)) ? ((byte)1) : ((byte)0))) != 0);
						return;
					}
					IL_0133:
					num2 = num4;
					memoryCardBriefData = memoryCardBriefData3;
					matchRecordInfoItem = matchRecordInfoItem3;
					num = 1;
					break;
					IL_010b:
					num3 = num5;
					num = 0;
					break;
				}
			}
		}

		private void OpenItemDetail(MemoryCardBriefData data)
		{
			int num = 2;
			MatchRecordPanel matchRecordPanel = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					((ETTask)(((MatchRecordPanel)(matchRecordPanel)).OpenFindDeatilView((MemoryCardBriefData)(data)))).Coroutine();
					return;
				case 1:
				{
					string text = Lang.GetText((1433018), (((byte)(0))) != 0);
					int num2 = 0;
					int num3 = 0;
					TraceRt.ViewEnter((35507564));
					UIHelper.ShowTips((string)(text), (TipsMode)(num2), (num3));
					TraceRt.ViewExit();
					return;
				}
				default:
					num = (DungeonNewbieGuide.IsRecordDetailBlocked ? 1 : 3);
					break;
				case 3:
					if (((MatchRecordView)(this)).TryTriggerFixDurabilityGuide((MemoryCardBriefData)(data)))
					{
						return;
					}
					num = 4;
					break;
				case 4:
					((MatchRecordView)(this)).SetDetailSelectPreview((MemoryCardBriefData)(data));
					matchRecordPanel = ((BaseView)(this)).Owner as MatchRecordPanel;
					if (matchRecordPanel != null)
					{
						num = 0;
						break;
					}
					return;
				}
			}
		}

		private void SetDetailSelectPreview(MemoryCardBriefData data)
		{
			if (data == null)
			{
				return;
			}
			int num2 = default;
						goto __obf_state_536_default;
			__obf_state_536_default:
				if (currentMode != MatchRecordPanelMode.Browse)
				{
					return;
				}
				goto __obf_state_536_0;
			__obf_state_536_2:
				((YIUILoopScroll<MemoryCardBriefData, MatchRecordInfoItem>)(loopScroll)).SetDefaultSelectItem((num2));
				return;
			__obf_state_536_0:
				num2 = ((MatchRecordView)(this)).IndexOfCardId((((MemoryCardBriefData)(data)).CardID));
				if (num2 >= ExprUtility.Multiply((-1691519837), (0)))
				{
					goto __obf_state_536_2;
				}
				return;


		}

		private void MarkDetailSelect(MemoryCardBriefData data)
		{
			if (data == null)
			{
				return;
			}
			int num = 2;
			int detailSelectCardId = default;
			MatchRecordInfoItem matchRecordInfoItem = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return;
				case 4:
					((MatchRecordView)(this)).TurnOffPreviewHighLight((detailSelectCardId));
					goto IL_0041;
				default:
					detailSelectCardId = _detailSelectCardId;
					_detailSelectCardId = ((MemoryCardBriefData)(data)).CardID;
					if (detailSelectCardId != 0)
					{
						num = 5;
						break;
					}
					goto IL_0041;
				case 3:
				{
					MatchRecordInfoItem matchRecordInfoItem2 = ((MatchRecordView)(this)).FindVisibleItemByCardId((((MemoryCardBriefData)(data)).CardID));
					if (matchRecordInfoItem2 == null)
					{
						matchRecordInfoItem = matchRecordInfoItem2;
						num = 0;
					}
					else
					{
						matchRecordInfoItem = matchRecordInfoItem2;
						num = 1;
					}
					break;
				}
				case 5:
					if (detailSelectCardId != ((MemoryCardBriefData)(data)).CardID)
					{
						num = 4;
						break;
					}
					goto IL_0041;
				case 1:
					{
						((MatchRecordInfoItem)(matchRecordInfoItem)).SetSelected((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
						return;
					}
					IL_0041:
					num = 3;
					break;
				}
			}
		}

		private void ClearDetailSelectPreview()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (_detailSelectCardId == 0)
					{
						return;
					}
					break;
				case 1:
				{
					int detailSelectCardId = _detailSelectCardId;
					_detailSelectCardId = 0;
					((MatchRecordView)(this)).TurnOffPreviewHighLight((detailSelectCardId));
					return;
				}
				}
				num = 1;
			}
		}

		private void TurnOffPreviewHighLight(int cardId)
		{
			int num = 5;
			MatchRecordInfoItem matchRecordInfoItem = default;
			<>c__DisplayClass89_0 obj = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (((YIUILoopScroll<MemoryCardBriefData, MatchRecordInfoItem>)(loopScroll)).IsSelect((MatchRecordInfoItem)(matchRecordInfoItem)))
					{
						return;
					}
					num = 6;
					continue;
				case 2:
					if (loopScroll != null)
					{
						num = 4;
						continue;
					}
					return;
				case 3:
					if (!(UnityEngine.Object)(OwnerGameObject) == (UnityEngine.Object)(null))
					{
						num = 2;
						continue;
					}
					return;
				case 4:
					if (currentSelectDataList.Exists(obj.<TurnOffPreviewHighLight>b__0))
					{
						return;
					}
					num = 0;
					continue;
				case 0:
					matchRecordInfoItem = ((MatchRecordView)(this)).FindVisibleItemByCardId((obj.cardId));
					if (matchRecordInfoItem != null)
					{
						num = 1;
						continue;
					}
					return;
				case 6:
					((MatchRecordInfoItem)(matchRecordInfoItem)).SetSelected((((byte)(0))) != 0);
					return;
				}
				obj = new <>c__DisplayClass89_0();
				obj.cardId = cardId;
				if (obj.cardId == 0)
				{
					return;
				}
				num = 3;
			}
		}

		private MatchRecordInfoItem FindVisibleItemByCardId(int cardId)
		{
			int num2 = default;
						goto __obf_state_537_default;
			__obf_state_537_default:
				if (loopScroll == null)
				{
					return null;
				}
				goto __obf_state_537_1;
			__obf_state_537_2:
				return ((YIUILoopScroll<MemoryCardBriefData, MatchRecordInfoItem>)(loopScroll)).GetItemByIndex((num2), (((byte)(0))) != 0);
			__obf_state_537_1:
				num2 = ((MatchRecordView)(this)).IndexOfCardId((cardId));
				if (num2 >= 0)
				{
					goto __obf_state_537_2;
				}
				return null;


		}

		private int IndexOfCardId(int cardId)
		{
			int num2 = default;
						goto __obf_state_538_default;
			__obf_state_538_3:
				num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
				goto IL_0063;
			__obf_state_538_4:
				if (num2 < operateDataList.Count)
				{
					goto __obf_state_538_1;
				}
				return -1;
			__obf_state_538_1:
				if (operateDataList[num2] != null)
				{
					goto __obf_state_538_5;
				}
				goto IL_00ce;
			__obf_state_538_0:
				num2 = 0;
				goto IL_0063;
			__obf_state_538_default:
				if (operateDataList != null)
				{
					goto __obf_state_538_0;
				}
				return -1;
			__obf_state_538_5:
				{
					if (((MemoryCardBriefData)(operateDataList[num2])).CardID == cardId)
					{
						return num2;
					}
					goto IL_00ce;
				}
			IL_00ce:
				goto __obf_state_538_3;
			IL_0063:
				goto __obf_state_538_4;


		}

		private unsafe bool TryTriggerFixDurabilityGuide(MemoryCardBriefData data)
		{
			int num;
			if (data != null)
			{
				num = 9;
				goto IL_000b;
			}
			goto IL_02ce;
			IL_02ce:
			num = 6;
			goto IL_000b;
			IL_000b:
			int num3 = default;
			List<GuideIndexEntry> list = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					num3 = 3011002;
					num = ((!Game.Base.Runtime.Config.RuntimeSettings.NewbieGuideEnable) ? 16 : 8);
					continue;
				case 16:
					return (byte)(0) != 0;
				case 15:
					if (Time.unscaledTime - _fixDurabilityGuideNotifyTime < -1492999995)
					{
						num = 18;
						continue;
					}
					goto IL_010e;
				case 7:
					if (_fixDurabilityGuideNotifyTime > 1913848805)
					{
						num = 15;
						continue;
					}
					goto IL_010e;
				case 12:
					_fixDurabilityGuideNotifyTime = 1913848805;
					return (byte)(0) != 0;
				case 14:
					return (byte)(0) != 0;
				case 11:
					num = ((!GuideTriggerService.IsAnyGuideExecuting) ? 17 : 10);
					continue;
				case 2:
					num = ((GuideTriggerService.RunningGuideId == num3) ? 13 : 7);
					continue;
				case 5:
					if (list.Count != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0103;
				case 8:
					num = ((!((GuideTriggerScheduler)(GuideTriggerService.Scheduler)).IsGuideCompleted((num3))) ? 4 : 12);
					continue;
				case 18:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 10:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					num = ((currentMode == (MatchRecordPanelMode)ExprUtility.Xor((-2097817526), (-2097817525))) ? 0 : 14);
					continue;
				case 13:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
				{
					GuideTriggerScheduler guideTriggerScheduler = GuideTriggerService.Scheduler;
					int num2 = 4;
					GuideTriggerArgs guideTriggerArgs = GuideTriggerArgs.ForGuideNotify((num3), (ExprUtility.Multiply((-1691519837), (0))));
					list = ((GuideTriggerScheduler)(guideTriggerScheduler)).MatchCandidates((EGuideTriggerType)(num2), in *(GuideTriggerArgs*)((UIntPtr)(&guideTriggerArgs)), (TriggerContext)(null));
					if (list != null)
					{
						num = 5;
						continue;
					}
					goto IL_0103;
				}
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 17:
					{
						_guideDetailSourceData = data;
						_fixDurabilityGuideNotifyTime = Time.unscaledTime;
						((MatchRecordView)(this)).ScrollGuideCardIntoViewThenTrigger();
						return (byte)(1) != 0;
					}
					IL_010e:
					num = 11;
					continue;
					IL_0103:
					num = 1;
					continue;
				}
				if (((MemoryCardBriefData)(data)).Durability > 20)
				{
					break;
				}
				num = 3;
			}
			goto IL_02ce;
		}

		private void ScrollGuideCardIntoViewThenTrigger()
		{
			int num = 2;
			MatchRecordInfoItem matchRecordInfoItem = default;
			UnityEngine.UI.YIUILoopScrollRect.LoopScrollRect loopScrollRect = default;
			object obj = default;
			int num2 = default;
			MemoryCardBriefData memoryCardBriefData = default;
			YIUILoopScroll<MemoryCardBriefData, MatchRecordInfoItem> yIUILoopScroll2 = default;
			int num4 = default;
			while (true)
			{
				int num3;
				object obj2;
				switch (num)
				{
				case 6:
					if (((MatchRecordView)(this)).IsGuideCardFullyVisible((MatchRecordInfoItem)(matchRecordInfoItem)))
					{
						num = 9;
						break;
					}
					goto IL_0057;
				case 3:
					if (((UnityEngine.UI.YIUILoopScrollRect.LoopScrollRectBase)(loopScrollRect)).IsDragging())
					{
						goto IL_0060;
					}
					num = 10;
					break;
				case 5:
					loopScrollRect = (UnityEngine.UI.YIUILoopScrollRect.LoopScrollRect)obj;
					if (num2 >= ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 8;
						break;
					}
					goto IL_0060;
				case 7:
					((MatchRecordView)(this)).PublishFixDurabilityGuideTrigger();
					return;
				case 10:
					matchRecordInfoItem = ((YIUILoopScroll<MemoryCardBriefData, MatchRecordInfoItem>)(loopScroll)).GetItemByIndex((num2), (((byte)(0))) != 0);
					if (matchRecordInfoItem != null)
					{
						num = 6;
						break;
					}
					goto IL_0057;
				default:
					memoryCardBriefData = ((MatchRecordView)(this)).GetFixDurabilityGuideTargetCard();
					if (memoryCardBriefData == null)
					{
						num3 = -1;
						goto IL_0199;
					}
					num = 12;
					break;
				case 0:
					obj2 = null;
					goto IL_01c3;
				case 11:
					obj2 = ((YIUILoopScroll<MemoryCardBriefData, MatchRecordInfoItem>)(yIUILoopScroll2)).GetScrollRect();
					goto IL_01c3;
				case 1:
				{
					num2 = num4;
					YIUILoopScroll<MemoryCardBriefData, MatchRecordInfoItem> yIUILoopScroll = loopScroll;
					if (yIUILoopScroll == null)
					{
						yIUILoopScroll2 = yIUILoopScroll;
						num = 0;
					}
					else
					{
						yIUILoopScroll2 = yIUILoopScroll;
						num = 11;
					}
					break;
				}
				case 12:
					num3 = ((MatchRecordView)(this)).IndexOfCardId((((MemoryCardBriefData)(memoryCardBriefData)).CardID));
					goto IL_0199;
				case 9:
					((MatchRecordView)(this)).PublishFixDurabilityGuideTrigger();
					return;
				case 8:
					if (!(UnityEngine.Object)(loopScrollRect) == (UnityEngine.Object)(null))
					{
						num = 3;
						break;
					}
					goto IL_0060;
				case 4:
					{
						((UnityEngine.UI.YIUILoopScrollRect.LoopScrollRectBase)(loopScrollRect)).StopMovement();
						((UnityEngine.UI.YIUILoopScrollRect.LoopScrollRectBase)(loopScrollRect)).ScrollToCellWithinTime((num2), (645235676), (1913848805), (UnityEngine.UI.YIUILoopScrollRect.LoopScrollRectBase.ScrollMode)(1), (System.Action)(new System.Action(PublishFixDurabilityGuideTrigger)), (UnityEngine.UI.YIUILoopScrollRect.LoopScrollRectBase.ScrollCurve)(1));
						return;
					}
					IL_01c3:
					obj = obj2;
					num = 5;
					break;
					IL_0199:
					num4 = num3;
					num = 1;
					break;
					IL_0060:
					num = 7;
					break;
					IL_0057:
					num = 4;
					break;
				}
			}
		}

		private void PublishFixDurabilityGuideTrigger()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(OwnerGameObject) == (UnityEngine.Object)(null))
					{
						return;
					}
					break;
				case 0:
				{
					ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
					Scene clientScene = YIUIComponent.ClientScene;
					Evt_NewbieGuideTrigger evt_NewbieGuideTrigger = new Evt_NewbieGuideTrigger
					{
						Type = (EGuideTriggerType)(4),
						Args = GuideTriggerArgs.ForGuideNotify((3011002), (0))
					};
					TraceRt.ViewEnter((422759049));
					((ET.EventSystem)(eventSystem)).Publish((Scene)(clientScene), (evt_NewbieGuideTrigger));
					TraceRt.ViewExit();
					return;
				}
				}
				num = 0;
			}
		}

		private void TabItemRenderer(int index, cfg.Cultivation.CCultivationScript scriptCfg, Item_Tab item, bool select)
		{
			((Item_Tab)(item)).SetTabName((cfg.Cultivation.CCultivationScript)(scriptCfg), ((select ? ((byte)1) : ((byte)0))) != 0);
			((Item_Tab)(item)).SetFullTag(((MatchRecordView.IsMemoryCardFull((((cfg.Cultivation.CCultivationScript)(scriptCfg)).ID)) ? ((byte)1) : ((byte)0))) != 0);
		}

		private static bool IsMemoryCardFull(int scriptId)
		{
			int num = 4;
			RedPointComponent redPointComponent = default;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((scriptId <= ExprUtility.Multiply((-1691519837), (0))) ? 3 : 0);
					break;
				case 2:
					return ((RedPointComponent)(redPointComponent)).HasSys((53), (scriptId));
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					redPointComponent = ((Entity)(YIUIComponent.ClientScene)).RedPointComp();
					num = ((redPointComponent != null) ? 2 : 1);
					break;
				case 1:
					return (byte)(0) != 0;
				}
			}
		}

		private void ClearMemoryCardFull(int scriptId)
		{
			RedPointComponent redPointComponent2 = default;
						goto __obf_state_539_default;
			__obf_state_539_default:
				if (scriptId <= 0)
				{
					return;
				}
				goto __obf_state_539_2;
			__obf_state_539_2:
				redPointComponent2 = ((Entity)(YIUIComponent.ClientScene)).RedPointComp();
				if (redPointComponent2 != null)
				{
					goto __obf_state_539_0;
				}
				return;
			__obf_state_539_0:
				if (((RedPointComponent)(redPointComponent2)).HasSys((ExprUtility.Xor((-913963586), (-913963637))), (scriptId)))
				{
					goto __obf_state_539_3;
				}
				return;
			__obf_state_539_3:
				{
					RedPointComponent redPointComponent = redPointComponent2;
					int num2 = 53;
					int[] array = new int[ExprUtility.Xor((-2097817526), (-2097817525))];
					array[0] = scriptId;
					((RedPointComponent)(redPointComponent)).RemoveSysList((num2), (IList<int>)(array));
					Scene clientScene = YIUIComponent.ClientScene;
					List<ZoneCultivateRedPointClearItem> list = new List<ZoneCultivateRedPointClearItem>();
					ZoneCultivateRedPointClearItem zoneCultivateRedPointClearItem = new ZoneCultivateRedPointClearItem();
					((ZoneCultivateRedPointClearItem)(zoneCultivateRedPointClearItem)).RedPointId = (53);
					((RepeatedField<int>)(((ZoneCultivateRedPointClearItem)(zoneCultivateRedPointClearItem)).RedSysList)).Add((scriptId));
					list.Add(zoneCultivateRedPointClearItem);
					((ETTask<ZoneCultivateRedPointClearResp>)(RedPointNetworkUtil.RequestCultivateRedPointClear((Scene)(clientScene), (IList<ZoneCultivateRedPointClearItem>)(list)))).Coroutine();
					return;
				}


		}

		private void OnMemoryCardFullRedPointChanged()
		{
			((MatchRecordView)(this)).RefreshTabFullTags();
		}

		private void RefreshTabFullTags()
		{
			int num = 3;
			Item_Tab item_Tab = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					item_Tab = ((YIUILoopScroll<cfg.Cultivation.CCultivationScript, Item_Tab>)(tabLoopScroll)).GetItemByIndex((num2), (((byte)(0))) != 0);
					if (item_Tab != null)
					{
						num = 1;
						continue;
					}
					break;
				default:
					if (tabLoopScroll == null)
					{
						return;
					}
					num = 2;
					continue;
				case 1:
					((Item_Tab)(item_Tab)).SetFullTag(((MatchRecordView.IsMemoryCardFull((((Item_Tab)(item_Tab)).ScriptId)) ? ((byte)1) : ((byte)0))) != 0);
					break;
				case 0:
					if (num2 >= ((YIUILoopScroll<cfg.Cultivation.CCultivationScript, Item_Tab>)(tabLoopScroll)).ItemEnd)
					{
						return;
					}
					num = 4;
					continue;
				case 2:
					num2 = ((YIUILoopScroll<cfg.Cultivation.CCultivationScript, Item_Tab>)(tabLoopScroll)).ItemStart;
					goto IL_00c4;
				case 5:
					{
						num2 += 1;
						goto IL_00c4;
					}
					IL_00c4:
					num = 0;
					continue;
				}
				num = 5;
			}
		}

		private void TabItemClick(int index, cfg.Cultivation.CCultivationScript scriptCfg, Item_Tab item, bool select)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 6:
					num = (_isInit ? 4 : 3);
					break;
				case 7:
					if (_isLimitTab)
					{
						num = 6;
						break;
					}
					goto IL_0161;
				case 2:
					((ETTask)(((Item_Tab)(item)).PlayAnimByName((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).Coroutine();
					return;
				default:
					if ((1) == (int)currentMode)
					{
						num = 7;
						break;
					}
					goto IL_0161;
				case 4:
				{
					string text = Lang.GetText((300183), (((byte)(0))) != 0);
					int num2 = 0;
					int num3 = 0;
					TraceRt.ViewEnter((476691692));
					UIHelper.ShowTips((string)(text), (TipsMode)(num2), (num3));
					TraceRt.ViewExit();
					return;
				}
				case 3:
					_isInit = (byte)(1) != 0;
					return;
				case 5:
					if (scriptId == ((cfg.Cultivation.CCultivationScript)(scriptCfg)).ID)
					{
						return;
					}
					num = 0;
					break;
				case 0:
					{
						scriptId = ((cfg.Cultivation.CCultivationScript)(scriptCfg)).ID;
						((ETTask)(((Item_Tab)(item)).PlayAnimByName((((byte)(1))) != 0))).Coroutine();
						((ETTask)(((MatchRecordView)(this)).ChangeScriptData())).Coroutine();
						return;
					}
					IL_0161:
					num = ((!select) ? 2 : 5);
					break;
				}
			}
		}

		private void MatchRecordItemClick(int index, MemoryCardBriefData data, MatchRecordInfoItem item, bool select)
		{
			int num = 0;
			MatchRecordPanelMode matchRecordPanelMode = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					((MatchRecordView)(this)).HandleBrowseModeClick((MemoryCardBriefData)(data), (MatchRecordInfoItem)(item), ((select ? ((byte)1) : ((byte)0))) != 0);
					return;
				case 2:
					if (matchRecordPanelMode != (MatchRecordPanelMode)(1))
					{
						return;
					}
					num = 3;
					break;
				default:
					matchRecordPanelMode = currentMode;
					num = ((matchRecordPanelMode != MatchRecordPanelMode.Browse) ? 2 : 1);
					break;
				case 3:
					((MatchRecordView)(this)).HandleSelectionModeClick((index), (MemoryCardBriefData)(data), (MatchRecordInfoItem)(item), ((select ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
			}
		}

		private void HandleBrowseModeClick(MemoryCardBriefData data, MatchRecordInfoItem item, bool select)
		{
			int num = ((!select) ? 0 : 2);
			MatchRecordPanel matchRecordPanel = default;
			while (true)
			{
				switch (num)
				{
				default:
					((MatchRecordView)(this)).MarkDetailSelect((MemoryCardBriefData)(data));
					matchRecordPanel = ((BaseView)(this)).Owner as MatchRecordPanel;
					if (matchRecordPanel != null)
					{
						break;
					}
					return;
				case 1:
					((ETTask)(((MatchRecordPanel)(matchRecordPanel)).OpenFindDeatilView((MemoryCardBriefData)(data)))).Coroutine();
					return;
				case 0:
					((MatchRecordInfoItem)(item)).SetSelected((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					return;
				}
				num = 1;
			}
		}

		private void OnFilterOptionsChange(List<FilterOptions> filterOptions)
		{
			((MatchRecordView)(this)).RefreshWithFilterAndSort((List<FilterOptions>)(filterOptions), (((BindableProperty<int>)(panel_FilterData.SortBy)).Value));
		}

		private void OnSortByChange(int sortBy)
		{
			((MatchRecordView)(this)).RefreshWithFilterAndSort((List<FilterOptions>)(((BindableProperty<List<FilterOptions>>)(panel_FilterData.SelectOptionsBP)).Value), (sortBy));
		}

		private bool RefreshWithFilterAndSort(List<FilterOptions> filterOptions, int sortBy)
		{
			int num = 2;
			FilterOptions current = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (filterOptions.Count == 0)
					{
						goto IL_003c;
					}
					num = 3;
					break;
				case 1:
					return (byte)(0) != 0;
				default:
				{
					bool flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					if (filterOptions != null)
					{
						num = 0;
						break;
					}
					goto IL_003c;
				}
				case 3:
					{
						List<FilterOptions>.Enumerator enumerator = filterOptions.GetEnumerator();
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
									case 1:
										((MatchRecordView)(this)).SortData((MatchRecordView.FilterCondition)(current.id), (sortBy), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
										return (byte)(1) != 0;
									case 0:
										if (!enumerator.MoveNext())
										{
											goto end_IL_0089;
										}
										num = 2;
										continue;
									}
									current = enumerator.Current;
									if ((BindableProperty<bool>)(current.isSelect))
									{
										num = 1;
										continue;
									}
									goto IL_00f3;
									continue;
									end_IL_0089:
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
						return 0 switch
						{
							_ => (byte)(0) != 0, 
						};
					}
					IL_003c:
					num = 1;
					break;
				}
			}
		}

		private void UpdateMatchRecordCollectState(Evt_MatchRecordIsCollect evt)
		{
			switch (0)
			{
			}
			List<MemoryCardBriefData>.Enumerator enumerator = allDatas.GetEnumerator();
			try
			{
				MemoryCardBriefData memoryCardBriefData3 = default;
				MemoryCardBriefData current = default;
				MemoryCardBriefData memoryCardBriefData = default;
				int num2 = default;
				while (true)
				{
					IL_00b8:
					int num = 1;
					while (true)
					{
						MemoryCardBriefData memoryCardBriefData2;
						int num3;
						switch (num)
						{
						default:
							goto IL_005e;
						case 3:
							memoryCardBriefData2 = memoryCardBriefData3;
							num3 = 1;
							break;
						case 2:
						{
							MemoryCardBriefData memoryCardBriefData4 = current;
							if (!evt.IsCollect)
							{
								memoryCardBriefData3 = memoryCardBriefData4;
								num = 4;
							}
							else
							{
								memoryCardBriefData3 = memoryCardBriefData4;
								num = 3;
							}
							continue;
						}
						case 1:
							if (enumerator.MoveNext())
							{
								num = 5;
								continue;
							}
							goto end_IL_002e;
						case 4:
							memoryCardBriefData2 = memoryCardBriefData3;
							num3 = ExprUtility.Multiply((-1691519837), (0));
							break;
						case 0:
							((MemoryCardBriefData)(memoryCardBriefData)).IsFavorited = (num2);
							goto end_IL_002e;
						}
						num2 = num3;
						memoryCardBriefData = memoryCardBriefData2;
						num = 0;
						continue;
						IL_005e:
						current = enumerator.Current;
						if (((MemoryCardBriefData)(current)).CardID == evt.CardId)
						{
							num = 2;
							continue;
						}
						goto IL_00b8;
						continue;
						end_IL_002e:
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
			operateDataList = allDatas;
		}

		private void UpdateMatechRecordCustomName(Evt_MatchRecordRename evt)
		{
			switch (0)
			{
			}
			List<MemoryCardBriefData>.Enumerator enumerator = allDatas.GetEnumerator();
			try
			{
				MemoryCardBriefData current = default;
				while (true)
				{
					IL_0042:
					int num = 1;
					while (true)
					{
						switch (num)
						{
						case 1:
							if (!enumerator.MoveNext())
							{
								goto end_IL_002e;
							}
							num = 2;
							continue;
						case 0:
							((MemoryCardBriefData)(current)).CustomName = (string)(evt.CardName);
							goto end_IL_002e;
						}
						current = enumerator.Current;
						if (((MemoryCardBriefData)(current)).CardID == evt.CardId)
						{
							num = 0;
							continue;
						}
						goto IL_0042;
						continue;
						end_IL_002e:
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
			operateDataList = allDatas;
		}

		private void UpdateMatchRecordDurablity(Evt_MatchRecordFixDurablity evt)
		{
			switch (0)
			{
			}
			List<MemoryCardBriefData>.Enumerator enumerator = operateDataList.GetEnumerator();
			try
			{
				MemoryCardBriefData current = default;
				while (true)
				{
					IL_0052:
					int num = 1;
					while (true)
					{
						switch (num)
						{
						case 1:
							if (enumerator.MoveNext())
							{
								num = 0;
								continue;
							}
							goto end_IL_002e;
						case 2:
							((MemoryCardBriefData)(current)).Durability = (evt.Durablity);
							goto end_IL_002e;
						}
						current = enumerator.Current;
						if (((MemoryCardBriefData)(current)).CardID == evt.CardId)
						{
							num = 2;
							continue;
						}
						goto IL_0052;
						continue;
						end_IL_002e:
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
			((TMP_Text)(((MatchRecordViewBase)(this)).u_ComTxt_DataTextMeshProUGUI)).text = (string)(((BackpackComponent)(((Entity)(YIUIComponent.ClientScene)).BackpackComp())).GetDurabilityCount().ToString());
		}

		private void UpdateMatchRecordRecrcle(Evt_MatchRecordRecycle evt)
		{
			int num = 1;
			string text = default;
			MemoryCardBriefData memoryCardBriefData = default;
			<>c__DisplayClass109_0 obj2 = default;
			int num4 = default;
			object obj = default;
			while (true)
			{
				int num2;
				object obj3;
				switch (num)
				{
				case 8:
					((ETTask)(((MemoryCardComponent)(((Entity)(YIUIComponent.ClientScene)).MemoryCardComp())).DeleteMemoryCardStorage((string)(text)))).Coroutine();
					goto IL_0124;
				case 0:
					if (((MemoryCardBriefData)(memoryCardBriefData)).ScriptID > ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 4;
						break;
					}
					goto IL_0234;
				case 3:
				{
					bool flag = allDatas.RemoveAll(obj2.<UpdateMatchRecordRecrcle>b__2) > 0;
					_detailList.RemoveAll(obj2.<UpdateMatchRecordRecrcle>b__3);
					((HashSet<int>)(_loadedDetailIds)).Remove((obj2.evt.CardId));
					if (!flag)
					{
						goto IL_0087;
					}
					if (memoryCardBriefData != null)
					{
						num = 0;
						break;
					}
					goto IL_0234;
				}
				case 5:
					((MatchRecordView)(this)).RefreshSelectCardCountContent();
					goto IL_02ab;
				case 10:
					num2 = scriptId;
					goto IL_02c5;
				case 7:
					operateDataList = allDatas;
					if (!string.IsNullOrEmpty(text))
					{
						num = 8;
						break;
					}
					goto IL_0124;
				case 11:
				{
					int num3 = num4;
					((MatchRecordView)(this)).ClearMemoryCardFull((num3));
					_totalCount = Mathf.Max((0), (_totalCount - (1)));
					((TMP_Text)(((MatchRecordViewBase)(this)).u_ComTxt_RoecordDataTextMeshProUGUI)).text = (string)(ZString.Format((string)("[{0}/{1}]"), (allDatas.Count), (_totalCount)));
					goto IL_0087;
				}
				case 4:
					num2 = ((MemoryCardBriefData)(memoryCardBriefData)).ScriptID;
					goto IL_02c5;
				default:
					obj2 = new <>c__DisplayClass109_0();
					obj2.evt = evt;
					memoryCardBriefData = ((IEnumerable<MemoryCardBriefData>)(allDatas)).FirstOrDefault((Func<MemoryCardBriefData, bool>)(new Func<MemoryCardBriefData, bool>(obj2.<UpdateMatchRecordRecrcle>b__0)));
					if (memoryCardBriefData == null)
					{
						obj3 = null;
						goto IL_02b7;
					}
					num = 6;
					break;
				case 6:
					obj3 = ((MemoryCardBriefData)(memoryCardBriefData)).PictureUrl;
					goto IL_02b7;
				case 2:
					text = (string)obj;
					((YIUILoopScroll<MemoryCardBriefData, MatchRecordInfoItem>)(loopScroll)).ClearSelect((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					if (currentSelectDataList.RemoveAll(obj2.<UpdateMatchRecordRecrcle>b__1) > 0)
					{
						num = 5;
						break;
					}
					goto IL_02ab;
				case 9:
					{
						((TMP_Text)(((MatchRecordViewBase)(this)).u_ComTxt_DataTextMeshProUGUI)).text = (string)(((BackpackComponent)(((Entity)(YIUIComponent.ClientScene)).BackpackComp())).GetDurabilityCount().ToString());
						((YIUILoopScroll<MemoryCardBriefData, MatchRecordInfoItem>)(loopScroll)).SetDataRefresh((IList<MemoryCardBriefData>)(operateDataList));
						return;
					}
					IL_0087:
					num = 7;
					break;
					IL_02b7:
					obj = obj3;
					num = 2;
					break;
					IL_0234:
					num = 10;
					break;
					IL_02c5:
					num4 = num2;
					num = 11;
					break;
					IL_02ab:
					num = 3;
					break;
					IL_0124:
					num = 9;
					break;
				}
			}
		}

		private void InitSelectedData(List<MemoryCardBriefData> selectedDatas)
		{
			int num = 1;
			<>c__DisplayClass110_0 obj = default;
			while (true)
			{
				switch (num)
				{
				default:
					currentSelectDataList.Clear();
					if (currentMode == (MatchRecordPanelMode)(1) && selectedDatas != null)
					{
						num = 0;
						break;
					}
					return;
				case 0:
					if (selectedDatas.Count != 0)
					{
						num = 2;
						break;
					}
					return;
				case 2:
				{
					List<MemoryCardBriefData>.Enumerator enumerator = selectedDatas.GetEnumerator();
					try
					{
						while (true)
						{
							num = 0;
							while (true)
							{
								switch (num)
								{
								case 0:
									if (!enumerator.MoveNext())
									{
										return;
									}
									num = 1;
									continue;
								case 4:
									if (!currentSelectDataList.Exists(obj.<InitSelectedData>b__0))
									{
										num = 2;
										continue;
									}
									break;
								case 3:
									if (!((MatchRecordView)(this)).IsMemoryCardOccupiedByCommission((MemoryCardBriefData)(obj.selectedData)))
									{
										num = 4;
										continue;
									}
									break;
								default:
									obj = new <>c__DisplayClass110_0();
									obj.selectedData = enumerator.Current;
									if (obj.selectedData != null)
									{
										num = 3;
										continue;
									}
									break;
								case 2:
									currentSelectDataList.Add(obj.selectedData);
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

		private void RestoreSelectedData()
		{
			int num = 2;
			int num4 = default;
			int num5 = default;
			MemoryCardBriefData memoryCardBriefData = default;
			int num3 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					currentSelectDataList.RemoveAt(num4);
					goto IL_004d;
				default:
					num4 = currentSelectDataList.Count - (1);
					goto IL_01b1;
				case 11:
					num5 = ((MatchRecordView)(this)).IndexOfCardId((((MemoryCardBriefData)(memoryCardBriefData)).CardID));
					num = ((num5 >= 0) ? 7 : 12);
					break;
				case 1:
					currentSelectDataList.RemoveRange(0, num3);
					goto IL_00d8;
				case 10:
					if (!((MatchRecordView)(this)).IsMemoryCardOccupiedByCommission((MemoryCardBriefData)(memoryCardBriefData)))
					{
						num = 11;
						break;
					}
					goto IL_0166;
				case 4:
					currentSelectDataList.RemoveAt(num4);
					goto IL_004d;
				case 3:
					memoryCardBriefData = currentSelectDataList[num4];
					if (memoryCardBriefData != null)
					{
						num = 10;
						break;
					}
					goto IL_0166;
				case 9:
					num = ((num4 < 0) ? 8 : 3);
					break;
				case 6:
					num4 -= 1;
					goto IL_01b1;
				case 8:
					num3 = currentSelectDataList.Count - _selectCount;
					if (num3 > ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 1;
						break;
					}
					goto IL_00d8;
				case 7:
					currentSelectDataList[num4] = operateDataList[num5];
					goto IL_004d;
				case 12:
					if (!((MatchRecordView)(this)).CanKeepSelectedOnOtherTab((MemoryCardBriefData)(memoryCardBriefData)))
					{
						num = 0;
						break;
					}
					goto IL_004d;
				case 5:
					{
						List<int> list = new List<int>(currentSelectDataList.Count);
						List<MemoryCardBriefData>.Enumerator enumerator = currentSelectDataList.GetEnumerator();
						try
						{
							while (true)
							{
								IL_0244:
								num = 2;
								while (true)
								{
									switch (num)
									{
									case 2:
										if (!enumerator.MoveNext())
										{
											goto end_IL_0224;
										}
										num = 0;
										continue;
									default:
									{
										MemoryCardBriefData current = enumerator.Current;
										num2 = ((MatchRecordView)(this)).IndexOfCardId((((MemoryCardBriefData)(current)).CardID));
										if (num2 >= ExprUtility.Multiply((-1691519837), (0)))
										{
											num = 1;
											continue;
										}
										break;
									}
									case 1:
										list.Add(num2);
										break;
									}
									goto IL_0244;
									continue;
									end_IL_0224:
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
						((YIUILoopScroll<MemoryCardBriefData, MatchRecordInfoItem>)(loopScroll)).SetDataRefresh((IList<MemoryCardBriefData>)(operateDataList), (List<int>)(list));
						return;
					}
					IL_00d8:
					num = 5;
					break;
					IL_004d:
					num = 6;
					break;
					IL_0166:
					num = 4;
					break;
					IL_01b1:
					num = 9;
					break;
				}
			}
		}

		private bool CanKeepSelectedOnOtherTab(MemoryCardBriefData data)
		{
			<>c__DisplayClass112_0 obj = default;
						goto __obf_state_540_default;
			__obf_state_540_7:
				return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			__obf_state_540_3:
				if (((MemoryCardBriefData)(obj.data)).ScriptID != scriptId)
				{
					goto __obf_state_540_4;
				}
				goto IL_00f2;
			__obf_state_540_default:
				obj = new <>c__DisplayClass112_0();
				obj.data = data;
				if (!_isLimitTab)
				{
					goto __obf_state_540_6;
				}
				goto IL_00f2;
			__obf_state_540_2:
				if (((HashSet<int>)(_excludeCardIds)).Contains((((MemoryCardBriefData)(obj.data)).CardID)))
				{
					goto __obf_state_540_5;
				}
				goto IL_002e;
			__obf_state_540_5:
				return (byte)(0) != 0;
			__obf_state_540_4:
				if (_excludeCardIds != null)
				{
					goto __obf_state_540_2;
				}
				goto IL_002e;
			__obf_state_540_6:
				if (((MemoryCardBriefData)(obj.data)).ScriptID > ExprUtility.Multiply((-1691519837), (0)))
				{
					goto __obf_state_540_3;
				}
				goto IL_00f2;
			__obf_state_540_1:
				{
					return _displayTabs.Exists(obj.<CanKeepSelectedOnOtherTab>b__0);
				}
			IL_00f2:
				goto __obf_state_540_7;
			IL_002e:
				goto __obf_state_540_1;


		}

		private int CountSelectedInCurrentList()
		{
			switch (0)
			{
			default:
			{
				int num = ExprUtility.Multiply((-1691519837), (0));
				List<MemoryCardBriefData>.Enumerator enumerator = currentSelectDataList.GetEnumerator();
				try
				{
					MemoryCardBriefData current = default;
					while (true)
					{
						int num2 = 3;
						while (true)
						{
							switch (num2)
							{
							case 2:
								num = ExprUtility.Add((num), (1));
								break;
							case 0:
								if (((MatchRecordView)(this)).IndexOfCardId((((MemoryCardBriefData)(current)).CardID)) >= ExprUtility.Multiply((-1691519837), (0)))
								{
									num2 = 2;
									continue;
								}
								break;
							case 3:
								if (enumerator.MoveNext())
								{
									num2 = 1;
									continue;
								}
								return num;
							default:
								current = enumerator.Current;
								if (current != null)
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

		private void HandleSelectionModeClick(int index, MemoryCardBriefData data, MatchRecordInfoItem item, bool select)
		{
			int num = 10;
			int num3 = default;
			int num6 = default;
			MemoryCardBriefData memoryCardBriefData = default;
			<>c__DisplayClass114_0 obj = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 15:
					if (currentSelectDataList.Count >= _selectCount)
					{
						num = 6;
						break;
					}
					goto IL_02b1;
				case 14:
					num3 = num6;
					if (num3 >= 0)
					{
						num = 9;
						break;
					}
					goto IL_00f4;
				case 12:
					memoryCardBriefData = currentSelectDataList[0];
					currentSelectDataList.RemoveAt(0);
					if (memoryCardBriefData != null)
					{
						num = 7;
						break;
					}
					num2 = -1;
					goto IL_038e;
				case 8:
					((MatchRecordView)(this)).ClearDetailSelectPreview();
					goto IL_0266;
				case 2:
					_detailSelectCardId = 0;
					goto IL_0073;
				case 17:
					((MatchRecordInfoItem)(item)).SetSelected((((byte)(0))) != 0);
					if (_detailSelectCardId == ((MemoryCardBriefData)(obj.data)).CardID)
					{
						num = 2;
						break;
					}
					goto IL_0073;
				case 0:
					currentSelectDataList.Add(obj.data);
					DungeonNewbieGuide.FireComplete((string)("MatchRecordItemInList" + (index + ExprUtility.Xor((-2097817526), (-2097817525)))));
					DungeonNewbieGuide.FireComplete((string)("MatchRecord_item_picked"));
					((MatchRecordView)(this)).TryTriggerFixDurabilityGuide((MemoryCardBriefData)(obj.data));
					goto IL_0362;
				case 11:
					((MatchRecordInfoItem)(item)).SetSelected(((select ? ((byte)1) : ((byte)0))) != 0);
					num = (select ? 4 : 16);
					break;
				case 4:
					if (!currentSelectDataList.Exists(obj.<HandleSelectionModeClick>b__0))
					{
						goto IL_00f4;
					}
					goto IL_0362;
				case 13:
					((YIUILoopScroll<MemoryCardBriefData, MatchRecordInfoItem>)(loopScroll)).RemoveSelectIndexRefresh((index));
					goto IL_030a;
				case 9:
					if (num3 != index)
					{
						num = 1;
						break;
					}
					goto IL_00f4;
				case 3:
				{
					int num4 = 0;
					int num5 = 0;
					TraceRt.ViewEnter((508169843));
					UIHelper.ShowTips((string)("该参赛记录正在委托中"), (TipsMode)(num4), (num5));
					TraceRt.ViewExit();
					return;
				}
				default:
					obj = new <>c__DisplayClass114_0();
					obj.data = data;
					if (!((MatchRecordView)(this)).IsMemoryCardOccupiedByCommission((MemoryCardBriefData)(obj.data)))
					{
						num = 11;
						break;
					}
					if (select)
					{
						num = 13;
						break;
					}
					goto IL_030a;
				case 1:
					((YIUILoopScroll<MemoryCardBriefData, MatchRecordInfoItem>)(loopScroll)).RemoveSelectIndexRefresh((num3));
					goto IL_00f4;
				case 16:
					currentSelectDataList.RemoveAll(obj.<HandleSelectionModeClick>b__1);
					((MatchRecordView)(this)).RefreshCellsDataOnly();
					goto IL_0266;
				case 7:
					num2 = ((MatchRecordView)(this)).IndexOfCardId((((MemoryCardBriefData)(memoryCardBriefData)).CardID));
					goto IL_038e;
				case 6:
					if (currentSelectDataList.Count > 0)
					{
						num = 12;
						break;
					}
					goto IL_02b1;
				case 5:
					{
						((MatchRecordView)(this)).RefreshSelectCardCountContent();
						return;
					}
					IL_0266:
					num = 5;
					break;
					IL_00f4:
					num = 15;
					break;
					IL_038e:
					num6 = num2;
					num = 14;
					break;
					IL_030a:
					num = 17;
					break;
					IL_0362:
					num = 8;
					break;
					IL_02b1:
					num = 0;
					break;
					IL_0073:
					num = 3;
					break;
				}
			}
		}

		private bool IsMemoryCardOccupiedByCommission(MemoryCardBriefData data)
		{
			int num = ((data == null) ? 1 : 5);
			Scene scene = default;
			ScenarioComponent scenarioComponent = default;
			object obj2 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 5:
				{
					Scene clientScene = YIUIComponent.ClientScene;
					if (clientScene == null)
					{
						scene = clientScene;
						num = 6;
					}
					else
					{
						scene = clientScene;
						num = 2;
					}
					break;
				}
				case 2:
					obj = ((Entity)(scene)).ScenarioComp();
					goto IL_00a4;
				case 0:
					return (byte)(0) != 0;
				case 3:
					scenarioComponent = (ScenarioComponent)obj2;
					num = ((scenarioComponent != null) ? 4 : 0);
					break;
				case 6:
					obj = null;
					goto IL_00a4;
				case 4:
					{
						return ((ScenarioComponent)(scenarioComponent)).IsMemoryCardInCommission((((MemoryCardBriefData)(data)).CardID));
					}
					IL_00a4:
					obj2 = obj;
					num = 3;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<ChangeScriptData>d__116))]
		private unsafe ETTask ChangeScriptData()
		{
			<ChangeScriptData>d__116 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private int GetTabIndex()
		{
			int num = 1;
			int num2;
			while (true)
			{
				switch (num)
				{
				default:
					num2 = 0;
					num2 = _displayTabs.FindIndex((cfg.Cultivation.CCultivationScript x) => ((cfg.Cultivation.CCultivationScript)(x)).ID == scriptId);
					if (num2 < 0)
					{
						goto IL_0061;
					}
					break;
				case 0:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					break;
				}
				break;
				IL_0061:
				num = 0;
			}
			return num2;
		}

		private void FiltrateMemoryCardList(int storyId)
		{
			int num = 1;
			int num2 = default;
			cfg.ip_character.CCharacterStory cCharacterStory = default;
			VtuberOutSiderBattleCondition vtuberOutSiderBattleCondition = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					if (num2 < ((cfg.ip_character.CCharacterStory)(cCharacterStory)).CompetitionLimitList.Count)
					{
						num = 0;
						continue;
					}
					goto IL_00f8;
				case 5:
				{
					cfg.ip_character.IPCharacterEnum iPCharacterEnum = (cfg.ip_character.IPCharacterEnum)ExprUtility.Multiply((-1691519837), (0));
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_009f;
				}
				case 4:
				{
					cfg.ip_character.IPCharacterEnum iPCharacterEnum = ((VtuberOutSiderBattleCondition)(vtuberOutSiderBattleCondition)).IpId;
					goto IL_00f8;
				}
				case 6:
					num2 += 1;
					goto IL_009f;
				case 0:
					vtuberOutSiderBattleCondition = ((cfg.ip_character.CCharacterStory)(cCharacterStory)).CompetitionLimitList[num2] as VtuberOutSiderBattleCondition;
					num = ((vtuberOutSiderBattleCondition != null) ? 4 : 6);
					continue;
				case 2:
					return;
					IL_009f:
					num = 3;
					continue;
					IL_00f8:
					num = 2;
					continue;
				}
				cCharacterStory = ((cfg.ip_character.TbCharacterStory)(((Tables)(CfgManager.tables)).TbCharacterStory)).GetOrDefault((storyId));
				if (cCharacterStory != null)
				{
					num = 5;
					continue;
				}
				return;
			}
		}

		[AsyncStateMachine(typeof(<OnEventSelectCompleteAction>d__119))]
		private void OnEventSelectCompleteAction()
		{
			<OnEventSelectCompleteAction>d__119 stateMachine = default;
			stateMachine.<>t__builder = AsyncVoidMethodBuilder.Create();
			stateMachine.<>4__this = this;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
		}

		private void RefreshSelectCardCountContent()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (currentMode != (MatchRecordPanelMode)ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						return;
					}
					break;
				case 0:
					((TMP_Text)(((Btn_Common_BigBase)(((MatchRecordViewBase)(this)).u_UIBtn_Common_Big)).u_ComTxt_NumberTextMeshProUGUI)).text = (string)(ZString.Format((string)("{0}/{1}"), (currentSelectDataList.Count), (_maxSelectCount)));
					((MatchRecordView)(this)).RefreshTotalScoreText();
					return;
				}
				num = 0;
			}
		}

		private void RefreshTotalScoreText()
		{
			int num = 3;
			long num2 = default;
			int num14 = default;
			MemoryCardBriefData memoryCardBriefData3 = default;
			long num18 = default;
			long num20 = default;
			CultivationRatingData cultivationRatingData = default;
			long num8 = default;
			long num5 = default;
			int num3 = default;
			CultivationRatingData cultivationRatingData3 = default;
			MemoryCardBriefData memoryCardBriefData = default;
			long num16 = default;
			int? num17 = default;
			long num11 = default;
			int? num13 = default;
			while (true)
			{
				long num4;
				int? num6;
				long num7;
				int? num9;
				switch (num)
				{
				case 1:
				{
					long num23 = num2;
					MemoryCardBriefData memoryCardBriefData4 = _externalSelectedDatas[num14];
					if (memoryCardBriefData4 == null)
					{
						memoryCardBriefData3 = memoryCardBriefData4;
						num18 = num23;
						num = 15;
					}
					else
					{
						memoryCardBriefData3 = memoryCardBriefData4;
						num18 = num23;
						num = 2;
					}
					break;
				}
				case 14:
					num4 = num20;
					num6 = null;
					goto IL_02b2;
				case 2:
				{
					long num22 = num18;
					CultivationRatingData cultivationRatingData4 = ((MemoryCardBriefData)(memoryCardBriefData3)).Rating;
					if (cultivationRatingData4 == null)
					{
						cultivationRatingData = cultivationRatingData4;
						num8 = num22;
						num = 10;
					}
					else
					{
						cultivationRatingData = cultivationRatingData4;
						num8 = num22;
						num = 12;
					}
					break;
				}
				default:
					if ((UnityEngine.Object)(((MatchRecordViewBase)(this)).u_ComTxt_ValueTextMeshProUGUI) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 7;
					break;
				case 12:
					num7 = num8;
					num9 = cultivationRatingData.Score;
					goto IL_0302;
				case 13:
					num4 = num5;
					num6 = null;
					goto IL_02b2;
				case 7:
					num2 = 0;
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0068;
				case 4:
					if (num14 < _externalSelectedDatas.Count)
					{
						num = 1;
						break;
					}
					goto IL_00c7;
				case 5:
					num4 = num20;
					num6 = cultivationRatingData3.Score;
					goto IL_02b2;
				case 9:
					if (_externalSelectedDatas != null)
					{
						num = 0;
						break;
					}
					goto IL_00c7;
				case 6:
				{
					long num21 = num2;
					MemoryCardBriefData memoryCardBriefData2 = currentSelectDataList[num3];
					if (memoryCardBriefData2 == null)
					{
						memoryCardBriefData = memoryCardBriefData2;
						num5 = num21;
						num = 13;
					}
					else
					{
						memoryCardBriefData = memoryCardBriefData2;
						num5 = num21;
						num = 17;
					}
					break;
				}
				case 17:
				{
					long num19 = num5;
					CultivationRatingData cultivationRatingData2 = ((MemoryCardBriefData)(memoryCardBriefData)).Rating;
					if (cultivationRatingData2 == null)
					{
						cultivationRatingData3 = cultivationRatingData2;
						num20 = num19;
						num = 14;
					}
					else
					{
						cultivationRatingData3 = cultivationRatingData2;
						num20 = num19;
						num = 5;
					}
					break;
				}
				case 10:
					num7 = num8;
					num9 = null;
					goto IL_0302;
				case 15:
					num7 = num18;
					num9 = null;
					goto IL_0302;
				case 0:
					num14 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00fc;
				case 11:
				{
					long num15 = num16;
					int? num12 = num17;
					num2 = num15 + num12.GetValueOrDefault();
					num3 += 1;
					goto IL_0068;
				}
				case 8:
				{
					long num10 = num11;
					int? num12 = num13;
					num2 = num10 + num12.GetValueOrDefault();
					num14 += 1;
					goto IL_00fc;
				}
				case 18:
					num = ((num3 >= currentSelectDataList.Count) ? 9 : 6);
					break;
				case 16:
					{
						((TMP_Text)(((MatchRecordViewBase)(this)).u_ComTxt_ValueTextMeshProUGUI)).text = (string)(ZString.Format((string)(Lang.GetText((300894), (((byte)(0))) != 0)), (string)(num2.ToString())));
						return;
					}
					IL_00fc:
					num = 4;
					break;
					IL_0302:
					num13 = num9;
					num11 = num7;
					num = 8;
					break;
					IL_02b2:
					num17 = num6;
					num16 = num4;
					num = 11;
					break;
					IL_00c7:
					num = 16;
					break;
					IL_0068:
					num = 18;
					break;
				}
			}
		}

		private void ResetDetailState()
		{
			_detailVersion += 1;
			_isRequesting = (byte)(0) != 0;
			((HashSet<int>)(_noDetailIds)).Clear();
			_detailCooldownUntil = 1913848805;
		}

		private bool CanPrefetch()
		{
						goto __obf_state_541_default;
			__obf_state_541_2:
				if (allDatas.Count > ExprUtility.Multiply((-1691519837), (0)))
				{
					goto __obf_state_541_3;
				}
				goto IL_0077;
			__obf_state_541_0:
				if (allDatas != null)
				{
					goto __obf_state_541_2;
				}
				goto IL_0077;
			__obf_state_541_3:
				return ((!(Time.realtimeSinceStartup >= _detailCooldownUntil)) ? 1 : 0) == 0;
			__obf_state_541_default:
				if (!_isRequesting)
				{
					goto __obf_state_541_0;
				}
				goto IL_0077;
			__obf_state_541_4:
				{
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			IL_0077:
				goto __obf_state_541_4;


		}

		private (int start, int end) GetVisibleWindow()
		{
			int num3 = default;
			int count = default;
			int num2 = default;
						goto __obf_state_542_default;
			__obf_state_542_0:
				num3 = Mathf.Min((count - ExprUtility.Xor((-2097817526), (-2097817525))), (ExprUtility.Add((num2), (8))));
				goto IL_001a;
			__obf_state_542_default:
				count = allDatas.Count;
				num2 = ((YIUILoopScroll<MemoryCardBriefData, MatchRecordInfoItem>)(loopScroll)).ItemStart;
				num3 = ((YIUILoopScroll<MemoryCardBriefData, MatchRecordInfoItem>)(loopScroll)).ItemEnd - (1);
				if (num3 < 0)
				{
					goto __obf_state_542_0;
				}
				goto IL_001a;
			__obf_state_542_2:
				{
					return (start: Mathf.Max((ExprUtility.Multiply((-1691519837), (0))), (num2)), end: Mathf.Min((count - (1)), (num3 + 9)));
				}
			IL_001a:
				goto __obf_state_542_2;


		}

		private bool HasPendingInWindow()
		{
			return ((MatchRecordView)(this)).TakeNextBatch().Count > 0;
		}

		private void OnLoopScrollValueChanged(Vector2 normalizedPosition)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					((ETTask)(((MatchRecordView)(this)).PrefetchDetails())).Coroutine();
					return;
				}
				if (((MatchRecordView)(this)).CanPrefetch())
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		[AsyncStateMachine(typeof(<PrefetchDetails>d__127))]
		private unsafe ETTask PrefetchDetails()
		{
			<PrefetchDetails>d__127 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private List<int> TakeNextBatch()
		{
			int num = 5;
			int num3 = default;
			int item2 = default;
			List<int> list = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num3 += 1;
					goto IL_0090;
				case 1:
					if (num3 <= item2)
					{
						num = 3;
						continue;
					}
					break;
				default:
				{
					(int, int) tuple = ((MatchRecordView)(this)).GetVisibleWindow();
					int item = tuple.Item1;
					item2 = tuple.Item2;
					list = new List<int>(_batchLimit);
					num3 = item;
					goto IL_0090;
				}
				case 6:
					if (!((HashSet<int>)(_noDetailIds)).Contains((num2)))
					{
						num = 4;
						continue;
					}
					goto IL_00b2;
				case 3:
					if (list.Count >= _batchLimit)
					{
						break;
					}
					num = 7;
					continue;
				case 4:
					list.Add(num2);
					goto IL_00b2;
				case 7:
					num2 = ((MemoryCardBriefData)(allDatas[num3])).CardID;
					if (num2 > 0)
					{
						num = 0;
						continue;
					}
					goto IL_00b2;
				case 0:
					{
						if (!((HashSet<int>)(_loadedDetailIds)).Contains((num2)))
						{
							num = 6;
							continue;
						}
						goto IL_00b2;
					}
					IL_0090:
					num = 1;
					continue;
					IL_00b2:
					num = 2;
					continue;
				}
				break;
			}
			return list;
		}

		[AsyncStateMachine(typeof(<RequestBatch>d__129))]
		private unsafe ETTask<bool> RequestBatch(List<int> cardIds, int version)
		{
			<RequestBatch>d__129 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.cardIds = cardIds;
			obj.version = version;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void AppendDetailsKeepingOrder(List<MemoryCardBriefData> details)
		{
			if (details == null)
			{
				return;
			}
			int num = 1;
			MemoryCardBriefData current = default;
			MemoryCardBriefData current2 = default;
			MemoryCardBriefData value = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					if (allDatas != null)
					{
						num = 2;
						break;
					}
					return;
				case 2:
					if (_detailList != null)
					{
						num = 0;
						break;
					}
					return;
				default:
					if (details.Count != 0)
					{
						num = 3;
						break;
					}
					return;
				case 0:
				{
					Dictionary<int, MemoryCardBriefData> dictionary = new Dictionary<int, MemoryCardBriefData>(details.Count);
					List<MemoryCardBriefData>.Enumerator enumerator = details.GetEnumerator();
					try
					{
						while (true)
						{
							IL_00dd:
							num = 3;
							while (true)
							{
								switch (num)
								{
								case 3:
									if (!enumerator.MoveNext())
									{
										goto end_IL_0087;
									}
									num = 1;
									continue;
								default:
									current = enumerator.Current;
									if (current != null)
									{
										num = 0;
										continue;
									}
									break;
								case 0:
									if (((MemoryCardBriefData)(current)).CardID > 0)
									{
										num = 2;
										continue;
									}
									break;
								case 2:
									dictionary[((MemoryCardBriefData)(current)).CardID] = current;
									break;
								}
								goto IL_00dd;
								continue;
								end_IL_0087:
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
					default:
						enumerator = allDatas.GetEnumerator();
						try
						{
							while (true)
							{
								num = 2;
								while (true)
								{
									switch (num)
									{
									default:
										current2 = enumerator.Current;
										if (dictionary.TryGetValue(((MemoryCardBriefData)(current2)).CardID, out value))
										{
											num = 1;
											continue;
										}
										break;
									case 3:
										MatchRecordView.CopyDetailOnlyFields((MemoryCardBriefData)(value), (MemoryCardBriefData)(current2));
										_detailList.Add(current2);
										break;
									case 2:
										if (enumerator.MoveNext())
										{
											num = 0;
											continue;
										}
										return;
									case 1:
										if (((HashSet<int>)(_loadedDetailIds)).Add((((MemoryCardBriefData)(current2)).CardID)))
										{
											num = 3;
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
			}
		}

		private void ReorderDetailListByAllDatas()
		{
			int num = 0;
			MemoryCardBriefData current = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (_detailList == null)
					{
						return;
					}
					num = 2;
					break;
				default:
					if (allDatas == null)
					{
						return;
					}
					num = 1;
					break;
				case 2:
				{
					_detailList.Clear();
					List<MemoryCardBriefData>.Enumerator enumerator = allDatas.GetEnumerator();
					try
					{
						while (true)
						{
							num = 1;
							while (true)
							{
								switch (num)
								{
								default:
									current = enumerator.Current;
									if (((HashSet<int>)(_loadedDetailIds)).Contains((((MemoryCardBriefData)(current)).CardID)))
									{
										num = 2;
										continue;
									}
									break;
								case 1:
									if (enumerator.MoveNext())
									{
										num = 0;
										continue;
									}
									return;
								case 2:
									_detailList.Add(current);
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

		private void UpdateMatchRecordDetailsLoaded(Evt_MatchRecordDetailsLoaded evt)
		{
			int num2 = default;
			HashSet<int> hashSet = default;
			bool flag = default;
						goto __obf_state_543_default;
			__obf_state_543_8:
				if (num2 < ((YIUILoopScroll<MemoryCardBriefData, MatchRecordInfoItem>)(loopScroll)).ItemEnd)
				{
					goto __obf_state_543_0;
				}
				goto IL_0185;
			__obf_state_543_6:
				((MatchRecordView)(this)).RefreshCellsDataOnly();
				return;
			__obf_state_543_11:
				if (num2 >= ((YIUILoopScroll<MemoryCardBriefData, MatchRecordInfoItem>)(loopScroll)).ItemStart)
				{
					goto __obf_state_543_8;
				}
				goto IL_0185;
			__obf_state_543_9:
				num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
				goto IL_01d7;
			__obf_state_543_default:
				if (evt.CardIds != null)
				{
					goto __obf_state_543_7;
				}
				return;
			__obf_state_543_7:
				if (evt.CardIds.Count == 0)
				{
					return;
				}
				goto __obf_state_543_5;
			__obf_state_543_3:
				hashSet = new HashSet<int>(evt.CardIds);
				flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				num2 = 0;
				goto IL_01d7;
			__obf_state_543_1:
				if (_detailList == null)
				{
					return;
				}
				goto __obf_state_543_3;
			__obf_state_543_4:
				if (num2 >= allDatas.Count)
				{
					goto IL_01b4;
				}
				goto __obf_state_543_10;
			__obf_state_543_10:
				if (((HashSet<int>)(hashSet)).Contains((((MemoryCardBriefData)(allDatas[num2])).CardID)))
				{
					goto __obf_state_543_11;
				}
				goto IL_0185;
			__obf_state_543_0:
				flag = (byte)(1) != 0;
				goto IL_01b4;
			__obf_state_543_5:
				{
					if (allDatas == null)
					{
						return;
					}
					goto __obf_state_543_1;
				}
			IL_01b4:
				if (flag)
				{
					goto __obf_state_543_6;
				}
				return;
			IL_01d7:
				goto __obf_state_543_4;
			IL_0185:
				goto __obf_state_543_9;


		}
	}
}
