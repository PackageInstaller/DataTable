namespace VGame.Battle.Function
{
	[FriendOf(typeof(HpLockComponent))]
	public static class HpLockComponentSystem
	{
		[EntitySystem]
		public class VGame_Battle_Model_HpLockComponent_AwakeSystem : AwakeSystem<HpLockComponent>
		{
			protected override void Awake(HpLockComponent self)
			{
				HpLockComponentSystem.Awake((HpLockComponent)(self));
			}
		}

		[EntitySystem]
		public class VGame_Battle_Model_HpLockComponent_DestroySystem : DestroySystem<HpLockComponent>
		{
			protected override void Destroy(HpLockComponent self)
			{
				HpLockComponentSystem.Destroy((HpLockComponent)(self));
			}
		}

		[EntitySystem]
		public class VGame_Battle_Model_HpLockComponent_ResetSystem : ResetSystem<HpLockComponent>
		{
			protected override void Reset(HpLockComponent self)
			{
				HpLockComponentSystem.Reset((HpLockComponent)(self));
			}
		}

		[EntitySystem]
		private static void Awake(this HpLockComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_006b;
			IL_006b:
			num = 1;
			goto IL_0008;
			IL_0008:
			int num2 = default;
			HpLockComponent hpLockComponent = default;
			while (true)
			{
				HpLockComponent hpLockComponent2;
				int num3;
				switch (num)
				{
				case 1:
					hpLockComponent2 = self;
					num3 = ExprUtility.Multiply((-1691519837), (0));
					if (TraceRt.On)
					{
						num2 = num3;
						hpLockComponent = hpLockComponent2;
						num = 0;
						continue;
					}
					goto IL_0086;
				case 0:
					hpLockComponent2 = hpLockComponent;
					num3 = TraceRt.WI((num2), (505691008));
					goto IL_0086;
				case 3:
					{
						hpLockComponent.NextId = num2;
						return;
					}
					IL_0086:
					num2 = num3;
					hpLockComponent = hpLockComponent2;
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((268249424));
			goto IL_006b;
		}

		[EntitySystem]
		private static void Destroy(this HpLockComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_0040;
			IL_0040:
			num = 0;
			goto IL_0008;
			IL_0008:
			List<HpLockEffect> list = default;
			while (true)
			{
				List<HpLockEffect> list2;
				switch (num)
				{
				case 0:
					list2 = self.Effects;
					if (TraceRt.On)
					{
						list = list2;
						num = 3;
						continue;
					}
					goto IL_008d;
				case 3:
					list2 = list;
					TraceRt.WS((ExprUtility.Multiply((1163976361), (-1251881449))));
					goto IL_008d;
				case 1:
					{
						list.Clear();
						return;
					}
					IL_008d:
					list = list2;
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((177321325));
			goto IL_0040;
		}

		[EntitySystem]
		private static void Reset(this HpLockComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0020;
			IL_0020:
			num = 2;
			goto IL_0008;
			IL_0008:
			List<HpLockEffect> list = default;
			while (true)
			{
				List<HpLockEffect> list2;
				switch (num)
				{
				case 1:
					list2 = list;
					TraceRt.WS((38763968));
					goto IL_0075;
				case 2:
					list2 = self.Effects;
					if (TraceRt.On)
					{
						list = list2;
						num = 1;
						continue;
					}
					goto IL_0075;
				case 3:
					{
						list.Clear();
						return;
					}
					IL_0075:
					list = list2;
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((133922868));
			goto IL_0020;
		}

		private static bool TryGetLockNumericId(Entity owner, out ENumericId numericId)
		{
			int num = 3;
			while (true)
			{
				switch (num)
				{
				case 1:
					numericId = (ENumericId)2;
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 2:
					numericId = (ENumericId)(1);
					return (byte)(1) != 0;
				default:
					num = ((owner is Unit) ? 1 : 4);
					break;
				case 4:
					num = ((owner is TeamEntity) ? 2 : 0);
					break;
				case 0:
					numericId = (ENumericId)(0);
					return (byte)(0) != 0;
				}
			}
		}

		public unsafe static int AddLock(Entity owner, bool isPercent, FP value, object source = null, Unit sourceUnit = null)
		{
			int num;
			if (TraceRt.On)
			{
				num = 12;
				goto IL_000c;
			}
			goto IL_0145;
			IL_0145:
			num = 14;
			goto IL_000c;
			IL_000c:
			HpLockEffect hpLockEffect8 = default;
			HpLockEffect hpLockEffect7 = default;
			FP fP2 = default;
			FP fP3 = default;
			HpLockEffect hpLockEffect24 = default;
			HpLockEffect hpLockEffect26 = default;
			HpLockEffect hpLockEffect21 = default;
			HpLockEffect hpLockEffect22 = default;
			EntityRef<Unit> entityRef = default;
			List<HpLockEffect> list = default;
			HpLockEffect hpLockEffect = default;
			HpLockEffect hpLockEffect2 = default;
			HpLockComponent hpLockComponent = default;
			HpLockEffect hpLockEffect13 = default;
			HpLockEffect hpLockEffect12 = default;
			HpLockComponent hpLockComponent3 = default;
			int num5 = default;
			int num3 = default;
			int num6 = default;
			HpLockEffect hpLockEffect16 = default;
			HpLockEffect hpLockEffect15 = default;
			HpLockEffect hpLockEffect4 = default;
			HpLockEffect hpLockEffect5 = default;
			int num2 = default;
			ENumericId eNumericId = default;
			HpLockEffect hpLockEffect19 = default;
			HpLockEffect hpLockEffect18 = default;
			object obj2 = default;
			while (true)
			{
				HpLockEffect hpLockEffect27;
				HpLockEffect hpLockEffect25;
				FP fP4;
				HpLockEffect hpLockEffect28;
				HpLockEffect hpLockEffect29;
				EntityRef<Unit> entityRef2;
				List<HpLockEffect> list2;
				HpLockEffect hpLockEffect9;
				HpLockEffect hpLockEffect3;
				HpLockEffect hpLockEffect6;
				FP fP;
				HpLockEffect hpLockEffect30;
				HpLockEffect hpLockEffect31;
				int num8;
				HpLockEffect hpLockEffect10;
				HpLockEffect hpLockEffect11;
				HpLockComponent hpLockComponent2;
				int num4;
				HpLockEffect hpLockEffect20;
				HpLockEffect hpLockEffect23;
				int num7;
				HpLockEffect hpLockEffect14;
				HpLockEffect hpLockEffect17;
				object obj;
				switch (num)
				{
				case 10:
					hpLockEffect27 = hpLockEffect8;
					hpLockEffect7.Value = fP2;
					hpLockEffect25 = hpLockEffect27;
					fP4 = (((TbConstant)(((Tables)(CfgManager.tables)).TbConstant)).UnbeatableAPClose);
					if (TraceRt.On)
					{
						fP3 = fP4;
						hpLockEffect24 = hpLockEffect25;
						hpLockEffect26 = hpLockEffect27;
						num = 1;
						continue;
					}
					goto IL_0442;
				case 11:
					return 0;
				case 8:
					hpLockEffect28 = hpLockEffect21;
					hpLockEffect29 = hpLockEffect22;
					entityRef2 = entityRef;
					TraceRt.WS((435148836));
					goto IL_03d6;
				case 3:
					if (!((Entity)(owner)).IsDisposed)
					{
						num = 20;
						continue;
					}
					goto IL_024a;
				case 4:
					list2 = list;
					hpLockEffect9 = hpLockEffect;
					TraceRt.WS((79246521));
					goto IL_0464;
				case 17:
					hpLockEffect3 = hpLockEffect8;
					hpLockEffect6 = hpLockEffect7;
					fP = __TraceHelpers.W_FP((fP2), (358177966));
					goto IL_041e;
				case 1:
					hpLockEffect27 = hpLockEffect26;
					hpLockEffect25 = hpLockEffect24;
					fP4 = __TraceHelpers.W_FP((fP3), (174757034));
					goto IL_0442;
				case 6:
				{
					HpLockEffect hpLockEffect32 = hpLockEffect26;
					hpLockEffect24.RemainAp = fP3;
					hpLockEffect2 = hpLockEffect32;
					list2 = hpLockComponent.Effects;
					hpLockEffect9 = hpLockEffect2;
					if (TraceRt.On)
					{
						hpLockEffect = hpLockEffect9;
						list = list2;
						num = 4;
						continue;
					}
					goto IL_0464;
				}
				case 7:
					hpLockEffect30 = hpLockEffect13;
					hpLockEffect31 = hpLockEffect12;
					hpLockComponent3.NextId = num5;
					num8 = num3;
					if (TraceRt.On)
					{
						num6 = num8;
						hpLockEffect16 = hpLockEffect31;
						hpLockEffect15 = hpLockEffect30;
						num = 9;
						continue;
					}
					goto IL_038e;
				case 9:
					hpLockEffect30 = hpLockEffect15;
					hpLockEffect31 = hpLockEffect16;
					num8 = TraceRt.WI((num6), (250999362));
					goto IL_038e;
				case 2:
					hpLockEffect10 = hpLockEffect13;
					hpLockEffect11 = hpLockEffect12;
					hpLockComponent2 = hpLockComponent3;
					num4 = TraceRt.WI((num5), (175252811));
					goto IL_0368;
				case 18:
					hpLockEffect20 = hpLockEffect4;
					hpLockEffect23 = hpLockEffect5;
					num7 = TraceRt.WI((num2), (73564466));
					goto IL_03fa;
				case 14:
					if (owner != null)
					{
						num = 3;
						continue;
					}
					goto IL_024a;
				case 20:
					if (!HpLockComponentSystem.TryGetLockNumericId((Entity)(owner), out *(ENumericId*)((UIntPtr)(&eNumericId))))
					{
						goto IL_024a;
					}
					num = 16;
					continue;
				case 15:
					hpLockEffect28 = hpLockEffect19;
					hpLockEffect18.Source = obj2;
					hpLockEffect29 = hpLockEffect28;
					entityRef2 = (EntityRef<Unit>)(Unit)(sourceUnit);
					if (TraceRt.On)
					{
						entityRef = entityRef2;
						hpLockEffect22 = hpLockEffect29;
						hpLockEffect21 = hpLockEffect28;
						num = 8;
						continue;
					}
					goto IL_03d6;
				case 5:
					hpLockEffect14 = hpLockEffect19;
					hpLockEffect17 = hpLockEffect18;
					obj = obj2;
					TraceRt.WO((obj), (ExprUtility.Multiply((-716356571), (463103306))));
					goto IL_03b2;
				case 13:
					hpLockEffect20 = hpLockEffect21;
					hpLockEffect22.SourceUnit = entityRef;
					hpLockEffect23 = hpLockEffect20;
					num7 = (isPercent ? 1 : 0);
					if (TraceRt.On)
					{
						num2 = num7;
						hpLockEffect5 = hpLockEffect23;
						hpLockEffect4 = hpLockEffect20;
						num = 18;
						continue;
					}
					goto IL_03fa;
				case 0:
					hpLockEffect14 = hpLockEffect15;
					hpLockEffect16.Id = num6;
					hpLockEffect17 = hpLockEffect14;
					obj = source;
					if (TraceRt.On)
					{
						obj2 = obj;
						hpLockEffect18 = hpLockEffect17;
						hpLockEffect19 = hpLockEffect14;
						num = 5;
						continue;
					}
					goto IL_03b2;
				case 16:
					hpLockComponent = ((Entity)(owner)).GetOrAddComponent<HpLockComponent>();
					hpLockEffect10 = new HpLockEffect();
					hpLockEffect11 = hpLockEffect10;
					hpLockComponent2 = hpLockComponent;
					num3 = hpLockComponent2.NextId + (1);
					num4 = num3;
					if (TraceRt.On)
					{
						num5 = num4;
						hpLockComponent3 = hpLockComponent2;
						hpLockEffect12 = hpLockEffect11;
						hpLockEffect13 = hpLockEffect10;
						num = 2;
						continue;
					}
					goto IL_0368;
				case 19:
					hpLockEffect3 = hpLockEffect4;
					hpLockEffect5.IsPercent = (byte)num2 != 0;
					hpLockEffect6 = hpLockEffect3;
					fP = value;
					if (TraceRt.On)
					{
						fP2 = fP;
						hpLockEffect7 = hpLockEffect6;
						hpLockEffect8 = hpLockEffect3;
						num = 17;
						continue;
					}
					goto IL_041e;
				case 21:
					{
						list.Add(hpLockEffect);
						return hpLockEffect2.Id;
					}
					IL_0464:
					hpLockEffect = hpLockEffect9;
					list = list2;
					num = 21;
					continue;
					IL_0442:
					fP3 = fP4;
					hpLockEffect24 = hpLockEffect25;
					hpLockEffect26 = hpLockEffect27;
					num = 6;
					continue;
					IL_03b2:
					obj2 = obj;
					hpLockEffect18 = hpLockEffect17;
					hpLockEffect19 = hpLockEffect14;
					num = 15;
					continue;
					IL_024a:
					num = 11;
					continue;
					IL_03d6:
					entityRef = entityRef2;
					hpLockEffect22 = hpLockEffect29;
					hpLockEffect21 = hpLockEffect28;
					num = 13;
					continue;
					IL_03fa:
					num2 = num7;
					hpLockEffect5 = hpLockEffect23;
					hpLockEffect4 = hpLockEffect20;
					num = 19;
					continue;
					IL_0368:
					num5 = num4;
					hpLockComponent3 = hpLockComponent2;
					hpLockEffect12 = hpLockEffect11;
					hpLockEffect13 = hpLockEffect10;
					num = 7;
					continue;
					IL_038e:
					num6 = num8;
					hpLockEffect16 = hpLockEffect31;
					hpLockEffect15 = hpLockEffect30;
					num = 0;
					continue;
					IL_041e:
					fP2 = fP;
					hpLockEffect7 = hpLockEffect6;
					hpLockEffect8 = hpLockEffect3;
					num = 10;
					continue;
				}
				break;
			}
			int num9 = 301680429;
			bool flag = isPercent;
			long serializedValue = value._serializedValue;
			TraceRt.E2((num9), (flag ? 1 : 0), ((int)(serializedValue ^ (serializedValue >> 32))));
			goto IL_0145;
		}

		public static bool RemoveLock(Entity target, int lockId)
		{
			int num;
			if (TraceRt.On)
			{
				num = 7;
				goto IL_000b;
			}
			goto IL_01c4;
			IL_01c4:
			num = 2;
			goto IL_000b;
			IL_000b:
			HpLockComponent hpLockComponent = default;
			int num2 = default;
			List<HpLockEffect> list = default;
			int num3 = default;
			while (true)
			{
				List<HpLockEffect> list2;
				int num4;
				switch (num)
				{
				case 2:
					if (target != null)
					{
						num = 14;
						continue;
					}
					goto IL_00ed;
				case 9:
					num = ((hpLockComponent.Effects[num2].Id == lockId) ? 1 : 3);
					continue;
				case 8:
					list.RemoveAt(num3);
					return (byte)(1) != 0;
				case 3:
					num2 -= 1;
					goto IL_00c7;
				case 14:
					if (!((Entity)(target)).IsDisposed)
					{
						num = 11;
						continue;
					}
					goto IL_00ed;
				case 1:
					list2 = hpLockComponent.Effects;
					num4 = num2;
					if (TraceRt.On)
					{
						num3 = num4;
						list = list2;
						num = 12;
						continue;
					}
					goto IL_0234;
				case 12:
					list2 = list;
					num4 = num3;
					TraceRt.WS((278742154));
					goto IL_0234;
				case 10:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 6:
					hpLockComponent = ((Entity)(target)).GetComponent<HpLockComponent>();
					num = ((hpLockComponent == null) ? 10 : 0);
					continue;
				case 11:
					if (lockId > ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 6;
						continue;
					}
					goto IL_00ed;
				case 0:
					num2 = ExprUtility.Subtract((hpLockComponent.Effects.Count), (1));
					goto IL_00c7;
				case 5:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 13:
					num = ((num2 < 0) ? 4 : 9);
					continue;
				case 4:
					{
						return (byte)(0) != 0;
					}
					IL_00ed:
					num = 5;
					continue;
					IL_00c7:
					num = 13;
					continue;
					IL_0234:
					num3 = num4;
					list = list2;
					num = 8;
					continue;
				}
				break;
			}
			TraceRt.E1((289621810), (lockId));
			goto IL_01c4;
		}

		public static void RemoveLockBySource(Entity target, object source)
		{
			int num;
			if (TraceRt.On)
			{
				num = 7;
				goto IL_000b;
			}
			goto IL_0163;
			IL_0163:
			num = 6;
			goto IL_000b;
			IL_000b:
			List<HpLockEffect> list = default;
			int num3 = default;
			int num2 = default;
			HpLockComponent hpLockComponent = default;
			while (true)
			{
				List<HpLockEffect> list2;
				int num4;
				switch (num)
				{
				case 4:
					list.RemoveAt(num3);
					goto IL_012e;
				case 8:
					if (num2 < ExprUtility.Multiply((-1691519837), (0)))
					{
						return;
					}
					num = 10;
					continue;
				case 0:
					num2 = hpLockComponent.Effects.Count - (1);
					goto IL_0158;
				case 6:
					if (target != null)
					{
						num = 2;
						continue;
					}
					return;
				case 3:
					hpLockComponent = ((Entity)(target)).GetComponent<HpLockComponent>();
					if (hpLockComponent == null)
					{
						return;
					}
					num = 0;
					continue;
				case 2:
					if (((Entity)(target)).IsDisposed || source == null)
					{
						return;
					}
					num = 3;
					continue;
				case 5:
					num2 = ExprUtility.Subtract((num2), (1));
					goto IL_0158;
				case 1:
					list2 = list;
					num4 = num3;
					TraceRt.WS((86045491));
					goto IL_01b1;
				case 9:
					list2 = hpLockComponent.Effects;
					num4 = num2;
					if (TraceRt.On)
					{
						num3 = num4;
						list = list2;
						num = 1;
						continue;
					}
					goto IL_01b1;
				case 10:
					{
						if (hpLockComponent.Effects[num2].Source == source)
						{
							num = 9;
							continue;
						}
						goto IL_012e;
					}
					IL_01b1:
					num3 = num4;
					list = list2;
					num = 4;
					continue;
					IL_0158:
					num = 8;
					continue;
					IL_012e:
					num = 5;
					continue;
				}
				break;
			}
			TraceRt.E0((53081567));
			goto IL_0163;
		}

		public static void RemoveAllLock(Entity target)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_00a7;
			IL_00a7:
			num = 6;
			goto IL_0008;
			IL_0008:
			HpLockComponent hpLockComponent = default;
			List<HpLockEffect> list2 = default;
			while (true)
			{
				List<HpLockEffect> list;
				switch (num)
				{
				case 3:
				{
					HpLockComponent hpLockComponent2 = ((Entity)(target)).GetComponent<HpLockComponent>();
					if (hpLockComponent2 == null)
					{
						hpLockComponent = hpLockComponent2;
						num = 4;
					}
					else
					{
						hpLockComponent = hpLockComponent2;
						num = 1;
					}
					continue;
				}
				case 6:
					if (target != null)
					{
						num = 3;
						continue;
					}
					return;
				case 5:
					list2.Clear();
					return;
				case 4:
					return;
				case 1:
					list = hpLockComponent.Effects;
					if (TraceRt.On)
					{
						list2 = list;
						num = 0;
						continue;
					}
					goto IL_00d6;
				case 0:
					{
						list = list2;
						TraceRt.WS((59093158));
						goto IL_00d6;
					}
					IL_00d6:
					list2 = list;
					num = 5;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Add((914080665), (-646845875))));
			goto IL_00a7;
		}

		private static bool IsEffectActive(HpLockEffect effect)
		{
			return (((Unit)((Unit)(effect.SourceUnit))).IsEffectSuppressed() ? 1 : 0) == 0;
		}

		public static bool IsLocked(Entity target)
		{
			int num;
			if (target != null)
			{
				num = 7;
				goto IL_000b;
			}
			goto IL_003e;
			IL_003e:
			num = 5;
			goto IL_000b;
			IL_000b:
			int num2 = default;
			HpLockComponent hpLockComponent = default;
			while (true)
			{
				switch (num)
				{
				case 9:
					num = ((num2 < hpLockComponent.Effects.Count) ? 3 : 8);
					continue;
				case 3:
					num = (HpLockComponentSystem.IsEffectActive((HpLockEffect)(hpLockComponent.Effects[num2])) ? 4 : 1);
					continue;
				case 5:
					return (byte)(0) != 0;
				case 6:
					hpLockComponent = ((Entity)(target)).GetComponent<HpLockComponent>();
					num = ((hpLockComponent != null) ? 2 : 0);
					continue;
				case 0:
					return (byte)(0) != 0;
				case 1:
					num2 += 1;
					goto IL_011a;
				case 4:
					return (byte)(1) != 0;
				case 2:
					num2 = 0;
					goto IL_011a;
				case 8:
					{
						return (byte)(0) != 0;
					}
					IL_011a:
					num = 9;
					continue;
				}
				if (!((Entity)(target)).IsDisposed)
				{
					num = 6;
					continue;
				}
				break;
			}
			goto IL_003e;
		}

		public static FP ClampGuardDamage(Unit target, FP guardDamage)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0059;
			IL_0059:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				return HpLockComponentSystem.ClampDamage((Entity)(target), (guardDamage));
			}
			int num2 = 463913867;
			long serializedValue = guardDamage._serializedValue;
			TraceRt.E1((num2), ((int)ExprUtility.Xor((serializedValue), (ExprUtility.ShiftRight((serializedValue), (32))))));
			goto IL_0059;
		}

		public static FP ClampTeamHpDamage(TeamEntity target, FP hpDamage)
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
				return HpLockComponentSystem.ClampDamage((Entity)(target), (hpDamage));
			}
			int num2 = 242080935;
			long serializedValue = hpDamage._serializedValue;
			TraceRt.E1((num2), ((int)ExprUtility.Xor((serializedValue), (ExprUtility.ShiftRight((serializedValue), (32))))));
			goto IL_0029;
		}

		private static FP ClampDamage(Entity target, FP damage)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_000b;
			}
			goto IL_002b;
			IL_002b:
			num = 5;
			goto IL_000b;
			IL_000b:
			FP fP = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					fP = HpLockComponentSystem.GetCap((Entity)(target));
					if ((damage) > (fP))
					{
						num = 2;
						continue;
					}
					goto IL_00f0;
				case 5:
					if (!(damage) <= (FP.Zero))
					{
						num = 0;
						continue;
					}
					goto IL_00ee;
				case 2:
					HpLockComponentSystem.MarkApStarted((Entity)(target));
					goto IL_00f0;
				case 4:
					if (!(damage) < (fP))
					{
						return fP;
					}
					return damage;
				case 0:
					{
						if (HpLockComponentSystem.IsLocked((Entity)(target)))
						{
							num = 3;
							continue;
						}
						goto IL_00ee;
					}
					IL_00f0:
					num = 4;
					continue;
					IL_00ee:
					return damage;
				}
				break;
			}
			int num2 = 350345005;
			long serializedValue = damage._serializedValue;
			TraceRt.E1((num2), ((int)ExprUtility.Xor((serializedValue), (serializedValue >> 32))));
			goto IL_002b;
		}

		public unsafe static FP GetCap(Entity target)
		{
			int num;
			if (TraceRt.On)
			{
				num = 7;
				goto IL_000c;
			}
			goto IL_00d1;
			IL_00d1:
			num = 3;
			goto IL_000c;
			IL_000c:
			FP fP = default;
			ENumericId eNumericId = default;
			NumericComponent numericComponent = default;
			FP fP4 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					if ((fP) <= (FP.Zero))
					{
						return FP.Zero;
					}
					num = 1;
					continue;
				case 2:
					if (!HpLockComponentSystem.TryGetLockNumericId((Entity)(target), out *(ENumericId*)((UIntPtr)(&eNumericId))))
					{
						goto IL_00cb;
					}
					num = 6;
					continue;
				case 3:
					if (target != null)
					{
						num = 0;
						continue;
					}
					goto IL_00cb;
				case 5:
					fP = ((NumericComponent)(numericComponent)).GetFinalValue((ENumericId)((int)eNumericId));
					if (!HpLockComponentSystem.IsLocked((Entity)(target)))
					{
						return fP;
					}
					num = 4;
					continue;
				case 0:
					if (!((Entity)(target)).IsDisposed)
					{
						num = 2;
						continue;
					}
					goto IL_00cb;
				case 1:
				{
					FP fP2 = ((NumericComponent)(numericComponent)).GetPart((ENumericId)((int)eNumericId), (ENumericPart)(7));
					FP fP3 = HpLockComponentSystem.GetReserve((Entity)(target), (fP2), (fP), out *(FP*)((UIntPtr)(&fP4)));
					FP fP5 = (fP) - (fP3);
					if (!(fP5) < (FP.Zero))
					{
						return fP5;
					}
					return FP.Zero;
				}
				case 6:
					{
						numericComponent = ((Entity)(target)).GetComponent<NumericComponent>();
						if (numericComponent != null)
						{
							num = 5;
							continue;
						}
						return FP.Zero;
					}
					IL_00cb:
					return FP.Zero;
				}
				break;
			}
			TraceRt.E0((527469770));
			goto IL_00d1;
		}

		private static FP GetReserve(Entity target, FP max, FP cur, out FP maxThreshold)
		{
			int num = 5;
			int num2 = default;
			FP fP = default;
			HpLockComponent hpLockComponent = default;
			HpLockEffect hpLockEffect = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					num2 += 1;
					goto IL_010a;
				case 3:
					maxThreshold = fP;
					if ((fP) > (cur))
					{
						fP = cur;
					}
					break;
				case 0:
					num = ((num2 < hpLockComponent.Effects.Count) ? 2 : 3);
					continue;
				case 1:
				{
					FP fP2 = HpLockComponentSystem.ResolveThreshold((HpLockEffect)(hpLockEffect), (max));
					if ((fP2) > (fP))
					{
						fP = fP2;
					}
					goto IL_0069;
				}
				case 2:
					hpLockEffect = hpLockComponent.Effects[num2];
					if (HpLockComponentSystem.IsEffectActive((HpLockEffect)(hpLockEffect)))
					{
						num = 1;
						continue;
					}
					goto IL_0069;
				default:
					{
						hpLockComponent = ((Entity)(target)).GetComponent<HpLockComponent>();
						fP = FP.Zero;
						num2 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_010a;
					}
					IL_0069:
					num = 4;
					continue;
					IL_010a:
					num = 0;
					continue;
				}
				break;
			}
			return fP;
		}

		private static FP ResolveThreshold(HpLockEffect effect, FP max)
		{
			int num = 2;
			FP fP3 = default;
			while (true)
			{
				FP fP;
				switch (num)
				{
				case 0:
					fP = (max) * (effect.Value);
					goto IL_0073;
				default:
					num = ((!effect.IsPercent) ? 3 : 0);
					break;
				case 1:
				{
					FP fP2 = fP3;
					if (!(fP2) < (FP.Zero))
					{
						return fP2;
					}
					return FP.Zero;
				}
				case 3:
					{
						fP = effect.Value;
						goto IL_0073;
					}
					IL_0073:
					fP3 = fP;
					num = 1;
					break;
				}
			}
		}

		private unsafe static void MarkApStarted(Entity target)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_000c;
			}
			goto IL_008a;
			IL_008a:
			num = 10;
			goto IL_000c;
			IL_000c:
			ENumericId eNumericId = default;
			FP fP3 = default;
			NumericComponent numericComponent = default;
			HpLockEffect hpLockEffect = default;
			int num4 = default;
			HpLockEffect hpLockEffect2 = default;
			int num2 = default;
			HpLockComponent hpLockComponent = default;
			FP fP = default;
			FP fP2 = default;
			while (true)
			{
				HpLockEffect hpLockEffect3;
				int num3;
				switch (num)
				{
				case 10:
					if (!HpLockComponentSystem.TryGetLockNumericId((Entity)(target), out *(ENumericId*)((UIntPtr)(&eNumericId))))
					{
						return;
					}
					num = 12;
					continue;
				case 7:
					fP3 = ((NumericComponent)(numericComponent)).GetFinalValue((ENumericId)((int)eNumericId));
					if ((fP3) <= (FP.Zero))
					{
						return;
					}
					num = 11;
					continue;
				case 5:
					if (HpLockComponentSystem.IsEffectActive((HpLockEffect)(hpLockEffect)))
					{
						num = 0;
						continue;
					}
					goto IL_0144;
				case 8:
					num4 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0150;
				case 1:
					num4 += 1;
					goto IL_0150;
				case 14:
					hpLockEffect2.ApStarted = (byte)num2 != 0;
					goto IL_0144;
				case 12:
					hpLockComponent = ((Entity)(target)).GetComponent<HpLockComponent>();
					numericComponent = ((Entity)(target)).GetComponent<NumericComponent>();
					if (hpLockComponent != null && numericComponent != null)
					{
						num = 7;
						continue;
					}
					return;
				case 2:
					hpLockEffect3 = hpLockEffect2;
					num3 = TraceRt.WI((num2), (362637322));
					goto IL_02ac;
				case 6:
					if (!(hpLockEffect.RemainAp) <= (FP.Zero))
					{
						num = 5;
						continue;
					}
					goto IL_0144;
				case 11:
					fP = ((NumericComponent)(numericComponent)).GetPart((ENumericId)((int)eNumericId), (ENumericPart)(7));
					HpLockComponentSystem.GetReserve((Entity)(target), (fP), (fP3), out *(FP*)((UIntPtr)(&fP2)));
					if ((fP2) <= (FP.Zero))
					{
						return;
					}
					num = 8;
					continue;
				case 9:
					if (num4 >= hpLockComponent.Effects.Count)
					{
						return;
					}
					num = 4;
					continue;
				case 4:
					hpLockEffect = hpLockComponent.Effects[num4];
					if (!hpLockEffect.ApStarted)
					{
						num = 6;
						continue;
					}
					goto IL_0144;
				case 13:
					hpLockEffect3 = hpLockEffect;
					num3 = 1;
					if (TraceRt.On)
					{
						num2 = num3;
						hpLockEffect2 = hpLockEffect3;
						num = 2;
						continue;
					}
					goto IL_02ac;
				case 0:
					{
						if (!(HpLockComponentSystem.ResolveThreshold((HpLockEffect)(hpLockEffect), (fP))) < (fP2))
						{
							num = 13;
							continue;
						}
						goto IL_0144;
					}
					IL_0150:
					num = 9;
					continue;
					IL_02ac:
					num2 = num3;
					hpLockEffect2 = hpLockEffect3;
					num = 14;
					continue;
					IL_0144:
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((47022205));
			goto IL_008a;
		}

		public static void OnActionPointUsed(Entity target, FP amount)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_0031;
			IL_0031:
			num = 3;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 0:
					if (!((Entity)(target)).IsDisposed)
					{
						num = 1;
						continue;
					}
					return;
				case 3:
					if ((amount) <= (FP.Zero) || target == null)
					{
						return;
					}
					num = 0;
					continue;
				case 1:
					HpLockComponentSystem.TickAp((Entity)(target), (amount));
					return;
				}
				break;
			}
			int num2 = ExprUtility.Xor((1223896100), (1145030511));
			long serializedValue = amount._serializedValue;
			TraceRt.E1((num2), ((int)(serializedValue ^ (serializedValue >> 32))));
			goto IL_0031;
		}

		private static void TickAp(Entity target, FP amount)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_00d3;
			IL_00d3:
			num = 11;
			goto IL_0008;
			IL_0008:
			List<HpLockEffect> list = default;
			int num3 = default;
			HpLockEffect hpLockEffect3 = default;
			FP fP2 = default;
			HpLockEffect hpLockEffect2 = default;
			int num2 = default;
			HpLockComponent hpLockComponent = default;
			while (true)
			{
				List<HpLockEffect> list2;
				int num4;
				HpLockEffect hpLockEffect;
				FP fP;
				switch (num)
				{
				case 0:
					list.RemoveAt(num3);
					goto IL_01ad;
				case 10:
					hpLockEffect3.RemainAp = fP2;
					if ((hpLockEffect2.RemainAp) <= (FP.Zero))
					{
						num = 3;
						continue;
					}
					goto IL_01ad;
				case 2:
					num2 -= 1;
					goto IL_01b8;
				case 11:
					hpLockComponent = ((Entity)(target)).GetComponent<HpLockComponent>();
					if (hpLockComponent != null)
					{
						num = 13;
						continue;
					}
					return;
				case 3:
					list2 = hpLockComponent.Effects;
					num4 = num2;
					if (TraceRt.On)
					{
						num3 = num4;
						list = list2;
						num = 12;
						continue;
					}
					goto IL_0267;
				case 8:
					hpLockEffect = hpLockEffect3;
					fP = __TraceHelpers.W_FP((fP2), (1361122075 ^ 0x4026AA83));
					goto IL_0249;
				case 12:
					list2 = list;
					num4 = num3;
					TraceRt.WS((79092211));
					goto IL_0267;
				case 5:
					if (!(hpLockEffect2.RemainAp) <= (FP.Zero))
					{
						num = 7;
						continue;
					}
					goto IL_01ad;
				case 4:
					hpLockEffect2 = hpLockComponent.Effects[num2];
					if (hpLockEffect2.ApStarted)
					{
						num = 5;
						continue;
					}
					goto IL_01ad;
				case 13:
					if (hpLockComponent.Effects.Count > 0)
					{
						num = 9;
						continue;
					}
					return;
				case 9:
					num2 = hpLockComponent.Effects.Count - (1);
					goto IL_01b8;
				case 6:
					if (num2 >= 0)
					{
						num = 4;
						continue;
					}
					return;
				case 7:
					{
						hpLockEffect = hpLockEffect2;
						fP = (hpLockEffect.RemainAp) - (amount);
						if (TraceRt.On)
						{
							fP2 = fP;
							hpLockEffect3 = hpLockEffect;
							num = 8;
							continue;
						}
						goto IL_0249;
					}
					IL_01b8:
					num = 6;
					continue;
					IL_0249:
					fP2 = fP;
					hpLockEffect3 = hpLockEffect;
					num = 10;
					continue;
					IL_01ad:
					num = 2;
					continue;
					IL_0267:
					num3 = num4;
					list = list2;
					num = 0;
					continue;
				}
				break;
			}
			int num5 = 109852483;
			long serializedValue = amount._serializedValue;
			TraceRt.E1((num5), ((int)ExprUtility.Xor((serializedValue), (serializedValue >> 32))));
			goto IL_00d3;
		}
	}
}
