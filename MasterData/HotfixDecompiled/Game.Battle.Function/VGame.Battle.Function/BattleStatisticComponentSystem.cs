namespace VGame.Battle.Function
{
	[FriendOf(typeof(BattleStatisticComponent))]
	public static class BattleStatisticComponentSystem
	{
		[EntitySystem]
		public class VGame_Battle_Model_BattleStatisticComponent_AwakeSystem : AwakeSystem<BattleStatisticComponent>
		{
			protected override void Awake(BattleStatisticComponent self)
			{
				BattleStatisticComponentSystem.Awake((BattleStatisticComponent)(self));
			}
		}

		[EntitySystem]
		public class VGame_Battle_Model_BattleStatisticComponent_DestroySystem : DestroySystem<BattleStatisticComponent>
		{
			protected override void Destroy(BattleStatisticComponent self)
			{
				BattleStatisticComponentSystem.Destroy((BattleStatisticComponent)(self));
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass8_0
		{
			public int vTypeID;

			internal bool <OnRealBattleStartEvent>b__0(BattleCharacterConf c)
			{
				return ((c != null) ? 0 : 1) switch
				{
					1 => (byte)ExprUtility.Multiply((-1691519837), (0)) != 0, 
					_ => ((BattleCharacterConf)(c)).ID == vTypeID, 
				};
			}
		}

		[EntitySystem]
		private static void Awake(this BattleStatisticComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_000b;
			}
			goto IL_004c;
			IL_004c:
			num = 4;
			goto IL_000b;
			IL_000b:
			int num3 = default;
			BattleStatisticComponent battleStatisticComponent4 = default;
			BattleScriptComponent battleScriptComponent = default;
			BattleStatisticComponent battleStatisticComponent = default;
			while (true)
			{
				BattleStatisticComponent battleStatisticComponent3;
				int num2;
				BattleStatisticComponent battleStatisticComponent2;
				BattleScriptComponent battleScriptComponent2;
				switch (num)
				{
				case 4:
					battleStatisticComponent3 = self;
					num2 = -1;
					if (TraceRt.On)
					{
						num3 = num2;
						battleStatisticComponent4 = battleStatisticComponent3;
						num = 3;
						continue;
					}
					goto IL_00e5;
				case 0:
					battleStatisticComponent4.battleStartFrame = num3;
					((BattleStatisticComponent)(self)).RegisterEvent();
					((BattleStatisticComponent)(self)).RegisterTransientEvents();
					battleStatisticComponent2 = self;
					battleScriptComponent2 = ((Entity)(((Entity)(self)).CurrentScene())).GetComponent<BattleScriptComponent>();
					if (TraceRt.On)
					{
						battleScriptComponent = battleScriptComponent2;
						battleStatisticComponent = battleStatisticComponent2;
						num = 5;
						continue;
					}
					goto IL_0100;
				case 3:
					battleStatisticComponent3 = battleStatisticComponent4;
					num2 = TraceRt.WI((num3), (1795875713 ^ 0x67A0E92F));
					goto IL_00e5;
				case 5:
					battleStatisticComponent2 = battleStatisticComponent;
					battleScriptComponent2 = battleScriptComponent;
					TraceRt.WO((battleScriptComponent2), (398019809));
					goto IL_0100;
				case 1:
					{
						battleStatisticComponent.bsComp = battleScriptComponent;
						return;
					}
					IL_00e5:
					num3 = num2;
					battleStatisticComponent4 = battleStatisticComponent3;
					num = 0;
					continue;
					IL_0100:
					battleScriptComponent = battleScriptComponent2;
					battleStatisticComponent = battleStatisticComponent2;
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((448890608));
			goto IL_004c;
		}

		[EntitySystem]
		private static void Destroy(this BattleStatisticComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_0029;
			IL_0029:
			num = 1;
			goto IL_0008;
			IL_0008:
			BattleStatisticComponent battleStatisticComponent = default;
			object obj = default;
			while (true)
			{
				BattleStatisticComponent battleStatisticComponent2;
				object obj2;
				switch (num)
				{
				case 0:
					battleStatisticComponent2 = battleStatisticComponent;
					obj2 = obj;
					TraceRt.WO((obj2), (525803660));
					goto IL_008d;
				case 1:
					((BattleStatisticComponent)(self)).UnRegisterTransientEvents();
					((BattleStatisticComponent)(self)).UnRegisterEvent();
					battleStatisticComponent2 = self;
					obj2 = null;
					if (TraceRt.On)
					{
						obj = obj2;
						battleStatisticComponent = battleStatisticComponent2;
						num = 0;
						continue;
					}
					goto IL_008d;
				case 3:
					{
						battleStatisticComponent.bsComp = (BattleScriptComponent)obj;
						return;
					}
					IL_008d:
					obj = obj2;
					battleStatisticComponent = battleStatisticComponent2;
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((420544359));
			goto IL_0029;
		}

		public static void RegisterEvent(this BattleStatisticComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0040;
			IL_0040:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				((EventDispatcherComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<EventDispatcherComponent>())).RegisterLogicEvent((Action<Evt_PointEvent>)(new Action<Evt_PointEvent>(self.OnBattlePoint)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
				((EventDispatcherComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<EventDispatcherComponent>())).RegisterLogicEvent((Action<Evt_AttackHitPost>)(new Action<Evt_AttackHitPost>(self.OnAttackHitPost)), (((byte)(0))) != 0);
				((EventDispatcherComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<EventDispatcherComponent>())).RegisterLogicEvent((Action<Evt_HealEvent>)(new Action<Evt_HealEvent>(self.OnHealEvent)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
				((EventDispatcherComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<EventDispatcherComponent>())).RegisterLogicEvent((Action<Evt_ReviveEvent>)(new Action<Evt_ReviveEvent>(self.OnReviveEvent)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
				((EventDispatcherComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<EventDispatcherComponent>())).RegisterLogicEvent((Action<Evt_AppendDamage>)(new Action<Evt_AppendDamage>(self.OnAppendDamage)), (((byte)(0))) != 0);
				((EventDispatcherComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<EventDispatcherComponent>())).RegisterLogicEvent((Action<Evt_RoundScoreEvent>)(new Action<Evt_RoundScoreEvent>(self.OnRoundScoreEvent)), (((byte)(0))) != 0);
				((EventDispatcherComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<EventDispatcherComponent>())).RegisterLogicEvent((Action<Evt_RealBattleStart>)(new Action<Evt_RealBattleStart>(self.OnRealBattleStartEvent)), (((byte)(0))) != 0);
				((EventDispatcherComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<EventDispatcherComponent>())).RegisterLogicEvent((Action<Evt_BeforeBattleFinish>)(new Action<Evt_BeforeBattleFinish>(self.OnBeforeBattleFinish)), (((byte)(0))) != 0);
				((EventDispatcherComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<EventDispatcherComponent>())).RegisterLogicEvent((Action<Evt_BreakDefense>)(new Action<Evt_BreakDefense>(self.OnBreakDefense)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
				((EventDispatcherComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<EventDispatcherComponent>())).RegisterLogicEvent((Action<Evt_CharacterOnStage>)(new Action<Evt_CharacterOnStage>(self.OnCharacterOnStage)), (((byte)(0))) != 0);
				((EventDispatcherComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<EventDispatcherComponent>())).RegisterLogicEvent((Action<Evt_OnChangeSkillInvoke>)(new Action<Evt_OnChangeSkillInvoke>(self.OnChangeSkillInvoke)), (((byte)(0))) != 0);
				((EventDispatcherComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<EventDispatcherComponent>())).RegisterLogicEvent((Action<Evt_OnPuppetLiveStateChange>)(new Action<Evt_OnPuppetLiveStateChange>(self.OnPuppetLiveStateChange)), (((byte)(0))) != 0);
				((EventDispatcherComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<EventDispatcherComponent>())).RegisterLogicEvent((Action<Evt_OnUsePSkill>)(new Action<Evt_OnUsePSkill>(self.OnUsePSkill)), (((byte)(0))) != 0);
				((EventDispatcherComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<EventDispatcherComponent>())).RegisterLogicEvent((Action<Evt_AgainstResult>)(new Action<Evt_AgainstResult>(self.GetAgainstResult)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
				((EventDispatcherComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<EventDispatcherComponent>())).RegisterLogicEvent((Action<Evt_ReportAchievementValue>)(new Action<Evt_ReportAchievementValue>(self.GetAchievementValue)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
				return;
			}
			TraceRt.E0((295816256));
			goto IL_0040;
		}

		public static void UnRegisterEvent(this BattleStatisticComponent self)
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
				((EventDispatcherComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<EventDispatcherComponent>())).UnRegisterLogicEvent((Action<Evt_PointEvent>)(new Action<Evt_PointEvent>(self.OnBattlePoint)));
				((EventDispatcherComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<EventDispatcherComponent>())).UnRegisterLogicEvent((Action<Evt_AttackHitPost>)(new Action<Evt_AttackHitPost>(self.OnAttackHitPost)));
				((EventDispatcherComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<EventDispatcherComponent>())).UnRegisterLogicEvent((Action<Evt_HealEvent>)(new Action<Evt_HealEvent>(self.OnHealEvent)));
				((EventDispatcherComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<EventDispatcherComponent>())).UnRegisterLogicEvent((Action<Evt_ReviveEvent>)(new Action<Evt_ReviveEvent>(self.OnReviveEvent)));
				((EventDispatcherComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<EventDispatcherComponent>())).UnRegisterLogicEvent((Action<Evt_AppendDamage>)(new Action<Evt_AppendDamage>(self.OnAppendDamage)));
				((EventDispatcherComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<EventDispatcherComponent>())).UnRegisterLogicEvent((Action<Evt_RoundScoreEvent>)(new Action<Evt_RoundScoreEvent>(self.OnRoundScoreEvent)));
				((EventDispatcherComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<EventDispatcherComponent>())).UnRegisterLogicEvent((Action<Evt_RealBattleStart>)(new Action<Evt_RealBattleStart>(self.OnRealBattleStartEvent)));
				((EventDispatcherComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<EventDispatcherComponent>())).UnRegisterLogicEvent((Action<Evt_BeforeBattleFinish>)(new Action<Evt_BeforeBattleFinish>(self.OnBeforeBattleFinish)));
				((EventDispatcherComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<EventDispatcherComponent>())).UnRegisterLogicEvent((Action<Evt_BreakDefense>)(new Action<Evt_BreakDefense>(self.OnBreakDefense)));
				((EventDispatcherComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<EventDispatcherComponent>())).UnRegisterLogicEvent((Action<Evt_CharacterOnStage>)(new Action<Evt_CharacterOnStage>(self.OnCharacterOnStage)));
				((EventDispatcherComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<EventDispatcherComponent>())).UnRegisterLogicEvent((Action<Evt_OnChangeSkillInvoke>)(new Action<Evt_OnChangeSkillInvoke>(self.OnChangeSkillInvoke)));
				((EventDispatcherComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<EventDispatcherComponent>())).UnRegisterLogicEvent((Action<Evt_OnPuppetLiveStateChange>)(new Action<Evt_OnPuppetLiveStateChange>(self.OnPuppetLiveStateChange)));
				((EventDispatcherComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<EventDispatcherComponent>())).UnRegisterLogicEvent((Action<Evt_OnUsePSkill>)(new Action<Evt_OnUsePSkill>(self.OnUsePSkill)));
				((EventDispatcherComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<EventDispatcherComponent>())).UnRegisterLogicEvent((Action<Evt_AgainstResult>)(new Action<Evt_AgainstResult>(self.GetAgainstResult)));
				((EventDispatcherComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<EventDispatcherComponent>())).UnRegisterLogicEvent((Action<Evt_ReportAchievementValue>)(new Action<Evt_ReportAchievementValue>(self.GetAchievementValue)));
				return;
			}
			TraceRt.E0((ExprUtility.Add((-692929760), (1196162759))));
			goto IL_0029;
		}

		public unsafe static void OnAppendDamage(this BattleStatisticComponent self, Evt_AppendDamage argv)
		{
			int num;
			if (TraceRt.On)
			{
				num = 4;
				goto IL_000c;
			}
			goto IL_026e;
			IL_026e:
			num = 2;
			goto IL_000c;
			IL_000c:
			CharacterTotalData characterTotalData3 = default;
			FP fP9 = default;
			Unit unit = default;
			FP fP14 = default;
			int num11 = default;
			Dictionary<int, FP> dictionary6 = default;
			TeamStatisticData teamStatisticData = default;
			FP fP3 = default;
			CharacterRoundData characterRoundData2 = default;
			FP fP11 = default;
			CharacterRoundData characterRoundData4 = default;
			FP fP16 = default;
			NumericComponent numericComponent2 = default;
			int num12 = default;
			int num9 = default;
			FP fP8 = default;
			FP fP18 = default;
			CharacterTotalData characterTotalData6 = default;
			int num6 = default;
			int num7 = default;
			List<int> list = default;
			Dictionary<int, FP>.KeyCollection keyCollection = default;
			List<int> list2 = default;
			FP fP2 = default;
			int num3 = default;
			Dictionary<int, FP> dictionary2 = default;
			FP fP5 = default;
			CharacterTotalData characterTotalData2 = default;
			FP fP7 = default;
			int num5 = default;
			Dictionary<int, FP> dictionary4 = default;
			while (true)
			{
				CharacterTotalData characterTotalData4;
				FP fP12;
				Dictionary<int, FP> dictionary5;
				int num10;
				FP fP13;
				TeamStatisticData teamStatisticData2;
				FP fP19;
				CharacterRoundData characterRoundData;
				FP fP10;
				CharacterTotalData characterTotalData5;
				FP fP17;
				CharacterRoundData characterRoundData3;
				FP fP15;
				switch (num)
				{
				case 12:
					characterTotalData4 = characterTotalData3;
					fP12 = __TraceHelpers.W_FP((fP9), (136301902));
					goto IL_04d4;
				case 11:
					dictionary5 = self.OneTurnDamage;
					num10 = ((Unit)(unit)).LogicId;
					fP13 = (ExprUtility.Multiply((-1691519837), (0)));
					if (TraceRt.On)
					{
						fP14 = fP13;
						num11 = num10;
						dictionary6 = dictionary5;
						num = 1;
						continue;
					}
					goto IL_0576;
				case 14:
					teamStatisticData2 = teamStatisticData;
					fP19 = __TraceHelpers.W_FP((fP3), (ExprUtility.Xor((-760413503), (-978965713))));
					goto IL_0554;
				case 1:
					dictionary5 = dictionary6;
					num10 = num11;
					fP13 = fP14;
					TraceRt.WS((165821595));
					goto IL_0576;
				case 7:
					if (((BattleScriptComponent)(self.bsComp)).GetCurTurn() != self.DamageTurn)
					{
						num = 17;
						continue;
					}
					goto IL_085b;
				case 8:
					characterRoundData = characterRoundData2;
					fP10 = __TraceHelpers.W_FP((fP11), (0x29A55902 ^ 1025284859));
					goto IL_04f4;
				case 16:
				{
					characterRoundData4.damage = fP16;
					Unit unit2 = ((Unit)(((Entity)(numericComponent2)).GetParent<Unit>())).RootUnit;
					int num13 = ((Unit)(unit2)).ConfigId;
					num12 = ((Unit)(unit2)).Group;
					BattleStatisticComponentSystem.InitDataVaild((BattleStatisticComponent)(self), (num9), (num12), (num13));
					characterTotalData5 = self.TeamDatas[num12].CharacterData[num13].TotalData;
					fP17 = (characterTotalData5.sufferre) + (fP8);
					if (TraceRt.On)
					{
						fP18 = fP17;
						characterTotalData6 = characterTotalData5;
						num = 15;
						continue;
					}
					goto IL_0534;
				}
				case 3:
					dictionary6[num11] = fP14;
					goto IL_0291;
				case 0:
					characterTotalData6.sufferre = fP18;
					teamStatisticData2 = self.TeamDatas[num12];
					fP19 = (teamStatisticData2.HpSufferre) + (argv.HpDamage);
					if (TraceRt.On)
					{
						fP3 = fP19;
						teamStatisticData = teamStatisticData2;
						num = 14;
						continue;
					}
					goto IL_0554;
				case 13:
					characterRoundData2.hpDamage = fP11;
					characterRoundData3 = self.TeamDatas[num6].CharacterData[num7].RoundData[num9];
					fP15 = (characterRoundData3.damage) + (argv.Damage);
					if (TraceRt.On)
					{
						fP16 = fP15;
						characterRoundData4 = characterRoundData3;
						num = 9;
						continue;
					}
					goto IL_0514;
				case 2:
					if (argv.IsExecute)
					{
						return;
					}
					num = 10;
					continue;
				case 15:
					characterTotalData5 = characterTotalData6;
					fP17 = __TraceHelpers.W_FP((fP18), (ExprUtility.Add((818158708), (-489649273))));
					goto IL_0534;
				case 9:
					characterRoundData3 = characterRoundData4;
					fP15 = __TraceHelpers.W_FP((fP16), (235155704));
					goto IL_0514;
				case 10:
				{
					NumericComponent numericComponent = ((Entity)(argv.Atker)).GetComponent<NumericComponent>();
					numericComponent2 = ((Entity)(argv.Defer)).GetComponent<NumericComponent>();
					fP8 = (argv.Damage) + (argv.HpDamage);
					((NumericComponent)(numericComponent)).ModifyPart((ENumericId)(134), (ENumericPart)(4), (fP8), (null));
					((NumericComponent)(numericComponent2)).ModifyPart((ENumericId)(ExprUtility.Add((1094467435), (-1094467299))), (ENumericPart)(4), (fP8), (null));
					unit = ((Unit)(((Entity)(numericComponent)).GetParent<Unit>())).RootUnit;
					num7 = ((Unit)(unit)).ConfigId;
					num6 = ((Unit)(unit)).Group;
					num9 = Math.Max(ExprUtility.Multiply((-1691519837), (0)), ((BattleScriptComponent)(self.bsComp)).CurRound - (1));
					BattleStatisticComponentSystem.InitDataVaild((BattleStatisticComponent)(self), (num9), (num6), (num7));
					characterTotalData4 = self.TeamDatas[num6].CharacterData[num7].TotalData;
					fP12 = (characterTotalData4.totalDamage) + (fP8);
					if (TraceRt.On)
					{
						fP9 = fP12;
						characterTotalData3 = characterTotalData4;
						num = 12;
						continue;
					}
					goto IL_04d4;
				}
				case 6:
					characterTotalData3.totalDamage = fP9;
					characterRoundData = self.TeamDatas[num6].CharacterData[num7].RoundData[num9];
					fP10 = (characterRoundData.hpDamage) + (argv.HpDamage);
					if (TraceRt.On)
					{
						fP11 = fP10;
						characterRoundData2 = characterRoundData;
						num = 8;
						continue;
					}
					goto IL_04f4;
				case 5:
					teamStatisticData.HpSufferre = fP3;
					if (!self.OneTurnDamage.ContainsKey(((Unit)(unit)).LogicId))
					{
						num = 11;
						continue;
					}
					goto IL_0291;
				case 17:
					{
						PooledObject<List<int>> pooledObject = ListPool<int>.Get(out *(List<int>*)((UIntPtr)(&list)));
						try
						{
							num = 0;
							while (true)
							{
								List<int> list3;
								Dictionary<int, FP>.KeyCollection keyCollection2;
								switch (num)
								{
								default:
									list3 = list;
									keyCollection2 = self.OneTurnDamage.Keys;
									if (TraceRt.On)
									{
										keyCollection = keyCollection2;
										list2 = list3;
										num = 2;
										continue;
									}
									goto IL_05f3;
								case 2:
									list3 = list2;
									keyCollection2 = keyCollection;
									TraceRt.WS((490260184));
									goto IL_05f3;
								case 1:
									{
										list2.AddRange(keyCollection);
										List<int>.Enumerator enumerator = list.GetEnumerator();
										try
										{
											while (true)
											{
												IL_0663:
												num = 2;
												while (true)
												{
													Dictionary<int, FP> dictionary;
													int num2;
													FP fP;
													switch (num)
													{
													case 0:
														goto IL_0637;
													default:
													{
														int current = enumerator.Current;
														dictionary = self.OneTurnDamage;
														num2 = current;
														fP = FP.Zero;
														if (TraceRt.On)
														{
															fP2 = fP;
															num3 = num2;
															dictionary2 = dictionary;
															num = 1;
															continue;
														}
														break;
													}
													case 1:
														dictionary = dictionary2;
														num2 = num3;
														fP = fP2;
														TraceRt.WS((434388835));
														break;
													case 2:
														if (enumerator.MoveNext())
														{
															num = 3;
															continue;
														}
														goto end_IL_061e;
													}
													fP2 = fP;
													num3 = num2;
													dictionary2 = dictionary;
													num = 0;
													continue;
													IL_0637:
													dictionary2[num3] = fP2;
													goto IL_0663;
													continue;
													end_IL_061e:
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
									IL_05f3:
									keyCollection = keyCollection2;
									list2 = list3;
									num = 1;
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
								((IDisposable)pooledObject/*cast due to constrained. prefix*/).Dispose();
								break;
							}
						}
						goto IL_085b;
					}
					IL_085b:
					num = 4;
					while (true)
					{
						CharacterTotalData characterTotalData;
						FP fP4;
						Dictionary<int, FP> dictionary3;
						int num4;
						FP fP6;
						switch (num)
						{
						case 1:
							characterTotalData = self.TeamDatas[num6].CharacterData[num7].TotalData;
							fP4 = self.OneTurnDamage[((Unit)(unit)).LogicId];
							if (TraceRt.On)
							{
								fP5 = fP4;
								characterTotalData2 = characterTotalData;
								num = 0;
								break;
							}
							goto IL_089b;
						default:
						{
							Dictionary<int, FP> oneTurnDamage = self.OneTurnDamage;
							int num8 = ((Unit)(unit)).LogicId;
							dictionary3 = oneTurnDamage;
							num4 = num8;
							fP6 = (oneTurnDamage[num8]) + (fP8);
							if (TraceRt.On)
							{
								fP7 = fP6;
								num5 = num4;
								dictionary4 = dictionary3;
								num = 2;
								break;
							}
							goto IL_0879;
						}
						case 3:
							dictionary4[num5] = fP7;
							if ((self.OneTurnDamage[((Unit)(unit)).LogicId]) > (self.TeamDatas[num6].CharacterData[num7].TotalData.maxTurnDamage))
							{
								num = 1;
								break;
							}
							return;
						case 2:
							dictionary3 = dictionary4;
							num4 = num5;
							fP6 = fP7;
							TraceRt.WS((90605327));
							goto IL_0879;
						case 5:
							characterTotalData2.maxTurnDamage = fP5;
							return;
						case 0:
							{
								characterTotalData = characterTotalData2;
								fP4 = __TraceHelpers.W_FP((fP5), (384133990));
								goto IL_089b;
							}
							IL_089b:
							fP5 = fP4;
							characterTotalData2 = characterTotalData;
							num = 5;
							break;
							IL_0879:
							fP7 = fP6;
							num5 = num4;
							dictionary4 = dictionary3;
							num = 3;
							break;
						}
					}
					IL_0554:
					fP3 = fP19;
					teamStatisticData = teamStatisticData2;
					num = 5;
					continue;
					IL_0514:
					fP16 = fP15;
					characterRoundData4 = characterRoundData3;
					num = 16;
					continue;
					IL_0291:
					num = 7;
					continue;
					IL_04d4:
					fP9 = fP12;
					characterTotalData3 = characterTotalData4;
					num = 6;
					continue;
					IL_0534:
					fP18 = fP17;
					characterTotalData6 = characterTotalData5;
					num = 0;
					continue;
					IL_04f4:
					fP11 = fP10;
					characterRoundData2 = characterRoundData;
					num = 13;
					continue;
					IL_0576:
					fP14 = fP13;
					num11 = num10;
					dictionary6 = dictionary5;
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Add((-1727567915), (2082753005))));
			goto IL_026e;
		}

		public static TeamStatisticData GetTeamStatisticData(this BattleStatisticComponent self, int teamID)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (self.TeamDatas.ContainsKey(teamID))
					{
						break;
					}
					return null;
				case 1:
					return self.TeamDatas[teamID];
				}
				num = 1;
			}
		}

		public static bool HasWonTactic(this BattleStatisticComponent self, TeamEntity team, int curRound, EAgainstTag tactic)
		{
			int num = 9;
			EAgainstTag type = default;
			int num2 = default;
			TeamStatisticData teamStatisticData = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (type == tactic)
					{
						num = 5;
						break;
					}
					goto IL_0178;
				case 3:
					num2 = 0;
					goto IL_0084;
				case 8:
					return (byte)(0) != 0;
				case 10:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_0084;
				case 5:
					if (teamStatisticData.RoundData[num2].bWinAgainst)
					{
						num = 1;
						break;
					}
					goto IL_0178;
				case 4:
					type = ((TeamEntity)(team)).GetTacticByRoundNum((num2 + (1))).type;
					if (type != EAgainstTag.Nan)
					{
						num = 0;
						break;
					}
					goto IL_0178;
				case 6:
					if (num2 < teamStatisticData.RoundData.Count)
					{
						num = 4;
						break;
					}
					goto IL_008f;
				case 2:
					if (num2 < curRound)
					{
						num = 6;
						break;
					}
					goto IL_008f;
				default:
					teamStatisticData = ((BattleStatisticComponent)(self)).GetTeamStatisticData((((TeamEntity)(team)).TeamId));
					num = ((teamStatisticData != null) ? 3 : 8);
					break;
				case 1:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 7:
					{
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
					IL_008f:
					num = 7;
					break;
					IL_0084:
					num = 2;
					break;
					IL_0178:
					num = 10;
					break;
				}
			}
		}

		public static CharacterStatisticData GetCharacterStatisticData(this BattleStatisticComponent self, int teamID, int characterID)
		{
			int num = 1;
			TeamStatisticData value = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return value.CharacterData[characterID];
				}
				if (self.TeamDatas.TryGetValue(teamID, out value))
				{
					num = 0;
					continue;
				}
				return null;
			}
		}

		public static void OnRealBattleStartEvent(this BattleStatisticComponent self, Evt_RealBattleStart argv)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0009;
			}
			goto IL_001a;
			IL_001a:
			num = 0;
			goto IL_0009;
			IL_0009:
			switch (num)
			{
			case 0:
			{
				BattleStatisticComponentSystem.ClearData((BattleStatisticComponent)(self));
				List<TeamEntity>.Enumerator enumerator = ((BattleScriptComponent)(self.bsComp)).BattleTeamList.GetEnumerator();
				try
				{
					Unit current2 = default;
					<>c__DisplayClass8_0 obj3 = default;
					int num3 = default;
					int num4 = default;
					object obj = default;
					PuppetOwnerComponent puppetOwnerComponent = default;
					CharacterRoundData characterRoundData = default;
					int num2 = default;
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
						TeamEntity current = enumerator.Current;
						BattleBuildConf battleBuildConf = ((TeamEntity)(current)).GetBattleConf();
						List<Unit>.Enumerator enumerator2 = ((TeamEntity)(current)).TeamMember.GetEnumerator();
						try
						{
							while (true)
							{
								IL_0240:
								num = 0;
								while (true)
								{
									object obj2;
									CharacterRoundData characterRoundData2;
									int num5;
									switch (num)
									{
									default:
										current2 = enumerator2.Current;
										obj3 = new <>c__DisplayClass8_0();
										obj3.vTypeID = ((Unit)(current2)).ConfigId;
										num3 = ((TeamEntity)(current)).TeamId;
										num4 = Math.Max(0, ((BattleScriptComponent)(self.bsComp)).CurRound - ExprUtility.Xor((-2097817526), (-2097817525)));
										BattleStatisticComponentSystem.InitDataVaild((BattleStatisticComponent)(self), (num4), (num3), (obj3.vTypeID));
										if (battleBuildConf == null)
										{
											obj2 = null;
											goto IL_025a;
										}
										num = 4;
										continue;
									case 1:
									{
										BattleCharacterConf battleCharacterConf = (BattleCharacterConf)obj;
										((BattleStatisticComponent)(self)).RecordCharacterSkillConfiguration((num3), (BattleCharacterConf)(battleCharacterConf));
										puppetOwnerComponent = ((Entity)(current2)).GetComponent<PuppetOwnerComponent>();
										if (puppetOwnerComponent != null)
										{
											num = 3;
											continue;
										}
										break;
									}
									case 5:
										characterRoundData2 = characterRoundData;
										num5 = TraceRt.WI((num2), (78127531));
										goto IL_0278;
									case 3:
										characterRoundData2 = self.TeamDatas[num3].CharacterData[obj3.vTypeID].RoundData[num4];
										num5 = characterRoundData2.createPuppet + ((PuppetOwnerComponent)(puppetOwnerComponent)).GetPuppetAliveCnt();
										if (TraceRt.On)
										{
											num2 = num5;
											characterRoundData = characterRoundData2;
											num = 5;
											continue;
										}
										goto IL_0278;
									case 4:
										obj2 = battleBuildConf.CharacterConfs.Find(obj3.<OnRealBattleStartEvent>b__0);
										goto IL_025a;
									case 6:
										characterRoundData.createPuppet = num2;
										break;
									case 0:
										{
											if (enumerator2.MoveNext())
											{
												num = 2;
												continue;
											}
											goto end_IL_00bd;
										}
										IL_025a:
										obj = obj2;
										num = 1;
										continue;
										IL_0278:
										num2 = num5;
										characterRoundData = characterRoundData2;
										num = 6;
										continue;
									}
									goto IL_0240;
									continue;
									end_IL_00bd:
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
			TraceRt.E0((233170542));
			goto IL_001a;
		}

		public static void RecordCharacterSkillConfiguration(this BattleStatisticComponent self, int teamId, BattleCharacterConf characterConf)
		{
			int num;
			if (TraceRt.On)
			{
				num = 5;
				goto IL_000c;
			}
			goto IL_0051;
			IL_0051:
			num = 3;
			goto IL_000c;
			IL_000c:
			CharacterStatisticData characterStatisticData3 = default;
			int num3 = default;
			CharacterStatisticData characterStatisticData = default;
			Dictionary<int, CharacterSkillStatisticData> dictionary = default;
			BattleElementConf current = default;
			while (true)
			{
				CharacterStatisticData characterStatisticData2;
				int num2;
				Dictionary<int, CharacterSkillStatisticData> dictionary2;
				switch (num)
				{
				case 3:
					if (self.SkillStatisticsFinished || characterConf == null)
					{
						return;
					}
					num = 2;
					continue;
				case 7:
					characterStatisticData3.StyleId = num3;
					goto IL_00a4;
				case 8:
					characterStatisticData2 = characterStatisticData3;
					num2 = TraceRt.WI((num3), (449528130));
					goto IL_01cb;
				case 2:
				{
					int num4 = Math.Max(ExprUtility.Multiply((-1691519837), (0)), ((BattleScriptComponent)(self.bsComp)).CurRound - (1));
					BattleStatisticComponentSystem.InitDataVaild((BattleStatisticComponent)(self), (num4), (teamId), (((BattleCharacterConf)(characterConf)).ID));
					characterStatisticData = self.TeamDatas[teamId].CharacterData[((BattleCharacterConf)(characterConf)).ID];
					if (characterStatisticData.StyleId != characterConf.Info.StyleID)
					{
						num = 6;
						continue;
					}
					goto IL_00a4;
				}
				case 6:
					dictionary2 = characterStatisticData.Skills;
					if (TraceRt.On)
					{
						dictionary = dictionary2;
						num = 1;
						continue;
					}
					goto IL_01ad;
				case 1:
					dictionary2 = dictionary;
					TraceRt.WS((64080786));
					goto IL_01ad;
				case 4:
					dictionary.Clear();
					characterStatisticData2 = characterStatisticData;
					num2 = characterConf.Info.StyleID;
					if (TraceRt.On)
					{
						num3 = num2;
						characterStatisticData3 = characterStatisticData2;
						num = 8;
						continue;
					}
					goto IL_01cb;
				case 0:
					{
						List<BattleElementConf>.Enumerator enumerator = characterConf.SkillList.GetEnumerator();
						try
						{
							while (true)
							{
								num = 1;
								while (true)
								{
									switch (num)
									{
									case 2:
										BattleStatisticComponentSystem.RecordOwnedCharacterSkill((CharacterStatisticData)(characterStatisticData), (((BattleCharacterConf)(characterConf)).ID), (current.skill));
										break;
									case 1:
										if (enumerator.MoveNext())
										{
											num = 0;
											continue;
										}
										return;
									default:
										current = enumerator.Current;
										if (current != null)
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
					IL_00a4:
					num = 0;
					continue;
					IL_01ad:
					dictionary = dictionary2;
					num = 4;
					continue;
					IL_01cb:
					num3 = num2;
					characterStatisticData3 = characterStatisticData2;
					num = 7;
					continue;
				}
				break;
			}
			TraceRt.E1((525487475), (teamId));
			goto IL_0051;
		}

		public static void OnRoundScoreEvent(this BattleStatisticComponent self, Evt_RoundScoreEvent argv)
		{
		}

		public static void OnBattlePoint(this BattleStatisticComponent self, Evt_PointEvent argv)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_000b;
			}
			goto IL_0087;
			IL_0087:
			num = 3;
			goto IL_000b;
			IL_000b:
			while (true)
			{
				switch (num)
				{
				case 2:
					BattleStatisticComponentSystem.OnTeamUsePause((BattleStatisticComponent)(self), (TeamEntity)(argv.Team));
					return;
				case 3:
					if (argv.EventID == BPDef.RoundPauseEvtID)
					{
						num = 0;
						continue;
					}
					return;
				case 0:
					if (((TbBattlePoint)(((Tables)(CfgManager.tables)).TbBattlePoint)).GetOrDefault((argv.EventID)) != null)
					{
						num = 2;
						continue;
					}
					return;
				}
				break;
			}
			TraceRt.E0((244470316));
			goto IL_0087;
		}

		private static void OnAttackHitPost(this BattleStatisticComponent self, Evt_AttackHitPost argv)
		{
			int num;
			if (TraceRt.On)
			{
				num = 6;
				goto IL_000c;
			}
			goto IL_02d5;
			IL_02d5:
			num = 15;
			goto IL_000c;
			IL_000c:
			Unit unit = default;
			EAttackResult attackResult = default;
			Unit unit2 = default;
			NumericComponent numericComponent2 = default;
			object obj2 = default;
			Unit unit3 = default;
			object obj4 = default;
			while (true)
			{
				object obj;
				object obj3;
				switch (num)
				{
				case 10:
					obj = ((Entity)(unit)).GetComponent<NumericComponent>();
					goto IL_030b;
				case 7:
					if ((uint)(attackResult - ExprUtility.Add((2018297415), (-2018297411))) > (uint)(1))
					{
						unit2 = null;
						goto IL_00af;
					}
					num = 5;
					continue;
				case 14:
					numericComponent2 = (NumericComponent)obj2;
					if (numericComponent2 == null)
					{
						return;
					}
					num = 8;
					continue;
				case 0:
					unit2 = argv.Defender;
					goto IL_00af;
				case 11:
				{
					BattleStatisticComponentSystem.OnBlock((BattleStatisticComponent)(self), (Unit)(unit));
					NumericComponent numericComponent5 = numericComponent2;
					ENumericId[] array4 = new ENumericId[ExprUtility.Xor((-2097817526), (-2097817525))];
					array4[0] = (ENumericId)141;
					BattleStatisticComponentSystem.AddNumeric((BattleStatisticComponent)(self), (NumericComponent)(numericComponent5), (array4));
					return;
				}
				case 3:
				{
					BattleStatisticComponentSystem.OnDodge((BattleStatisticComponent)(self), (Unit)(unit));
					NumericComponent numericComponent4 = numericComponent2;
					ENumericId[] array3 = new ENumericId[ExprUtility.Xor((-2097817526), (-2097817525))];
					array3[ExprUtility.Multiply((-1691519837), (0))] = (ENumericId)139;
					BattleStatisticComponentSystem.AddNumeric((BattleStatisticComponent)(self), (NumericComponent)(numericComponent4), (array3));
					return;
				}
				case 5:
				{
					Unit attacker = argv.Attacker;
					if (attacker == null)
					{
						unit3 = attacker;
						num = 12;
					}
					else
					{
						unit3 = attacker;
						num = 2;
					}
					continue;
				}
				case 2:
					obj3 = ((Unit)(unit3)).RootUnit;
					goto IL_02fd;
				case 9:
					unit2 = (Unit)obj4;
					goto IL_00af;
				case 15:
					attackResult = argv.AttackResult;
					num = (((uint)(attackResult - 2) > (uint)(1)) ? 7 : 0);
					continue;
				case 8:
					attackResult = argv.AttackResult;
					switch (attackResult - 2)
					{
					default:
						return;
					case EAttackResult.Block:
						num = 1;
						break;
					case EAttackResult.Dodge:
						num = 13;
						break;
					case EAttackResult.Hit:
						num = 11;
						break;
					case EAttackResult.None:
						num = 3;
						break;
					}
					continue;
				case 1:
				{
					BattleStatisticComponentSystem.OnCrush((BattleStatisticComponent)(self), (Unit)(unit));
					NumericComponent numericComponent3 = numericComponent2;
					ENumericId[] array2 = new ENumericId[ExprUtility.Xor((-2097817526), (-2097817525))];
					array2[ExprUtility.Multiply((-1691519837), (0))] = (ENumericId)(140);
					BattleStatisticComponentSystem.AddNumeric((BattleStatisticComponent)(self), (NumericComponent)(numericComponent3), (array2));
					return;
				}
				case 12:
					obj3 = null;
					goto IL_02fd;
				case 4:
					unit = unit2;
					if (unit == null)
					{
						obj = null;
						goto IL_030b;
					}
					num = 10;
					continue;
				case 13:
					{
						BattleStatisticComponentSystem.OnFocus((BattleStatisticComponent)(self), (Unit)(unit));
						NumericComponent numericComponent = numericComponent2;
						ENumericId[] array = new ENumericId[1];
						array[ExprUtility.Multiply((-1691519837), (0))] = (ENumericId)ExprUtility.Xor((399458781), (399458647));
						BattleStatisticComponentSystem.AddNumeric((BattleStatisticComponent)(self), (NumericComponent)(numericComponent), (array));
						return;
					}
					IL_030b:
					obj2 = obj;
					num = 14;
					continue;
					IL_02fd:
					obj4 = obj3;
					num = 9;
					continue;
					IL_00af:
					num = 4;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Add((-1000358653), (1469283165))));
			goto IL_02d5;
		}

		private static void InitDataVaild(this BattleStatisticComponent self, int curRound, int teamID, int vTypeID = -1)
		{
			int num;
			if (TraceRt.On)
			{
				num = 14;
				goto IL_000b;
			}
			goto IL_0152;
			IL_0152:
			num = 17;
			goto IL_000b;
			IL_000b:
			TeamStatisticData teamStatisticData = default;
			int num2 = default;
			Dictionary<int, TeamStatisticData> dictionary = default;
			List<TeamRoundData> list4 = default;
			TeamRoundData teamRoundData2 = default;
			List<CharacterRoundData> list2 = default;
			CharacterRoundData characterRoundData2 = default;
			Dictionary<int, CharacterStatisticData> dictionary3 = default;
			int num4 = default;
			CharacterStatisticData characterStatisticData = default;
			while (true)
			{
				Dictionary<int, TeamStatisticData> dictionary2;
				int num3;
				TeamStatisticData teamStatisticData2;
				List<TeamRoundData> list3;
				TeamRoundData teamRoundData;
				Dictionary<int, CharacterStatisticData> dictionary4;
				int num5;
				CharacterStatisticData characterStatisticData2;
				List<CharacterRoundData> list;
				CharacterRoundData characterRoundData;
				switch (num)
				{
				case 15:
					dictionary2 = self.TeamDatas;
					num3 = teamID;
					teamStatisticData2 = new TeamStatisticData();
					if (TraceRt.On)
					{
						teamStatisticData = teamStatisticData2;
						num2 = num3;
						dictionary = dictionary2;
						num = 9;
						continue;
					}
					goto IL_02f6;
				case 10:
					list4.Add(teamRoundData2);
					goto IL_0204;
				case 3:
					list2.Add(characterRoundData2);
					goto IL_007d;
				case 11:
					if (vTypeID >= 0)
					{
						num = 0;
						continue;
					}
					goto IL_007d;
				case 7:
					list3 = list4;
					teamRoundData = teamRoundData2;
					TraceRt.WS((ExprUtility.Multiply((798610355), (-168585133))));
					goto IL_0313;
				case 4:
					dictionary4 = dictionary3;
					num5 = num4;
					characterStatisticData2 = characterStatisticData;
					TraceRt.WS((329878099));
					goto IL_0333;
				case 6:
					if (vTypeID >= 0)
					{
						num = 8;
						continue;
					}
					return;
				case 12:
					list = list2;
					characterRoundData = characterRoundData2;
					TraceRt.WS((236914082));
					goto IL_0353;
				case 9:
					dictionary2 = dictionary;
					num3 = num2;
					teamStatisticData2 = teamStatisticData;
					TraceRt.WS((110827110));
					goto IL_02f6;
				case 16:
					dictionary4 = self.TeamDatas[teamID].CharacterData;
					num5 = vTypeID;
					characterStatisticData2 = new CharacterStatisticData();
					if (TraceRt.On)
					{
						characterStatisticData = characterStatisticData2;
						num4 = num5;
						dictionary3 = dictionary4;
						num = 4;
						continue;
					}
					goto IL_0333;
				case 18:
					num = ((self.TeamDatas[teamID].RoundData.Count > curRound) ? 11 : 1);
					continue;
				case 2:
					dictionary3[num4] = characterStatisticData;
					goto IL_007d;
				case 17:
					if (!self.TeamDatas.ContainsKey(teamID))
					{
						num = 15;
						continue;
					}
					goto IL_0204;
				case 1:
					list3 = self.TeamDatas[teamID].RoundData;
					teamRoundData = new TeamRoundData();
					if (TraceRt.On)
					{
						teamRoundData2 = teamRoundData;
						list4 = list3;
						num = 7;
						continue;
					}
					goto IL_0313;
				case 8:
					if (self.TeamDatas[teamID].CharacterData[vTypeID].RoundData.Count <= curRound)
					{
						num = 13;
						continue;
					}
					return;
				case 0:
					if (!self.TeamDatas[teamID].CharacterData.ContainsKey(vTypeID))
					{
						num = 16;
						continue;
					}
					goto IL_007d;
				case 5:
					dictionary[num2] = teamStatisticData;
					goto IL_0204;
				case 13:
					{
						list = self.TeamDatas[teamID].CharacterData[vTypeID].RoundData;
						characterRoundData = new CharacterRoundData();
						if (TraceRt.On)
						{
							characterRoundData2 = characterRoundData;
							list2 = list;
							num = 12;
							continue;
						}
						goto IL_0353;
					}
					IL_0313:
					teamRoundData2 = teamRoundData;
					list4 = list3;
					num = 10;
					continue;
					IL_02f6:
					teamStatisticData = teamStatisticData2;
					num2 = num3;
					dictionary = dictionary2;
					num = 5;
					continue;
					IL_007d:
					num = 6;
					continue;
					IL_0204:
					num = 18;
					continue;
					IL_0353:
					characterRoundData2 = characterRoundData;
					list2 = list;
					num = 3;
					continue;
					IL_0333:
					characterStatisticData = characterStatisticData2;
					num4 = num5;
					dictionary3 = dictionary4;
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E3((113911560), (curRound), (teamID), (vTypeID));
			goto IL_0152;
		}

		public static void OnBreakDefense(this BattleStatisticComponent self, Evt_BreakDefense argv)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0009;
			}
			goto IL_0057;
			IL_0057:
			num = 3;
			goto IL_0009;
			IL_0009:
			CharacterTotalData characterTotalData = default;
			int num2 = default;
			NumericComponent numericComponent2 = default;
			while (true)
			{
				CharacterTotalData characterTotalData2;
				int num6;
				switch (num)
				{
				case 0:
					characterTotalData2 = characterTotalData;
					num6 = TraceRt.WI((num2), (402280802));
					goto IL_0128;
				case 3:
				{
					Unit unit = ((Unit)(argv.atker)).RootUnit;
					numericComponent2 = ((Entity)(unit)).GetComponent<NumericComponent>();
					int num3 = ((Unit)(unit)).ConfigId;
					int num4 = ((Unit)(unit)).Group;
					int num5 = Math.Max(0, ((BattleScriptComponent)(self.bsComp)).CurRound - (1));
					BattleStatisticComponentSystem.InitDataVaild((BattleStatisticComponent)(self), (num5), (num4), (num3));
					characterTotalData2 = self.TeamDatas[num4].CharacterData[num3].TotalData;
					num6 = characterTotalData2.breakTime + (1);
					if (TraceRt.On)
					{
						num2 = num6;
						characterTotalData = characterTotalData2;
						num = 0;
						continue;
					}
					goto IL_0128;
				}
				case 1:
					{
						characterTotalData.breakTime = num2;
						NumericComponent numericComponent = numericComponent2;
						ENumericId[] array = new ENumericId[1];
						array[ExprUtility.Multiply((-1691519837), (0))] = (ENumericId)(137);
						BattleStatisticComponentSystem.AddNumeric((BattleStatisticComponent)(self), (NumericComponent)(numericComponent), (array));
						return;
					}
					IL_0128:
					num2 = num6;
					characterTotalData = characterTotalData2;
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((460272694));
			goto IL_0057;
		}

		private static void OnCharacterOnStage(this BattleStatisticComponent self, Evt_CharacterOnStage argv)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_000b;
			}
			goto IL_003c;
			IL_003c:
			num = 3;
			goto IL_000b;
			IL_000b:
			CharacterRoundData characterRoundData = default;
			int num2 = default;
			while (true)
			{
				CharacterRoundData characterRoundData2;
				int num6;
				switch (num)
				{
				case 0:
					characterRoundData2 = characterRoundData;
					num6 = TraceRt.WI((num2), (69523381));
					goto IL_0109;
				case 3:
				{
					Unit unit = argv.unit;
					int num3 = ((Unit)(unit)).ConfigId;
					int num4 = ((Unit)(unit)).Group;
					int num5 = Math.Max(0, ((BattleScriptComponent)(self.bsComp)).CurRound - (1));
					BattleStatisticComponentSystem.InitDataVaild((BattleStatisticComponent)(self), (num5), (num4), (num3));
					characterRoundData2 = self.TeamDatas[num4].CharacterData[num3].RoundData[num5];
					num6 = 1;
					if (TraceRt.On)
					{
						num2 = num6;
						characterRoundData = characterRoundData2;
						num = 0;
						continue;
					}
					goto IL_0109;
				}
				case 1:
					{
						characterRoundData.bOnStage = (byte)num2 != 0;
						return;
					}
					IL_0109:
					num2 = num6;
					characterRoundData = characterRoundData2;
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((477326340));
			goto IL_003c;
		}

		private static void OnChangeSkillInvoke(this BattleStatisticComponent self, Evt_OnChangeSkillInvoke argv)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_000b;
			}
			goto IL_01a7;
			IL_01a7:
			num = 6;
			goto IL_000b;
			IL_000b:
			CharacterRoundData characterRoundData = default;
			int num2 = default;
			CharacterRoundData characterRoundData3 = default;
			int num4 = default;
			int num6 = default;
			int num5 = default;
			int num7 = default;
			while (true)
			{
				CharacterRoundData characterRoundData4;
				int num8;
				CharacterRoundData characterRoundData2;
				int num3;
				switch (num)
				{
				case 1:
					characterRoundData4 = characterRoundData;
					num8 = TraceRt.WI((num2), (520024252));
					goto IL_01ea;
				case 0:
					characterRoundData3.changeTime = num4;
					return;
				case 4:
					characterRoundData4 = self.TeamDatas[num6].CharacterData[num5].RoundData[num7];
					num8 = ExprUtility.Add((characterRoundData4.supportTime), (1));
					if (TraceRt.On)
					{
						num2 = num8;
						characterRoundData = characterRoundData4;
						num = 1;
						continue;
					}
					goto IL_01ea;
				case 5:
					characterRoundData2 = self.TeamDatas[num6].CharacterData[num5].RoundData[num7];
					num3 = characterRoundData2.changeTime + (1);
					if (TraceRt.On)
					{
						num4 = num3;
						characterRoundData3 = characterRoundData2;
						num = 2;
						continue;
					}
					goto IL_01cc;
				case 6:
				{
					Unit unit = argv.unit;
					num5 = ((Unit)(unit)).ConfigId;
					num6 = ((Unit)(unit)).Group;
					num7 = Math.Max(ExprUtility.Multiply((-1691519837), (0)), ((BattleScriptComponent)(self.bsComp)).CurRound - (1));
					BattleStatisticComponentSystem.InitDataVaild((BattleStatisticComponent)(self), (num7), (num6), (num5));
					num = (argv.bSupport ? 5 : 4);
					continue;
				}
				case 2:
					characterRoundData2 = characterRoundData3;
					num3 = TraceRt.WI((num4), (49578593));
					goto IL_01cc;
				case 7:
					{
						characterRoundData.supportTime = num2;
						return;
					}
					IL_01ea:
					num2 = num8;
					characterRoundData = characterRoundData4;
					num = 7;
					continue;
					IL_01cc:
					num4 = num3;
					characterRoundData3 = characterRoundData2;
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E0((519689497));
			goto IL_01a7;
		}

		private static void OnPuppetLiveStateChange(this BattleStatisticComponent self, Evt_OnPuppetLiveStateChange argv)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_000b;
			}
			goto IL_0036;
			IL_0036:
			num = 6;
			goto IL_000b;
			IL_000b:
			int num6 = default;
			int num5 = default;
			int num7 = default;
			int num4 = default;
			CharacterRoundData characterRoundData3 = default;
			CharacterRoundData characterRoundData = default;
			int num2 = default;
			while (true)
			{
				CharacterRoundData characterRoundData2;
				int num3;
				CharacterRoundData characterRoundData4;
				int num8;
				switch (num)
				{
				case 6:
				{
					Unit owner = argv.owner;
					num6 = ((Unit)(owner)).ConfigId;
					num5 = ((Unit)(owner)).Group;
					num7 = Math.Max(0, ((BattleScriptComponent)(self.bsComp)).CurRound - (1));
					BattleStatisticComponentSystem.InitDataVaild((BattleStatisticComponent)(self), (num7), (num5), (num6));
					num = (argv.bAlive ? 4 : 3);
					continue;
				}
				case 4:
					characterRoundData2 = self.TeamDatas[num5].CharacterData[num6].RoundData[num7];
					num3 = characterRoundData2.createPuppet + (1);
					if (TraceRt.On)
					{
						num4 = num3;
						characterRoundData3 = characterRoundData2;
						num = 0;
						continue;
					}
					goto IL_01cc;
				case 7:
					characterRoundData4 = characterRoundData;
					num8 = TraceRt.WI((num2), (515462659));
					goto IL_01ea;
				case 1:
					characterRoundData3.createPuppet = num4;
					return;
				case 3:
					characterRoundData4 = self.TeamDatas[num5].CharacterData[num6].RoundData[num7];
					num8 = characterRoundData4.destroyPuppet + ExprUtility.Xor((-2097817526), (-2097817525));
					if (TraceRt.On)
					{
						num2 = num8;
						characterRoundData = characterRoundData4;
						num = 7;
						continue;
					}
					goto IL_01ea;
				case 0:
					characterRoundData2 = characterRoundData3;
					num3 = TraceRt.WI((num4), (ExprUtility.Add((-133985498), (491310167))));
					goto IL_01cc;
				case 5:
					{
						characterRoundData.destroyPuppet = num2;
						return;
					}
					IL_01cc:
					num4 = num3;
					characterRoundData3 = characterRoundData2;
					num = 1;
					continue;
					IL_01ea:
					num2 = num8;
					characterRoundData = characterRoundData4;
					num = 5;
					continue;
				}
				break;
			}
			TraceRt.E0((310994217));
			goto IL_0036;
		}

		private static void GetAgainstResult(this BattleStatisticComponent self, Evt_AgainstResult argv)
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
				int num2 = ((TeamEntity)(argv.winner)).TeamId;
				int num3 = Math.Max(0, ((BattleScriptComponent)(self.bsComp)).CurRound - ExprUtility.Xor((-2097817526), (-2097817525)));
				bool flag = (byte)(0) != 0;
				List<TeamEntity>.Enumerator enumerator = ((BattleScriptComponent)(self.bsComp)).BattleTeamList.GetEnumerator();
				try
				{
					while (true)
					{
						IL_0136:
						num = 2;
						while (true)
						{
							switch (num)
							{
							case 0:
								flag = (byte)(1) != 0;
								break;
							default:
							{
								TeamEntity current = enumerator.Current;
								BattleStatisticComponentSystem.InitDataVaild((BattleStatisticComponent)(self), (num3), (((TeamEntity)(current)).TeamId), (-1));
								if (self.TeamDatas[((TeamEntity)(current)).TeamId].RoundData[num3].bWinAgainst)
								{
									num = 0;
									continue;
								}
								break;
							}
							case 2:
								if (enumerator.MoveNext())
								{
									num = 1;
									continue;
								}
								goto end_IL_00c2;
							}
							goto IL_0136;
							continue;
							end_IL_00c2:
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
				if (flag)
				{
					return;
				}
				switch (0)
				{
				default:
					enumerator = ((BattleScriptComponent)(self.bsComp)).BattleTeamList.GetEnumerator();
					try
					{
						int num5 = default;
						TeamRoundData teamRoundData2 = default;
						while (true)
						{
							num = 3;
							while (true)
							{
								TeamRoundData teamRoundData;
								int num4;
								switch (num)
								{
								default:
								{
									TeamEntity current2 = enumerator.Current;
									BattleStatisticComponentSystem.InitDataVaild((BattleStatisticComponent)(self), (num3), (((TeamEntity)(current2)).TeamId), (-1));
									teamRoundData = self.TeamDatas[((TeamEntity)(current2)).TeamId].RoundData[num3];
									num4 = ((((TeamEntity)(current2)).TeamId == num2) ? 1 : 0);
									if (TraceRt.On)
									{
										num5 = num4;
										teamRoundData2 = teamRoundData;
										num = 1;
										continue;
									}
									break;
								}
								case 3:
									if (enumerator.MoveNext())
									{
										num = 2;
										continue;
									}
									return;
								case 1:
									teamRoundData = teamRoundData2;
									num4 = TraceRt.WI((num5), (ExprUtility.Add((1025666616), (-748940313))));
									break;
								case 0:
									goto end_IL_01da;
								}
								num5 = num4;
								teamRoundData2 = teamRoundData;
								num = 0;
								continue;
								end_IL_01da:
								break;
							}
							teamRoundData2.bWinAgainst = (byte)num5 != 0;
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
			TraceRt.E0((278972405));
			goto IL_003a;
		}

		private static void GetAchievementValue(this BattleStatisticComponent self, Evt_ReportAchievementValue argv)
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
			List<Vector2_Int> list = default;
			Vector2_Int vector2_Int = default;
			while (true)
			{
				List<Vector2_Int> list2;
				Vector2_Int vector2_Int2;
				switch (num)
				{
				case 1:
					list2 = list;
					vector2_Int2 = vector2_Int;
					TraceRt.WS((468651698));
					goto IL_0111;
				case 3:
				{
					Unit unit = argv.unit;
					int num2 = ((Unit)(unit)).ConfigId;
					int num3 = ((Unit)(unit)).Group;
					int num4 = Math.Max(0, ((BattleScriptComponent)(self.bsComp)).CurRound - (1));
					BattleStatisticComponentSystem.InitDataVaild((BattleStatisticComponent)(self), (num4), (num3), (num2));
					list2 = self.TeamDatas[num3].CharacterData[num2].TotalData.skillAchievementList;
					vector2_Int2 = new Vector2_Int(argv.key, argv.value);
					if (TraceRt.On)
					{
						vector2_Int = vector2_Int2;
						list = list2;
						num = 1;
						continue;
					}
					goto IL_0111;
				}
				case 2:
					{
						list.Add(vector2_Int);
						return;
					}
					IL_0111:
					vector2_Int = vector2_Int2;
					list = list2;
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E0((371469355));
			goto IL_0020;
		}

		private static bool RecordOwnedCharacterSkill(CharacterStatisticData statistics, int characterId, PassiveSkillInfo info)
		{
			int num;
			if (TraceRt.On)
			{
				num = 10;
				goto IL_0008;
			}
			goto IL_016a;
			IL_016a:
			num = 3;
			goto IL_0008;
			IL_0008:
			CNumericSkill cNumericSkill = default;
			CharacterPassiveSkill characterPassiveSkill = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					if (((CNumericSkill)(cNumericSkill)).VTypeID == characterId)
					{
						num = 9;
						continue;
					}
					goto IL_00b7;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 6:
					if (((CNumericSkill)(cNumericSkill)).PSkillLevel != info.level)
					{
						goto IL_00b7;
					}
					num = 1;
					continue;
				case 7:
					if (((CNumericSkill)(cNumericSkill)).PSkillID == info.skillID)
					{
						num = 6;
						continue;
					}
					goto IL_00b7;
				case 0:
					return (byte)(0) != 0;
				case 8:
					cNumericSkill = ((TBNumericSkill)(((Tables)(CfgManager.tables)).TBNumericSkill)).GetOrDefault((info.SourceID));
					if (cNumericSkill != null)
					{
						num = 5;
						continue;
					}
					goto IL_00b7;
				case 1:
					characterPassiveSkill = ((TBPassiveSkill)(((Tables)(CfgManager.tables)).TBPassiveSkill)).Get((info.skillID), (info.level)) as CharacterPassiveSkill;
					num = ((characterPassiveSkill == null) ? 4 : 11);
					continue;
				case 3:
					num = ((info.sourceType != (EPSkillSourceType)3) ? 0 : 8);
					continue;
				case 4:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 9:
					if (((CNumericSkill)(cNumericSkill)).StyleID == statistics.StyleId)
					{
						num = 7;
						continue;
					}
					goto IL_00b7;
				case 11:
					{
						((CharacterStatisticData)(statistics)).RecordOwnedSkill((info.skillID), (((CNumericSkill)(cNumericSkill)).Id), (((((CharacterPassiveSkill)(characterPassiveSkill)).SkillType == (ECharacterPassiveType)3) ? ((byte)1) : ((byte)0))) != 0);
						return (byte)(1) != 0;
					}
					IL_00b7:
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E1((ExprUtility.Add((137375416), (-126957849))), (characterId));
			goto IL_016a;
		}

		public static void RecordTurnSkillUse(this BattleStatisticComponent self, BattleTurnInfo turnInfo)
		{
			int num;
			if (TraceRt.On)
			{
				num = 22;
				goto IL_000c;
			}
			goto IL_045d;
			IL_045d:
			num = 15;
			goto IL_000c;
			IL_000c:
			int num11 = default;
			Unit unit = default;
			int num13 = default;
			CharacterStatisticData characterStatisticData = default;
			Unit performAtker = default;
			CharacterRoundData characterRoundData2 = default;
			int num15 = default;
			PassiveSkillInstance passiveSkillInstance = default;
			int num5 = default;
			int num6 = default;
			Dictionary<int, int> dictionary2 = default;
			Dictionary<int, int> dictionary4 = default;
			int num10 = default;
			int num9 = default;
			CNumericSkill cNumericSkill = default;
			PassiveSkillInstance overridePSkill = default;
			while (true)
			{
				Dictionary<int, int> dictionary;
				int num3;
				int num4;
				Dictionary<int, int> dictionary3;
				int num7;
				int num8;
				CharacterRoundData characterRoundData;
				int num14;
				switch (num)
				{
				case 7:
				{
					num11 = ((Unit)(unit)).ConfigId;
					int num12 = ((Unit)(unit)).Group;
					num13 = Math.Max(0, ExprUtility.Subtract((((BattleScriptComponent)(self.bsComp)).CurRound), (ExprUtility.Xor((-2097817526), (-2097817525)))));
					BattleStatisticComponentSystem.InitDataVaild((BattleStatisticComponent)(self), (num13), (num12), (num11));
					characterStatisticData = self.TeamDatas[num12].CharacterData[num11];
					if (characterStatisticData.SkillStatisticsFinished)
					{
						return;
					}
					num = 10;
					continue;
				}
				case 27:
					performAtker = turnInfo.PerformAtker;
					if (performAtker != null)
					{
						num = 12;
						continue;
					}
					return;
				case 24:
					characterRoundData2.styleSkillTime = num15;
					return;
				case 13:
				{
					Dictionary<int, int> skillUseTime = characterStatisticData.TotalData.skillUseTime;
					int num2 = ((PassiveSkillInstance)(passiveSkillInstance)).skillID;
					dictionary = skillUseTime;
					num3 = num2;
					num4 = skillUseTime[num2] + ExprUtility.Xor((-2097817526), (-2097817525));
					if (TraceRt.On)
					{
						num5 = num4;
						num6 = num3;
						dictionary2 = dictionary;
						num = 8;
						continue;
					}
					goto IL_05e3;
				}
				case 23:
					if (turnInfo.PerformInfo != null)
					{
						num = 3;
						continue;
					}
					goto IL_0305;
				case 6:
					dictionary4[num10] = num9;
					goto IL_03e9;
				case 29:
					unit = ((Unit)(performAtker)).RootUnit;
					if (unit != null)
					{
						num = 2;
						continue;
					}
					return;
				case 10:
					if (BattleStatisticComponentSystem.RecordOwnedCharacterSkill((CharacterStatisticData)(characterStatisticData), (num11), (((PassiveSkillInstance)(passiveSkillInstance)).skill)))
					{
						num = 0;
						continue;
					}
					goto IL_0569;
				case 9:
					dictionary3 = dictionary4;
					num7 = num10;
					num8 = num9;
					TraceRt.WS((205815387));
					goto IL_05bf;
				case 28:
					if (((Entity)(passiveSkillInstance)).IsDisposed)
					{
						return;
					}
					num = 17;
					continue;
				case 12:
					if (((Entity)(performAtker)).IsDisposed)
					{
						return;
					}
					num = 29;
					continue;
				case 5:
					if (((BattleTurnInfo)(turnInfo)).bPerform)
					{
						num = 23;
						continue;
					}
					return;
				case 1:
					if (((PassiveSkillInstance)(passiveSkillInstance)).skill.sourceType == (EPSkillSourceType)3)
					{
						num = 14;
						continue;
					}
					return;
				case 2:
					if (((Unit)(unit)).Type == (EEntityType)(4))
					{
						return;
					}
					num = 7;
					continue;
				case 0:
					if (!turnInfo.bSkipSkillUseCount)
					{
						num = 11;
						continue;
					}
					goto IL_0569;
				case 21:
					characterRoundData = characterRoundData2;
					num14 = TraceRt.WI((num15), (ExprUtility.Multiply((-1558565035), (994941039))));
					goto IL_0605;
				case 30:
					num = ((!characterStatisticData.TotalData.skillUseTime.ContainsKey(((PassiveSkillInstance)(passiveSkillInstance)).skillID)) ? 16 : 13);
					continue;
				case 8:
					dictionary = dictionary2;
					num3 = num6;
					num4 = num5;
					TraceRt.WS((217328455));
					goto IL_05e3;
				case 14:
					cNumericSkill = ((TBNumericSkill)(((Tables)(CfgManager.tables)).TBNumericSkill)).GetOrDefault((((PassiveSkillInstance)(passiveSkillInstance)).skill.SourceID));
					if (cNumericSkill != null)
					{
						num = 19;
						continue;
					}
					return;
				case 25:
					characterRoundData = characterStatisticData.RoundData[num13];
					num14 = characterRoundData.styleSkillTime + (1);
					if (TraceRt.On)
					{
						num15 = num14;
						characterRoundData2 = characterRoundData;
						num = 21;
						continue;
					}
					goto IL_0605;
				case 11:
					((CharacterStatisticData)(characterStatisticData)).RecordSkillUse((((PassiveSkillInstance)(passiveSkillInstance)).skillID));
					goto IL_0569;
				case 20:
					dictionary2[num6] = num5;
					goto IL_03e9;
				case 17:
					overridePSkill = turnInfo.OverridePSkill;
					if (overridePSkill != null)
					{
						num = 18;
						continue;
					}
					goto IL_0181;
				case 15:
					if (self.SkillStatisticsFinished || turnInfo == null)
					{
						return;
					}
					num = 5;
					continue;
				case 19:
					if (((CNumericSkill)(cNumericSkill)).BSuperSkill)
					{
						num = 25;
						continue;
					}
					return;
				case 3:
					if (((CPerform)(turnInfo.PerformInfo)).Type == (EPerformType)9)
					{
						return;
					}
					goto IL_0305;
				case 18:
					if (!((Entity)(overridePSkill)).IsDisposed)
					{
						passiveSkillInstance = overridePSkill;
					}
					goto IL_0181;
				case 16:
					dictionary3 = characterStatisticData.TotalData.skillUseTime;
					num7 = ((PassiveSkillInstance)(passiveSkillInstance)).skillID;
					num8 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (TraceRt.On)
					{
						num9 = num8;
						num10 = num7;
						dictionary4 = dictionary3;
						num = 9;
						continue;
					}
					goto IL_05bf;
				case 4:
					passiveSkillInstance = turnInfo.PSkill;
					if (passiveSkillInstance == null)
					{
						return;
					}
					num = 28;
					continue;
				case 26:
					{
						if (turnInfo.bSkipSkillUseCount)
						{
							return;
						}
						num = 30;
						continue;
					}
					IL_05bf:
					num9 = num8;
					num10 = num7;
					dictionary4 = dictionary3;
					num = 6;
					continue;
					IL_05e3:
					num5 = num4;
					num6 = num3;
					dictionary2 = dictionary;
					num = 20;
					continue;
					IL_0181:
					num = 27;
					continue;
					IL_0569:
					num = 26;
					continue;
					IL_0605:
					num15 = num14;
					characterRoundData2 = characterRoundData;
					num = 24;
					continue;
					IL_03e9:
					num = 1;
					continue;
					IL_0305:
					num = 4;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Xor((-420877414), (-453773525))));
			goto IL_045d;
		}

		private static void OnUsePSkill(this BattleStatisticComponent self, Evt_OnUsePSkill argv)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_000c;
			}
			goto IL_00e7;
			IL_00e7:
			num = 9;
			goto IL_000c;
			IL_000c:
			int num2 = default;
			int num3 = default;
			int num4 = default;
			int num6 = default;
			Dictionary<int, int> dictionary = default;
			Dictionary<int, int> dictionary4 = default;
			int num13 = default;
			int num12 = default;
			TeamEntity teamEntity = default;
			while (true)
			{
				Dictionary<int, int> dictionary2;
				int num7;
				int num5;
				Dictionary<int, int> dictionary3;
				int num10;
				int num11;
				switch (num)
				{
				case 8:
					dictionary2 = self.TeamDatas[num2].RoundData[num3].tacticTime;
					num7 = ((PassiveSkillInstance)(argv.pskill)).skillID;
					num5 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (TraceRt.On)
					{
						num4 = num5;
						num6 = num7;
						dictionary = dictionary2;
						num = 1;
						continue;
					}
					goto IL_02c0;
				case 5:
					dictionary4[num13] = num12;
					return;
				case 4:
					dictionary[num6] = num4;
					return;
				case 9:
					if (self.SkillStatisticsFinished)
					{
						return;
					}
					num = 6;
					continue;
				case 6:
					teamEntity = argv.owner as TeamEntity;
					if (teamEntity != null)
					{
						num = 2;
						continue;
					}
					return;
				case 1:
					dictionary2 = dictionary;
					num7 = num6;
					num5 = num4;
					TraceRt.WS((298422681));
					goto IL_02c0;
				case 3:
					dictionary3 = dictionary4;
					num10 = num13;
					num11 = num12;
					TraceRt.WS((ExprUtility.Multiply((1731248007), (-504900997))));
					goto IL_029c;
				case 10:
				{
					dictionary3 = self.TeamDatas[num2].RoundData[num3].tacticTime;
					int num8 = ((PassiveSkillInstance)(argv.pskill)).skillID;
					int num9 = dictionary3[num8];
					num10 = num8;
					num11 = num9 + (1);
					if (TraceRt.On)
					{
						num12 = num11;
						num13 = num10;
						dictionary4 = dictionary3;
						num = 3;
						continue;
					}
					goto IL_029c;
				}
				case 7:
					num = ((!self.TeamDatas[num2].RoundData[num3].tacticTime.ContainsKey(((PassiveSkillInstance)(argv.pskill)).skillID)) ? 8 : 10);
					continue;
				case 2:
					{
						num2 = ((TeamEntity)(teamEntity)).TeamId;
						num3 = Math.Max(0, ((BattleScriptComponent)(self.bsComp)).CurRound - (1));
						BattleStatisticComponentSystem.InitDataVaild((BattleStatisticComponent)(self), (num3), (num2), (-1));
						if (((PassiveSkillInstance)(argv.pskill)).skill.sourceType == (EPSkillSourceType)(10))
						{
							num = 7;
							continue;
						}
						return;
					}
					IL_02c0:
					num4 = num5;
					num6 = num7;
					dictionary = dictionary2;
					num = 4;
					continue;
					IL_029c:
					num12 = num11;
					num13 = num10;
					dictionary4 = dictionary3;
					num = 5;
					continue;
				}
				break;
			}
			TraceRt.E0((167561669));
			goto IL_00e7;
		}

		private static void OnHealEvent(this BattleStatisticComponent self, Evt_HealEvent argv)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0009;
			}
			goto IL_01e7;
			IL_01e7:
			num = 1;
			goto IL_0009;
			IL_0009:
			CharacterTotalData characterTotalData2 = default;
			FP fP5 = default;
			int num3 = default;
			int num2 = default;
			int num4 = default;
			FP fP3 = default;
			FP fP = default;
			CharacterRoundData characterRoundData = default;
			while (true)
			{
				CharacterTotalData characterTotalData;
				FP fP4;
				CharacterRoundData characterRoundData2;
				FP fP2;
				switch (num)
				{
				case 5:
					characterTotalData = characterTotalData2;
					fP4 = __TraceHelpers.W_FP((fP5), (143184829));
					goto IL_0203;
				case 0:
					characterTotalData2.heal = fP5;
					characterRoundData2 = self.TeamDatas[num3].CharacterData[num2].RoundData[num4];
					fP2 = (characterRoundData2.heal) + (fP3);
					if (TraceRt.On)
					{
						fP = fP2;
						characterRoundData = characterRoundData2;
						num = 4;
						continue;
					}
					goto IL_0223;
				case 1:
				{
					NumericComponent numericComponent = ((Entity)(argv.Unit)).GetComponent<NumericComponent>();
					fP3 = ((NumericComponent)(numericComponent)).GetFinalValue((ENumericId)(ExprUtility.Add((317419116), (-317419033))));
					((NumericComponent)(numericComponent)).SetPart((ENumericId)(ExprUtility.Add((-474565112), (474565255))), (ENumericPart)(4), (fP3));
					Unit unit = ((Unit)(((Entity)(numericComponent)).GetParent<Unit>())).RootUnit;
					num2 = ((Unit)(unit)).ConfigId;
					num3 = ((Unit)(unit)).Group;
					num4 = Math.Max(0, ((BattleScriptComponent)(self.bsComp)).CurRound - ExprUtility.Xor((-2097817526), (-2097817525)));
					BattleStatisticComponentSystem.InitDataVaild((BattleStatisticComponent)(self), (num4), (num3), (num2));
					characterTotalData = self.TeamDatas[num3].CharacterData[num2].TotalData;
					fP4 = (characterTotalData.heal) + (fP3);
					if (TraceRt.On)
					{
						fP5 = fP4;
						characterTotalData2 = characterTotalData;
						num = 5;
						continue;
					}
					goto IL_0203;
				}
				case 4:
					characterRoundData2 = characterRoundData;
					fP2 = __TraceHelpers.W_FP((fP), (ExprUtility.Multiply((1545438667), (916731832))));
					goto IL_0223;
				case 3:
					{
						characterRoundData.heal = fP;
						return;
					}
					IL_0203:
					fP5 = fP4;
					characterTotalData2 = characterTotalData;
					num = 0;
					continue;
					IL_0223:
					fP = fP2;
					characterRoundData = characterRoundData2;
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((401385264));
			goto IL_01e7;
		}

		private static void OnReviveEvent(this BattleStatisticComponent self, Evt_ReviveEvent argv)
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
			CharacterRoundData characterRoundData = default;
			int num2 = default;
			while (true)
			{
				CharacterRoundData characterRoundData2;
				int num6;
				switch (num)
				{
				case 1:
					characterRoundData2 = characterRoundData;
					num6 = TraceRt.WI((num2), (ExprUtility.Multiply((1598958175), (-1516256700))));
					goto IL_013d;
				case 3:
				{
					Unit unit = ((Unit)(((Entity)(((Entity)(argv.Unit)).GetComponent<NumericComponent>())).GetParent<Unit>())).RootUnit;
					int num3 = ((Unit)(unit)).ConfigId;
					int num4 = ((Unit)(unit)).Group;
					int num5 = Math.Max(0, ExprUtility.Subtract((((BattleScriptComponent)(self.bsComp)).CurRound), (1)));
					BattleStatisticComponentSystem.InitDataVaild((BattleStatisticComponent)(self), (num5), (num4), (num3));
					characterRoundData2 = self.TeamDatas[num4].CharacterData[num3].RoundData[num5];
					num6 = characterRoundData2.reviveTime + (1);
					if (TraceRt.On)
					{
						num2 = num6;
						characterRoundData = characterRoundData2;
						num = 1;
						continue;
					}
					goto IL_013d;
				}
				case 2:
					{
						characterRoundData.reviveTime = num2;
						return;
					}
					IL_013d:
					num2 = num6;
					characterRoundData = characterRoundData2;
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E0((197797076));
			goto IL_0020;
		}

		private static void OnBeforeBattleFinish(this BattleStatisticComponent self, Evt_BeforeBattleFinish argv)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0009;
			}
			goto IL_004c;
			IL_004c:
			num = 2;
			goto IL_0009;
			IL_0009:
			int num2 = default;
			BattleStatisticComponent battleStatisticComponent = default;
			TeamStatisticData teamStatisticData3 = default;
			FP fP2 = default;
			int num4 = default;
			TeamEntity current = default;
			FP fP6 = default;
			TeamStatisticData teamStatisticData6 = default;
			TeamStatisticData teamStatisticData = default;
			int num3 = default;
			FP fP4 = default;
			CharacterTotalData characterTotalData2 = default;
			BattleStatisticComponent battleStatisticComponent2 = default;
			int num8 = default;
			CharacterStatisticData characterStatisticData2 = default;
			int num10 = default;
			while (true)
			{
				BattleStatisticComponent battleStatisticComponent4;
				int num12;
				switch (num)
				{
				case 2:
					if (self.SkillStatisticsFinished)
					{
						return;
					}
					num = 3;
					continue;
				case 3:
					battleStatisticComponent4 = self;
					num12 = ((TeamEntity)(((BattleScriptComponent)(self.bsComp)).GetWinnerTeam())).TeamId;
					if (TraceRt.On)
					{
						num2 = num12;
						battleStatisticComponent = battleStatisticComponent4;
						num = 1;
						continue;
					}
					goto IL_00c5;
				case 1:
					battleStatisticComponent4 = battleStatisticComponent;
					num12 = TraceRt.WI((num2), (ExprUtility.Xor((-738238750), (-877369029))));
					goto IL_00c5;
				case 4:
					{
						battleStatisticComponent.winerTeamID = num2;
						List<TeamEntity>.Enumerator enumerator = ((BattleScriptComponent)(self.bsComp)).BattleTeamList.GetEnumerator();
						try
						{
							while (true)
							{
								IL_02f3:
								num = 4;
								while (true)
								{
									TeamStatisticData teamStatisticData5;
									FP fP5;
									TeamStatisticData teamStatisticData4;
									int num5;
									TeamStatisticData teamStatisticData2;
									FP fP;
									switch (num)
									{
									case 3:
										teamStatisticData3.ResetHp = fP2;
										teamStatisticData5 = self.TeamDatas[num4];
										fP5 = ((TeamEntity)(current)).GetTeamMaxHp();
										if (TraceRt.On)
										{
											fP6 = fP5;
											teamStatisticData6 = teamStatisticData5;
											num = 7;
											continue;
										}
										break;
									case 2:
										teamStatisticData4 = teamStatisticData;
										num5 = TraceRt.WI((num3), (31287898));
										goto IL_03c6;
									case 0:
										teamStatisticData2 = teamStatisticData3;
										fP = __TraceHelpers.W_FP((fP2), (88679545));
										goto IL_03e6;
									case 7:
										teamStatisticData5 = teamStatisticData6;
										fP5 = __TraceHelpers.W_FP((fP6), (194604167));
										break;
									case 5:
										goto IL_0353;
									default:
										teamStatisticData4 = self.TeamDatas[num4];
										num5 = ((num4 == self.winerTeamID) ? 1 : 0);
										if (TraceRt.On)
										{
											num3 = num5;
											teamStatisticData = teamStatisticData4;
											num = 2;
											continue;
										}
										goto IL_03c6;
									case 4:
									{
										if (!enumerator.MoveNext())
										{
											goto end_IL_0298;
										}
										switch (0)
										{
										}
										current = enumerator.Current;
										num4 = ((TeamEntity)(current)).TeamId;
										int num6 = Math.Max(0, ((BattleScriptComponent)(self.bsComp)).CurRound - (1));
										List<Unit>.Enumerator enumerator2 = ((TeamEntity)(current)).TeamMember.GetEnumerator();
										try
										{
											while (true)
											{
												IL_0235:
												num = 0;
												while (true)
												{
													CharacterTotalData characterTotalData;
													FP fP3;
													switch (num)
													{
													default:
													{
														Unit current2 = enumerator2.Current;
														int num7 = ((Unit)(current2)).ConfigId;
														BattleStatisticComponentSystem.InitDataVaild((BattleStatisticComponent)(self), (num6), (num4), (num7));
														NumericComponent numericComponent = ((Entity)(current2)).GetComponent<NumericComponent>();
														characterTotalData = self.TeamDatas[num4].CharacterData[num7].TotalData;
														fP3 = ((NumericComponent)(numericComponent)).GetFinalValue((ENumericId)(2));
														if (TraceRt.On)
														{
															fP4 = fP3;
															characterTotalData2 = characterTotalData;
															num = 2;
															continue;
														}
														break;
													}
													case 0:
														if (enumerator2.MoveNext())
														{
															num = 1;
															continue;
														}
														goto end_IL_0177;
													case 2:
														characterTotalData = characterTotalData2;
														fP3 = __TraceHelpers.W_FP((fP4), (455447831));
														break;
													case 3:
														goto IL_022a;
													}
													fP4 = fP3;
													characterTotalData2 = characterTotalData;
													num = 3;
													continue;
													IL_022a:
													characterTotalData2.resetGuild = fP4;
													goto IL_0235;
													continue;
													end_IL_0177:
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
										num = 6;
										continue;
									}
									case 1:
										{
											teamStatisticData.bWinner = (byte)num3 != 0;
											teamStatisticData2 = self.TeamDatas[num4];
											fP = ((TeamEntity)(current)).GetTeamHp();
											if (TraceRt.On)
											{
												fP2 = fP;
												teamStatisticData3 = teamStatisticData2;
												num = 0;
												continue;
											}
											goto IL_03e6;
										}
										IL_03c6:
										num3 = num5;
										teamStatisticData = teamStatisticData4;
										num = 1;
										continue;
										IL_03e6:
										fP2 = fP;
										teamStatisticData3 = teamStatisticData2;
										num = 3;
										continue;
									}
									fP6 = fP5;
									teamStatisticData6 = teamStatisticData5;
									num = 5;
									continue;
									IL_0353:
									teamStatisticData6.MaxHp = fP6;
									goto IL_02f3;
									continue;
									end_IL_0298:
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
							BattleStatisticComponent battleStatisticComponent3;
							int num11;
							switch (num)
							{
							case 0:
								battleStatisticComponent3 = battleStatisticComponent2;
								num11 = TraceRt.WI((num8), (379911087));
								goto IL_04a8;
							default:
								battleStatisticComponent3 = self;
								num11 = ExprUtility.Xor((-2097817526), (-2097817525));
								if (TraceRt.On)
								{
									num8 = num11;
									battleStatisticComponent2 = battleStatisticComponent3;
									num = 0;
									break;
								}
								goto IL_04a8;
							case 1:
								{
									battleStatisticComponent2.SkillStatisticsFinished = (byte)num8 != 0;
									Dictionary<int, TeamStatisticData>.ValueCollection.Enumerator enumerator3 = self.TeamDatas.Values.GetEnumerator();
									try
									{
										while (true)
										{
											switch (0)
											{
											default:
											{
												if (!enumerator3.MoveNext())
												{
													break;
												}
												switch (0)
												{
												}
												Dictionary<int, CharacterStatisticData>.ValueCollection.Enumerator enumerator4 = enumerator3.Current.CharacterData.Values.GetEnumerator();
												try
												{
													while (true)
													{
														IL_058e:
														num = 3;
														while (true)
														{
															CharacterStatisticData characterStatisticData;
															int num9;
															switch (num)
															{
															case 2:
																characterStatisticData = characterStatisticData2;
																num9 = TraceRt.WI((num10), (ExprUtility.Multiply((-1921916707), (-781940225))));
																break;
															case 3:
																if (!enumerator4.MoveNext())
																{
																	goto end_IL_0515;
																}
																num = 1;
																continue;
															default:
																characterStatisticData = enumerator4.Current;
																num9 = 1;
																if (TraceRt.On)
																{
																	num10 = num9;
																	characterStatisticData2 = characterStatisticData;
																	num = 2;
																	continue;
																}
																break;
															case 0:
																goto IL_057a;
															}
															num10 = num9;
															characterStatisticData2 = characterStatisticData;
															num = 0;
															continue;
															IL_057a:
															characterStatisticData2.SkillStatisticsFinished = (byte)num10 != 0;
															goto IL_058e;
															continue;
															end_IL_0515:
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
														((IDisposable)enumerator4/*cast due to constrained. prefix*/).Dispose();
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
											((IDisposable)enumerator3/*cast due to constrained. prefix*/).Dispose();
											break;
										}
									}
									switch (0)
									{
									}
									((BattleStatisticComponent)(self)).CaptureSettleSource();
									return;
								}
								IL_04a8:
								num8 = num11;
								battleStatisticComponent2 = battleStatisticComponent3;
								num = 1;
								break;
							}
						}
					}
					IL_00c5:
					num2 = num12;
					battleStatisticComponent = battleStatisticComponent4;
					num = 4;
					continue;
				}
				break;
			}
			TraceRt.E0((17773144));
			goto IL_004c;
		}

		public static void CaptureSettleSource(this BattleStatisticComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_000c;
			}
			goto IL_01c8;
			IL_01c8:
			num = 9;
			goto IL_000c;
			IL_000c:
			BattleSettleSource battleSettleSource31 = default;
			BattleSettleSource battleSettleSource30 = default;
			int num11 = default;
			int num9 = default;
			BattleSettleSource battleSettleSource20 = default;
			BattleSettleSource battleSettleSource18 = default;
			BattleSettleSource battleSettleSource23 = default;
			BattleSettleSource battleSettleSource25 = default;
			BattleSettleSource battleSettleSource14 = default;
			BattleSettleSource battleSettleSource16 = default;
			BattleSettleSource battleSettleSource8 = default;
			BattleSettleSource battleSettleSource10 = default;
			int num5 = default;
			BattleSettleSource battleSettleSource33 = default;
			BattleSettleSource battleSettleSource32 = default;
			object obj4 = default;
			object obj = default;
			BattleSettleSource battleSettleSource3 = default;
			BattleSettleSource battleSettleSource2 = default;
			BattleReport battleReport2 = default;
			BattleScriptComponent bsComp = default;
			BattleStateComponent battleStateComponent2 = default;
			BattleSettleSource battleSettleSource11 = default;
			BattleSettleSource battleSettleSource12 = default;
			int num6 = default;
			List<BattleSettleTeam> list2 = default;
			BattleSettleTeam battleSettleTeam2 = default;
			BattleStatisticComponent battleStatisticComponent3 = default;
			BattleSettleSource battleSettleSource6 = default;
			BattleStatisticComponent battleStatisticComponent = default;
			int num2 = default;
			while (true)
			{
				BattleSettleSource battleSettleSource28;
				BattleSettleSource battleSettleSource29;
				int num10;
				BattleSettleSource battleSettleSource17;
				BattleSettleSource battleSettleSource19;
				int num8;
				BattleSettleSource battleSettleSource22;
				BattleSettleSource battleSettleSource24;
				object obj2;
				BattleSettleSource battleSettleSource13;
				BattleSettleSource battleSettleSource15;
				int num7;
				BattleSettleSource battleSettleSource7;
				BattleSettleSource battleSettleSource9;
				int num4;
				BattleSettleSource battleSettleSource26;
				BattleSettleSource battleSettleSource27;
				object obj3;
				switch (num)
				{
				case 16:
					battleSettleSource28 = battleSettleSource31;
					battleSettleSource29 = battleSettleSource30;
					num10 = TraceRt.WI((num11), (276265833));
					goto IL_02ad;
				case 5:
					battleSettleSource17 = new BattleSettleSource();
					battleSettleSource19 = battleSettleSource17;
					num8 = self.winerTeamID;
					if (TraceRt.On)
					{
						num9 = num8;
						battleSettleSource20 = battleSettleSource19;
						battleSettleSource18 = battleSettleSource17;
						num = 1;
						continue;
					}
					goto IL_022f;
				case 10:
					battleSettleSource22 = battleSettleSource23;
					battleSettleSource24 = battleSettleSource25;
					obj2 = null;
					goto IL_02e3;
				case 4:
					battleSettleSource13 = battleSettleSource14;
					battleSettleSource15 = battleSettleSource16;
					num7 = 0;
					goto IL_0265;
				case 11:
					battleSettleSource7 = battleSettleSource8;
					battleSettleSource9 = battleSettleSource10;
					num4 = TraceRt.WI((num5), (9874786));
					goto IL_0289;
				case 12:
					battleSettleSource26 = battleSettleSource33;
					battleSettleSource27 = battleSettleSource32;
					obj3 = obj4;
					if (TraceRt.On)
					{
						obj = obj3;
						battleSettleSource3 = battleSettleSource27;
						battleSettleSource2 = battleSettleSource26;
						num = 8;
						continue;
					}
					goto IL_0307;
				case 6:
					battleSettleSource22 = battleSettleSource23;
					battleSettleSource24 = battleSettleSource25;
					obj2 = ((BattleReport)(battleReport2)).Clone();
					goto IL_02e3;
				case 9:
					bsComp = self.bsComp;
					if (bsComp == null)
					{
						return;
					}
					num = 5;
					continue;
				case 14:
				{
					BattleSettleSource battleSettleSource34 = battleSettleSource31;
					battleSettleSource30.BattleTimeMs = num11;
					BattleReport battleReport = ((BattleScriptComponent)(bsComp)).GetBattleReport();
					if (battleReport == null)
					{
						battleReport2 = battleReport;
						battleSettleSource25 = battleSettleSource34;
						battleSettleSource23 = battleSettleSource34;
						num = 10;
					}
					else
					{
						battleReport2 = battleReport;
						battleSettleSource25 = battleSettleSource34;
						battleSettleSource23 = battleSettleSource34;
						num = 6;
					}
					continue;
				}
				case 15:
					battleSettleSource28 = battleSettleSource8;
					battleSettleSource10.Fail = (byte)num5 != 0;
					battleSettleSource29 = battleSettleSource28;
					num10 = BattleStatisticComponentSystem.BattleElapsedMs((BattleStatisticComponent)(self));
					if (TraceRt.On)
					{
						num11 = num10;
						battleSettleSource30 = battleSettleSource29;
						battleSettleSource31 = battleSettleSource28;
						num = 16;
						continue;
					}
					goto IL_02ad;
				case 13:
					battleSettleSource13 = battleSettleSource14;
					battleSettleSource15 = battleSettleSource16;
					num7 = (((BattleStateComponent)(battleStateComponent2)).bFail ? 1 : 0);
					goto IL_0265;
				case 8:
					battleSettleSource26 = battleSettleSource2;
					battleSettleSource27 = battleSettleSource3;
					obj3 = obj;
					TraceRt.WO((obj3), (429860996));
					goto IL_0307;
				case 0:
				{
					BattleSettleSource battleSettleSource21 = battleSettleSource18;
					battleSettleSource20.WinnerTeamId = num9;
					BattleStateComponent battleStateComponent = ((BattleScriptComponent)(bsComp)).GetBattleStateComp();
					if (battleStateComponent == null)
					{
						battleStateComponent2 = battleStateComponent;
						battleSettleSource16 = battleSettleSource21;
						battleSettleSource14 = battleSettleSource21;
						num = 4;
					}
					else
					{
						battleStateComponent2 = battleStateComponent;
						battleSettleSource16 = battleSettleSource21;
						battleSettleSource14 = battleSettleSource21;
						num = 13;
					}
					continue;
				}
				case 1:
					battleSettleSource17 = battleSettleSource18;
					battleSettleSource19 = battleSettleSource20;
					num8 = TraceRt.WI((num9), (264285949));
					goto IL_022f;
				case 3:
					battleSettleSource7 = battleSettleSource11;
					battleSettleSource9 = battleSettleSource12;
					num4 = num6;
					if (TraceRt.On)
					{
						num5 = num4;
						battleSettleSource10 = battleSettleSource9;
						battleSettleSource8 = battleSettleSource7;
						num = 11;
						continue;
					}
					goto IL_0289;
				case 7:
					{
						BattleSettleSource battleSettleSource = battleSettleSource2;
						battleSettleSource3.Report = (BattleReport)obj;
						BattleSettleSource battleSettleSource4 = battleSettleSource;
						BattleCallContext.ContextScope contextScope = BattleCallContext.Push((EBattleCallContext)(((byte)(1))));
						try
						{
							switch (0)
							{
							default:
							{
								List<TeamEntity>.Enumerator enumerator = ((BattleScriptComponent)(bsComp)).BattleTeamList.GetEnumerator();
								try
								{
									while (true)
									{
										IL_038b:
										num = 2;
										while (true)
										{
											List<BattleSettleTeam> list;
											BattleSettleTeam battleSettleTeam;
											switch (num)
											{
											case 3:
												list = list2;
												battleSettleTeam = battleSettleTeam2;
												TraceRt.WS((307447019));
												break;
											default:
											{
												TeamEntity current = enumerator.Current;
												list = battleSettleSource4.Teams;
												battleSettleTeam = BattleStatisticComponentSystem.CaptureSettleTeam((BattleStatisticComponent)(self), (TeamEntity)(current));
												if (TraceRt.On)
												{
													battleSettleTeam2 = battleSettleTeam;
													list2 = list;
													num = 3;
													continue;
												}
												break;
											}
											case 0:
												goto IL_03df;
											case 2:
												if (enumerator.MoveNext())
												{
													num = 1;
													continue;
												}
												goto end_IL_0372;
											}
											battleSettleTeam2 = battleSettleTeam;
											list2 = list;
											num = 0;
											continue;
											IL_03df:
											list2.Add(battleSettleTeam2);
											goto IL_038b;
											continue;
											end_IL_0372:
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
							}
						}
						finally
						{
							switch (0)
							{
							default:
								((IDisposable)contextScope/*cast due to constrained. prefix*/).Dispose();
								break;
							}
						}
						num = 0;
						while (true)
						{
							BattleStatisticComponent battleStatisticComponent2;
							BattleSettleSource battleSettleSource5;
							BattleStatisticComponent battleStatisticComponent4;
							int num3;
							switch (num)
							{
							case 3:
								battleStatisticComponent2 = battleStatisticComponent3;
								battleSettleSource5 = battleSettleSource6;
								TraceRt.WO((battleSettleSource5), (331673436));
								goto IL_04fb;
							case 1:
								battleStatisticComponent4 = battleStatisticComponent;
								num3 = TraceRt.WI((num2), (164889466));
								goto IL_051b;
							case 4:
								battleStatisticComponent3.SettleSource = battleSettleSource6;
								battleStatisticComponent4 = self;
								num3 = -1;
								if (TraceRt.On)
								{
									num2 = num3;
									battleStatisticComponent = battleStatisticComponent4;
									num = 1;
									break;
								}
								goto IL_051b;
							default:
								battleStatisticComponent2 = self;
								battleSettleSource5 = battleSettleSource4;
								if (TraceRt.On)
								{
									battleSettleSource6 = battleSettleSource5;
									battleStatisticComponent3 = battleStatisticComponent2;
									num = 3;
									break;
								}
								goto IL_04fb;
							case 2:
								{
									battleStatisticComponent.battleStartFrame = num2;
									return;
								}
								IL_04fb:
								battleSettleSource6 = battleSettleSource5;
								battleStatisticComponent3 = battleStatisticComponent2;
								num = 4;
								break;
								IL_051b:
								num2 = num3;
								battleStatisticComponent = battleStatisticComponent4;
								num = 2;
								break;
							}
						}
					}
					IL_0289:
					num5 = num4;
					battleSettleSource10 = battleSettleSource9;
					battleSettleSource8 = battleSettleSource7;
					num = 15;
					continue;
					IL_0265:
					num6 = num7;
					battleSettleSource12 = battleSettleSource15;
					battleSettleSource11 = battleSettleSource13;
					num = 3;
					continue;
					IL_02e3:
					obj4 = obj2;
					battleSettleSource32 = battleSettleSource24;
					battleSettleSource33 = battleSettleSource22;
					num = 12;
					continue;
					IL_02ad:
					num11 = num10;
					battleSettleSource30 = battleSettleSource29;
					battleSettleSource31 = battleSettleSource28;
					num = 14;
					continue;
					IL_022f:
					num9 = num8;
					battleSettleSource20 = battleSettleSource19;
					battleSettleSource18 = battleSettleSource17;
					num = 0;
					continue;
					IL_0307:
					obj = obj3;
					battleSettleSource3 = battleSettleSource27;
					battleSettleSource2 = battleSettleSource26;
					num = 7;
					continue;
				}
				break;
			}
			TraceRt.E0((318063049));
			goto IL_01c8;
		}

		private static int LogicFrameIndex(this BattleStatisticComponent self)
		{
			int num = 2;
			BattlePlayerComponent battlePlayerComponent = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return 0;
				case 0:
					return ((BattlePlayerComponent)(battlePlayerComponent)).FrameIndex;
				}
				BattlePlayerComponent battlePlayerComponent2 = ((Entity)(((Entity)(self)).CurrentScene())).GetComponent<BattlePlayerComponent>();
				if (battlePlayerComponent2 == null)
				{
					battlePlayerComponent = battlePlayerComponent2;
					num = 1;
				}
				else
				{
					battlePlayerComponent = battlePlayerComponent2;
					num = 0;
				}
			}
		}

		private unsafe static int BattleElapsedMs(this BattleStatisticComponent self)
		{
			int num = 1;
			BattlePlayerComponent battlePlayerComponent = default;
			int num4 = default;
			object obj2 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 7:
					battlePlayerComponent = ((Entity)(((Entity)(self)).CurrentScene())).GetComponent<BattlePlayerComponent>();
					if (battlePlayerComponent == null)
					{
						obj = null;
						goto IL_0130;
					}
					num = 5;
					break;
				case 2:
					return 0;
				case 8:
					return 0;
				case 6:
					num4 = ExprUtility.Subtract((((BattlePlayerComponent)(battlePlayerComponent)).FrameIndex), (self.battleStartFrame));
					num = ((num4 <= 0) ? 2 : 4);
					break;
				case 0:
					return 0;
				case 3:
					num = ((obj2 == null) ? 0 : 6);
					break;
				default:
					num = ((self.battleStartFrame < 0) ? 8 : 7);
					break;
				case 5:
					obj = ((BattlePlayerComponent)(battlePlayerComponent)).Context;
					goto IL_0130;
				case 4:
					{
						long num2 = ((BattleLogicClock)(((BattleClock)(((BattleExecutionContext)(((BattlePlayerComponent)(battlePlayerComponent)).Context)).Clock)).Logic)).OriginalFixedDeltaRaw;
						long num3 = ExprUtility.Multiply((ExprUtility.Multiply((num4), (num2))), (1000));
						FP one = FP.One;
						return (int)(num3 / ((FP*)((nint)(&one)))->RawValue);
					}
					IL_0130:
					obj2 = obj;
					num = 3;
					break;
				}
			}
		}

		private static BattleSettleTeam CaptureSettleTeam(this BattleStatisticComponent self, TeamEntity team)
		{
			int num;
			if (TraceRt.On)
			{
				num = 37;
				goto IL_000c;
			}
			goto IL_03f5;
			IL_03f5:
			num = 14;
			goto IL_000c;
			IL_000c:
			int num14 = default;
			int count = default;
			List<BattleSettleMember> list17 = default;
			BattleSettleMember battleSettleMember32 = default;
			BattleSettleMember battleSettleMember31 = default;
			FP fP18 = default;
			NumericComponent numericComponent = default;
			FP fP11 = default;
			BattleSettleMember battleSettleMember18 = default;
			BattleSettleMember battleSettleMember16 = default;
			List<BattleSettleMember> list10 = default;
			BattleSettleTeam battleSettleTeam26 = default;
			BattleSettleTeam battleSettleTeam27 = default;
			object obj3 = default;
			BattleSettleTeam battleSettleTeam7 = default;
			BattleSettleTeam battleSettleTeam8 = default;
			int num2 = default;
			NumericComponent[] array5 = default;
			int num19 = default;
			object obj4 = default;
			List<BattleSettleMember> list12 = default;
			BattleSettleMember battleSettleMember22 = default;
			BattleSettleMember battleSettleMember21 = default;
			FP fP13 = default;
			List<BattleSettleMember> list25 = default;
			BattleSettleMember battleSettleMember46 = default;
			BattleSettleMember battleSettleMember48 = default;
			FP fP23 = default;
			FP fP21 = default;
			BattleSettleMember battleSettleMember44 = default;
			BattleSettleMember battleSettleMember43 = default;
			List<BattleSettleMember> list23 = default;
			int num9 = default;
			BattleSettleTeam battleSettleTeam24 = default;
			List<BattleSettleMember> list16 = default;
			BattleSettleMember battleSettleMember28 = default;
			BattleSettleMember battleSettleMember29 = default;
			FP fP16 = default;
			NumericComponent[] array3 = default;
			List<BattleSettleMember> list8 = default;
			BattleSettleMember battleSettleMember12 = default;
			BattleSettleMember battleSettleMember14 = default;
			FP fP9 = default;
			List<BattleSettleMember> list6 = default;
			BattleSettleMember battleSettleMember8 = default;
			BattleSettleMember battleSettleMember10 = default;
			FP fP5 = default;
			List<BattleSettleMember> list3 = default;
			BattleSettleMember battleSettleMember5 = default;
			BattleSettleMember battleSettleMember3 = default;
			FP fP2 = default;
			BattleSettleTeam battleSettleTeam31 = default;
			BattleSettleTeam battleSettleTeam30 = default;
			object obj5 = default;
			NumericComponent[] array2 = default;
			int num6 = default;
			Unit unit3 = default;
			List<BattleSettleMember> list14 = default;
			BattleSettleMember battleSettleMember26 = default;
			BattleSettleMember battleSettleMember25 = default;
			FP fP15 = default;
			List<BattleSettleMember> list20 = default;
			BattleSettleMember battleSettleMember38 = default;
			BattleSettleMember battleSettleMember37 = default;
			int num13 = default;
			BattleSettleMember battleSettleMember2 = default;
			List<BattleSettleMember> list2 = default;
			Unit unit = default;
			BattleSettleTeam battleSettleTeam5 = default;
			BattleSettleTeam battleSettleTeam4 = default;
			TeamStatisticData value = default;
			List<BattleSettleMember> list19 = default;
			BattleSettleMember battleSettleMember34 = default;
			BattleSettleMember battleSettleMember35 = default;
			int num11 = default;
			BattleSettleTeam battleSettleTeam13 = default;
			BattleSettleTeam battleSettleTeam15 = default;
			FP fP7 = default;
			FP fP = default;
			BattleSettleTeam battleSettleTeam3 = default;
			BattleSettleTeam battleSettleTeam2 = default;
			List<BattleSettleMember> list27 = default;
			BattleSettleMember battleSettleMember50 = default;
			BattleSettleMember battleSettleMember52 = default;
			int num16 = default;
			List<BattleSettleMember> list22 = default;
			BattleSettleMember battleSettleMember40 = default;
			BattleSettleMember battleSettleMember42 = default;
			FP fP20 = default;
			BattleSettleTeam battleSettleTeam21 = default;
			BattleSettleTeam battleSettleTeam20 = default;
			int num8 = default;
			BattleSettleTeam battleSettleTeam11 = default;
			BattleSettleTeam battleSettleTeam10 = default;
			int num4 = default;
			while (true)
			{
				List<BattleSettleMember> list15;
				BattleSettleMember battleSettleMember27;
				BattleSettleMember battleSettleMember30;
				FP fP17;
				List<BattleSettleMember> list9;
				BattleSettleMember battleSettleMember15;
				BattleSettleMember battleSettleMember17;
				FP fP10;
				BattleSettleTeam battleSettleTeam32;
				BattleSettleTeam battleSettleTeam33;
				object obj6;
				BattleSettleTeam battleSettleTeam22;
				BattleSettleTeam battleSettleTeam23;
				int num10;
				List<BattleSettleMember> list11;
				BattleSettleMember battleSettleMember19;
				BattleSettleMember battleSettleMember20;
				FP fP12;
				List<BattleSettleMember> list28;
				BattleSettleMember battleSettleMember53;
				BattleSettleMember battleSettleMember54;
				FP fP24;
				List<BattleSettleMember> list7;
				BattleSettleMember battleSettleMember11;
				BattleSettleMember battleSettleMember13;
				FP fP8;
				List<BattleSettleMember> list5;
				BattleSettleMember battleSettleMember7;
				BattleSettleMember battleSettleMember9;
				FP fP4;
				List<BattleSettleMember> list4;
				BattleSettleMember battleSettleMember6;
				BattleSettleMember battleSettleMember4;
				FP fP3;
				NumericComponent[] array;
				int num5;
				object obj;
				List<BattleSettleMember> list13;
				BattleSettleMember battleSettleMember23;
				BattleSettleMember battleSettleMember24;
				FP fP14;
				List<BattleSettleMember> list18;
				BattleSettleMember battleSettleMember33;
				BattleSettleMember battleSettleMember36;
				int num12;
				List<BattleSettleMember> list24;
				BattleSettleMember battleSettleMember45;
				BattleSettleMember battleSettleMember47;
				FP fP22;
				List<BattleSettleMember> list;
				BattleSettleMember battleSettleMember;
				List<BattleSettleMember> list30;
				BattleSettleMember battleSettleMember57;
				BattleSettleMember battleSettleMember58;
				FP fP26;
				BattleSettleTeam battleSettleTeam16;
				BattleSettleTeam battleSettleTeam17;
				object obj2;
				List<BattleSettleMember> list29;
				BattleSettleMember battleSettleMember55;
				BattleSettleMember battleSettleMember56;
				int num17;
				BattleSettleTeam battleSettleTeam28;
				BattleSettleTeam battleSettleTeam29;
				FP fP25;
				List<BattleSettleMember> list26;
				BattleSettleMember battleSettleMember49;
				BattleSettleMember battleSettleMember51;
				int num15;
				BattleSettleTeam battleSettleTeam12;
				BattleSettleTeam battleSettleTeam14;
				FP fP6;
				List<BattleSettleMember> list21;
				BattleSettleMember battleSettleMember39;
				BattleSettleMember battleSettleMember41;
				FP fP19;
				BattleSettleTeam battleSettleTeam18;
				BattleSettleTeam battleSettleTeam19;
				int num7;
				BattleSettleTeam battleSettleTeam6;
				BattleSettleTeam battleSettleTeam9;
				int num3;
				switch (num)
				{
				case 23:
					num = ((num14 >= count) ? 18 : 4);
					continue;
				case 34:
					list15 = list17;
					battleSettleMember27 = battleSettleMember32;
					battleSettleMember30 = battleSettleMember31;
					fP17 = __TraceHelpers.W_FP((fP18), (238634580));
					goto IL_0b1a;
				case 20:
					list9 = list17;
					battleSettleMember15 = battleSettleMember32;
					battleSettleMember31.ScoreLose = fP18;
					battleSettleMember17 = battleSettleMember15;
					fP10 = ((NumericComponent)(numericComponent)).GetFinalValue((ENumericId)(134));
					if (TraceRt.On)
					{
						fP11 = fP10;
						battleSettleMember18 = battleSettleMember17;
						battleSettleMember16 = battleSettleMember15;
						list10 = list9;
						num = 22;
						continue;
					}
					goto IL_0b42;
				case 24:
					battleSettleTeam32 = battleSettleTeam26;
					battleSettleTeam33 = battleSettleTeam27;
					obj6 = obj3;
					TraceRt.WO((obj6), (467876329));
					goto IL_0a1e;
				case 19:
					battleSettleTeam22 = battleSettleTeam7;
					battleSettleTeam23 = battleSettleTeam8;
					num10 = TraceRt.WI((num2), (469904351));
					goto IL_0938;
				case 29:
					array5[num19] = (NumericComponent)obj4;
					num14 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_03a4;
				case 31:
					list11 = list12;
					battleSettleMember19 = battleSettleMember22;
					battleSettleMember20 = battleSettleMember21;
					fP12 = __TraceHelpers.W_FP((fP13), (0x434B513E ^ 1078866315));
					goto IL_0bba;
				case 5:
					list28 = list25;
					battleSettleMember53 = battleSettleMember46;
					battleSettleMember48.Kills = fP23;
					battleSettleMember54 = battleSettleMember53;
					fP24 = ((NumericComponent)(numericComponent)).GetFinalValue((ENumericId)(0x17CF41DD ^ 399458647));
					if (TraceRt.On)
					{
						fP21 = fP24;
						battleSettleMember44 = battleSettleMember54;
						battleSettleMember43 = battleSettleMember53;
						list23 = list28;
						num = 55;
						continue;
					}
					goto IL_0c0a;
				case 50:
					if (num9 < count)
					{
						num = 45;
						continue;
					}
					return battleSettleTeam24;
				case 30:
					list15 = list16;
					battleSettleMember27 = battleSettleMember28;
					battleSettleMember29.ScoreWin = fP16;
					battleSettleMember30 = battleSettleMember27;
					fP17 = BattleStatisticComponentSystem.SettleScore((NumericComponent)(numericComponent), (num9), (((byte)(0))) != 0, (array3));
					if (TraceRt.On)
					{
						fP18 = fP17;
						battleSettleMember31 = battleSettleMember30;
						battleSettleMember32 = battleSettleMember27;
						list17 = list15;
						num = 34;
						continue;
					}
					goto IL_0b1a;
				case 18:
					num9 = 0;
					goto IL_0153;
				case 27:
					list7 = list8;
					battleSettleMember11 = battleSettleMember12;
					battleSettleMember13 = battleSettleMember14;
					fP8 = __TraceHelpers.W_FP((fP9), (165929125));
					goto IL_0b92;
				case 43:
					list5 = list6;
					battleSettleMember7 = battleSettleMember8;
					battleSettleMember9 = battleSettleMember10;
					fP4 = __TraceHelpers.W_FP((fP5), (242690404));
					goto IL_0c5a;
				case 16:
					list4 = list3;
					battleSettleMember6 = battleSettleMember5;
					battleSettleMember4 = battleSettleMember3;
					fP3 = __TraceHelpers.W_FP((fP2), (6887190));
					goto IL_0c82;
				case 41:
					battleSettleTeam32 = battleSettleTeam31;
					battleSettleTeam33 = battleSettleTeam30;
					obj6 = obj5;
					if (TraceRt.On)
					{
						obj3 = obj6;
						battleSettleTeam27 = battleSettleTeam33;
						battleSettleTeam26 = battleSettleTeam32;
						num = 24;
						continue;
					}
					goto IL_0a1e;
				case 51:
					array = array2;
					num5 = num6;
					obj = ((Entity)(unit3)).GetComponent<NumericComponent>();
					goto IL_0a54;
				case 6:
					list13 = list14;
					battleSettleMember23 = battleSettleMember26;
					battleSettleMember24 = battleSettleMember25;
					fP14 = __TraceHelpers.W_FP((fP15), (187292904));
					goto IL_0b6a;
				case 52:
					list18 = list20;
					battleSettleMember33 = battleSettleMember38;
					battleSettleMember36 = battleSettleMember37;
					num12 = TraceRt.WI((num13), (17304950));
					goto IL_0aca;
				case 46:
					list24 = list12;
					battleSettleMember45 = battleSettleMember22;
					battleSettleMember21.TakeDamage = fP13;
					battleSettleMember47 = battleSettleMember45;
					fP22 = ((NumericComponent)(numericComponent)).GetFinalValue((ENumericId)(137));
					if (TraceRt.On)
					{
						fP23 = fP22;
						battleSettleMember48 = battleSettleMember47;
						battleSettleMember46 = battleSettleMember45;
						list25 = list24;
						num = 17;
						continue;
					}
					goto IL_0be2;
				case 49:
					list = list3;
					battleSettleMember = battleSettleMember5;
					battleSettleMember3.BlockTimes = fP2;
					if (TraceRt.On)
					{
						battleSettleMember2 = battleSettleMember;
						list2 = list;
						num = 15;
						continue;
					}
					goto IL_0ca6;
				case 8:
					list30 = list20;
					battleSettleMember57 = battleSettleMember38;
					battleSettleMember37.Style = num13;
					battleSettleMember58 = battleSettleMember57;
					fP26 = BattleStatisticComponentSystem.SettleScore((NumericComponent)(numericComponent), (num9), (((byte)(1))) != 0, (array3));
					if (TraceRt.On)
					{
						fP16 = fP26;
						battleSettleMember29 = battleSettleMember58;
						battleSettleMember28 = battleSettleMember57;
						list16 = list30;
						num = 36;
						continue;
					}
					goto IL_0af2;
				case 48:
					list2.Add(battleSettleMember2);
					goto IL_0869;
				case 36:
					list30 = list16;
					battleSettleMember57 = battleSettleMember28;
					battleSettleMember58 = battleSettleMember29;
					fP26 = __TraceHelpers.W_FP((fP16), (266418339));
					goto IL_0af2;
				case 45:
					unit = ((TeamEntity)(team)).GetMemberByIdx((num9));
					numericComponent = array3[num9];
					if (unit != null && numericComponent != null)
					{
						num = 40;
						continue;
					}
					goto IL_0869;
				case 10:
					battleSettleTeam16 = battleSettleTeam5;
					battleSettleTeam17 = battleSettleTeam4;
					obj2 = ((TeamStatisticData)(value)).Clone();
					goto IL_09fa;
				case 9:
					list29 = list19;
					battleSettleMember55 = battleSettleMember34;
					battleSettleMember56 = battleSettleMember35;
					num17 = TraceRt.WI((num11), (ExprUtility.Xor((-1513519073), (-1509421341))));
					goto IL_0aa2;
				case 55:
					list28 = list23;
					battleSettleMember53 = battleSettleMember43;
					battleSettleMember54 = battleSettleMember44;
					fP24 = __TraceHelpers.W_FP((fP21), (383924293));
					goto IL_0c0a;
				case 4:
				{
					NumericComponent[] array4 = array3;
					int num18 = num14;
					Unit unit2 = ((TeamEntity)(team)).GetMemberByIdx((num14));
					if (unit2 == null)
					{
						unit3 = unit2;
						num6 = num18;
						array2 = array4;
						num = 54;
					}
					else
					{
						unit3 = unit2;
						num6 = num18;
						array2 = array4;
						num = 51;
					}
					continue;
				}
				case 44:
					battleSettleTeam28 = battleSettleTeam13;
					battleSettleTeam15.Hp = fP7;
					battleSettleTeam29 = battleSettleTeam28;
					fP25 = ((TeamEntity)(team)).GetTeamMaxHp();
					if (TraceRt.On)
					{
						fP = fP25;
						battleSettleTeam3 = battleSettleTeam29;
						battleSettleTeam2 = battleSettleTeam28;
						num = 33;
						continue;
					}
					goto IL_09c8;
				case 1:
					list29 = list27;
					battleSettleMember55 = battleSettleMember50;
					battleSettleMember52.LogicId = num16;
					battleSettleMember56 = battleSettleMember55;
					num17 = ((Unit)(unit)).ConfigId;
					if (TraceRt.On)
					{
						num11 = num17;
						battleSettleMember35 = battleSettleMember56;
						battleSettleMember34 = battleSettleMember55;
						list19 = list29;
						num = 9;
						continue;
					}
					goto IL_0aa2;
				case 33:
					battleSettleTeam28 = battleSettleTeam2;
					battleSettleTeam29 = battleSettleTeam3;
					fP25 = __TraceHelpers.W_FP((fP), (ExprUtility.Add((1384005818), (-1167499753))));
					goto IL_09c8;
				case 21:
					list5 = list22;
					battleSettleMember7 = battleSettleMember40;
					battleSettleMember42.DodgeTimes = fP20;
					battleSettleMember9 = battleSettleMember7;
					fP4 = ((NumericComponent)(numericComponent)).GetFinalValue((ENumericId)(140));
					if (TraceRt.On)
					{
						fP5 = fP4;
						battleSettleMember10 = battleSettleMember9;
						battleSettleMember8 = battleSettleMember7;
						list6 = list5;
						num = 43;
						continue;
					}
					goto IL_0c5a;
				case 11:
				{
					BattleSettleTeam battleSettleTeam25 = battleSettleTeam26;
					battleSettleTeam27.Statistic = (TeamStatisticData)obj3;
					battleSettleTeam24 = battleSettleTeam25;
					count = ((TeamEntity)(team)).TeamMember.Count;
					array3 = new NumericComponent[count];
					num14 = 0;
					goto IL_03a4;
				}
				case 40:
					list26 = battleSettleTeam24.Members;
					battleSettleMember49 = new BattleSettleMember();
					battleSettleMember51 = battleSettleMember49;
					num15 = ((Unit)(unit)).LogicId;
					if (TraceRt.On)
					{
						num16 = num15;
						battleSettleMember52 = battleSettleMember51;
						battleSettleMember50 = battleSettleMember49;
						list27 = list26;
						num = 26;
						continue;
					}
					goto IL_0a7a;
				case 26:
					list26 = list27;
					battleSettleMember49 = battleSettleMember50;
					battleSettleMember51 = battleSettleMember52;
					num15 = TraceRt.WI((num16), (195293880));
					goto IL_0a7a;
				case 13:
					num9 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0153;
				case 17:
					list24 = list25;
					battleSettleMember45 = battleSettleMember46;
					battleSettleMember47 = battleSettleMember48;
					fP22 = __TraceHelpers.W_FP((fP23), (ExprUtility.Multiply((-1488885383), (-999932810))));
					goto IL_0be2;
				case 2:
					battleSettleTeam12 = battleSettleTeam21;
					battleSettleTeam20.Human = (byte)num8 != 0;
					battleSettleTeam14 = battleSettleTeam12;
					fP6 = ((TeamEntity)(team)).GetTeamHp();
					if (TraceRt.On)
					{
						fP7 = fP6;
						battleSettleTeam15 = battleSettleTeam14;
						battleSettleTeam13 = battleSettleTeam12;
						num = 42;
						continue;
					}
					goto IL_09a4;
				case 0:
					list7 = list14;
					battleSettleMember11 = battleSettleMember26;
					battleSettleMember25.BoomPoint = fP15;
					battleSettleMember13 = battleSettleMember11;
					fP8 = ((NumericComponent)(numericComponent)).GetFinalValue((ENumericId)(143));
					if (TraceRt.On)
					{
						fP9 = fP8;
						battleSettleMember14 = battleSettleMember13;
						battleSettleMember12 = battleSettleMember11;
						list8 = list7;
						num = 27;
						continue;
					}
					goto IL_0b92;
				case 38:
					list21 = list23;
					battleSettleMember39 = battleSettleMember43;
					battleSettleMember44.FocusTimes = fP21;
					battleSettleMember41 = battleSettleMember39;
					fP19 = ((NumericComponent)(numericComponent)).GetFinalValue((ENumericId)(139));
					if (TraceRt.On)
					{
						fP20 = fP19;
						battleSettleMember42 = battleSettleMember41;
						battleSettleMember40 = battleSettleMember39;
						list22 = list21;
						num = 39;
						continue;
					}
					goto IL_0c32;
				case 39:
					list21 = list22;
					battleSettleMember39 = battleSettleMember40;
					battleSettleMember41 = battleSettleMember42;
					fP19 = __TraceHelpers.W_FP((fP20), (4382832));
					goto IL_0c32;
				case 12:
					list18 = list19;
					battleSettleMember33 = battleSettleMember34;
					battleSettleMember35.ConfigId = num11;
					battleSettleMember36 = battleSettleMember33;
					num12 = ((Unit)(unit)).Style;
					if (TraceRt.On)
					{
						num13 = num12;
						battleSettleMember37 = battleSettleMember36;
						battleSettleMember38 = battleSettleMember33;
						list20 = list18;
						num = 52;
						continue;
					}
					goto IL_0aca;
				case 14:
					battleSettleTeam22 = new BattleSettleTeam();
					battleSettleTeam23 = battleSettleTeam22;
					num10 = ((TeamEntity)(team)).TeamId;
					if (TraceRt.On)
					{
						num2 = num10;
						battleSettleTeam8 = battleSettleTeam23;
						battleSettleTeam7 = battleSettleTeam22;
						num = 19;
						continue;
					}
					goto IL_0938;
				case 32:
					list13 = list10;
					battleSettleMember23 = battleSettleMember16;
					battleSettleMember18.Damage = fP11;
					battleSettleMember24 = battleSettleMember23;
					fP14 = ((NumericComponent)(numericComponent)).GetFinalValue((ENumericId)(135));
					if (TraceRt.On)
					{
						fP15 = fP14;
						battleSettleMember25 = battleSettleMember24;
						battleSettleMember26 = battleSettleMember23;
						list14 = list13;
						num = 6;
						continue;
					}
					goto IL_0b6a;
				case 35:
					list11 = list8;
					battleSettleMember19 = battleSettleMember12;
					battleSettleMember14.Heal = fP9;
					battleSettleMember20 = battleSettleMember19;
					fP12 = ((NumericComponent)(numericComponent)).GetFinalValue((ENumericId)(ExprUtility.Add((1094467435), (-1094467299))));
					if (TraceRt.On)
					{
						fP13 = fP12;
						battleSettleMember21 = battleSettleMember20;
						battleSettleMember22 = battleSettleMember19;
						list12 = list11;
						num = 31;
						continue;
					}
					goto IL_0bba;
				case 53:
					battleSettleTeam18 = battleSettleTeam21;
					battleSettleTeam19 = battleSettleTeam20;
					num7 = TraceRt.WI((num8), (313295718));
					goto IL_0980;
				case 47:
					battleSettleTeam18 = battleSettleTeam11;
					battleSettleTeam10.CellBoxStar = num4;
					battleSettleTeam19 = battleSettleTeam18;
					num7 = (((TeamEntity)(team)).IsHumanTeam() ? 1 : 0);
					if (TraceRt.On)
					{
						num8 = num7;
						battleSettleTeam20 = battleSettleTeam19;
						battleSettleTeam21 = battleSettleTeam18;
						num = 53;
						continue;
					}
					goto IL_0980;
				case 28:
					battleSettleTeam16 = battleSettleTeam5;
					battleSettleTeam17 = battleSettleTeam4;
					obj2 = null;
					goto IL_09fa;
				case 22:
					list9 = list10;
					battleSettleMember15 = battleSettleMember16;
					battleSettleMember17 = battleSettleMember18;
					fP10 = __TraceHelpers.W_FP((fP11), (ExprUtility.Xor((-1679349775), (-2064260721))));
					goto IL_0b42;
				case 54:
					array = array2;
					num5 = num6;
					obj = null;
					goto IL_0a54;
				case 25:
					list4 = list6;
					battleSettleMember6 = battleSettleMember8;
					battleSettleMember10.CrushTimes = fP5;
					battleSettleMember4 = battleSettleMember6;
					fP3 = ((NumericComponent)(numericComponent)).GetFinalValue((ENumericId)(141));
					if (TraceRt.On)
					{
						fP2 = fP3;
						battleSettleMember3 = battleSettleMember4;
						battleSettleMember5 = battleSettleMember6;
						list3 = list4;
						num = 16;
						continue;
					}
					goto IL_0c82;
				case 56:
					battleSettleTeam6 = battleSettleTeam11;
					battleSettleTeam9 = battleSettleTeam10;
					num3 = TraceRt.WI((num4), (233621750));
					goto IL_095c;
				case 42:
					battleSettleTeam12 = battleSettleTeam13;
					battleSettleTeam14 = battleSettleTeam15;
					fP6 = __TraceHelpers.W_FP((fP7), (250808539));
					goto IL_09a4;
				case 7:
					battleSettleTeam6 = battleSettleTeam7;
					battleSettleTeam8.TeamId = num2;
					battleSettleTeam9 = battleSettleTeam6;
					num3 = ((TeamEntity)(team)).GetBattleConf().TotalStar;
					if (TraceRt.On)
					{
						num4 = num3;
						battleSettleTeam10 = battleSettleTeam9;
						battleSettleTeam11 = battleSettleTeam6;
						num = 56;
						continue;
					}
					goto IL_095c;
				case 3:
				{
					BattleSettleTeam battleSettleTeam = battleSettleTeam2;
					battleSettleTeam3.MaxHp = fP;
					if (!self.TeamDatas.TryGetValue(((TeamEntity)(team)).TeamId, out value))
					{
						battleSettleTeam4 = battleSettleTeam;
						battleSettleTeam5 = battleSettleTeam;
						num = 28;
					}
					else
					{
						battleSettleTeam4 = battleSettleTeam;
						battleSettleTeam5 = battleSettleTeam;
						num = 10;
					}
					continue;
				}
				case 15:
					{
						list = list2;
						battleSettleMember = battleSettleMember2;
						TraceRt.WS((ExprUtility.Add((2040256826), (-1912004329))));
						goto IL_0ca6;
					}
					IL_0c82:
					fP2 = fP3;
					battleSettleMember3 = battleSettleMember4;
					battleSettleMember5 = battleSettleMember6;
					list3 = list4;
					num = 49;
					continue;
					IL_0c5a:
					fP5 = fP4;
					battleSettleMember10 = battleSettleMember9;
					battleSettleMember8 = battleSettleMember7;
					list6 = list5;
					num = 25;
					continue;
					IL_095c:
					num4 = num3;
					battleSettleTeam10 = battleSettleTeam9;
					battleSettleTeam11 = battleSettleTeam6;
					num = 47;
					continue;
					IL_0b92:
					fP9 = fP8;
					battleSettleMember14 = battleSettleMember13;
					battleSettleMember12 = battleSettleMember11;
					list8 = list7;
					num = 35;
					continue;
					IL_0980:
					num8 = num7;
					battleSettleTeam20 = battleSettleTeam19;
					battleSettleTeam21 = battleSettleTeam18;
					num = 2;
					continue;
					IL_0153:
					num = 50;
					continue;
					IL_0c32:
					fP20 = fP19;
					battleSettleMember42 = battleSettleMember41;
					battleSettleMember40 = battleSettleMember39;
					list22 = list21;
					num = 21;
					continue;
					IL_0b42:
					fP11 = fP10;
					battleSettleMember18 = battleSettleMember17;
					battleSettleMember16 = battleSettleMember15;
					list10 = list9;
					num = 32;
					continue;
					IL_09a4:
					fP7 = fP6;
					battleSettleTeam15 = battleSettleTeam14;
					battleSettleTeam13 = battleSettleTeam12;
					num = 44;
					continue;
					IL_0a7a:
					num16 = num15;
					battleSettleMember52 = battleSettleMember51;
					battleSettleMember50 = battleSettleMember49;
					list27 = list26;
					num = 1;
					continue;
					IL_0b1a:
					fP18 = fP17;
					battleSettleMember31 = battleSettleMember30;
					battleSettleMember32 = battleSettleMember27;
					list17 = list15;
					num = 20;
					continue;
					IL_0c0a:
					fP21 = fP24;
					battleSettleMember44 = battleSettleMember54;
					battleSettleMember43 = battleSettleMember53;
					list23 = list28;
					num = 38;
					continue;
					IL_09c8:
					fP = fP25;
					battleSettleTeam3 = battleSettleTeam29;
					battleSettleTeam2 = battleSettleTeam28;
					num = 3;
					continue;
					IL_0bba:
					fP13 = fP12;
					battleSettleMember21 = battleSettleMember20;
					battleSettleMember22 = battleSettleMember19;
					list12 = list11;
					num = 46;
					continue;
					IL_0aa2:
					num11 = num17;
					battleSettleMember35 = battleSettleMember56;
					battleSettleMember34 = battleSettleMember55;
					list19 = list29;
					num = 12;
					continue;
					IL_09fa:
					obj5 = obj2;
					battleSettleTeam30 = battleSettleTeam17;
					battleSettleTeam31 = battleSettleTeam16;
					num = 41;
					continue;
					IL_03a4:
					num = 23;
					continue;
					IL_0869:
					num = 13;
					continue;
					IL_0938:
					num2 = num10;
					battleSettleTeam8 = battleSettleTeam23;
					battleSettleTeam7 = battleSettleTeam22;
					num = 7;
					continue;
					IL_0af2:
					fP16 = fP26;
					battleSettleMember29 = battleSettleMember58;
					battleSettleMember28 = battleSettleMember57;
					list16 = list30;
					num = 30;
					continue;
					IL_0ca6:
					battleSettleMember2 = battleSettleMember;
					list2 = list;
					num = 48;
					continue;
					IL_0a1e:
					obj3 = obj6;
					battleSettleTeam27 = battleSettleTeam33;
					battleSettleTeam26 = battleSettleTeam32;
					num = 11;
					continue;
					IL_0be2:
					fP23 = fP22;
					battleSettleMember48 = battleSettleMember47;
					battleSettleMember46 = battleSettleMember45;
					list25 = list24;
					num = 5;
					continue;
					IL_0aca:
					num13 = num12;
					battleSettleMember37 = battleSettleMember36;
					battleSettleMember38 = battleSettleMember33;
					list20 = list18;
					num = 8;
					continue;
					IL_0b6a:
					fP15 = fP14;
					battleSettleMember25 = battleSettleMember24;
					battleSettleMember26 = battleSettleMember23;
					list14 = list13;
					num = 0;
					continue;
					IL_0a54:
					obj4 = obj;
					num19 = num5;
					array5 = array;
					num = 29;
					continue;
				}
				break;
			}
			TraceRt.E0((118927850));
			goto IL_03f5;
		}

		private static FP SettleScore(NumericComponent numeric, int index, bool isWin, NumericComponent[] numerics)
		{
			if (TraceRt.On)
			{
				switch (0)
				{
				}
				TraceRt.E2((48264672), (index), (isWin ? 1 : 0));
			}
			try
			{
				return 0 switch
				{
					_ => ((NumericComponent)(numeric)).结算积分((index), ((isWin ? ((byte)1) : ((byte)0))) != 0, (numerics)), 
				};
			}
			catch (Exception ex)
			{
				switch (0)
				{
				default:
					Log.Error((Exception)(ex));
					return FP.Zero;
				}
			}
		}

		private static void AddNumeric(this BattleStatisticComponent self, NumericComponent numericComponent, params ENumericId[] eNumericIds)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0040;
			IL_0040:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				BattleStatisticComponentSystem.AddNumericInternal((BattleStatisticComponent)(self), (NumericComponent)(numericComponent), (IEnumerable<ENumericId>)(eNumericIds));
				return;
			}
			TraceRt.E0((11171518));
			goto IL_0040;
		}

		private static void OnTeamUsePause(this BattleStatisticComponent self, TeamEntity team)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_0008;
			}
			goto IL_0078;
			IL_0078:
			num = 1;
			goto IL_0008;
			IL_0008:
			List<int> list6 = default;
			int num7 = default;
			List<int> list5 = default;
			int num8 = default;
			List<int> list7 = default;
			int num11 = default;
			int num6 = default;
			int num3 = default;
			TeamRoundData teamRoundData2 = default;
			int num4 = default;
			List<int> list3 = default;
			List<int> list2 = default;
			List<List<int>> list = default;
			while (true)
			{
				List<int> list8;
				int num9;
				TeamRoundData teamRoundData;
				int num2;
				List<int> list9;
				int num10;
				List<int> list4;
				int num5;
				List<List<int>> list10;
				List<int> list11;
				switch (num)
				{
				case 8:
					list6.Add(num7);
					list8 = list5;
					num9 = ((BattleScriptComponent)(self.bsComp)).GetCurTurn();
					if (TraceRt.On)
					{
						num8 = num9;
						list7 = list8;
						num = 7;
						continue;
					}
					goto IL_0298;
				case 1:
					num11 = ((TeamEntity)(team)).TeamId;
					num6 = Math.Max(0, ((BattleScriptComponent)(self.bsComp)).CurRound - (1));
					BattleStatisticComponentSystem.InitDataVaild((BattleStatisticComponent)(self), (num6), (num11), (-1));
					teamRoundData = self.TeamDatas[num11].RoundData[num6];
					num2 = teamRoundData.pauseTime + (1);
					if (TraceRt.On)
					{
						num3 = num2;
						teamRoundData2 = teamRoundData;
						num = 11;
						continue;
					}
					goto IL_023e;
				case 4:
					teamRoundData2.pauseTime = num3;
					list5 = new List<int>();
					list9 = list5;
					num10 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (TraceRt.On)
					{
						num4 = num10;
						list3 = list9;
						num = 9;
						continue;
					}
					goto IL_025c;
				case 7:
					list8 = list7;
					num9 = num8;
					TraceRt.WS((44055644));
					goto IL_0298;
				case 10:
					list4 = list6;
					num5 = num7;
					TraceRt.WS((1441507));
					goto IL_027a;
				case 2:
					list7.Add(num8);
					list10 = self.TeamDatas[num11].RoundData[num6].Operates;
					list11 = list5;
					if (TraceRt.On)
					{
						list2 = list11;
						list = list10;
						num = 5;
						continue;
					}
					goto IL_02b6;
				case 5:
					list10 = list;
					list11 = list2;
					TraceRt.WS((0x3FB976BA ^ 991136363));
					goto IL_02b6;
				case 9:
					list9 = list3;
					num10 = num4;
					TraceRt.WS((258444518));
					goto IL_025c;
				case 0:
					list3.Add(num4);
					list4 = list5;
					num5 = num6;
					if (TraceRt.On)
					{
						num7 = num5;
						list6 = list4;
						num = 10;
						continue;
					}
					goto IL_027a;
				case 11:
					teamRoundData = teamRoundData2;
					num2 = TraceRt.WI((num3), (0x6DA4C629 ^ 2060704319));
					goto IL_023e;
				case 6:
					{
						list.Add(list2);
						return;
					}
					IL_0298:
					num8 = num9;
					list7 = list8;
					num = 2;
					continue;
					IL_023e:
					num3 = num2;
					teamRoundData2 = teamRoundData;
					num = 4;
					continue;
					IL_02b6:
					list2 = list11;
					list = list10;
					num = 6;
					continue;
					IL_027a:
					num7 = num5;
					list6 = list4;
					num = 8;
					continue;
					IL_025c:
					num4 = num10;
					list3 = list9;
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E0((210613635));
			goto IL_0078;
		}

		public static void RecordOperate(this BattleStatisticComponent self, TeamEntity team)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_0009;
			}
			goto IL_0054;
			IL_0054:
			num = 0;
			goto IL_0009;
			IL_0009:
			int key = default;
			int index = default;
			List<int> list4 = default;
			int num2 = default;
			List<int> list = default;
			List<int> list3 = default;
			int num4 = default;
			int num6 = default;
			List<int> list8 = default;
			int num8 = default;
			List<int> list6 = default;
			List<List<int>> list5 = default;
			List<int> list10 = default;
			int num10 = default;
			while (true)
			{
				List<int> list13;
				int num11;
				switch (num)
				{
				case 0:
					key = ((TeamEntity)(team)).TeamId;
					index = Math.Max(ExprUtility.Multiply((-1691519837), (0)), ((BattleScriptComponent)(self.bsComp)).CurRound - (1));
					list4 = new List<int>();
					list13 = list4;
					num11 = 2;
					if (TraceRt.On)
					{
						num2 = num11;
						list = list13;
						num = 2;
						continue;
					}
					goto IL_00e0;
				case 2:
					list13 = list;
					num11 = num2;
					TraceRt.WS((359537214));
					goto IL_00e0;
				case 1:
					{
						list.Add(num2);
						List<Unit>.Enumerator enumerator = ((TeamEntity)(team)).TeamMember.GetEnumerator();
						try
						{
							while (true)
							{
								IL_012c:
								num = 1;
								while (true)
								{
									List<int> list2;
									int num3;
									switch (num)
									{
									case 2:
										goto IL_0137;
									case 0:
										list2 = list3;
										num3 = num4;
										TraceRt.WS((ExprUtility.Multiply((875288005), (-646231254))));
										break;
									default:
									{
										int num5 = ((Unit)(enumerator.Current)).ConfigId;
										list2 = list4;
										num3 = num5;
										if (TraceRt.On)
										{
											num4 = num3;
											list3 = list2;
											num = 0;
											continue;
										}
										break;
									}
									case 1:
										if (enumerator.MoveNext())
										{
											num = 3;
											continue;
										}
										goto end_IL_0113;
									}
									num4 = num3;
									list3 = list2;
									num = 2;
									continue;
									IL_0137:
									list3.Add(num4);
									goto IL_012c;
									continue;
									end_IL_0113:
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
						while (true)
						{
							num = 7;
							while (true)
							{
								List<int> list7;
								int num7;
								List<List<int>> list11;
								List<int> list12;
								List<int> list9;
								int num9;
								switch (num)
								{
								case 10:
									num6 = ExprUtility.Multiply((-1691519837), (0));
									goto IL_0330;
								case 7:
									num = ((list4.Count <= TeamEntity.MaxMemberCnt) ? 11 : 10);
									continue;
								case 4:
									list7 = list8;
									num7 = num8;
									TraceRt.WS((321118038));
									goto IL_03db;
								case 3:
									list11 = self.TeamDatas[key].RoundData[index].Operates;
									list12 = list4;
									if (TraceRt.On)
									{
										list6 = list12;
										list5 = list11;
										num = 8;
										continue;
									}
									goto IL_041b;
								default:
									list7 = list4;
									num7 = ExprUtility.Multiply((-1691519837), (0));
									if (TraceRt.On)
									{
										num8 = num7;
										list8 = list7;
										num = 4;
										continue;
									}
									goto IL_03db;
								case 8:
									list11 = list5;
									list12 = list6;
									TraceRt.WS((489145880));
									goto IL_041b;
								case 9:
									list9 = list10;
									num9 = num10;
									TraceRt.WS((ExprUtility.Add((-1855980262), (2096416279))));
									goto IL_03fb;
								case 5:
									list10.Add(num10);
									num6 = ExprUtility.Add((num6), (1));
									goto IL_0330;
								case 1:
								{
									TacticInfo tacticInfo = ((TeamEntity)(team)).GetTacticByRoundNum((ExprUtility.Add((num6), (1))));
									list9 = list4;
									num9 = (int)tacticInfo.type;
									if (TraceRt.On)
									{
										num10 = num9;
										list10 = list9;
										num = 9;
										continue;
									}
									goto IL_03fb;
								}
								case 0:
									num = ((num6 >= ((BattleScriptComponent)(self.bsComp)).RoundTotal) ? 3 : 1);
									continue;
								case 2:
									break;
								case 6:
									{
										list5.Add(list6);
										return;
									}
									IL_03db:
									num8 = num7;
									list8 = list7;
									num = 2;
									continue;
									IL_03fb:
									num10 = num9;
									list10 = list9;
									num = 5;
									continue;
									IL_0330:
									num = 0;
									continue;
									IL_041b:
									list6 = list12;
									list5 = list11;
									num = 6;
									continue;
								}
								break;
							}
							list8.Add(num8);
						}
					}
					IL_00e0:
					num2 = num11;
					list = list13;
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Add((-555578876), (790193191))));
			goto IL_0054;
		}

		private static void OnBlock(this BattleStatisticComponent self, Unit unit)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_000b;
			}
			goto IL_00dd;
			IL_00dd:
			num = 0;
			goto IL_000b;
			IL_000b:
			int num2 = default;
			CharacterRoundData characterRoundData = default;
			while (true)
			{
				CharacterRoundData characterRoundData2;
				int num3;
				switch (num)
				{
				case 0:
				{
					int num4 = ((Unit)(unit)).ConfigId;
					int num5 = ((Unit)(unit)).Group;
					int num6 = Math.Max(0, ((BattleScriptComponent)(self.bsComp)).CurRound - (1));
					BattleStatisticComponentSystem.InitDataVaild((BattleStatisticComponent)(self), (num6), (num5), (num4));
					characterRoundData2 = self.TeamDatas[num5].CharacterData[num4].RoundData[num6];
					num3 = characterRoundData2.blockTime + (1);
					if (TraceRt.On)
					{
						num2 = num3;
						characterRoundData = characterRoundData2;
						num = 1;
						continue;
					}
					goto IL_010b;
				}
				case 1:
					characterRoundData2 = characterRoundData;
					num3 = TraceRt.WI((num2), (30033168));
					goto IL_010b;
				case 2:
					{
						characterRoundData.blockTime = num2;
						return;
					}
					IL_010b:
					num2 = num3;
					characterRoundData = characterRoundData2;
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E0((115072296));
			goto IL_00dd;
		}

		private static void OnDodge(this BattleStatisticComponent self, Unit unit)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0020;
			IL_0020:
			num = 0;
			goto IL_0008;
			IL_0008:
			int num2 = default;
			CharacterRoundData characterRoundData = default;
			while (true)
			{
				CharacterRoundData characterRoundData2;
				int num3;
				switch (num)
				{
				case 0:
				{
					int num4 = ((Unit)(unit)).ConfigId;
					int num5 = ((Unit)(unit)).Group;
					int num6 = Math.Max(0, ExprUtility.Subtract((((BattleScriptComponent)(self.bsComp)).CurRound), (1)));
					BattleStatisticComponentSystem.InitDataVaild((BattleStatisticComponent)(self), (num6), (num5), (num4));
					characterRoundData2 = self.TeamDatas[num5].CharacterData[num4].RoundData[num6];
					num3 = characterRoundData2.dodgeTime + (1);
					if (TraceRt.On)
					{
						num2 = num3;
						characterRoundData = characterRoundData2;
						num = 3;
						continue;
					}
					goto IL_0108;
				}
				case 3:
					characterRoundData2 = characterRoundData;
					num3 = TraceRt.WI((num2), (527085690));
					goto IL_0108;
				case 2:
					{
						characterRoundData.dodgeTime = num2;
						return;
					}
					IL_0108:
					num2 = num3;
					characterRoundData = characterRoundData2;
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E0((54186));
			goto IL_0020;
		}

		private static void OnCrush(this BattleStatisticComponent self, Unit unit)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_011e;
			IL_011e:
			num = 2;
			goto IL_0008;
			IL_0008:
			CharacterRoundData characterRoundData = default;
			int num2 = default;
			while (true)
			{
				CharacterRoundData characterRoundData2;
				int num6;
				switch (num)
				{
				case 3:
					characterRoundData2 = characterRoundData;
					num6 = TraceRt.WI((num2), (ExprUtility.Multiply((1754622295), (350271404))));
					goto IL_0138;
				case 2:
				{
					int num3 = ((Unit)(unit)).ConfigId;
					int num4 = ((Unit)(unit)).Group;
					int num5 = Math.Max(ExprUtility.Multiply((-1691519837), (0)), ((BattleScriptComponent)(self.bsComp)).CurRound - (1));
					BattleStatisticComponentSystem.InitDataVaild((BattleStatisticComponent)(self), (num5), (num4), (num3));
					characterRoundData2 = self.TeamDatas[num4].CharacterData[num3].RoundData[num5];
					num6 = characterRoundData2.crushTime + ExprUtility.Xor((-2097817526), (-2097817525));
					if (TraceRt.On)
					{
						num2 = num6;
						characterRoundData = characterRoundData2;
						num = 3;
						continue;
					}
					goto IL_0138;
				}
				case 0:
					{
						characterRoundData.crushTime = num2;
						return;
					}
					IL_0138:
					num2 = num6;
					characterRoundData = characterRoundData2;
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E0((466492178));
			goto IL_011e;
		}

		private static void OnFocus(this BattleStatisticComponent self, Unit unit)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_000b;
			}
			goto IL_00d8;
			IL_00d8:
			num = 3;
			goto IL_000b;
			IL_000b:
			CharacterRoundData characterRoundData = default;
			int num2 = default;
			while (true)
			{
				CharacterRoundData characterRoundData2;
				int num6;
				switch (num)
				{
				case 2:
					characterRoundData2 = characterRoundData;
					num6 = TraceRt.WI((num2), (135250342));
					goto IL_0117;
				case 3:
				{
					int num3 = ((Unit)(unit)).ConfigId;
					int num4 = ((Unit)(unit)).Group;
					int num5 = Math.Max(0, ((BattleScriptComponent)(self.bsComp)).CurRound - (1));
					BattleStatisticComponentSystem.InitDataVaild((BattleStatisticComponent)(self), (num5), (num4), (num3));
					characterRoundData2 = self.TeamDatas[num4].CharacterData[num3].RoundData[num5];
					num6 = ExprUtility.Add((characterRoundData2.focusTime), (1));
					if (TraceRt.On)
					{
						num2 = num6;
						characterRoundData = characterRoundData2;
						num = 2;
						continue;
					}
					goto IL_0117;
				}
				case 1:
					{
						characterRoundData.focusTime = num2;
						return;
					}
					IL_0117:
					num2 = num6;
					characterRoundData = characterRoundData2;
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((128618707));
			goto IL_00d8;
		}

		private static void AddNumericInternal(this BattleStatisticComponent self, NumericComponent numericComponent, IEnumerable<ENumericId> eNumericIds)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0054;
			IL_0054:
			num = 2;
			goto IL_0008;
			IL_0008:
			ENumericId current = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (eNumericIds != null)
					{
						goto IL_0046;
					}
					return;
				case 0:
				{
					using IEnumerator<ENumericId> enumerator = eNumericIds.GetEnumerator();
					while (true)
					{
						num = 2;
						while (true)
						{
							switch (num)
							{
							case 2:
								if (!enumerator.MoveNext())
								{
									return;
								}
								num = 1;
								continue;
							case 0:
								break;
							default:
								current = enumerator.Current;
								if (current == ENumericId.None)
								{
									return;
								}
								num = 0;
								continue;
							}
							break;
						}
						((NumericComponent)(numericComponent)).ModifyPart((ENumericId)((int)current), (ENumericPart)(ExprUtility.Add((2018297415), (-2018297411))), ((1)), (null));
					}
				}
				}
				break;
				IL_0046:
				num = 0;
			}
			TraceRt.E0((ExprUtility.Multiply((-1541963247), (-1040601410))));
			goto IL_0054;
		}

		private static void ClearData(this BattleStatisticComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 6;
				goto IL_000b;
			}
			goto IL_0223;
			IL_0223:
			num = 7;
			goto IL_000b;
			IL_000b:
			BattleStatisticComponent battleStatisticComponent2 = default;
			object obj = default;
			Dictionary<int, FP> dictionary = default;
			int num7 = default;
			BattleStatisticComponent battleStatisticComponent7 = default;
			BattleStatisticComponent battleStatisticComponent4 = default;
			int num4 = default;
			Dictionary<int, TeamStatisticData> dictionary3 = default;
			BattleStatisticComponent battleStatisticComponent = default;
			int num2 = default;
			BattleStatisticComponent battleStatisticComponent6 = default;
			int num6 = default;
			while (true)
			{
				BattleStatisticComponent battleStatisticComponent10;
				object obj2;
				BattleStatisticComponent battleStatisticComponent9;
				int num9;
				BattleStatisticComponent battleStatisticComponent3;
				int num3;
				Dictionary<int, TeamStatisticData> dictionary2;
				Dictionary<int, FP> dictionary4;
				BattleStatisticComponent battleStatisticComponent8;
				int num8;
				BattleStatisticComponent battleStatisticComponent5;
				int num5;
				switch (num)
				{
				case 14:
					battleStatisticComponent10 = battleStatisticComponent2;
					obj2 = obj;
					TraceRt.WO((obj2), (361444862));
					goto IL_0253;
				case 1:
					dictionary.Clear();
					battleStatisticComponent9 = self;
					num9 = 0;
					if (TraceRt.On)
					{
						num7 = num9;
						battleStatisticComponent7 = battleStatisticComponent9;
						num = 10;
						continue;
					}
					goto IL_02a7;
				case 12:
					battleStatisticComponent3 = battleStatisticComponent4;
					num3 = TraceRt.WI((num4), (458746835));
					goto IL_026f;
				case 7:
					((BattleStatisticComponent)(self)).ClearTransientStatistics();
					dictionary2 = self.TeamDatas;
					if (TraceRt.On)
					{
						dictionary3 = dictionary2;
						num = 4;
						continue;
					}
					goto IL_023a;
				case 9:
					battleStatisticComponent4.SkillStatisticsFinished = (byte)num4 != 0;
					dictionary4 = self.OneTurnDamage;
					if (TraceRt.On)
					{
						dictionary = dictionary4;
						num = 13;
						continue;
					}
					goto IL_028b;
				case 13:
					dictionary4 = dictionary;
					TraceRt.WS((91755133));
					goto IL_028b;
				case 10:
					battleStatisticComponent9 = battleStatisticComponent7;
					num9 = TraceRt.WI((num7), (462047699));
					goto IL_02a7;
				case 5:
					battleStatisticComponent8 = battleStatisticComponent;
					num8 = TraceRt.WI((num2), (0x72D1456B ^ 1896973283));
					goto IL_02e3;
				case 8:
					dictionary3.Clear();
					battleStatisticComponent10 = self;
					obj2 = null;
					if (TraceRt.On)
					{
						obj = obj2;
						battleStatisticComponent2 = battleStatisticComponent10;
						num = 14;
						continue;
					}
					goto IL_0253;
				case 4:
					dictionary2 = dictionary3;
					TraceRt.WS((6829192));
					goto IL_023a;
				case 11:
					battleStatisticComponent6.winerTeamID = num6;
					battleStatisticComponent8 = self;
					num8 = BattleStatisticComponentSystem.LogicFrameIndex((BattleStatisticComponent)(self));
					if (TraceRt.On)
					{
						num2 = num8;
						battleStatisticComponent = battleStatisticComponent8;
						num = 5;
						continue;
					}
					goto IL_02e3;
				case 0:
					battleStatisticComponent7.DamageTurn = num7;
					battleStatisticComponent5 = self;
					num5 = -1;
					if (TraceRt.On)
					{
						num6 = num5;
						battleStatisticComponent6 = battleStatisticComponent5;
						num = 3;
						continue;
					}
					goto IL_02c5;
				case 3:
					battleStatisticComponent5 = battleStatisticComponent6;
					num5 = TraceRt.WI((num6), (333722455));
					goto IL_02c5;
				case 2:
					battleStatisticComponent2.SettleSource = (BattleSettleSource)obj;
					battleStatisticComponent3 = self;
					num3 = 0;
					if (TraceRt.On)
					{
						num4 = num3;
						battleStatisticComponent4 = battleStatisticComponent3;
						num = 12;
						continue;
					}
					goto IL_026f;
				case 15:
					{
						battleStatisticComponent.battleStartFrame = num2;
						return;
					}
					IL_026f:
					num4 = num3;
					battleStatisticComponent4 = battleStatisticComponent3;
					num = 9;
					continue;
					IL_02c5:
					num6 = num5;
					battleStatisticComponent6 = battleStatisticComponent5;
					num = 11;
					continue;
					IL_0253:
					obj = obj2;
					battleStatisticComponent2 = battleStatisticComponent10;
					num = 2;
					continue;
					IL_02e3:
					num2 = num8;
					battleStatisticComponent = battleStatisticComponent8;
					num = 15;
					continue;
					IL_02a7:
					num7 = num9;
					battleStatisticComponent7 = battleStatisticComponent9;
					num = 0;
					continue;
					IL_028b:
					dictionary = dictionary4;
					num = 1;
					continue;
					IL_023a:
					dictionary3 = dictionary2;
					num = 8;
					continue;
				}
				break;
			}
			TraceRt.E0((56555606));
			goto IL_0223;
		}

		public static void RecordGraphSkillUse(this BattleStatisticComponent self, PassiveSkillInstance skill)
		{
			int num;
			if (TraceRt.On)
			{
				num = 8;
				goto IL_000c;
			}
			goto IL_0224;
			IL_0224:
			num = 12;
			goto IL_000c;
			IL_000c:
			Dictionary<int, int> dictionary = default;
			int num2 = default;
			int num3 = default;
			int num4 = default;
			CharacterStatisticData value2 = default;
			CharacterSkillStatisticData value3 = default;
			TeamStatisticData value = default;
			Unit unit = default;
			Unit unit2 = default;
			while (true)
			{
				Dictionary<int, int> dictionary2;
				int num5;
				int num6;
				switch (num)
				{
				case 2:
					dictionary2 = dictionary;
					num5 = num2;
					num6 = num3;
					TraceRt.WS((32875751));
					goto IL_02e2;
				case 12:
					if (self.SkillStatisticsFinished)
					{
						return;
					}
					num = 4;
					continue;
				case 15:
					num4 = ((PassiveSkillInstance)(skill)).skillID;
					if (!value2.Skills.TryGetValue(num4, out value3))
					{
						return;
					}
					num = 14;
					continue;
				case 9:
					if (!value.CharacterData.TryGetValue(((Unit)(unit)).ConfigId, out value2))
					{
						return;
					}
					num = 13;
					continue;
				case 3:
				{
					((CharacterStatisticData)(value2)).RecordSkillUse((num4));
					dictionary2 = value2.TotalData.skillUseTime;
					dictionary2.TryGetValue(num4, out var value4);
					num5 = num4;
					num6 = value4 + (1);
					if (TraceRt.On)
					{
						num3 = num6;
						num2 = num5;
						dictionary = dictionary2;
						num = 2;
						continue;
					}
					goto IL_02e2;
				}
				case 7:
					unit = ((Unit)(unit2)).RootUnit;
					if (unit == null)
					{
						return;
					}
					num = 6;
					continue;
				case 13:
					if (value2.SkillStatisticsFinished)
					{
						return;
					}
					num = 15;
					continue;
				case 6:
					if (((Entity)(unit)).IsDisposed)
					{
						return;
					}
					num = 1;
					continue;
				case 4:
					if (((PassiveSkillInstance)(skill)).skill.sourceType == (EPSkillSourceType)3)
					{
						num = 0;
						continue;
					}
					return;
				case 16:
					if (((Entity)(unit2)).IsDisposed)
					{
						return;
					}
					num = 7;
					continue;
				case 14:
					if (value3.IsPassive)
					{
						return;
					}
					num = 11;
					continue;
				case 11:
					if (value3.NumericSkillId != ((PassiveSkillInstance)(skill)).skill.SourceID)
					{
						return;
					}
					num = 3;
					continue;
				case 1:
					if (((Unit)(unit)).Type != (EEntityType)(4))
					{
						num = 10;
						continue;
					}
					return;
				case 0:
					unit2 = ((PassiveSkillInstance)(skill)).GetOwner() as Unit;
					if (unit2 == null)
					{
						return;
					}
					num = 16;
					continue;
				case 10:
					if (!self.TeamDatas.TryGetValue(((Unit)(unit)).Group, out value))
					{
						return;
					}
					num = 9;
					continue;
				case 5:
					{
						dictionary[num2] = num3;
						return;
					}
					IL_02e2:
					num3 = num6;
					num2 = num5;
					dictionary = dictionary2;
					num = 5;
					continue;
				}
				break;
			}
			TraceRt.E0((88215338));
			goto IL_0224;
		}

		public static void RegisterTransientEvents(this BattleStatisticComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0031;
			IL_0031:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
				((EventDispatcherComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<EventDispatcherComponent>())).RegisterLogicEvent((Action<Evt_NumericConsumed>)(new Action<Evt_NumericConsumed>(self.OnNumericConsumed)), (((byte)(0))) != 0);
				return;
			}
			TraceRt.E0((172813017));
			goto IL_0031;
		}

		public static void UnRegisterTransientEvents(this BattleStatisticComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_0008;
			}
			goto IL_0053;
			IL_0053:
			num = 2;
			goto IL_0008;
			IL_0008:
			Scene scene = default;
			while (true)
			{
				switch (num)
				{
				case 2:
				{
					Scene scene2 = ((Entity)(self)).ClientScene();
					if (scene2 == null)
					{
						scene = scene2;
						num = 0;
					}
					else
					{
						scene = scene2;
						num = 1;
					}
					continue;
				}
				case 0:
					return;
				case 1:
					((EventDispatcherComponent)(((Entity)(scene)).GetComponent<EventDispatcherComponent>())).UnRegisterLogicEvent((Action<Evt_NumericConsumed>)(new Action<Evt_NumericConsumed>(self.OnNumericConsumed)));
					return;
				}
				break;
			}
			TraceRt.E0((245543802));
			goto IL_0053;
		}

		public static void OnNumericConsumed(this BattleStatisticComponent self, Evt_NumericConsumed args)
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
				((BattleStatisticComponent)(self)).RecordConsumption((Entity)(args.Owner), (ENumericId)((int)args.NumericId), (args.Amount));
				return;
			}
			TraceRt.E0((14137284));
			goto IL_0021;
		}

		public unsafe static void RecordConsumption(this BattleStatisticComponent self, Entity owner, ENumericId numericId, FP amount)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_000b;
			}
			goto IL_009f;
			IL_009f:
			num = 5;
			goto IL_000b;
			IL_000b:
			Dictionary<(int, ENumericId), FP> dictionary = default;
			(int, ENumericId) tuple = default;
			FP fP = default;
			Dictionary<(int, ENumericId), FP> dictionary3 = default;
			(int, ENumericId) tuple3 = default;
			while (true)
			{
				Dictionary<(int, ENumericId), FP> dictionary2;
				(int, ENumericId) tuple2;
				FP fP2;
				switch (num)
				{
				case 2:
					dictionary2 = dictionary;
					tuple2 = tuple;
					fP2 = fP;
					TraceRt.WS((145613814));
					goto IL_0121;
				case 3:
				{
					dictionary3.TryGetValue(tuple3, out var value);
					dictionary2 = dictionary3;
					tuple2 = tuple3;
					fP2 = (value) + (amount);
					if (TraceRt.On)
					{
						fP = fP2;
						tuple = tuple2;
						dictionary = dictionary2;
						num = 2;
						continue;
					}
					goto IL_0121;
				}
				case 4:
					if (BattleStatisticComponentSystem.TryGetConsumptionKey((BattleStatisticComponent)(self), (Entity)(owner), (ENumericId)((int)numericId), out *(Dictionary<(int, ENumericId), FP>*)((UIntPtr)(&dictionary3)), out *((int, ENumericId)*)((UIntPtr)(&tuple3))))
					{
						num = 3;
						continue;
					}
					return;
				case 5:
					if ((amount) > (FP.Zero))
					{
						num = 4;
						continue;
					}
					return;
				case 1:
					{
						dictionary[tuple] = fP;
						return;
					}
					IL_0121:
					fP = fP2;
					tuple = tuple2;
					dictionary = dictionary2;
					num = 1;
					continue;
				}
				break;
			}
			int num2 = ExprUtility.Multiply((177209679), (579314292));
			long serializedValue = amount._serializedValue;
			TraceRt.E1((num2), ((int)ExprUtility.Xor((serializedValue), (serializedValue >> 32))));
			goto IL_009f;
		}

		public unsafe static FP GetConsumption(this BattleStatisticComponent self, Entity owner, ENumericId numericId)
		{
			int num = 0;
			Dictionary<(int, ENumericId), FP> dictionary = default;
			(int, ENumericId) key = default;
			while (true)
			{
				switch (num)
				{
				case 1:
				{
					if (!dictionary.TryGetValue(key, out var value))
					{
						goto IL_0016;
					}
					return value;
				}
				default:
					{
						if (BattleStatisticComponentSystem.TryGetConsumptionKey((BattleStatisticComponent)(self), (Entity)(owner), (ENumericId)((int)numericId), out *(Dictionary<(int, ENumericId), FP>*)((UIntPtr)(&dictionary)), out *((int, ENumericId)*)((UIntPtr)(&key))))
						{
							break;
						}
						goto IL_0016;
					}
					IL_0016:
					return FP.Zero;
				}
				num = 1;
			}
		}

		public unsafe static void ClearConsumption(this BattleStatisticComponent self, Entity owner, ENumericId numericId)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0035;
			IL_0035:
			num = 2;
			goto IL_0008;
			IL_0008:
			Dictionary<(int, ENumericId), FP> dictionary2 = default;
			(int, ENumericId) tuple2 = default;
			Dictionary<(int, ENumericId), FP> dictionary3 = default;
			(int, ENumericId) tuple3 = default;
			while (true)
			{
				Dictionary<(int, ENumericId), FP> dictionary;
				(int, ENumericId) tuple;
				switch (num)
				{
				case 3:
					dictionary2.Remove(tuple2);
					return;
				case 4:
					dictionary = dictionary3;
					tuple = tuple3;
					if (TraceRt.On)
					{
						tuple2 = tuple;
						dictionary2 = dictionary;
						num = 1;
						continue;
					}
					goto IL_00aa;
				case 2:
					if (BattleStatisticComponentSystem.TryGetConsumptionKey((BattleStatisticComponent)(self), (Entity)(owner), (ENumericId)((int)numericId), out *(Dictionary<(int, ENumericId), FP>*)((UIntPtr)(&dictionary3)), out *((int, ENumericId)*)((UIntPtr)(&tuple3))))
					{
						num = 4;
						continue;
					}
					return;
				case 1:
					{
						dictionary = dictionary2;
						tuple = tuple2;
						TraceRt.WS((249661431));
						goto IL_00aa;
					}
					IL_00aa:
					tuple2 = tuple;
					dictionary2 = dictionary;
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((144655519));
			goto IL_0035;
		}

		public unsafe static bool CheckAndClearConsumption(this BattleStatisticComponent self, Entity owner, ENumericId numericId, FP threshold, Entity secondOwner = null)
		{
			int num;
			if (TraceRt.On)
			{
				num = 13;
				goto IL_000c;
			}
			goto IL_0228;
			IL_0228:
			num = 4;
			goto IL_000c;
			IL_000c:
			Dictionary<(int, ENumericId), FP> dictionary = default;
			(int, ENumericId) tuple = default;
			FP value2 = default;
			Dictionary<(int, ENumericId), FP> dictionary2 = default;
			(int, ENumericId) tuple2 = default;
			Dictionary<(int, ENumericId), FP> dictionary4 = default;
			Dictionary<(int, ENumericId), FP> dictionary5 = default;
			(int, ENumericId) tuple5 = default;
			(int, ENumericId) tuple4 = default;
			(int, ENumericId) tuple6 = default;
			(int, ENumericId) tuple7 = default;
			while (true)
			{
				Dictionary<(int, ENumericId), FP> dictionary3;
				(int, ENumericId) tuple3;
				Dictionary<(int, ENumericId), FP> dictionary6;
				(int, ENumericId) tuple8;
				switch (num)
				{
				case 6:
				{
					dictionary.TryGetValue(tuple, out var value);
					value2 = (value2) + (value);
					goto IL_013b;
				}
				case 7:
					dictionary3 = dictionary2;
					tuple3 = tuple2;
					TraceRt.WS((346021839));
					goto IL_029e;
				case 11:
					return (byte)(0) != 0;
				case 0:
					if (dictionary4 == dictionary)
					{
						num = 17;
						continue;
					}
					goto IL_008b;
				case 3:
					dictionary2.Remove(tuple2);
					if (secondOwner != null)
					{
						num = 1;
						continue;
					}
					goto IL_0147;
				case 10:
					dictionary6 = dictionary5;
					tuple8 = tuple5;
					TraceRt.WS((0xA4C6AAB ^ 309325923));
					goto IL_02be;
				case 16:
					dictionary4.TryGetValue(tuple4, out value2);
					tuple = tuple4;
					if (secondOwner != null)
					{
						num = 18;
						continue;
					}
					goto IL_013b;
				case 14:
					return (byte)(0) != 0;
				case 4:
					num = (BattleStatisticComponentSystem.TryGetConsumptionKey((BattleStatisticComponent)(self), (Entity)(owner), (ENumericId)((int)numericId), out *(Dictionary<(int, ENumericId), FP>*)((UIntPtr)(&dictionary4)), out *((int, ENumericId)*)((UIntPtr)(&tuple4))) ? 16 : 14);
					continue;
				case 17:
					tuple6 = tuple4;
					tuple7 = tuple;
					if (tuple6.Item1 == tuple7.Item1)
					{
						num = 9;
						continue;
					}
					goto IL_01e4;
				case 1:
					dictionary6 = dictionary4;
					tuple8 = tuple;
					if (TraceRt.On)
					{
						tuple5 = tuple8;
						dictionary5 = dictionary6;
						num = 10;
						continue;
					}
					goto IL_02be;
				case 9:
					if (tuple6.Item2 == tuple7.Item2)
					{
						goto IL_008b;
					}
					goto IL_01e4;
				case 12:
					num = ((!(value2) < (threshold)) ? 5 : 11);
					continue;
				case 2:
					dictionary5.Remove(tuple5);
					goto IL_0147;
				case 8:
					return (byte)(0) != 0;
				case 5:
					dictionary3 = dictionary4;
					tuple3 = tuple4;
					if (TraceRt.On)
					{
						tuple2 = tuple3;
						dictionary2 = dictionary3;
						num = 7;
						continue;
					}
					goto IL_029e;
				case 18:
					if (BattleStatisticComponentSystem.TryGetConsumptionKey((BattleStatisticComponent)(self), (Entity)(secondOwner), (ENumericId)((int)numericId), out *(Dictionary<(int, ENumericId), FP>*)((UIntPtr)(&dictionary)), out *((int, ENumericId)*)((UIntPtr)(&tuple))))
					{
						num = 0;
						continue;
					}
					goto IL_008b;
				case 15:
					{
						return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					}
					IL_0147:
					num = 15;
					continue;
					IL_013b:
					num = 12;
					continue;
					IL_008b:
					num = 8;
					continue;
					IL_01e4:
					num = 6;
					continue;
					IL_029e:
					tuple2 = tuple3;
					dictionary2 = dictionary3;
					num = 3;
					continue;
					IL_02be:
					tuple5 = tuple8;
					dictionary5 = dictionary6;
					num = 2;
					continue;
				}
				break;
			}
			int num2 = 318553381;
			long serializedValue = threshold._serializedValue;
			TraceRt.E1((num2), ((int)(serializedValue ^ (serializedValue >> 32))));
			goto IL_0228;
		}

		public static void ClearTransientStatistics(this BattleStatisticComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0051;
			IL_0051:
			num = 3;
			goto IL_0008;
			IL_0008:
			Dictionary<(int, ENumericId), FP> dictionary3 = default;
			Dictionary<(int, ENumericId), FP> dictionary = default;
			while (true)
			{
				Dictionary<(int TeamId, ENumericId NumericId), FP> dictionary4;
				Dictionary<(int, ENumericId), FP> dictionary2;
				switch (num)
				{
				case 2:
					dictionary4 = dictionary3;
					TraceRt.WS((350000603));
					goto IL_00b3;
				case 3:
					dictionary4 = self.TeamConsumptions;
					if (TraceRt.On)
					{
						dictionary3 = dictionary4;
						num = 2;
						continue;
					}
					goto IL_00b3;
				case 5:
					dictionary3.Clear();
					dictionary2 = self.CharacterConsumptions;
					if (TraceRt.On)
					{
						dictionary = dictionary2;
						num = 0;
						continue;
					}
					goto IL_00cb;
				case 0:
					dictionary2 = dictionary;
					TraceRt.WS((111812296));
					goto IL_00cb;
				case 4:
					{
						dictionary.Clear();
						return;
					}
					IL_00cb:
					dictionary = dictionary2;
					num = 4;
					continue;
					IL_00b3:
					dictionary3 = dictionary4;
					num = 5;
					continue;
				}
				break;
			}
			TraceRt.E0((254259623));
			goto IL_0051;
		}

		private static bool TryGetConsumptionKey(this BattleStatisticComponent self, Entity owner, ENumericId numericId, out Dictionary<(int, ENumericId), FP> data, out (int, ENumericId) key)
		{
			int num = 6;
			Unit unit = default;
			TeamEntity teamEntity = default;
			Entity entity = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					if (((Unit)(unit)).LogicId > ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 0;
						break;
					}
					goto IL_0123;
				case 4:
					data = self.TeamConsumptions;
					key = (((TeamEntity)(teamEntity)).TeamId, numericId);
					return (byte)(1) != 0;
				default:
					data = null;
					key = default;
					if (owner != null && numericId != ENumericId.None)
					{
						num = 1;
						break;
					}
					goto IL_00ae;
				case 1:
					if (((Entity)(owner)).CurrentScene() != ((Entity)(self)).CurrentScene())
					{
						goto IL_00ae;
					}
					num = 3;
					break;
				case 8:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					unit = entity as Unit;
					if (unit != null)
					{
						num = 5;
						break;
					}
					goto IL_0123;
				case 3:
					entity = owner;
					teamEntity = entity as TeamEntity;
					num = ((teamEntity != null) ? 4 : 2);
					break;
				case 0:
					data = self.CharacterConsumptions;
					key = (((Unit)(unit)).LogicId, numericId);
					return (byte)(1) != 0;
				case 7:
					{
						return (byte)(0) != 0;
					}
					IL_0123:
					num = 7;
					break;
					IL_00ae:
					num = 8;
					break;
				}
			}
		}
	}
}
