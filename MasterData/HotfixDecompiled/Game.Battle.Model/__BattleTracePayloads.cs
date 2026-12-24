internal static class __BattleTracePayloads
{
	[TraceRt.Preserve]
	public static int Read(ref BuffComponent.BuffEventInfo v)
	{
		return (int)v.Type;
	}

	[TraceRt.Preserve]
	public static int Read(ref Evt_DialogueSelectComplete v)
	{
		return v.SelectIdx;
	}

	[TraceRt.Preserve]
	public static int Read(ref Evt_GuidedInteractionOnTrigger v)
	{
		int num = 1;
		while (true)
		{
			switch (num)
			{
			case 2:
				return ExprUtility.Multiply((-1691519837), (0));
			case 0:
				return v.TriggerCompId;
			}
			num = ((v != null) ? 0 : 2);
		}
	}

	[TraceRt.Preserve]
	public static int Read(ref Evt_OnTap v)
	{
		return ExprUtility.Multiply((((-2128831035 ^ v.ExtraInfo) * (16777619)) ^ v.Key), (16777619));
	}

	[TraceRt.Preserve]
	public static int Read(ref Evt_OnEnemyTap v)
	{
		return (((-2128831035 ^ v.ExtraInfo) * ExprUtility.Multiply((-1569236307), (-897411777))) ^ v.Key) * (16777619);
	}

	[TraceRt.Preserve]
	public static int Read(ref Evt_OnBeginHold v)
	{
		return v.Key;
	}

	[TraceRt.Preserve]
	public static int Read(ref Evt_OnEndHold v)
	{
		return v.Key;
	}

	[TraceRt.Preserve]
	public static int Read(ref Evt_OnEnemyBeginHold v)
	{
		return v.Key;
	}

	[TraceRt.Preserve]
	public static int Read(ref Evt_OnEnemyEndHold v)
	{
		return v.Key;
	}

	[TraceRt.Preserve]
	public static int Read(ref Evt_FloatApex v)
	{
		return TraceRt.FoldBits((v.velocityY._serializedValue));
	}

	[TraceRt.Preserve]
	public static int Read(ref Evt_OnAddBuff v)
	{
		return (((-2128831035 ^ v.BuffId) * (16777619)) ^ v.Level) * (16777619);
	}

	[TraceRt.Preserve]
	public static int Read(ref Evt_HurtHit v)
	{
		int num = 1;
		int num5 = default;
		Unit unit2 = default;
		int num11 = default;
		int num12 = default;
		Unit unit = default;
		int num8 = default;
		int num2 = default;
		int num3 = default;
		while (true)
		{
			int num4;
			int num6;
			int num7;
			int num9;
			switch (num)
			{
			case 0:
				num4 = num5;
				num6 = ((Unit)(unit2)).LogicId;
				goto IL_0262;
			default:
			{
				int num13 = (-2128831035 ^ v.AttackPoint) * ExprUtility.Multiply((-1569236307), (-897411777));
				Unit attacker = v.Attacker;
				if (attacker == null)
				{
					unit2 = attacker;
					num5 = num13;
					num = 2;
				}
				else
				{
					unit2 = attacker;
					num5 = num13;
					num = 0;
				}
				break;
			}
			case 3:
			{
				int num10 = ExprUtility.Multiply((ExprUtility.Multiply(((ExprUtility.Xor(((ExprUtility.Multiply((ExprUtility.Multiply((ExprUtility.Multiply((ExprUtility.Xor(((((num11 ^ num12) * (16777619)) ^ v.AttackerId) * (16777619)), (TraceRt.FoldBits((v.AttackerPosition.x._serializedValue))))), (ExprUtility.Multiply((-1569236307), (-897411777)))) ^ TraceRt.FoldBits((v.AttackerPosition.y._serializedValue))), (16777619)) ^ TraceRt.FoldBits((v.AttackerPosition.z._serializedValue))), (ExprUtility.Multiply((-1569236307), (-897411777)))) ^ TraceRt.FoldBits((v.AttackerRotation.w._serializedValue))) * (16777619)), (TraceRt.FoldBits((v.AttackerRotation.x._serializedValue)))) * (16777619)) ^ TraceRt.FoldBits((v.AttackerRotation.y._serializedValue))), (ExprUtility.Multiply((-1569236307), (-897411777)))) ^ TraceRt.FoldBits((v.AttackerRotation.z._serializedValue))), (16777619));
				Unit defender = v.Defender;
				if (defender == null)
				{
					unit = defender;
					num8 = num10;
					num = 4;
				}
				else
				{
					unit = defender;
					num8 = num10;
					num = 6;
				}
				break;
			}
			case 4:
				num7 = num8;
				num9 = 0;
				goto IL_028e;
			case 6:
				num7 = num8;
				num9 = ((Unit)(unit)).LogicId;
				goto IL_028e;
			case 2:
				num4 = num5;
				num6 = 0;
				goto IL_0262;
			case 5:
				{
					return ExprUtility.Multiply((ExprUtility.Multiply((ExprUtility.Xor(((ExprUtility.Multiply((ExprUtility.Multiply((ExprUtility.Xor(((((ExprUtility.Multiply((ExprUtility.Xor((ExprUtility.Multiply((((((ExprUtility.Multiply(((ExprUtility.Xor((ExprUtility.Multiply((ExprUtility.Xor((((ExprUtility.Xor((ExprUtility.Xor((((ExprUtility.Xor(((((((((ExprUtility.Multiply((ExprUtility.Xor(((num2 ^ num3) * (16777619)), (v.DefenderId))), (16777619)) ^ TraceRt.FoldBits((v.DefenderPosition.x._serializedValue))) * (16777619)) ^ TraceRt.FoldBits((v.DefenderPosition.y._serializedValue))) * ExprUtility.Multiply((-1569236307), (-897411777))) ^ TraceRt.FoldBits((v.DefenderPosition.z._serializedValue))) * ExprUtility.Multiply((-1569236307), (-897411777))) ^ TraceRt.FoldBits((v.DefenderRotation.w._serializedValue))) * (16777619)), (TraceRt.FoldBits((v.DefenderRotation.x._serializedValue)))) * (16777619)) ^ TraceRt.FoldBits((v.DefenderRotation.y._serializedValue))) * (16777619)), (TraceRt.FoldBits((v.DefenderRotation.z._serializedValue)))) * ExprUtility.Multiply((-1569236307), (-897411777))), (TraceRt.FoldBits((v.HurtCenter.x._serializedValue)))) * (16777619)) ^ TraceRt.FoldBits((v.HurtCenter.y._serializedValue))) * (16777619)), (TraceRt.FoldBits((v.HurtCenter.z._serializedValue))))), (16777619))), (TraceRt.FoldBits((v.HurtPosCorrect._serializedValue)))) * (16777619)) ^ TraceRt.FoldBits((v.HurtRotation.w._serializedValue))), (16777619)) ^ TraceRt.FoldBits((v.HurtRotation.x._serializedValue))) * ExprUtility.Multiply((-1569236307), (-897411777))) ^ TraceRt.FoldBits((v.HurtRotation.y._serializedValue))) * (16777619)) ^ TraceRt.FoldBits((v.HurtRotation.z._serializedValue))), (ExprUtility.Multiply((-1569236307), (-897411777))))), (TraceRt.FoldBits((v.HurtSize.x._serializedValue))))), (16777619)) ^ TraceRt.FoldBits((v.HurtSize.y._serializedValue))) * (16777619)) ^ TraceRt.FoldBits((v.HurtSize.z._serializedValue))) * (16777619)), (TraceRt.FoldBits((v.SelfPosOffset.x._serializedValue))))), (ExprUtility.Multiply((-1569236307), (-897411777)))) ^ TraceRt.FoldBits((v.SelfPosOffset.y._serializedValue))), (ExprUtility.Multiply((-1569236307), (-897411777)))) ^ TraceRt.FoldBits((v.SelfPosOffset.z._serializedValue))) * (16777619)), (v.SkillGraphId))), (16777619)) ^ v.SubSkillIndex), (16777619));
				}
				IL_028e:
				num3 = num9;
				num2 = num7;
				num = 5;
				break;
				IL_0262:
				num12 = num6;
				num11 = num4;
				num = 3;
				break;
			}
		}
	}

	[TraceRt.Preserve]
	public static int Read(ref Evt_AttackColliderActivated v)
	{
		int num = 1;
		Unit unit = default;
		int result = default;
		while (true)
		{
			int num2;
			switch (num)
			{
			case 0:
				num2 = 0;
				goto IL_0060;
			case 2:
				num2 = ((Unit)(unit)).LogicId;
				goto IL_0060;
			case 3:
				{
					return result;
				}
				IL_0060:
				result = num2;
				num = 3;
				continue;
			}
			Unit attacker = v.Attacker;
			if (attacker == null)
			{
				unit = attacker;
				num = 0;
			}
			else
			{
				unit = attacker;
				num = 2;
			}
		}
	}

	[TraceRt.Preserve]
	public static int Read(ref Evt_DefenderHitState v)
	{
		return (int)((uint)((int)((uint)ExprUtility.Multiply((-2128831035 ^ (int)v.AttackResult), (16777619)) ^ (uint)v.HitState) * (16777619)) ^ (v.bHasRestGuild ? 1u : 0u)) * (16777619);
	}

	[TraceRt.Preserve]
	public static int Read(ref Evt_AttackHitPost v)
	{
		int num = 2;
		int num7 = default;
		Unit unit2 = default;
		int num11 = default;
		Unit unit = default;
		int num5 = default;
		int num6 = default;
		int num2 = default;
		int num3 = default;
		while (true)
		{
			int num8;
			int num9;
			int num10;
			int num12;
			switch (num)
			{
			case 6:
				num8 = num7;
				num9 = 0;
				goto IL_0132;
			default:
			{
				int num13 = (int)((uint)-2128831035 ^ (uint)v.AttackResult) * (16777619);
				Unit attacker = v.Attacker;
				if (attacker == null)
				{
					unit2 = attacker;
					num11 = num13;
					num = 5;
				}
				else
				{
					unit2 = attacker;
					num11 = num13;
					num = 1;
				}
				break;
			}
			case 5:
				num10 = num11;
				num12 = ExprUtility.Multiply((-1691519837), (0));
				goto IL_0106;
			case 4:
				num8 = num7;
				num9 = ((Unit)(unit)).LogicId;
				goto IL_0132;
			case 1:
				num10 = num11;
				num12 = ((Unit)(unit2)).LogicId;
				goto IL_0106;
			case 0:
			{
				int num4 = (((num5 ^ num6) * (16777619)) ^ v.AttackerId) * ExprUtility.Multiply((-1569236307), (-897411777));
				Unit defender = v.Defender;
				if (defender == null)
				{
					unit = defender;
					num7 = num4;
					num = 6;
				}
				else
				{
					unit = defender;
					num7 = num4;
					num = 4;
				}
				break;
			}
			case 3:
				{
					return ExprUtility.Multiply((ExprUtility.Multiply((ExprUtility.Xor((num2), (num3))), (ExprUtility.Multiply((-1569236307), (-897411777)))) ^ v.DefenderId), (16777619));
				}
				IL_0132:
				num3 = num9;
				num2 = num8;
				num = 3;
				break;
				IL_0106:
				num6 = num12;
				num5 = num10;
				num = 0;
				break;
			}
		}
	}

	[TraceRt.Preserve]
	public static int Read(ref Evt_HealJumpText v)
	{
		int num = 1;
		int num5 = default;
		Unit unit = default;
		int num7 = default;
		Unit unit2 = default;
		int num10 = default;
		int num11 = default;
		int num2 = default;
		int num3 = default;
		while (true)
		{
			int num12;
			int num13;
			int num6;
			int num8;
			switch (num)
			{
			case 2:
				num12 = num5;
				num13 = ((Unit)(unit)).LogicId;
				goto IL_014b;
			case 0:
				num6 = num7;
				num8 = 0;
				goto IL_0177;
			case 3:
				num12 = num5;
				num13 = 0;
				goto IL_014b;
			case 5:
				num6 = num7;
				num8 = ((Unit)(unit2)).LogicId;
				goto IL_0177;
			case 4:
			{
				int num9 = ExprUtility.Multiply((ExprUtility.Multiply((ExprUtility.Xor((num10), (num11))), (16777619)) ^ v.OwnerId), (16777619));
				Unit target = v.Target;
				if (target == null)
				{
					unit2 = target;
					num7 = num9;
					num = 0;
				}
				else
				{
					unit2 = target;
					num7 = num9;
					num = 5;
				}
				break;
			}
			default:
			{
				int num4 = ExprUtility.Multiply((((-2128831035 ^ v.ModSources.Count) * ExprUtility.Multiply((-1569236307), (-897411777))) ^ TraceRt.FoldBits((v.ModificationIndicator._serializedValue))), (16777619));
				Unit owner = v.Owner;
				if (owner == null)
				{
					unit = owner;
					num5 = num4;
					num = 3;
				}
				else
				{
					unit = owner;
					num5 = num4;
					num = 2;
				}
				break;
			}
			case 6:
				{
					return (int)((uint)((((((num2 ^ num3) * ExprUtility.Multiply((-1569236307), (-897411777))) ^ v.TargetId) * (16777619)) ^ TraceRt.FoldBits((v.Value._serializedValue))) * (16777619)) ^ (uint)v.jumpTextType) * ExprUtility.Multiply((-1569236307), (-897411777));
				}
				IL_0177:
				num3 = num8;
				num2 = num6;
				num = 6;
				break;
				IL_014b:
				num11 = num13;
				num10 = num12;
				num = 4;
				break;
			}
		}
	}

	[TraceRt.Preserve]
	public static int Read(ref Evt_HurtHitJumpText v)
	{
		return (int)((uint)ExprUtility.Multiply((ExprUtility.Xor(((ExprUtility.Multiply((ExprUtility.Xor(((((((((((int)((uint)ExprUtility.Multiply((((ExprUtility.Multiply((ExprUtility.Xor((ExprUtility.Multiply((((((int)((uint)-2128831035 ^ (uint)v.AttackResult) * ExprUtility.Multiply((-1569236307), (-897411777))) ^ v.AttackerId) * ExprUtility.Multiply((-1569236307), (-897411777))) ^ v.DefenderId), (16777619))), (v.JumpText.AttackSessionId))), (16777619)) ^ TraceRt.FoldBits((v.JumpText.DurationInfo.FollowTargetDuration._serializedValue))) * (16777619)) ^ (int)v.JumpText.DurationInfo.JumpTextDurationType), (16777619)) ^ (v.JumpText.DurationInfo.bSet ? 1u : 0u)) * (16777619)) ^ TraceRt.FoldBits((v.JumpText.DurationInfo.jumpTextDuration._serializedValue))) * (16777619)) ^ TraceRt.FoldBits((v.JumpText.DurationInfo.jumpTextScale._serializedValue))) * (16777619)) ^ TraceRt.FoldBits((v.JumpText.GuardDamage._serializedValue))) * (16777619)) ^ TraceRt.FoldBits((v.JumpText.HpDamage._serializedValue))) * ExprUtility.Multiply((-1569236307), (-897411777))), (v.JumpText.ModSources.Count))), (ExprUtility.Multiply((-1569236307), (-897411777)))) ^ TraceRt.FoldBits((v.JumpText.ModificationIndicator._serializedValue))) * (16777619)), (v.RootAttackerId))), (16777619)) ^ (uint)v.jumpTextType) * (16777619);
	}

	[TraceRt.Preserve]
	public static int Read(ref Evt_ColliderHit v)
	{
		int num = 0;
		int num7 = default;
		Unit unit = default;
		Unit unit2 = default;
		int num11 = default;
		int num5 = default;
		int num6 = default;
		int num2 = default;
		int num3 = default;
		while (true)
		{
			int num8;
			int num9;
			int num10;
			int num12;
			switch (num)
			{
			case 3:
				num8 = num7;
				num9 = ((Unit)(unit)).LogicId;
				goto IL_0141;
			default:
			{
				int num13 = -2128831035;
				Unit attacker = v.Attacker;
				if (attacker == null)
				{
					unit2 = attacker;
					num11 = num13;
					num = 2;
				}
				else
				{
					unit2 = attacker;
					num11 = num13;
					num = 5;
				}
				break;
			}
			case 4:
				num8 = num7;
				num9 = ExprUtility.Multiply((-1691519837), (0));
				goto IL_0141;
			case 2:
				num10 = num11;
				num12 = 0;
				goto IL_0115;
			case 5:
				num10 = num11;
				num12 = ((Unit)(unit2)).LogicId;
				goto IL_0115;
			case 6:
			{
				int num4 = (int)((uint)ExprUtility.Multiply((ExprUtility.Multiply((ExprUtility.Xor((num5), (num6))), (16777619)) ^ v.AttackerId), (16777619)) ^ (uint)v.ColliderCheckType) * (16777619);
				Unit defender = v.Defender;
				if (defender == null)
				{
					unit = defender;
					num7 = num4;
					num = 4;
				}
				else
				{
					unit = defender;
					num7 = num4;
					num = 3;
				}
				break;
			}
			case 1:
				{
					return ExprUtility.Multiply((ExprUtility.Xor(((num2 ^ num3) * (16777619)), (v.DefenderId))), (16777619));
				}
				IL_0141:
				num3 = num9;
				num2 = num8;
				num = 1;
				break;
				IL_0115:
				num6 = num12;
				num5 = num10;
				num = 6;
				break;
			}
		}
	}

	[TraceRt.Preserve]
	public static int Read(ref Evt_BeforeTeamMainMemberChange v)
	{
		int num = 3;
		int num5 = default;
		TeamEntity teamEntity = default;
		int num12 = default;
		int num11 = default;
		int num8 = default;
		Unit unit = default;
		int num2 = default;
		int num3 = default;
		while (true)
		{
			int num4;
			int num6;
			int num7;
			int num9;
			switch (num)
			{
			case 4:
				num4 = num5;
				num6 = ((TeamEntity)(teamEntity)).TeamId;
				goto IL_00f8;
			case 2:
			{
				int num13 = (num12 ^ num11) * ExprUtility.Multiply((-1569236307), (-897411777));
				TeamEntity team = v.team;
				if (team == null)
				{
					teamEntity = team;
					num5 = num13;
					num = 5;
				}
				else
				{
					teamEntity = team;
					num5 = num13;
					num = 4;
				}
				break;
			}
			case 1:
				num7 = num8;
				num9 = 0;
				goto IL_00cc;
			default:
			{
				int num10 = -2128831035;
				Unit newMember = v.newMember;
				if (newMember == null)
				{
					unit = newMember;
					num8 = num10;
					num = 1;
				}
				else
				{
					unit = newMember;
					num8 = num10;
					num = 0;
				}
				break;
			}
			case 0:
				num7 = num8;
				num9 = ((Unit)(unit)).LogicId;
				goto IL_00cc;
			case 5:
				num4 = num5;
				num6 = 0;
				goto IL_00f8;
			case 6:
				{
					return ExprUtility.Multiply((ExprUtility.Xor((num2), (num3))), (16777619));
				}
				IL_00f8:
				num3 = num6;
				num2 = num4;
				num = 6;
				break;
				IL_00cc:
				num11 = num9;
				num12 = num7;
				num = 2;
				break;
			}
		}
	}

	[TraceRt.Preserve]
	public static int Read(ref Evt_AfterTeamMainMemberChange v)
	{
		int num = 1;
		int num7 = default;
		TeamEntity teamEntity = default;
		int num12 = default;
		int num11 = default;
		int num5 = default;
		Unit unit = default;
		int num2 = default;
		int num3 = default;
		while (true)
		{
			int num6;
			int num8;
			int num9;
			int num10;
			switch (num)
			{
			case 3:
				num6 = num7;
				num8 = ((TeamEntity)(teamEntity)).TeamId;
				goto IL_010a;
			case 5:
			{
				int num13 = ExprUtility.Xor((num12), (num11)) * (16777619);
				TeamEntity team = v.team;
				if (team == null)
				{
					teamEntity = team;
					num7 = num13;
					num = 0;
				}
				else
				{
					teamEntity = team;
					num7 = num13;
					num = 3;
				}
				break;
			}
			case 0:
				num6 = num7;
				num8 = ExprUtility.Multiply((-1691519837), (0));
				goto IL_010a;
			case 4:
				num9 = num5;
				num10 = ((Unit)(unit)).LogicId;
				goto IL_00de;
			case 2:
				num9 = num5;
				num10 = ExprUtility.Multiply((-1691519837), (0));
				goto IL_00de;
			default:
			{
				int num4 = -2128831035;
				Unit oldMember = v.oldMember;
				if (oldMember == null)
				{
					unit = oldMember;
					num5 = num4;
					num = 2;
				}
				else
				{
					unit = oldMember;
					num5 = num4;
					num = 4;
				}
				break;
			}
			case 6:
				{
					return ExprUtility.Xor((num2), (num3)) * (16777619);
				}
				IL_010a:
				num3 = num8;
				num2 = num6;
				num = 6;
				break;
				IL_00de:
				num11 = num10;
				num12 = num9;
				num = 5;
				break;
			}
		}
	}

	[TraceRt.Preserve]
	public static int Read(ref Evt_ChangeTeamMainMember v)
	{
		int num = 5;
		int num13 = default;
		int num14 = default;
		Unit unit2 = default;
		int num15 = default;
		Unit unit = default;
		int num5 = default;
		int num10 = default;
		TeamEntity teamEntity = default;
		int num8 = default;
		int num9 = default;
		int num2 = default;
		int num3 = default;
		while (true)
		{
			int num18;
			int num19;
			int num16;
			int num17;
			int num4;
			int num6;
			switch (num)
			{
			case 4:
			{
				int num12 = ExprUtility.Multiply((ExprUtility.Xor((num13), (num14))), (16777619));
				Unit oldUnit = v.oldUnit;
				if (oldUnit == null)
				{
					unit2 = oldUnit;
					num15 = num12;
					num = 2;
				}
				else
				{
					unit2 = oldUnit;
					num15 = num12;
					num = 8;
				}
				break;
			}
			default:
			{
				int num11 = ((ExprUtility.Xor((ExprUtility.Xor((-2128831035), (v.NewUnitId)) * (16777619)), (v.OldUnitId)) * ExprUtility.Multiply((-1569236307), (-897411777))) ^ v.TeamId) * (16777619);
				Unit newUnit = v.newUnit;
				if (newUnit == null)
				{
					unit = newUnit;
					num5 = num11;
					num = 1;
				}
				else
				{
					unit = newUnit;
					num5 = num11;
					num = 3;
				}
				break;
			}
			case 8:
				num18 = num15;
				num19 = ((Unit)(unit2)).LogicId;
				goto IL_01b3;
			case 6:
				num16 = num10;
				num17 = 0;
				goto IL_01e0;
			case 1:
				num4 = num5;
				num6 = 0;
				goto IL_0187;
			case 2:
				num18 = num15;
				num19 = 0;
				goto IL_01b3;
			case 7:
				num16 = num10;
				num17 = ((TeamEntity)(teamEntity)).TeamId;
				goto IL_01e0;
			case 9:
			{
				int num7 = (num8 ^ num9) * (16777619);
				TeamEntity team = v.team;
				if (team == null)
				{
					teamEntity = team;
					num10 = num7;
					num = 6;
				}
				else
				{
					teamEntity = team;
					num10 = num7;
					num = 7;
				}
				break;
			}
			case 3:
				num4 = num5;
				num6 = ((Unit)(unit)).LogicId;
				goto IL_0187;
			case 0:
				{
					return (num2 ^ num3) * (16777619);
				}
				IL_0187:
				num14 = num6;
				num13 = num4;
				num = 4;
				break;
				IL_01e0:
				num3 = num17;
				num2 = num16;
				num = 0;
				break;
				IL_01b3:
				num9 = num19;
				num8 = num18;
				num = 9;
				break;
			}
		}
	}

	[TraceRt.Preserve]
	public static int Read(ref Evt_TeamSortChange v)
	{
		int num = 1;
		int num5 = default;
		TeamEntity teamEntity = default;
		int num2 = default;
		int num3 = default;
		while (true)
		{
			int num4;
			int num6;
			switch (num)
			{
			case 2:
				num4 = num5;
				num6 = 0;
				goto IL_0092;
			case 0:
				num4 = num5;
				num6 = ((TeamEntity)(teamEntity)).TeamId;
				goto IL_0092;
			case 3:
				{
					return ExprUtility.Multiply((num2 ^ num3), (ExprUtility.Multiply((-1569236307), (-897411777))));
				}
				IL_0092:
				num3 = num6;
				num2 = num4;
				num = 3;
				continue;
			}
			int num7 = ExprUtility.Multiply((-2128831035 ^ v.TeamId), (ExprUtility.Multiply((-1569236307), (-897411777))));
			TeamEntity team = v.team;
			if (team == null)
			{
				teamEntity = team;
				num5 = num7;
				num = 2;
			}
			else
			{
				teamEntity = team;
				num5 = num7;
				num = 0;
			}
		}
	}

	[TraceRt.Preserve]
	public static int Read(ref Evt_AddIntoTeam v)
	{
		int num = 2;
		int num12 = default;
		int num11 = default;
		Unit unit = default;
		int num5 = default;
		int num8 = default;
		TeamEntity teamEntity = default;
		int num2 = default;
		int num3 = default;
		while (true)
		{
			int num7;
			int num9;
			int num4;
			int num6;
			switch (num)
			{
			case 3:
			{
				int num13 = ExprUtility.Multiply((num12 ^ num11), (ExprUtility.Multiply((-1569236307), (-897411777))));
				Unit unit2 = v.unit;
				if (unit2 == null)
				{
					unit = unit2;
					num5 = num13;
					num = 1;
				}
				else
				{
					unit = unit2;
					num5 = num13;
					num = 5;
				}
				break;
			}
			case 4:
				num7 = num8;
				num9 = ((TeamEntity)(teamEntity)).TeamId;
				goto IL_0112;
			default:
			{
				int num10 = ExprUtility.Xor(((-2128831035 ^ v.TeamId) * (16777619)), (v.UnitId)) * ExprUtility.Multiply((-1569236307), (-897411777));
				TeamEntity team = v.team;
				if (team == null)
				{
					teamEntity = team;
					num8 = num10;
					num = 6;
				}
				else
				{
					teamEntity = team;
					num8 = num10;
					num = 4;
				}
				break;
			}
			case 6:
				num7 = num8;
				num9 = 0;
				goto IL_0112;
			case 1:
				num4 = num5;
				num6 = 0;
				goto IL_013e;
			case 5:
				num4 = num5;
				num6 = ((Unit)(unit)).LogicId;
				goto IL_013e;
			case 0:
				{
					return (num2 ^ num3) * ExprUtility.Multiply((-1569236307), (-897411777));
				}
				IL_013e:
				num3 = num6;
				num2 = num4;
				num = 0;
				break;
				IL_0112:
				num11 = num9;
				num12 = num7;
				num = 3;
				break;
			}
		}
	}

	[TraceRt.Preserve]
	public static int Read(ref Evt_BreakDefense v)
	{
		int num = 0;
		int num5 = default;
		Unit unit = default;
		int num8 = default;
		Unit unit2 = default;
		int num11 = default;
		int num12 = default;
		int num2 = default;
		int num3 = default;
		while (true)
		{
			int num4;
			int num6;
			int num7;
			int num9;
			switch (num)
			{
			case 6:
				num4 = num5;
				num6 = 0;
				goto IL_0115;
			default:
			{
				int num13 = ExprUtility.Multiply((((-2128831035 ^ v.AtkerId) * ExprUtility.Multiply((-1569236307), (-897411777))) ^ v.TargetId), (ExprUtility.Multiply((-1569236307), (-897411777))));
				Unit atker = v.atker;
				if (atker == null)
				{
					unit = atker;
					num5 = num13;
					num = 6;
				}
				else
				{
					unit = atker;
					num5 = num13;
					num = 4;
				}
				break;
			}
			case 3:
				num7 = num8;
				num9 = ((Unit)(unit2)).LogicId;
				goto IL_0141;
			case 2:
			{
				int num10 = ExprUtility.Multiply((ExprUtility.Xor((num11), (num12))), (16777619));
				Unit target = v.target;
				if (target == null)
				{
					unit2 = target;
					num8 = num10;
					num = 5;
				}
				else
				{
					unit2 = target;
					num8 = num10;
					num = 3;
				}
				break;
			}
			case 5:
				num7 = num8;
				num9 = 0;
				goto IL_0141;
			case 4:
				num4 = num5;
				num6 = ((Unit)(unit)).LogicId;
				goto IL_0115;
			case 1:
				{
					return (num2 ^ num3) * (16777619);
				}
				IL_0115:
				num12 = num6;
				num11 = num4;
				num = 2;
				break;
				IL_0141:
				num3 = num9;
				num2 = num7;
				num = 1;
				break;
			}
		}
	}

	[TraceRt.Preserve]
	public static int Read(ref Evt_CharacterOnStage v)
	{
		int num = 0;
		Unit unit = default;
		int result = default;
		while (true)
		{
			int num2;
			switch (num)
			{
			case 1:
				num2 = ExprUtility.Multiply((-1691519837), (0));
				goto IL_0069;
			case 3:
				num2 = ((Unit)(unit)).LogicId;
				goto IL_0069;
			case 2:
				{
					return result;
				}
				IL_0069:
				result = num2;
				num = 2;
				continue;
			}
			Unit unit2 = v.unit;
			if (unit2 == null)
			{
				unit = unit2;
				num = 1;
			}
			else
			{
				unit = unit2;
				num = 3;
			}
		}
	}

	[TraceRt.Preserve]
	public static int Read(ref Evt_OnChangeSkillInvoke v)
	{
		int num = 3;
		int num5 = default;
		Unit unit = default;
		int num2 = default;
		int num3 = default;
		while (true)
		{
			int num4;
			int num6;
			switch (num)
			{
			case 0:
				num4 = num5;
				num6 = ((Unit)(unit)).LogicId;
				goto IL_0086;
			case 1:
				num4 = num5;
				num6 = 0;
				goto IL_0086;
			case 2:
				{
					return ExprUtility.Multiply((num2 ^ num3), (16777619));
				}
				IL_0086:
				num3 = num6;
				num2 = num4;
				num = 2;
				continue;
			}
			int num7 = ExprUtility.Xor((-2128831035), (v.bSupport ? 1 : 0)) * (16777619);
			Unit unit2 = v.unit;
			if (unit2 == null)
			{
				unit = unit2;
				num5 = num7;
				num = 1;
			}
			else
			{
				unit = unit2;
				num5 = num7;
				num = 0;
			}
		}
	}

	[TraceRt.Preserve]
	public static int Read(ref Evt_AppendDamage v)
	{
		int num = 1;
		int num11 = default;
		Unit unit2 = default;
		int num5 = default;
		Unit unit = default;
		int num8 = default;
		int num6 = default;
		int num2 = default;
		int num3 = default;
		while (true)
		{
			int num10;
			int num12;
			int num9;
			int num7;
			switch (num)
			{
			case 2:
				num10 = num11;
				num12 = 0;
				goto IL_013a;
			case 6:
				num10 = num11;
				num12 = ((Unit)(unit2)).LogicId;
				goto IL_013a;
			case 0:
				num9 = num5;
				num7 = ((Unit)(unit)).LogicId;
				goto IL_010e;
			case 4:
			{
				int num13 = ExprUtility.Xor(((((num8 ^ num6) * (16777619)) ^ v.AtkerId) * (16777619)), (TraceRt.FoldBits((v.Damage._serializedValue)))) * ExprUtility.Multiply((-1569236307), (-897411777));
				Unit defer = v.Defer;
				if (defer == null)
				{
					unit2 = defer;
					num11 = num13;
					num = 2;
				}
				else
				{
					unit2 = defer;
					num11 = num13;
					num = 6;
				}
				break;
			}
			case 5:
				num9 = num5;
				num7 = 0;
				goto IL_010e;
			default:
			{
				int num4 = -2128831035;
				Unit atker = v.Atker;
				if (atker == null)
				{
					unit = atker;
					num5 = num4;
					num = 5;
				}
				else
				{
					unit = atker;
					num5 = num4;
					num = 0;
				}
				break;
			}
			case 3:
				{
					return (int)((uint)((int)((uint)((int)((uint)(ExprUtility.Xor((ExprUtility.Multiply((ExprUtility.Multiply((ExprUtility.Xor((num2), (num3))), (ExprUtility.Multiply((-1569236307), (-897411777)))) ^ v.DeferId), (ExprUtility.Multiply((-1569236307), (-897411777))))), (TraceRt.FoldBits((v.HpDamage._serializedValue)))) * ExprUtility.Multiply((-1569236307), (-897411777))) ^ (v.IsExecute ? 1u : 0u)) * (16777619)) ^ (uint)v.Result) * (16777619)) ^ (uint)v.Source) * ExprUtility.Multiply((-1569236307), (-897411777));
				}
				IL_010e:
				num6 = num7;
				num8 = num9;
				num = 4;
				break;
				IL_013a:
				num3 = num12;
				num2 = num10;
				num = 3;
				break;
			}
		}
	}

	[TraceRt.Preserve]
	public static int Read(ref Evt_DamageShareHud v)
	{
		int num = 3;
		int num5 = default;
		TeamEntity teamEntity = default;
		int num2 = default;
		int num3 = default;
		while (true)
		{
			int num4;
			int num6;
			switch (num)
			{
			case 0:
				num4 = num5;
				num6 = ((TeamEntity)(teamEntity)).TeamId;
				goto IL_00a9;
			case 1:
				num4 = num5;
				num6 = ExprUtility.Multiply((-1691519837), (0));
				goto IL_00a9;
			case 2:
				{
					return (ExprUtility.Multiply((ExprUtility.Xor((num2), (num3))), (16777619)) ^ v.TeamId) * (16777619);
				}
				IL_00a9:
				num3 = num6;
				num2 = num4;
				num = 2;
				continue;
			}
			int num7 = (int)((uint)ExprUtility.Multiply((-2128831035 ^ (v.GuardReduced ? 1 : 0)), (16777619)) ^ (v.HpReduced ? 1u : 0u)) * (16777619);
			TeamEntity team = v.Team;
			if (team == null)
			{
				teamEntity = team;
				num5 = num7;
				num = 1;
			}
			else
			{
				teamEntity = team;
				num5 = num7;
				num = 0;
			}
		}
	}

	[TraceRt.Preserve]
	public static int Read(ref Evt_HealEvent v)
	{
		int num = 1;
		Unit unit = default;
		int result = default;
		while (true)
		{
			int num2;
			switch (num)
			{
			case 2:
				num2 = 0;
				goto IL_0060;
			case 0:
				num2 = ((Unit)(unit)).LogicId;
				goto IL_0060;
			case 3:
				{
					return result;
				}
				IL_0060:
				result = num2;
				num = 3;
				continue;
			}
			Unit unit2 = v.Unit;
			if (unit2 == null)
			{
				unit = unit2;
				num = 2;
			}
			else
			{
				unit = unit2;
				num = 0;
			}
		}
	}

	[TraceRt.Preserve]
	public static int Read(ref Evt_ReviveEvent v)
	{
		int num = 2;
		int num7 = default;
		int num9 = default;
		Unit unit2 = default;
		Unit unit3 = default;
		int num5 = default;
		int num6 = default;
		int num2 = default;
		int num3 = default;
		while (true)
		{
			int num12;
			int num13;
			int num8;
			int num10;
			switch (num)
			{
			case 5:
				num12 = num7;
				num13 = 0;
				goto IL_00f5;
			case 1:
				num8 = num9;
				num10 = ExprUtility.Multiply((-1691519837), (0));
				goto IL_00c9;
			case 6:
				num12 = num7;
				num13 = ((Unit)(unit2)).LogicId;
				goto IL_00f5;
			case 3:
				num8 = num9;
				num10 = ((Unit)(unit3)).LogicId;
				goto IL_00c9;
			default:
			{
				int num11 = -2128831035;
				Unit target = v.Target;
				if (target == null)
				{
					unit3 = target;
					num9 = num11;
					num = 1;
				}
				else
				{
					unit3 = target;
					num9 = num11;
					num = 3;
				}
				break;
			}
			case 4:
			{
				int num4 = (num5 ^ num6) * (16777619);
				Unit unit = v.Unit;
				if (unit == null)
				{
					unit2 = unit;
					num7 = num4;
					num = 5;
				}
				else
				{
					unit2 = unit;
					num7 = num4;
					num = 6;
				}
				break;
			}
			case 0:
				{
					return ExprUtility.Multiply((ExprUtility.Xor((num2), (num3))), (16777619));
				}
				IL_00c9:
				num6 = num10;
				num5 = num8;
				num = 4;
				break;
				IL_00f5:
				num3 = num13;
				num2 = num12;
				num = 0;
				break;
			}
		}
	}

	[TraceRt.Preserve]
	public static int Read(ref Evt_PointEvent v)
	{
		int num = 5;
		int num8 = default;
		TeamEntity teamEntity = default;
		int num11 = default;
		int num9 = default;
		Unit unit = default;
		int num5 = default;
		int num2 = default;
		int num3 = default;
		while (true)
		{
			int num12;
			int num10;
			int num4;
			int num6;
			switch (num)
			{
			case 6:
				num12 = num8;
				num10 = ((TeamEntity)(teamEntity)).TeamId;
				goto IL_0132;
			case 1:
				num12 = num8;
				num10 = 0;
				goto IL_0132;
			case 4:
			{
				int num13 = (ExprUtility.Multiply((ExprUtility.Xor((num11), (num9))), (ExprUtility.Multiply((-1569236307), (-897411777)))) ^ v.TeamId) * (16777619);
				Unit unit2 = v.Unit;
				if (unit2 == null)
				{
					unit = unit2;
					num5 = num13;
					num = 0;
				}
				else
				{
					unit = unit2;
					num5 = num13;
					num = 3;
				}
				break;
			}
			default:
			{
				int num7 = (int)((uint)(ExprUtility.Xor((-2128831035), (v.EventID)) * (16777619)) ^ (v.IsTeam ? 1u : 0u)) * (16777619);
				TeamEntity team = v.Team;
				if (team == null)
				{
					teamEntity = team;
					num8 = num7;
					num = 1;
				}
				else
				{
					teamEntity = team;
					num8 = num7;
					num = 6;
				}
				break;
			}
			case 3:
				num4 = num5;
				num6 = ((Unit)(unit)).LogicId;
				goto IL_015e;
			case 0:
				num4 = num5;
				num6 = ExprUtility.Multiply((-1691519837), (0));
				goto IL_015e;
			case 2:
				{
					return (((num2 ^ num3) * (16777619)) ^ v.UnitId) * ExprUtility.Multiply((-1569236307), (-897411777));
				}
				IL_015e:
				num3 = num6;
				num2 = num4;
				num = 2;
				break;
				IL_0132:
				num9 = num10;
				num11 = num12;
				num = 4;
				break;
			}
		}
	}

	[TraceRt.Preserve]
	public static int Read(ref Evt_TeamHpChange v)
	{
		int num = 0;
		int num5 = default;
		TeamEntity teamEntity = default;
		int num2 = default;
		int num3 = default;
		while (true)
		{
			int num4;
			int num6;
			switch (num)
			{
			case 1:
				num4 = num5;
				num6 = 0;
				goto IL_00dd;
			case 3:
				num4 = num5;
				num6 = ((TeamEntity)(teamEntity)).TeamId;
				goto IL_00dd;
			case 2:
				{
					return ExprUtility.Multiply((num2 ^ num3), (16777619));
				}
				IL_00dd:
				num3 = num6;
				num2 = num4;
				num = 2;
				continue;
			}
			int num7 = (((((((-2128831035 ^ v.Hp) * ExprUtility.Multiply((-1569236307), (-897411777))) ^ v.Hp_Max) * ExprUtility.Multiply((-1569236307), (-897411777))) ^ v.OldHp) * ExprUtility.Multiply((-1569236307), (-897411777))) ^ v.TeamId) * (16777619);
			TeamEntity team = v.team;
			if (team == null)
			{
				teamEntity = team;
				num5 = num7;
				num = 1;
			}
			else
			{
				teamEntity = team;
				num5 = num7;
				num = 3;
			}
		}
	}

	[TraceRt.Preserve]
	public static int Read(ref Evt_UnitGuardChange v)
	{
		int num = 2;
		int num5 = default;
		Unit unit = default;
		int num2 = default;
		int num3 = default;
		while (true)
		{
			int num4;
			int num6;
			switch (num)
			{
			case 1:
				num4 = num5;
				num6 = ((Unit)(unit)).LogicId;
				goto IL_00f2;
			case 3:
				num4 = num5;
				num6 = 0;
				goto IL_00f2;
			case 0:
				{
					return (num2 ^ num3) * (16777619);
				}
				IL_00f2:
				num3 = num6;
				num2 = num4;
				num = 0;
				continue;
			}
			int num7 = ExprUtility.Multiply(((((ExprUtility.Xor((ExprUtility.Xor((-2128831035), (v.Guard)) * (16777619)), (v.Guard_Max)) * ExprUtility.Multiply((-1569236307), (-897411777))) ^ v.OldGuard) * ExprUtility.Multiply((-1569236307), (-897411777))) ^ v.UnitId), (16777619));
			Unit unit2 = v.unit;
			if (unit2 == null)
			{
				unit = unit2;
				num5 = num7;
				num = 3;
			}
			else
			{
				unit = unit2;
				num5 = num7;
				num = 1;
			}
		}
	}

	[TraceRt.Preserve]
	public static int Read(ref Evt_UnitForceBackStageChange v)
	{
		int num = 3;
		int num5 = default;
		Unit unit = default;
		int num2 = default;
		int num3 = default;
		while (true)
		{
			int num4;
			int num6;
			switch (num)
			{
			case 2:
				num4 = num5;
				num6 = ((Unit)(unit)).LogicId;
				goto IL_00dd;
			case 1:
				num4 = num5;
				num6 = 0;
				goto IL_00dd;
			case 0:
				{
					return (num2 ^ num3) * (16777619);
				}
				IL_00dd:
				num3 = num6;
				num2 = num4;
				num = 0;
				continue;
			}
			int num7 = ((ExprUtility.Xor(((((-2128831035 ^ v.NewValue) * ExprUtility.Multiply((-1569236307), (-897411777))) ^ v.OldValue) * (16777619)), ((int)v.UIViewType)) * (16777619)) ^ v.UnitId) * ExprUtility.Multiply((-1569236307), (-897411777));
			Unit unit2 = v.unit;
			if (unit2 == null)
			{
				unit = unit2;
				num5 = num7;
				num = 1;
			}
			else
			{
				unit = unit2;
				num5 = num7;
				num = 2;
			}
		}
	}

	[TraceRt.Preserve]
	public static int Read(ref Evt_TeamApChange v)
	{
		int num = 1;
		int num5 = default;
		TeamEntity teamEntity = default;
		int num2 = default;
		int num3 = default;
		while (true)
		{
			int num4;
			int num6;
			switch (num)
			{
			case 2:
				num4 = num5;
				num6 = 0;
				goto IL_00e9;
			case 0:
				num4 = num5;
				num6 = ((TeamEntity)(teamEntity)).TeamId;
				goto IL_00e9;
			case 3:
				{
					return (num2 ^ num3) * (16777619);
				}
				IL_00e9:
				num3 = num6;
				num2 = num4;
				num = 3;
				continue;
			}
			int num7 = (ExprUtility.Multiply((((((-2128831035 ^ v.Ap) * ExprUtility.Multiply((-1569236307), (-897411777))) ^ v.Ap_Max) * (16777619)) ^ v.OldValue), (ExprUtility.Multiply((-1569236307), (-897411777)))) ^ v.TeamId) * ExprUtility.Multiply((-1569236307), (-897411777));
			TeamEntity team = v.team;
			if (team == null)
			{
				teamEntity = team;
				num5 = num7;
				num = 2;
			}
			else
			{
				teamEntity = team;
				num5 = num7;
				num = 0;
			}
		}
	}

	[TraceRt.Preserve]
	public static int Read(ref Evt_PpChange v)
	{
		return (ExprUtility.Multiply((((((int)((uint)(((ExprUtility.Xor((-2128831035), (v.EntityId)) * (16777619)) ^ v.EntityTeamId) * ExprUtility.Multiply((-1569236307), (-897411777))) ^ (v.ImmediatelyChange ? 1u : 0u)) * (16777619)) ^ TraceRt.FoldBits((v.OldValue._serializedValue))) * ExprUtility.Multiply((-1569236307), (-897411777))) ^ TraceRt.FoldBits((v.Pp._serializedValue))), (ExprUtility.Multiply((-1569236307), (-897411777)))) ^ TraceRt.FoldBits((v.Pp_Max._serializedValue))) * ExprUtility.Multiply((-1569236307), (-897411777));
	}

	[TraceRt.Preserve]
	public static int Read(ref Evt_ManaChange v)
	{
		return ExprUtility.Multiply((ExprUtility.Xor((ExprUtility.Multiply(((ExprUtility.Xor((ExprUtility.Multiply(((((ExprUtility.Xor((-2128831035), (v.EntityId)) * ExprUtility.Multiply((-1569236307), (-897411777))) ^ v.EntityTeamId) * ExprUtility.Multiply((-1569236307), (-897411777))) ^ (v.ImmediatelyChange ? 1 : 0)), (ExprUtility.Multiply((-1569236307), (-897411777))))), (TraceRt.FoldBits((v.OldValue._serializedValue)))) * (16777619)) ^ TraceRt.FoldBits((v.value._serializedValue))), (16777619))), (TraceRt.FoldBits((v.value_Max._serializedValue))))), (ExprUtility.Multiply((-1569236307), (-897411777))));
	}

	[TraceRt.Preserve]
	public static int Read(ref Evt_BattleTeamInit v)
	{
		int num = 5;
		int num10 = default;
		TeamEntity teamEntity2 = default;
		TeamEntity teamEntity = default;
		int num5 = default;
		int num8 = default;
		int num7 = default;
		int num2 = default;
		int num3 = default;
		while (true)
		{
			int num12;
			int num11;
			int num4;
			int num6;
			switch (num)
			{
			case 3:
				num12 = num10;
				num11 = ((TeamEntity)(teamEntity2)).TeamId;
				goto IL_012f;
			case 1:
				num12 = num10;
				num11 = 0;
				goto IL_012f;
			default:
			{
				int num13 = ExprUtility.Xor((ExprUtility.Multiply((-2128831035 ^ v.Team1Id), (16777619))), (v.Team2Id)) * (16777619);
				TeamEntity team2 = v.team1;
				if (team2 == null)
				{
					teamEntity = team2;
					num5 = num13;
					num = 6;
				}
				else
				{
					teamEntity = team2;
					num5 = num13;
					num = 0;
				}
				break;
			}
			case 2:
			{
				int num9 = (num8 ^ num7) * (16777619);
				TeamEntity team = v.team2;
				if (team == null)
				{
					teamEntity2 = team;
					num10 = num9;
					num = 1;
				}
				else
				{
					teamEntity2 = team;
					num10 = num9;
					num = 3;
				}
				break;
			}
			case 0:
				num4 = num5;
				num6 = ((TeamEntity)(teamEntity)).TeamId;
				goto IL_0103;
			case 6:
				num4 = num5;
				num6 = ExprUtility.Multiply((-1691519837), (0));
				goto IL_0103;
			case 4:
				{
					return ExprUtility.Multiply((num2 ^ num3), (16777619));
				}
				IL_0103:
				num7 = num6;
				num8 = num4;
				num = 2;
				break;
				IL_012f:
				num3 = num11;
				num2 = num12;
				num = 4;
				break;
			}
		}
	}

	[TraceRt.Preserve]
	public static int Read(ref Evt_OnRoundStart v)
	{
		return v.RoundNum;
	}

	[TraceRt.Preserve]
	public static int Read(ref Evt_OnRoundEnd v)
	{
		return v.RoundNum;
	}

	[TraceRt.Preserve]
	public static int Read(ref Evt_ShowOnStageModeChange v)
	{
		int num = 1;
		int num5 = default;
		TeamEntity teamEntity = default;
		int num2 = default;
		int num3 = default;
		while (true)
		{
			int num4;
			int num6;
			switch (num)
			{
			case 0:
				num4 = num5;
				num6 = 0;
				goto IL_0086;
			case 2:
				num4 = num5;
				num6 = ((TeamEntity)(teamEntity)).TeamId;
				goto IL_0086;
			case 3:
				{
					return (num2 ^ num3) * (16777619);
				}
				IL_0086:
				num3 = num6;
				num2 = num4;
				num = 3;
				continue;
			}
			int num7 = ExprUtility.Xor((-2128831035), (v.TeamId)) * (16777619);
			TeamEntity team = v.team;
			if (team == null)
			{
				teamEntity = team;
				num5 = num7;
				num = 0;
			}
			else
			{
				teamEntity = team;
				num5 = num7;
				num = 2;
			}
		}
	}

	[TraceRt.Preserve]
	public static int Read(ref Evt_TeamRebuildFinish v)
	{
		int num = 3;
		int num5 = default;
		TeamEntity teamEntity = default;
		int num2 = default;
		int num3 = default;
		while (true)
		{
			int num4;
			int num6;
			switch (num)
			{
			case 1:
				num4 = num5;
				num6 = ((TeamEntity)(teamEntity)).TeamId;
				goto IL_007d;
			case 2:
				num4 = num5;
				num6 = 0;
				goto IL_007d;
			case 0:
				{
					return (num2 ^ num3) * (16777619);
				}
				IL_007d:
				num3 = num6;
				num2 = num4;
				num = 0;
				continue;
			}
			int num7 = (-2128831035 ^ v.TeamId) * (16777619);
			TeamEntity team = v.team;
			if (team == null)
			{
				teamEntity = team;
				num5 = num7;
				num = 2;
			}
			else
			{
				teamEntity = team;
				num5 = num7;
				num = 1;
			}
		}
	}

	[TraceRt.Preserve]
	public static int Read(ref Evt_TeamResetPSkill v)
	{
		int num = 2;
		int num5 = default;
		TeamEntity teamEntity = default;
		int num2 = default;
		int num3 = default;
		while (true)
		{
			int num4;
			int num6;
			switch (num)
			{
			case 0:
				num4 = num5;
				num6 = 0;
				goto IL_0092;
			case 1:
				num4 = num5;
				num6 = ((TeamEntity)(teamEntity)).TeamId;
				goto IL_0092;
			case 3:
				{
					return ExprUtility.Multiply((num2 ^ num3), (ExprUtility.Multiply((-1569236307), (-897411777))));
				}
				IL_0092:
				num3 = num6;
				num2 = num4;
				num = 3;
				continue;
			}
			int num7 = ExprUtility.Multiply((-2128831035 ^ v.TeamId), (ExprUtility.Multiply((-1569236307), (-897411777))));
			TeamEntity team = v.team;
			if (team == null)
			{
				teamEntity = team;
				num5 = num7;
				num = 0;
			}
			else
			{
				teamEntity = team;
				num5 = num7;
				num = 1;
			}
		}
	}

	[TraceRt.Preserve]
	public static int Read(ref Evt_FreashTactic v)
	{
		int num = 1;
		int num5 = default;
		TeamEntity teamEntity = default;
		int num2 = default;
		int num3 = default;
		while (true)
		{
			int num4;
			int num6;
			switch (num)
			{
			case 3:
				num4 = num5;
				num6 = ExprUtility.Multiply((-1691519837), (0));
				goto IL_0092;
			case 0:
				num4 = num5;
				num6 = ((TeamEntity)(teamEntity)).TeamId;
				goto IL_0092;
			case 2:
				{
					return (num2 ^ num3) * (16777619);
				}
				IL_0092:
				num3 = num6;
				num2 = num4;
				num = 2;
				continue;
			}
			int num7 = ExprUtility.Multiply((-2128831035 ^ v.TeamId), (16777619));
			TeamEntity team = v.team;
			if (team == null)
			{
				teamEntity = team;
				num5 = num7;
				num = 3;
			}
			else
			{
				teamEntity = team;
				num5 = num7;
				num = 0;
			}
		}
	}

	[TraceRt.Preserve]
	public static int Read(ref Evt_TacticUIView v)
	{
		int num = 3;
		int num5 = default;
		TeamEntity teamEntity = default;
		int num2 = default;
		int num3 = default;
		while (true)
		{
			int num4;
			int num6;
			switch (num)
			{
			case 1:
				num4 = num5;
				num6 = ((TeamEntity)(teamEntity)).TeamId;
				goto IL_00dd;
			case 2:
				num4 = num5;
				num6 = 0;
				goto IL_00dd;
			case 0:
				{
					return ExprUtility.Xor((ExprUtility.Multiply(((ExprUtility.Xor(((num2 ^ num3) * (16777619)), (v.teamNum)) * ExprUtility.Multiply((-1569236307), (-897411777))) ^ TraceRt.TextFingerprint((string)(v.text))), (16777619))), ((int)v.type)) * (16777619);
				}
				IL_00dd:
				num3 = num6;
				num2 = num4;
				num = 0;
				continue;
			}
			int num7 = ((ExprUtility.Xor(((((-2128831035 ^ v.TeamId) * ExprUtility.Multiply((-1569236307), (-897411777))) ^ TraceRt.TextFingerprint((string)(v.anim))) * (16777619)), (v.curNum)) * (16777619)) ^ v.maxNum) * (16777619);
			TeamEntity team = v.team;
			if (team == null)
			{
				teamEntity = team;
				num5 = num7;
				num = 2;
			}
			else
			{
				teamEntity = team;
				num5 = num7;
				num = 1;
			}
		}
	}

	[TraceRt.Preserve]
	public static int Read(ref Evt_ResetRoundScore v)
	{
		return (int)v.roundScoreChangeType;
	}

	[TraceRt.Preserve]
	public static int Read(ref Evt_RoundScoreChange v)
	{
		int num = 3;
		int num5 = default;
		TeamEntity teamEntity = default;
		int num2 = default;
		int num3 = default;
		while (true)
		{
			int num4;
			int num6;
			switch (num)
			{
			case 1:
				num4 = num5;
				num6 = ((TeamEntity)(teamEntity)).TeamId;
				goto IL_0069;
			case 2:
				num4 = num5;
				num6 = 0;
				goto IL_0069;
			case 0:
				{
					return (ExprUtility.Multiply((ExprUtility.Multiply((ExprUtility.Xor(((((((num2 ^ num3) * (16777619)) ^ v.TeamId) * ExprUtility.Multiply((-1569236307), (-897411777))) ^ v.addSource) * (16777619)), (v.enemySource))), (16777619)) ^ v.newSource), (16777619)) ^ v.oldSource) * ExprUtility.Multiply((-1569236307), (-897411777));
				}
				IL_0069:
				num3 = num6;
				num2 = num4;
				num = 0;
				continue;
			}
			int num7 = -2128831035;
			TeamEntity team = v.Team;
			if (team == null)
			{
				teamEntity = team;
				num5 = num7;
				num = 2;
			}
			else
			{
				teamEntity = team;
				num5 = num7;
				num = 1;
			}
		}
	}

	[TraceRt.Preserve]
	public static int Read(ref Evt_OnBattleEnd v)
	{
		return (((int)((uint)-2128831035 ^ (v.bSkipFinishPerform ? 1u : 0u)) * (16777619)) ^ v.endBP) * (16777619);
	}

	[TraceRt.Preserve]
	public static int Read(ref Evt_ChangeExecutant v)
	{
		int num = 0;
		int num5 = default;
		TeamEntity teamEntity = default;
		int num2 = default;
		int num3 = default;
		while (true)
		{
			int num4;
			int num6;
			switch (num)
			{
			case 3:
				num4 = num5;
				num6 = ((TeamEntity)(teamEntity)).TeamId;
				goto IL_007d;
			case 2:
				num4 = num5;
				num6 = 0;
				goto IL_007d;
			case 1:
				{
					return (num2 ^ num3) * ExprUtility.Multiply((-1569236307), (-897411777));
				}
				IL_007d:
				num3 = num6;
				num2 = num4;
				num = 1;
				continue;
			}
			int num7 = (-2128831035 ^ v.TeamId) * (16777619);
			TeamEntity team = v.team;
			if (team == null)
			{
				teamEntity = team;
				num5 = num7;
				num = 2;
			}
			else
			{
				teamEntity = team;
				num5 = num7;
				num = 3;
			}
		}
	}

	[TraceRt.Preserve]
	public static int Read(ref Evt_RealBattleNeedPause v)
	{
		return (int)((uint)((int)((uint)-2128831035 ^ (v.PauseCamera ? 1u : 0u)) * (16777619)) ^ (v.PauseSnapshotUpdates ? 1u : 0u)) * ExprUtility.Multiply((-1569236307), (-897411777));
	}

	[TraceRt.Preserve]
	public static int Read(ref Evt_CloseCutscene v)
	{
		return TraceRt.TextFingerprint((string)(v.Reason));
	}

	[TraceRt.Preserve]
	public static int Read(ref Evt_ResumeUnitLogic v)
	{
		int num = 4;
		TeamEntity teamEntity = default;
		int num11 = default;
		int num7 = default;
		Unit unit2 = default;
		int num5 = default;
		int num6 = default;
		int num2 = default;
		int num3 = default;
		while (true)
		{
			int num9;
			int num8;
			int num12;
			int num13;
			switch (num)
			{
			default:
			{
				int num10 = ExprUtility.Multiply(((ExprUtility.Xor((-2128831035), (v.TeamId)) * ExprUtility.Multiply((-1569236307), (-897411777))) ^ v.UnitId), (16777619));
				TeamEntity team = v.team;
				if (team == null)
				{
					teamEntity = team;
					num11 = num10;
					num = 2;
				}
				else
				{
					teamEntity = team;
					num11 = num10;
					num = 3;
				}
				break;
			}
			case 2:
				num9 = num11;
				num8 = 0;
				goto IL_0127;
			case 0:
				num12 = num7;
				num13 = ((Unit)(unit2)).LogicId;
				goto IL_0153;
			case 3:
				num9 = num11;
				num8 = ((TeamEntity)(teamEntity)).TeamId;
				goto IL_0127;
			case 5:
				num12 = num7;
				num13 = 0;
				goto IL_0153;
			case 1:
			{
				int num4 = ExprUtility.Multiply((ExprUtility.Xor((num5), (num6))), (ExprUtility.Multiply((-1569236307), (-897411777))));
				Unit unit = v.unit;
				if (unit == null)
				{
					unit2 = unit;
					num7 = num4;
					num = 5;
				}
				else
				{
					unit2 = unit;
					num7 = num4;
					num = 0;
				}
				break;
			}
			case 6:
				{
					return (num2 ^ num3) * (16777619);
				}
				IL_0127:
				num6 = num8;
				num5 = num9;
				num = 1;
				break;
				IL_0153:
				num3 = num13;
				num2 = num12;
				num = 6;
				break;
			}
		}
	}

	[TraceRt.Preserve]
	public static int Read(ref Evt_RecordFrameLog v)
	{
		return ((ExprUtility.Xor((-2128831035), (TraceRt.FoldBits((v.fixTime._serializedValue)))) * ExprUtility.Multiply((-1569236307), (-897411777))) ^ v.frame) * ExprUtility.Multiply((-1569236307), (-897411777));
	}

	[TraceRt.Preserve]
	public static int Read(ref Evt_SpChapterTurnChange v)
	{
		return (ExprUtility.Multiply((((-2128831035 ^ v.CurValue) * (16777619)) ^ v.Max), (16777619)) ^ v.OldValue) * (16777619);
	}

	[TraceRt.Preserve]
	public static int Read(ref Evt_ChangeSpChapterState v)
	{
		return v.bEnter ? 1 : 0;
	}

	[TraceRt.Preserve]
	public static int Read(ref Evt_TriggerAddPerform v)
	{
		return (int)v.Type;
	}

	[TraceRt.Preserve]
	public static int Read(ref Evt_PSkillEvent v)
	{
		return ExprUtility.Multiply(((ExprUtility.Xor(((int)((uint)(ExprUtility.Xor((-2128831035), (v.level)) * (16777619)) ^ (uint)v.pSkillEvent) * (16777619)), (v.skillID)) * ExprUtility.Multiply((-1569236307), (-897411777))) ^ (int)v.slotType), (16777619));
	}

	[TraceRt.Preserve]
	public static int Read(ref Evt_AddBuffItem v)
	{
		return (ExprUtility.Multiply(((((ExprUtility.Xor((ExprUtility.Multiply((-2128831035 ^ v.OwnerId), (16777619))), (v.OwnerTeamId)) * (16777619)) ^ v.SourceSkillId) * (16777619)) ^ (int)v.SourceType), (16777619)) ^ TraceRt.FoldBits((v.handler))) * (16777619);
	}

	[TraceRt.Preserve]
	public static int Read(ref Evt_RemoveBuffItem v)
	{
		return (((ExprUtility.Multiply((-2128831035 ^ v.OwnerId), (16777619)) ^ v.OwnerTeamId) * ExprUtility.Multiply((-1569236307), (-897411777))) ^ TraceRt.FoldBits((v.handler))) * (16777619);
	}

	[TraceRt.Preserve]
	public static int Read(ref Evt_BuffViewChangeBase v)
	{
		return ExprUtility.Multiply((ExprUtility.Xor(((((-2128831035 ^ v.OwnerId) * (16777619)) ^ v.OwnerTeamId) * ExprUtility.Multiply((-1569236307), (-897411777))), (TraceRt.FoldBits((v.handler))))), (ExprUtility.Multiply((-1569236307), (-897411777))));
	}

	[TraceRt.Preserve]
	public static int Read(ref Evt_TokenNumChange v)
	{
		return (int)((uint)(ExprUtility.Xor(((ExprUtility.Multiply((((-2128831035 ^ v.OwnerId) * ExprUtility.Multiply((-1569236307), (-897411777))) ^ v.OwnerTeamId), (16777619)) ^ v.selfNum) * (16777619)), (v.teamNum)) * (16777619)) ^ (uint)v.type) * ExprUtility.Multiply((-1569236307), (-897411777));
	}

	[TraceRt.Preserve]
	public static int Read(ref Evt_BuffViewChangeValue v)
	{
		return (ExprUtility.Multiply((ExprUtility.Xor((ExprUtility.Xor((-2128831035), (v.OwnerId)) * (16777619)), (v.OwnerTeamId))), (16777619)) ^ TraceRt.FoldBits((v.handler))) * (16777619);
	}

	[TraceRt.Preserve]
	public static int Read(ref Evt_BuffViewChangeState v)
	{
		return (ExprUtility.Multiply((ExprUtility.Multiply((-2128831035 ^ v.OwnerId), (16777619)) ^ v.OwnerTeamId), (16777619)) ^ TraceRt.FoldBits((v.handler))) * (16777619);
	}

	[TraceRt.Preserve]
	public static int Read(ref Evt_BuffValueChangeState v)
	{
		return (((ExprUtility.Multiply((-2128831035 ^ v.OwnerId), (ExprUtility.Multiply((-1569236307), (-897411777)))) ^ v.OwnerTeamId) * (16777619)) ^ TraceRt.FoldBits((v.handler))) * ExprUtility.Multiply((-1569236307), (-897411777));
	}

	[TraceRt.Preserve]
	public static int Read(ref Evt_TokenCommon v)
	{
		int num = 3;
		int num5 = default;
		Unit unit = default;
		int num2 = default;
		int num3 = default;
		while (true)
		{
			int num4;
			int num6;
			switch (num)
			{
			case 2:
				num4 = num5;
				num6 = ((Unit)(unit)).LogicId;
				goto IL_007d;
			case 1:
				num4 = num5;
				num6 = 0;
				goto IL_007d;
			case 0:
				{
					return (int)((uint)((((((((num2 ^ num3) * (16777619)) ^ v.OwnerId) * ExprUtility.Multiply((-1569236307), (-897411777))) ^ v.PSkillId) * (16777619)) ^ v.TokenState) * (16777619)) ^ (uint)v.Type) * (16777619);
				}
				IL_007d:
				num3 = num6;
				num2 = num4;
				num = 0;
				continue;
			}
			int num7 = (-2128831035 ^ v.Num) * (16777619);
			Unit owner = v.Owner;
			if (owner == null)
			{
				unit = owner;
				num5 = num7;
				num = 1;
			}
			else
			{
				unit = owner;
				num5 = num7;
				num = 2;
			}
		}
	}

	[TraceRt.Preserve]
	public static int Read(ref Evt_ColliderUseToken v)
	{
		int num = 2;
		int num5 = default;
		Unit unit = default;
		int num2 = default;
		int num3 = default;
		while (true)
		{
			int num4;
			int num6;
			switch (num)
			{
			case 1:
				num4 = num5;
				num6 = ((Unit)(unit)).LogicId;
				goto IL_0072;
			case 3:
				num4 = num5;
				num6 = ExprUtility.Multiply((-1691519837), (0));
				goto IL_0072;
			case 0:
				{
					return (int)((uint)((num2 ^ num3) * (16777619)) ^ (uint)v.Type) * ExprUtility.Multiply((-1569236307), (-897411777));
				}
				IL_0072:
				num3 = num6;
				num2 = num4;
				num = 0;
				continue;
			}
			int num7 = -2128831035;
			Unit owner = v.Owner;
			if (owner == null)
			{
				unit = owner;
				num5 = num7;
				num = 3;
			}
			else
			{
				unit = owner;
				num5 = num7;
				num = 1;
			}
		}
	}

	[TraceRt.Preserve]
	public static int Read(ref Evt_PreTokenModify v)
	{
		int num = 0;
		int num5 = default;
		Unit unit = default;
		int num2 = default;
		int num3 = default;
		while (true)
		{
			int num4;
			int num6;
			switch (num)
			{
			case 3:
				num4 = num5;
				num6 = ((Unit)(unit)).LogicId;
				goto IL_0092;
			case 1:
				num4 = num5;
				num6 = 0;
				goto IL_0092;
			case 2:
				{
					return (int)((uint)ExprUtility.Multiply((ExprUtility.Xor((num2), (num3))), (ExprUtility.Multiply((-1569236307), (-897411777)))) ^ (uint)v.Type) * (16777619);
				}
				IL_0092:
				num3 = num6;
				num2 = num4;
				num = 2;
				continue;
			}
			int num7 = ExprUtility.Xor((-2128831035), (v.Num)) * ExprUtility.Multiply((-1569236307), (-897411777));
			Unit owner = v.Owner;
			if (owner == null)
			{
				unit = owner;
				num5 = num7;
				num = 1;
			}
			else
			{
				unit = owner;
				num5 = num7;
				num = 3;
			}
		}
	}

	[TraceRt.Preserve]
	public static int Read(ref Evt_OnTokenModify v)
	{
		int num = 2;
		int num5 = default;
		Unit unit = default;
		int num2 = default;
		int num3 = default;
		while (true)
		{
			int num4;
			int num6;
			switch (num)
			{
			case 3:
				num4 = num5;
				num6 = ExprUtility.Multiply((-1691519837), (0));
				goto IL_0086;
			case 1:
				num4 = num5;
				num6 = ((Unit)(unit)).LogicId;
				goto IL_0086;
			case 0:
				{
					return ExprUtility.Multiply((((num2 ^ num3) * (16777619)) ^ (int)v.Type), (16777619));
				}
				IL_0086:
				num3 = num6;
				num2 = num4;
				num = 0;
				continue;
			}
			int num7 = (-2128831035 ^ v.Num) * (16777619);
			Unit owner = v.Owner;
			if (owner == null)
			{
				unit = owner;
				num5 = num7;
				num = 3;
			}
			else
			{
				unit = owner;
				num5 = num7;
				num = 1;
			}
		}
	}

	[TraceRt.Preserve]
	public static int Read(ref Evt_TokenActive v)
	{
		int num = 0;
		int num5 = default;
		Unit unit = default;
		int num2 = default;
		int num3 = default;
		while (true)
		{
			int num4;
			int num6;
			switch (num)
			{
			case 3:
				num4 = num5;
				num6 = ((Unit)(unit)).LogicId;
				goto IL_0092;
			case 1:
				num4 = num5;
				num6 = 0;
				goto IL_0092;
			case 2:
				{
					return (int)((uint)ExprUtility.Multiply((num2 ^ num3), (16777619)) ^ (uint)v.Type) * (16777619);
				}
				IL_0092:
				num3 = num6;
				num2 = num4;
				num = 2;
				continue;
			}
			int num7 = ExprUtility.Multiply((-2128831035 ^ v.Num), (ExprUtility.Multiply((-1569236307), (-897411777))));
			Unit owner = v.Owner;
			if (owner == null)
			{
				unit = owner;
				num5 = num7;
				num = 1;
			}
			else
			{
				unit = owner;
				num5 = num7;
				num = 3;
			}
		}
	}

	[TraceRt.Preserve]
	public static int Read(ref Evt_InputVKey v)
	{
		int num = 3;
		int num5 = default;
		TeamEntity teamEntity = default;
		int num2 = default;
		int num3 = default;
		while (true)
		{
			int num4;
			int num6;
			switch (num)
			{
			case 2:
				num4 = num5;
				num6 = ((TeamEntity)(teamEntity)).TeamId;
				goto IL_00d4;
			case 1:
				num4 = num5;
				num6 = 0;
				goto IL_00d4;
			case 0:
				{
					return ExprUtility.Multiply((ExprUtility.Xor((ExprUtility.Xor(((((num2 ^ num3) * (16777619)) ^ TraceRt.FoldBits((v.vector.x._serializedValue))) * ExprUtility.Multiply((-1569236307), (-897411777))), (TraceRt.FoldBits((v.vector.y._serializedValue)))) * (16777619)), (TraceRt.FoldBits((v.vector.z._serializedValue))))), (16777619));
				}
				IL_00d4:
				num3 = num6;
				num2 = num4;
				num = 0;
				continue;
			}
			int num7 = (int)((uint)ExprUtility.Multiply(((((ExprUtility.Xor((-2128831035), (v.TeamId)) * (16777619)) ^ v.extraInfo) * (16777619)) ^ (int)v.key), (16777619)) ^ (v.tap ? 1u : 0u)) * (16777619);
			TeamEntity team = v.team;
			if (team == null)
			{
				teamEntity = team;
				num5 = num7;
				num = 1;
			}
			else
			{
				teamEntity = team;
				num5 = num7;
				num = 2;
			}
		}
	}

	[TraceRt.Preserve]
	public static int Read(ref Evt_PvpEndCommandRequested v)
	{
		return v.vkey;
	}

	[TraceRt.Preserve]
	public static int Read(ref Evt_PVPStartCountDown v)
	{
		return v.seconds;
	}

	[TraceRt.Preserve]
	public static int Read(ref Evt_PVPCountDownUpdate v)
	{
		return ((ExprUtility.Xor((ExprUtility.Multiply((ExprUtility.Xor((-2128831035), (TraceRt.FoldBits((v.elapseTime._serializedValue))))), (16777619))), (TraceRt.FoldBits((v.residueTime._serializedValue)))) * (16777619)) ^ TraceRt.FoldBits((v.totalTime._serializedValue))) * (16777619);
	}

	[TraceRt.Preserve]
	public static int Read(ref Evt_PVPMatchResult v)
	{
		return ExprUtility.Xor(((-2128831035 ^ TraceRt.TextFingerprint((string)(v.Reason))) * (16777619)), ((int)v.Result)) * (16777619);
	}

	[TraceRt.Preserve]
	public static int Read(ref Evt_TacticChangeStatusChanged v)
	{
		return v.Timeout ? 1 : 0;
	}

	[TraceRt.Preserve]
	public static int Read(ref Evt_FreashFeature v)
	{
		return ExprUtility.Multiply(((ExprUtility.Xor((-2128831035), (v.OwnerLogicId)) * (16777619)) ^ v.TeamId), (16777619));
	}

	[TraceRt.Preserve]
	public static int Read(ref Evt_SwitchUI v)
	{
		return ExprUtility.Multiply((ExprUtility.Multiply((-2128831035 ^ (v.bOpen ? 1 : 0)), (16777619)) ^ (v.noPlaySpecial ? 1 : 0)), (ExprUtility.Multiply((-1569236307), (-897411777))));
	}

	[TraceRt.Preserve]
	public static int Read(ref Evt_OnUsePSkill v)
	{
		return ExprUtility.Xor(((((-2128831035 ^ v.OwnerId) * ExprUtility.Multiply((-1569236307), (-897411777))) ^ v.OwnerTeamId) * ExprUtility.Multiply((-1569236307), (-897411777))), (v.PskillId)) * (16777619);
	}

	[TraceRt.Preserve]
	public static int Read(ref Evt_OnPuppetLiveStateChange v)
	{
		int num = 5;
		int num5 = default;
		int num7 = default;
		Unit unit2 = default;
		Unit unit = default;
		int num10 = default;
		int num11 = default;
		int num2 = default;
		int num3 = default;
		while (true)
		{
			int num12;
			int num13;
			int num6;
			int num8;
			switch (num)
			{
			case 6:
				num12 = num5;
				num13 = ExprUtility.Multiply((-1691519837), (0));
				goto IL_00e6;
			case 0:
				num6 = num7;
				num8 = ((Unit)(unit2)).LogicId;
				goto IL_0112;
			case 3:
				num12 = num5;
				num13 = ((Unit)(unit)).LogicId;
				goto IL_00e6;
			case 2:
			{
				int num9 = (num10 ^ num11) * (16777619);
				Unit puppet = v.puppet;
				if (puppet == null)
				{
					unit2 = puppet;
					num7 = num9;
					num = 4;
				}
				else
				{
					unit2 = puppet;
					num7 = num9;
					num = 0;
				}
				break;
			}
			case 4:
				num6 = num7;
				num8 = 0;
				goto IL_0112;
			default:
			{
				int num4 = ExprUtility.Xor((-2128831035), (v.bAlive ? 1 : 0)) * (16777619);
				Unit owner = v.owner;
				if (owner == null)
				{
					unit = owner;
					num5 = num4;
					num = 6;
				}
				else
				{
					unit = owner;
					num5 = num4;
					num = 3;
				}
				break;
			}
			case 1:
				{
					return (num2 ^ num3) * (16777619);
				}
				IL_0112:
				num3 = num8;
				num2 = num6;
				num = 1;
				break;
				IL_00e6:
				num11 = num13;
				num10 = num12;
				num = 2;
				break;
			}
		}
	}

	[TraceRt.Preserve]
	public static int Read(ref Evt_UIEvent v)
	{
		return (int)v.eventName;
	}

	[TraceRt.Preserve]
	public static int Read(ref Evt_PreBattleUIStateChange v)
	{
		return (int)v.state;
	}

	[TraceRt.Preserve]
	public static int Read(ref Evt_SetAnchorLineMaxDis v)
	{
		return TraceRt.FoldBits((v.dis._serializedValue));
	}

	[TraceRt.Preserve]
	public static int Read(ref Evt_OnFixedUpdateTimeScaleFresh v)
	{
		return TraceRt.FoldBits((v.FixedDelta._serializedValue));
	}

	[TraceRt.Preserve]
	public static int Read(ref Evt_PreBattleSystemProgressPanelLoad v)
	{
		return ExprUtility.Xor(((-2128831035 ^ v.status) * (16777619)), (v.type)) * ExprUtility.Multiply((-1569236307), (-897411777));
	}

	[TraceRt.Preserve]
	public static int Read(ref Evt_PreBattleSystemProgressPanelChange v)
	{
		return (ExprUtility.Multiply((ExprUtility.Xor((-2128831035), (v.status))), (ExprUtility.Multiply((-1569236307), (-897411777)))) ^ v.type) * (16777619);
	}

	[TraceRt.Preserve]
	public static int Read(ref Evt_TLTickFinish v)
	{
		int num = 1;
		Unit unit = default;
		int result = default;
		while (true)
		{
			int num2;
			switch (num)
			{
			case 0:
				num2 = ExprUtility.Multiply((-1691519837), (0));
				goto IL_0069;
			case 2:
				num2 = ((Unit)(unit)).LogicId;
				goto IL_0069;
			case 3:
				{
					return result;
				}
				IL_0069:
				result = num2;
				num = 3;
				continue;
			}
			Unit unit2 = v.unit;
			if (unit2 == null)
			{
				unit = unit2;
				num = 0;
			}
			else
			{
				unit = unit2;
				num = 2;
			}
		}
	}

	[TraceRt.Preserve]
	public static int Read(ref Evt_ReportAchievementValue v)
	{
		int num = 1;
		int num5 = default;
		Unit unit = default;
		int num2 = default;
		int num3 = default;
		while (true)
		{
			int num4;
			int num6;
			switch (num)
			{
			case 2:
				num4 = num5;
				num6 = 0;
				goto IL_0086;
			case 0:
				num4 = num5;
				num6 = ((Unit)(unit)).LogicId;
				goto IL_0086;
			case 3:
				{
					return (ExprUtility.Multiply((num2 ^ num3), (ExprUtility.Multiply((-1569236307), (-897411777)))) ^ v.value) * (16777619);
				}
				IL_0086:
				num3 = num6;
				num2 = num4;
				num = 3;
				continue;
			}
			int num7 = (-2128831035 ^ v.key) * ExprUtility.Multiply((-1569236307), (-897411777));
			Unit unit2 = v.unit;
			if (unit2 == null)
			{
				unit = unit2;
				num5 = num7;
				num = 2;
			}
			else
			{
				unit = unit2;
				num5 = num7;
				num = 0;
			}
		}
	}

	[TraceRt.Preserve]
	public static int Read(ref Evt_AgainstResult v)
	{
		int num = 1;
		int num5 = default;
		TeamEntity teamEntity = default;
		int num2 = default;
		int num3 = default;
		while (true)
		{
			int num4;
			int num6;
			switch (num)
			{
			case 3:
				num4 = num5;
				num6 = 0;
				goto IL_0086;
			case 0:
				num4 = num5;
				num6 = ((TeamEntity)(teamEntity)).TeamId;
				goto IL_0086;
			case 2:
				{
					return ExprUtility.Xor((num2), (num3)) * (16777619);
				}
				IL_0086:
				num3 = num6;
				num2 = num4;
				num = 2;
				continue;
			}
			int num7 = (-2128831035 ^ v.WinnerId) * ExprUtility.Multiply((-1569236307), (-897411777));
			TeamEntity winner = v.winner;
			if (winner == null)
			{
				teamEntity = winner;
				num5 = num7;
				num = 3;
			}
			else
			{
				teamEntity = winner;
				num5 = num7;
				num = 0;
			}
		}
	}

	[TraceRt.Preserve]
	public static int Read(ref Evt_OnAfterProcessVKey v)
	{
		return v.vkey;
	}

	[TraceRt.Preserve]
	public static int Read(ref Evt_EnterDecisionPhase v)
	{
		return ExprUtility.Xor((ExprUtility.Xor((-2128831035), (TraceRt.FoldBits((v.duration._serializedValue)))) * ExprUtility.Multiply((-1569236307), (-897411777))), (v.forceOpen ? 1 : 0)) * (16777619);
	}

	[TraceRt.Preserve]
	public static int Read(ref Evt_ViewUnitPause v)
	{
		return ExprUtility.Multiply((((-2128831035 ^ v.LogicId) * ExprUtility.Multiply((-1569236307), (-897411777))) ^ (v.Pause ? 1 : 0)), (16777619));
	}

	[TraceRt.Preserve]
	public static int Read(ref Evt_CharFormStateChange v)
	{
		return v.FormState;
	}

	[TraceRt.Preserve]
	public static int Read(ref Evt_CultivationInteract v)
	{
		int num = 1;
		while (true)
		{
			switch (num)
			{
			case 2:
				return ExprUtility.Multiply((-1691519837), (0));
			case 0:
				return (int)((uint)ExprUtility.Multiply((-2128831035 ^ v.CharacterPosition), (16777619)) ^ (v.SwitchCameraOnly ? 1u : 0u)) * ExprUtility.Multiply((-1569236307), (-897411777));
			}
			num = ((v != null) ? 0 : 2);
		}
	}

	[TraceRt.Preserve]
	public static int Read(ref Evt_SetCultivationInteractIdleState v)
	{
		return ExprUtility.Xor(((int)((uint)ExprUtility.Multiply((-2128831035 ^ v.CharacterPosition), (16777619)) ^ (v.IsSpecial ? 1u : 0u)) * ExprUtility.Multiply((-1569236307), (-897411777))), (v.StoryCharacterID)) * (16777619);
	}

	[TraceRt.Preserve]
	public static int Read(ref Evt_CultivationInteract_StopCutscene v)
	{
		return v.CharacterPosition;
	}

	[TraceRt.Preserve]
	public static int Read(ref Evt_CultivationInteract_CallOutput v)
	{
		return v.CharacterPosition;
	}

	[TraceRt.Preserve]
	public static int Read(ref Evt_CultivationPlayBlendCutscene v)
	{
		int num = 2;
		while (true)
		{
			switch (num)
			{
			case 1:
				return 0;
			case 0:
				return ExprUtility.Xor(((-2128831035 ^ TraceRt.TextFingerprint((string)(v.BlendCutscenePath))) * (16777619)), (v.CharacterPosition)) * (16777619);
			}
			num = ((v == null) ? 1 : 0);
		}
	}

	[TraceRt.Preserve]
	public static int Read(ref Evt_CultivationSchedule v)
	{
		int num = 2;
		while (true)
		{
			switch (num)
			{
			case 1:
				return ExprUtility.Multiply((-1691519837), (0));
			case 0:
				return ExprUtility.Xor(((-2128831035 ^ v.CharacterPosition) * (16777619)), (v.StoryCharacterID)) * (16777619);
			}
			num = ((v != null) ? 0 : 1);
		}
	}

	[TraceRt.Preserve]
	public static int Read(ref Evt_CultivationSchedule_StopCutscene v)
	{
		return ExprUtility.Multiply((((-2128831035 ^ v.CharacterPosition) * (16777619)) ^ v.StoryCharacterID), (16777619));
	}

	[TraceRt.Preserve]
	public static int Read(ref Evt_CultivationSchedule_CallOutput v)
	{
		return (((-2128831035 ^ v.CharacterPosition) * (16777619)) ^ v.StoryCharacterID) * (16777619);
	}

	[TraceRt.Preserve]
	public static int Read(ref Evt_CallNodeEnd v)
	{
		return TraceRt.TextFingerprint((string)(v.NodeName));
	}

	[TraceRt.Preserve]
	public static int Read(ref Evt_UIOpenTweenFinished v)
	{
		return ExprUtility.Xor(((-2128831035 ^ TraceRt.TextFingerprint((string)(v.PanelName))) * (16777619)), (TraceRt.TextFingerprint((string)(v.ViewResName)))) * (16777619);
	}

	[TraceRt.Preserve]
	public static int Read(ref Evt_UICloseTweenFinished v)
	{
		return (ExprUtility.Multiply((-2128831035 ^ TraceRt.TextFingerprint((string)(v.PanelName))), (ExprUtility.Multiply((-1569236307), (-897411777)))) ^ TraceRt.TextFingerprint((string)(v.ViewResName))) * (16777619);
	}

	[TraceRt.Preserve]
	public static int Read(ref Evt_CloseUIPanelWithOutTween v)
	{
		return TraceRt.TextFingerprint((string)(v.PanelName));
	}

	[TraceRt.Preserve]
	public static int Read(ref OnClosePanelStart v)
	{
		return ((ExprUtility.Xor((-2128831035), (v.IsNotFull ? 1 : 0)) * ExprUtility.Multiply((-1569236307), (-897411777))) ^ TraceRt.TextFingerprint((string)(v.PanelName))) * ExprUtility.Multiply((-1569236307), (-897411777));
	}

	[TraceRt.Preserve]
	public static int Read(ref Evt_PlayUIAnimation v)
	{
		return ((ExprUtility.Xor((-2128831035), (TraceRt.TextFingerprint((string)(v.animationName)))) * (16777619)) ^ TraceRt.TextFingerprint((string)(v.panelName))) * (16777619);
	}

	[TraceRt.Preserve]
	public static int Read(ref Evt_UI_InBattleDialogRefresh v)
	{
		return v.p2;
	}

	[TraceRt.Preserve]
	public static int Read(ref Evt_CloseDialoguePanel v)
	{
		return (int)((uint)((-2128831035 ^ v.DialogueID) * (16777619)) ^ (uint)v.UIType) * ExprUtility.Multiply((-1569236307), (-897411777));
	}

	[TraceRt.Preserve]
	public static int Read(ref Evt_OnUIClose v)
	{
		return TraceRt.TextFingerprint((string)(v.PanelName));
	}

	[TraceRt.Preserve]
	public static int Read(ref Evt_OnLuckyMomentBtn v)
	{
		return ExprUtility.Multiply((ExprUtility.Xor(((-2128831035 ^ TraceRt.TextFingerprint((string)(v.Content))) * (16777619)), (v.Option))), (16777619));
	}

	[TraceRt.Preserve]
	public static int Read(ref Evt_SendBulletComment v)
	{
		return TraceRt.TextFingerprint((string)(v.Content));
	}

	[TraceRt.Preserve]
	public static int Read(ref Evt_LongSubtitlesFinish v)
	{
		return v.closeImedia ? 1 : 0;
	}

	[TraceRt.Preserve]
	public static int Read(ref Evt_NewbieGuideNotifyFinish v)
	{
		return (((-2128831035 ^ v.GuideID) * (16777619)) ^ v.StepID) * ExprUtility.Multiply((-1569236307), (-897411777));
	}

	[TraceRt.Preserve]
	public static int Read(ref Evt_NewbieGuideNotifyFailure v)
	{
		return (((ExprUtility.Multiply((-2128831035 ^ v.GuideID), (16777619)) ^ TraceRt.TextFingerprint((string)(v.Reason))) * (16777619)) ^ v.StepID) * (16777619);
	}

	[TraceRt.Preserve]
	public static int Read(ref Evt_NewbieGuideStepAdvancing v)
	{
		return (int)((uint)(ExprUtility.Xor(((-2128831035 ^ v.GuideID) * (16777619)), (v.StepID)) * (16777619)) ^ (v.Success ? 1u : 0u)) * (16777619);
	}

	[TraceRt.Preserve]
	public static int Read(ref Evt_NewbieGuideFlowStart v)
	{
		return v.GuideId;
	}

	[TraceRt.Preserve]
	public static int Read(ref Evt_NewbieGuideFlowEnd v)
	{
		return v.GuideId;
	}

	[TraceRt.Preserve]
	public static int Read(ref Evt_UIAnimFrame v)
	{
		return TraceRt.TextFingerprint((string)(v.EventName));
	}

	[TraceRt.Preserve]
	public static int Read(ref Evt_BattleTestInputAck v)
	{
		return ExprUtility.Xor((ExprUtility.Multiply((((((int)((uint)(ExprUtility.Xor((ExprUtility.Xor((-2128831035), (v.accepted ? 1 : 0)) * (16777619)), ((int)v.action)) * (16777619)) ^ (uint)v.key) * (16777619)) ^ TraceRt.FoldBits((v.runId))) * (16777619)) ^ v.sequence), (16777619))), (v.teamId)) * (16777619);
	}
}
