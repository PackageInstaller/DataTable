namespace VGame.Battle.Function
{
	public static class BattleTestHooks
	{
		public readonly struct NumericSnapshot
		{
			private readonly BattleTestSession session;

			private readonly NumericComponent numeric;

			private readonly ENumericId id;

			public readonly Entity Owner;

			public readonly FP Before;

			internal NumericSnapshot(BattleTestSession session, Entity owner, NumericComponent numeric, ENumericId id)
			{
				this.session = session;
				this.numeric = numeric;
				this.id = id;
				Owner = owner;
				Before = ((NumericComponent)(numeric)).GetFinalValue((ENumericId)((int)id));
			}

			public bool TryRead(out FP after)
			{
				int num;
				if (TraceRt.On)
				{
					num = 3;
					goto IL_0008;
				}
				goto IL_0094;
				IL_0094:
				num = 1;
				goto IL_0008;
				IL_0008:
				while (true)
				{
					switch (num)
					{
					case 5:
						if (((Entity)(numeric)).IsDisposed)
						{
							goto IL_00f0;
						}
						num = 2;
						continue;
					case 1:
						after = default;
						if (session != null)
						{
							num = 6;
							continue;
						}
						goto IL_00f0;
					case 6:
						if (session == BattleTestHooks.Observer((Entity)(Owner)))
						{
							num = 4;
							continue;
						}
						goto IL_00f0;
					case 4:
						if (numeric != null)
						{
							num = 5;
							continue;
						}
						goto IL_00f0;
					case 0:
						return (byte)(0) != 0;
					case 2:
						{
							after = ((NumericComponent)(numeric)).GetFinalValue((ENumericId)((int)id));
							return (byte)(1) != 0;
						}
						IL_00f0:
						num = 0;
						continue;
					}
					break;
				}
				TraceRt.E0((ExprUtility.Xor((234159858), (105750715))));
				goto IL_0094;
			}
		}

		public readonly struct DamageSnapshot
		{
			internal readonly NumericSnapshot Guard;

			internal readonly NumericSnapshot Hp;

			internal DamageSnapshot(NumericSnapshot guard, NumericSnapshot hp)
			{
				Guard = guard;
				Hp = hp;
			}
		}

		private static BattleTestSession Observer(Entity target)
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
				return null;
			}
			TraceRt.E0((452269295));
			goto IL_0029;
		}

		public static void BindAttack(Unit nativeActor)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_000c;
			}
			goto IL_0219;
			IL_0219:
			num = 1;
			goto IL_000c;
			IL_000c:
			cfg.action.EActionType eActionType = default;
			BattleTestSession battleTestSession = default;
			FSMComponent fSMComponent2 = default;
			Unit unit3 = default;
			object obj3 = default;
			int num4 = default;
			Unit unit4 = default;
			object obj4 = default;
			BattleScriptComponent battleScriptComponent = default;
			BattleTurnInfo battleTurnInfo = default;
			Unit unit = default;
			object obj = default;
			int num2 = default;
			while (true)
			{
				string text;
				int num3;
				Unit unit2;
				object obj2;
				int num5;
				switch (num)
				{
				case 11:
					if (eActionType != (cfg.action.EActionType)16)
					{
						num = 4;
						continue;
					}
					goto IL_0212;
				case 10:
					if (!((BattleTestSession)(battleTestSession)).ControlsEnabled)
					{
						return;
					}
					num = 13;
					continue;
				case 9:
					text = ((eActionType != (cfg.action.EActionType)(12)) ? "unknown" : "perform");
					goto IL_0295;
				case 15:
					if (eActionType != (cfg.action.EActionType)(0x7FE0CA88 ^ 2145438343))
					{
						num = 11;
						continue;
					}
					goto IL_0212;
				case 1:
					battleTestSession = BattleTestHooks.Observer((Entity)(nativeActor));
					if (battleTestSession != null)
					{
						num = 10;
						continue;
					}
					return;
				case 12:
					if (eActionType != (cfg.action.EActionType)18)
					{
						num = 14;
						continue;
					}
					goto IL_0212;
				case 5:
					num3 = (int)((FSMComponent)(fSMComponent2)).CurrentRootStateTag();
					goto IL_0287;
				case 4:
					if (eActionType != (cfg.action.EActionType)17)
					{
						num = 12;
						continue;
					}
					goto IL_0212;
				case 3:
					unit2 = unit3;
					obj2 = obj3;
					num5 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_02c7;
				case 2:
					eActionType = (cfg.action.EActionType)num4;
					if (nativeActor != unit4)
					{
						text = "puppet";
						goto IL_0295;
					}
					num = 15;
					continue;
				case 16:
				{
					string text2 = (string)obj4;
					BattleTurnInfo battleTurnInfo2 = ((BattleScriptComponent)(battleScriptComponent)).GetTurnInfo();
					if (battleTurnInfo2 == null)
					{
						battleTurnInfo = battleTurnInfo2;
						obj3 = text2;
						unit3 = nativeActor;
						num = 3;
					}
					else
					{
						battleTurnInfo = battleTurnInfo2;
						obj3 = text2;
						unit3 = nativeActor;
						num = 6;
					}
					continue;
				}
				case 13:
				{
					unit4 = ((Unit)(nativeActor)).RootUnit;
					battleScriptComponent = ((Entity)(((Entity)(unit4)).CurrentScene())).GetComponent<BattleScriptComponent>();
					FSMComponent fSMComponent = ((Entity)(nativeActor)).GetComponent<FSMComponent>();
					if (fSMComponent == null)
					{
						fSMComponent2 = fSMComponent;
						num = 8;
					}
					else
					{
						fSMComponent2 = fSMComponent;
						num = 5;
					}
					continue;
				}
				case 6:
					unit2 = unit3;
					obj2 = obj3;
					num5 = ((BattleTurnInfo)(battleTurnInfo)).pskillID;
					goto IL_02c7;
				case 14:
					if (eActionType != (cfg.action.EActionType)3)
					{
						num = 9;
						continue;
					}
					text = "normal";
					goto IL_0295;
				case 8:
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0287;
				case 7:
					{
						BattleTestSession.BindAttack((Unit)(unit), (string)(obj), (num2));
						return;
					}
					IL_0287:
					num4 = num3;
					num = 2;
					continue;
					IL_0295:
					obj4 = text;
					num = 16;
					continue;
					IL_0212:
					text = "assist";
					goto IL_0295;
					IL_02c7:
					num2 = num5;
					obj = obj2;
					unit = unit2;
					num = 7;
					continue;
				}
				break;
			}
			TraceRt.E0((287917359));
			goto IL_0219;
		}

		public static NumericSnapshot BeforeNumeric(Entity owner, NumericComponent numeric, ENumericId id)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_005d;
			IL_005d:
			num = 2;
			goto IL_0008;
			IL_0008:
			BattleTestSession battleTestSession = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					battleTestSession = BattleTestHooks.Observer((Entity)(owner));
					num = ((battleTestSession == null) ? 3 : 1);
					continue;
				case 1:
					return new NumericSnapshot(battleTestSession, owner, numeric, id);
				case 3:
					return default;
				}
				break;
			}
			TraceRt.E0((293817039));
			goto IL_005d;
		}

		public unsafe static void TokenChanged(in NumericSnapshot snapshot, int token, int requested, PassiveSkillInstance source, bool useOnly = false)
		{
			int num;
			if (TraceRt.On)
			{
				num = 15;
				goto IL_000c;
			}
			goto IL_0161;
			IL_0161:
			num = 2;
			goto IL_000c;
			IL_000c:
			FP fP2 = default;
			int num4 = default;
			int num5 = default;
			Entity entity12 = default;
			Entity entity13 = default;
			object obj17 = default;
			int num18 = default;
			FP fP7 = default;
			object obj16 = default;
			int num17 = default;
			Entity entity4 = default;
			object obj5 = default;
			int num6 = default;
			Entity entity6 = default;
			object obj7 = default;
			int num10 = default;
			int num9 = default;
			object obj15 = default;
			FP fP6 = default;
			int num15 = default;
			object obj13 = default;
			Entity entity10 = default;
			object obj11 = default;
			FP fP4 = default;
			int num12 = default;
			object obj9 = default;
			Entity entity8 = default;
			Entity entity3 = default;
			object obj4 = default;
			Entity entity = default;
			object obj = default;
			int num2 = default;
			FP fP = default;
			object obj2 = default;
			int num3 = default;
			while (true)
			{
				FP fP10;
				Entity entity16;
				Entity entity5;
				object obj6;
				int num7;
				int num8;
				Entity entity11;
				string text;
				Entity entity9;
				object obj12;
				int num14;
				FP fP5;
				object obj14;
				int num16;
				Entity entity7;
				object obj8;
				int num11;
				FP fP3;
				object obj10;
				int num13;
				switch (num)
				{
				case 2:
					if (!((BattleTestHooks.NumericSnapshot*)((nint)Unsafe.AsPointer(ref snapshot)))->TryRead(out *(FP*)((UIntPtr)(&fP2))))
					{
						return;
					}
					num = 8;
					continue;
				case 8:
					fP10 = snapshot.Before;
					num4 = ((FP*)((nint)(&fP10)))->AsInt();
					num5 = ((FP*)((nint)(&fP2)))->AsInt();
					entity16 = snapshot.Owner;
					if (!useOnly)
					{
						entity12 = entity16;
						num = 1;
						continue;
					}
					goto IL_02db;
				case 4:
					if (requested > num5 - num4)
					{
						num = 16;
						continue;
					}
					return;
				case 12:
				{
					Entity entity14 = entity13;
					object obj18 = obj17;
					int num19 = num18;
					FP fP9 = fP7;
					object obj19 = obj16;
					int num20 = num17;
					long num21 = 0;
					fP10 = default;
					FP fP11 = fP10;
					fP10 = default;
					BattleTestSession.Emit((Entity)(entity14), (string)(obj18), (num19), (fP9), (Entity)(obj19), (num20), (num21), (fP11), (fP10), (string)(null));
					return;
				}
				case 14:
					entity5 = entity4;
					obj6 = obj5;
					num7 = num6;
					num8 = ExprUtility.Subtract((num4), (num5));
					goto IL_031d;
				case 1:
					entity16 = entity12;
					if (num5 >= num4)
					{
						entity12 = entity16;
						num = 10;
						continue;
					}
					goto IL_02db;
				case 13:
					entity5 = entity4;
					obj6 = obj5;
					num7 = num6;
					num8 = Math.Abs(num5 - num4);
					goto IL_031d;
				case 6:
					entity11 = entity12;
					text = "token.used";
					goto IL_02e9;
				case 5:
				{
					Entity entity15 = entity6;
					object obj20 = obj7;
					int num22 = num10;
					FP fP12 = (num9);
					if (source == null)
					{
						obj15 = null;
						fP6 = fP12;
						num15 = num22;
						obj13 = obj20;
						entity10 = entity15;
						num = 17;
					}
					else
					{
						obj15 = null;
						fP6 = fP12;
						num15 = num22;
						obj13 = obj20;
						entity10 = entity15;
						num = 11;
					}
					continue;
				}
				case 17:
					entity9 = entity10;
					obj12 = obj13;
					num14 = num15;
					fP5 = fP6;
					obj14 = obj15;
					num16 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_035d;
				case 16:
				{
					Entity owner = snapshot.Owner;
					FP fP8 = (ExprUtility.Subtract((requested), (num5 - num4)));
					if (source == null)
					{
						obj11 = null;
						fP4 = fP8;
						num12 = token;
						obj9 = "token.overflow";
						entity8 = owner;
						num = 9;
					}
					else
					{
						obj11 = null;
						fP4 = fP8;
						num12 = token;
						obj9 = "token.overflow";
						entity8 = owner;
						num = 3;
					}
					continue;
				}
				case 3:
					entity7 = entity8;
					obj8 = obj9;
					num11 = num12;
					fP3 = fP4;
					obj10 = obj11;
					num13 = ((PassiveSkillInstance)(source)).skillID;
					goto IL_03a1;
				case 10:
					entity11 = entity12;
					text = "token.gained";
					goto IL_02e9;
				case 11:
					entity9 = entity10;
					obj12 = obj13;
					num14 = num15;
					fP5 = fP6;
					obj14 = obj15;
					num16 = ((PassiveSkillInstance)(source)).skillID;
					goto IL_035d;
				case 9:
					entity7 = entity8;
					obj8 = obj9;
					num11 = num12;
					fP3 = fP4;
					obj10 = obj11;
					num13 = 0;
					goto IL_03a1;
				case 0:
				{
					Entity entity2 = entity3;
					object obj3 = obj4;
					if (!useOnly)
					{
						num6 = token;
						obj5 = obj3;
						entity4 = entity2;
						num = 13;
					}
					else
					{
						num6 = token;
						obj5 = obj3;
						entity4 = entity2;
						num = 14;
					}
					continue;
				}
				case 7:
					{
						BattleTestSession.Emit((Entity)(entity), (string)(obj), (num2), (fP), (Entity)(obj2), (num3), (0), ((num4)), ((num5)), (string)(null));
						if (!useOnly)
						{
							num = 4;
							continue;
						}
						return;
					}
					IL_031d:
					num9 = num8;
					num10 = num7;
					obj7 = obj6;
					entity6 = entity5;
					num = 5;
					continue;
					IL_03a1:
					num17 = num13;
					obj16 = obj10;
					fP7 = fP3;
					num18 = num11;
					obj17 = obj8;
					entity13 = entity7;
					num = 12;
					continue;
					IL_035d:
					num3 = num16;
					obj2 = obj14;
					fP = fP5;
					num2 = num14;
					obj = obj12;
					entity = entity9;
					num = 7;
					continue;
					IL_02db:
					entity12 = entity16;
					num = 6;
					continue;
					IL_02e9:
					obj4 = text;
					entity3 = entity11;
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E3((351073333), (token), (requested), (useOnly ? 1 : 0));
			goto IL_0161;
		}

		public static DamageSnapshot BeforeDamage(Unit defender, TeamEntity team, NumericComponent numeric)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_003f;
			IL_003f:
			num = 2;
			goto IL_0008;
			IL_0008:
			BattleTestSession battleTestSession = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					battleTestSession = BattleTestHooks.Observer((Entity)(defender));
					num = ((battleTestSession == null) ? 3 : 0);
					continue;
				case 3:
					return default;
				case 0:
					return new DamageSnapshot(new NumericSnapshot(battleTestSession, defender, numeric, (ENumericId)2), new NumericSnapshot(battleTestSession, team, ((NumericComponent)(numeric)).队伍数值(), (ENumericId)ExprUtility.Xor((-2097817526), (-2097817525))));
				}
				break;
			}
			TraceRt.E0((192281541));
			goto IL_003f;
		}

		public unsafe static void DamageApplied(in DamageSnapshot snapshot, Unit attacker)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_000c;
			}
			goto IL_002e;
			IL_002e:
			num = 2;
			goto IL_000c;
			IL_000c:
			FP fP5 = default;
			FP fP2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					if (!((BattleTestHooks.NumericSnapshot*)((nint)Unsafe.AsPointer(ref snapshot.Hp)))->TryRead(out *(FP*)((UIntPtr)(&fP5))))
					{
						return;
					}
					num = 1;
					continue;
				case 2:
					if (((BattleTestHooks.NumericSnapshot*)((nint)Unsafe.AsPointer(ref snapshot.Guard)))->TryRead(out *(FP*)((UIntPtr)(&fP2))))
					{
						num = 3;
						continue;
					}
					return;
				case 1:
				{
					long num2 = BattleTestSession.AttackId((Unit)(((Unit)(attacker)).RootUnit), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					Entity owner = snapshot.Guard.Owner;
					int num3 = 2;
					FP fP = (snapshot.Guard.Before) - (fP2);
					FP before = snapshot.Guard.Before;
					FP fP3 = fP2;
					BattleTestSession.Emit((Entity)(owner), (string)("damage.guard"), (num3), (fP), (Entity)(attacker), (ExprUtility.Multiply((-1691519837), (0))), (num2), (before), (fP3), (string)(null));
					Entity owner2 = snapshot.Hp.Owner;
					int num4 = ExprUtility.Xor((-2097817526), (-2097817525));
					FP fP4 = (snapshot.Hp.Before) - (fP5);
					fP3 = snapshot.Hp.Before;
					before = fP5;
					BattleTestSession.Emit((Entity)(owner2), (string)("damage.teamHP"), (num4), (fP4), (Entity)(attacker), (0), (num2), (fP3), (before), (string)(null));
					return;
				}
				}
				break;
			}
			TraceRt.E0((111135244));
			goto IL_002e;
		}

		public static void ApUsed(TeamEntity team, Unit owner, int before)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_000c;
			}
			goto IL_00e7;
			IL_00e7:
			num = 2;
			goto IL_000c;
			IL_000c:
			while (true)
			{
				switch (num)
				{
				case 1:
				{
					int num2 = ((TeamEntity)(team)).GetAp();
					int num3 = 0;
					FP fP = (before - num2);
					FP fP2 = (before);
					FP fP3 = (num2);
					BattleTestSession.Emit((Entity)(team), (string)("ap.used"), (num3), (fP), (Entity)(owner), (0), (0), (fP2), (fP3), (string)(null));
					if (before > 0 && num2 == 0)
					{
						num = 3;
						continue;
					}
					return;
				}
				case 2:
					if (BattleTestHooks.Observer((Entity)(team)) == null)
					{
						return;
					}
					num = 1;
					continue;
				case 3:
					BattleTestSession.Emit((Entity)(team), (string)("ap.exhausted"), (ExprUtility.Multiply((-1691519837), (0))), (default), (Entity)(owner), (0), (0), (default), (default), (string)(null));
					return;
				}
				break;
			}
			TraceRt.E1((ExprUtility.Xor((-1227333669), (-1162004349))), (before));
			goto IL_00e7;
		}

		public static void CombatResolved(Unit attacker, Unit defender, EAttackResult result)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0009;
			}
			goto IL_0028;
			IL_0028:
			num = 1;
			goto IL_0009;
			IL_0009:
			while (true)
			{
				switch (num)
				{
				case 1:
					if (BattleTestHooks.Observer((Entity)(defender)) != null)
					{
						goto IL_0031;
					}
					return;
				case 2:
				{
					EAttackResult eAttackResult = result;
					Entity entity = ((Unit)(attacker)).RootUnit;
					long num2 = BattleTestSession.AttackId((Unit)(((Unit)(attacker)).RootUnit), (((byte)(0))) != 0);
					string text = result.ToString();
					BattleTestSession.Emit((Entity)(defender), (string)("combat.resolved"), ((int)eAttackResult), (default), (Entity)(entity), (0), (num2), (default), (default), (string)(text));
					return;
				}
				}
				break;
				IL_0031:
				num = 2;
			}
			TraceRt.E0((143827866));
			goto IL_0028;
		}
	}
}
