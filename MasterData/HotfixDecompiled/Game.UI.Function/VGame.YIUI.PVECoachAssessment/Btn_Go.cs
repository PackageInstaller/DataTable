namespace VGame.YIUI.PVECoachAssessment
{
	public sealed class Btn_Go : Btn_GoBase
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <<OnEventClickBtnCoAction>b__8_0>d : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public MessageBoxStyle style;

			public Btn_Go <>4__this;

			public Func<ETTask> closeAction;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Btn_Go btn_Go = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 2 : 5);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							if (style == (MessageBoxStyle)ExprUtility.Xor((-2097817526), (-2097817525)))
							{
								num2 = 3;
								continue;
							}
							goto IL_0107;
						case 3:
							((ETTask<bool>)(((Btn_Go)(btn_Go)).SetBattleTeamEditorPageData())).Coroutine();
							goto IL_0107;
						case 4:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 5:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0113;
						case 0:
							eTTask = ((ETTask)(closeAction())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_0113;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0107:
							num2 = 0;
							continue;
							IL_0113:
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

		[CompilerGenerated]
		private sealed class <>c__DisplayClass13_0
		{
			public int prefSlotId;

			internal bool <GetTeamDetailAndSelectSlot>b__0(GloryMemorySlotDetailData s)
			{
				return s.ThirdKey == prefSlotId;
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass14_0
		{
			public int requiredGrade;

			internal bool <IsCanChallenge>b__0(GloryMemoryTeamBriefData team)
			{
				int num = 0;
				<>c__DisplayClass14_1 obj = default;
				while (true)
				{
					switch (num)
					{
					case 1:
						return ((IEnumerable<GloryMemorySlotBriefData>)(obj.team.SlotList)).Any((Func<GloryMemorySlotBriefData, bool>)(new Func<GloryMemorySlotBriefData, bool>(obj.<IsCanChallenge>b__1)));
					case 2:
						return (byte)(0) != 0;
					}
					obj = new <>c__DisplayClass14_1();
					obj.CS$<>8__locals1 = this;
					obj.team = team;
					num = ((obj.team.SlotList != null) ? 1 : 2);
				}
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass14_1
		{
			public GloryMemoryTeamBriefData team;

			public <>c__DisplayClass14_0 CS$<>8__locals1;

			internal bool <IsCanChallenge>b__1(GloryMemorySlotBriefData slot)
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 2:
						return CoachUtil.IsSlotSelectableForCoach((team.UnlockedSlotCount), (slot.ShowPosition));
					case 0:
						return (byte)(0) != 0;
					}
					num = ((slot.Grade < CS$<>8__locals1.requiredGrade) ? 0 : 2);
				}
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <ClearRedDot>d__15 : IAsyncStateMachine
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
					int num2 = ((num != 0) ? 3 : 0);
					ETTask<NetworkResult<ZoneCoachTowerClearRedPointResp>> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							eTTask = (ETTask<NetworkResult<ZoneCoachTowerClearRedPointResp>>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0054;
						case 5:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
						{
							RedDotHelper.SetCount((ERedDot)(28), (0));
							ZoneCoachTowerClearRedPointReq zoneCoachTowerClearRedPointReq = new ZoneCoachTowerClearRedPointReq();
							eTTask = ((ETTask<NetworkResult<ZoneCoachTowerClearRedPointResp>>)(((NetworkComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<NetworkComponent>())).SendAsync<ZoneCoachTowerClearRedPointResp>(((uint)(51449859)), (IMsg)(zoneCoachTowerClearRedPointReq), (((byte)(1))) != 0, (-652000555), (-1), (NetworkErrorHandle)(null), (NetworkReceiveErrorHandle)(null)))).GetAwaiter();
							if (!((ETTask<NetworkResult<ZoneCoachTowerClearRedPointResp>>)(eTTask)).IsCompleted)
							{
								num2 = 5;
								continue;
							}
							goto IL_0054;
						}
						case 4:
							Log.Error((string)("ZoneCoachTowerClearRedPointResp failed"));
							break;
						default:
							if (RedDotHelper.GetCount((28), (((byte)(0))) != 0) > ExprUtility.Multiply((-1691519837), (0)))
							{
								num2 = 2;
								continue;
							}
							break;
						case 1:
							{
								NetworkResult<ZoneCoachTowerClearRedPointResp> networkResult = ((ETTask<NetworkResult<ZoneCoachTowerClearRedPointResp>>)(eTTask)).GetResult();
								if (!((NetworkResult<ZoneCoachTowerClearRedPointResp>*)((nint)(&networkResult)))->IsSuccess)
								{
									num2 = 4;
									continue;
								}
								break;
							}
							IL_0054:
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
		private struct <GetTeamDetailAndSelectSlot>d__13 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<GloryMemorySlotDetailData> <>t__builder;

			public Btn_Go <>4__this;

			public int teamId;

			private <>c__DisplayClass13_0 <>8__1;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Btn_Go btn_Go = <>4__this;
				GloryMemorySlotDetailData gloryMemorySlotDetailData2;
				try
				{
					int num2 = ((num != 0) ? 10 : 5);
					GloryMemorySlotDetailData gloryMemorySlotDetailData3 = default;
					ETTask eTTask = default;
					List<GloryMemorySlotDetailData> slotList = default;
					GloryMemoryTeamDetailData value = default;
					string text = default;
					GloryMemorySlotDetailData current = default;
					while (true)
					{
						switch (num2)
						{
						case 12:
							gloryMemorySlotDetailData2 = gloryMemorySlotDetailData3;
							break;
						case 9:
							gloryMemorySlotDetailData2 = null;
							break;
						case 5:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0098;
						case 7:
							slotList = value.SlotList;
							if (slotList != null)
							{
								num2 = 8;
								continue;
							}
							goto IL_00d6;
						default:
							<>8__1 = new <>c__DisplayClass13_0();
							eTTask = ((ETTask)(((CoachRunningComponent)(((CoachComponent)(btn_Go._coachComponent)).RunningComp())).GetFromTeamDetail((teamId)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_0098;
						case 4:
							((ETTask)(eTTask)).GetResult();
							num2 = ((!((CoachComponent)(btn_Go._coachComponent)).RunningComp().TeamDetailDict.TryGetValue(teamId, out value)) ? 9 : 7);
							continue;
						case 0:
							text = ((LocalStorageComponent)(((Entity)(btn_Go._coachComponent)).LocalStorageComp())).GetStringAccountPref((string)("CoachSelectSLotId"), (string)(null));
							gloryMemorySlotDetailData3 = null;
							if (!string.IsNullOrEmpty(text))
							{
								num2 = 6;
								continue;
							}
							goto IL_01d4;
						case 1:
							gloryMemorySlotDetailData2 = null;
							break;
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<GloryMemorySlotDetailData>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 8:
							if (slotList.Count != 0)
							{
								num2 = 0;
								continue;
							}
							goto IL_00d6;
						case 11:
							gloryMemorySlotDetailData3 = slotList.Find((GloryMemorySlotDetailData s) => s.ThirdKey == <>8__1.prefSlotId);
							goto IL_01d4;
						case 6:
							if (int.TryParse(text, out <>8__1.prefSlotId))
							{
								num2 = 11;
								continue;
							}
							goto IL_01d4;
						case 3:
							{
								GloryMemorySlotDetailData gloryMemorySlotDetailData = null;
								int num3 = -2147483648;
								List<GloryMemorySlotDetailData>.Enumerator enumerator = slotList.GetEnumerator();
								try
								{
									while (true)
									{
										IL_02d7:
										num2 = 1;
										while (true)
										{
											switch (num2)
											{
											default:
												current = enumerator.Current;
												if (current.Point > num3)
												{
													num2 = 2;
													continue;
												}
												break;
											case 2:
												num3 = current.Point;
												gloryMemorySlotDetailData = current;
												break;
											case 1:
												if (enumerator.MoveNext())
												{
													num2 = 0;
													continue;
												}
												goto end_IL_02ac;
											}
											goto IL_02d7;
											continue;
											end_IL_02ac:
											break;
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
											if (num < ExprUtility.Multiply((-1691519837), (0)))
											{
												goto IL_0328;
											}
											break;
										case 1:
											((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
											break;
										}
										break;
										IL_0328:
										num2 = 1;
									}
								}
								gloryMemorySlotDetailData2 = 0 switch
								{
									_ => gloryMemorySlotDetailData, 
								};
								break;
							}
							IL_0098:
							num2 = 4;
							continue;
							IL_01d4:
							num2 = ((gloryMemorySlotDetailData3 == null) ? 3 : 12);
							continue;
							IL_00d6:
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
					<>8__1 = null;
					((ETAsyncTaskMethodBuilder<GloryMemorySlotDetailData>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<>8__1 = null;
				((ETAsyncTaskMethodBuilder<GloryMemorySlotDetailData>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult((GloryMemorySlotDetailData)(gloryMemorySlotDetailData2));
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<GloryMemorySlotDetailData>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <SetBattleTeamEditorPageData>d__12 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public Btn_Go <>4__this;

			private CoachRunningComponent <runningComp>5__2;

			private int <teamId>5__3;

			private DungeonComponent <dungeonComp>5__4;

			private int <slotId>5__5;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Btn_Go btn_Go = <>4__this;
				bool flag;
				try
				{
					int num2 = num switch
					{
						0 => 44, 
						1 => 42, 
						2 => 4, 
						_ => 15, 
					};
					DungeonComponent dungeonComponent16 = default;
					DungeonTeamData dungeonTeamData22 = default;
					DungeonTeamData dungeonTeamData21 = default;
					ZoneFightPveGetOpponentResp zoneFightPveGetOpponentResp = default;
					ETTask<ZoneFightPveGetOpponentResp> eTTask = default;
					int num10 = default;
					CDungeonConf cDungeonConf2 = default;
					ref <SetBattleTeamEditorPageData>d__12 reference3 = default;
					DungeonComponent dungeonComponent2 = default;
					DungeonTeamData dungeonTeamData2 = default;
					DungeonTeamData dungeonTeamData3 = default;
					DungeonComponent dungeonComponent5 = default;
					ZoneFightExplosionPointInfo zoneFightExplosionPointInfo2 = default;
					DungeonComponent dungeonComponent20 = default;
					DungeonTeamData dungeonTeamData28 = default;
					DungeonTeamData dungeonTeamData30 = default;
					object obj15 = default;
					object obj = default;
					DungeonComponent dungeonComponent12 = default;
					DungeonTeamData dungeonTeamData14 = default;
					DungeonTeamData dungeonTeamData13 = default;
					object obj7 = default;
					GloryMemorySlotDetailData gloryMemorySlotDetailData = default;
					ETTask<GloryMemorySlotDetailData> eTTask2 = default;
					DungeonComponent dungeonComponent8 = default;
					DungeonTeamData dungeonTeamData7 = default;
					DungeonTeamData dungeonTeamData9 = default;
					YIUI_BattleTeamEditorComponent yIUI_BattleTeamEditorComponent3 = default;
					cfg.Coach.CCoachLevel cCoachLevel3 = default;
					int num6 = default;
					DungeonComponent dungeonComponent11 = default;
					DungeonTeamData dungeonTeamData12 = default;
					DungeonTeamData dungeonTeamData11 = default;
					YIUI_BattleTeamEditorComponent yIUI_BattleTeamEditorComponent5 = default;
					object obj11 = default;
					GloryMemoryTeamBriefData gloryMemoryTeamBriefData = default;
					DungeonComponent dungeonComponent3 = default;
					DungeonTeamData dungeonTeamData5 = default;
					DungeonTeamData dungeonTeamData4 = default;
					object obj2 = default;
					object obj6 = default;
					CellBoxTeamInfo cellBoxTeamInfo = default;
					ref <SetBattleTeamEditorPageData>d__12 reference = default;
					int num11 = default;
					DungeonComponent dungeonComponent15 = default;
					DungeonTeamData dungeonTeamData18 = default;
					DungeonTeamData dungeonTeamData20 = default;
					object obj10 = default;
					DungeonComponent dungeonComponent6 = default;
					object obj3 = default;
					int num9 = default;
					YIUI_BattleTeamEditorComponent yIUI_BattleTeamEditorComponent = default;
					cfg.Coach.CCoachLevel cCoachLevel = default;
					int num3 = default;
					int num4 = default;
					while (true)
					{
						int num13;
						DungeonComponent dungeonComponent14;
						DungeonTeamData dungeonTeamData17;
						DungeonTeamData dungeonTeamData19;
						object obj9;
						ref <SetBattleTeamEditorPageData>d__12 reference2;
						int num12;
						DungeonComponent dungeonComponent19;
						DungeonTeamData dungeonTeamData27;
						DungeonTeamData dungeonTeamData29;
						object obj14;
						DungeonComponent dungeonComponent9;
						object obj5;
						DungeonComponent dungeonComponent7;
						DungeonTeamData dungeonTeamData6;
						DungeonTeamData dungeonTeamData8;
						object obj4;
						GloryMemorySlotDetailData gloryMemorySlotDetailData2;
						YIUI_BattleTeamEditorComponent yIUI_BattleTeamEditorComponent2;
						cfg.Coach.CCoachLevel cCoachLevel2;
						int num5;
						int num7;
						DungeonComponent dungeonComponent18;
						DungeonTeamData dungeonTeamData25;
						DungeonTeamData dungeonTeamData26;
						object obj13;
						DungeonComponent dungeonComponent13;
						DungeonTeamData dungeonTeamData15;
						DungeonTeamData dungeonTeamData16;
						object obj8;
						object obj12;
						switch (num2)
						{
						case 27:
							num13 = 0;
							goto IL_0a1d;
						case 35:
							dungeonComponent14 = dungeonComponent16;
							dungeonTeamData17 = dungeonTeamData22;
							dungeonTeamData19 = dungeonTeamData21;
							obj9 = null;
							goto IL_09b5;
						case 28:
						{
							zoneFightPveGetOpponentResp = ((ETTask<ZoneFightPveGetOpponentResp>)(eTTask)).GetResult();
							num10 = ((cfg.Coach.CCoachLevel)(btn_Go._curCoachLevelInfo)).BattleID;
							CDungeonConf cDungeonConf = ((TbDungeonConf)(((Tables)(CfgManager.tables)).TbDungeonConf)).GetOrDefault((num10));
							if (cDungeonConf == null)
							{
								cDungeonConf2 = cDungeonConf;
								num2 = 27;
							}
							else
							{
								cDungeonConf2 = cDungeonConf;
								num2 = 34;
							}
							continue;
						}
						case 40:
							reference2 = ref reference3;
							num12 = -1;
							goto IL_08cf;
						case 31:
							num = (<>1__state = 2);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 14:
							dungeonComponent19 = dungeonComponent2;
							dungeonTeamData27 = dungeonTeamData2;
							dungeonTeamData29 = dungeonTeamData3;
							obj14 = null;
							goto IL_0955;
						case 41:
							dungeonComponent9 = dungeonComponent5;
							obj5 = ((ZoneFightExplosionPointInfo)(zoneFightExplosionPointInfo2)).ExplosionPointList;
							goto IL_0a4b;
						case 19:
							dungeonComponent19 = dungeonComponent20;
							dungeonTeamData27 = dungeonTeamData28;
							dungeonTeamData29 = dungeonTeamData30;
							obj14 = obj15;
							if (obj14 == null)
							{
								obj = obj14;
								dungeonTeamData3 = dungeonTeamData29;
								dungeonTeamData2 = dungeonTeamData27;
								dungeonComponent2 = dungeonComponent19;
								num2 = 14;
								continue;
							}
							goto IL_0955;
						case 37:
						{
							DungeonComponent dungeonComponent17 = dungeonComponent12;
							DungeonTeamData dungeonTeamData23 = dungeonTeamData14;
							DungeonTeamData dungeonTeamData24 = dungeonTeamData13;
							GloryMemoryDungeonData gloryData = ServerDataConverter.GetGloryMemoryDungeonData((IEnumerable<int>)(obj7));
							TraceRt.ViewDirect((338387372));
							dungeonTeamData24.GloryData = gloryData;
							((DungeonComponent)(dungeonComponent17)).SetDungeonTeamData((DungeonTeamData)(dungeonTeamData23), (((byte)(1))) != 0);
							eTTask = ((ETTask<ZoneFightPveGetOpponentResp>)(((DungeonComponent)(<dungeonComp>5__4)).RequestOpponentInfo((((cfg.Coach.CCoachLevel)(btn_Go._curCoachLevelInfo)).BattleID)))).GetAwaiter();
							if (!((ETTask<ZoneFightPveGetOpponentResp>)(eTTask)).IsCompleted)
							{
								num2 = 31;
								continue;
							}
							goto IL_0579;
						}
						case 21:
							gloryMemorySlotDetailData = ((ETTask<GloryMemorySlotDetailData>)(eTTask2)).GetResult();
							if (gloryMemorySlotDetailData == null)
							{
								reference3 = ref this;
								num2 = 40;
							}
							else
							{
								reference3 = ref this;
								num2 = 25;
							}
							continue;
						case 7:
							dungeonComponent7 = dungeonComponent8;
							dungeonTeamData6 = dungeonTeamData7;
							dungeonTeamData8 = dungeonTeamData9;
							obj4 = null;
							goto IL_09ed;
						case 26:
							(<teamId>5__3, <slotId>5__5) = ((CoachRunningComponent)(<runningComp>5__2)).GetMaxPointSlot();
							if (<slotId>5__5 < 0)
							{
								gloryMemorySlotDetailData2 = null;
								goto IL_01ef;
							}
							num2 = 13;
							continue;
						case 20:
							yIUI_BattleTeamEditorComponent2 = yIUI_BattleTeamEditorComponent3;
							cCoachLevel2 = cCoachLevel3;
							num5 = num6;
							num7 = 0;
							goto IL_0a9b;
						case 16:
							dungeonComponent18 = dungeonComponent11;
							dungeonTeamData25 = dungeonTeamData12;
							dungeonTeamData26 = dungeonTeamData11;
							obj13 = null;
							goto IL_092d;
						case 44:
							eTTask2 = (ETTask<GloryMemorySlotDetailData>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01ae;
						case 25:
							reference2 = ref reference3;
							num12 = gloryMemorySlotDetailData.ThirdKey;
							goto IL_08cf;
						case 3:
						{
							YIUI_BattleTeamEditorComponent yIUI_BattleTeamEditorComponent6 = yIUI_BattleTeamEditorComponent5;
							cfg.Coach.CCoachLevel curCoachLevelInfo = btn_Go._curCoachLevelInfo;
							int num14 = <teamId>5__3;
							if (<slotId>5__5 < ExprUtility.Multiply((-1691519837), (0)))
							{
								num6 = num14;
								cCoachLevel3 = curCoachLevelInfo;
								yIUI_BattleTeamEditorComponent3 = yIUI_BattleTeamEditorComponent6;
								num2 = 20;
							}
							else
							{
								num6 = num14;
								cCoachLevel3 = curCoachLevelInfo;
								yIUI_BattleTeamEditorComponent3 = yIUI_BattleTeamEditorComponent6;
								num2 = 38;
							}
							continue;
						}
						case 29:
						{
							DungeonComponent dungeonComponent21 = dungeonComponent16;
							DungeonTeamData dungeonTeamData31 = dungeonTeamData22;
							dungeonTeamData21.ExtraBuildData = ServerDataConverter.GetTeamExtraBuildData((Cfg.TeamExtraBuildData)(obj11));
							if (gloryMemoryTeamBriefData == null)
							{
								dungeonTeamData9 = dungeonTeamData31;
								dungeonTeamData7 = dungeonTeamData31;
								dungeonComponent8 = dungeonComponent21;
								num2 = 7;
							}
							else
							{
								dungeonTeamData9 = dungeonTeamData31;
								dungeonTeamData7 = dungeonTeamData31;
								dungeonComponent8 = dungeonComponent21;
								num2 = 17;
							}
							continue;
						}
						case 10:
							dungeonComponent13 = dungeonComponent3;
							dungeonTeamData15 = dungeonTeamData5;
							dungeonTeamData16 = dungeonTeamData4;
							obj8 = null;
							goto IL_098d;
						case 33:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
							return;
						case 6:
							obj12 = obj2;
							if (obj12 == null)
							{
								obj6 = obj12;
								num2 = 0;
								continue;
							}
							goto IL_08fb;
						case 43:
							dungeonComponent18 = dungeonComponent11;
							dungeonTeamData25 = dungeonTeamData12;
							dungeonTeamData26 = dungeonTeamData11;
							obj13 = ((CellBoxTeamInfo)(cellBoxTeamInfo)).Info;
							goto IL_092d;
						case 0:
							obj12 = null;
							goto IL_08fb;
						case 5:
							if (!((CoachRunningComponent)(<runningComp>5__2)).IsSlotSelectable((<teamId>5__3), (<slotId>5__5)))
							{
								num2 = 26;
								continue;
							}
							goto IL_028f;
						case 1:
							reference.<slotId>5__5 = num11;
							goto IL_08a7;
						case 24:
							num2 = 9;
							continue;
						case 36:
							num = (<>1__state = 1);
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
							return;
						case 22:
							eTTask2 = ((ETTask<GloryMemorySlotDetailData>)(((Btn_Go)(btn_Go)).GetTeamDetailAndSelectSlot((<teamId>5__3)))).GetAwaiter();
							if (!((ETTask<GloryMemorySlotDetailData>)(eTTask2)).IsCompleted)
							{
								num2 = 33;
								continue;
							}
							goto IL_01ae;
						case 11:
							dungeonComponent14 = dungeonComponent15;
							dungeonTeamData17 = dungeonTeamData18;
							dungeonTeamData19 = dungeonTeamData20;
							obj9 = obj10;
							if (obj9 == null)
							{
								obj11 = obj9;
								dungeonTeamData21 = dungeonTeamData19;
								dungeonTeamData22 = dungeonTeamData17;
								dungeonComponent16 = dungeonComponent14;
								num2 = 35;
								continue;
							}
							goto IL_09b5;
						case 13:
							eTTask2 = ((ETTask<GloryMemorySlotDetailData>)(((CoachRunningComponent)(<runningComp>5__2)).GetTeamSlotDetailInfo((<teamId>5__3), (<slotId>5__5)))).GetAwaiter();
							if (!((ETTask<GloryMemorySlotDetailData>)(eTTask2)).IsCompleted)
							{
								num2 = 36;
								continue;
							}
							goto IL_07be;
						case 32:
							gloryMemorySlotDetailData2 = ((ETTask<GloryMemorySlotDetailData>)(eTTask2)).GetResult();
							goto IL_01ef;
						case 34:
							num13 = ((CDungeonConf)(cDungeonConf2)).LevelID;
							goto IL_0a1d;
						case 8:
							dungeonComponent13 = dungeonComponent3;
							dungeonTeamData15 = dungeonTeamData5;
							dungeonTeamData16 = dungeonTeamData4;
							obj8 = ((CellBoxTeamInfo)(cellBoxTeamInfo)).TeamExtraBuildData;
							goto IL_098d;
						default:
							<runningComp>5__2 = ((CoachComponent)(btn_Go._coachComponent)).RunningComp();
							<teamId>5__3 = ((CoachRunningComponent)(<runningComp>5__2)).GetTeamId();
							cellBoxTeamInfo = null;
							<dungeonComp>5__4 = ((Entity)(YIUIComponent.ClientScene)).DungeonComp();
							gloryMemorySlotDetailData = null;
							<slotId>5__5 = -1;
							if (<teamId>5__3 != 0)
							{
								num2 = 22;
								continue;
							}
							goto IL_08a7;
						case 42:
							eTTask2 = (ETTask<GloryMemorySlotDetailData>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_07be;
						case 17:
							dungeonComponent7 = dungeonComponent8;
							dungeonTeamData6 = dungeonTeamData7;
							dungeonTeamData8 = dungeonTeamData9;
							obj4 = gloryMemoryTeamBriefData.BadgeDisplayList;
							goto IL_09ed;
						case 39:
						{
							cellBoxTeamInfo = (CellBoxTeamInfo)obj6;
							gloryMemoryTeamBriefData = ((CoachRunningComponent)(<runningComp>5__2)).GetTeamBriefDataById((<teamId>5__3));
							DungeonComponent dungeonComponent10 = <dungeonComp>5__4;
							DungeonTeamData dungeonTeamData10 = new DungeonTeamData();
							if (cellBoxTeamInfo == null)
							{
								dungeonTeamData11 = dungeonTeamData10;
								dungeonTeamData12 = dungeonTeamData10;
								dungeonComponent11 = dungeonComponent10;
								num2 = 16;
							}
							else
							{
								dungeonTeamData11 = dungeonTeamData10;
								dungeonTeamData12 = dungeonTeamData10;
								dungeonComponent11 = dungeonComponent10;
								num2 = 43;
							}
							continue;
						}
						case 2:
							dungeonComponent9 = dungeonComponent5;
							obj5 = null;
							goto IL_0a4b;
						case 23:
						{
							((DungeonComponent)(dungeonComponent6)).SetExplosionData((List<DungeonExplosionData>)(ServerDataConverter.ToList((IEnumerable<ZoneFightExplosionPointDetailInfo>)(obj3), (Func<ZoneFightExplosionPointDetailInfo, DungeonExplosionData>)(new Func<ZoneFightExplosionPointDetailInfo, DungeonExplosionData>(ServerDataConverter.GetExplosionData)))));
							((DungeonComponent)(<dungeonComp>5__4)).SetDungeonTeamData((DungeonTeamData)(new DungeonTeamData
							{
								SaveData = ServerDataConverter.GetTeamSaveData((CellBoxInfoMsg)(((CellBoxTeamInfo)(((ZoneFightPveGetOpponentResp)(zoneFightPveGetOpponentResp)).Info)).Info), (((byte)(0))) != 0, (ESaveDataSource)(2)),
								ExtraBuildData = ServerDataConverter.GetTeamExtraBuildData((Cfg.TeamExtraBuildData)(((CellBoxTeamInfo)(((ZoneFightPveGetOpponentResp)(zoneFightPveGetOpponentResp)).Info)).TeamExtraBuildData))
							}), (((byte)(0))) != 0);
							((DungeonComponent)(<dungeonComp>5__4)).SetCoachDungeonData((CoachDungeonData)(new CoachDungeonData
							{
								GloryTeamId = <teamId>5__3,
								GlorySlotId = <slotId>5__5
							}));
							((CoachComponent)(btn_Go._coachComponent)).SetMatchChallengeLevel((((cfg.Coach.CCoachLevel)(btn_Go._curCoachLevelInfo)).Level), (((CoachComponent)(btn_Go._coachComponent)).GetCoachLevel()));
							YIUI_BattleTeamEditorComponent yIUI_BattleTeamEditorComponent4 = ((YIUIComponent)(YIUIComponent.Instance)).GetUIComponent<YIUI_BattleTeamEditorComponent>();
							if (yIUI_BattleTeamEditorComponent4 == null)
							{
								yIUI_BattleTeamEditorComponent5 = yIUI_BattleTeamEditorComponent4;
								num2 = 24;
							}
							else
							{
								yIUI_BattleTeamEditorComponent5 = yIUI_BattleTeamEditorComponent4;
								num2 = 3;
							}
							continue;
						}
						case 18:
						{
							int num8 = num9;
							EDungeonType eDungeonType = (EDungeonType)6;
							((DungeonComponent)(<dungeonComp>5__4)).SetDungeonBasicData((num10), (EDungeonType)((int)eDungeonType), (num8));
							DungeonComponent dungeonComponent4 = <dungeonComp>5__4;
							ZoneFightExplosionPointInfo zoneFightExplosionPointInfo = ((ZoneFightPveGetOpponentResp)(zoneFightPveGetOpponentResp)).ExplosionPointInfo;
							if (zoneFightExplosionPointInfo == null)
							{
								zoneFightExplosionPointInfo2 = zoneFightExplosionPointInfo;
								dungeonComponent5 = dungeonComponent4;
								num2 = 2;
							}
							else
							{
								zoneFightExplosionPointInfo2 = zoneFightExplosionPointInfo;
								dungeonComponent5 = dungeonComponent4;
								num2 = 41;
							}
							continue;
						}
						case 38:
							yIUI_BattleTeamEditorComponent2 = yIUI_BattleTeamEditorComponent3;
							cCoachLevel2 = cCoachLevel3;
							num5 = num6;
							num7 = <slotId>5__5;
							goto IL_0a9b;
						case 30:
							((YIUI_BattleTeamEditorComponent)(yIUI_BattleTeamEditorComponent)).OpenPVETeamEditorPanel((cfg.Coach.CCoachLevel)(cCoachLevel), (num3), (num4));
							goto case 24;
						case 12:
						{
							DungeonComponent dungeonComponent = dungeonComponent2;
							DungeonTeamData dungeonTeamData = dungeonTeamData2;
							dungeonTeamData3.SaveData = ServerDataConverter.GetTeamSaveData((CellBoxInfoMsg)(obj), (((byte)(1))) != 0, (ESaveDataSource)(4));
							if (cellBoxTeamInfo == null)
							{
								dungeonTeamData4 = dungeonTeamData;
								dungeonTeamData5 = dungeonTeamData;
								dungeonComponent3 = dungeonComponent;
								num2 = 10;
							}
							else
							{
								dungeonTeamData4 = dungeonTeamData;
								dungeonTeamData5 = dungeonTeamData;
								dungeonComponent3 = dungeonComponent;
								num2 = 8;
							}
							continue;
						}
						case 4:
							eTTask = (ETTask<ZoneFightPveGetOpponentResp>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0579;
						case 9:
							{
								flag = (byte)(1) != 0;
								break;
							}
							IL_01ef:
							gloryMemorySlotDetailData = gloryMemorySlotDetailData2;
							goto IL_028f;
							IL_028f:
							obj2 = gloryMemorySlotDetailData?.CellBox;
							num2 = 6;
							continue;
							IL_08cf:
							num11 = num12;
							reference = ref reference2;
							num2 = 1;
							continue;
							IL_09ed:
							obj7 = obj4;
							dungeonTeamData13 = dungeonTeamData8;
							dungeonTeamData14 = dungeonTeamData6;
							dungeonComponent12 = dungeonComponent7;
							num2 = 37;
							continue;
							IL_0a1d:
							num9 = num13;
							num2 = 18;
							continue;
							IL_07be:
							num2 = 32;
							continue;
							IL_08a7:
							num2 = 5;
							continue;
							IL_0579:
							num2 = 28;
							continue;
							IL_08fb:
							obj6 = obj12;
							num2 = 39;
							continue;
							IL_098d:
							obj10 = obj8;
							dungeonTeamData20 = dungeonTeamData16;
							dungeonTeamData18 = dungeonTeamData15;
							dungeonComponent15 = dungeonComponent13;
							num2 = 11;
							continue;
							IL_09b5:
							obj11 = obj9;
							dungeonTeamData21 = dungeonTeamData19;
							dungeonTeamData22 = dungeonTeamData17;
							dungeonComponent16 = dungeonComponent14;
							num2 = 29;
							continue;
							IL_0a4b:
							obj3 = obj5;
							dungeonComponent6 = dungeonComponent9;
							num2 = 23;
							continue;
							IL_01ae:
							num2 = 21;
							continue;
							IL_092d:
							obj15 = obj13;
							dungeonTeamData30 = dungeonTeamData26;
							dungeonTeamData28 = dungeonTeamData25;
							dungeonComponent20 = dungeonComponent18;
							num2 = 19;
							continue;
							IL_0a9b:
							num4 = num7;
							num3 = num5;
							cCoachLevel = cCoachLevel2;
							yIUI_BattleTeamEditorComponent = yIUI_BattleTeamEditorComponent2;
							num2 = 30;
							continue;
							IL_0955:
							obj = obj14;
							dungeonTeamData3 = dungeonTeamData29;
							dungeonTeamData2 = dungeonTeamData27;
							dungeonComponent2 = dungeonComponent19;
							num2 = 12;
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
					<runningComp>5__2 = null;
					<dungeonComp>5__4 = null;
					((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				<runningComp>5__2 = null;
				<dungeonComp>5__4 = null;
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

		private CoachComponent _coachComponent;

		private cfg.Coach.CCoachLevel _curCoachLevelInfo;

		private bool _isChallenge;

		protected override void Initialize()
		{
			_coachComponent = ((Entity)(YIUIComponent.ClientScene)).CoachComp();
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

		protected unsafe override void OnEventClickBtnCoAction()
		{
			int num = 7;
			while (true)
			{
				switch (num)
				{
				case 1:
					num = ((((cfg.Coach.CCoachLevel)(_curCoachLevelInfo)).Level >= _coachComponent.CoachLevel) ? 4 : 0);
					break;
				case 5:
					if (_isChallenge)
					{
						num = 3;
						break;
					}
					goto IL_01d6;
				case 0:
				{
					string contentText = ZString.Format((string)(Lang.GetText((300904), (((byte)(0))) != 0)), (string)(Lang.GetText((300847), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0)));
					PopupData popupData = new PopupData
					{
						Title = "反复挑战提示",
						ContentText = contentText,
						OkLabel = "确定",
						CancelLabel = "取消",
						Style = (MessageBoxStyle)3,
						Callback = [AsyncStateMachine(typeof(<<OnEventClickBtnCoAction>b__8_0>d))] (MessageBoxStyle style, Func<ETTask> closeAction) =>
						{
							<<OnEventClickBtnCoAction>b__8_0>d obj = default;
							obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
							obj.<>4__this = this;
							obj.style = style;
							obj.closeAction = closeAction;
							obj.<>1__state = -1;
							((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
							return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
						}
					};
					((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<PopupPanel, PopupData>((PopupData)(popupData), (EWindowOpenOption)(0));
					return;
				}
				case 3:
					((ETTask)(((Btn_Go)(this)).ClearRedDot())).Coroutine();
					goto IL_01d6;
				case 6:
				{
					string text = Lang.GetText((300849), (((byte)(0))) != 0);
					int num2 = ExprUtility.Multiply((-1691519837), (0));
					int num3 = 0;
					TraceRt.ViewEnter((431301330));
					UIHelper.ShowTips((string)(text), (TipsMode)(num2), (num3));
					TraceRt.ViewExit();
					return;
				}
				case 2:
					num = (CoachUtil.IsChallengeLevel((cfg.Coach.CCoachLevel)(_curCoachLevelInfo)) ? 5 : 6);
					break;
				default:
					if (_curCoachLevelInfo != null)
					{
						num = 2;
						break;
					}
					return;
				case 4:
					{
						((ETTask<bool>)(((Btn_Go)(this)).SetBattleTeamEditorPageData())).Coroutine();
						return;
					}
					IL_01d6:
					num = 1;
					break;
				}
			}
		}

		public void SetBtnGoData(cfg.Coach.CCoachLevel level)
		{
			int num = 1;
			UIStateBinder uIStateBinder3 = default;
			UIStateBinder uIStateBinder = default;
			int num2 = default;
			EGradeType eGradeType = default;
			while (true)
			{
				UIStateBinder uIStateBinder2;
				int num3;
				switch (num)
				{
				case 2:
					uIStateBinder2 = uIStateBinder3;
					num3 = 0;
					goto IL_00c4;
				case 3:
					uIStateBinder2 = uIStateBinder3;
					num3 = 2;
					goto IL_00c4;
				case 0:
					{
						((UIStateBinder)(uIStateBinder)).ApplyState((num2));
						((TMP_Text)(((Btn_GoBase)(this)).u_ComTxt_Btn_1TextMeshProUGUI)).text = (string)(ZString.Format((string)("挑战队伍资质需求：{0}"), (string)(Btn_Go.GetGradeLabel((EGradeType)((int)eGradeType)))));
						return;
					}
					IL_00c4:
					num2 = num3;
					uIStateBinder = uIStateBinder2;
					num = 0;
					continue;
				}
				_curCoachLevelInfo = level;
				eGradeType = ((cfg.Coach.CCoachLevel)(level)).RequiredTeamGrade;
				((Btn_Go)(this)).IsCanChallenge();
				((GameObject)(((UnityEngine.Component)(((Btn_GoBase)(this)).u_ComTapRectTransform)).gameObject)).SetActive(((((_isChallenge ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0);
				UIStateBinder uIStateBinder4 = ((Btn_GoBase)(this)).u_ComBtn_GoUIStateBinder;
				if (!CoachUtil.IsChallengeLevel((cfg.Coach.CCoachLevel)(level)))
				{
					uIStateBinder3 = uIStateBinder4;
					num = 3;
				}
				else
				{
					uIStateBinder3 = uIStateBinder4;
					num = 2;
				}
			}
		}

		private static string GetGradeLabel(EGradeType gradeType)
		{
			switch (gradeType)
			{
			case EGradeType.GradeE:
				return "E";
			case EGradeType.GradeCPlus:
				return "C+";
			case EGradeType.GradeF:
				return "F";
			case EGradeType.GradeC:
				return "C";
			case EGradeType.GradeSPlus:
				return "S+";
			case EGradeType.GradeEMinus:
				return "E-";
			case EGradeType.GradeCMinus:
				return "C-";
			case EGradeType.GradeFPlus:
				return "F+";
			case EGradeType.GradeBPlus:
				return "B+";
			case EGradeType.GradeSS:
				return "SS";
			case EGradeType.GradeDPlus:
				return "D+";
			case EGradeType.GradeAPlus:
				return "A+";
			case EGradeType.GradeA:
				return "A";
			case EGradeType.GradeBMinus:
				return "B-";
			case EGradeType.GradeB:
				return "B";
			case EGradeType.GradeDMinus:
				return "D-";
			case EGradeType.GradeAMinus:
				return "A-";
			default:
				switch (0)
				{
				default:
				{
					int num = (int)gradeType;
					return num.ToString();
				}
				}
			case EGradeType.GradeS:
				return "S";
			case EGradeType.GradeD:
				return "D";
			case EGradeType.GradeEPlus:
				return "E+";
			}
		}

		private TMP_FontAsset ResolveFontRequest(int a, string fontAssetName)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					return ((TMP_Text)(((Btn_GoBase)(this)).u_ComTxt_Btn_1TextMeshProUGUI)).font;
				}
				if (fontAssetName == "YingHeiPRC W8")
				{
					num = 1;
					continue;
				}
				return null;
			}
		}

		[AsyncStateMachine(typeof(<SetBattleTeamEditorPageData>d__12))]
		private unsafe ETTask<bool> SetBattleTeamEditorPageData()
		{
			<SetBattleTeamEditorPageData>d__12 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<GetTeamDetailAndSelectSlot>d__13))]
		private unsafe ETTask<GloryMemorySlotDetailData> GetTeamDetailAndSelectSlot(int teamId)
		{
			<GetTeamDetailAndSelectSlot>d__13 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<GloryMemorySlotDetailData>.Create();
			obj.<>4__this = this;
			obj.teamId = teamId;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<GloryMemorySlotDetailData>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<GloryMemorySlotDetailData>*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void IsCanChallenge()
		{
			CoachRunningComponent coachRunningComponent = default;
			<>c__DisplayClass14_0 obj = default;
						goto __obf_state_362_default;
			__obf_state_362_1:
				if (((CoachRunningComponent)(coachRunningComponent)).GetTeamCount() > 0)
				{
					goto __obf_state_362_2;
				}
				goto IL_001e;
			__obf_state_362_default:
				obj = new <>c__DisplayClass14_0();
				coachRunningComponent = ((CoachComponent)(_coachComponent)).RunningComp();
				if (coachRunningComponent.TeamBriefList != null)
				{
					goto __obf_state_362_1;
				}
				goto IL_001e;
			__obf_state_362_0:
				_isChallenge = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				return;
			__obf_state_362_2:
				{
					obj.requiredGrade = (int)((cfg.Coach.CCoachLevel)(_curCoachLevelInfo)).RequiredTeamGrade;
					_isChallenge = ((IEnumerable<GloryMemoryTeamBriefData>)(coachRunningComponent.TeamBriefList)).Any((Func<GloryMemoryTeamBriefData, bool>)(new Func<GloryMemoryTeamBriefData, bool>(obj.<IsCanChallenge>b__0)));
					return;
				}
			IL_001e:
				goto __obf_state_362_0;


		}

		[AsyncStateMachine(typeof(<ClearRedDot>d__15))]
		private unsafe ETTask ClearRedDot()
		{
			<ClearRedDot>d__15 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
