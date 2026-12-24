namespace VGame.Battle.Function
{
	public static class BattleUtil
	{
		public static Unit GetEnemyTarget(Unit myUnit)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_005b;
			IL_005b:
			num = 1;
			goto IL_0008;
			IL_0008:
			TeamEntity teamEntity = default;
			while (true)
			{
				switch (num)
				{
				case 1:
				{
					TeamEntity teamEntity2 = ((BattleScriptComponent)(((Entity)(((Entity)(myUnit)).Domain)).GetComponent<BattleScriptComponent>())).GetOtherTeam((Unit)(myUnit));
					if (teamEntity2 == null)
					{
						teamEntity = teamEntity2;
						num = 2;
					}
					else
					{
						teamEntity = teamEntity2;
						num = 3;
					}
					continue;
				}
				case 2:
					return null;
				case 3:
					return ((TeamEntity)(teamEntity)).GetCurMainMember();
				}
				break;
			}
			TraceRt.E0((534169591));
			goto IL_005b;
		}

		public unsafe static void RotationCorrection(Unit unit, AT_RotationCorrection.ERotateTarget rotateTargetType = AT_RotationCorrection.ERotateTarget.Self, int angleLimit = 180, int frames = 0, bool invert = false, bool bHurt = false)
		{
			int num;
			if (TraceRt.On)
			{
				num = 15;
				goto IL_000c;
			}
			goto IL_01c3;
			IL_01c3:
			num = 6;
			goto IL_000c;
			IL_000c:
			Unit unit3 = default;
			Unit unit4 = default;
			Unit unit2 = default;
			BattleScriptComponent battleScriptComponent = default;
			object obj = default;
			TSVector tSVector3 = default;
			TSQuaternion tSQuaternion = default;
			TeamEntity teamEntity2 = default;
			TSVector tSVector = default;
			while (true)
			{
				object obj2;
				TSVector tSVector2;
				switch (num)
				{
				case 1:
					obj2 = null;
					goto IL_0361;
				case 3:
					unit3 = null;
					unit4 = null;
					num = ((rotateTargetType == AT_RotationCorrection.ERotateTarget.Self) ? 0 : 11);
					continue;
				case 0:
					unit3 = unit;
					unit4 = unit2;
					goto IL_012c;
				case 11:
					unit3 = unit2;
					unit4 = unit;
					goto IL_012c;
				case 6:
					battleScriptComponent = ((Entity)(((Entity)(unit)).Domain)).GetComponent<BattleScriptComponent>();
					if (battleScriptComponent == null)
					{
						return;
					}
					num = 14;
					continue;
				case 7:
					unit2 = (Unit)obj;
					goto IL_00c8;
				case 10:
					unit2 = ((HurtComponent)(((Entity)(unit)).GetComponent<HurtComponent>())).GetLastAtker();
					goto IL_00ab;
				case 9:
					tSVector3 = (((Unit)(unit4)).Position) - (((Unit)(unit3)).Position);
					tSVector3.y = (0);
					((TSVector*)((nint)(&tSVector3)))->Normalize();
					if ((TSVector.Angle((((Unit)(unit3)).Forward), (tSVector3))) <= ((angleLimit)))
					{
						if (!invert)
						{
							tSVector2 = tSVector3;
							goto IL_036f;
						}
						num = 2;
						continue;
					}
					return;
				case 5:
					((SimpleMoveComponent)(((Entity)(unit3)).GetComponent<SimpleMoveComponent>())).SetTargetRotation(((tSQuaternion) * (TSVector.forward)), (((frames)) * (((Entity)(unit3)).BattleFixedDeltaTime())));
					return;
				case 2:
					tSVector2 = ((-1)) * (tSVector3);
					goto IL_036f;
				case 13:
					obj2 = ((TeamEntity)(teamEntity2)).GetCurMainMember();
					goto IL_0361;
				case 14:
					unit2 = null;
					if (bHurt)
					{
						num = 10;
						continue;
					}
					goto IL_00ab;
				case 12:
					((PhysicsComponent)(((Entity)(unit3)).GetComponent<PhysicsComponent>())).SetRotation((tSQuaternion), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					((SimpleMoveComponent)(((Entity)(unit3)).GetComponent<SimpleMoveComponent>())).SetTargetRotation(((tSQuaternion) * (TSVector.forward)), ((0)));
					return;
				case 8:
				{
					TeamEntity teamEntity = ((BattleScriptComponent)(battleScriptComponent)).GetOtherTeam((Unit)(unit));
					if (teamEntity == null)
					{
						teamEntity2 = teamEntity;
						num = 1;
					}
					else
					{
						teamEntity2 = teamEntity;
						num = 13;
					}
					continue;
				}
				case 4:
					{
						tSQuaternion = TSQuaternion.LookRotation((tSVector), (TSVector.up));
						num = ((frames <= 0) ? 12 : 5);
						continue;
					}
					IL_00c8:
					num = 3;
					continue;
					IL_012c:
					if (unit3 != null && unit4 != null)
					{
						num = 9;
						continue;
					}
					return;
					IL_036f:
					tSVector = tSVector2;
					num = 4;
					continue;
					IL_00ab:
					if (unit2 == null)
					{
						num = 8;
						continue;
					}
					goto IL_00c8;
					IL_0361:
					obj = obj2;
					num = 7;
					continue;
				}
				break;
			}
			TraceRt.E4((438263165), (angleLimit), (frames), (invert ? 1 : 0), (bHurt ? 1 : 0));
			goto IL_01c3;
		}

		public static void BattleEvent(Unit unit, EStateTag state, bool begin)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0048;
			IL_0048:
			num = 1;
			goto IL_0008;
			IL_0008:
			BattleScriptComponent battleScriptComponent = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					((BattleScriptComponent)(battleScriptComponent)).SetTLState((Unit)(unit), (EStateTag)((int)state), ((begin ? ((byte)1) : ((byte)0))) != 0);
					return;
				case 1:
					num = ((((Unit)(unit)).Type == (EEntityType)3) ? 3 : 4);
					continue;
				case 4:
					battleScriptComponent = ((Entity)(((Entity)(unit)).Domain)).GetComponent<BattleScriptComponent>();
					if (battleScriptComponent != null)
					{
						num = 2;
						continue;
					}
					return;
				case 3:
					((PuppetOwnerComponent)(((Entity)(((Unit)(unit)).RootUnit)).GetComponent<PuppetOwnerComponent>())).SetPuppetState((Unit)(unit), (EStateTag)((int)state), ((begin ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
				break;
			}
			TraceRt.E1((190707155), (begin ? 1 : 0));
			goto IL_0048;
		}

		public static void SetAttackRecovery(this Unit unit, bool begin)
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
				BattleUtil.BattleEvent((Unit)(unit), (EStateTag)(1), ((begin ? ((byte)1) : ((byte)0))) != 0);
				BattleUtil.BattleEvent((Unit)(unit), (EStateTag)(29), ((begin ? ((byte)1) : ((byte)0))) != 0);
				return;
			}
			TraceRt.E1((125972046), (begin ? 1 : 0));
			goto IL_0032;
		}

		public static void SetDefRecovery(this Unit unit, bool begin)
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
				BattleUtil.BattleEvent((Unit)(unit), (EStateTag)(ExprUtility.Add((2018297415), (-2018297411))), ((begin ? ((byte)1) : ((byte)0))) != 0);
				BattleUtil.BattleEvent((Unit)(unit), (EStateTag)(29), ((begin ? ((byte)1) : ((byte)0))) != 0);
				return;
			}
			TraceRt.E1((0xAC219EE ^ 30176747), (begin ? 1 : 0));
			goto IL_0039;
		}

		public static bool CheckRecovery(this TeamEntity team)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0009;
			}
			goto IL_0043;
			IL_0043:
			num = 1;
			goto IL_0009;
			IL_0009:
			switch (num)
			{
			case 1:
			{
				BattleScriptComponent battleScriptComponent = ((Entity)(((Entity)(team)).Domain)).GetComponent<BattleScriptComponent>();
				List<Unit>.Enumerator enumerator = ((UnitComponent)(((Entity)(((Entity)(team)).CurrentScene())).GetComponent<UnitComponent>())).GetActiveUnits().GetEnumerator();
				try
				{
					Unit current = default;
					int tag = default;
					while (true)
					{
						IL_01b2:
						num = 8;
						while (true)
						{
							switch (num)
							{
							case 3:
								if (((Unit)(current)).Group == ((TeamEntity)(team)).TeamId)
								{
									num = 9;
									continue;
								}
								break;
							case 6:
								if (((Unit)(current)).Type != (EEntityType)3)
								{
									break;
								}
								goto IL_00f7;
							case 8:
								if (enumerator.MoveNext())
								{
									num = 0;
									continue;
								}
								goto end_IL_0094;
							case 1:
								if (tag != 2)
								{
									num = 2;
									continue;
								}
								break;
							default:
								current = enumerator.Current;
								if (((Unit)(current)).Type != (EEntityType)(1))
								{
									num = 6;
									continue;
								}
								goto IL_00f7;
							case 9:
								if (((TeamEntity)(team)).IsInSkillOwner((Unit)(current)))
								{
									num = 5;
									continue;
								}
								break;
							case 4:
								return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							case 5:
								if (!((BattleScriptComponent)(battleScriptComponent)).IsInState((Unit)(current), (EStateTag)(29)))
								{
									num = 7;
									continue;
								}
								break;
							case 7:
								tag = ((FSM)(((FSMComponent)(((Entity)(current)).GetComponent<FSMComponent>())).Fsm)).currentState.tag;
								if (tag != (1))
								{
									num = 1;
									continue;
								}
								break;
							case 2:
								{
									if (!((HashSet<EInputKey>)(((SkillComponent)(((Entity)(current)).GetComponent<SkillComponent>())).AbortInput)).Contains((EInputKey)(18)))
									{
										num = 4;
										continue;
									}
									break;
								}
								IL_00f7:
								num = 3;
								continue;
							}
							goto IL_01b2;
							continue;
							end_IL_0094:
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
					_ => (byte)(1) != 0, 
				};
			}
			}
			TraceRt.E0((85432049));
			goto IL_0043;
		}

		public static void RoundEnd(Unit unit)
		{
			int num;
			if (TraceRt.On)
			{
				num = 8;
				goto IL_0009;
			}
			goto IL_0167;
			IL_0167:
			num = 10;
			goto IL_0009;
			IL_0009:
			Unit unit2 = default;
			TeamEntity teamEntity = default;
			BattleTurnInfo battleTurnInfo = default;
			BattleScriptComponent battleScriptComponent = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					unit2 = ((TeamEntity)(teamEntity)).GetCurMainMember();
					battleTurnInfo = ((BattleScriptComponent)(battleScriptComponent)).GetTurnInfo();
					if (battleTurnInfo == null)
					{
						return;
					}
					num = 9;
					continue;
				case 2:
					if (((BattleScriptComponent)(battleScriptComponent)).IsInBattle())
					{
						num = 0;
						continue;
					}
					return;
				case 7:
					battleScriptComponent = ((Entity)(((Entity)(unit)).Domain)).GetComponent<BattleScriptComponent>();
					if (battleScriptComponent != null)
					{
						num = 2;
						continue;
					}
					return;
				case 5:
					unit2 = battleTurnInfo.PerformAtker;
					goto IL_0101;
				case 10:
					if (unit != null)
					{
						num = 4;
						continue;
					}
					return;
				case 11:
					if (!((TeamEntity)(teamEntity)).bHasRestInput)
					{
						goto IL_0063;
					}
					return;
				case 9:
					if (((BattleTurnInfo)(battleTurnInfo)).bPerform)
					{
						num = 5;
						continue;
					}
					goto IL_0101;
				case 1:
					((TeamEntity)(teamEntity)).RemoveSkillOwner((Unit)(unit), (((byte)(1))) != 0);
					return;
				case 3:
					if (unit2 == unit)
					{
						num = 11;
						continue;
					}
					goto IL_0063;
				case 0:
				{
					teamEntity = ((TeamComponent)(((Entity)(((Entity)(unit)).Domain)).GetComponent<TeamComponent>())).GetTeamByUnit((Unit)(unit));
					int num2 = ((BattleScriptComponent)(battleScriptComponent)).GetCurTurn();
					if (((TeamEntity)(teamEntity)).atkTurn == num2)
					{
						num = 6;
						continue;
					}
					return;
				}
				case 4:
					{
						if (((Entity)(unit)).Domain != null)
						{
							num = 7;
							continue;
						}
						return;
					}
					IL_0101:
					num = 3;
					continue;
					IL_0063:
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((510060965));
			goto IL_0167;
		}

		public static void AttackEnd(Unit unit)
		{
			int num;
			if (TraceRt.On)
			{
				num = 11;
				goto IL_000c;
			}
			goto IL_004e;
			IL_004e:
			num = 3;
			goto IL_000c;
			IL_000c:
			TeamEntity teamEntity = default;
			SkillComponent skillComponent = default;
			BattleScriptComponent battleScriptComponent = default;
			Unit unit2 = default;
			BattleTurnInfo battleTurnInfo = default;
			while (true)
			{
				switch (num)
				{
				case 8:
					if (!((TeamEntity)(teamEntity)).bHasRestInput)
					{
						goto IL_0069;
					}
					return;
				case 3:
					skillComponent = ((Entity)(unit)).GetComponent<SkillComponent>();
					if (skillComponent != null)
					{
						num = 10;
						continue;
					}
					goto IL_01a6;
				case 5:
					if (((BattleScriptComponent)(battleScriptComponent)).IsInBattle())
					{
						num = 7;
						continue;
					}
					return;
				case 0:
					((TeamEntity)(teamEntity)).RemoveSkillOwner((Unit)(unit), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					return;
				case 7:
				{
					teamEntity = ((TeamComponent)(((Entity)(((Entity)(unit)).Domain)).GetComponent<TeamComponent>())).GetTeamByUnit((Unit)(unit));
					int num2 = ((BattleScriptComponent)(battleScriptComponent)).GetCurTurn();
					if (((TeamEntity)(teamEntity)).atkTurn == num2)
					{
						num = 1;
						continue;
					}
					return;
				}
				case 4:
					unit2 = battleTurnInfo.PerformAtker;
					goto IL_01d6;
				case 9:
					if (((BattleTurnInfo)(battleTurnInfo)).bPerform)
					{
						num = 4;
						continue;
					}
					goto IL_01d6;
				case 6:
					if (unit2 == unit)
					{
						num = 8;
						continue;
					}
					goto IL_0069;
				case 1:
					unit2 = ((TeamEntity)(teamEntity)).GetCurMainMember();
					battleTurnInfo = ((BattleScriptComponent)(battleScriptComponent)).GetTurnInfo();
					if (battleTurnInfo != null)
					{
						num = 9;
						continue;
					}
					return;
				case 10:
					((SkillComponent)(skillComponent)).CurMoveSkillType = (EMoveSkillType)(0);
					goto IL_01a6;
				case 2:
					{
						battleScriptComponent = ((Entity)(((Entity)(unit)).Domain)).GetComponent<BattleScriptComponent>();
						if (battleScriptComponent != null)
						{
							num = 5;
							continue;
						}
						return;
					}
					IL_0069:
					num = 0;
					continue;
					IL_01d6:
					num = 6;
					continue;
					IL_01a6:
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E0((494394945));
			goto IL_004e;
		}

		public static bool CanAttack(Unit unit)
		{
			int num = 6;
			BattleScriptComponent battleScriptComponent = default;
			TeamEntity teamEntity = default;
			BattleTurnInfo battleTurnInfo = default;
			while (true)
			{
				switch (num)
				{
				case 8:
					if (((BattleScriptComponent)(battleScriptComponent)).IsInBattle())
					{
						num = 7;
						break;
					}
					goto IL_014b;
				case 4:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 7:
					teamEntity = ((TeamComponent)(((Entity)(((Entity)(unit)).Domain)).GetComponent<TeamComponent>())).GetTeamByUnit((Unit)(unit));
					num = ((teamEntity != null) ? 1 : 4);
					break;
				default:
					battleScriptComponent = ((Entity)(((Entity)(unit)).Domain)).GetComponent<BattleScriptComponent>();
					if (battleScriptComponent != null)
					{
						num = 8;
						break;
					}
					goto IL_014b;
				case 3:
					return (byte)(0) != 0;
				case 5:
					return (byte)(1) != 0;
				case 1:
					num = (((TeamEntity)(teamEntity)).IsInSkillOwner((Unit)(unit)) ? 5 : 0);
					break;
				case 9:
					return battleTurnInfo.AttackerTeamID == ((TeamEntity)(teamEntity)).TeamId;
				case 0:
					battleTurnInfo = ((BattleScriptComponent)(battleScriptComponent)).GetTurnInfo();
					num = ((battleTurnInfo == null) ? 3 : 9);
					break;
				case 2:
					{
						return battleScriptComponent != null;
					}
					IL_014b:
					num = 2;
					break;
				}
			}
		}

		public unsafe static int GetSkillIDFromTemplate(Unit unit, int templateID)
		{
			int num;
			if (TraceRt.On)
			{
				num = 6;
				goto IL_000c;
			}
			goto IL_034b;
			IL_034b:
			num = 2;
			goto IL_000c;
			IL_000c:
			CVKeySkill cVKeySkill = default;
			EInputKey eInputKey = default;
			bool flag = default;
			SInputValue sInputValue2 = default;
			VirtualInputComponent virtualInputComponent = default;
			SInputValue sInputValue = default;
			FSMComponent fSMComponent = default;
			CVKeyTemplate cVKeyTemplate = default;
			int num2 = default;
			CBonusScene cBonusScene = default;
			while (true)
			{
				switch (num)
				{
				case 14:
				{
					if (!((CVKeySkill)(cVKeySkill)).SkillMap.TryGetValue(eInputKey, out var value))
					{
						num = 7;
						continue;
					}
					return value;
				}
				case 16:
					num = ((eInputKey != (EInputKey)(35)) ? 15 : 20);
					continue;
				case 7:
					return 0;
				case 19:
					flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					goto IL_01b2;
				case 4:
					if ((((TSVector*)((nint)(&sInputValue2.Vector3Value)))->sqrMagnitude) > (FP.EN4))
					{
						num = 19;
						continue;
					}
					goto IL_01b2;
				case 12:
					if (((VirtualInputComponent)(virtualInputComponent)).TryGetInputValue((EInputKey)((int)eInputKey), out *(SInputValue*)((UIntPtr)(&sInputValue))))
					{
						num = 11;
						continue;
					}
					goto IL_0137;
				case 13:
					if (!((FSMComponent)(fSMComponent)).HasManualCondition((EInputKey)((int)eInputKey)))
					{
						goto IL_01b2;
					}
					goto IL_0327;
				case 0:
					virtualInputComponent = ((Entity)(unit)).GetComponent<VirtualInputComponent>();
					fSMComponent = ((Entity)(unit)).GetComponent<FSMComponent>();
					cVKeyTemplate = ((TbVKeyTemplate)(((Tables)(CfgManager.tables)).TbVKeyTemplate)).GetOrDefault((templateID));
					if (cVKeyTemplate != null)
					{
						num = 10;
						continue;
					}
					goto IL_03c8;
				case 18:
					eInputKey = ((CVKeyTemplate)(cVKeyTemplate)).VkeyElements[num2];
					flag = (byte)(0) != 0;
					num = ((eInputKey == (EInputKey)18) ? 8 : 12);
					continue;
				case 11:
					if (!sInputValue.BoolValue)
					{
						goto IL_0137;
					}
					goto IL_0327;
				case 3:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_01cd;
				case 10:
					num2 = 0;
					goto IL_01cd;
				case 9:
					flag = (byte)(1) != 0;
					goto IL_01b2;
				case 20:
				{
					TeamEntity teamEntity = ((TeamComponent)(((Entity)(((Entity)(unit)).CurrentScene())).GetComponent<TeamComponent>())).GetTeamByUnit((Unit)(unit));
					cBonusScene = ((TbBonusScene)(((Tables)(CfgManager.tables)).TbBonusScene)).GetOrDefault((((TeamEntity)(teamEntity)).BonusSceneId));
					if (cBonusScene != null)
					{
						num = 1;
						continue;
					}
					goto IL_0118;
				}
				case 5:
					Log.Error((string)(ZString.Format((string)("未命中模板{0}中任何按键"), (templateID))));
					return 0;
				case 15:
					cVKeySkill = ((TbVKeySkill)(((Tables)(CfgManager.tables)).TbVKeySkill)).GetOrDefault((((Unit)(unit)).ConfigId));
					if (cVKeySkill != null)
					{
						num = 14;
						continue;
					}
					goto IL_0118;
				case 21:
					if (num2 < ((CVKeyTemplate)(cVKeyTemplate)).VkeyElements.Length)
					{
						num = 18;
						continue;
					}
					goto IL_03c8;
				case 1:
					return ((CBonusScene)(cBonusScene)).SkillID;
				case 8:
					if (((VirtualInputComponent)(virtualInputComponent)).TryGetInputValue((EInputKey)(18), out *(SInputValue*)((UIntPtr)(&sInputValue2))))
					{
						num = 4;
						continue;
					}
					goto IL_01b2;
				case 2:
					if (unit != null)
					{
						num = 0;
						continue;
					}
					goto IL_03c8;
				case 17:
					{
						Log.Error((string)(ZString.Format((string)("未命中模板{0}中任何按键"), (templateID))));
						return ExprUtility.Multiply((-1691519837), (0));
					}
					IL_0137:
					num = 13;
					continue;
					IL_0118:
					num = 5;
					continue;
					IL_01cd:
					num = 21;
					continue;
					IL_01b2:
					num = (flag ? 16 : 3);
					continue;
					IL_03c8:
					num = 17;
					continue;
					IL_0327:
					num = 9;
					continue;
				}
				break;
			}
			TraceRt.E1((350253077), (templateID));
			goto IL_034b;
		}

		public static void BuildBaseAttr(BattleCharacterConf presetConf, NumericComponent numericComp)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0018;
			IL_0018:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
			{
				CCharacter cCharacter = ((TbCharacter)(((Tables)(CfgManager.tables)).TbCharacter)).GetCharacterById((presetConf.Info.VTypeID));
				((NumericComponent)(numericComp)).InitCharacterTemplate((CCharacterNumeric)(((TbCharacterNumeric)(((Tables)(CfgManager.tables)).TbCharacterNumeric)).Get((((CCharacter)(cCharacter)).NumericTemplate), (presetConf.Info.Level))), (BattleCharacterConf)(presetConf), (((byte)(1))) != 0);
				return;
			}
			}
			TraceRt.E0((342032978));
			goto IL_0018;
		}

		public static void AppendCharacterNumeric(BattleCharacterConf presetConf, NumericComponent numericComp)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0018;
			IL_0018:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
				((NumericComponent)(numericComp)).AppendCharacterNumeric((BattleCharacterConf)(presetConf));
				return;
			}
			TraceRt.E0((59190262));
			goto IL_0018;
		}

		public static void BuildAttr(BattleCharacterConf presetConf, NumericComponent numericComp)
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
			{
				CCharacter cCharacter = ((TbCharacter)(((Tables)(CfgManager.tables)).TbCharacter)).GetCharacterById((presetConf.Info.VTypeID));
				((NumericComponent)(numericComp)).InitCharacterTemplate((CCharacterNumeric)(((TbCharacterNumeric)(((Tables)(CfgManager.tables)).TbCharacterNumeric)).Get((((CCharacter)(cCharacter)).NumericTemplate), (presetConf.Info.Level))), (BattleCharacterConf)(presetConf), (((byte)(0))) != 0);
				return;
			}
			}
			TraceRt.E0((318551967));
			goto IL_0040;
		}

		public static void ChangeMaterial2P(Scene curScene, Unit unit, bool is2P)
		{
			int num;
			if (TraceRt.On)
			{
				num = 5;
				goto IL_0009;
			}
			goto IL_0064;
			IL_0064:
			num = 1;
			goto IL_0009;
			IL_0009:
			EventSystem eventSystem7 = default;
			Scene scene5 = default;
			ref Evt_ChangeEnemyMat reference4 = default;
			EventSystem eventSystem8 = default;
			Scene scene6 = default;
			ref Evt_ChangeEnemyMat reference5 = default;
			int unitId2 = default;
			Evt_ChangeEnemyMat evt_ChangeEnemyMat = default;
			PuppetOwnerComponent puppetOwnerComponent = default;
			EventSystem eventSystem2 = default;
			Scene scene = default;
			ref Evt_ChangeEnemyMat reference = default;
			Unit puppet = default;
			int unitId = default;
			ref Evt_ChangeEnemyMat reference3 = default;
			Scene scene3 = default;
			EventSystem eventSystem4 = default;
			while (true)
			{
				EventSystem eventSystem9;
				Scene scene7;
				ref Evt_ChangeEnemyMat reference6;
				int num3;
				switch (num)
				{
				case 4:
					eventSystem9 = eventSystem7;
					scene7 = scene5;
					reference6 = ref reference4;
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0105;
				case 2:
				{
					EventSystem eventSystem10 = eventSystem8;
					Scene scene8 = scene6;
					reference5.UnitId = unitId2;
					evt_ChangeEnemyMat.IsEnemy = is2P;
					((EventSystem)(eventSystem10)).Publish((Scene)(scene8), (evt_ChangeEnemyMat));
					puppetOwnerComponent = ((Entity)(unit)).GetComponent<PuppetOwnerComponent>();
					if (puppetOwnerComponent != null)
					{
						num = 0;
						continue;
					}
					return;
				}
				case 3:
					eventSystem9 = eventSystem7;
					scene7 = scene5;
					reference6 = ref reference4;
					num3 = ((Unit)(unit)).LogicId;
					goto IL_0105;
				case 1:
				{
					EventSystem eventSystem6 = Singleton<EventSystem>.Instance;
					evt_ChangeEnemyMat = default;
					if (unit == null)
					{
						reference4 = ref evt_ChangeEnemyMat;
						scene5 = curScene;
						eventSystem7 = eventSystem6;
						num = 4;
					}
					else
					{
						reference4 = ref evt_ChangeEnemyMat;
						scene5 = curScene;
						eventSystem7 = eventSystem6;
						num = 3;
					}
					continue;
				}
				case 0:
					{
						Dictionary<string, PuppetInfo>.Enumerator enumerator = ((PuppetOwnerComponent)(puppetOwnerComponent)).PuppetDic.GetEnumerator();
						try
						{
							while (true)
							{
								num = 4;
								while (true)
								{
									EventSystem eventSystem3;
									Scene scene2;
									ref Evt_ChangeEnemyMat reference2;
									int num2;
									switch (num)
									{
									case 2:
										eventSystem3 = eventSystem2;
										scene2 = scene;
										reference2 = ref reference;
										num2 = 0;
										break;
									case 4:
										if (!enumerator.MoveNext())
										{
											return;
										}
										num = 1;
										continue;
									case 0:
										eventSystem3 = eventSystem2;
										scene2 = scene;
										reference2 = ref reference;
										num2 = ((Unit)(puppet)).LogicId;
										break;
									default:
									{
										puppet = enumerator.Current.Value.puppet;
										EventSystem eventSystem = Singleton<EventSystem>.Instance;
										evt_ChangeEnemyMat = default;
										if (puppet == null)
										{
											reference = ref evt_ChangeEnemyMat;
											scene = curScene;
											eventSystem2 = eventSystem;
											num = 2;
										}
										else
										{
											reference = ref evt_ChangeEnemyMat;
											scene = curScene;
											eventSystem2 = eventSystem;
											num = 0;
										}
										continue;
									}
									case 3:
										goto end_IL_0133;
									}
									unitId = num2;
									reference3 = ref reference2;
									scene3 = scene2;
									eventSystem4 = eventSystem3;
									num = 3;
									continue;
									end_IL_0133:
									break;
								}
								EventSystem eventSystem5 = eventSystem4;
								Scene scene4 = scene3;
								reference3.UnitId = unitId;
								evt_ChangeEnemyMat.IsEnemy = is2P;
								((EventSystem)(eventSystem5)).Publish((Scene)(scene4), (evt_ChangeEnemyMat));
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
					IL_0105:
					unitId2 = num3;
					reference5 = ref reference6;
					scene6 = scene7;
					eventSystem8 = eventSystem9;
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E1((64281303), (is2P ? 1 : 0));
			goto IL_0064;
		}

		public static void ForceTickFrame(Unit unit)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_00e0;
			IL_00e0:
			num = 2;
			goto IL_0008;
			IL_0008:
			PhysicsComponent physicsComponent2 = default;
			FP fP = default;
			FSMComponent fSMComponent = default;
			MotionAccumulateComponent motionAccumulateComponent = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					((PhysicsComponent)(physicsComponent2)).EnterFrame((fP));
					goto case 6;
				case 0:
					((FSMComponent)(fSMComponent)).EnterFrame((fP));
					goto IL_0069;
				case 6:
					num = 8;
					continue;
				case 7:
					num = 4;
					continue;
				case 9:
				{
					((TimelineComponent)(((Entity)(unit)).GetComponent<TimelineComponent>())).PreEnterFrame((fP));
					MotionAccumulateComponent motionAccumulateComponent2 = ((Entity)(unit)).GetComponent<MotionAccumulateComponent>();
					if (motionAccumulateComponent2 == null)
					{
						motionAccumulateComponent = motionAccumulateComponent2;
						num = 7;
					}
					else
					{
						motionAccumulateComponent = motionAccumulateComponent2;
						num = 5;
					}
					continue;
				}
				case 4:
				{
					PhysicsComponent physicsComponent = ((Entity)(unit)).GetComponent<PhysicsComponent>();
					if (physicsComponent == null)
					{
						physicsComponent2 = physicsComponent;
						num = 6;
					}
					else
					{
						physicsComponent2 = physicsComponent;
						num = 3;
					}
					continue;
				}
				case 2:
					((Unit)(unit)).InForceTick = (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0;
					fP = ((Entity)(unit)).BattleFixedDeltaTime();
					fSMComponent = ((Entity)(unit)).GetComponent<FSMComponent>();
					if (fSMComponent != null)
					{
						num = 0;
						continue;
					}
					goto IL_0069;
				case 5:
					((MotionAccumulateComponent)(motionAccumulateComponent)).EnterFrame((fP));
					goto case 7;
				case 8:
					{
						((SkillComponent)(((Entity)(unit)).GetComponent<SkillComponent>())).EnterFrame((fP));
						((TimelineComponent)(((Entity)(unit)).GetComponent<TimelineComponent>())).EnterFrame((fP));
						((Unit)(unit)).InForceTick = (((byte)(0))) != 0;
						return;
					}
					IL_0069:
					num = 9;
					continue;
				}
				break;
			}
			TraceRt.E0((323508991));
			goto IL_00e0;
		}

		public static ulong GenerateOpeningHash(BattlePlayerComponent player)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0009;
			}
			goto IL_0023;
			IL_0023:
			num = 0;
			goto IL_0009;
			IL_0009:
			switch (num)
			{
			case 0:
			{
				BattleScriptComponent battleScriptComponent = ((Entity)(player)).GetBattleScriptComponent();
				ulong num2 = BattleUtil.MixHash((BattleUtil.GenerateCanonicalHash((BattlePlayerComponent)(player))), (((BattleStateComponent)(((BattleScriptComponent)(battleScriptComponent)).GetBattleStateComp())).Seed));
				List<TeamEntity>.Enumerator enumerator = ((BattleScriptComponent)(battleScriptComponent)).BattleTeamList.GetEnumerator();
				try
				{
					long num4 = default;
					Unit unit = default;
					int num6 = default;
					long num7 = default;
					while (true)
					{
						num = 3;
						while (true)
						{
							long num3;
							int num5;
							switch (num)
							{
							case 2:
								num3 = num4;
								num5 = ((Unit)(unit)).LogicId;
								goto IL_0142;
							default:
							{
								TeamEntity current = enumerator.Current;
								ulong num8 = num2;
								Unit unit2 = ((TeamEntity)(current)).GetCurMainMember();
								if (unit2 == null)
								{
									unit = unit2;
									num4 = (long)num8;
									num = 1;
								}
								else
								{
									unit = unit2;
									num4 = (long)num8;
									num = 2;
								}
								continue;
							}
							case 1:
								num3 = num4;
								num5 = 0;
								goto IL_0142;
							case 3:
								if (enumerator.MoveNext())
								{
									num = 0;
									continue;
								}
								return num2;
							case 4:
								break;
								IL_0142:
								num6 = num5;
								num7 = num3;
								num = 4;
								continue;
							}
							break;
						}
						num2 = BattleUtil.MixHash(((ulong)num7), (num6));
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
			TraceRt.E0((294261973));
			goto IL_0023;
		}

		public unsafe static ulong GenerateCanonicalHash(BattlePlayerComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_000c;
			}
			goto IL_0147;
			IL_0147:
			num = 5;
			goto IL_000c;
			IL_000c:
			long num4 = default;
			long num7 = default;
			int num5 = default;
			BattleScriptComponent battleScriptComponent = default;
			EngineRuntime engineRuntime2 = default;
			ulong num2 = default;
			TeamComponent teamComponent = default;
			Scene scene2 = default;
			UnitComponent unitComponent = default;
			object obj = default;
			List<Unit> list = default;
			int num9 = default;
			while (true)
			{
				long num8;
				int num6;
				switch (num)
				{
				case 6:
					num8 = num4;
					num6 = -1;
					goto IL_01b1;
				case 7:
					num2 = BattleUtil.MixHash(((ulong)num7), (num5));
					num2 = BattleUtil.MixHash((num2), (((BattleScriptComponent)(battleScriptComponent)).CurRound));
					num2 = BattleUtil.MixHash((num2), (((BattleScriptComponent)(battleScriptComponent)).GetCurTurn()));
					num2 = BattleUtil.MixHash((num2), (IReadOnlyList<int>)(((BattleScriptComponent)(battleScriptComponent)).GetCurRoundScore()));
					num2 = BattleUtil.MixHash((num2), (IReadOnlyList<int>)(((BattleScriptComponent)(battleScriptComponent)).GetTotalRoundScore()));
					goto IL_013b;
				case 0:
					num8 = num4;
					num6 = ((EngineRuntime)(engineRuntime2)).GetRandomTime();
					goto IL_01b1;
				case 5:
					num2 = (ulong)-2078137563;
					num2 = BattleUtil.MixHash((num2), (((BattlePlayerComponent)(self)).FrameIndex));
					battleScriptComponent = ((Entity)(self)).GetBattleScriptComponent();
					if (battleScriptComponent != null)
					{
						num = 1;
						continue;
					}
					goto IL_013b;
				case 4:
					teamComponent = ((Entity)(((Entity)(self)).DomainScene())).GetComponent<TeamComponent>();
					if (teamComponent != null)
					{
						num = 3;
						continue;
					}
					goto IL_02bd;
				case 1:
				{
					ulong num3 = num2;
					EngineRuntime engineRuntime = ((BattleScriptComponent)(battleScriptComponent)).Engine;
					if (engineRuntime == null)
					{
						engineRuntime2 = engineRuntime;
						num4 = (long)num3;
						num = 6;
					}
					else
					{
						engineRuntime2 = engineRuntime;
						num4 = (long)num3;
						num = 0;
					}
					continue;
				}
				case 3:
					{
						List<TeamEntity>.Enumerator enumerator = ((TeamComponent)(teamComponent)).TeamList.GetEnumerator();
						try
						{
							while (true)
							{
								IL_023f:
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
										goto end_IL_01dc;
									}
									TeamEntity current = enumerator.Current;
									num2 = BattleUtil.MixHash((num2), (((TeamEntity)(current)).TeamId));
									num2 = BattleUtil.MixNumeric((num2), (NumericComponent)(((Entity)(current)).GetComponent<NumericComponent>()));
									goto IL_023f;
									continue;
									end_IL_01dc:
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
						goto IL_02bd;
					}
					IL_01b1:
					num5 = num6;
					num7 = num8;
					num = 7;
					continue;
					IL_02bd:
					num = 4;
					while (true)
					{
						object obj2;
						switch (num)
						{
						case 1:
							obj2 = ((Entity)(scene2)).GetComponent<UnitComponent>();
							goto IL_02f0;
						case 0:
							obj2 = null;
							goto IL_02f0;
						default:
						{
							Scene scene = ((Entity)(self)).CurrentScene();
							if (scene == null)
							{
								scene2 = scene;
								num = 0;
							}
							else
							{
								scene2 = scene;
								num = 1;
							}
							continue;
						}
						case 3:
							unitComponent = (UnitComponent)obj;
							if (unitComponent != null)
							{
								num = 2;
								continue;
							}
							break;
						case 2:
							{
								PooledObject<List<Unit>> pooledObject = ListPool<Unit>.Get(out *(List<Unit>*)((UIntPtr)(&list)));
								try
								{
									num = 2;
									while (true)
									{
										switch (num)
										{
										case 0:
											num2 = BattleUtil.MixUnit((num2), (Unit)(list[num9]));
											num9 = ExprUtility.Add((num9), (ExprUtility.Xor((-2097817526), (-2097817525))));
											goto IL_0325;
										case 1:
											if (num9 < list.Count)
											{
												num = 0;
												continue;
											}
											break;
										default:
											{
												((UnitComponent)(unitComponent)).GetAllUnits((List<Unit>)(list));
												num9 = ExprUtility.Multiply((-1691519837), (0));
												goto IL_0325;
											}
											IL_0325:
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
								break;
							}
							IL_02f0:
							obj = obj2;
							num = 3;
							continue;
						}
						break;
					}
					return num2;
					IL_013b:
					num = 4;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Add((2080866520), (-1969045017))));
			goto IL_0147;
		}

		public static int CountMatchedFrameHashes(IReadOnlyList<DungeonFrameHash> recorded, IReadOnlyList<DungeonFrameHash> replayed)
		{
			int num;
			if (TraceRt.On)
			{
				num = 5;
				goto IL_0008;
			}
			goto IL_014f;
			IL_014f:
			num = 3;
			goto IL_0008;
			IL_0008:
			int num2 = default;
			int num3 = default;
			int num4 = default;
			while (true)
			{
				int count;
				switch (num)
				{
				case 8:
					if (recorded[num2].point == replayed[num2].point)
					{
						num = 6;
						continue;
					}
					goto IL_0171;
				case 0:
					if (num2 < num3)
					{
						num = 2;
						continue;
					}
					goto IL_0171;
				case 2:
					if (recorded[num2].frameId == replayed[num2].frameId)
					{
						num = 8;
						continue;
					}
					goto IL_0171;
				case 7:
					num2 += 1;
					goto IL_0122;
				case 4:
					num3 = num4;
					num2 = 0;
					goto IL_0122;
				case 6:
					if (recorded[num2].hash != replayed[num2].hash)
					{
						goto IL_0171;
					}
					num = 7;
					continue;
				case 1:
					count = replayed.Count;
					goto IL_0165;
				case 3:
					{
						if (recorded.Count < replayed.Count)
						{
							count = recorded.Count;
							goto IL_0165;
						}
						num = 1;
						continue;
					}
					IL_0165:
					num4 = count;
					num = 4;
					continue;
					IL_0171:
					return num2;
					IL_0122:
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Xor((-454111598), (-136824197))));
			goto IL_014f;
		}

		private unsafe static ulong MixUnit(ulong hash, Unit unit)
		{
			int num;
			if (TraceRt.On)
			{
				num = 4;
				goto IL_000c;
			}
			goto IL_0087;
			IL_0087:
			num = 2;
			goto IL_000c;
			IL_000c:
			List<SimpleBuff> list = default;
			int num2 = default;
			BuffComponent buffComponent = default;
			long num3 = default;
			int num4 = default;
			long num6 = default;
			while (true)
			{
				long num5;
				int num7;
				switch (num)
				{
				case 0:
					hash = BattleUtil.MixHash((hash), (list[num2].buffConfigId));
					hash = BattleUtil.MixHash((hash), (list[num2].level));
					num2 += 1;
					goto IL_028d;
				case 2:
				{
					hash = BattleUtil.MixHash((hash), (((Unit)(unit)).LogicId));
					hash = BattleUtil.MixHash((hash), (((Unit)(unit)).ConfigId));
					hash = BattleUtil.MixHash((hash), (((Unit)(unit)).Group));
					TSVector tSVector = ((Unit)(unit)).Position;
					hash = BattleUtil.MixHash((hash), (((FP*)((nint)(&tSVector.x)))->RawValue));
					hash = BattleUtil.MixHash((hash), (((FP*)((nint)(&tSVector.y)))->RawValue));
					hash = BattleUtil.MixHash((hash), (((FP*)((nint)(&tSVector.z)))->RawValue));
					TSQuaternion tSQuaternion = ((Unit)(unit)).Rotation;
					hash = BattleUtil.MixHash((hash), (((FP*)((nint)(&tSQuaternion.x)))->RawValue));
					hash = BattleUtil.MixHash((hash), (((FP*)((nint)(&tSQuaternion.y)))->RawValue));
					hash = BattleUtil.MixHash((hash), (((FP*)((nint)(&tSQuaternion.z)))->RawValue));
					hash = BattleUtil.MixHash((hash), (((FP*)((nint)(&tSQuaternion.w)))->RawValue));
					hash = BattleUtil.MixNumeric((hash), (NumericComponent)(((Entity)(unit)).GetComponent<NumericComponent>()));
					buffComponent = ((Entity)(unit)).GetComponent<BuffComponent>();
					num = ((buffComponent == null) ? 3 : 6);
					continue;
				}
				case 8:
					hash = BattleUtil.MixHash(((ulong)num3), (num4));
					list = ((BuffComponent)(buffComponent)).buffs;
					hash = BattleUtil.MixHash((hash), (list.Count));
					num2 = 0;
					goto IL_028d;
				case 6:
				{
					ulong num8 = hash;
					if (!((BuffComponent)(buffComponent)).bDead)
					{
						num6 = (long)num8;
						num = 7;
					}
					else
					{
						num6 = (long)num8;
						num = 1;
					}
					continue;
				}
				case 3:
					return BattleUtil.MixHash((hash), (-1));
				case 1:
					num5 = num6;
					num7 = 1;
					goto IL_0324;
				case 7:
					num5 = num6;
					num7 = 0;
					goto IL_0324;
				case 5:
					{
						if (num2 < list.Count)
						{
							num = 0;
							continue;
						}
						return hash;
					}
					IL_0324:
					num4 = num7;
					num3 = num5;
					num = 8;
					continue;
					IL_028d:
					num = 5;
					continue;
				}
				break;
			}
			int num9 = 180460599;
			ulong num10 = hash;
			TraceRt.E1((num9), ((int)ExprUtility.Xor(((long)num10), (ExprUtility.ShiftRight(((long)num10), (32))))));
			goto IL_0087;
		}

		private unsafe static ulong MixNumeric(ulong hash, NumericComponent numeric)
		{
			int num;
			if (TraceRt.On)
			{
				num = 4;
				goto IL_000c;
			}
			goto IL_003e;
			IL_003e:
			num = 5;
			goto IL_000c;
			IL_000c:
			NumericInfoArray.Enumerator enumerator = default;
			NumericInfo numericInfo = default;
			while (true)
			{
				FP fP;
				switch (num)
				{
				case 5:
					num = ((numeric != null) ? 0 : 7);
					continue;
				case 0:
					enumerator = ((NumericComponent)(numeric)).NumericInfos.GetEnumerator();
					goto IL_005c;
				case 1:
				{
					ulong num3 = hash;
					fP = ((NumericInfo)(numericInfo)).Add;
					hash = BattleUtil.MixHash((num3), (((FP*)((nint)(&fP)))->RawValue));
					ulong num4 = hash;
					fP = ((NumericInfo)(numericInfo)).Pct;
					hash = BattleUtil.MixHash((num4), (((FP*)((nint)(&fP)))->RawValue));
					ulong num5 = hash;
					fP = ((NumericInfo)(numericInfo)).FinalAdd;
					hash = BattleUtil.MixHash((num5), (((FP*)((nint)(&fP)))->RawValue));
					ulong num6 = hash;
					fP = ((NumericInfo)(numericInfo)).FinalPct;
					hash = BattleUtil.MixHash((num6), (((FP*)((nint)(&fP)))->RawValue));
					ulong num7 = hash;
					fP = ((NumericInfo)(numericInfo)).Min;
					hash = BattleUtil.MixHash((num7), (((FP*)((nint)(&fP)))->RawValue));
					ulong num8 = hash;
					fP = ((NumericInfo)(numericInfo)).Max;
					hash = BattleUtil.MixHash((num8), (((FP*)((nint)(&fP)))->RawValue));
					goto IL_005c;
				}
				case 2:
					if (((NumericInfoArray.Enumerator*)((nint)(&enumerator)))->MoveNext())
					{
						num = 3;
						continue;
					}
					return hash;
				case 6:
				{
					ulong num2 = hash;
					fP = ((NumericInfo)(numericInfo)).Value;
					hash = BattleUtil.MixHash((num2), (((FP*)((nint)(&fP)))->RawValue));
					goto IL_01b6;
				}
				case 3:
					numericInfo = ((NumericInfoArray.Enumerator*)((nint)(&enumerator)))->Current;
					hash = BattleUtil.MixHash((hash), (numericInfo.nid));
					if (numericInfo.valueBinder == null)
					{
						num = 6;
						continue;
					}
					goto IL_01b6;
				case 7:
					{
						return BattleUtil.MixHash((hash), (-1));
					}
					IL_01b6:
					num = 1;
					continue;
					IL_005c:
					num = 2;
					continue;
				}
				break;
			}
			int num9 = 18022144;
			ulong num10 = hash;
			TraceRt.E1((num9), ((int)((long)num10 ^ ((long)num10 >> 32))));
			goto IL_003e;
		}

		private static ulong MixHash(ulong hash, IReadOnlyList<int> values)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_000b;
			}
			goto IL_00ce;
			IL_00ce:
			num = 0;
			goto IL_000b;
			IL_000b:
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					hash = BattleUtil.MixHash((hash), (values[num2]));
					num2 += 1;
					goto IL_002b;
				case 4:
					hash = BattleUtil.MixHash((hash), (values.Count));
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_002b;
				case 0:
					num = ((values == null) ? 1 : 4);
					continue;
				case 1:
					return BattleUtil.MixHash((hash), (-1));
				case 2:
					{
						if (num2 < values.Count)
						{
							num = 5;
							continue;
						}
						return hash;
					}
					IL_002b:
					num = 2;
					continue;
				}
				break;
			}
			int num3 = 0x4BBBC475 ^ 1138097175;
			ulong num4 = hash;
			TraceRt.E1((num3), ((int)((long)num4 ^ ((long)num4 >> 32))));
			goto IL_00ce;
		}

		private static ulong MixHash(ulong hash, long value)
		{
			hash = (ulong)ExprUtility.Multiply(((long)hash ^ value), (885554345 * -551212383780463731L));
			return hash ^ (hash >> 31);
		}

		public static bool ValueCheck(int num, int value, ENumericCmpType CmpType)
		{
			return (CmpType switch
			{
				ENumericCmpType.Equal => 0, 
				ENumericCmpType.Greater => 3, 
				ENumericCmpType.Less => 4, 
				ENumericCmpType.Multiple => 2, 
				_ => 1, 
			}) switch
			{
				3 => num > value, 
				2 => num % value == ExprUtility.Multiply((-1691519837), (0)), 
				4 => num < value, 
				1 => (byte)(0) != 0, 
				_ => num == value, 
			};
		}

		public static bool ValueCheck(FP num, FP value, ENumericCmpType CmpType)
		{
			return (CmpType switch
			{
				ENumericCmpType.Equal => 1, 
				ENumericCmpType.Greater => 2, 
				ENumericCmpType.Multiple => 0, 
				ENumericCmpType.Less => 3, 
				_ => 4, 
			}) switch
			{
				3 => (num) < (value), 
				0 => ((num) % (value)) == ((0)), 
				2 => (num) > (value), 
				4 => (byte)(0) != 0, 
				_ => (num) == (value), 
			};
		}

		public static bool NumericCheck(NumericComponent numericComp, ENumericId nid, FP value, ENumericCmpType CmpType)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_000b;
			}
			goto IL_0103;
			IL_0103:
			num = 7;
			goto IL_000b;
			IL_000b:
			FP fP2 = default;
			FP fP = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					return (fP2) < (value);
				case 3:
					return (fP2) == (value);
				case 6:
					return (fP2) > (value);
				case 9:
					return (fP) == (value);
				case 7:
					fP = ((NumericComponent)(numericComp)).GetFinalValue((ENumericId)((int)nid));
					fP2 = ((NumericComponent)(numericComp)).GetCurrentPercent(((int)nid));
					num = CmpType switch
					{
						ENumericCmpType.PerCentLess => 4, 
						ENumericCmpType.Greater => 5, 
						ENumericCmpType.Less => 0, 
						ENumericCmpType.Equal => 9, 
						ENumericCmpType.Multiple => 8, 
						ENumericCmpType.PerCentEqual => 3, 
						ENumericCmpType.PerCentGreater => 6, 
						_ => 2, 
					};
					continue;
				case 5:
					return (fP) > (value);
				case 8:
					return ((fP2) % (value)) == ((0));
				case 0:
					return (fP) < (value);
				case 2:
					return (byte)(0) != 0;
				}
				break;
			}
			int num2 = 243596407;
			long serializedValue = value._serializedValue;
			TraceRt.E1((num2), ((int)(serializedValue ^ (serializedValue >> 32))));
			goto IL_0103;
		}

		public static bool NumericCheck(NumericComponent numericComp1, ENumericId nid1, NumericComponent numericComp2, ENumericId nid2, ENumericCmpType CmpType)
		{
			int num;
			if (TraceRt.On)
			{
				num = 5;
				goto IL_000c;
			}
			goto IL_00bf;
			IL_00bf:
			num = 3;
			goto IL_000c;
			IL_000c:
			FP fP = default;
			FP fP3 = default;
			FP fP2 = default;
			FP fP4 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return (fP) == (fP3);
				case 6:
					return (fP) > (fP3);
				case 4:
					return (fP2) == (fP4);
				case 0:
					return (fP2) < (fP4);
				case 2:
					return (fP2) > (fP4);
				case 8:
					return (fP) < (fP3);
				case 3:
					fP = ((NumericComponent)(numericComp1)).GetFinalValue((ENumericId)((int)nid1));
					fP2 = ((NumericComponent)(numericComp1)).GetCurrentPercent(((int)nid1));
					fP3 = ((NumericComponent)(numericComp2)).GetFinalValue((ENumericId)((int)nid2));
					fP4 = ((NumericComponent)(numericComp2)).GetCurrentPercent(((int)nid2));
					num = CmpType switch
					{
						ENumericCmpType.Greater => 6, 
						ENumericCmpType.PerCentGreater => 2, 
						ENumericCmpType.PerCentLess => 0, 
						ENumericCmpType.PerCentEqual => 4, 
						ENumericCmpType.Less => 8, 
						ENumericCmpType.Equal => 1, 
						_ => 7, 
					};
					continue;
				case 7:
					return (byte)(0) != 0;
				}
				break;
			}
			TraceRt.E0((350651917));
			goto IL_00bf;
		}
	}
}
