namespace VGame.Battle.Function
{
	[FriendOf(typeof(DamageShareComponent))]
	public static class DamageShareComponentSystem
	{
		[EntitySystem]
		public class VGame_Battle_Model_DamageShareComponent_AwakeSystem : AwakeSystem<DamageShareComponent>
		{
			protected override void Awake(DamageShareComponent self)
			{
				DamageShareComponentSystem.Awake((DamageShareComponent)(self));
			}
		}

		[EntitySystem]
		public class VGame_Battle_Model_DamageShareComponent_DestroySystem : DestroySystem<DamageShareComponent>
		{
			protected override void Destroy(DamageShareComponent self)
			{
				DamageShareComponentSystem.Destroy((DamageShareComponent)(self));
			}
		}

		[EntitySystem]
		public class VGame_Battle_Model_DamageShareComponent_ResetSystem : ResetSystem<DamageShareComponent>
		{
			protected override void Reset(DamageShareComponent self)
			{
				DamageShareComponentSystem.Reset((DamageShareComponent)(self));
			}
		}

		[EntitySystem]
		private static void Awake(this DamageShareComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_0008;
			}
			goto IL_0030;
			IL_0030:
			num = 2;
			goto IL_0008;
			IL_0008:
			int num4 = default;
			DamageShareComponent damageShareComponent3 = default;
			DamageShareComponent damageShareComponent = default;
			int num2 = default;
			while (true)
			{
				DamageShareComponent damageShareComponent2;
				int num3;
				DamageShareComponent damageShareComponent4;
				int num5;
				switch (num)
				{
				case 2:
					damageShareComponent2 = self;
					num3 = 0;
					if (TraceRt.On)
					{
						num4 = num3;
						damageShareComponent3 = damageShareComponent2;
						num = 5;
						continue;
					}
					goto IL_00c1;
				case 0:
					damageShareComponent4 = damageShareComponent;
					num5 = TraceRt.WI((num2), (502771832));
					goto IL_00dc;
				case 4:
					damageShareComponent3.NextId = num4;
					damageShareComponent4 = self;
					num5 = ExprUtility.Multiply((-1691519837), (0));
					if (TraceRt.On)
					{
						num2 = num5;
						damageShareComponent = damageShareComponent4;
						num = 0;
						continue;
					}
					goto IL_00dc;
				case 5:
					damageShareComponent2 = damageShareComponent3;
					num3 = TraceRt.WI((num4), (367230000));
					goto IL_00c1;
				case 1:
					{
						damageShareComponent.SettlingDepth = num2;
						return;
					}
					IL_00c1:
					num4 = num3;
					damageShareComponent3 = damageShareComponent2;
					num = 4;
					continue;
					IL_00dc:
					num2 = num5;
					damageShareComponent = damageShareComponent4;
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((351485300));
			goto IL_0030;
		}

		[EntitySystem]
		private static void Destroy(this DamageShareComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_000b;
			}
			goto IL_0099;
			IL_0099:
			num = 0;
			goto IL_000b;
			IL_000b:
			List<DamageShareEffect> list2 = default;
			int num2 = default;
			DamageShareComponent damageShareComponent = default;
			while (true)
			{
				List<DamageShareEffect> list;
				DamageShareComponent damageShareComponent2;
				int num3;
				switch (num)
				{
				case 2:
					list = list2;
					TraceRt.WS((387375399));
					goto IL_00c0;
				case 3:
					list2.Clear();
					damageShareComponent2 = self;
					num3 = 0;
					if (TraceRt.On)
					{
						num2 = num3;
						damageShareComponent = damageShareComponent2;
						num = 4;
						continue;
					}
					goto IL_00d9;
				case 4:
					damageShareComponent2 = damageShareComponent;
					num3 = TraceRt.WI((num2), (292981647));
					goto IL_00d9;
				case 0:
					list = self.Effects;
					if (TraceRt.On)
					{
						list2 = list;
						num = 2;
						continue;
					}
					goto IL_00c0;
				case 5:
					{
						damageShareComponent.SettlingDepth = num2;
						return;
					}
					IL_00c0:
					list2 = list;
					num = 3;
					continue;
					IL_00d9:
					num2 = num3;
					damageShareComponent = damageShareComponent2;
					num = 5;
					continue;
				}
				break;
			}
			TraceRt.E0((1579087));
			goto IL_0099;
		}

		[EntitySystem]
		private static void Reset(this DamageShareComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 7;
				goto IL_000b;
			}
			goto IL_0033;
			IL_0033:
			num = 2;
			goto IL_000b;
			IL_000b:
			DamageShareComponent damageShareComponent2 = default;
			int num3 = default;
			List<DamageShareEffect> list2 = default;
			DamageShareComponent damageShareComponent = default;
			int num2 = default;
			while (true)
			{
				DamageShareComponent damageShareComponent4;
				int num5;
				List<DamageShareEffect> list;
				DamageShareComponent damageShareComponent3;
				int num4;
				switch (num)
				{
				case 4:
					damageShareComponent4 = damageShareComponent2;
					num5 = TraceRt.WI((num3), (137007089));
					goto IL_0136;
				case 5:
					list2.Clear();
					damageShareComponent4 = self;
					num5 = ExprUtility.Multiply((-1691519837), (0));
					if (TraceRt.On)
					{
						num3 = num5;
						damageShareComponent2 = damageShareComponent4;
						num = 4;
						continue;
					}
					goto IL_0136;
				case 2:
					list = self.Effects;
					if (TraceRt.On)
					{
						list2 = list;
						num = 0;
						continue;
					}
					goto IL_011d;
				case 0:
					list = list2;
					TraceRt.WS((76168615));
					goto IL_011d;
				case 1:
					damageShareComponent3 = damageShareComponent;
					num4 = TraceRt.WI((num2), (210023981));
					goto IL_0152;
				case 6:
					damageShareComponent2.NextId = num3;
					damageShareComponent3 = self;
					num4 = 0;
					if (TraceRt.On)
					{
						num2 = num4;
						damageShareComponent = damageShareComponent3;
						num = 1;
						continue;
					}
					goto IL_0152;
				case 3:
					{
						damageShareComponent.SettlingDepth = num2;
						return;
					}
					IL_0136:
					num3 = num5;
					damageShareComponent2 = damageShareComponent4;
					num = 6;
					continue;
					IL_0152:
					num2 = num4;
					damageShareComponent = damageShareComponent3;
					num = 3;
					continue;
					IL_011d:
					list2 = list;
					num = 5;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Add((-2023657349), (-1955698307))));
			goto IL_0033;
		}

		public static int AddShare(Unit owner, EDamageShareMode mode, int priority, FP selfWeight, FP slot2Weight, FP slot3Weight, object source = null, FP? selfMulti = null)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_000c;
			}
			goto IL_027c;
			IL_027c:
			num = 12;
			goto IL_000c;
			IL_000c:
			DamageShareEffect damageShareEffect34 = default;
			DamageShareEffect damageShareEffect36 = default;
			int num9 = default;
			object obj2 = default;
			DamageShareEffect damageShareEffect6 = default;
			DamageShareEffect damageShareEffect4 = default;
			DamageShareEffect damageShareEffect26 = default;
			DamageShareEffect damageShareEffect28 = default;
			DamageShareComponent damageShareComponent2 = default;
			int num7 = default;
			int num10 = default;
			DamageShareEffect damageShareEffect8 = default;
			DamageShareEffect damageShareEffect10 = default;
			int num3 = default;
			int num5 = default;
			DamageShareEffect damageShareEffect13 = default;
			DamageShareEffect damageShareEffect14 = default;
			DamageShareEffect damageShareEffect40 = default;
			DamageShareEffect damageShareEffect39 = default;
			FP fP9 = default;
			FP? fP11 = default;
			DamageShareEffect damageShareEffect44 = default;
			DamageShareEffect damageShareEffect42 = default;
			DamageShareEffect damageShareEffect24 = default;
			DamageShareEffect damageShareEffect23 = default;
			FP fP5 = default;
			List<DamageShareEffect> list = default;
			DamageShareEffect damageShareEffect = default;
			DamageShareComponent damageShareComponent3 = default;
			DamageShareEffect damageShareEffect20 = default;
			DamageShareEffect damageShareEffect19 = default;
			FP fP3 = default;
			DamageShareEffect damageShareEffect2 = default;
			DamageShareEffect damageShareEffect32 = default;
			DamageShareEffect damageShareEffect31 = default;
			FP fP7 = default;
			DamageShareEffect damageShareEffect16 = default;
			DamageShareEffect damageShareEffect18 = default;
			FP fP2 = default;
			while (true)
			{
				DamageShareEffect damageShareEffect3;
				DamageShareEffect damageShareEffect5;
				object obj;
				DamageShareEffect damageShareEffect33;
				DamageShareEffect damageShareEffect35;
				int num8;
				DamageShareEffect damageShareEffect11;
				DamageShareEffect damageShareEffect12;
				int num4;
				DamageShareEffect damageShareEffect7;
				DamageShareEffect damageShareEffect9;
				int num2;
				DamageShareEffect damageShareEffect37;
				DamageShareEffect damageShareEffect38;
				FP fP8;
				DamageShareEffect damageShareEffect21;
				DamageShareEffect damageShareEffect22;
				FP fP4;
				List<DamageShareEffect> list2;
				DamageShareEffect damageShareEffect46;
				DamageShareEffect damageShareEffect41;
				DamageShareEffect damageShareEffect43;
				FP fP10;
				DamageShareEffect damageShareEffect25;
				DamageShareEffect damageShareEffect27;
				DamageShareComponent damageShareComponent;
				int num6;
				DamageShareEffect damageShareEffect15;
				DamageShareEffect damageShareEffect17;
				FP fP;
				DamageShareEffect damageShareEffect29;
				DamageShareEffect damageShareEffect30;
				FP fP6;
				switch (num)
				{
				case 2:
					if ((slot3Weight) <= (FP.Zero))
					{
						num = 10;
						continue;
					}
					goto IL_0115;
				case 4:
					damageShareEffect3 = damageShareEffect34;
					damageShareEffect36.Id = num9;
					damageShareEffect5 = damageShareEffect3;
					obj = source;
					if (TraceRt.On)
					{
						obj2 = obj;
						damageShareEffect6 = damageShareEffect5;
						damageShareEffect4 = damageShareEffect3;
						num = 28;
						continue;
					}
					goto IL_0525;
				case 15:
					damageShareEffect33 = damageShareEffect26;
					damageShareEffect35 = damageShareEffect28;
					damageShareComponent2.NextId = num7;
					num8 = num10;
					if (TraceRt.On)
					{
						num9 = num8;
						damageShareEffect36 = damageShareEffect35;
						damageShareEffect34 = damageShareEffect33;
						num = 1;
						continue;
					}
					goto IL_0501;
				case 12:
					if (owner != null)
					{
						num = 31;
						continue;
					}
					goto IL_0316;
				case 1:
					damageShareEffect33 = damageShareEffect34;
					damageShareEffect35 = damageShareEffect36;
					num8 = TraceRt.WI((num9), (ExprUtility.Xor((-791929285), (-967964797))));
					goto IL_0501;
				case 6:
					damageShareEffect11 = damageShareEffect8;
					damageShareEffect10.Mode = (EDamageShareMode)num3;
					damageShareEffect12 = damageShareEffect11;
					num4 = priority;
					if (TraceRt.On)
					{
						num5 = num4;
						damageShareEffect13 = damageShareEffect12;
						damageShareEffect14 = damageShareEffect11;
						num = 26;
						continue;
					}
					goto IL_056d;
				case 13:
					damageShareEffect7 = damageShareEffect4;
					damageShareEffect6.Source = obj2;
					damageShareEffect9 = damageShareEffect7;
					num2 = (int)mode;
					if (TraceRt.On)
					{
						num3 = num2;
						damageShareEffect10 = damageShareEffect9;
						damageShareEffect8 = damageShareEffect7;
						num = 0;
						continue;
					}
					goto IL_0549;
				case 5:
					damageShareEffect37 = damageShareEffect40;
					damageShareEffect38 = damageShareEffect39;
					fP8 = __TraceHelpers.W_FP((fP9), (120534980));
					goto IL_05d9;
				case 20:
					return 0;
				case 31:
					if (((Entity)(owner)).IsDisposed)
					{
						goto IL_0316;
					}
					num = 16;
					continue;
				case 14:
				{
					DamageShareEffect damageShareEffect47 = damageShareEffect40;
					damageShareEffect39.Slot3Weight = fP9;
					fP11 = selfMulti;
					if (!fP11.HasValue)
					{
						damageShareEffect44 = damageShareEffect47;
						damageShareEffect42 = damageShareEffect47;
						num = 19;
					}
					else
					{
						damageShareEffect44 = damageShareEffect47;
						damageShareEffect42 = damageShareEffect47;
						num = 29;
					}
					continue;
				}
				case 23:
					damageShareEffect21 = damageShareEffect24;
					damageShareEffect22 = damageShareEffect23;
					fP4 = __TraceHelpers.W_FP((fP5), (ExprUtility.Add((-1148492848), (1329765159))));
					goto IL_0591;
				case 18:
					list2 = list;
					damageShareEffect46 = damageShareEffect;
					TraceRt.WS((ExprUtility.Multiply((-2087142425), (937710907))));
					goto IL_0651;
				case 29:
					damageShareEffect41 = damageShareEffect42;
					damageShareEffect43 = damageShareEffect44;
					fP10 = fP11.GetValueOrDefault();
					goto IL_060b;
				case 8:
					damageShareComponent3 = ((Entity)(owner)).GetOrAddComponent<DamageShareComponent>();
					damageShareEffect25 = new DamageShareEffect();
					damageShareEffect27 = damageShareEffect25;
					damageShareComponent = damageShareComponent3;
					num10 = ExprUtility.Add((damageShareComponent.NextId), (1));
					num6 = num10;
					if (TraceRt.On)
					{
						num7 = num6;
						damageShareComponent2 = damageShareComponent;
						damageShareEffect28 = damageShareEffect27;
						damageShareEffect26 = damageShareEffect25;
						num = 11;
						continue;
					}
					goto IL_04db;
				case 26:
					damageShareEffect11 = damageShareEffect14;
					damageShareEffect12 = damageShareEffect13;
					num4 = TraceRt.WI((num5), (ExprUtility.Add((-1114419198), (1385223415))));
					goto IL_056d;
				case 30:
				{
					DamageShareEffect damageShareEffect45 = damageShareEffect20;
					damageShareEffect19.SelfMulti = fP3;
					damageShareEffect2 = damageShareEffect45;
					list2 = damageShareComponent3.Effects;
					damageShareEffect46 = damageShareEffect2;
					if (TraceRt.On)
					{
						damageShareEffect = damageShareEffect46;
						list = list2;
						num = 18;
						continue;
					}
					goto IL_0651;
				}
				case 9:
					damageShareEffect15 = damageShareEffect20;
					damageShareEffect17 = damageShareEffect19;
					fP = __TraceHelpers.W_FP((fP3), (ExprUtility.Add((86213389), (183291725))));
					goto IL_062f;
				case 19:
					damageShareEffect41 = damageShareEffect42;
					damageShareEffect43 = damageShareEffect44;
					fP10 = FP.One;
					goto IL_060b;
				case 22:
					damageShareEffect37 = damageShareEffect32;
					damageShareEffect31.Slot2Weight = fP7;
					damageShareEffect38 = damageShareEffect37;
					fP8 = slot3Weight;
					if (TraceRt.On)
					{
						fP9 = fP8;
						damageShareEffect39 = damageShareEffect38;
						damageShareEffect40 = damageShareEffect37;
						num = 5;
						continue;
					}
					goto IL_05d9;
				case 27:
					damageShareEffect29 = damageShareEffect32;
					damageShareEffect30 = damageShareEffect31;
					fP6 = __TraceHelpers.W_FP((fP7), (27157263));
					goto IL_05b5;
				case 21:
					damageShareEffect29 = damageShareEffect24;
					damageShareEffect23.SelfWeight = fP5;
					damageShareEffect30 = damageShareEffect29;
					fP6 = slot2Weight;
					if (TraceRt.On)
					{
						fP7 = fP6;
						damageShareEffect31 = damageShareEffect30;
						damageShareEffect32 = damageShareEffect29;
						num = 27;
						continue;
					}
					goto IL_05b5;
				case 11:
					damageShareEffect25 = damageShareEffect26;
					damageShareEffect27 = damageShareEffect28;
					damageShareComponent = damageShareComponent2;
					num6 = TraceRt.WI((num7), (495232425));
					goto IL_04db;
				case 25:
					damageShareEffect21 = damageShareEffect14;
					damageShareEffect13.Priority = num5;
					damageShareEffect22 = damageShareEffect21;
					fP4 = selfWeight;
					if (TraceRt.On)
					{
						fP5 = fP4;
						damageShareEffect23 = damageShareEffect22;
						damageShareEffect24 = damageShareEffect21;
						num = 23;
						continue;
					}
					goto IL_0591;
				case 7:
					damageShareEffect15 = damageShareEffect16;
					damageShareEffect17 = damageShareEffect18;
					fP = fP2;
					if (TraceRt.On)
					{
						fP3 = fP;
						damageShareEffect19 = damageShareEffect17;
						damageShareEffect20 = damageShareEffect15;
						num = 9;
						continue;
					}
					goto IL_062f;
				case 10:
					return 0;
				case 24:
					if ((slot2Weight) <= (FP.Zero))
					{
						num = 2;
						continue;
					}
					goto IL_0115;
				case 16:
					if ((selfWeight) <= (FP.Zero))
					{
						num = 24;
						continue;
					}
					goto IL_0115;
				case 0:
					damageShareEffect7 = damageShareEffect8;
					damageShareEffect9 = damageShareEffect10;
					num2 = TraceRt.WI((num3), (130145170));
					goto IL_0549;
				case 28:
					damageShareEffect3 = damageShareEffect4;
					damageShareEffect5 = damageShareEffect6;
					obj = obj2;
					TraceRt.WO((obj), (230280864));
					goto IL_0525;
				case 17:
					{
						list.Add(damageShareEffect);
						return damageShareEffect2.Id;
					}
					IL_0549:
					num3 = num2;
					damageShareEffect10 = damageShareEffect9;
					damageShareEffect8 = damageShareEffect7;
					num = 6;
					continue;
					IL_0115:
					num = 8;
					continue;
					IL_056d:
					num5 = num4;
					damageShareEffect13 = damageShareEffect12;
					damageShareEffect14 = damageShareEffect11;
					num = 25;
					continue;
					IL_05b5:
					fP7 = fP6;
					damageShareEffect31 = damageShareEffect30;
					damageShareEffect32 = damageShareEffect29;
					num = 22;
					continue;
					IL_062f:
					fP3 = fP;
					damageShareEffect19 = damageShareEffect17;
					damageShareEffect20 = damageShareEffect15;
					num = 30;
					continue;
					IL_0525:
					obj2 = obj;
					damageShareEffect6 = damageShareEffect5;
					damageShareEffect4 = damageShareEffect3;
					num = 13;
					continue;
					IL_0316:
					num = 20;
					continue;
					IL_04db:
					num7 = num6;
					damageShareComponent2 = damageShareComponent;
					damageShareEffect28 = damageShareEffect27;
					damageShareEffect26 = damageShareEffect25;
					num = 15;
					continue;
					IL_060b:
					fP2 = fP10;
					damageShareEffect18 = damageShareEffect43;
					damageShareEffect16 = damageShareEffect41;
					num = 7;
					continue;
					IL_0651:
					damageShareEffect = damageShareEffect46;
					list = list2;
					num = 17;
					continue;
					IL_0591:
					fP5 = fP4;
					damageShareEffect23 = damageShareEffect22;
					damageShareEffect24 = damageShareEffect21;
					num = 21;
					continue;
					IL_0501:
					num9 = num8;
					damageShareEffect36 = damageShareEffect35;
					damageShareEffect34 = damageShareEffect33;
					num = 4;
					continue;
					IL_05d9:
					fP9 = fP8;
					damageShareEffect39 = damageShareEffect38;
					damageShareEffect40 = damageShareEffect37;
					num = 14;
					continue;
				}
				break;
			}
			int num11 = 12214145;
			long serializedValue = selfWeight._serializedValue;
			int num12 = (int)ExprUtility.Xor((serializedValue), (ExprUtility.ShiftRight((serializedValue), (32))));
			long serializedValue2 = slot2Weight._serializedValue;
			int num13 = (int)ExprUtility.Xor((serializedValue2), (ExprUtility.ShiftRight((serializedValue2), (32))));
			long serializedValue3 = slot3Weight._serializedValue;
			TraceRt.E4((num11), (priority), (num12), (num13), ((int)(serializedValue3 ^ (serializedValue3 >> 32))));
			goto IL_027c;
		}

		public static bool RemoveShare(Unit target, int shareId)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_000b;
			}
			goto IL_0136;
			IL_0136:
			num = 14;
			goto IL_000b;
			IL_000b:
			DamageShareComponent damageShareComponent = default;
			int num2 = default;
			List<DamageShareEffect> list2 = default;
			int num4 = default;
			while (true)
			{
				List<DamageShareEffect> list;
				int num3;
				switch (num)
				{
				case 4:
					num = ((damageShareComponent.Effects[num2].Id != shareId) ? 8 : 5);
					continue;
				case 13:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 11:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					damageShareComponent = ((Entity)(target)).GetComponent<DamageShareComponent>();
					num = ((damageShareComponent != null) ? 10 : 11);
					continue;
				case 0:
					num = ((num2 < 0) ? 7 : 4);
					continue;
				case 10:
					num2 = damageShareComponent.Effects.Count - (1);
					goto IL_00a9;
				case 14:
					if (target != null)
					{
						num = 12;
						continue;
					}
					goto IL_009e;
				case 9:
					list = list2;
					num3 = num4;
					TraceRt.WS((451504101));
					goto IL_0225;
				case 3:
					list2.RemoveAt(num4);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 5:
					list = damageShareComponent.Effects;
					num3 = num2;
					if (TraceRt.On)
					{
						num4 = num3;
						list2 = list;
						num = 9;
						continue;
					}
					goto IL_0225;
				case 6:
					if (shareId <= 0)
					{
						goto IL_009e;
					}
					num = 2;
					continue;
				case 12:
					if (!((Entity)(target)).IsDisposed)
					{
						num = 6;
						continue;
					}
					goto IL_009e;
				case 8:
					num2 -= ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_00a9;
				case 7:
					{
						return (byte)(0) != 0;
					}
					IL_0225:
					num4 = num3;
					list2 = list;
					num = 3;
					continue;
					IL_009e:
					num = 13;
					continue;
					IL_00a9:
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E1((402096884), (shareId));
			goto IL_0136;
		}

		public static void RemoveShareBySource(Unit target, object source)
		{
			int num;
			if (TraceRt.On)
			{
				num = 5;
				goto IL_000b;
			}
			goto IL_005e;
			IL_005e:
			num = 1;
			goto IL_000b;
			IL_000b:
			DamageShareComponent damageShareComponent = default;
			List<DamageShareEffect> list = default;
			int num3 = default;
			int num2 = default;
			while (true)
			{
				List<DamageShareEffect> list2;
				int num4;
				switch (num)
				{
				case 9:
					damageShareComponent = ((Entity)(target)).GetComponent<DamageShareComponent>();
					if (damageShareComponent == null)
					{
						return;
					}
					num = 0;
					continue;
				case 6:
					if (!((Entity)(target)).IsDisposed && source != null)
					{
						num = 9;
						continue;
					}
					return;
				case 8:
					list.RemoveAt(num3);
					goto IL_017e;
				case 7:
					if (damageShareComponent.Effects[num2].Source == source)
					{
						num = 3;
						continue;
					}
					goto IL_017e;
				case 1:
					if (target != null)
					{
						num = 6;
						continue;
					}
					return;
				case 3:
					list2 = damageShareComponent.Effects;
					num4 = num2;
					if (TraceRt.On)
					{
						num3 = num4;
						list = list2;
						num = 4;
						continue;
					}
					goto IL_01c9;
				case 4:
					list2 = list;
					num4 = num3;
					TraceRt.WS((ExprUtility.Xor((233951738), (199495147))));
					goto IL_01c9;
				case 2:
					if (num2 >= ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 7;
						continue;
					}
					return;
				case 10:
					num2 = ExprUtility.Subtract((num2), (1));
					goto IL_0076;
				case 0:
					{
						num2 = ExprUtility.Subtract((damageShareComponent.Effects.Count), (1));
						goto IL_0076;
					}
					IL_0076:
					num = 2;
					continue;
					IL_017e:
					num = 10;
					continue;
					IL_01c9:
					num3 = num4;
					list = list2;
					num = 8;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Multiply((202060051), (-1998865901))));
			goto IL_005e;
		}

		public static void RemoveAllShare(Unit target)
		{
			int num;
			if (TraceRt.On)
			{
				num = 6;
				goto IL_0008;
			}
			goto IL_004a;
			IL_004a:
			num = 5;
			goto IL_0008;
			IL_0008:
			DamageShareComponent damageShareComponent2 = default;
			List<DamageShareEffect> list = default;
			while (true)
			{
				List<DamageShareEffect> list2;
				switch (num)
				{
				case 4:
					list2 = damageShareComponent2.Effects;
					if (TraceRt.On)
					{
						list = list2;
						num = 0;
						continue;
					}
					goto IL_00d6;
				case 5:
					if (target != null)
					{
						num = 2;
						continue;
					}
					return;
				case 3:
					list.Clear();
					return;
				case 1:
					return;
				case 0:
					list2 = list;
					TraceRt.WS((427053656));
					goto IL_00d6;
				case 2:
					{
						DamageShareComponent damageShareComponent = ((Entity)(target)).GetComponent<DamageShareComponent>();
						if (damageShareComponent == null)
						{
							damageShareComponent2 = damageShareComponent;
							num = 1;
						}
						else
						{
							damageShareComponent2 = damageShareComponent;
							num = 4;
						}
						continue;
					}
					IL_00d6:
					list = list2;
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((2219228));
			goto IL_004a;
		}

		public unsafe static bool TrySplit(Unit defender, List<DamageSharePart> results)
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
				DamageShareComponent damageShareComponent = default;
				FP fP = default;
				return DamageShareComponentSystem.TrySplit((Unit)(null), (Unit)(defender), (List<DamageSharePart>)(results), out *(DamageShareComponent*)((UIntPtr)(&damageShareComponent)), out *(FP*)((UIntPtr)(&fP)));
			}
			}
			TraceRt.E0((27537221));
			goto IL_0021;
		}

		public unsafe static bool TrySplit(Unit attacker, Unit defender, List<DamageSharePart> results, out DamageShareComponent settleComp)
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
				FP fP = default;
				return DamageShareComponentSystem.TrySplit((Unit)(attacker), (Unit)(defender), (List<DamageSharePart>)(results), out *(DamageShareComponent*)((UIntPtr)Unsafe.AsPointer(ref settleComp)), out *(FP*)((UIntPtr)(&fP)));
			}
			}
			TraceRt.E0((449314258));
			goto IL_0021;
		}

		public static bool TrySplit(Unit attacker, Unit defender, List<DamageSharePart> results, out DamageShareComponent settleComp, out FP selfMulti)
		{
			int num;
			if (TraceRt.On)
			{
				num = 10;
				goto IL_000c;
			}
			goto IL_020f;
			IL_020f:
			num = 13;
			goto IL_000c;
			IL_000c:
			ref DamageShareComponent reference3 = default;
			DamageShareComponent damageShareComponent2 = default;
			DamageShareEffect damageShareEffect = default;
			List<DamageSharePart> list2 = default;
			DamageShareComponent damageShareComponent4 = default;
			object obj2 = default;
			ref DamageShareComponent reference = default;
			DamageShareComponent damageShareComponent = default;
			while (true)
			{
				ref DamageShareComponent reference2;
				DamageShareComponent damageShareComponent3;
				List<DamageSharePart> list;
				object obj;
				switch (num)
				{
				case 16:
					reference2 = ref reference3;
					damageShareComponent3 = damageShareComponent2;
					goto IL_029a;
				case 9:
					return (byte)(0) != 0;
				case 3:
					DamageShareComponentSystem.FillParts((Unit)(defender), (DamageShareEffect)(damageShareEffect), (List<DamageSharePart>)(results));
					num = ((results.Count == 0) ? 9 : 0);
					continue;
				case 0:
					selfMulti = damageShareEffect.SelfMulti;
					if (damageShareEffect.Mode != (EDamageShareMode)ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						reference3 = ref settleComp;
						num = 16;
					}
					else
					{
						reference3 = ref settleComp;
						num = 11;
					}
					continue;
				case 1:
					list2.Clear();
					settleComp = null;
					selfMulti = FP.One;
					if (defender != null)
					{
						num = 15;
						continue;
					}
					goto IL_0065;
				case 15:
					if (!((Entity)(defender)).IsDisposed)
					{
						num = 2;
						continue;
					}
					goto IL_0065;
				case 14:
				{
					damageShareComponent4 = (DamageShareComponent)obj2;
					DamageShareEffect damageShareEffect2 = DamageShareComponentSystem.FindBest((DamageShareComponent)(damageShareComponent2), (EDamageShareMode)(ExprUtility.Multiply((-1691519837), (0))));
					DamageShareEffect damageShareEffect3 = DamageShareComponentSystem.FindBest((DamageShareComponent)(damageShareComponent4), (EDamageShareMode)(1));
					damageShareEffect = DamageShareComponentSystem.PickBest((DamageShareEffect)(damageShareEffect2), (DamageShareEffect)(damageShareEffect3));
					num = ((damageShareEffect == null) ? 4 : 3);
					continue;
				}
				case 7:
					if (((Entity)(attacker)).IsDisposed)
					{
						goto IL_00a0;
					}
					num = 12;
					continue;
				case 8:
					list = list2;
					TraceRt.WS((365944909));
					goto IL_0262;
				case 4:
					return (byte)(0) != 0;
				case 5:
					return (byte)(0) != 0;
				case 13:
					list = results;
					if (TraceRt.On)
					{
						list2 = list;
						num = 8;
						continue;
					}
					goto IL_0262;
				case 11:
					reference2 = ref reference3;
					damageShareComponent3 = damageShareComponent4;
					goto IL_029a;
				case 2:
					damageShareComponent2 = ((Entity)(defender)).GetComponent<DamageShareComponent>();
					if (attacker != null)
					{
						num = 7;
						continue;
					}
					goto IL_00a0;
				case 12:
					obj = ((Entity)(attacker)).GetComponent<DamageShareComponent>();
					goto IL_0270;
				case 6:
					{
						reference = damageShareComponent;
						return (byte)(1) != 0;
					}
					IL_0065:
					num = 5;
					continue;
					IL_0262:
					list2 = list;
					num = 1;
					continue;
					IL_00a0:
					obj = null;
					goto IL_0270;
					IL_0270:
					obj2 = obj;
					num = 14;
					continue;
					IL_029a:
					damageShareComponent = damageShareComponent3;
					reference = ref reference2;
					num = 6;
					continue;
				}
				break;
			}
			TraceRt.E0((288236379));
			goto IL_020f;
		}

		public static void BeginSettle(this DamageShareComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_000b;
			}
			goto IL_008c;
			IL_008c:
			num = 2;
			goto IL_000b;
			IL_000b:
			int num2 = default;
			DamageShareComponent damageShareComponent = default;
			while (true)
			{
				DamageShareComponent damageShareComponent2;
				int num3;
				switch (num)
				{
				case 2:
					if (self != null)
					{
						num = 0;
						continue;
					}
					return;
				case 0:
					damageShareComponent2 = self;
					num3 = damageShareComponent2.SettlingDepth + (1);
					if (TraceRt.On)
					{
						num2 = num3;
						damageShareComponent = damageShareComponent2;
						num = 4;
						continue;
					}
					goto IL_00b6;
				case 4:
					damageShareComponent2 = damageShareComponent;
					num3 = TraceRt.WI((num2), (448166603));
					goto IL_00b6;
				case 3:
					{
						damageShareComponent.SettlingDepth = num2;
						return;
					}
					IL_00b6:
					num2 = num3;
					damageShareComponent = damageShareComponent2;
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((333272955));
			goto IL_008c;
		}

		public static void EndSettle(this DamageShareComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0085;
			IL_0085:
			num = 2;
			goto IL_0008;
			IL_0008:
			DamageShareComponent damageShareComponent = default;
			int num2 = default;
			while (true)
			{
				DamageShareComponent damageShareComponent2;
				int num3;
				switch (num)
				{
				case 3:
					damageShareComponent.SettlingDepth = num2;
					return;
				case 5:
					damageShareComponent2 = self;
					num3 = damageShareComponent2.SettlingDepth - ExprUtility.Xor((-2097817526), (-2097817525));
					if (TraceRt.On)
					{
						num2 = num3;
						damageShareComponent = damageShareComponent2;
						num = 1;
						continue;
					}
					goto IL_00f2;
				case 4:
					if (self.SettlingDepth > 0)
					{
						num = 5;
						continue;
					}
					return;
				case 1:
					damageShareComponent2 = damageShareComponent;
					num3 = TraceRt.WI((num2), (376208011));
					goto IL_00f2;
				case 2:
					{
						if (self != null)
						{
							num = 4;
							continue;
						}
						return;
					}
					IL_00f2:
					num2 = num3;
					damageShareComponent = damageShareComponent2;
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Add((-1715030196), (1791210727))));
			goto IL_0085;
		}

		private static DamageShareEffect FindBest(DamageShareComponent comp, EDamageShareMode mode)
		{
			if (comp != null)
			{
				int num = 6;
				int num2 = default;
				DamageShareEffect damageShareEffect = default;
				DamageShareEffect damageShareEffect2 = default;
				while (true)
				{
					switch (num)
					{
					case 4:
						if (comp.Effects.Count == 0)
						{
							break;
						}
						num = 3;
						continue;
					case 0:
						if (num2 < comp.Effects.Count)
						{
							num = 5;
							continue;
						}
						return damageShareEffect;
					case 5:
						damageShareEffect2 = comp.Effects[num2];
						if (damageShareEffect2.Mode != mode)
						{
							goto IL_002f;
						}
						if (damageShareEffect != null)
						{
							num = 2;
							continue;
						}
						goto IL_0083;
					case 2:
						if (damageShareEffect2.Priority <= damageShareEffect.Priority)
						{
							goto IL_002f;
						}
						goto IL_0083;
					case 1:
						num2 += 1;
						goto IL_00da;
					default:
						if (comp.SettlingDepth <= 0)
						{
							num = 4;
							continue;
						}
						break;
					case 3:
						{
							damageShareEffect = null;
							num2 = 0;
							goto IL_00da;
						}
						IL_002f:
						num = 1;
						continue;
						IL_00da:
						num = 0;
						continue;
						IL_0083:
						damageShareEffect = damageShareEffect2;
						goto IL_002f;
					}
					break;
				}
			}
			return null;
		}

		private static DamageShareEffect PickBest(DamageShareEffect beHit, DamageShareEffect attack)
		{
			if (beHit != null)
			{
				if (attack != null)
				{
					switch (0)
					{
					default:
						if (attack.Priority <= beHit.Priority)
						{
							return beHit;
						}
						return attack;
					}
				}
				return beHit;
			}
			return attack;
		}

		private static void FillParts(Unit defender, DamageShareEffect effect, List<DamageSharePart> results)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_000b;
			}
			goto IL_00ca;
			IL_00ca:
			num = 2;
			goto IL_000b;
			IL_000b:
			TeamEntity teamEntity = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					DamageShareComponentSystem.AddPart((List<DamageSharePart>)(results), (Unit)(((TeamEntity)(teamEntity)).GetMemberByIdx((ExprUtility.Xor((-2097817526), (-2097817525))))), (effect.Slot2Weight));
					DamageShareComponentSystem.AddPart((List<DamageSharePart>)(results), (Unit)(((TeamEntity)(teamEntity)).GetMemberByIdx((2))), (effect.Slot3Weight));
					goto IL_00bf;
				case 2:
					teamEntity = ((Entity)(defender)).获取队伍();
					DamageShareComponentSystem.AddPart((List<DamageSharePart>)(results), (Unit)(defender), (effect.SelfWeight));
					if (teamEntity != null)
					{
						num = 3;
						continue;
					}
					goto IL_00bf;
				case 0:
					{
						DamageShareComponentSystem.NormalizeParts((List<DamageSharePart>)(results));
						return;
					}
					IL_00bf:
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E0((75041957));
			goto IL_00ca;
		}

		private static void AddPart(List<DamageSharePart> results, Unit unit, FP weight)
		{
			int num;
			if (TraceRt.On)
			{
				num = 6;
				goto IL_000b;
			}
			goto IL_01b5;
			IL_01b5:
			num = 7;
			goto IL_000b;
			IL_000b:
			List<DamageSharePart> list = default;
			DamageSharePart damageSharePart = default;
			int num2 = default;
			DamageSharePart damageSharePart3 = default;
			int num3 = default;
			List<DamageSharePart> list3 = default;
			while (true)
			{
				List<DamageSharePart> list2;
				DamageSharePart damageSharePart2;
				List<DamageSharePart> list4;
				int num4;
				DamageSharePart damageSharePart4;
				switch (num)
				{
				case 7:
					if (unit != null)
					{
						num = 12;
						continue;
					}
					return;
				case 13:
					list2 = list;
					damageSharePart2 = damageSharePart;
					TraceRt.WS((432625206));
					goto IL_022a;
				case 5:
					list2 = results;
					damageSharePart2 = new DamageSharePart
					{
						Unit = unit,
						Ratio = weight
					};
					if (TraceRt.On)
					{
						damageSharePart = damageSharePart2;
						list = list2;
						num = 13;
						continue;
					}
					goto IL_022a;
				case 12:
					if (((Entity)(unit)).IsDisposed)
					{
						return;
					}
					num = 9;
					continue;
				case 0:
					num2 += 1;
					goto IL_01e3;
				case 11:
					num = ((num2 >= results.Count) ? 5 : 3);
					continue;
				case 1:
				{
					DamageSharePart damageSharePart5 = results[num2];
					ref FP ratio = ref damageSharePart5.Ratio;
					ratio = (ratio) + (weight);
					list4 = results;
					num4 = num2;
					damageSharePart4 = damageSharePart5;
					if (TraceRt.On)
					{
						damageSharePart3 = damageSharePart4;
						num3 = num4;
						list3 = list4;
						num = 4;
						continue;
					}
					goto IL_020a;
				}
				case 4:
					list4 = list3;
					num4 = num3;
					damageSharePart4 = damageSharePart3;
					TraceRt.WS((201929563));
					goto IL_020a;
				case 8:
					num2 = 0;
					goto IL_01e3;
				case 2:
					list3[num3] = damageSharePart3;
					return;
				case 3:
					num = ((results[num2].Unit != unit) ? 0 : 1);
					continue;
				case 9:
					if (!(weight) <= (FP.Zero))
					{
						num = 8;
						continue;
					}
					return;
				case 10:
					{
						list.Add(damageSharePart);
						return;
					}
					IL_01e3:
					num = 11;
					continue;
					IL_022a:
					damageSharePart = damageSharePart2;
					list = list2;
					num = 10;
					continue;
					IL_020a:
					damageSharePart3 = damageSharePart4;
					num3 = num4;
					list3 = list4;
					num = 2;
					continue;
				}
				break;
			}
			int num5 = 392311011;
			long serializedValue = weight._serializedValue;
			TraceRt.E1((num5), ((int)(serializedValue ^ (serializedValue >> 32))));
			goto IL_01b5;
		}

		private static void NormalizeParts(List<DamageSharePart> results)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_000c;
			}
			goto IL_012a;
			IL_012a:
			num = 6;
			goto IL_000c;
			IL_000c:
			List<DamageSharePart> list4 = default;
			int num5 = default;
			DamageSharePart damageSharePart3 = default;
			int num3 = default;
			FP fP = default;
			int num2 = default;
			List<DamageSharePart> list2 = default;
			while (true)
			{
				List<DamageSharePart> list3;
				int num4;
				DamageSharePart damageSharePart2;
				List<DamageSharePart> list;
				switch (num)
				{
				case 5:
					list3 = list4;
					num4 = num5;
					damageSharePart2 = damageSharePart3;
					TraceRt.WS((500669141));
					goto IL_0226;
				case 1:
					num3 = 0;
					goto IL_01b7;
				case 10:
					if (results.Count != 0)
					{
						num = 2;
						continue;
					}
					goto IL_00f1;
				case 6:
					fP = FP.Zero;
					num2 = 0;
					goto IL_0056;
				case 4:
					if (num3 < results.Count)
					{
						num = 0;
						continue;
					}
					return;
				case 2:
					if ((fP) <= (FP.Zero))
					{
						goto IL_00f1;
					}
					num = 1;
					continue;
				case 9:
					list = list2;
					TraceRt.WS((357410543));
					goto IL_0206;
				case 12:
					num = ((num2 < results.Count) ? 8 : 10);
					continue;
				case 11:
					list2.Clear();
					return;
				case 7:
					list4[num5] = damageSharePart3;
					num3 += 1;
					goto IL_01b7;
				case 0:
				{
					DamageSharePart damageSharePart = results[num3];
					ref FP ratio = ref damageSharePart.Ratio;
					ratio = (ratio) / (fP);
					list3 = results;
					num4 = num3;
					damageSharePart2 = damageSharePart;
					if (TraceRt.On)
					{
						damageSharePart3 = damageSharePart2;
						num5 = num4;
						list4 = list3;
						num = 5;
						continue;
					}
					goto IL_0226;
				}
				case 8:
					fP = (fP) + (results[num2].Ratio);
					num2 += 1;
					goto IL_0056;
				case 13:
					{
						list = results;
						if (TraceRt.On)
						{
							list2 = list;
							num = 9;
							continue;
						}
						goto IL_0206;
					}
					IL_0226:
					damageSharePart3 = damageSharePart2;
					num5 = num4;
					list4 = list3;
					num = 7;
					continue;
					IL_00f1:
					num = 13;
					continue;
					IL_0206:
					list2 = list;
					num = 11;
					continue;
					IL_01b7:
					num = 4;
					continue;
					IL_0056:
					num = 12;
					continue;
				}
				break;
			}
			TraceRt.E0((128617500));
			goto IL_012a;
		}
	}
}
