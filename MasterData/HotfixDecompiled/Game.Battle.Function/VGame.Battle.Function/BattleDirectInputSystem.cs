namespace VGame.Battle.Function
{
	public static class BattleDirectInputSystem
	{
		[LogTrackIgnore]
		public unsafe static void Post(Entity battleEntity, in BattleDirectInput input)
		{
			object obj;
			if (battleEntity == null)
			{
				obj = null;
				goto IL_00fd;
			}
			int num = 4;
			goto IL_000b;
			IL_000b:
			BattleExecutionContext battleExecutionContext = default;
			Scene scene = default;
			object obj2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (!((BattleThreadGuard)(((BattleExecutionContext)(battleExecutionContext)).ThreadGuard)).IsInLogicScope)
					{
						num = 6;
						continue;
					}
					goto IL_0061;
				case 0:
					if (!((IBattleWorkerBridge)(BattleThreadHostGate.Bridge)).PostInput((BattleExecutionContext)(battleExecutionContext), in *(BattleDirectInput*)((UIntPtr)Unsafe.AsPointer(ref input))))
					{
						num = 2;
						continue;
					}
					return;
				case 2:
					BattleDirectInputSystem.Apply((Scene)(scene), in *(BattleDirectInput*)((UIntPtr)Unsafe.AsPointer(ref input)));
					return;
				case 6:
					if (((IBattleWorkerBridge)(BattleThreadHostGate.Bridge)).InCatchUpWindow((BattleExecutionContext)(battleExecutionContext)))
					{
						return;
					}
					goto IL_0061;
				case 5:
					battleExecutionContext = ((Entity)(battleEntity)).BattleContext();
					if (battleExecutionContext != null)
					{
						num = 1;
						continue;
					}
					goto IL_0061;
				case 3:
					{
						scene = (Scene)obj2;
						if (scene != null)
						{
							num = 5;
							continue;
						}
						return;
					}
					IL_0061:
					num = 0;
					continue;
				}
				break;
			}
			obj = ((Entity)(battleEntity)).DomainScene();
			goto IL_00fd;
			IL_00fd:
			obj2 = obj;
			num = 3;
			goto IL_000b;
		}

		[LogTrackIgnore]
		public unsafe static void PostTeamKey(Scene battleScene, int teamId, EInputKey key, bool value, bool tap = false, int extraInfo = 0, bool forceToMain = false)
		{
			BattleDirectInput battleDirectInput = new BattleDirectInput
			{
				Kind = (EBattleDirectInputKind)(4),
				TeamId = teamId,
				Key = key,
				Value = value,
				Tap = tap,
				ExtraInfo = extraInfo,
				ForceToMain = forceToMain
			};
			BattleDirectInputSystem.Post((Entity)(battleScene), in *(BattleDirectInput*)((UIntPtr)(&battleDirectInput)));
		}

		[LogTrackIgnore]
		public unsafe static void PostUnitKey(Scene battleScene, int logicId, EInputKey key, bool value, bool tap = false)
		{
			BattleDirectInput battleDirectInput = new BattleDirectInput
			{
				Kind = (EBattleDirectInputKind)6,
				UnitId = logicId,
				Key = key,
				Value = value,
				Tap = tap
			};
			BattleDirectInputSystem.Post((Entity)(battleScene), in *(BattleDirectInput*)((UIntPtr)(&battleDirectInput)));
		}

		[LogTrackIgnore]
		public unsafe static void PostUnitClear(Scene battleScene, int logicId)
		{
			BattleDirectInput battleDirectInput = new BattleDirectInput
			{
				Kind = (EBattleDirectInputKind)7,
				UnitId = logicId
			};
			BattleDirectInputSystem.Post((Entity)(battleScene), in *(BattleDirectInput*)((UIntPtr)(&battleDirectInput)));
		}

		public static void Apply(Scene scene, in BattleDirectInput input)
		{
			int num;
			if (TraceRt.On)
			{
				num = 37;
				goto IL_000c;
			}
			goto IL_0157;
			IL_0157:
			num = 0;
			goto IL_000c;
			IL_000c:
			UnitComponent unitComponent = default;
			VirtualInputComponent virtualInputComponent7 = default;
			Unit unit4 = default;
			TeamEntity teamEntity = default;
			object obj6 = default;
			VirtualInputComponent virtualInputComponent8 = default;
			Unit unit6 = default;
			VirtualInputComponent virtualInputComponent2 = default;
			Unit unit3 = default;
			Unit unit8 = default;
			VirtualInputComponent virtualInputComponent4 = default;
			TeamInputComponent teamInputComponent = default;
			int num2 = default;
			TeamComponent teamComponent2 = default;
			object obj4 = default;
			object obj3 = default;
			VirtualInputComponent virtualInputComponent5 = default;
			TeamInputComponent teamInputComponent3 = default;
			Unit unit2 = default;
			while (true)
			{
				object obj;
				object obj5;
				object obj2;
				switch (num)
				{
				case 15:
					obj = ((UnitComponent)(unitComponent)).Get((input.UnitId));
					goto IL_05be;
				case 43:
					num = (((int)input.Kind != 6) ? 25 : 48);
					continue;
				case 24:
					((VirtualInputComponent)(virtualInputComponent7)).OnEndHold(((int)input.Key));
					return;
				case 32:
					if (!((Entity)(unit4)).IsDisposed)
					{
						num = 10;
						continue;
					}
					goto IL_01db;
				case 12:
					if (input.Key == (EInputKey)(35))
					{
						num = 5;
						continue;
					}
					goto IL_029a;
				case 11:
					teamEntity = (TeamEntity)obj6;
					if (teamEntity == null)
					{
						return;
					}
					num = 9;
					continue;
				case 50:
					if ((int)input.Kind == 7)
					{
						goto IL_043c;
					}
					num = 44;
					continue;
				case 22:
					obj = null;
					goto IL_05be;
				case 41:
					return;
				case 42:
					return;
				case 8:
					return;
				case 34:
					((TeamEntity)(teamEntity)).BonusSceneId = (input.ExtraInfo);
					goto IL_029a;
				case 38:
					switch (input.Kind)
					{
					default:
						return;
					case EBattleDirectInputKind.Hold:
						num = 20;
						break;
					case EBattleDirectInputKind.AllMemberTap:
						num = 13;
						break;
					case EBattleDirectInputKind.Tap:
						num = 7;
						break;
					case EBattleDirectInputKind.EndHold:
						num = 14;
						break;
					case EBattleDirectInputKind.TeamVector:
						num = 16;
						break;
					case EBattleDirectInputKind.TeamKey:
						num = 12;
						break;
					}
					continue;
				case 2:
					obj5 = null;
					goto IL_05f6;
				case 48:
					((VirtualInputComponent)(virtualInputComponent8)).SetInputValue((EInputKey)((int)input.Key), ((input.Value ? ((byte)1) : ((byte)0))) != 0, ((input.Tap ? ((byte)1) : ((byte)0))) != 0);
					return;
				case 49:
				{
					VirtualInputComponent virtualInputComponent6 = ((Entity)(unit6)).GetComponent<VirtualInputComponent>();
					if (virtualInputComponent6 == null)
					{
						virtualInputComponent7 = virtualInputComponent6;
						num = 41;
					}
					else
					{
						virtualInputComponent7 = virtualInputComponent6;
						num = 24;
					}
					continue;
				}
				case 17:
					return;
				case 21:
					((VirtualInputComponent)(virtualInputComponent2)).OnTap(((int)input.Key));
					return;
				case 5:
					if (input.ExtraInfo != 0)
					{
						num = 34;
						continue;
					}
					goto IL_029a;
				case 30:
				{
					VirtualInputComponent virtualInputComponent = ((Entity)(unit3)).GetComponent<VirtualInputComponent>();
					if (virtualInputComponent == null)
					{
						virtualInputComponent2 = virtualInputComponent;
						num = 8;
					}
					else
					{
						virtualInputComponent2 = virtualInputComponent;
						num = 21;
					}
					continue;
				}
				case 0:
					if ((int)input.Kind != 6)
					{
						num = 50;
						continue;
					}
					goto IL_043c;
				case 20:
				{
					Unit unit9 = ((TeamEntity)(teamEntity)).GetCurMainMember();
					if (unit9 == null)
					{
						unit8 = unit9;
						num = 29;
					}
					else
					{
						unit8 = unit9;
						num = 27;
					}
					continue;
				}
				case 46:
					return;
				case 29:
					return;
				case 9:
					if (!((Entity)(teamEntity)).IsDisposed)
					{
						num = 38;
						continue;
					}
					return;
				case 3:
				case 19:
					num = 36;
					continue;
				case 18:
					((VirtualInputComponent)(virtualInputComponent4)).OnTap(((int)input.Key));
					goto case 3;
				case 16:
				{
					TeamInputComponent teamInputComponent4 = ((Entity)(teamEntity)).GetComponent<TeamInputComponent>();
					if (teamInputComponent4 == null)
					{
						teamInputComponent = teamInputComponent4;
						num = 45;
					}
					else
					{
						teamInputComponent = teamInputComponent4;
						num = 4;
					}
					continue;
				}
				case 13:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_031d;
				case 26:
					obj5 = ((TeamComponent)(teamComponent2)).GetTeamByTeamID((input.TeamId));
					goto IL_05f6;
				case 28:
				{
					UnitComponent unitComponent2 = ((Entity)(scene)).GetComponent<UnitComponent>();
					if (unitComponent2 == null)
					{
						unitComponent = unitComponent2;
						num = 22;
					}
					else
					{
						unitComponent = unitComponent2;
						num = 15;
					}
					continue;
				}
				case 1:
					virtualInputComponent8 = (VirtualInputComponent)obj4;
					if (virtualInputComponent8 != null)
					{
						num = 43;
						continue;
					}
					return;
				case 23:
					unit4 = (Unit)obj3;
					if (unit4 != null)
					{
						num = 32;
						continue;
					}
					goto IL_01db;
				case 27:
				{
					VirtualInputComponent virtualInputComponent9 = ((Entity)(unit8)).GetComponent<VirtualInputComponent>();
					if (virtualInputComponent9 == null)
					{
						virtualInputComponent5 = virtualInputComponent9;
						num = 42;
					}
					else
					{
						virtualInputComponent5 = virtualInputComponent9;
						num = 47;
					}
					continue;
				}
				case 45:
					return;
				case 35:
					return;
				case 25:
					((VirtualInputComponent)(virtualInputComponent8)).ClearInputValues();
					return;
				case 14:
				{
					Unit unit7 = ((TeamEntity)(teamEntity)).GetCurMainMember();
					if (unit7 == null)
					{
						unit6 = unit7;
						num = 17;
					}
					else
					{
						unit6 = unit7;
						num = 49;
					}
					continue;
				}
				case 44:
				{
					TeamComponent teamComponent = ((Entity)(scene)).GetComponent<TeamComponent>();
					if (teamComponent == null)
					{
						teamComponent2 = teamComponent;
						num = 2;
					}
					else
					{
						teamComponent2 = teamComponent;
						num = 26;
					}
					continue;
				}
				case 31:
					((TeamInputComponent)(teamInputComponent3)).SetInputValue((EInputKey)((int)input.Key), ((input.Value ? ((byte)1) : ((byte)0))) != 0, ((input.Tap ? ((byte)1) : ((byte)0))) != 0, ((input.ForceToMain ? ((byte)1) : ((byte)0))) != 0);
					return;
				case 39:
					if (num2 < ((TeamEntity)(teamEntity)).TeamMember.Count)
					{
						num = 6;
						continue;
					}
					return;
				case 7:
				{
					Unit unit5 = ((TeamEntity)(teamEntity)).GetCurMainMember();
					if (unit5 == null)
					{
						unit3 = unit5;
						num = 35;
					}
					else
					{
						unit3 = unit5;
						num = 30;
					}
					continue;
				}
				case 47:
					((VirtualInputComponent)(virtualInputComponent5)).OnHold(((int)input.Key));
					return;
				case 40:
				{
					VirtualInputComponent virtualInputComponent3 = ((Entity)(unit2)).GetComponent<VirtualInputComponent>();
					if (virtualInputComponent3 == null)
					{
						virtualInputComponent4 = virtualInputComponent3;
						num = 3;
					}
					else
					{
						virtualInputComponent4 = virtualInputComponent3;
						num = 18;
					}
					continue;
				}
				case 10:
					obj2 = ((Entity)(unit4)).GetComponent<VirtualInputComponent>();
					goto IL_05cc;
				case 6:
				{
					Unit unit = ((TeamEntity)(teamEntity)).TeamMember[num2];
					if (unit == null)
					{
						unit2 = unit;
						num = 19;
					}
					else
					{
						unit2 = unit;
						num = 40;
					}
					continue;
				}
				case 36:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_031d;
				case 33:
				{
					TeamInputComponent teamInputComponent2 = ((Entity)(teamEntity)).GetComponent<TeamInputComponent>();
					if (teamInputComponent2 == null)
					{
						teamInputComponent3 = teamInputComponent2;
						num = 46;
					}
					else
					{
						teamInputComponent3 = teamInputComponent2;
						num = 31;
					}
					continue;
				}
				case 4:
					{
						((TeamInputComponent)(teamInputComponent)).SetInputValue((EInputKey)((int)input.Key), (input.Vector));
						return;
					}
					IL_029a:
					num = 33;
					continue;
					IL_05be:
					obj3 = obj;
					num = 23;
					continue;
					IL_01db:
					obj2 = null;
					goto IL_05cc;
					IL_05cc:
					obj4 = obj2;
					num = 1;
					continue;
					IL_05f6:
					obj6 = obj5;
					num = 11;
					continue;
					IL_031d:
					num = 39;
					continue;
					IL_043c:
					num = 28;
					continue;
				}
				break;
			}
			TraceRt.E0((528745708));
			goto IL_0157;
		}
	}
}
