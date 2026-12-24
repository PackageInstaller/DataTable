namespace VGame.Battle.Function
{
	[FriendOf(typeof(TeamComponent))]
	[FriendOf(typeof(TeamEntity))]
	public static class TeamComponentSystem
	{
		[EntitySystem]
		public class VGame_Battle_Model_TeamComponent_AwakeSystem : AwakeSystem<TeamComponent>
		{
			protected override void Awake(TeamComponent self)
			{
				TeamComponentSystem.Awake((TeamComponent)(self));
			}
		}

		[EntitySystem]
		public class VGame_Battle_Model_TeamComponent_DestroySystem : DestroySystem<TeamComponent>
		{
			protected override void Destroy(TeamComponent self)
			{
				TeamComponentSystem.Destroy((TeamComponent)(self));
			}
		}

		[EntitySystem]
		private static void Awake(this TeamComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_000b;
			}
			goto IL_0136;
			IL_0136:
			num = 3;
			goto IL_000b;
			IL_000b:
			TeamComponent teamComponent4 = default;
			List<TeamEntity> list2 = default;
			Dictionary<int, TeamEntity> dictionary2 = default;
			TeamComponent teamComponent6 = default;
			TeamComponent teamComponent2 = default;
			skillKeyInputConf skillKeyInputConf3 = default;
			EventDispatcherComponent eventDispatcherComponent = default;
			while (true)
			{
				TeamComponent teamComponent5;
				Dictionary<int, TeamEntity> dictionary;
				TeamComponent teamComponent;
				skillKeyInputConf skillKeyInputConf2;
				TeamComponent teamComponent3;
				List<TeamEntity> list;
				switch (num)
				{
				case 7:
					return;
				case 4:
					teamComponent4.teamList = list2;
					teamComponent5 = self;
					dictionary = new Dictionary<int, TeamEntity>();
					if (TraceRt.On)
					{
						dictionary2 = dictionary;
						teamComponent6 = teamComponent5;
						num = 8;
						continue;
					}
					goto IL_0185;
				case 0:
				{
					teamComponent2.ManualChange = skillKeyInputConf3;
					EventDispatcherComponent eventDispatcherComponent2 = TeamComponentSystem.GetEventDispatcher((Entity)(self));
					if (eventDispatcherComponent2 == null)
					{
						eventDispatcherComponent = eventDispatcherComponent2;
						num = 7;
					}
					else
					{
						eventDispatcherComponent = eventDispatcherComponent2;
						num = 1;
					}
					continue;
				}
				case 9:
					teamComponent6.TeamDic = dictionary2;
					teamComponent = self;
					skillKeyInputConf2 = ((EventSystem)(Singleton<EventSystem>.Instance)).Invoke<GetSkillInputChangeArg, skillKeyInputConf>((new GetSkillInputChangeArg
					{
						ClientScene = ((Entity)(self)).ClientScene()
					}));
					if (TraceRt.On)
					{
						skillKeyInputConf3 = skillKeyInputConf2;
						teamComponent2 = teamComponent;
						num = 5;
						continue;
					}
					goto IL_01a3;
				case 8:
					teamComponent5 = teamComponent6;
					dictionary = dictionary2;
					TraceRt.WO((dictionary), (224201858));
					goto IL_0185;
				case 3:
					teamComponent3 = self;
					list = new List<TeamEntity>();
					if (TraceRt.On)
					{
						list2 = list;
						teamComponent4 = teamComponent3;
						num = 6;
						continue;
					}
					goto IL_0169;
				case 6:
					teamComponent3 = teamComponent4;
					list = list2;
					TraceRt.WO((list), (ExprUtility.Add((-831657308), (1025575463))));
					goto IL_0169;
				case 5:
					teamComponent = teamComponent2;
					skillKeyInputConf2 = skillKeyInputConf3;
					TraceRt.WS((2104940045 ^ 0x7B886157));
					goto IL_01a3;
				case 1:
					{
						((EventDispatcherComponent)(eventDispatcherComponent)).RegisterLogicEvent((Action<Evt_ActionPointUsed>)(new Action<Evt_ActionPointUsed>(self.OnActionPointUsed)), (((byte)(0))) != 0);
						return;
					}
					IL_0169:
					list2 = list;
					teamComponent4 = teamComponent3;
					num = 4;
					continue;
					IL_0185:
					dictionary2 = dictionary;
					teamComponent6 = teamComponent5;
					num = 9;
					continue;
					IL_01a3:
					skillKeyInputConf3 = skillKeyInputConf2;
					teamComponent2 = teamComponent;
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E0((246091868));
			goto IL_0136;
		}

		[EntitySystem]
		private static void Destroy(this TeamComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0020;
			IL_0020:
			num = 3;
			goto IL_0008;
			IL_0008:
			EventDispatcherComponent eventDispatcherComponent = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return;
				case 3:
				{
					((TeamComponent)(self)).PreviewChannel = (IBattleWorldOutput)(null);
					EventDispatcherComponent eventDispatcherComponent2 = TeamComponentSystem.GetEventDispatcher((Entity)(self));
					if (eventDispatcherComponent2 == null)
					{
						eventDispatcherComponent = eventDispatcherComponent2;
						num = 2;
					}
					else
					{
						eventDispatcherComponent = eventDispatcherComponent2;
						num = 1;
					}
					continue;
				}
				case 1:
					((EventDispatcherComponent)(eventDispatcherComponent)).UnRegisterLogicEvent((Action<Evt_ActionPointUsed>)(new Action<Evt_ActionPointUsed>(self.OnActionPointUsed)));
					return;
				}
				break;
			}
			TraceRt.E0((68231245));
			goto IL_0020;
		}

		private static EventDispatcherComponent GetEventDispatcher(Entity self)
		{
			int num = 5;
			Scene scene2 = default;
			object obj3 = default;
			object result = default;
			while (true)
			{
				object obj2;
				object obj;
				switch (num)
				{
				case 0:
					obj2 = null;
					goto IL_0077;
				case 3:
					obj2 = ((Entity)(scene2)).GetComponent<EventDispatcherComponent>();
					goto IL_0077;
				case 1:
					obj = obj3;
					if (obj == null)
					{
						result = obj;
						num = 2;
						break;
					}
					goto IL_008c;
				default:
				{
					Scene scene = ((Entity)(self)).ClientScene();
					if (scene == null)
					{
						scene2 = scene;
						num = 0;
					}
					else
					{
						scene2 = scene;
						num = 3;
					}
					break;
				}
				case 2:
					obj = ((Entity)(self)).RootDispatcher();
					goto IL_008c;
				case 4:
					{
						return (EventDispatcherComponent)result;
					}
					IL_0077:
					obj3 = obj2;
					num = 1;
					break;
					IL_008c:
					result = obj;
					num = 4;
					break;
				}
			}
		}

		private unsafe static void OnActionPointUsed(this TeamComponent self, Evt_ActionPointUsed evt)
		{
			int num;
			if (TraceRt.On)
			{
				num = 4;
				goto IL_0009;
			}
			goto IL_0044;
			IL_0044:
			num = 5;
			goto IL_0009;
			IL_0009:
			UnitComponent unitComponent = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					unitComponent = ((Entity)(((Entity)(self)).DomainScene())).GetComponent<UnitComponent>();
					if (unitComponent == null)
					{
						return;
					}
					num = 6;
					continue;
				case 2:
					num = ((num2 < self.teamList.Count) ? 0 : 1);
					continue;
				case 3:
					num2 = 0;
					goto IL_00eb;
				case 0:
					HpLockComponentSystem.OnActionPointUsed((Entity)(self.teamList[num2]), (evt.Amount));
					num2 = ExprUtility.Add((num2), (1));
					goto IL_00eb;
				case 5:
					if (!(evt.Amount) <= (FP.Zero))
					{
						num = 3;
						continue;
					}
					return;
				case 6:
					{
						DeterministicDictionary<int, Unit>.ValueEnumerator enumerator = ((DeterministicDictionary<int, Unit>)(((UnitComponent)(unitComponent)).AllUnits)).Values.GetEnumerator();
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
										if (((DeterministicDictionary<int, Unit>.ValueEnumerator*)((nint)(&enumerator)))->MoveNext())
										{
											num = 1;
											continue;
										}
										return;
									}
									break;
								}
								HpLockComponentSystem.OnActionPointUsed((Entity)(((DeterministicDictionary<int, Unit>.ValueEnumerator*)((nint)(&enumerator)))->Current), (evt.Amount));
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
					IL_00eb:
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E0((13951022));
			goto IL_0044;
		}

		public static void SetManualChange(this TeamComponent self, int value, int unitID, bool isEnemy)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0020;
			IL_0020:
			num = 1;
			goto IL_0008;
			IL_0008:
			TeamComponent teamComponent = default;
			skillKeyInputConf skillKeyInputConf2 = default;
			while (true)
			{
				TeamComponent teamComponent2;
				skillKeyInputConf skillKeyInputConf3;
				switch (num)
				{
				case 2:
					teamComponent2 = teamComponent;
					skillKeyInputConf3 = skillKeyInputConf2;
					TraceRt.WS((339739099));
					goto IL_0099;
				case 1:
					teamComponent2 = self;
					skillKeyInputConf3 = new skillKeyInputConf
					{
						value = value,
						unitID = unitID,
						bEnemy = isEnemy
					};
					if (TraceRt.On)
					{
						skillKeyInputConf2 = skillKeyInputConf3;
						teamComponent = teamComponent2;
						num = 2;
						continue;
					}
					goto IL_0099;
				case 3:
					{
						teamComponent.ManualChange = skillKeyInputConf2;
						return;
					}
					IL_0099:
					skillKeyInputConf2 = skillKeyInputConf3;
					teamComponent = teamComponent2;
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E3((105062294), (value), (unitID), (isEnemy ? 1 : 0));
			goto IL_0020;
		}

		public unsafe static void UpdateLastDistanceAndCenter(this TeamComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 6;
				goto IL_000c;
			}
			goto IL_00bc;
			IL_00bc:
			num = 5;
			goto IL_000c;
			IL_000c:
			TSVector tSVector2 = default;
			bool flag = default;
			int num2 = default;
			TSVector tSVector = default;
			Unit current = default;
			TSVector tSVector5 = default;
			int num3 = default;
			while (true)
			{
				TSVector tSVector3;
				switch (num)
				{
				case 5:
					tSVector3 = TSVector.zero;
					if (TraceRt.On)
					{
						tSVector2 = tSVector3;
						num = 2;
						continue;
					}
					goto IL_0130;
				case 0:
					flag = (byte)(1) != 0;
					if (((TeamEntity)(self.teamList[num2])).TeamMember.Count == 0)
					{
						return;
					}
					num = 1;
					continue;
				case 2:
					tSVector3 = __TraceHelpers.W_TSVector((tSVector2), (156988736));
					goto IL_0130;
				case 3:
					tSVector = TSVector.zero;
					num2 = 0;
					goto IL_0285;
				case 4:
					Unit.CurCenter = tSVector2;
					if (self.teamList.Count >= 2)
					{
						num = 3;
						continue;
					}
					return;
				case 1:
					{
						List<Unit>.Enumerator enumerator = ((TeamEntity)(self.teamList[num2])).TeamMember.GetEnumerator();
						try
						{
							while (true)
							{
								IL_0208:
								num = 0;
								while (true)
								{
									switch (num)
									{
									case 3:
										tSVector = (tSVector) + (((Unit)(current)).Position);
										goto IL_01a6;
									case 4:
										break;
									default:
										current = enumerator.Current;
										num = (flag ? 3 : 2);
										continue;
									case 0:
										if (!enumerator.MoveNext())
										{
											goto end_IL_0166;
										}
										num = 1;
										continue;
									case 2:
										{
											((Unit)(current)).lastDistance = ((-1));
											goto IL_01a6;
										}
										IL_01a6:
										num = 4;
										continue;
									}
									flag = (byte)(0) != 0;
									goto IL_0208;
									continue;
									end_IL_0166:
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
						goto IL_024d;
					}
					IL_0130:
					tSVector2 = tSVector3;
					num = 4;
					continue;
					IL_0285:
					num = 6;
					goto IL_024d;
					IL_024d:
					while (true)
					{
						TSVector tSVector4;
						switch (num)
						{
						case 3:
							Unit.CurCenter = tSVector5;
							return;
						case 2:
						{
							Unit unit = ((TeamEntity)(self.teamList[num3])).TeamMember[0];
							TSVector tSVector6 = (((Unit)(((TeamEntity)(self.teamList[num3])).TeamMember[0])).Position) - (tSVector);
							((Unit)(unit)).lastDistance = (((TSVector*)((nint)(&tSVector6)))->magnitude2D);
							num3 += ExprUtility.Xor((-2097817526), (-2097817525));
							goto IL_0391;
						}
						case 4:
							tSVector = (tSVector) / ((2));
							num3 = 0;
							goto IL_0391;
						case 5:
							tSVector4 = tSVector;
							if (TraceRt.On)
							{
								tSVector5 = tSVector4;
								num = 1;
								continue;
							}
							goto IL_03f5;
						case 7:
							goto IL_037a;
						case 6:
							goto IL_03a9;
						case 1:
							{
								tSVector4 = __TraceHelpers.W_TSVector((tSVector5), (269392722));
								goto IL_03f5;
							}
							IL_03f5:
							tSVector5 = tSVector4;
							num = 3;
							continue;
							IL_0391:
							num = 7;
							continue;
						}
						break;
						IL_03a9:
						if (num2 >= 2)
						{
							num = 4;
							continue;
						}
						goto IL_0051;
						IL_037a:
						num = ((num3 >= 2) ? 5 : 2);
					}
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0285;
					IL_0051:
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Xor((-596483902), (-1003123077))));
			goto IL_00bc;
		}

		public static void UpdateInput(this TeamComponent self, FP deltaTime)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0053;
			IL_0053:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
			{
				List<TeamEntity>.Enumerator enumerator = self.teamList.GetEnumerator();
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
								if (enumerator.MoveNext())
								{
									num = 0;
									continue;
								}
								return;
							}
							break;
						}
						((TeamEntity)(enumerator.Current)).UpdateInput();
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
			int num2 = 113052443;
			long serializedValue = deltaTime._serializedValue;
			TraceRt.E1((num2), ((int)ExprUtility.Xor((serializedValue), (ExprUtility.ShiftRight((serializedValue), (32))))));
			goto IL_0053;
		}

		public unsafe static TeamEntity GetLocalMyTeam(this TeamComponent self)
		{
			object obj = self?.teamList;
			int num = 0;
			BattleStateComponent battleStateComponent = default;
			int num3 = default;
			int num2 = default;
			List<TeamEntity> list = default;
			TeamEntity teamEntity = default;
			while (true)
			{
				switch (num)
				{
				case 3:
				{
					SID sID = ((BattleStateComponent)(battleStateComponent)).MyTeamSid;
					num3 = ((SID*)((nint)(&sID)))->RoleIndex;
					num2 = 0;
					goto IL_003e;
				}
				case 2:
				{
					TeamEntity teamEntity2 = TeamComponentSystem.FindLocalTeamByHuman((List<TeamEntity>)(list), (((byte)(1))) != 0);
					if (teamEntity2 == null)
					{
						num = 4;
						continue;
					}
					return teamEntity2;
				}
				case 1:
					if (num2 < list.Count)
					{
						num = 7;
						continue;
					}
					return null;
				case 8:
					if (!((Entity)(teamEntity)).IsDisposed)
					{
						num = 6;
						continue;
					}
					break;
				case 6:
					if (((TeamEntity)(teamEntity)).TeamId == num3)
					{
						return teamEntity;
					}
					break;
				default:
					list = (List<TeamEntity>)obj;
					if (list != null)
					{
						num = 2;
						continue;
					}
					return null;
				case 4:
					battleStateComponent = TeamComponentSystem.LocalBattleStateOf((TeamComponent)(self));
					if (battleStateComponent == null)
					{
						return null;
					}
					num = 3;
					continue;
				case 5:
					num2 += 1;
					goto IL_003e;
				case 7:
					{
						teamEntity = list[num2];
						if (teamEntity != null)
						{
							num = 8;
							continue;
						}
						break;
					}
					IL_003e:
					num = 1;
					continue;
				}
				num = 5;
			}
		}

		public unsafe static TeamEntity GetLocalOpponentTeam(this TeamComponent self)
		{
			object obj = self?.teamList;
			List<TeamEntity> list = default;
			TeamEntity teamEntity2 = default;
			int num2 = default;
			BattleStateComponent battleStateComponent = default;
			int num3 = default;
						goto __obf_state_26_default;
			__obf_state_26_default:
				list = (List<TeamEntity>)obj;
				if (list == null)
				{
					return null;
				}
				goto __obf_state_26_7;
			__obf_state_26_2:
				if (!((Entity)(teamEntity2)).IsDisposed)
				{
					goto __obf_state_26_5;
				}
				goto IL_0174;
			__obf_state_26_6:
				num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
				goto IL_006b;
			__obf_state_26_7:
				{
					TeamEntity teamEntity = TeamComponentSystem.FindLocalTeamByHuman((List<TeamEntity>)(list), (((byte)(0))) != 0);
					if (teamEntity != null)
					{
						return teamEntity;
					}
					goto __obf_state_26_3;
				}
			__obf_state_26_0:
				{
					SID sID = ((BattleStateComponent)(battleStateComponent)).MyTeamSid;
					num3 = ((SID*)((nint)(&sID)))->RoleIndex;
					num2 = 0;
					goto IL_006b;
				}
			__obf_state_26_8:
				teamEntity2 = list[num2];
				if (teamEntity2 != null)
				{
					goto __obf_state_26_2;
				}
				goto IL_0174;
			__obf_state_26_5:
				if (((TeamEntity)(teamEntity2)).TeamId != num3)
				{
					return teamEntity2;
				}
				goto IL_0174;
			__obf_state_26_4:
				if (num2 < list.Count)
				{
					goto __obf_state_26_8;
				}
				return null;
			__obf_state_26_3:
				{
					battleStateComponent = TeamComponentSystem.LocalBattleStateOf((TeamComponent)(self));
					if (battleStateComponent != null)
					{
						goto __obf_state_26_0;
					}
					return null;
				}
			IL_0174:
				goto __obf_state_26_6;
			IL_006b:
				goto __obf_state_26_4;


		}

		private static TeamEntity FindLocalTeamByHuman(List<TeamEntity> list, bool human)
		{
			TeamEntity teamEntity = default;
			int num3 = default;
			TeamEntity result = default;
			int num2 = default;
						goto __obf_state_27_default;
			__obf_state_27_1:
				if (!((Entity)(teamEntity)).IsDisposed)
				{
					goto __obf_state_27_6;
				}
				goto IL_0123;
			__obf_state_27_0:
				teamEntity = list[num3];
				if (teamEntity != null)
				{
					goto __obf_state_27_1;
				}
				goto IL_0123;
			__obf_state_27_default:
				result = null;
				num2 = ExprUtility.Multiply((-1691519837), (0));
				num3 = 0;
				goto IL_0062;
			__obf_state_27_4:
				if (num3 < list.Count)
				{
					goto __obf_state_27_0;
				}
				return result;
			__obf_state_27_6:
				if (((TeamEntity)(teamEntity)).IsHumanTeam() == human)
				{
					goto __obf_state_27_3;
				}
				goto IL_0123;
			__obf_state_27_2:
				num3 = ExprUtility.Add((num3), (ExprUtility.Xor((-2097817526), (-2097817525))));
				goto IL_0062;
			__obf_state_27_3:
				{
					result = teamEntity;
					if ((num2 += ExprUtility.Xor((-2097817526), (-2097817525))) > (1))
					{
						return null;
					}
					goto IL_0123;
				}
			IL_0062:
				goto __obf_state_27_4;
			IL_0123:
				goto __obf_state_27_2;


		}

		private static BattleStateComponent LocalBattleStateOf(TeamComponent self)
		{
			int num = 4;
			BattleStateComponent battleStateComponent = default;
			object obj2 = default;
			Scene scene = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 1:
					if (((Entity)(battleStateComponent)).IsDisposed)
					{
						goto IL_0052;
					}
					return battleStateComponent;
				case 3:
					battleStateComponent = (BattleStateComponent)obj2;
					if (battleStateComponent != null)
					{
						num = 1;
						continue;
					}
					goto IL_0052;
				case 2:
					obj = ((Entity)(scene)).GetComponent<BattleStateComponent>();
					goto IL_007e;
				case 0:
					{
						obj = null;
						goto IL_007e;
					}
					IL_0052:
					return null;
					IL_007e:
					obj2 = obj;
					num = 3;
					continue;
				}
				Scene scene2 = ((Entity)(self)).DomainScene();
				if (scene2 == null)
				{
					scene = scene2;
					num = 0;
				}
				else
				{
					scene = scene2;
					num = 2;
				}
			}
		}

		public static TeamEntity CreateNewTeam(this TeamComponent self, int teamID)
		{
			int num;
			if (TraceRt.On)
			{
				num = 5;
				goto IL_000b;
			}
			goto IL_006e;
			IL_006e:
			num = 6;
			goto IL_000b;
			IL_000b:
			TeamEntity teamEntity5 = default;
			TeamEntity teamEntity4 = default;
			List<TeamEntity> list2 = default;
			TeamEntity teamEntity2 = default;
			int num3 = default;
			Dictionary<int, TeamEntity> dictionary2 = default;
			while (true)
			{
				List<TeamEntity> list;
				TeamEntity teamEntity3;
				Dictionary<int, TeamEntity> dictionary;
				int num2;
				TeamEntity teamEntity;
				switch (num)
				{
				case 8:
					Log.Error((string)("Create TeamID == 0 Team"));
					goto IL_026a;
				case 6:
					((Entity)(self)).AssertLogicDomain((string)("TeamComponent.CreateNewTeam"));
					if (teamID == 0)
					{
						num = 8;
						continue;
					}
					goto IL_026a;
				case 4:
					teamEntity5 = ((Entity)(self)).AddChild<TeamEntity, int>((teamID), (((byte)(0))) != 0);
					((Entity)(teamEntity5)).AddComponent<EventDispatcherComponent>((((byte)(0))) != 0);
					((Entity)(teamEntity5)).AddComponent<NumericComponent>((((byte)(0))) != 0);
					((Entity)(teamEntity5)).AddComponent<TeamInputComponent>((((byte)(0))) != 0);
					((Entity)(teamEntity5)).AddComponent<BuffComponent>((((byte)(0))) != 0);
					((Entity)(teamEntity5)).AddComponent<BTComponent>((((byte)(0))) != 0);
					((Entity)(teamEntity5)).AddComponent<BlackboardComponent>((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					((Entity)(teamEntity5)).AddComponent<BuffViewComponent>((((byte)(0))) != 0);
					((NumericComponent)(((Entity)(teamEntity5)).GetComponent<NumericComponent>())).Set((ENumericId)(36), ((ExprUtility.Multiply((-1691519837), (0)))));
					((PassiveSlotComponent)(((Entity)(teamEntity5)).AddComponent<PassiveSlotComponent>((((byte)(0))) != 0))).AddOrGetSlot((EPSkillSlotType)(2));
					list = self.teamList;
					teamEntity3 = teamEntity5;
					if (TraceRt.On)
					{
						teamEntity4 = teamEntity3;
						list2 = list;
						num = 3;
						continue;
					}
					goto IL_0282;
				case 1:
					list2.Add(teamEntity4);
					dictionary = self.TeamDic;
					num2 = teamID;
					teamEntity = teamEntity5;
					if (TraceRt.On)
					{
						teamEntity2 = teamEntity;
						num3 = num2;
						dictionary2 = dictionary;
						num = 2;
						continue;
					}
					goto IL_02a0;
				case 9:
					dictionary2[num3] = teamEntity2;
					goto IL_01d7;
				case 7:
					if (!self.TeamDic.ContainsKey(teamID))
					{
						num = 4;
						continue;
					}
					goto IL_01d7;
				case 3:
					list = list2;
					teamEntity3 = teamEntity4;
					TraceRt.WS((28296561));
					goto IL_0282;
				case 2:
					dictionary = dictionary2;
					num2 = num3;
					teamEntity = teamEntity2;
					TraceRt.WS((468830474));
					goto IL_02a0;
				case 0:
					{
						return self.TeamDic[teamID];
					}
					IL_01d7:
					num = 0;
					continue;
					IL_026a:
					num = 7;
					continue;
					IL_02a0:
					teamEntity2 = teamEntity;
					num3 = num2;
					dictionary2 = dictionary;
					num = 9;
					continue;
					IL_0282:
					teamEntity4 = teamEntity3;
					list2 = list;
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E1((647686134 ^ 0x3B2CDC5B), (teamID));
			goto IL_006e;
		}

		public static void RegisterNewUnit(this TeamComponent self, Unit unit, int teamID, bool bBackUp = false)
		{
			int num;
			if (TraceRt.On)
			{
				num = 10;
				goto IL_000b;
			}
			goto IL_0065;
			IL_0065:
			num = 0;
			goto IL_000b;
			IL_000b:
			EventDispatcherComponent eventDispatcherComponent = default;
			TeamEntity teamEntity3 = default;
			TeamEntity teamEntity = default;
			List<TeamEntity> list = default;
			Dictionary<int, TeamEntity> dictionary2 = default;
			int num3 = default;
			TeamEntity teamEntity4 = default;
			while (true)
			{
				List<TeamEntity> list2;
				TeamEntity teamEntity5;
				Dictionary<int, TeamEntity> dictionary;
				int num2;
				TeamEntity teamEntity2;
				switch (num)
				{
				case 1:
					eventDispatcherComponent = ((Entity)(unit)).GetComponent<EventDispatcherComponent>();
					if (eventDispatcherComponent != null)
					{
						num = 11;
						continue;
					}
					goto IL_02d9;
				case 7:
					((TeamEntity)(self.TeamDic[teamID])).InitPos = (((Unit)(unit)).Position);
					((TeamEntity)(self.TeamDic[teamID])).InitRot = (((Unit)(unit)).Rotation);
					goto IL_0253;
				case 11:
					((EventDispatcherComponent)(eventDispatcherComponent)).FireEvent((new Evt_AddIntoTeam
					{
						team = self.TeamDic[teamID],
						TeamId = teamID,
						unit = unit,
						UnitId = ((Unit)(unit)).LogicId
					}));
					goto IL_02d9;
				case 8:
					if (((TeamEntity)(self.TeamDic[teamID])).TeamMember.Count == 0)
					{
						num = 7;
						continue;
					}
					goto IL_0253;
				case 6:
					teamEntity3 = ((Entity)(self)).AddChild<TeamEntity, int>((teamID), (((byte)(0))) != 0);
					((Entity)(teamEntity3)).AddComponent<EventDispatcherComponent>((((byte)(0))) != 0);
					((Entity)(teamEntity3)).AddComponent<TeamInputComponent>((((byte)(0))) != 0);
					((Entity)(teamEntity3)).AddComponent<BuffComponent>((((byte)(0))) != 0);
					((Entity)(teamEntity3)).AddComponent<BTComponent>((((byte)(0))) != 0);
					((Entity)(teamEntity3)).AddComponent<BlackboardComponent>((((byte)(0))) != 0);
					((PassiveSlotComponent)(((Entity)(teamEntity3)).AddComponent<PassiveSlotComponent>((((byte)(0))) != 0))).AddOrGetSlot((EPSkillSlotType)(2));
					list2 = self.teamList;
					teamEntity5 = teamEntity3;
					if (TraceRt.On)
					{
						teamEntity = teamEntity5;
						list = list2;
						num = 2;
						continue;
					}
					goto IL_02f3;
				case 0:
					((Entity)(self)).AssertLogicDomain((string)("TeamComponent.RegisterNewUnit"));
					if (!self.TeamDic.ContainsKey(teamID))
					{
						num = 6;
						continue;
					}
					goto IL_005d;
				case 5:
					dictionary = dictionary2;
					num2 = num3;
					teamEntity2 = teamEntity4;
					TraceRt.WS((125715754));
					goto IL_0313;
				case 3:
					dictionary2[num3] = teamEntity4;
					goto IL_005d;
				case 2:
					list2 = list;
					teamEntity5 = teamEntity;
					TraceRt.WS((189581338));
					goto IL_02f3;
				case 9:
					list.Add(teamEntity);
					dictionary = self.TeamDic;
					num2 = teamID;
					teamEntity2 = teamEntity3;
					if (TraceRt.On)
					{
						teamEntity4 = teamEntity2;
						num3 = num2;
						dictionary2 = dictionary;
						num = 5;
						continue;
					}
					goto IL_0313;
				case 4:
					{
						((TeamEntity)(self.TeamDic[teamID])).AddTeamMember((Unit)(unit), ((bBackUp ? ((byte)1) : ((byte)0))) != 0, (((byte)(1))) != 0, (((byte)(0))) != 0);
						return;
					}
					IL_0313:
					teamEntity4 = teamEntity2;
					num3 = num2;
					dictionary2 = dictionary;
					num = 3;
					continue;
					IL_0253:
					num = 1;
					continue;
					IL_005d:
					num = 8;
					continue;
					IL_02f3:
					teamEntity = teamEntity5;
					list = list2;
					num = 9;
					continue;
					IL_02d9:
					num = 4;
					continue;
				}
				break;
			}
			TraceRt.E2((ExprUtility.Xor((736283098), (810449195))), (teamID), (bBackUp ? 1 : 0));
			goto IL_0065;
		}

		public static TeamEntity GetOtherTeam(this TeamComponent self, int teamId)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0039;
			IL_0039:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
			{
				List<TeamEntity>.Enumerator enumerator = self.teamList.GetEnumerator();
				try
				{
					TeamEntity current = default;
					while (true)
					{
						IL_00ab:
						num = 1;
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
								goto end_IL_005e;
							case 2:
								return current;
							}
							current = enumerator.Current;
							if (((TeamEntity)(current)).TeamId != teamId)
							{
								num = 2;
								continue;
							}
							goto IL_00ab;
							continue;
							end_IL_005e:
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
			TraceRt.E1((147402179), (teamId));
			goto IL_0039;
		}

		[LogTrackIgnore]
		public static TeamEntity GetTeamByUnit(this TeamComponent self, Unit unit)
		{
			int num = ((Unit)(unit)).Group;
			return ((TeamComponent)(self)).GetTeamByTeamID((num));
		}

		[LogTrackIgnore]
		public static TeamEntity GetTeamByTeamID(this TeamComponent self, int teamID)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (self.TeamDic.ContainsKey(teamID))
					{
						break;
					}
					return null;
				case 0:
					return self.TeamDic[teamID];
				}
				num = 0;
			}
		}

		public static TeamEntity GetManualInputTeam(this TeamComponent self)
		{
			return self.ManualInputTeam;
		}

		public static List<TeamEntity> GetAllTeam(this TeamComponent self)
		{
			return self.teamList;
		}

		public static void GetAllTeam(this TeamComponent self, List<TeamEntity> ret)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_000b;
			}
			goto IL_006c;
			IL_006c:
			num = 4;
			goto IL_000b;
			IL_000b:
			List<TeamEntity> list = default;
			List<TeamEntity> list2 = default;
			List<TeamEntity> list3 = default;
			while (true)
			{
				List<TeamEntity> list4;
				List<TeamEntity> list5;
				List<TeamEntity> list6;
				switch (num)
				{
				case 3:
					list4 = list;
					list5 = list2;
					TraceRt.WS((0x1DF04F94 ^ 472687759));
					goto IL_00c9;
				case 0:
					list6 = list3;
					TraceRt.WS((104920707));
					goto IL_00b0;
				case 4:
					list6 = ret;
					if (TraceRt.On)
					{
						list3 = list6;
						num = 0;
						continue;
					}
					goto IL_00b0;
				case 5:
					list3.Clear();
					list4 = ret;
					list5 = self.teamList;
					if (TraceRt.On)
					{
						list2 = list5;
						list = list4;
						num = 3;
						continue;
					}
					goto IL_00c9;
				case 2:
					{
						list.AddRange(list2);
						return;
					}
					IL_00c9:
					list2 = list5;
					list = list4;
					num = 2;
					continue;
					IL_00b0:
					list3 = list6;
					num = 5;
					continue;
				}
				break;
			}
			TraceRt.E0((83629682));
			goto IL_006c;
		}

		public unsafe static void SetManualInput(this TeamComponent self, bool value)
		{
			int num;
			if (TraceRt.On)
			{
				num = 7;
				goto IL_0008;
			}
			goto IL_035a;
			IL_035a:
			num = 17;
			goto IL_0008;
			IL_0008:
			EventSystem eventSystem10 = default;
			Scene scene10 = default;
			ref Evt_SwitchManualInput reference6 = default;
			TeamEntity teamEntity6 = default;
			EventSystem eventSystem7 = default;
			Scene scene7 = default;
			ref Evt_SwitchManualInput reference5 = default;
			TeamEntity teamEntity4 = default;
			TeamComponent teamComponent6 = default;
			int num4 = default;
			TeamComponent teamComponent2 = default;
			object obj2 = default;
			BattleScriptComponent battleScriptComponent = default;
			TeamEntity teamEntity = default;
			TeamComponent teamComponent3 = default;
			Evt_SwitchManualInput evt_SwitchManualInput = default;
			EventSystem eventSystem5 = default;
			Scene scene5 = default;
			ref Evt_SwitchManualInput reference3 = default;
			int teamId2 = default;
			EventSystem eventSystem = default;
			Scene scene = default;
			ref Evt_SwitchManualInput reference = default;
			int teamId = default;
			while (true)
			{
				EventSystem eventSystem2;
				Scene scene2;
				ref Evt_SwitchManualInput reference2;
				int num2;
				EventSystem eventSystem6;
				Scene scene6;
				ref Evt_SwitchManualInput reference4;
				int num5;
				TeamComponent teamComponent5;
				int num3;
				TeamComponent teamComponent;
				object obj;
				TeamComponent teamComponent4;
				TeamEntity teamEntity2;
				switch (num)
				{
				case 5:
					eventSystem2 = eventSystem10;
					scene2 = scene10;
					reference2 = ref reference6;
					num2 = ((TeamEntity)(teamEntity6)).TeamId;
					goto IL_0427;
				case 18:
					eventSystem2 = eventSystem10;
					scene2 = scene10;
					reference2 = ref reference6;
					num2 = 0;
					goto IL_0427;
				case 14:
					eventSystem6 = eventSystem7;
					scene6 = scene7;
					reference4 = ref reference5;
					num5 = ((TeamEntity)(teamEntity4)).TeamId;
					goto IL_03ee;
				case 4:
					teamComponent5 = teamComponent6;
					num3 = TraceRt.WI((num4), (ExprUtility.Add((880885522), (-419022505))));
					goto IL_03ba;
				case 10:
					teamComponent = teamComponent2;
					obj = obj2;
					TraceRt.WO((obj), (ExprUtility.Multiply((-1036244709), (-1848926136))));
					goto IL_0467;
				case 16:
					eventSystem6 = eventSystem7;
					scene6 = scene7;
					reference4 = ref reference5;
					num5 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_03ee;
				case 6:
					if (!((BattleScriptComponent)(battleScriptComponent)).IsInBattle())
					{
						goto IL_0191;
					}
					return;
				case 2:
					teamComponent4 = self;
					teamEntity2 = self.teamList[0];
					if (TraceRt.On)
					{
						teamEntity = teamEntity2;
						teamComponent3 = teamComponent4;
						num = 13;
						continue;
					}
					goto IL_0449;
				case 9:
					teamComponent2.ManualInputTeam = (TeamEntity)obj2;
					return;
				case 3:
				{
					EventSystem eventSystem9 = Singleton<EventSystem>.Instance;
					Scene scene9 = ((Entity)(self)).DomainScene();
					evt_SwitchManualInput = default;
					TeamEntity teamEntity5 = self.teamList[1];
					if (teamEntity5 == null)
					{
						teamEntity6 = teamEntity5;
						reference6 = ref evt_SwitchManualInput;
						scene10 = scene9;
						eventSystem10 = eventSystem9;
						num = 18;
					}
					else
					{
						teamEntity6 = teamEntity5;
						reference6 = ref evt_SwitchManualInput;
						scene10 = scene9;
						eventSystem10 = eventSystem9;
						num = 5;
					}
					continue;
				}
				case 17:
					if (self._bManualInput != value)
					{
						num = 12;
						continue;
					}
					return;
				case 1:
				{
					teamComponent6._bManualInput = (byte)num4 != 0;
					EventSystem eventSystem8 = Singleton<EventSystem>.Instance;
					Scene scene8 = ((Entity)(self)).DomainScene();
					evt_SwitchManualInput = default;
					TeamEntity teamEntity3 = self.teamList[0];
					if (teamEntity3 == null)
					{
						teamEntity4 = teamEntity3;
						reference5 = ref evt_SwitchManualInput;
						scene7 = scene8;
						eventSystem7 = eventSystem8;
						num = 16;
					}
					else
					{
						teamEntity4 = teamEntity3;
						reference5 = ref evt_SwitchManualInput;
						scene7 = scene8;
						eventSystem7 = eventSystem8;
						num = 14;
					}
					continue;
				}
				case 19:
					teamComponent3.ManualInputTeam = teamEntity;
					return;
				case 15:
					if (self.ManualInputTeam == null)
					{
						num = 6;
						continue;
					}
					goto IL_0191;
				case 8:
				{
					EventSystem eventSystem4 = eventSystem5;
					Scene scene4 = scene5;
					reference3.TeamId = teamId2;
					evt_SwitchManualInput.Enabled = value;
					evt_SwitchManualInput.IsPlayer = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					((EventSystem)(eventSystem4)).PublishPresentation((Scene)(scene4), in *(Evt_SwitchManualInput*)((UIntPtr)(&evt_SwitchManualInput)));
					if (self.teamList.Count > (1))
					{
						num = 3;
						continue;
					}
					goto IL_02e8;
				}
				case 0:
					teamComponent5 = self;
					num3 = (value ? 1 : 0);
					if (TraceRt.On)
					{
						num4 = num3;
						teamComponent6 = teamComponent5;
						num = 4;
						continue;
					}
					goto IL_03ba;
				case 20:
				{
					EventSystem eventSystem3 = eventSystem;
					Scene scene3 = scene;
					reference.TeamId = teamId;
					evt_SwitchManualInput.Enabled = value;
					evt_SwitchManualInput.IsPlayer = (byte)(0) != 0;
					((EventSystem)(eventSystem3)).PublishPresentation((Scene)(scene3), in *(Evt_SwitchManualInput*)((UIntPtr)(&evt_SwitchManualInput)));
					goto IL_02e8;
				}
				case 13:
					teamComponent4 = teamComponent3;
					teamEntity2 = teamEntity;
					TraceRt.WO((teamEntity2), (98116556));
					goto IL_0449;
				case 12:
					battleScriptComponent = ((Entity)(((Entity)(self)).DomainScene())).GetComponent<BattleScriptComponent>();
					if (self.teamList.Count > 0)
					{
						if (value)
						{
							num = 15;
							continue;
						}
						goto IL_0191;
					}
					return;
				case 11:
					{
						teamComponent = self;
						obj = null;
						if (TraceRt.On)
						{
							obj2 = obj;
							teamComponent2 = teamComponent;
							num = 10;
							continue;
						}
						goto IL_0467;
					}
					IL_0427:
					teamId = num2;
					reference = ref reference2;
					scene = scene2;
					eventSystem = eventSystem2;
					num = 20;
					continue;
					IL_0449:
					teamEntity = teamEntity2;
					teamComponent3 = teamComponent4;
					num = 19;
					continue;
					IL_0191:
					num = 0;
					continue;
					IL_02e8:
					num = ((!value) ? 11 : 2);
					continue;
					IL_0467:
					obj2 = obj;
					teamComponent2 = teamComponent;
					num = 9;
					continue;
					IL_03ba:
					num4 = num3;
					teamComponent6 = teamComponent5;
					num = 1;
					continue;
					IL_03ee:
					teamId2 = num5;
					reference3 = ref reference4;
					scene5 = scene6;
					eventSystem5 = eventSystem6;
					num = 8;
					continue;
				}
				break;
			}
			TraceRt.E1((531931326), (value ? 1 : 0));
			goto IL_035a;
		}

		public static void SetupAllTeamForBattle(this TeamComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0009;
			}
			goto IL_003a;
			IL_003a:
			num = 0;
			goto IL_0009;
			IL_0009:
			switch (num)
			{
			case 0:
			{
				Scene scene = ((Entity)(self)).DomainScene();
				List<TeamEntity>.Enumerator enumerator = self.teamList.GetEnumerator();
				try
				{
					while (true)
					{
						switch (0)
						{
						}
						if (!enumerator.MoveNext())
						{
							return;
						}
						switch (0)
						{
						}
						List<Unit>.Enumerator enumerator2 = ((TeamEntity)(enumerator.Current)).TeamMember.GetEnumerator();
						try
						{
							while (true)
							{
								IL_00c3:
								num = 1;
								while (true)
								{
									switch (num)
									{
									case 1:
										if (!enumerator2.MoveNext())
										{
											goto end_IL_00b2;
										}
										num = 0;
										continue;
									}
									Unit current = enumerator2.Current;
									UnitFactory.SetupForBattle((Scene)(scene), (Unit)(current), (UnitInfo)(null));
									goto IL_00c3;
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
								((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
								break;
							}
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
			TraceRt.E0((ExprUtility.Xor((1932909874), (1743619259))));
			goto IL_003a;
		}

		public static void LogBattleReadinessAudit(this TeamComponent self, string tag)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0009;
			}
			goto IL_003a;
			IL_003a:
			num = 0;
			goto IL_0009;
			IL_0009:
			switch (num)
			{
			case 0:
			{
				int num2 = 0;
				int num3 = ExprUtility.Multiply((-1691519837), (0));
				int num4 = 0;
				int num5 = 0;
				int num6 = 0;
				int num7 = 0;
				List<TeamEntity>.Enumerator enumerator = self.teamList.GetEnumerator();
				try
				{
					Unit current2 = default;
					while (true)
					{
						switch (0)
						{
						default:
						{
							if (!enumerator.MoveNext())
							{
								break;
							}
							switch (0)
							{
							}
							TeamEntity current = enumerator.Current;
							num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
							List<Unit>.Enumerator enumerator2 = ((TeamEntity)(current)).TeamMember.GetEnumerator();
							try
							{
								while (true)
								{
									IL_01a7:
									num = 4;
									while (true)
									{
										switch (num)
										{
										case 1:
											num5 += ExprUtility.Xor((-2097817526), (-2097817525));
											goto IL_0376;
										default:
											current2 = enumerator2.Current;
											if (current2 != null)
											{
												num = 10;
												continue;
											}
											break;
										case 0:
											num3 += 1;
											if (((Unit)(current2)).Type != (EEntityType)(4))
											{
												num = 14;
												continue;
											}
											goto IL_034b;
										case 13:
											num5 += 1;
											goto IL_0304;
										case 15:
											if (((Entity)(current2)).GetComponent<HurtComponent>() == null)
											{
												num = 11;
												continue;
											}
											goto IL_0304;
										case 4:
											if (!enumerator2.MoveNext())
											{
												goto end_IL_0112;
											}
											num = 7;
											continue;
										case 12:
											num7 = ExprUtility.Add((num7), (1));
											break;
										case 3:
											if (((Unit)(current2)).Type != (EEntityType)(1))
											{
												num = 16;
												continue;
											}
											goto IL_0186;
										case 16:
											if (((Unit)(current2)).Type != (EEntityType)3)
											{
												num = 5;
												continue;
											}
											goto IL_0186;
										case 11:
											num6 = ExprUtility.Add((num6), (1));
											goto IL_0304;
										case 5:
											if (((Unit)(current2)).Type == (EEntityType)2)
											{
												num = 2;
												continue;
											}
											goto IL_0304;
										case 8:
											num4 = ExprUtility.Add((num4), (1));
											goto IL_034b;
										case 14:
											if (((Entity)(current2)).GetComponent<BuffViewComponent>() == null)
											{
												num = 8;
												continue;
											}
											goto IL_034b;
										case 10:
											if (!((Entity)(current2)).IsDisposed)
											{
												num = 0;
												continue;
											}
											break;
										case 9:
											if (((Entity)(current2)).GetComponent<AttackComponent>() == null)
											{
												num = 1;
												continue;
											}
											goto IL_0376;
										case 2:
											if (((Entity)(current2)).GetComponent<AttackComponent>() == null)
											{
												num = 13;
												continue;
											}
											goto IL_0304;
										case 6:
											{
												if (((Entity)(current2)).GetComponent<ColliderComponent>() == null)
												{
													num = 12;
													continue;
												}
												break;
											}
											IL_0376:
											num = 15;
											continue;
											IL_0304:
											num = 6;
											continue;
											IL_034b:
											num = 3;
											continue;
											IL_0186:
											num = 9;
											continue;
										}
										goto IL_01a7;
										continue;
										end_IL_0112:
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
									((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
									break;
								}
							}
							continue;
						}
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
				int num8 = default;
				while (true)
				{
					switch (num)
					{
					default:
						num8 = num4 + num5 + num6 + num7;
						if (num8 <= 0)
						{
							return;
						}
						break;
					case 1:
						Log.Warning((string)(ZString.Format((string)("[BattleFlow] readiness({0}): teams={1} units={2} missing(total={3}) BuffView={4} Attack={5} Hurt={6} Collider={7}"), (string)(tag), (num2), (num3), (num8), (num4), (num5), (num6), (num7))));
						return;
					}
					num = 1;
				}
			}
			}
			TraceRt.E0((134403540));
			goto IL_003a;
		}

		public static void ResetAgainstWinPriorities(this TeamComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0029;
			IL_0029:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
			{
				List<TeamEntity>.Enumerator enumerator = self.teamList.GetEnumerator();
				try
				{
					while (true)
					{
						switch (0)
						{
						}
						if (!enumerator.MoveNext())
						{
							return;
						}
						switch (0)
						{
						}
						List<Unit>.Enumerator enumerator2 = ((TeamEntity)(enumerator.Current)).TeamMember.GetEnumerator();
						try
						{
							while (true)
							{
								IL_00ba:
								num = 1;
								while (true)
								{
									switch (num)
									{
									case 1:
										if (enumerator2.MoveNext())
										{
											num = 0;
											continue;
										}
										goto end_IL_0095;
									}
									((Unit)(enumerator2.Current)).SetAgainstWinPriority((((byte)(0))) != 0);
									goto IL_00ba;
									continue;
									end_IL_0095:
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
								((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
								break;
							}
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
			TraceRt.E0((364426819));
			goto IL_0029;
		}

		public static void ReInitAllTeam(this TeamComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0021;
			IL_0021:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
			{
				((TeamComponent)(self)).ResetAgainstWinPriorities();
				List<TeamEntity>.Enumerator enumerator = self.teamList.GetEnumerator();
				try
				{
					TeamEntity current = default;
					while (true)
					{
						num = 0;
						while (true)
						{
							switch (num)
							{
							case 0:
							{
								if (!enumerator.MoveNext())
								{
									return;
								}
								switch (0)
								{
								}
								current = enumerator.Current;
								((TeamEntity)(current)).SetInitState((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
								((TeamEntity)(current)).ResetTeam();
								List<Unit>.Enumerator enumerator2 = ((TeamEntity)(current)).TeamMember.GetEnumerator();
								try
								{
									while (true)
									{
										IL_00ec:
										num = 0;
										while (true)
										{
											switch (num)
											{
											case 0:
												if (!enumerator2.MoveNext())
												{
													goto end_IL_00c6;
												}
												num = 1;
												continue;
											}
											Unit current2 = enumerator2.Current;
											((Unit)(current2)).SetEffectSuppressed((((byte)(0))) != 0);
											((SimpleMoveComponent)(((Entity)(current2)).GetComponent<SimpleMoveComponent>())).ReInit();
											((PhysicsComponent)(((Entity)(current2)).GetComponent<PhysicsComponent>())).ReInit();
											((AttackComponent)(((Entity)(current2)).GetComponent<AttackComponent>())).ReInit();
											((HurtComponent)(((Entity)(current2)).GetComponent<HurtComponent>())).Reinit();
											((SkillComponent)(((Entity)(current2)).GetComponent<SkillComponent>())).ReInit();
											((ColliderComponent)(((Entity)(current2)).GetComponent<ColliderComponent>())).ReInit();
											goto IL_00ec;
											continue;
											end_IL_00c6:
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
										((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
										break;
									}
								}
								num = 1;
								continue;
							}
							}
							break;
						}
						((TeamEntity)(current)).SetInitState((((byte)(0))) != 0);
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
			TraceRt.E0((193119080));
			goto IL_0021;
		}
	}
}
