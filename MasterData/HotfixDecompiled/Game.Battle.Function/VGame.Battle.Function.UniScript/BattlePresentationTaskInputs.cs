namespace VGame.Battle.Function.UniScript
{
	public static class BattlePresentationTaskInputs
	{
		private static readonly Func<IUniAgent, string, PresentationTaskInput> captureText = CaptureText;

		private static readonly Func<IUniAgent, string, PresentationTaskInput> captureHurtEffect = CaptureHurtEffect;

		private static readonly Func<IUniAgent, string, PresentationTaskInput> captureRound = CaptureRound;

		private static readonly Func<IUniAgent, string, PresentationTaskInput> captureBattleItemFixedTime = CaptureBattleItemFixedTime;

		public static PresentationTaskInputRequest Round => new PresentationTaskInputRequest(captureRound, null);

		public static PresentationTaskInputRequest BattleItemFixedTime => new PresentationTaskInputRequest(captureBattleItemFixedTime, null);

		public static PresentationTaskInputRequest Text(bool replace, string key)
		{
			int num = 1;
			Func<IUniAgent, string, PresentationTaskInput> func2 = default;
			Func<IUniAgent, string, PresentationTaskInput> capture = default;
			object key2 = default;
			while (true)
			{
				Func<IUniAgent, string, PresentationTaskInput> func;
				object obj;
				switch (num)
				{
				case 3:
					func = func2;
					obj = null;
					goto IL_004a;
				case 2:
					func = func2;
					obj = key;
					goto IL_004a;
				case 0:
					{
						return new PresentationTaskInputRequest(capture, (string)key2);
					}
					IL_004a:
					key2 = obj;
					capture = func;
					num = 0;
					continue;
				}
				Func<IUniAgent, string, PresentationTaskInput> func3 = captureText;
				if (!replace)
				{
					func2 = func3;
					num = 3;
				}
				else
				{
					func2 = func3;
					num = 2;
				}
			}
		}

		public static PresentationTaskInputRequest HurtEffect(string resource)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 2:
					return new PresentationTaskInputRequest(captureHurtEffect, resource);
				case 0:
					return default;
				}
				num = (string.IsNullOrEmpty(resource) ? 0 : 2);
			}
		}

		private unsafe static PresentationTaskInput CaptureBattleItemFixedTime(IUniAgent owner, string key)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_002e;
			IL_002e:
			num = 4;
			goto IL_0008;
			IL_0008:
			UnitTimeComponent unitTimeComponent = default;
			Unit unit = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					unitTimeComponent = ((Entity)(unit)).GetComponent<UnitTimeComponent>();
					if (unitTimeComponent == null)
					{
						return null;
					}
					num = 3;
					continue;
				case 4:
					unit = owner as Unit;
					if (unit != null)
					{
						num = 2;
						continue;
					}
					goto IL_0066;
				case 2:
					if (((Unit)(unit)).Type == (EEntityType)2)
					{
						num = 1;
						continue;
					}
					goto IL_0066;
				case 3:
					{
						FP fP = ((UnitTimeComponent)(unitTimeComponent)).FixedTime;
						return PresentationTaskInput.Store((Scene)(((Entity)(unit)).DomainScene()), in *(FP*)((UIntPtr)(&fP)));
					}
					IL_0066:
					return null;
				}
				break;
			}
			TraceRt.E0((470460239));
			goto IL_002e;
		}

		private unsafe static PresentationTaskInput CaptureRound(IUniAgent owner, string key)
		{
			int num;
			if (TraceRt.On)
			{
				num = 6;
				goto IL_000c;
			}
			goto IL_00e6;
			IL_00e6:
			num = 7;
			goto IL_000c;
			IL_000c:
			BattleScriptComponent battleScriptComponent = default;
			RoundEffectInput roundEffectInput = default;
			TeamEntity teamEntity = default;
			Scene scene = default;
			Scene scene8 = default;
			ref RoundEffectInput reference4 = default;
			int lastLeft = default;
			Vector2_Int vector2_Int2 = default;
			ref RoundEffectInput reference5 = default;
			Scene scene9 = default;
			Scene scene3 = default;
			ref RoundEffectInput reference2 = default;
			Vector2_Int vector2_Int = default;
			Scene scene5 = default;
			ref RoundEffectInput reference3 = default;
			int lastRight = default;
			while (true)
			{
				Scene scene4;
				Scene scene2;
				ref RoundEffectInput reference;
				int num2;
				Scene scene10;
				ref RoundEffectInput reference6;
				int num3;
				switch (num)
				{
				case 7:
					scene4 = ((IBattleWorldOutput)(((BattleExecutionContext)(BattleExecutionContext.Current)).World)).Scene;
					battleScriptComponent = ((Entity)(scene4)).GetComponent<BattleScriptComponent>();
					roundEffectInput = new RoundEffectInput
					{
						CurrentRound = ((BattleScriptComponent)(battleScriptComponent)).CurRound
					};
					teamEntity = ((TeamComponent)(((Entity)(scene4)).GetComponent<TeamComponent>())).GetLocalMyTeam();
					if (teamEntity != null)
					{
						scene = scene4;
						num = 10;
						continue;
					}
					goto IL_027d;
				case 5:
				{
					Scene scene7 = scene8;
					reference4.LastLeft = lastLeft;
					if (vector2_Int2.y <= vector2_Int2.x)
					{
						reference5 = ref roundEffectInput;
						scene9 = scene7;
						num = 9;
					}
					else
					{
						reference5 = ref roundEffectInput;
						scene9 = scene7;
						num = 2;
					}
					continue;
				}
				case 8:
					scene2 = scene3;
					reference = ref reference2;
					num2 = vector2_Int.x - (1);
					goto IL_0239;
				case 2:
					scene10 = scene9;
					reference6 = ref reference5;
					num3 = vector2_Int.y - (1);
					goto IL_026b;
				case 9:
					scene10 = scene9;
					reference6 = ref reference5;
					num3 = vector2_Int.y;
					goto IL_026b;
				case 10:
					scene4 = scene;
					if (((BattleScriptComponent)(battleScriptComponent)).GetTeamIdx((TeamEntity)(teamEntity)) >= 0)
					{
						scene = scene4;
						num = 1;
						continue;
					}
					goto IL_027d;
				case 1:
				{
					Scene scene6 = scene;
					vector2_Int = ((BattleScriptComponent)(battleScriptComponent)).GetTotalRoundSource((TeamEntity)(teamEntity));
					vector2_Int2 = ((BattleScriptComponent)(battleScriptComponent)).GetCurRoundSource((TeamEntity)(teamEntity));
					roundEffectInput.HasScore = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					roundEffectInput.ScoreLeft = vector2_Int.x;
					roundEffectInput.ScoreRight = vector2_Int.y;
					if (vector2_Int2.x <= vector2_Int2.y)
					{
						reference2 = ref roundEffectInput;
						scene3 = scene6;
						num = 0;
					}
					else
					{
						reference2 = ref roundEffectInput;
						scene3 = scene6;
						num = 8;
					}
					continue;
				}
				case 3:
					scene4 = scene5;
					reference3.LastRight = lastRight;
					goto IL_027d;
				case 0:
					scene2 = scene3;
					reference = ref reference2;
					num2 = vector2_Int.x;
					goto IL_0239;
				case 4:
					{
						return PresentationTaskInput.Store((Scene)(scene), in *(RoundEffectInput*)((UIntPtr)(&roundEffectInput)));
					}
					IL_027d:
					scene = scene4;
					num = 4;
					continue;
					IL_026b:
					lastRight = num3;
					reference3 = ref reference6;
					scene5 = scene10;
					num = 3;
					continue;
					IL_0239:
					lastLeft = num2;
					reference4 = ref reference;
					scene8 = scene2;
					num = 5;
					continue;
				}
				break;
			}
			TraceRt.E0((396624683));
			goto IL_00e6;
		}

		private unsafe static PresentationTaskInput CaptureText(IUniAgent owner, string key)
		{
			int num;
			if (TraceRt.On)
			{
				num = 11;
				goto IL_000b;
			}
			goto IL_00c2;
			IL_00c2:
			num = 22;
			goto IL_000b;
			IL_000b:
			object obj12 = default;
			object obj14 = default;
			object obj15 = default;
			object obj16 = default;
			object obj10 = default;
			object obj26 = default;
			object obj9 = default;
			object obj4 = default;
			Unit unit = default;
			object obj25 = default;
			IBattleWorldOutput battleWorldOutput2 = default;
			Entity entity = default;
			BlackboardComponent blackboardComponent = default;
			object obj23 = default;
			object obj24 = default;
			object obj7 = default;
			object obj6 = default;
			BattleExecutionContext battleExecutionContext2 = default;
			object obj2 = default;
			int num2 = default;
			while (true)
			{
				object obj17;
				object obj18;
				object obj21;
				object obj8;
				object obj3;
				object obj5;
				object obj27;
				int num3;
				object obj19;
				object obj20;
				switch (num)
				{
				case 2:
				{
					object obj11 = obj12;
					object obj13 = obj14;
					if (obj13 == null)
					{
						obj15 = obj13;
						obj16 = obj11;
						num = 6;
					}
					else
					{
						obj15 = obj13;
						obj16 = obj11;
						num = 15;
					}
					continue;
				}
				case 19:
				{
					object obj31 = obj10;
					if (key == null)
					{
						obj26 = obj31;
						num = 4;
					}
					else
					{
						obj26 = obj31;
						num = 10;
					}
					continue;
				}
				case 6:
					obj17 = obj16;
					obj18 = null;
					goto IL_02fa;
				case 8:
					obj21 = null;
					goto IL_0245;
				case 0:
					obj8 = obj9;
					if (obj8 == null)
					{
						obj10 = obj8;
						num = 12;
						continue;
					}
					goto IL_0279;
				case 21:
					obj3 = obj4;
					obj5 = null;
					goto IL_02be;
				case 10:
				{
					object obj29 = obj26;
					Unit obj30 = owner as Unit;
					if (obj30 == null)
					{
						unit = obj30;
						obj4 = obj29;
						num = 21;
					}
					else
					{
						unit = obj30;
						obj4 = obj29;
						num = 5;
					}
					continue;
				}
				case 14:
					obj27 = obj25;
					num3 = 0;
					goto IL_0323;
				case 3:
					obj8 = null;
					goto IL_0279;
				case 7:
					obj21 = ((IBattleWorldOutput)(battleWorldOutput2)).Scene;
					goto IL_0245;
				case 12:
				{
					Entity obj28 = owner as Entity;
					if (obj28 == null)
					{
						entity = obj28;
						num = 3;
					}
					else
					{
						entity = obj28;
						num = 9;
					}
					continue;
				}
				case 1:
					obj27 = obj25;
					num3 = ((((BlackboardComponent)(blackboardComponent)).GetFP((string)(key))) > ((ExprUtility.Multiply((-1691519837), (0)))) ? 1 : 0);
					goto IL_0323;
				case 4:
					obj19 = obj26;
					obj20 = null;
					goto IL_02cd;
				case 17:
				{
					object obj22 = obj23;
					blackboardComponent = (BlackboardComponent)obj24;
					if (blackboardComponent != null)
					{
						obj25 = obj22;
						num = 1;
					}
					else
					{
						obj25 = obj22;
						num = 14;
					}
					continue;
				}
				case 13:
					obj21 = null;
					goto IL_0245;
				case 9:
					obj8 = ((Entity)(entity)).DomainScene();
					goto IL_0279;
				case 20:
					obj19 = obj7;
					obj20 = obj6 as Unit;
					goto IL_02cd;
				case 15:
					obj17 = obj16;
					obj18 = ((Entity)(obj15)).GetComponent<BlackboardComponent>();
					goto IL_02fa;
				case 16:
				{
					IBattleWorldOutput battleWorldOutput = ((BattleExecutionContext)(battleExecutionContext2)).World;
					if (battleWorldOutput == null)
					{
						battleWorldOutput2 = battleWorldOutput;
						num = 13;
					}
					else
					{
						battleWorldOutput2 = battleWorldOutput;
						num = 7;
					}
					continue;
				}
				case 5:
					obj3 = obj4;
					obj5 = ((Entity)(unit)).GetRelativeEntity((((byte)(0))) != 0, (((byte)(0))) != 0);
					goto IL_02be;
				case 22:
				{
					BattleExecutionContext battleExecutionContext = BattleExecutionContext.Current;
					if (battleExecutionContext == null)
					{
						battleExecutionContext2 = battleExecutionContext;
						num = 8;
					}
					else
					{
						battleExecutionContext2 = battleExecutionContext;
						num = 16;
					}
					continue;
				}
				case 18:
					{
						object obj = obj2;
						bool flag = (byte)num2 != 0;
						return PresentationTaskInput.Store((Scene)(obj), in *(bool*)((UIntPtr)(&flag)));
					}
					IL_02be:
					obj6 = obj5;
					obj7 = obj3;
					num = 20;
					continue;
					IL_0279:
					obj10 = obj8;
					num = 19;
					continue;
					IL_02cd:
					obj14 = obj20;
					obj12 = obj19;
					num = 2;
					continue;
					IL_0245:
					obj9 = obj21;
					num = 0;
					continue;
					IL_0323:
					num2 = num3;
					obj2 = obj27;
					num = 18;
					continue;
					IL_02fa:
					obj24 = obj18;
					obj23 = obj17;
					num = 17;
					continue;
				}
				break;
			}
			TraceRt.E0((474649842));
			goto IL_00c2;
		}

		private unsafe static PresentationTaskInput CaptureHurtEffect(IUniAgent owner, string resource)
		{
			int num;
			if (TraceRt.On)
			{
				num = 6;
				goto IL_0008;
			}
			goto IL_0095;
			IL_0095:
			num = 3;
			goto IL_0008;
			IL_0008:
			Entity entity = default;
			Scene scene = default;
			Evt_HurtHitEffect evt_HurtHitEffect = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					entity = ((Entity)(entity)).Parent;
					goto IL_0037;
				case 0:
					return PresentationTaskInput.Store((Scene)(scene), in *(Evt_HurtHitEffect*)((UIntPtr)(&evt_HurtHitEffect)));
				case 2:
					if (!(entity is IViewMirrorSource))
					{
						num = 4;
						continue;
					}
					goto IL_00e0;
				case 3:
					entity = owner as Entity;
					goto IL_0037;
				case 1:
					if (!(entity is ITeamIdSource))
					{
						num = 2;
						continue;
					}
					goto IL_00e0;
				case 5:
					{
						if (!BattlePresentationTaskInputs.TryReadHurtEffect((Entity)(entity), (string)(resource), out *(Scene*)((UIntPtr)(&scene)), out *(Evt_HurtHitEffect*)((UIntPtr)(&evt_HurtHitEffect))))
						{
							return null;
						}
						num = 0;
						continue;
					}
					IL_0037:
					if (entity != null)
					{
						num = 1;
						continue;
					}
					return null;
					IL_00e0:
					num = 5;
					continue;
				}
				break;
			}
			TraceRt.E0((95668667));
			goto IL_0095;
		}

		public unsafe static bool TryReadHurtEffect(Entity owner, string resource, out Scene scene, out Evt_HurtHitEffect effect)
		{
			int num;
			if (TraceRt.On)
			{
				num = 9;
				goto IL_000c;
			}
			goto IL_019c;
			IL_019c:
			num = 5;
			goto IL_000c;
			IL_000c:
			Unit unit2 = default;
			object obj3 = default;
			HurtComponent hurtComponent = default;
			Unit unit3 = default;
			AttackComponent attackComponent2 = default;
			Unit unit = default;
			object obj = default;
			int num2 = default;
			while (true)
			{
				Unit unit4;
				object obj4;
				object obj2;
				int num3;
				switch (num)
				{
				case 2:
					unit4 = unit2;
					goto IL_01fa;
				case 3:
					unit2 = (Unit)obj3;
					num = ((unit2 != null) ? 10 : 6);
					continue;
				case 7:
					obj4 = ((Entity)(owner)).GetRelativeEntity((((byte)(0))) != 0, (((byte)(0))) != 0);
					goto IL_01b4;
				case 14:
					obj2 = ((HurtComponent)(hurtComponent)).AttackInfo.Attacker;
					goto IL_01de;
				case 0:
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0224;
				case 10:
					unit4 = ((Unit)(unit2)).RootUnit;
					if (unit4 == null)
					{
						unit3 = unit4;
						num = 2;
						continue;
					}
					goto IL_01fa;
				case 5:
					scene = null;
					effect = default;
					if (owner != null)
					{
						num = 7;
						continue;
					}
					obj4 = null;
					goto IL_01b4;
				case 4:
					num3 = (int)((AttackComponent)(attackComponent2)).AttackResult;
					goto IL_0224;
				case 12:
				{
					HurtComponent hurtComponent2 = ((Entity)(unit)).GetComponent<HurtComponent>();
					if (hurtComponent2 == null)
					{
						hurtComponent = hurtComponent2;
						num = 13;
					}
					else
					{
						hurtComponent = hurtComponent2;
						num = 14;
					}
					continue;
				}
				case 6:
					return (byte)(0) != 0;
				case 13:
					obj2 = null;
					goto IL_01de;
				case 11:
				{
					AttackComponent attackComponent = ((Entity)(unit3)).GetComponent<AttackComponent>();
					if (attackComponent == null)
					{
						attackComponent2 = attackComponent;
						num = 0;
					}
					else
					{
						attackComponent2 = attackComponent;
						num = 4;
					}
					continue;
				}
				case 1:
					unit = obj as Unit;
					if (unit != null)
					{
						num = 12;
						continue;
					}
					obj2 = null;
					goto IL_01de;
				case 8:
					{
						EAttackResult eAttackResult = (EAttackResult)num2;
						scene = ((Entity)(unit)).DomainScene();
						effect = new Evt_HurtHitEffect
						{
							AttackerId = ((Unit)(unit2)).LogicId,
							DefenderId = ((Unit)(unit)).LogicId,
							jumpTextType = (JumpTextType)(0),
							EffectRes = resource
						};
						HurtSystem.FillHurtHitEffectReadOnly((Unit)(unit2), (Unit)(unit), (EAttackResult)((int)eAttackResult), ref *(Evt_HurtHitEffect*)((UIntPtr)Unsafe.AsPointer(ref effect)));
						return (byte)(1) != 0;
					}
					IL_0224:
					num2 = num3;
					num = 8;
					continue;
					IL_01de:
					obj3 = obj2;
					num = 3;
					continue;
					IL_01b4:
					obj = obj4;
					num = 1;
					continue;
					IL_01fa:
					unit3 = unit4;
					num = 11;
					continue;
				}
				break;
			}
			TraceRt.E0((11829893));
			goto IL_019c;
		}
	}
}
