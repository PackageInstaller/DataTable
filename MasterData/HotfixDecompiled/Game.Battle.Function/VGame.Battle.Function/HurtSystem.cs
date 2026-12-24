namespace VGame.Battle.Function
{
	[FriendOf(typeof(AttackComponent))]
	public static class HurtSystem
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <CastSkill>d__10 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Unit defender;

			public int skillId;

			public ActionTask task;

			public CSubSkillParam curSkillParam;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num == 0) ? 6 : 1);
					ETTask<bool> eTTask = default;
					SkillGraph skillGraph = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask)), ref *(HurtSystem.<CastSkill>d__10*)((UIntPtr)Unsafe.AsPointer(ref this)));
							return;
						case 3:
							if (((ETTask<bool>)(eTTask)).GetResult())
							{
								num2 = 5;
								break;
							}
							goto end_IL_0030;
						case 4:
							((ActionTask)(task)).EndAction();
							goto end_IL_0030;
						case 0:
							((SkillGraph)(skillGraph)).AddVariable((string)("AttackType"), (EAttackType)((int)HurtSystem.GetAttackType((Unit)(defender), (CSubSkillParam)(curSkillParam))));
							eTTask = ((ETTask<bool>)(((SkillGraph)(skillGraph)).Start())).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 2;
								break;
							}
							goto IL_0093;
						case 5:
							((ActionTask)(task)).EndAction();
							goto end_IL_0030;
						default:
							skillGraph = ((SkillComponent)(((Entity)(defender)).GetComponent<SkillComponent>())).AddSkillInfo((skillId));
							num2 = ((skillGraph != null) ? 0 : 4);
							break;
						case 6:
							{
								eTTask = (ETTask<bool>)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0093;
							}
							IL_0093:
							num2 = 3;
							break;
						}
						continue;
						end_IL_0030:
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
					((ETAsyncTaskMethodBuilder*)((nint)Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				((ETAsyncTaskMethodBuilder*)((nint)Unsafe.AsPointer(ref <>t__builder)))->SetResult();
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder*)((nint)Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		public static string LogStr = "";

		private static readonly int[] ModParts;

		public unsafe static void AttackDamage(Unit attacker, Unit defender)
		{
			int num;
			if (TraceRt.On)
			{
				num = 7;
				goto IL_000c;
			}
			goto IL_0072;
			IL_0072:
			num = 8;
			goto IL_000c;
			IL_000c:
			EAttackResult eAttackResult = default;
			SkillComponent skillComponent = default;
			NumericComponent numericComponent = default;
			FP fP3 = default;
			FP fP4 = default;
			FP fP = default;
			object obj3 = default;
			object obj4 = default;
			FP fP2 = default;
			BattleScriptComponent battleScriptComponent = default;
			int num2 = default;
			CDamageDefine cDamageDefine = default;
			object obj5 = default;
			while (true)
			{
				object obj2;
				object obj;
				object obj6;
				switch (num)
				{
				case 2:
					eAttackResult = ((Unit)(attacker)).GetAttackResult();
					attacker = ((Unit)(attacker)).RootUnit;
					((Unit)(attacker)).SetDmgType((((CSubSkill)(((SkillComponent)(skillComponent)).SubSkillConfigClone)).DmgType), (((byte)(0))) != 0);
					numericComponent = ((Entity)(attacker)).GetComponent<NumericComponent>();
					fP3 = ((NumericComponent)(numericComponent)).GetPart((ENumericId)(34), (ENumericPart)(2));
					fP4 = ((NumericComponent)(numericComponent)).GetFinalValue((ENumericId)(34));
					((EExpression)(0x7FE0CA88 ^ 2145438343)).TryGetFormulaBindValue((Unit)(attacker), out *(FP*)((UIntPtr)(&fP)));
					if (eAttackResult == (EAttackResult)3)
					{
						num = 4;
						continue;
					}
					goto IL_014f;
				case 6:
					obj2 = obj3;
					TraceRt.WO((obj2), (ExprUtility.Multiply((-113955841), (-1165488245))));
					goto IL_045a;
				case 3:
					LogStr = (string)obj4;
					goto IL_03ba;
				case 14:
					obj2 = ZString.Format((string)("{5}\nDamageId:{6} (缺少配置!!)\n{0}->{1} \n判定结果：{2}\n公式结果\n  耐力伤害{3}\n  同接伤害{4}\n实际结算\n"), (string)(((Unit)(attacker)).Name()), (string)(((Unit)(defender)).Name()), (string)(eAttackResult.ToString()), (fP), (fP2), (string)(((BattleScriptComponent)(battleScriptComponent)).GetTurnStr()), (num2));
					if (TraceRt.On)
					{
						obj3 = obj2;
						num = 6;
						continue;
					}
					goto IL_045a;
				case 4:
					fP = (ExprUtility.Multiply((-1691519837), (0)));
					goto IL_014f;
				case 12:
					obj = ((Entity)(attacker)).GetComponent<SkillComponent>();
					goto IL_0422;
				case 15:
					cDamageDefine = ((TbDamageDefine)(((Tables)(CfgManager.tables)).TbDamageDefine)).Get((num2), (ExprUtility.Multiply((-1691519837), (0))));
					goto IL_027a;
				case 10:
					fP2 = (((NumericComponent)(numericComponent)).穿血伤害加成()) * (fP);
					goto IL_0069;
				case 5:
					obj6 = obj4;
					TraceRt.WO((obj6), (466064536));
					goto IL_043e;
				case 16:
					obj6 = ZString.Format((string)("{5}\nDamageId:{6} (总伤害系数:{7} 次数:{8} 均摊后:{9}  DmgPerHit.Add:{10} 实际最终伤害系数:{11})\n{0}->{1} \n判定结果：{2}\n公式结果\n  耐力伤害{3}\n  同接伤害{4}\n实际结算\n"), (string)(((Unit)(attacker)).Name()), (string)(((Unit)(defender)).Name()), (string)(eAttackResult.ToString()), (fP), (fP2), (string)(((BattleScriptComponent)(battleScriptComponent)).GetTurnStr()), (num2), (((CDamageDefine)(cDamageDefine)).Damage), (((CDamageDefine)(cDamageDefine)).DmgCnt), ((((CDamageDefine)(cDamageDefine)).Damage) / ((((CDamageDefine)(cDamageDefine)).DmgCnt))), (fP3), (fP4));
					if (TraceRt.On)
					{
						obj4 = obj6;
						num = 5;
						continue;
					}
					goto IL_043e;
				case 0:
					skillComponent = (SkillComponent)obj5;
					num2 = ((CSubSkill)(((SkillComponent)(skillComponent)).SubSkillConfigClone)).DmgType;
					cDamageDefine = ((TbDamageDefine)(((Tables)(CfgManager.tables)).TbDamageDefine)).Get((num2), (((Unit)(attacker)).Style));
					if (cDamageDefine == null)
					{
						num = 15;
						continue;
					}
					goto IL_027a;
				case 13:
					fP2 = (((NumericComponent)(numericComponent)).破招同接伤害比例()) * (fP);
					goto IL_0069;
				case 9:
					LogStr = (string)obj3;
					goto IL_03ba;
				case 11:
					num = ((eAttackResult == (EAttackResult)5) ? 13 : 10);
					continue;
				case 1:
					battleScriptComponent = ((Entity)(((Entity)(attacker)).Domain)).GetComponent<BattleScriptComponent>();
					num = ((cDamageDefine == null) ? 14 : 16);
					continue;
				case 8:
					if (attacker != null)
					{
						num = 12;
						continue;
					}
					obj = null;
					goto IL_0422;
				case 17:
					{
						DamageInput damageInput = new DamageInput
						{
							Attacker = attacker,
							Defender = defender,
							GuardDamage = fP,
							HpDamage = fP2,
							Result = eAttackResult,
							Source = (EDamageSource)(1)
						};
						DamageSystem.Deal(in *(DamageInput*)((UIntPtr)(&damageInput)));
						((Unit)(attacker)).SetDmgType((num2), (((byte)(0))) != 0);
						((NumericComponent)(numericComponent)).CleanAtkModify();
						((BattleScriptComponent)(battleScriptComponent)).BattleInfo((EBattleInfoType)(1), (string)(LogStr));
						return;
					}
					IL_014f:
					num = 11;
					continue;
					IL_03ba:
					num = 17;
					continue;
					IL_045a:
					obj3 = obj2;
					num = 9;
					continue;
					IL_043e:
					obj4 = obj6;
					num = 3;
					continue;
					IL_0069:
					num = 1;
					continue;
					IL_027a:
					num = 2;
					continue;
					IL_0422:
					obj5 = obj;
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E0((457233956));
			goto IL_0072;
		}

		public unsafe static void HurtMoveAndFreeze(Unit attacker, Unit defender, CSubSkill subskillConfig)
		{
			int num;
			if (TraceRt.On)
			{
				num = 20;
				goto IL_000c;
			}
			goto IL_02fa;
			IL_02fa:
			num = 11;
			goto IL_000c;
			IL_000c:
			JumpTextType jumpTextType = default;
			CSubSkillParam curSkillParam = default;
			HurtComponent hurtComponent = default;
			cfg.action.EActionType eActionType = default;
			bool flag = default;
			EAttackResult eAttackResult = default;
			SimpleMoveComponent simpleMoveComponent = default;
			ref Evt_HurtHitEffect reference2 = default;
			TSVector tSVector = default;
			Evt_HurtHitEffect evt_HurtHitEffect = default;
			ref Evt_HurtHitEffect reference = default;
			int attackerId = default;
			while (true)
			{
				ref Evt_HurtHitEffect reference3;
				int num2;
				switch (num)
				{
				case 7:
					jumpTextType = (JumpTextType)(4);
					goto IL_0263;
				case 15:
					curSkillParam = ((HurtComponent)(hurtComponent)).AttackInfo.curSkillParam;
					if (curSkillParam != null)
					{
						num = 21;
						continue;
					}
					return;
				case 8:
					eActionType = ((FSMComponent)(((Entity)(defender)).GetComponent<FSMComponent>())).CurrentLeafStateTag();
					flag = (((NumericComponent)(((Entity)(defender)).GetComponent<NumericComponent>())).GetFinalValue((ENumericId)(2))) > ((0));
					eAttackResult = ((Unit)(attacker)).GetAttackResult();
					BattleTestHooks.CombatResolved((Unit)(attacker), (Unit)(defender), (EAttackResult)((int)eAttackResult));
					((EventDispatcherComponent)(((Entity)(attacker)).GetComponent<EventDispatcherComponent>())).FireEvent((new Evt_DefenderHitState
					{
						HitState = eActionType,
						AttackResult = eAttackResult,
						bHasRestGuild = flag
					}));
					((EventDispatcherComponent)(((Entity)(defender)).GetComponent<EventDispatcherComponent>())).FireEvent((new Evt_DefenderHitState
					{
						HitState = eActionType,
						AttackResult = eAttackResult,
						bHasRestGuild = flag
					}));
					if (subskillConfig == null)
					{
						num = 1;
						continue;
					}
					goto IL_0509;
				case 3:
					if (((HurtComponent)(hurtComponent)).enableEffect)
					{
						num = 6;
						continue;
					}
					goto IL_03d9;
				case 21:
					simpleMoveComponent = ((Entity)(defender)).GetComponent<SimpleMoveComponent>();
					if (((HurtComponent)(hurtComponent)).enableHitPower)
					{
						num = 19;
						continue;
					}
					goto IL_0338;
				case 2:
					jumpTextType = (JumpTextType)5;
					goto IL_0263;
				case 13:
					reference3 = ref reference2;
					num2 = ((Unit)(attacker)).LogicId;
					goto IL_0569;
				case 11:
					hurtComponent = ((Entity)(defender)).GetComponent<HurtComponent>();
					if (attacker != null)
					{
						num = 8;
						continue;
					}
					return;
				case 14:
					((SimpleMoveComponent)(simpleMoveComponent)).AddForceVelocity((tSVector), (EVelocitySource)(1));
					goto IL_0338;
				case 4:
					((UnitTimeComponent)(((Entity)(attacker)).GetComponent<UnitTimeComponent>())).Freeze((((CSubSkillParam)(curSkillParam)).FinalAttackFreezeFrames((cfg.action.EActionType)((int)eActionType))));
					((UnitTimeComponent)(((Entity)(defender)).GetComponent<UnitTimeComponent>())).Freeze((((CSubSkillParam)(curSkillParam)).FinalHurtFreezeFrames((cfg.action.EActionType)((int)eActionType))));
					return;
				case 10:
					reference3 = ref reference2;
					num2 = 0;
					goto IL_0569;
				case 12:
					if (((HurtComponent)(hurtComponent)).enableFreeze)
					{
						num = 4;
						continue;
					}
					return;
				case 18:
					jumpTextType = (JumpTextType)2;
					goto IL_0263;
				case 9:
					jumpTextType = (JumpTextType)ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0263;
				case 1:
					subskillConfig = ((HurtComponent)(hurtComponent)).AttackInfo.SubSkillConfigClone;
					goto IL_0509;
				case 5:
					((SimpleMoveComponent)(simpleMoveComponent)).FrictionRate = ((((CSubSkillParam)(curSkillParam)).DefenderFrictionAcceleration) / (((SimpleMoveComponent)(simpleMoveComponent)).FrictionAcceleration));
					goto IL_0221;
				case 16:
					jumpTextType = (JumpTextType)6;
					goto IL_0263;
				case 6:
					evt_HurtHitEffect = default;
					if (attacker == null)
					{
						reference2 = ref evt_HurtHitEffect;
						num = 10;
					}
					else
					{
						reference2 = ref evt_HurtHitEffect;
						num = 13;
					}
					continue;
				case 19:
					((PhysicsComponent)(((Entity)(defender)).GetComponent<PhysicsComponent>())).Stop();
					tSVector = ((TSMath.Abs((((CSubSkillParam)(curSkillParam)).PowerXz))) * (((HurtComponent)(hurtComponent)).AttackInfo.AttackDirection)) + ((((CSubSkillParam)(curSkillParam)).PowerY) * (TSVector.up));
					if ((((CSubSkillParam)(curSkillParam)).DefenderFrictionAcceleration) > ((0)))
					{
						num = 5;
						continue;
					}
					goto IL_0221;
				case 0:
				{
					reference.AttackerId = attackerId;
					evt_HurtHitEffect.DefenderId = ((Unit)(defender)).LogicId;
					evt_HurtHitEffect.jumpTextType = jumpTextType;
					Evt_HurtHitEffect evt_HurtHitEffect2 = evt_HurtHitEffect;
					HurtSystem.FillHurtHitEffect((Unit)(attacker), (Unit)(defender), (EAttackResult)((int)eAttackResult), ref *(Evt_HurtHitEffect*)((UIntPtr)(&evt_HurtHitEffect2)));
					((EventSystem)(Singleton<EventSystem>.Instance)).PublishPresentation((Scene)(((Entity)(defender)).DomainScene()), in *(Evt_HurtHitEffect*)((UIntPtr)(&evt_HurtHitEffect2)));
					goto IL_03d9;
				}
				case 17:
					{
						jumpTextType = (JumpTextType)2;
						switch (eAttackResult - 2)
						{
						case EAttackResult.Focus:
							num = 18;
							continue;
						case EAttackResult.Hit:
							num = 16;
							continue;
						case EAttackResult.Block:
							num = 7;
							continue;
						case EAttackResult.None:
							num = 2;
							continue;
						}
						if (flag)
						{
							num = 9;
							continue;
						}
						jumpTextType = (JumpTextType)2;
						goto IL_0263;
					}
					IL_0338:
					num = 12;
					continue;
					IL_0263:
					num = 3;
					continue;
					IL_03d9:
					num = 15;
					continue;
					IL_0221:
					num = 14;
					continue;
					IL_0509:
					num = 17;
					continue;
					IL_0569:
					attackerId = num2;
					reference = ref reference3;
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E0((221787710));
			goto IL_02fa;
		}

		public static void HurtMoveAndFreeze(ActionTask task, Unit attacker, Unit defender, int skillID)
		{
			int num;
			if (TraceRt.On)
			{
				num = 5;
				goto IL_000b;
			}
			goto IL_00af;
			IL_00af:
			num = 0;
			goto IL_000b;
			IL_000b:
			Timeline timeline = default;
			HurtComponent hurtComponent = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (((Timeline)(timeline)).isWillActive)
					{
						num = 4;
						continue;
					}
					return;
				case 2:
					((ETTask)(HurtSystem.CastSkill((ActionTask)(task), (Unit)(defender), (skillID), (CSubSkillParam)(((HurtComponent)(hurtComponent)).AttackInfo.curSkillParam)))).Coroutine();
					timeline = ((TimelineComponent)(((Entity)(defender)).GetComponent<TimelineComponent>())).ActiveTimeline;
					if (timeline != null)
					{
						num = 1;
						continue;
					}
					return;
				case 0:
					hurtComponent = ((Entity)(defender)).GetComponent<HurtComponent>();
					num = ((attacker != null) ? 2 : 3);
					continue;
				case 4:
					((Timeline)(timeline)).PreSample(((0)));
					((Timeline)(timeline)).Play(((ExprUtility.Multiply((-1691519837), (0)))));
					return;
				case 3:
					((ActionTask)(task)).EndAction();
					return;
				}
				break;
			}
			TraceRt.E1((22714814), (skillID));
			goto IL_00af;
		}

		public static EAttackType GetAttackType(Unit defender, CSubSkillParam curSkillParam)
		{
			return ((curSkillParam != null) ? 1 : 0) switch
			{
				1 => ((CSubSkillParam)(curSkillParam)).AttackType, 
				_ => (EAttackType)ExprUtility.Add((2138361805), (-2138361779)), 
			};
		}

		public static bool IsParry(Unit defender, EAttackResult attackResult)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_0008;
			}
			goto IL_00d8;
			IL_00d8:
			num = 4;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 4:
					if (attackResult != (EAttackResult)(1))
					{
						num = 0;
						continue;
					}
					goto IL_00e3;
				case 0:
					if (attackResult == (EAttackResult)ExprUtility.Add((2018297415), (-2018297411)))
					{
						goto IL_00e3;
					}
					num = 2;
					continue;
				case 1:
					return (((NumericComponent)(((Entity)(defender)).GetComponent<NumericComponent>())).GetFinalValue((ENumericId)(2))) > ((0));
				case 2:
					{
						return (byte)(0) != 0;
					}
					IL_00e3:
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Multiply((1074026281), (-376228329))));
			goto IL_00d8;
		}

		public static int GetHurtBp(Unit defender, CSubSkill subskillConfig, EAttackResult attackResult, bool bHitFly)
		{
			int num;
			if (TraceRt.On)
			{
				num = 4;
				goto IL_000b;
			}
			goto IL_0182;
			IL_0182:
			num = 7;
			goto IL_000b;
			IL_000b:
			while (true)
			{
				switch (num)
				{
				case 8:
					return BPDef.HurtFloatID;
				case 5:
					return 0;
				case 0:
					return BPDef.SwordPlayID;
				case 7:
				{
					int num2 = 0;
					switch (ExprUtility.Subtract(((int)attackResult), (2)))
					{
					case 1:
						num = 0;
						break;
					default:
						num = 3;
						break;
					case 3:
					case 4:
						num = ((!bHitFly) ? 1 : 8);
						break;
					case 0:
						num = 5;
						break;
					}
					continue;
				}
				case 3:
					if (!(((NumericComponent)(((Entity)(defender)).GetComponent<NumericComponent>())).GetFinalValue((ENumericId)(2))) > ((0)))
					{
						if (!bHitFly)
						{
							return BPDef.HurtID;
						}
						num = 6;
					}
					else
					{
						num = 2;
					}
					continue;
				case 6:
					return BPDef.HurtFloatID;
				case 2:
					return HurtSystem.GetParryEventId(((int)((CSubSkillParam)(((CSubSkill)(subskillConfig)).Param1)).AttackType));
				case 1:
					return BPDef.HurtID;
				}
				break;
			}
			TraceRt.E1((213684594), (bHitFly ? 1 : 0));
			goto IL_0182;
		}

		public static int GetHurtEventId(Unit defender, CSubSkill subskillConfig, EAttackResult attackResult)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_000b;
			}
			goto IL_0187;
			IL_0187:
			num = 2;
			goto IL_000b;
			IL_000b:
			cfg.action.EActionType eActionType = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					return BPDef.SwordPlayID;
				case 3:
					return HurtSystem.GetParryEventId(((int)((CSubSkillParam)(((CSubSkill)(subskillConfig)).Param1)).AttackType));
				case 2:
				{
					eActionType = ((FSMComponent)(((Entity)(defender)).GetComponent<FSMComponent>())).CurrentLeafStateTag();
					int num2 = 0;
					switch (attackResult - 2)
					{
					case EAttackResult.Hit:
						num = 5;
						break;
					default:
						num = 7;
						break;
					case EAttackResult.Block:
					case EAttackResult.Focus:
						num = 1;
						break;
					case EAttackResult.None:
						num = 4;
						break;
					}
					continue;
				}
				case 4:
					return 0;
				case 7:
					num = ((((NumericComponent)(((Entity)(defender)).GetComponent<NumericComponent>())).GetFinalValue((ENumericId)(2))) > ((0)) ? 3 : 6);
					continue;
				case 6:
					return HurtSystem.GetHurtEventId((cfg.action.EActionType)((int)eActionType));
				case 1:
					return HurtSystem.GetHurtEventId((cfg.action.EActionType)((int)eActionType));
				}
				break;
			}
			TraceRt.E0((2086816627 ^ 0x6DC99543));
			goto IL_0187;
		}

		public static int GetHurtEventId(cfg.action.EActionType actionType)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (actionType == (cfg.action.EActionType)(19))
					{
						return BPDef.BreakDefense;
					}
					return BPDef.HurtID;
				}
				if (actionType == (cfg.action.EActionType)6)
				{
					return BPDef.HurtFloatID;
				}
				num = 1;
			}
		}

		public static int GetParryEventId(int attackType)
		{
			return attackType switch
			{
				9 => BPDef.ParryID_Mid, 
				1 => BPDef.ParryID_Mid, 
				3 => 0 switch
				{
					_ => ExprUtility.Multiply((-1691519837), (0)), 
				}, 
				0 => BPDef.ParryID_Light, 
				_ => BPDef.ParryID_Heavy, 
			};
		}

		[AsyncStateMachine(typeof(<CastSkill>d__10))]
		public unsafe static ETTask CastSkill(ActionTask task, Unit defender, int skillId, CSubSkillParam curSkillParam)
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
				<CastSkill>d__10 obj = default;
				obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
				obj.task = task;
				obj.defender = defender;
				obj.skillId = skillId;
				obj.curSkillParam = curSkillParam;
				obj.<>1__state = -1;
				((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(HurtSystem.<CastSkill>d__10*)((UIntPtr)(&obj)));
				return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
			}
			}
			TraceRt.E1((60847413), (skillId));
			goto IL_0021;
		}

		[LogTrackIgnore]
		public unsafe static void FillHurtHit(Unit attacker, Unit defender, ColliderInfo hitCollider, ref Evt_HurtHit evt)
		{
			int num;
			if (attacker != null)
			{
				num = 18;
				goto IL_000c;
			}
			goto IL_0210;
			IL_028c:
			num = 12;
			goto IL_000c;
			IL_000c:
			SkillComponent skillComponent = default;
			object obj5 = default;
			ref Evt_HurtHit reference3 = default;
			int skillGraphId = default;
			HurtComponent hurtComponent = default;
			Unit unit = default;
			CSubSkillParam curSkillParam = default;
			object obj6 = default;
			ColliderComponent colliderComponent = default;
			object obj4 = default;
			ref Evt_HurtHit reference2 = default;
			ColliderInfo colliderInfo2 = default;
			List<ColliderInfo> list = default;
			int num2 = default;
			ColliderInfo colliderInfo = default;
			SimpleMoveComponent simpleMoveComponent = default;
			while (true)
			{
				object obj;
				object obj3;
				object obj2;
				ref Evt_HurtHit reference;
				int num3;
				switch (num)
				{
				case 16:
					skillComponent = (SkillComponent)obj5;
					if (defender != null)
					{
						num = 7;
						continue;
					}
					obj = null;
					goto IL_02dd;
				case 2:
					break;
				case 0:
					reference3.SkillGraphId = skillGraphId;
					evt.SubSkillIndex = ((SkillComponent)(skillComponent)).CurrentSubSkillIndex;
					if (hurtComponent != null)
					{
						num = 9;
						continue;
					}
					goto IL_0073;
				case 8:
					unit = ((Unit)(attacker)).RootUnit;
					goto IL_0215;
				case 7:
					obj = ((Entity)(defender)).GetComponent<HurtComponent>();
					goto IL_02dd;
				case 1:
					evt.AttackPoint = ((CSubSkillParam)(curSkillParam)).AttackPoint;
					evt.HurtPosCorrect = ((CSubSkillParam)(curSkillParam)).HurtPosCorrect;
					goto IL_0073;
				case 15:
					hurtComponent = (HurtComponent)obj6;
					if (skillComponent != null)
					{
						num = 2;
						continue;
					}
					goto IL_0073;
				case 14:
					obj3 = ((Entity)(unit)).GetComponent<SkillComponent>();
					goto IL_02cf;
				case 9:
					curSkillParam = ((HurtComponent)(hurtComponent)).AttackInfo.curSkillParam;
					if (curSkillParam != null)
					{
						num = 1;
						continue;
					}
					goto IL_0073;
				case 13:
					colliderComponent = (ColliderComponent)obj4;
					if (colliderComponent != null)
					{
						num = 3;
						continue;
					}
					goto IL_0446;
				case 17:
					obj2 = ((Entity)(defender)).GetComponent<ColliderComponent>();
					goto IL_0317;
				case 11:
					reference = ref reference2;
					num3 = 0;
					goto IL_0307;
				case 19:
					reference = ref reference2;
					num3 = ((Graph)(((SkillComponent)(skillComponent)).CurrentSkill)).graphId;
					goto IL_0307;
				case 6:
					colliderInfo2 = hitCollider;
					if (defender != null)
					{
						num = 17;
						continue;
					}
					obj2 = null;
					goto IL_0317;
				default:
					goto end_IL_000c;
				case 12:
					unit = attacker;
					if (attacker != null)
					{
						num = 4;
						continue;
					}
					goto IL_0215;
				case 5:
					goto IL_0239;
				case 4:
					if (((Unit)(attacker)).RootUnit != null)
					{
						num = 8;
						continue;
					}
					goto IL_0215;
				case 10:
					goto IL_02a4;
				case 3:
					{
						PooledObject<List<ColliderInfo>> pooledObject = ListPool<ColliderInfo>.Get(out *(List<ColliderInfo>*)((UIntPtr)(&list)));
						try
						{
							num = 0;
							while (true)
							{
								switch (num)
								{
								default:
									((ColliderComponent)(colliderComponent)).GetHurtColliders((List<ColliderInfo>)(list));
									num2 = ExprUtility.Multiply((-1691519837), (0));
									goto IL_03b9;
								case 4:
									num2 += 1;
									goto IL_03b9;
								case 3:
									if (colliderInfo.forceHurtEffectBox)
									{
										num = 1;
										continue;
									}
									goto IL_038a;
								case 1:
									colliderInfo2 = colliderInfo;
									break;
								case 5:
									colliderInfo = list[num2];
									if (colliderInfo != null)
									{
										num = 3;
										continue;
									}
									goto IL_038a;
								case 2:
									{
										if (num2 < list.Count)
										{
											num = 5;
											continue;
										}
										break;
									}
									IL_03b9:
									num = 2;
									continue;
									IL_038a:
									num = 4;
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
						goto IL_0446;
					}
					IL_0215:
					if (unit == null)
					{
						obj3 = null;
						goto IL_02cf;
					}
					num = 14;
					continue;
					IL_0073:
					num = 6;
					continue;
					IL_0307:
					skillGraphId = num3;
					reference3 = ref reference;
					num = 0;
					continue;
					IL_0317:
					obj4 = obj2;
					num = 13;
					continue;
					IL_02cf:
					obj5 = obj3;
					num = 16;
					continue;
					IL_0446:
					if (colliderInfo2 != null)
					{
						switch (0)
						{
						}
						evt.HurtCenter = ((ColliderInfo)(colliderInfo2)).Center;
						evt.HurtRotation = ((ColliderInfo)(colliderInfo2)).Rotation;
						evt.HurtSize = ((ColliderInfo)(colliderInfo2)).Size;
					}
					return;
					IL_02dd:
					obj6 = obj;
					num = 15;
					continue;
				}
				if (((SkillComponent)(skillComponent)).CurrentSkill == null)
				{
					reference2 = ref evt;
					num = 11;
				}
				else
				{
					reference2 = ref evt;
					num = 19;
				}
				continue;
				IL_02a4:
				evt.SelfPosOffset = ((SimpleMoveComponent)(simpleMoveComponent)).SelfPosOffset;
				goto IL_028c;
				IL_0239:
				evt.DefenderPosition = ((Unit)(defender)).Position;
				evt.DefenderRotation = ((Unit)(defender)).Rotation;
				simpleMoveComponent = ((Entity)(defender)).GetComponent<SimpleMoveComponent>();
				if (simpleMoveComponent != null)
				{
					num = 10;
					continue;
				}
				goto IL_028c;
				continue;
				end_IL_000c:
				break;
			}
			evt.AttackerPosition = ((Unit)(attacker)).Position;
			evt.AttackerRotation = ((Unit)(attacker)).Rotation;
			goto IL_0210;
			IL_0210:
			if (defender != null)
			{
				num = 5;
				goto IL_000c;
			}
			goto IL_028c;
		}

		[LogTrackIgnore]
		public unsafe static void FillHurtHitEffect(Unit attacker, Unit defender, EAttackResult attackResult, ref Evt_HurtHitEffect evt)
		{
			int num = 9;
			HurtComponent hurtComponent = default;
			object obj2 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				default:
					HurtSystem.FillHurtHitEffectReadOnly((Unit)(attacker), (Unit)(defender), (EAttackResult)((int)attackResult), ref *(Evt_HurtHitEffect*)((UIntPtr)Unsafe.AsPointer(ref evt)));
					if (defender == null)
					{
						obj = null;
						goto IL_017c;
					}
					num = 0;
					break;
				case 8:
					if (attackResult == (EAttackResult)5)
					{
						num = 1;
						break;
					}
					return;
				case 2:
					if (attackResult == (EAttackResult)ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 3;
						break;
					}
					goto IL_0069;
				case 0:
					obj = ((Entity)(defender)).GetComponent<HurtComponent>();
					goto IL_017c;
				case 6:
					evt.PlayCrushFx = (byte)(1) != 0;
					((HurtComponent)(hurtComponent)).CacheCrush = (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0;
					return;
				case 5:
					if (!string.IsNullOrEmpty(evt.EffectRes))
					{
						num = 2;
						break;
					}
					return;
				case 4:
					evt.PlayFocusFx = (byte)(1) != 0;
					((HurtComponent)(hurtComponent)).CacheFocus = (((byte)(0))) != 0;
					return;
				case 3:
					if (((HurtComponent)(hurtComponent)).CacheFocus)
					{
						num = 4;
						break;
					}
					goto IL_0069;
				case 7:
					hurtComponent = (HurtComponent)obj2;
					if (hurtComponent != null)
					{
						num = 5;
						break;
					}
					return;
				case 1:
					{
						if (((HurtComponent)(hurtComponent)).CacheCrush)
						{
							num = 6;
							break;
						}
						return;
					}
					IL_0069:
					num = 8;
					break;
					IL_017c:
					obj2 = obj;
					num = 7;
					break;
				}
			}
		}

		[LogTrackIgnore]
		public static void FillHurtHitEffectReadOnly(Unit attacker, Unit defender, EAttackResult attackResult, ref Evt_HurtHitEffect evt)
		{
			int num = 26;
			ref Evt_HurtHitEffect reference3 = default;
			EAttackDirType? attackDir = default;
			CSubSkill cSubSkill = default;
			Unit unit = default;
			CSubSkillParam cSubSkillParam = default;
			ref Evt_HurtHitEffect reference2 = default;
			object obj4 = default;
			ref Evt_HurtHitEffect reference6 = default;
			int num3 = default;
			HurtComponent hurtComponent = default;
			ref Evt_HurtHitEffect reference4 = default;
			int rootAttackerId = default;
			object obj = default;
			while (true)
			{
				int num2;
				ref Evt_HurtHitEffect reference;
				EAttackDirType? eAttackDirType;
				ref Evt_HurtHitEffect reference5;
				int num4;
				object obj2;
				object obj3;
				switch (num)
				{
				case 13:
					if (evt.jumpTextType != (JumpTextType)5)
					{
						num = 27;
						break;
					}
					goto IL_0170;
				case 23:
					reference3.AttackDir = attackDir;
					evt.EffectIgnoreHitbox = ((CSubSkill)(cSubSkill)).EffectIgnoreHitbox;
					evt.EffectOffset = new TSVector(((CSubSkill)(cSubSkill)).EffectOffsetX, ((CSubSkill)(cSubSkill)).EffectOffsetY, ((CSubSkill)(cSubSkill)).EffectOffsetZ);
					evt.EffectAngleX = ((CSubSkill)(cSubSkill)).EffectAngleX;
					evt.EffectAngleY = ((CSubSkill)(cSubSkill)).EffectAngleY;
					evt.EffectAngleZ = ((CSubSkill)(cSubSkill)).EffectAngleZ;
					goto IL_0481;
				case 14:
					num2 = 0;
					goto IL_0533;
				case 17:
					unit = ((Unit)(attacker)).RootUnit;
					goto IL_00aa;
				case 21:
					evt.DefenderPosition = ((Unit)(defender)).Position;
					evt.DefenderConfigId = ((Unit)(defender)).ConfigId;
					evt.IsParry = HurtSystem.IsParry((Unit)(defender), (EAttackResult)((int)attackResult));
					goto IL_0093;
				case 4:
				{
					CSubSkillParam cSubSkillParam2 = ((CSubSkill)(cSubSkill)).Param1;
					if (cSubSkillParam2 == null)
					{
						cSubSkillParam = cSubSkillParam2;
						reference2 = ref evt;
						num = 28;
					}
					else
					{
						cSubSkillParam = cSubSkillParam2;
						reference2 = ref evt;
						num = 19;
					}
					break;
				}
				case 11:
					cSubSkill = (CSubSkill)obj4;
					if (cSubSkill != null)
					{
						num = 4;
						break;
					}
					goto IL_0481;
				case 19:
					reference = ref reference2;
					eAttackDirType = ((CSubSkillParam)(cSubSkillParam)).AttackDir;
					goto IL_0523;
				default:
					evt.AttackResult = attackResult;
					unit = attacker;
					if (attacker != null)
					{
						num = 16;
						break;
					}
					goto IL_00aa;
				case 16:
					if (((Unit)(attacker)).RootUnit != null)
					{
						num = 17;
						break;
					}
					goto IL_00aa;
				case 1:
					reference5 = ref reference6;
					num4 = ((Unit)(unit)).LogicId;
					goto IL_04d7;
				case 20:
					evt.AttackerRotation = ((Unit)(attacker)).Rotation;
					goto IL_0448;
				case 18:
					num2 = ((((NumericComponent)(((Entity)(defender)).GetComponent<NumericComponent>())).GetFinalValue((ENumericId)(2))) > ((0)) ? 1 : 0);
					goto IL_0533;
				case 10:
					if (attackResult != (EAttackResult)3)
					{
						num = 2;
						break;
					}
					goto IL_04af;
				case 3:
				{
					bool flag = (byte)num3 != 0;
					if (((HurtComponent)(hurtComponent)).AttackInfo.curSkillParam == null)
					{
						goto IL_0170;
					}
					if (flag)
					{
						num = 9;
						break;
					}
					goto IL_0216;
				}
				case 22:
				{
					int num5 = HurtSystem.GetHurtEventId((Unit)(defender), (CSubSkill)(cSubSkill), (EAttackResult)((int)attackResult));
					(string, int) tuple = ((HurtComponent)(hurtComponent)).GetEffectPathByBattlePointID((Unit)(unit), (num5));
					string item = tuple.Item1;
					int item2 = tuple.Item2;
					evt.EffectRes = item;
					evt.EffectSoundId = item2;
					goto IL_0170;
				}
				case 0:
					if (unit == null)
					{
						reference6 = ref evt;
						num = 12;
					}
					else
					{
						reference6 = ref evt;
						num = 1;
					}
					break;
				case 12:
					reference5 = ref reference6;
					num4 = 0;
					goto IL_04d7;
				case 7:
					reference4.RootAttackerId = rootAttackerId;
					if (attacker != null)
					{
						num = 20;
						break;
					}
					goto IL_0448;
				case 9:
					if (((CSubSkill)(cSubSkill)).Param1 == null)
					{
						goto IL_0170;
					}
					goto IL_0216;
				case 5:
					obj2 = ((HurtComponent)(hurtComponent)).AttackInfo.SubSkillConfigClone;
					goto IL_04f5;
				case 27:
					if (string.IsNullOrEmpty(evt.EffectRes) && hurtComponent != null && cSubSkill != null && defender != null && unit != null)
					{
						num = 10;
						break;
					}
					goto IL_0170;
				case 15:
					if (attackResult != (EAttackResult)5)
					{
						num = 18;
						break;
					}
					goto IL_04af;
				case 28:
					reference = ref reference2;
					eAttackDirType = null;
					goto IL_0523;
				case 6:
					obj3 = ((Entity)(defender)).GetComponent<HurtComponent>();
					goto IL_04e7;
				case 8:
					hurtComponent = (HurtComponent)obj;
					if (hurtComponent != null)
					{
						num = 5;
						break;
					}
					obj2 = null;
					goto IL_04f5;
				case 2:
					if (attackResult != (EAttackResult)6)
					{
						num = 15;
						break;
					}
					goto IL_04af;
				case 24:
					evt.RootAttackerRotation = ((Unit)(unit)).Rotation;
					goto IL_01f7;
				case 25:
					{
						evt.JumpText = HurtSystem.BuildHitJumpText((Unit)(attacker));
						return;
					}
					IL_00aa:
					num = 0;
					break;
					IL_0523:
					attackDir = eAttackDirType;
					reference3 = ref reference;
					num = 23;
					break;
					IL_0533:
					num3 = num2;
					num = 3;
					break;
					IL_04f5:
					obj4 = obj2;
					num = 11;
					break;
					IL_0481:
					num = 13;
					break;
					IL_0093:
					if (defender == null)
					{
						obj3 = null;
						goto IL_04e7;
					}
					num = 6;
					break;
					IL_0216:
					num = 22;
					break;
					IL_04e7:
					obj = obj3;
					num = 8;
					break;
					IL_04af:
					num = 14;
					break;
					IL_0448:
					if (unit != null)
					{
						num = 24;
						break;
					}
					goto IL_01f7;
					IL_0170:
					num = 25;
					break;
					IL_01f7:
					if (defender != null)
					{
						num = 21;
						break;
					}
					goto IL_0093;
					IL_04d7:
					rootAttackerId = num4;
					reference4 = ref reference5;
					num = 7;
					break;
				}
			}
		}

		[LogTrackIgnore]
		private unsafe static BattleHitJumpText BuildHitJumpText(Unit attacker)
		{
			int num = 3;
			BattleHitJumpText result = default;
			AttackComponent attackComponent = default;
			Unit unit3 = default;
			AttackComponent attackComponent2 = default;
			Unit unit = default;
			NumericComponent numericComponent = default;
			while (true)
			{
				Unit unit2;
				Unit unit4;
				switch (num)
				{
				case 8:
					result.DurationInfo = attackComponent.dmgJmpTxtInfo;
					goto IL_013d;
				case 2:
					unit2 = unit3;
					attackComponent2 = ((Entity)(unit2)).GetComponent<AttackComponent>();
					if (attackComponent2 != null)
					{
						unit = unit2;
						num = 9;
						break;
					}
					goto IL_0182;
				case 9:
					unit2 = unit;
					result.AttackSessionId = ((AttackComponent)(attackComponent2)).AttackSessionId;
					goto IL_0182;
				case 7:
					if (((Unit)(attacker)).RootUnit != null)
					{
						num = 1;
						break;
					}
					unit4 = attacker;
					goto IL_0166;
				case 1:
					unit4 = ((Unit)(attacker)).RootUnit;
					goto IL_0166;
				case 6:
					result.HpDamage = ((NumericComponent)(numericComponent)).GetFinalValue((ENumericId)(31));
					result.GuardDamage = ((NumericComponent)(numericComponent)).GetFinalValue((ENumericId)(32));
					goto IL_007f;
				default:
					result = default;
					if (attacker != null)
					{
						num = 7;
						break;
					}
					return result;
				case 0:
					numericComponent = ((Entity)(unit)).GetComponent<NumericComponent>();
					if (numericComponent != null)
					{
						num = 6;
						break;
					}
					goto IL_007f;
				case 5:
					attackComponent = ((Entity)(attacker)).GetComponent<AttackComponent>();
					if (attackComponent != null)
					{
						num = 8;
						break;
					}
					goto IL_013d;
				case 4:
					{
						BattleModSources modSources = result.ModSources;
						FP fP = HurtSystem.HpDamageModificationIndicator((Unit)(attacker), ref *(BattleModSources*)((UIntPtr)(&modSources)), (result.HpDamage));
						FP fP2 = HurtSystem.GuardDamageModificationIndicator((Unit)(attacker), ref *(BattleModSources*)((UIntPtr)(&modSources)), (result.GuardDamage));
						result.ModSources = modSources;
						result.ModificationIndicator = (fP) + (fP2);
						return result;
					}
					IL_013d:
					num = 4;
					break;
					IL_007f:
					num = 5;
					break;
					IL_0182:
					unit = unit2;
					num = 0;
					break;
					IL_0166:
					unit3 = unit4;
					num = 2;
					break;
				}
			}
		}

		[LogTrackIgnore]
		private unsafe static FP HpDamageModificationIndicator(Unit attacker, ref BattleModSources sources, FP hpDamage)
		{
			int num = 3;
			FP fP = default;
			NumericComponent numericComponent = default;
			NumericInfo numericInfo2 = default;
			NumericInfo numericInfo = default;
			while (true)
			{
				NumericInfoArray numericInfoArray;
				switch (num)
				{
				case 5:
					fP = (fP) + (((NumericComponent)(numericComponent)).GetFinalValue((ENumericId)(0x663CB294 ^ 1715253903)));
					HurtSystem.AppendModSources((((NumericInfo)(numericInfo2)).ModifierList), ref *(BattleModSources*)((UIntPtr)Unsafe.AsPointer(ref sources)), (hpDamage));
					goto IL_002f;
				case 2:
					numericInfoArray = ((NumericComponent)(numericComponent)).NumericInfos;
					numericInfo = (*(NumericInfoArray*)((nint)(&numericInfoArray)))[(29)];
					if (numericInfo != null)
					{
						num = 0;
						break;
					}
					goto IL_0189;
				case 4:
					numericComponent = ((Entity)(attacker)).GetComponent<NumericComponent>();
					if (numericComponent != null)
					{
						num = 6;
						break;
					}
					goto IL_0189;
				case 6:
					numericInfoArray = ((NumericComponent)(numericComponent)).NumericInfos;
					numericInfo2 = (*(NumericInfoArray*)((nint)(&numericInfoArray)))[(ExprUtility.Xor((1715253908), (1715253903)))];
					if (numericInfo2 != null)
					{
						num = 5;
						break;
					}
					goto IL_002f;
				default:
					fP = FP.Zero;
					if ((hpDamage) <= ((0)) || attacker == null)
					{
						return fP;
					}
					num = 4;
					break;
				case 0:
					fP = (fP) + (((NumericComponent)(numericComponent)).GetFinalValue((ENumericId)(29)));
					HurtSystem.AppendModSources((((NumericInfo)(numericInfo)).ModifierList), ref *(BattleModSources*)((UIntPtr)Unsafe.AsPointer(ref sources)), (hpDamage));
					goto IL_0189;
				case 1:
					{
						HurtSystem.AppendTeamDamageSources((Unit)(attacker), ref *(BattleModSources*)((UIntPtr)Unsafe.AsPointer(ref sources)), (hpDamage), ref *(FP*)((UIntPtr)(&fP)), (((byte)(0))) != 0);
						return fP;
					}
					IL_002f:
					num = 2;
					break;
					IL_0189:
					num = 1;
					break;
				}
			}
		}

		[LogTrackIgnore]
		private unsafe static FP GuardDamageModificationIndicator(Unit attacker, ref BattleModSources sources, FP guardDamage)
		{
			int num = 2;
			FP fP = default;
			NumericComponent numericComponent = default;
			NumericInfo numericInfo2 = default;
			NumericInfo numericInfo = default;
			while (true)
			{
				NumericInfoArray numericInfoArray;
				switch (num)
				{
				case 6:
					fP = (fP) + (((NumericComponent)(numericComponent)).GetFinalValue((ENumericId)(0x23965891 ^ 597055631)));
					HurtSystem.AppendModSources((((NumericInfo)(numericInfo2)).ModifierList), ref *(BattleModSources*)((UIntPtr)Unsafe.AsPointer(ref sources)), (guardDamage));
					goto IL_0112;
				case 5:
					numericInfoArray = ((NumericComponent)(numericComponent)).NumericInfos;
					numericInfo2 = (*(NumericInfoArray*)((nint)(&numericInfoArray)))[(0x23965891 ^ 597055631)];
					if (numericInfo2 != null)
					{
						num = 6;
						break;
					}
					goto IL_0112;
				case 3:
					fP = (fP) + (((NumericComponent)(numericComponent)).GetFinalValue((ENumericId)(0x663CB294 ^ 1715253903)));
					HurtSystem.AppendModSources((((NumericInfo)(numericInfo)).ModifierList), ref *(BattleModSources*)((UIntPtr)Unsafe.AsPointer(ref sources)), (guardDamage));
					goto IL_00fa;
				case 4:
					numericInfoArray = ((NumericComponent)(numericComponent)).NumericInfos;
					numericInfo = (*(NumericInfoArray*)((nint)(&numericInfoArray)))[(0x663CB294 ^ 1715253903)];
					if (numericInfo != null)
					{
						num = 3;
						break;
					}
					goto IL_00fa;
				default:
					fP = FP.Zero;
					if ((guardDamage) <= ((ExprUtility.Multiply((-1691519837), (0)))) || attacker == null)
					{
						return fP;
					}
					num = 0;
					break;
				case 0:
					numericComponent = ((Entity)(attacker)).GetComponent<NumericComponent>();
					if (numericComponent != null)
					{
						num = 4;
						break;
					}
					goto IL_0112;
				case 1:
					{
						HurtSystem.AppendTeamDamageSources((Unit)(attacker), ref *(BattleModSources*)((UIntPtr)Unsafe.AsPointer(ref sources)), (guardDamage), ref *(FP*)((UIntPtr)(&fP)), (((byte)(1))) != 0);
						return fP;
					}
					IL_0112:
					num = 1;
					break;
					IL_00fa:
					num = 5;
					break;
				}
			}
		}

		[LogTrackIgnore]
		private unsafe static void AppendTeamDamageSources(Unit attacker, ref BattleModSources sources, FP damage, ref FP finalValue, bool guard)
		{
			int num = 8;
			TeamEntity teamEntity = default;
			object obj5 = default;
			TeamComponent teamComponent = default;
			object obj6 = default;
			NumericComponent numericComponent = default;
			NumericInfo numericInfo2 = default;
			Scene scene = default;
			ENumericId eNumericId = default;
			NumericInfo numericInfo = default;
			object obj2 = default;
			int num2 = default;
			while (true)
			{
				int num3;
				object obj3;
				object obj4;
				object obj;
				NumericInfoArray numericInfoArray;
				switch (num)
				{
				case 0:
					num3 = 29;
					goto IL_026a;
				case 9:
					num3 = ExprUtility.Xor((597055633), (597055631));
					goto IL_026a;
				case 4:
					teamEntity = (TeamEntity)obj5;
					if (teamEntity == null)
					{
						obj3 = null;
						goto IL_025c;
					}
					num = 11;
					break;
				case 6:
					obj4 = ((TeamComponent)(teamComponent)).GetTeamByUnit((Unit)(attacker));
					goto IL_024e;
				case 7:
					teamComponent = (TeamComponent)obj6;
					if (teamComponent == null)
					{
						obj4 = null;
						goto IL_024e;
					}
					num = 6;
					break;
				case 2:
					finalValue = (finalValue) + (((NumericComponent)(numericComponent)).GetFinalValue((ENumericId)(0x663CB294 ^ 1715253903)));
					HurtSystem.AppendModSources((((NumericInfo)(numericInfo2)).ModifierList), ref *(BattleModSources*)((UIntPtr)Unsafe.AsPointer(ref sources)), (damage));
					goto IL_0070;
				default:
					scene = ((Entity)(attacker)).CurrentScene();
					if (scene == null)
					{
						obj = null;
						goto IL_0240;
					}
					num = 5;
					break;
				case 1:
					numericInfoArray = ((NumericComponent)(numericComponent)).NumericInfos;
					numericInfo2 = (*(NumericInfoArray*)((nint)(&numericInfoArray)))[(0x663CB294 ^ 1715253903)];
					if (numericInfo2 != null)
					{
						num = 2;
						break;
					}
					goto IL_0070;
				case 12:
					finalValue = (finalValue) + (((NumericComponent)(numericComponent)).GetFinalValue((ENumericId)((int)eNumericId)));
					HurtSystem.AppendModSources((((NumericInfo)(numericInfo)).ModifierList), ref *(BattleModSources*)((UIntPtr)Unsafe.AsPointer(ref sources)), (damage));
					return;
				case 11:
					obj3 = ((Entity)(teamEntity)).GetComponent<NumericComponent>();
					goto IL_025c;
				case 3:
					numericComponent = (NumericComponent)obj2;
					if (numericComponent != null)
					{
						num = 1;
						break;
					}
					return;
				case 5:
					obj = ((Entity)(scene)).GetComponent<TeamComponent>();
					goto IL_0240;
				case 10:
					{
						eNumericId = (ENumericId)num2;
						numericInfoArray = ((NumericComponent)(numericComponent)).NumericInfos;
						numericInfo = (*(NumericInfoArray*)((nint)(&numericInfoArray)))[((int)eNumericId)];
						if (numericInfo != null)
						{
							num = 12;
							break;
						}
						return;
					}
					IL_026a:
					num2 = num3;
					num = 10;
					break;
					IL_024e:
					obj5 = obj4;
					num = 4;
					break;
					IL_0240:
					obj6 = obj;
					num = 7;
					break;
					IL_0070:
					num = ((!guard) ? 0 : 9);
					break;
					IL_025c:
					obj2 = obj3;
					num = 3;
					break;
				}
			}
		}

		[LogTrackIgnore]
		private unsafe static void AppendModSources(ModifierList[] lists, ref BattleModSources sources, FP value)
		{
			PassiveSkillInstance ownerSkill = default;
			int num3 = default;
			NumericOp numericOp = default;
			ModifierList modifierList = default;
			VGame.Battle.Model.BuffGraph buffGraph = default;
			int num2 = default;
						goto __obf_state_11_default;
			__obf_state_11_4:
				if (!((BattleModSources*)((nint)Unsafe.AsPointer(ref sources)))->Add((((PassiveSkillInstance)(ownerSkill)).skill.SourceID), (((PassiveSkillInstance)(ownerSkill)).skill.level)))
				{
					return;
				}
				goto __obf_state_11_7;
			__obf_state_11_3:
				num3 = ExprUtility.Multiply((-1691519837), (0));
				goto IL_0149;
			__obf_state_11_0:
				numericOp = ((ModifierList)(modifierList)).Get((num3));
				if (numericOp.owner != null)
				{
					goto __obf_state_11_5;
				}
				goto IL_00ef;
			__obf_state_11_5:
				buffGraph = numericOp.owner as VGame.Battle.Model.BuffGraph;
				if (buffGraph == null)
				{
					return;
				}
				goto __obf_state_11_1;
			__obf_state_11_1:
				if (buffGraph.buff == null)
				{
					return;
				}
				goto __obf_state_11_11;
			__obf_state_11_8:
				if (num3 >= ((ModifierList)(modifierList)).Count)
				{
					goto IL_00ef;
				}
				goto __obf_state_11_0;
			__obf_state_11_default:
				if ((value) <= ((0)) || lists == null)
				{
					return;
				}
				goto __obf_state_11_2;
			__obf_state_11_9:
				modifierList = lists[ModParts[num2]];
				if (modifierList != null)
				{
					goto __obf_state_11_3;
				}
				goto IL_00ef;
			__obf_state_11_7:
				num3 += 1;
				goto IL_0149;
			__obf_state_11_10:
				if (num2 < ModParts.Length)
				{
					goto __obf_state_11_9;
				}
				return;
			__obf_state_11_11:
				ownerSkill = buffGraph.buff.ownerSkill;
				if (ownerSkill == null)
				{
					return;
				}
				goto __obf_state_11_4;
			__obf_state_11_2:
				num2 = ExprUtility.Multiply((-1691519837), (0));
				goto IL_01ce;
			__obf_state_11_12:
				{
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_01ce;
				}
			IL_01ce:
				goto __obf_state_11_10;
			IL_0149:
				goto __obf_state_11_8;
			IL_00ef:
				goto __obf_state_11_12;


		}

		static HurtSystem()
		{
			int[] array = new int[4];
			EncryptionService<DefaultStaticEncryptionScope>.DecryptInitializeArray(array, __ldtoken(<PrivateImplementationDetails>.5B3F9EC0646608DAE43294162F92F82B97E7011A2BFA51A25FE477D18BDC6B21), 16, 201, 520859039);
			ModParts = array;
		}
	}
}
