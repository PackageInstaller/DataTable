namespace VGame.Battle.Function
{
	public static class UnitFactory
	{
		public static EEntityType GetEntityType(int cfgId)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0071;
			IL_0071:
			num = 1;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 1:
					num = ((((TbCharacter)(((Tables)(CfgManager.tables)).TbCharacter)).GetOrDefault((cfgId)) is CCharacter) ? 2 : 3);
					continue;
				case 2:
					return (EEntityType)(1);
				case 3:
					return (EEntityType)(0);
				}
				break;
			}
			TraceRt.E1((0x6BAF4F36 ^ 2072114907), (cfgId));
			goto IL_0071;
		}

		public static Unit Create(Scene currentScene, UnitInfo unitInfo, bool fromCache = false)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0032;
			IL_0032:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
			{
				((Entity)(currentScene)).AssertLogicDomain((string)("UnitFactory.Create"));
				Unit unit = UnitFactory.CreateBasic((Scene)(currentScene), (UnitInfo)(unitInfo), ((fromCache ? ((byte)1) : ((byte)0))) != 0);
				UnitFactory.SetupForBattle((Scene)(currentScene), (Unit)(unit), (UnitInfo)(unitInfo));
				return unit;
			}
			}
			TraceRt.E1((212936626), (fromCache ? 1 : 0));
			goto IL_0032;
		}

		public unsafe static Unit CreateBasic(Scene currentScene, UnitInfo unitInfo, bool fromCache = false)
		{
			int num;
			if (TraceRt.On)
			{
				num = 11;
				goto IL_000c;
			}
			goto IL_06df;
			IL_06df:
			num = 14;
			goto IL_000c;
			IL_000c:
			int num13 = default;
			Unit unit = default;
			int num9 = default;
			int num4 = default;
			int num5 = default;
			UnitComponent unitComponent = default;
			Unit unit6 = default;
			Unit unit7 = default;
			int num11 = default;
			PhysicsComponent physicsComponent2 = default;
			int num2 = default;
			SkillMgrComponent skillMgrComponent = default;
			List<int> list = default;
			UnitInfo unitInfo4 = default;
			TSVector tSVector2 = default;
			UnitInfo unitInfo6 = default;
			TSVector tSVector4 = default;
			UnitInfo unitInfo8 = default;
			int num7 = default;
			CPuppetFollowInfo cPuppetFollowInfo = default;
			CPuppet cPuppet = default;
			UnitInfo unitInfo3 = default;
			TSVector tSVector6 = default;
			UnitInfo unitInfo10 = default;
			FSMComponent fSMComponent = default;
			UnitInfo unitInfo11 = default;
			Unit unit2 = default;
			object obj2 = default;
			CCharacter cCharacter2 = default;
			while (true)
			{
				int num12;
				int num3;
				int num14;
				Unit unit5;
				int num10;
				switch (num)
				{
				case 4:
					num12 = num13;
					((Unit)(unit)).RootUnit = (Unit)(unitInfo.RootUnit);
					goto IL_079d;
				case 26:
					((Entity)(unit)).AddComponent<SimpleMoveComponent>((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					((Entity)(unit)).AddComponent<PhysicsComponent>((((byte)(0))) != 0);
					((Entity)(unit)).AddComponent<MotionAccumulateComponent>((((byte)(0))) != 0);
					((Entity)(unit)).AddComponent<FSMComponent>((((byte)(0))) != 0);
					((Entity)(unit)).AddComponent<ColliderComponent>((((byte)(0))) != 0);
					goto IL_06aa;
				case 17:
					num = ((((Unit)(unit)).Type != (EEntityType)2) ? 16 : 26);
					continue;
				case 16:
					num = ((((Unit)(unit)).Type != (EEntityType)3) ? 22 : 19);
					continue;
				case 22:
					if (((Unit)(unit)).Type == (EEntityType)(4))
					{
						num = 10;
						continue;
					}
					goto IL_06aa;
				case 3:
					num = ((((UnitInfo)(unitInfo)).Type == 0) ? 28 : 0);
					continue;
				case 12:
					num12 = num13;
					((Unit)(unit)).RootUnit = (Unit)(unit);
					goto IL_079d;
				case 6:
					num3 = num9;
					goto IL_0773;
				case 21:
					num3 = num4;
					((Unit)(unit)).SetAgainstWinPriority((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					((Unit)(unit)).Position = (unitInfo.Pos);
					((Unit)(unit)).Rotation = (TSQuaternion.LookRotation((unitInfo.Forward)));
					if (num3 != 0)
					{
						num5 = num3;
						num = 15;
						continue;
					}
					goto IL_0773;
				case 24:
				{
					int num15 = num5;
					((Unit)(unit)).Identifier = (string)(unitInfo.Identifier);
					((Unit)(unit)).Group = (unitInfo.Group);
					((Unit)(unit)).TeamCode = (unitInfo.TeamCode);
					((Unit)(unit)).Style = (unitInfo.Style);
					if (unitInfo.RootUnit != null)
					{
						num13 = num15;
						num = 4;
					}
					else
					{
						num13 = num15;
						num = 12;
					}
					continue;
				}
				case 19:
					((Entity)(unit)).AddComponent<SimpleMoveComponent>((((byte)(0))) != 0);
					((Entity)(unit)).AddComponent<PhysicsComponent>((((byte)(0))) != 0);
					((Entity)(unit)).AddComponent<MotionAccumulateComponent>((((byte)(0))) != 0);
					((Entity)(unit)).AddComponent<FSMComponent>((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					((Entity)(unit)).AddComponent<VirtualInputComponent>((((byte)(0))) != 0);
					((Entity)(unit)).AddComponent<ColliderComponent>((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					goto IL_06aa;
				case 23:
					num14 = ((unit != null) ? 1 : 0);
					if (num14 == 0)
					{
						num4 = num14;
						num = 13;
						continue;
					}
					goto IL_0737;
				case 2:
					unit = ((UnitComponent)(unitComponent)).GetFromCache((((UnitInfo)(unitInfo)).ConfigId));
					goto IL_00b0;
				case 13:
					num14 = num4;
					unit = ((UnitComponent)(unitComponent)).Add((((UnitInfo)(unitInfo)).ConfigId));
					goto IL_0737;
				case 9:
					((Entity)(unit)).AddComponent<PuppetOwnerComponent>((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					((Entity)(unit)).GetOrAddComponent<BuffComponent>();
					((Entity)(unit)).AddComponent<PhysicsComponent>((((byte)(0))) != 0);
					((Entity)(unit)).AddComponent<MotionAccumulateComponent>((((byte)(0))) != 0);
					((Entity)(unit)).AddComponent<SimpleMoveComponent>((((byte)(0))) != 0);
					((Entity)(unit)).AddComponent<FSMComponent>((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					((Entity)(unit)).AddComponent<VirtualInputComponent>((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					((Entity)(unit)).GetOrAddComponent<BlackboardComponent>();
					((Entity)(unit)).AddComponent<ColliderComponent>((((byte)(0))) != 0);
					((PassiveSlotComponent)(((Entity)(unit)).GetOrAddComponent<PassiveSlotComponent>())).AddOrGetSlot((EPSkillSlotType)(1));
					goto IL_06aa;
				case 1:
					((Entity)(unit)).GetOrAddComponent<EventDispatcherComponent>();
					((Entity)(unit)).AddComponent<UnitTimeComponent>((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					((Entity)(unit)).GetOrAddComponent<NumericComponent>();
					((Entity)(unit)).AddComponent<TimelineComponent>((((byte)(0))) != 0);
					((Entity)(unit)).AddComponent<SkillComponent>((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					num = ((((Unit)(unit)).Type != (EEntityType)ExprUtility.Xor((-2097817526), (-2097817525))) ? 17 : 9);
					continue;
				case 14:
					((Entity)(currentScene)).AssertLogicDomain((string)("UnitFactory.CreateBasic"));
					unitComponent = ((Entity)(currentScene)).GetComponent<UnitComponent>();
					unit = null;
					if (fromCache)
					{
						num = 2;
						continue;
					}
					goto IL_00b0;
				case 28:
				{
					CUnit cUnit = ((TbCharacter)(((Tables)(((Entity)(currentScene)).BattleTables())).TbCharacter)).GetOrDefault((((UnitInfo)(unitInfo)).ConfigId));
					Unit unit8 = unit;
					if (!(cUnit is CCharacter))
					{
						unit6 = unit8;
						num = 8;
					}
					else
					{
						unit6 = unit8;
						num = 18;
					}
					continue;
				}
				case 27:
					((Unit)(unit7)).Type = (EEntityType)(num11);
					goto IL_01cb;
				case 20:
					num3 = num9;
					((PhysicsComponent)(physicsComponent2)).SetPositionAndRotation((((Unit)(unit)).Position), (((Unit)(unit)).Rotation), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					goto IL_0773;
				case 8:
					unit5 = unit6;
					num10 = 0;
					goto IL_07c7;
				case 18:
					unit5 = unit6;
					num10 = 1;
					goto IL_07c7;
				case 15:
				{
					int num8 = num5;
					PhysicsComponent physicsComponent = ((Entity)(unit)).GetComponent<PhysicsComponent>();
					if (physicsComponent == null)
					{
						physicsComponent2 = physicsComponent;
						num9 = num8;
						num = 6;
					}
					else
					{
						physicsComponent2 = physicsComponent;
						num9 = num8;
						num = 20;
					}
					continue;
				}
				case 10:
					((PassiveSlotComponent)(((Entity)(unit)).GetOrAddComponent<PassiveSlotComponent>())).AddOrGetSlot((EPSkillSlotType)(3));
					((Entity)(unit)).GetOrAddComponent<BuffComponent>();
					goto IL_06aa;
				case 0:
					((Unit)(unit)).Type = (EEntityType)(((UnitInfo)(unitInfo)).Type);
					goto IL_01cb;
				case 25:
					if (num2 == 0)
					{
						num = 3;
						continue;
					}
					goto IL_0ac2;
				case 5:
					skillMgrComponent = ((Entity)(currentScene)).GetComponent<SkillMgrComponent>();
					if (skillMgrComponent != null)
					{
						num = 7;
						continue;
					}
					goto IL_0af0;
				case 7:
					{
						SkillComponent skillComponent = ((Entity)(unit)).GetComponent<SkillComponent>();
						PooledObject<List<int>> pooledObject = ListPool<int>.Get(out *(List<int>*)((UIntPtr)(&list)));
						try
						{
							switch (0)
							{
							default:
							{
								((SkillMgrComponent)(skillMgrComponent)).GetSkillIDs((((Unit)(unit)).ConfigId), (List<int>)(list));
								List<int>.Enumerator enumerator = list.GetEnumerator();
								try
								{
									while (true)
									{
										IL_0860:
										num = 0;
										while (true)
										{
											switch (num)
											{
											case 0:
												if (!enumerator.MoveNext())
												{
													goto end_IL_0839;
												}
												num = 1;
												continue;
											}
											int current = enumerator.Current;
											((SkillComponent)(skillComponent)).AddSkillInfo((current));
											goto IL_0860;
											continue;
											end_IL_0839:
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
								((IDisposable)pooledObject/*cast due to constrained. prefix*/).Dispose();
								break;
							}
						}
						goto IL_0af0;
					}
					IL_0af0:
					num = 4;
					goto IL_08e5;
					IL_0ac2:
					num = 0;
					goto IL_08e5;
					IL_08e5:
					while (true)
					{
						UnitInfo unitInfo2;
						TSVector tSVector;
						UnitInfo unitInfo5;
						TSVector tSVector3;
						UnitInfo unitInfo9;
						TSVector tSVector5;
						UnitInfo unitInfo12;
						Unit unit4;
						object obj;
						UnitInfo unitInfo7;
						int num6;
						switch (num)
						{
						case 11:
							unitInfo2 = unitInfo4;
							tSVector = __TraceHelpers.W_TSVector((tSVector2), (179967861));
							goto IL_0d3c;
						case 1:
							unitInfo5 = unitInfo6;
							tSVector3 = __TraceHelpers.W_TSVector((tSVector4), (ExprUtility.Xor((-288807451), (-521729641))));
							goto IL_0d5c;
						case 9:
							unitInfo8.Group = num7;
							cPuppetFollowInfo = ((TbPuppetFollowInfo)(((Tables)(((Entity)(currentScene)).BattleTables())).TbPuppetFollowInfo)).Get((((CUnit)(cPuppet)).Id), (((Unit)(unit)).ConfigId));
							num = ((cPuppetFollowInfo != null) ? 16 : 13);
							continue;
						case 13:
							Log.LogError((string)("傀儡的跟随信息为空，puppetId={0}，characterId={1}"), (((CUnit)(cPuppet)).Id), (((Unit)(unit)).ConfigId));
							unitInfo9 = unitInfo3;
							tSVector5 = ((Unit)(unit)).Position;
							if (TraceRt.On)
							{
								tSVector6 = tSVector5;
								unitInfo10 = unitInfo9;
								num = 17;
								continue;
							}
							goto IL_0d1c;
						case 17:
							unitInfo9 = unitInfo10;
							tSVector5 = __TraceHelpers.W_TSVector((tSVector6), (38758225));
							goto IL_0d1c;
						case 0:
						{
							((Unit)(unit)).Type;
							_ = 4;
							FSMComponent fSMComponent2 = ((Entity)(unit)).GetComponent<FSMComponent>();
							if (fSMComponent2 == null)
							{
								fSMComponent = fSMComponent2;
								num = 19;
							}
							else
							{
								fSMComponent = fSMComponent2;
								num = 18;
							}
							continue;
						}
						case 8:
							unitInfo12 = unitInfo11;
							unit4 = unit2;
							TraceRt.WO((unit4), (3022838));
							goto IL_0d7c;
						case 10:
							cPuppet = (CPuppet)obj2;
							if (cPuppet != null)
							{
								num = 21;
								continue;
							}
							goto IL_0d8c;
						case 18:
							((FSMComponent)(fSMComponent)).ChangeToNormalFSM();
							goto case 19;
						case 6:
							obj = ((CCharacter)(cCharacter2)).PuppetId_Ref;
							goto IL_0cde;
						case 2:
						{
							CCharacter cCharacter = ((Unit)(unit)).GetConfig<CCharacter>();
							if (cCharacter == null)
							{
								cCharacter2 = cCharacter;
								num = 12;
							}
							else
							{
								cCharacter2 = cCharacter;
								num = 6;
							}
							continue;
						}
						case 3:
							unitInfo5 = unitInfo3;
							tSVector3 = ((Unit)(unit)).Forward;
							if (TraceRt.On)
							{
								tSVector4 = tSVector3;
								unitInfo6 = unitInfo5;
								num = 1;
								continue;
							}
							goto IL_0d5c;
						case 12:
							obj = null;
							goto IL_0cde;
						case 7:
							unitInfo6.Forward = tSVector4;
							unitInfo12 = unitInfo3;
							unit4 = unit;
							if (TraceRt.On)
							{
								unit2 = unit4;
								unitInfo11 = unitInfo12;
								num = 8;
								continue;
							}
							goto IL_0d7c;
						case 14:
							unitInfo10.Pos = tSVector6;
							goto IL_096d;
						case 5:
						{
							unitInfo11.RootUnit = unit2;
							Unit unit3 = UnitFactory.CreateBasic((Scene)(currentScene), (UnitInfo)(unitInfo3), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
							((Unit)(unit3)).FollowUnit = (Unit)(unit);
							((PuppetOwnerComponent)(((Entity)(unit)).GetComponent<PuppetOwnerComponent>())).RegisterPuppet((string)("Def"), (Unit)(unit3));
							goto IL_0d8c;
						}
						case 21:
							unitInfo3 = new UnitInfo();
							((UnitInfo)(unitInfo3)).ConfigId = (((CUnit)(cPuppet)).Id);
							((UnitInfo)(unitInfo3)).Type = (3);
							unitInfo7 = unitInfo3;
							num6 = ((Unit)(unit)).Group;
							if (TraceRt.On)
							{
								num7 = num6;
								unitInfo8 = unitInfo7;
								num = 20;
								continue;
							}
							goto IL_0cfc;
						case 20:
							unitInfo7 = unitInfo8;
							num6 = TraceRt.WI((num7), (4422059));
							goto IL_0cfc;
						case 15:
							unitInfo4.Pos = tSVector2;
							goto IL_096d;
						case 19:
							num = 2;
							continue;
						case 16:
							{
								unitInfo2 = unitInfo3;
								tSVector = (((Unit)(unit)).Position) + ((((Unit)(unit)).Rotation) * (new TSVector(((CPuppetFollowInfo)(cPuppetFollowInfo)).OffsetX, ((CPuppetFollowInfo)(cPuppetFollowInfo)).OffsetY, ((CPuppetFollowInfo)(cPuppetFollowInfo)).OffsetZ)));
								if (TraceRt.On)
								{
									tSVector2 = tSVector;
									unitInfo4 = unitInfo2;
									num = 11;
									continue;
								}
								goto IL_0d3c;
							}
							IL_0cfc:
							num7 = num6;
							unitInfo8 = unitInfo7;
							num = 9;
							continue;
							IL_096d:
							num = 3;
							continue;
							IL_0d5c:
							tSVector4 = tSVector3;
							unitInfo6 = unitInfo5;
							num = 7;
							continue;
							IL_0d1c:
							tSVector6 = tSVector5;
							unitInfo10 = unitInfo9;
							num = 14;
							continue;
							IL_0cde:
							obj2 = obj;
							num = 10;
							continue;
							IL_0d8c:
							return unit;
							IL_0d7c:
							unit2 = unit4;
							unitInfo11 = unitInfo12;
							num = 5;
							continue;
							IL_0d3c:
							tSVector2 = tSVector;
							unitInfo4 = unitInfo2;
							num = 15;
							continue;
						}
						break;
					}
					((Unit)(unit)).EmitViewCreated();
					goto IL_0ac2;
					IL_06aa:
					num = 5;
					continue;
					IL_0773:
					num5 = num3;
					num = 24;
					continue;
					IL_07c7:
					num11 = num10;
					unit7 = unit5;
					num = 27;
					continue;
					IL_01cb:
					num = 1;
					continue;
					IL_00b0:
					num = 23;
					continue;
					IL_079d:
					num2 = num12;
					num = 25;
					continue;
					IL_0737:
					num4 = num14;
					num = 21;
					continue;
				}
				break;
			}
			TraceRt.E1((ExprUtility.Add((-642211433), (806759197))), (fromCache ? 1 : 0));
			goto IL_06df;
		}

		public static void SetupForBattle(Scene currentScene, Unit unit, UnitInfo unitInfo = null)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_000b;
			}
			goto IL_00c7;
			IL_00c7:
			num = 6;
			goto IL_000b;
			IL_000b:
			AttackComponent attackComponent6 = default;
			AttackComponent attackComponent7 = default;
			PuppetOwnerComponent puppetOwnerComponent = default;
			AttackComponent attackComponent3 = default;
			AttackComponent attackComponent = default;
			int num2 = default;
			while (true)
			{
				AttackComponent attackComponent4;
				AttackComponent attackComponent2;
				int num3;
				switch (num)
				{
				case 14:
					attackComponent4 = attackComponent6;
					attackComponent2 = attackComponent7;
					num3 = unitInfo.CreateTurn;
					goto IL_031d;
				case 18:
					if (((Entity)(unit)).GetComponent<AttackComponent>() == null)
					{
						num = 12;
						continue;
					}
					goto IL_0087;
				case 15:
					puppetOwnerComponent = ((Entity)(unit)).GetComponent<PuppetOwnerComponent>();
					if (puppetOwnerComponent != null)
					{
						num = 7;
						continue;
					}
					return;
				case 3:
					if (((Entity)(unit)).GetComponent<HurtComponent>() == null)
					{
						num = 8;
						continue;
					}
					goto IL_0087;
				case 8:
					((Entity)(unit)).AddComponent<HurtComponent>((((byte)(0))) != 0);
					goto IL_0087;
				case 1:
					if (((Unit)(unit)).Type != (EEntityType)ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 11;
						continue;
					}
					goto IL_011c;
				case 6:
					if (unit != null)
					{
						num = 10;
						continue;
					}
					return;
				case 10:
					if (((Entity)(unit)).IsDisposed)
					{
						return;
					}
					num = 1;
					continue;
				case 4:
					if (((Unit)(unit)).Type == (EEntityType)2)
					{
						num = 18;
						continue;
					}
					goto IL_0087;
				case 19:
					if (((Unit)(unit)).Type != (EEntityType)(1))
					{
						num = 13;
						continue;
					}
					goto IL_01a2;
				case 17:
					if (((Entity)(unit)).GetComponent<AttackComponent>() == null)
					{
						num = 5;
						continue;
					}
					goto IL_0256;
				case 12:
				{
					AttackComponent attackComponent8 = ((Entity)(unit)).AddComponent<AttackComponent>((((byte)(0))) != 0);
					if (unitInfo == null)
					{
						attackComponent7 = attackComponent8;
						attackComponent6 = attackComponent8;
						num = 9;
					}
					else
					{
						attackComponent7 = attackComponent8;
						attackComponent6 = attackComponent8;
						num = 14;
					}
					continue;
				}
				case 9:
					attackComponent4 = attackComponent6;
					attackComponent2 = attackComponent7;
					num3 = 0;
					goto IL_031d;
				case 16:
					((Entity)(unit)).AddComponent<BuffViewComponent>((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					goto IL_011c;
				case 2:
				{
					AttackComponent attackComponent5 = attackComponent3;
					((AttackComponent)(attackComponent)).Turn = (num2);
					((AttackComponent)(attackComponent5)).AttackResult = (EAttackResult)(0);
					goto IL_0087;
				}
				case 5:
					((Entity)(unit)).AddComponent<AttackComponent>((((byte)(0))) != 0);
					goto IL_0256;
				case 13:
					if (((Unit)(unit)).Type != (EEntityType)3)
					{
						num = 4;
						continue;
					}
					goto IL_01a2;
				case 11:
					if (((Entity)(unit)).GetComponent<BuffViewComponent>() == null)
					{
						num = 16;
						continue;
					}
					goto IL_011c;
				case 7:
					{
						Dictionary<string, PuppetInfo>.ValueCollection.Enumerator enumerator = ((PuppetOwnerComponent)(puppetOwnerComponent)).PuppetDic.Values.GetEnumerator();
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
									}
									break;
								}
								PuppetInfo current = enumerator.Current;
								UnitFactory.SetupForBattle((Scene)(currentScene), (Unit)(current.puppet), (UnitInfo)(null));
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
					IL_031d:
					num2 = num3;
					attackComponent = attackComponent2;
					attackComponent3 = attackComponent4;
					num = 2;
					continue;
					IL_011c:
					num = 19;
					continue;
					IL_0256:
					num = 3;
					continue;
					IL_0087:
					num = 15;
					continue;
					IL_01a2:
					num = 17;
					continue;
				}
				break;
			}
			TraceRt.E0((148298996));
			goto IL_00c7;
		}
	}
}
