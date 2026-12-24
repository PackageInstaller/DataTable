namespace VGame.Battle.Function
{
	[FriendOf(typeof(HurtComponent))]
	public static class HurtComponentSystem
	{
		[EntitySystem]
		public class VGame_Battle_Model_HurtComponent_ResetSystem : ResetSystem<HurtComponent>
		{
			protected override void Reset(HurtComponent self)
			{
				HurtComponentSystem.Reset((HurtComponent)(self));
			}
		}

		[EntitySystem]
		private static void Reset(this HurtComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 4;
				goto IL_0008;
			}
			goto IL_00c2;
			IL_00c2:
			num = 3;
			goto IL_0008;
			IL_0008:
			int num2 = default;
			AttackInfo attackInfo = default;
			HurtComponent hurtComponent3 = default;
			object obj3 = default;
			object obj = default;
			HurtComponent hurtComponent = default;
			while (true)
			{
				AttackInfo attackInfo2;
				int num3;
				HurtComponent hurtComponent4;
				object obj4;
				HurtComponent hurtComponent2;
				object obj2;
				switch (num)
				{
				case 3:
					attackInfo2 = ((HurtComponent)(self)).AttackInfo;
					num3 = ExprUtility.Multiply((-1691519837), (0));
					if (TraceRt.On)
					{
						num2 = num3;
						attackInfo = attackInfo2;
						num = 5;
						continue;
					}
					goto IL_014f;
				case 7:
					hurtComponent3.lastAtker = (Unit)obj3;
					hurtComponent4 = self;
					obj4 = null;
					if (TraceRt.On)
					{
						obj = obj4;
						hurtComponent = hurtComponent4;
						num = 6;
						continue;
					}
					goto IL_0187;
				case 5:
					attackInfo2 = attackInfo;
					num3 = TraceRt.WI((num2), (ExprUtility.Multiply((828492765), (1423496703))));
					goto IL_014f;
				case 6:
					hurtComponent4 = hurtComponent;
					obj4 = obj;
					TraceRt.WO((obj4), (148151034));
					goto IL_0187;
				case 2:
					hurtComponent2 = hurtComponent3;
					obj2 = obj3;
					TraceRt.WO((obj2), (73142625));
					goto IL_016a;
				case 1:
					attackInfo.Hit = (byte)num2 != 0;
					((HurtComponent)(self)).CacheCrush = (((byte)(0))) != 0;
					((HurtComponent)(self)).CacheFocus = (((byte)(0))) != 0;
					hurtComponent2 = self;
					obj2 = null;
					if (TraceRt.On)
					{
						obj3 = obj2;
						hurtComponent3 = hurtComponent2;
						num = 2;
						continue;
					}
					goto IL_016a;
				case 0:
					{
						hurtComponent.lastRealAtker = (Unit)obj;
						return;
					}
					IL_016a:
					obj3 = obj2;
					hurtComponent3 = hurtComponent2;
					num = 7;
					continue;
					IL_014f:
					num2 = num3;
					attackInfo = attackInfo2;
					num = 1;
					continue;
					IL_0187:
					obj = obj4;
					hurtComponent = hurtComponent4;
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E0((506056120));
			goto IL_00c2;
		}

		public static void Reinit(this HurtComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_000b;
			}
			goto IL_0023;
			IL_0023:
			num = 1;
			goto IL_000b;
			IL_000b:
			AttackInfo attackInfo = default;
			int num2 = default;
			while (true)
			{
				AttackInfo attackInfo2;
				int num3;
				switch (num)
				{
				case 2:
					attackInfo2 = attackInfo;
					num3 = TraceRt.WI((num2), (373011322));
					goto IL_00bd;
				case 1:
					HurtComponentSystem.Reset((HurtComponent)(self));
					((HurtComponent)(self)).AttackInfo = (AttackInfo)(new AttackInfo());
					attackInfo2 = ((HurtComponent)(self)).AttackInfo;
					num3 = 0;
					if (TraceRt.On)
					{
						num2 = num3;
						attackInfo = attackInfo2;
						num = 2;
						continue;
					}
					goto IL_00bd;
				case 3:
					{
						attackInfo.Hit = (byte)num2 != 0;
						return;
					}
					IL_00bd:
					num2 = num3;
					attackInfo = attackInfo2;
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Add((-1432083511), (1844693485))));
			goto IL_0023;
		}

		public static (string effectPath, int soundId) GetEffectPathByBattlePointID(this HurtComponent self, Unit attacker, int bpID)
		{
			int num;
			if (TraceRt.On)
			{
				num = 5;
				goto IL_000c;
			}
			goto IL_008c;
			IL_008c:
			num = 4;
			goto IL_000c;
			IL_000c:
			CCharacter cCharacter = default;
			CEffectTemplate cEffectTemplate = default;
			CSubSkillParam curSkillParam = default;
			Effect value = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					cCharacter = ((Unit)(attacker)).GetConfig<CCharacter>();
					num = ((cCharacter == null) ? 7 : 8);
					continue;
				case 2:
					return (effectPath: string.Empty, soundId: ExprUtility.Multiply((-1691519837), (0)));
				case 8:
					cEffectTemplate = ((TbEffectTemplate)(((Tables)(CfgManager.tables)).TbEffectTemplate)).Get((((CCharacter)(cCharacter)).EffectTemplate), (bpID));
					num = ((cEffectTemplate != null) ? 6 : 2);
					continue;
				case 0:
					return (effectPath: string.Empty, soundId: ExprUtility.Multiply((-1691519837), (0)));
				case 1:
				{
					ESubSkillType key = ((CSubSkillParam)(curSkillParam)).SubSkillType;
					num = ((((CEffectTemplate)(cEffectTemplate)).SubSkillEffectMap_Ref.TryGetValue(key, out value) && value != null) ? 9 : 0);
					continue;
				}
				case 7:
					return (effectPath: string.Empty, soundId: 0);
				case 6:
					curSkillParam = ((HurtComponent)(self)).AttackInfo.curSkillParam;
					num = ((curSkillParam != null) ? 1 : 3);
					continue;
				case 3:
					return (effectPath: string.Empty, soundId: ExprUtility.Multiply((-1691519837), (0)));
				case 9:
					return (effectPath: ((Effect)(value)).EffectPrefab, soundId: ((Effect)(value)).EffectSoundId);
				}
				break;
			}
			TraceRt.E1((220915679), (bpID));
			goto IL_008c;
		}

		public static void SetLastAtker(this HurtComponent self, Unit attacker)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_00a7;
			IL_00a7:
			num = 7;
			goto IL_0008;
			IL_0008:
			Unit unit = default;
			HurtComponent hurtComponent = default;
			HurtComponent hurtComponent6 = default;
			Unit unit6 = default;
			HurtComponent hurtComponent3 = default;
			Unit unit3 = default;
			while (true)
			{
				HurtComponent hurtComponent4;
				Unit unit4;
				HurtComponent hurtComponent5;
				Unit unit5;
				HurtComponent hurtComponent2;
				Unit unit2;
				switch (num)
				{
				case 3:
					hurtComponent4 = self;
					unit4 = attacker;
					if (TraceRt.On)
					{
						unit = unit4;
						hurtComponent = hurtComponent4;
						num = 6;
						continue;
					}
					goto IL_0182;
				case 5:
					hurtComponent6.lastAtker = unit6;
					return;
				case 8:
					hurtComponent5 = self;
					unit5 = ((Unit)(attacker)).RootUnit;
					if (TraceRt.On)
					{
						unit6 = unit5;
						hurtComponent6 = hurtComponent5;
						num = 2;
						continue;
					}
					goto IL_0165;
				case 1:
					hurtComponent3.lastRealAtker = unit3;
					num = ((((Unit)(attacker)).Type != (EEntityType)2) ? 3 : 8);
					continue;
				case 7:
					hurtComponent2 = self;
					unit2 = attacker;
					if (TraceRt.On)
					{
						unit3 = unit2;
						hurtComponent3 = hurtComponent2;
						num = 4;
						continue;
					}
					goto IL_014a;
				case 2:
					hurtComponent5 = hurtComponent6;
					unit5 = unit6;
					TraceRt.WO((unit5), (290527000));
					goto IL_0165;
				case 6:
					hurtComponent4 = hurtComponent;
					unit4 = unit;
					TraceRt.WO((unit4), (94504035));
					goto IL_0182;
				case 4:
					hurtComponent2 = hurtComponent3;
					unit2 = unit3;
					TraceRt.WO((unit2), (ExprUtility.Add((797788810), (-632208201))));
					goto IL_014a;
				case 9:
					{
						hurtComponent.lastAtker = unit;
						return;
					}
					IL_0165:
					unit6 = unit5;
					hurtComponent6 = hurtComponent5;
					num = 5;
					continue;
					IL_014a:
					unit3 = unit2;
					hurtComponent3 = hurtComponent2;
					num = 1;
					continue;
					IL_0182:
					unit = unit4;
					hurtComponent = hurtComponent4;
					num = 9;
					continue;
				}
				break;
			}
			TraceRt.E0((179038915));
			goto IL_00a7;
		}

		public static Unit GetLastAtker(this HurtComponent self)
		{
			return self.lastAtker;
		}

		public static Unit GetLastRealAtker(this HurtComponent self)
		{
						goto __obf_state_6_default;
			__obf_state_6_3:
				if (((Entity)(self.lastRealAtker)).IsDisposed)
				{
					goto __obf_state_6_0;
				}
				goto IL_0026;
			__obf_state_6_0:
				return self.lastAtker;
			__obf_state_6_default:
				if (self.lastRealAtker != null)
				{
					goto __obf_state_6_3;
				}
				goto IL_0026;
			__obf_state_6_2:
				{
					return self.lastRealAtker;
				}
			IL_0026:
				goto __obf_state_6_2;


		}
	}
}
