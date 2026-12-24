namespace VGame.Battle.Function
{
	[FriendOf(typeof(ColliderComponent))]
	public static class ColliderSystem
	{
		[EntitySystem]
		public class VGame_Battle_Model_ColliderComponent_AwakeSystem : AwakeSystem<ColliderComponent>
		{
			protected override void Awake(ColliderComponent self)
			{
				ColliderSystem.Awake((ColliderComponent)(self));
			}
		}

		[EntitySystem]
		private static void Awake(this ColliderComponent self)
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
				((ColliderComponent)(self)).ReInit();
				return;
			}
			TraceRt.E0((ExprUtility.Add((-1746697666), (1804401015))));
			goto IL_0021;
		}

		public static void LateFixedUpdate(this ColliderComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_003a;
			IL_003a:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				((ColliderComponent)(self)).ClearTemporaryCollider();
				return;
			}
			TraceRt.E0((212085149));
			goto IL_003a;
		}

		public static void ReInit(this ColliderComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0029;
			IL_0029:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
			{
				((ColliderComponent)(self)).Clear();
				IEnumerator enumerator = Enum.GetValues(typeof(EColliderCheckType)).GetEnumerator();
				try
				{
					Dictionary<EColliderCheckType, bool> dictionary2 = default;
					int num5 = default;
					int num4 = default;
					while (true)
					{
						num = 1;
						while (true)
						{
							Dictionary<EColliderCheckType, bool> dictionary;
							int num2;
							int num3;
							switch (num)
							{
							case 1:
								if (!enumerator.MoveNext())
								{
									return;
								}
								num = 3;
								continue;
							case 2:
								dictionary = dictionary2;
								num2 = num5;
								num3 = num4;
								TraceRt.WS((334104171));
								break;
							default:
							{
								EColliderCheckType eColliderCheckType = (EColliderCheckType)enumerator.Current;
								dictionary = self.bLastCollideHit;
								num2 = (int)eColliderCheckType;
								num3 = 0;
								if (TraceRt.On)
								{
									num4 = num3;
									num5 = num2;
									dictionary2 = dictionary;
									num = 2;
									continue;
								}
								break;
							}
							case 0:
								goto end_IL_006e;
							}
							num4 = num3;
							num5 = num2;
							dictionary2 = dictionary;
							num = 0;
							continue;
							end_IL_006e:
							break;
						}
						dictionary2[(EColliderCheckType)num5] = (byte)num4 != 0;
					}
				}
				finally
				{
					switch (0)
					{
					default:
						if (enumerator is IDisposable disposable)
						{
							disposable.Dispose();
						}
						break;
					}
				}
			}
			}
			TraceRt.E0((383883007));
			goto IL_0029;
		}

		public static void ClearTemporaryCollider(this ColliderComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 4;
				goto IL_000b;
			}
			goto IL_00d4;
			IL_00d4:
			num = 5;
			goto IL_000b;
			IL_000b:
			while (true)
			{
				switch (num)
				{
				case 0:
					((ColliderComponent)(self)).ClearPreParryAttackColliders();
					goto IL_0032;
				case 5:
					if (!self.bHoldPreParryAttackColliders)
					{
						num = 0;
						continue;
					}
					goto IL_0032;
				case 3:
					((ColliderComponent)(self)).ClearPreDodgeAttackColliders();
					goto IL_0042;
				case 6:
					if (!self.bHoldPreDodgeAttackColliders)
					{
						num = 3;
						continue;
					}
					goto IL_0042;
				case 1:
					if (!self.bHoldAttackColliders)
					{
						num = 2;
						continue;
					}
					return;
				case 2:
					{
						((ColliderComponent)(self)).ClearAttackColliders();
						return;
					}
					IL_0032:
					num = 6;
					continue;
					IL_0042:
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Xor((676322255), (796539011))));
			goto IL_00d4;
		}

		public static void ClearPreParryAttackColliders(this ColliderComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 6;
				goto IL_0008;
			}
			goto IL_00c6;
			IL_00c6:
			num = 0;
			goto IL_0008;
			IL_0008:
			ColliderComponent colliderComponent = default;
			int num2 = default;
			List<ColliderInfo> list2 = default;
			List<Unit> list4 = default;
			while (true)
			{
				ColliderComponent colliderComponent2;
				int num3;
				List<Unit> list3;
				List<ColliderInfo> list;
				switch (num)
				{
				case 7:
					colliderComponent2 = colliderComponent;
					num3 = TraceRt.WI((num2), (0x52F8AD27 ^ 1128297667));
					goto IL_0151;
				case 2:
					list2.Clear();
					colliderComponent2 = self;
					num3 = ExprUtility.Multiply((-1691519837), (0));
					if (TraceRt.On)
					{
						num2 = num3;
						colliderComponent = colliderComponent2;
						num = 7;
						continue;
					}
					goto IL_0151;
				case 0:
					list3 = ((ColliderComponent)(self)).ParryAttackedEnemies;
					if (TraceRt.On)
					{
						list4 = list3;
						num = 4;
						continue;
					}
					goto IL_011f;
				case 5:
					list4.Clear();
					list = self.PreParryAttackColliders;
					if (TraceRt.On)
					{
						list2 = list;
						num = 3;
						continue;
					}
					goto IL_0137;
				case 4:
					list3 = list4;
					TraceRt.WS((ExprUtility.Add((1072863684), (-756608217))));
					goto IL_011f;
				case 3:
					list = list2;
					TraceRt.WS((ExprUtility.Xor((728472455), (712350659))));
					goto IL_0137;
				case 1:
					{
						colliderComponent.bHoldPreParryAttackColliders = (byte)num2 != 0;
						return;
					}
					IL_0151:
					num2 = num3;
					colliderComponent = colliderComponent2;
					num = 1;
					continue;
					IL_0137:
					list2 = list;
					num = 2;
					continue;
					IL_011f:
					list4 = list3;
					num = 5;
					continue;
				}
				break;
			}
			TraceRt.E0((69276321));
			goto IL_00c6;
		}

		public static void ClearPreDodgeAttackColliders(this ColliderComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_000b;
			}
			goto IL_0066;
			IL_0066:
			num = 2;
			goto IL_000b;
			IL_000b:
			List<Unit> list2 = default;
			List<ColliderInfo> list = default;
			ColliderComponent colliderComponent = default;
			int num2 = default;
			while (true)
			{
				List<ColliderInfo> list3;
				List<Unit> list4;
				ColliderComponent colliderComponent2;
				int num3;
				switch (num)
				{
				case 6:
					list2.Clear();
					list3 = self.PreDodgeAttackColliders;
					if (TraceRt.On)
					{
						list = list3;
						num = 5;
						continue;
					}
					goto IL_0137;
				case 5:
					list3 = list;
					TraceRt.WS((278133862));
					goto IL_0137;
				case 2:
					list4 = ((ColliderComponent)(self)).DodgeAttackedEnemies;
					if (TraceRt.On)
					{
						list2 = list4;
						num = 1;
						continue;
					}
					goto IL_011f;
				case 1:
					list4 = list2;
					TraceRt.WS((ExprUtility.Xor((1606434898), (1209426427))));
					goto IL_011f;
				case 4:
					colliderComponent2 = colliderComponent;
					num3 = TraceRt.WI((num2), (464348141));
					goto IL_0151;
				case 3:
					list.Clear();
					colliderComponent2 = self;
					num3 = ExprUtility.Multiply((-1691519837), (0));
					if (TraceRt.On)
					{
						num2 = num3;
						colliderComponent = colliderComponent2;
						num = 4;
						continue;
					}
					goto IL_0151;
				case 7:
					{
						colliderComponent.bHoldPreDodgeAttackColliders = (byte)num2 != 0;
						return;
					}
					IL_0151:
					num2 = num3;
					colliderComponent = colliderComponent2;
					num = 7;
					continue;
					IL_0137:
					list = list3;
					num = 3;
					continue;
					IL_011f:
					list2 = list4;
					num = 6;
					continue;
				}
				break;
			}
			TraceRt.E0((272169070));
			goto IL_0066;
		}

		public static void ClearAttackColliders(this ColliderComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 5;
				goto IL_000b;
			}
			goto IL_0033;
			IL_0033:
			num = 6;
			goto IL_000b;
			IL_000b:
			ColliderComponent colliderComponent = default;
			int num2 = default;
			List<Unit> list2 = default;
			List<ColliderInfo> list3 = default;
			while (true)
			{
				ColliderComponent colliderComponent2;
				int num3;
				List<ColliderInfo> list4;
				List<Unit> list;
				switch (num)
				{
				case 1:
					colliderComponent2 = colliderComponent;
					num3 = TraceRt.WI((num2), (167462581));
					goto IL_013f;
				case 7:
					list2.Clear();
					list4 = self.AttackColliders;
					if (TraceRt.On)
					{
						list3 = list4;
						num = 4;
						continue;
					}
					goto IL_0125;
				case 4:
					list4 = list3;
					TraceRt.WS((91338305));
					goto IL_0125;
				case 0:
					list3.Clear();
					colliderComponent2 = self;
					num3 = 0;
					if (TraceRt.On)
					{
						num2 = num3;
						colliderComponent = colliderComponent2;
						num = 1;
						continue;
					}
					goto IL_013f;
				case 6:
					list = ((ColliderComponent)(self)).AttackedEnemies;
					if (TraceRt.On)
					{
						list2 = list;
						num = 2;
						continue;
					}
					goto IL_010d;
				case 2:
					list = list2;
					TraceRt.WS((209034792));
					goto IL_010d;
				case 3:
					{
						colliderComponent.bHoldAttackColliders = (byte)num2 != 0;
						return;
					}
					IL_0125:
					list3 = list4;
					num = 0;
					continue;
					IL_010d:
					list2 = list;
					num = 7;
					continue;
					IL_013f:
					num2 = num3;
					colliderComponent = colliderComponent2;
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((532290558));
			goto IL_0033;
		}

		public static void ClearHurtColliders(this ColliderComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_0008;
			}
			goto IL_0050;
			IL_0050:
			num = 2;
			goto IL_0008;
			IL_0008:
			List<ColliderInfo> list = default;
			while (true)
			{
				List<ColliderInfo> list2;
				switch (num)
				{
				case 2:
					list2 = self.HurtColliders;
					if (TraceRt.On)
					{
						list = list2;
						num = 0;
						continue;
					}
					goto IL_008d;
				case 0:
					list2 = list;
					TraceRt.WS((ExprUtility.Xor((-31962417), (-209860989))));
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
			TraceRt.E0((0x713BFFFA ^ 1876753899));
			goto IL_0050;
		}

		public static void ClearPerformAttackColliders(this ColliderComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0020;
			IL_0020:
			num = 0;
			goto IL_0008;
			IL_0008:
			List<ColliderInfo> list = default;
			while (true)
			{
				List<ColliderInfo> list2;
				switch (num)
				{
				case 0:
					list2 = self.PerformAttackColliders;
					if (TraceRt.On)
					{
						list = list2;
						num = 3;
						continue;
					}
					goto IL_008d;
				case 3:
					list2 = list;
					TraceRt.WS((240518868));
					goto IL_008d;
				case 2:
					{
						list.Clear();
						return;
					}
					IL_008d:
					list = list2;
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Multiply((-1660365721), (-1431866565))));
			goto IL_0020;
		}

		public static void ClearFakeAttackColliders(this ColliderComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_0008;
			}
			goto IL_0039;
			IL_0039:
			num = 2;
			goto IL_0008;
			IL_0008:
			List<ColliderInfo> list = default;
			List<Unit> list3 = default;
			while (true)
			{
				List<ColliderInfo> list4;
				List<Unit> list2;
				switch (num)
				{
				case 5:
					list4 = list;
					TraceRt.WS((ExprUtility.Xor((-34445475), (-317793193))));
					goto IL_00d9;
				case 4:
					list3.Clear();
					list4 = self.FakeAttackColliders;
					if (TraceRt.On)
					{
						list = list4;
						num = 5;
						continue;
					}
					goto IL_00d9;
				case 2:
					list2 = ((ColliderComponent)(self)).FakeAttackedEnemies;
					if (TraceRt.On)
					{
						list3 = list2;
						num = 1;
						continue;
					}
					goto IL_00c1;
				case 1:
					list2 = list3;
					TraceRt.WS((494001531));
					goto IL_00c1;
				case 0:
					{
						list.Clear();
						return;
					}
					IL_00c1:
					list3 = list2;
					num = 4;
					continue;
					IL_00d9:
					list = list4;
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E0((33016677));
			goto IL_0039;
		}

		private static void ResetPreParryAttackColliders(this ColliderComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_000b;
			}
			goto IL_0091;
			IL_0091:
			num = 2;
			goto IL_000b;
			IL_000b:
			Dictionary<EColliderCheckType, bool> dictionary = default;
			int num2 = default;
			int num3 = default;
			while (true)
			{
				Dictionary<EColliderCheckType, bool> dictionary2;
				int num4;
				int num5;
				switch (num)
				{
				case 0:
					dictionary2 = dictionary;
					num4 = num2;
					num5 = num3;
					TraceRt.WS((ExprUtility.Xor((-869639767), (-831764161))));
					goto IL_00be;
				case 2:
					((ColliderComponent)(self)).ClearPreParryAttackColliders();
					dictionary2 = self.bLastCollideHit;
					num4 = 1;
					num5 = ExprUtility.Multiply((-1691519837), (0));
					if (TraceRt.On)
					{
						num3 = num5;
						num2 = num4;
						dictionary = dictionary2;
						num = 0;
						continue;
					}
					goto IL_00be;
				case 1:
					{
						dictionary[(EColliderCheckType)num2] = (byte)num3 != 0;
						return;
					}
					IL_00be:
					num3 = num5;
					num2 = num4;
					dictionary = dictionary2;
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((9477675));
			goto IL_0091;
		}

		private static void ResetPreDodgeAttackColliders(this ColliderComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0031;
			IL_0031:
			num = 1;
			goto IL_0008;
			IL_0008:
			Dictionary<EColliderCheckType, bool> dictionary = default;
			int num2 = default;
			int num3 = default;
			while (true)
			{
				Dictionary<EColliderCheckType, bool> dictionary2;
				int num4;
				int num5;
				switch (num)
				{
				case 2:
					dictionary2 = dictionary;
					num4 = num2;
					num5 = num3;
					TraceRt.WS((185017357 ^ 0xCCBD157));
					goto IL_009d;
				case 1:
					((ColliderComponent)(self)).ClearPreDodgeAttackColliders();
					dictionary2 = self.bLastCollideHit;
					num4 = 2;
					num5 = 0;
					if (TraceRt.On)
					{
						num3 = num5;
						num2 = num4;
						dictionary = dictionary2;
						num = 2;
						continue;
					}
					goto IL_009d;
				case 3:
					{
						dictionary[(EColliderCheckType)num2] = (byte)num3 != 0;
						return;
					}
					IL_009d:
					num3 = num5;
					num2 = num4;
					dictionary = dictionary2;
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((77954248));
			goto IL_0031;
		}

		private static void ResetAttackColliders(this ColliderComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_000b;
			}
			goto IL_0023;
			IL_0023:
			num = 2;
			goto IL_000b;
			IL_000b:
			int num3 = default;
			int num2 = default;
			Dictionary<EColliderCheckType, bool> dictionary = default;
			while (true)
			{
				Dictionary<EColliderCheckType, bool> dictionary2;
				int num4;
				int num5;
				switch (num)
				{
				case 2:
					((ColliderComponent)(self)).ClearAttackColliders();
					dictionary2 = self.bLastCollideHit;
					num4 = ExprUtility.Multiply((-1691519837), (0));
					num5 = 0;
					if (TraceRt.On)
					{
						num3 = num5;
						num2 = num4;
						dictionary = dictionary2;
						num = 1;
						continue;
					}
					goto IL_00af;
				case 1:
					dictionary2 = dictionary;
					num4 = num2;
					num5 = num3;
					TraceRt.WS((428324146));
					goto IL_00af;
				case 3:
					{
						dictionary[(EColliderCheckType)num2] = (byte)num3 != 0;
						return;
					}
					IL_00af:
					num3 = num5;
					num2 = num4;
					dictionary = dictionary2;
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((422773748));
			goto IL_0023;
		}

		private static void ResetPerformAttackColliders(this ColliderComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0020;
			IL_0020:
			num = 2;
			goto IL_0008;
			IL_0008:
			int num3 = default;
			int num2 = default;
			Dictionary<EColliderCheckType, bool> dictionary = default;
			while (true)
			{
				Dictionary<EColliderCheckType, bool> dictionary2;
				int num4;
				int num5;
				switch (num)
				{
				case 2:
					((ColliderComponent)(self)).ClearPerformAttackColliders();
					dictionary2 = self.bLastCollideHit;
					num4 = 3;
					num5 = 0;
					if (TraceRt.On)
					{
						num3 = num5;
						num2 = num4;
						dictionary = dictionary2;
						num = 3;
						continue;
					}
					goto IL_0097;
				case 3:
					dictionary2 = dictionary;
					num4 = num2;
					num5 = num3;
					TraceRt.WS((273785431));
					goto IL_0097;
				case 0:
					{
						dictionary[(EColliderCheckType)num2] = (byte)num3 != 0;
						return;
					}
					IL_0097:
					num3 = num5;
					num2 = num4;
					dictionary = dictionary2;
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E0((272811287));
			goto IL_0020;
		}

		private static void ResetFakeAttackColliders(this ColliderComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_009f;
			IL_009f:
			num = 2;
			goto IL_0008;
			IL_0008:
			Dictionary<EColliderCheckType, bool> dictionary = default;
			int num2 = default;
			int num3 = default;
			while (true)
			{
				Dictionary<EColliderCheckType, bool> dictionary2;
				int num4;
				int num5;
				switch (num)
				{
				case 3:
					dictionary2 = dictionary;
					num4 = num2;
					num5 = num3;
					TraceRt.WS((0x28ABC1B5 ^ 564433175));
					goto IL_00b8;
				case 2:
					((ColliderComponent)(self)).ClearFakeAttackColliders();
					dictionary2 = self.bLastCollideHit;
					num4 = ExprUtility.Add((2018297415), (-2018297411));
					num5 = 0;
					if (TraceRt.On)
					{
						num3 = num5;
						num2 = num4;
						dictionary = dictionary2;
						num = 3;
						continue;
					}
					goto IL_00b8;
				case 0:
					{
						dictionary[(EColliderCheckType)num2] = (byte)num3 != 0;
						return;
					}
					IL_00b8:
					num3 = num5;
					num2 = num4;
					dictionary = dictionary2;
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E0((6775411));
			goto IL_009f;
		}

		public static void SetLastCollideHitResult(this ColliderComponent self, EColliderCheckType type, bool bHit)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_003b;
			IL_003b:
			num = 0;
			goto IL_0008;
			IL_0008:
			int num3 = default;
			int num2 = default;
			Dictionary<EColliderCheckType, bool> dictionary = default;
			while (true)
			{
				Dictionary<EColliderCheckType, bool> dictionary2;
				int num4;
				int num5;
				switch (num)
				{
				case 0:
					dictionary2 = self.bLastCollideHit;
					num4 = (int)type;
					num5 = (bHit ? 1 : 0);
					if (TraceRt.On)
					{
						num3 = num5;
						num2 = num4;
						dictionary = dictionary2;
						num = 3;
						continue;
					}
					goto IL_007c;
				case 3:
					dictionary2 = dictionary;
					num4 = num2;
					num5 = num3;
					TraceRt.WS((529034057));
					goto IL_007c;
				case 1:
					{
						dictionary[(EColliderCheckType)num2] = (byte)num3 != 0;
						return;
					}
					IL_007c:
					num3 = num5;
					num2 = num4;
					dictionary = dictionary2;
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E1((355551901), (bHit ? 1 : 0));
			goto IL_003b;
		}

		public static bool GetLastCollideHitResult(this ColliderComponent self, EColliderCheckType type)
		{
			return self.bLastCollideHit[type];
		}

		public static void SetPreParryAttackColliders(this ColliderComponent self, ColliderInfo Collider)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_0008;
			}
			goto IL_0086;
			IL_0086:
			num = 0;
			goto IL_0008;
			IL_0008:
			ColliderInfo colliderInfo = default;
			List<ColliderInfo> list = default;
			while (true)
			{
				List<ColliderInfo> list2;
				ColliderInfo colliderInfo2;
				switch (num)
				{
				case 0:
					ColliderSystem.ResetPreParryAttackColliders((ColliderComponent)(self));
					list2 = self.PreParryAttackColliders;
					colliderInfo2 = Collider;
					if (TraceRt.On)
					{
						colliderInfo = colliderInfo2;
						list = list2;
						num = 2;
						continue;
					}
					goto IL_009e;
				case 2:
					list2 = list;
					colliderInfo2 = colliderInfo;
					TraceRt.WS((177505607));
					goto IL_009e;
				case 1:
					{
						list.Add(colliderInfo);
						return;
					}
					IL_009e:
					colliderInfo = colliderInfo2;
					list = list2;
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Xor((610389212), (607861247))));
			goto IL_0086;
		}

		public static void SetPreParryAttackColliders(this ColliderComponent self, List<ColliderInfo> Collider)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_00c7;
			IL_00c7:
			num = 1;
			goto IL_0008;
			IL_0008:
			List<ColliderInfo> list = default;
			List<ColliderInfo> list2 = default;
			ColliderComponent colliderComponent2 = default;
			int num3 = default;
			while (true)
			{
				List<ColliderInfo> list3;
				List<ColliderInfo> list4;
				ColliderComponent colliderComponent;
				int num2;
				switch (num)
				{
				case 5:
					list3 = list;
					list4 = list2;
					TraceRt.WS((175402987));
					goto IL_00fa;
				case 2:
					colliderComponent2.bHoldPreParryAttackColliders = (byte)num3 != 0;
					list3 = self.PreParryAttackColliders;
					list4 = Collider;
					if (TraceRt.On)
					{
						list2 = list4;
						list = list3;
						num = 5;
						continue;
					}
					goto IL_00fa;
				case 1:
					ColliderSystem.ResetPreParryAttackColliders((ColliderComponent)(self));
					colliderComponent = self;
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (TraceRt.On)
					{
						num3 = num2;
						colliderComponent2 = colliderComponent;
						num = 3;
						continue;
					}
					goto IL_00df;
				case 3:
					colliderComponent = colliderComponent2;
					num2 = TraceRt.WI((num3), (0x62069625 ^ 1737702295));
					goto IL_00df;
				case 4:
					{
						list.AddRange(list2);
						return;
					}
					IL_00df:
					num3 = num2;
					colliderComponent2 = colliderComponent;
					num = 2;
					continue;
					IL_00fa:
					list2 = list4;
					list = list3;
					num = 4;
					continue;
				}
				break;
			}
			TraceRt.E0((364270979));
			goto IL_00c7;
		}

		public static void SetPreDodgeAttackColliders(this ColliderComponent self, ColliderInfo Collider)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_000b;
			}
			goto IL_0023;
			IL_0023:
			num = 3;
			goto IL_000b;
			IL_000b:
			List<ColliderInfo> list = default;
			ColliderInfo colliderInfo = default;
			while (true)
			{
				List<ColliderInfo> list2;
				ColliderInfo colliderInfo2;
				switch (num)
				{
				case 0:
					list2 = list;
					colliderInfo2 = colliderInfo;
					TraceRt.WS((ExprUtility.Xor((1410258199), (1381077027))));
					goto IL_00a7;
				case 3:
					ColliderSystem.ResetPreDodgeAttackColliders((ColliderComponent)(self));
					list2 = self.PreDodgeAttackColliders;
					colliderInfo2 = Collider;
					if (TraceRt.On)
					{
						colliderInfo = colliderInfo2;
						list = list2;
						num = 0;
						continue;
					}
					goto IL_00a7;
				case 1:
					{
						list.Add(colliderInfo);
						return;
					}
					IL_00a7:
					colliderInfo = colliderInfo2;
					list = list2;
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Multiply((-937967597), (543692528))));
			goto IL_0023;
		}

		public static void SetPreDodgeAttackColliders(this ColliderComponent self, List<ColliderInfo> Colliders)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_000b;
			}
			goto IL_0053;
			IL_0053:
			num = 5;
			goto IL_000b;
			IL_000b:
			ColliderComponent colliderComponent2 = default;
			int num3 = default;
			List<ColliderInfo> list2 = default;
			List<ColliderInfo> list = default;
			while (true)
			{
				ColliderComponent colliderComponent;
				int num2;
				List<ColliderInfo> list3;
				List<ColliderInfo> list4;
				switch (num)
				{
				case 2:
					colliderComponent = colliderComponent2;
					num2 = TraceRt.WI((num3), (ExprUtility.Add((-1225764978), (1740464407))));
					goto IL_00eb;
				case 3:
					colliderComponent2.bHoldPreDodgeAttackColliders = (byte)num3 != 0;
					list3 = self.PreDodgeAttackColliders;
					list4 = Colliders;
					if (TraceRt.On)
					{
						list2 = list4;
						list = list3;
						num = 0;
						continue;
					}
					goto IL_0106;
				case 0:
					list3 = list;
					list4 = list2;
					TraceRt.WS((0x4D3CD110 ^ 1422873127));
					goto IL_0106;
				case 5:
					ColliderSystem.ResetPreDodgeAttackColliders((ColliderComponent)(self));
					colliderComponent = self;
					num2 = 1;
					if (TraceRt.On)
					{
						num3 = num2;
						colliderComponent2 = colliderComponent;
						num = 2;
						continue;
					}
					goto IL_00eb;
				case 4:
					{
						list.AddRange(list2);
						return;
					}
					IL_00eb:
					num3 = num2;
					colliderComponent2 = colliderComponent;
					num = 3;
					continue;
					IL_0106:
					list2 = list4;
					list = list3;
					num = 4;
					continue;
				}
				break;
			}
			TraceRt.E0((35715402));
			goto IL_0053;
		}

		public static void SetAttackColliders(this ColliderComponent self, ColliderInfo Collider)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_004a;
			IL_004a:
			num = 1;
			goto IL_0008;
			IL_0008:
			List<ColliderInfo> list = default;
			ColliderInfo colliderInfo = default;
			while (true)
			{
				List<ColliderInfo> list2;
				ColliderInfo colliderInfo2;
				switch (num)
				{
				case 0:
					list2 = list;
					colliderInfo2 = colliderInfo;
					TraceRt.WS((ExprUtility.Xor((-1476969942), (-1514527541))));
					goto IL_00a4;
				case 1:
					ColliderSystem.ResetAttackColliders((ColliderComponent)(self));
					list2 = self.AttackColliders;
					colliderInfo2 = Collider;
					if (TraceRt.On)
					{
						colliderInfo = colliderInfo2;
						list = list2;
						num = 0;
						continue;
					}
					goto IL_00a4;
				case 3:
					{
						list.Add(colliderInfo);
						ColliderSystem.NotifyAttackColliderActivated((ColliderComponent)(self));
						return;
					}
					IL_00a4:
					colliderInfo = colliderInfo2;
					list = list2;
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Add((2052240891), (-1788798339))));
			goto IL_004a;
		}

		public static void SetAttackColliders(this ColliderComponent self, List<ColliderInfo> Colliders)
		{
			int num;
			if (TraceRt.On)
			{
				num = 6;
				goto IL_000b;
			}
			goto IL_00a0;
			IL_00a0:
			num = 3;
			goto IL_000b;
			IL_000b:
			List<ColliderInfo> list3 = default;
			List<ColliderInfo> list = default;
			ColliderComponent colliderComponent2 = default;
			int num3 = default;
			while (true)
			{
				List<ColliderInfo> list4;
				List<ColliderInfo> list2;
				ColliderComponent colliderComponent;
				int num2;
				switch (num)
				{
				case 0:
					list3.AddRange(list);
					if (Colliders.Count > 0)
					{
						num = 2;
						continue;
					}
					return;
				case 4:
					colliderComponent2.bHoldAttackColliders = (byte)num3 != 0;
					list4 = self.AttackColliders;
					list2 = Colliders;
					if (TraceRt.On)
					{
						list = list2;
						list3 = list4;
						num = 1;
						continue;
					}
					goto IL_0145;
				case 2:
					ColliderSystem.NotifyAttackColliderActivated((ColliderComponent)(self));
					return;
				case 5:
					colliderComponent = colliderComponent2;
					num2 = TraceRt.WI((num3), (488160053));
					goto IL_012a;
				case 1:
					list4 = list3;
					list2 = list;
					TraceRt.WS((307439636));
					goto IL_0145;
				case 3:
					{
						ColliderSystem.ResetAttackColliders((ColliderComponent)(self));
						colliderComponent = self;
						num2 = 1;
						if (TraceRt.On)
						{
							num3 = num2;
							colliderComponent2 = colliderComponent;
							num = 5;
							continue;
						}
						goto IL_012a;
					}
					IL_0145:
					list = list2;
					list3 = list4;
					num = 0;
					continue;
					IL_012a:
					num3 = num2;
					colliderComponent2 = colliderComponent;
					num = 4;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Xor((1894260389), (1912244119))));
			goto IL_00a0;
		}

		private static void NotifyAttackColliderActivated(this ColliderComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0038;
			IL_0038:
			num = 3;
			goto IL_0008;
			IL_0008:
			Unit unit = default;
			EventDispatcherComponent eventDispatcherComponent = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return;
				case 3:
					unit = ((Entity)(self)).GetParent<Unit>();
					if (unit != null)
					{
						num = 0;
						continue;
					}
					return;
				case 0:
				{
					EventDispatcherComponent eventDispatcherComponent2 = ((Entity)(unit)).GetComponent<EventDispatcherComponent>();
					if (eventDispatcherComponent2 == null)
					{
						eventDispatcherComponent = eventDispatcherComponent2;
						num = 2;
					}
					else
					{
						eventDispatcherComponent = eventDispatcherComponent2;
						num = 4;
					}
					continue;
				}
				case 4:
					((EventDispatcherComponent)(eventDispatcherComponent)).FireEvent((new Evt_AttackColliderActivated
					{
						Attacker = unit
					}));
					return;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Multiply((-787332123), (-339798646))));
			goto IL_0038;
		}

		public static void SetHurtColliders(this ColliderComponent self, ColliderInfo Collider)
		{
			int num;
			if (TraceRt.On)
			{
				num = 5;
				goto IL_0008;
			}
			goto IL_00a4;
			IL_00a4:
			num = 1;
			goto IL_0008;
			IL_0008:
			List<ColliderInfo> list4 = default;
			ColliderInfo colliderInfo = default;
			List<ColliderInfo> list = default;
			while (true)
			{
				List<ColliderInfo> list2;
				ColliderInfo colliderInfo2;
				List<ColliderInfo> list3;
				switch (num)
				{
				case 4:
					list4.Clear();
					list2 = self.HurtColliders;
					colliderInfo2 = Collider;
					if (TraceRt.On)
					{
						colliderInfo = colliderInfo2;
						list = list2;
						num = 2;
						continue;
					}
					goto IL_00d4;
				case 3:
					list3 = list4;
					TraceRt.WS((487687919));
					goto IL_00bb;
				case 1:
					list3 = self.HurtColliders;
					if (TraceRt.On)
					{
						list4 = list3;
						num = 3;
						continue;
					}
					goto IL_00bb;
				case 2:
					list2 = list;
					colliderInfo2 = colliderInfo;
					TraceRt.WS((401118992));
					goto IL_00d4;
				case 0:
					{
						list.Add(colliderInfo);
						return;
					}
					IL_00d4:
					colliderInfo = colliderInfo2;
					list = list2;
					num = 0;
					continue;
					IL_00bb:
					list4 = list3;
					num = 4;
					continue;
				}
				break;
			}
			TraceRt.E0((0x1AC6F830 ^ 89825127));
			goto IL_00a4;
		}

		public static void SetHurtColliders(this ColliderComponent self, List<ColliderInfo> Colliders)
		{
			int num;
			if (TraceRt.On)
			{
				num = 5;
				goto IL_000b;
			}
			goto IL_00bf;
			IL_00bf:
			num = 1;
			goto IL_000b;
			IL_000b:
			List<ColliderInfo> list4 = default;
			List<ColliderInfo> list = default;
			List<ColliderInfo> list2 = default;
			while (true)
			{
				List<ColliderInfo> list3;
				List<ColliderInfo> list5;
				List<ColliderInfo> list6;
				switch (num)
				{
				case 1:
					list3 = self.HurtColliders;
					if (TraceRt.On)
					{
						list4 = list3;
						num = 3;
						continue;
					}
					goto IL_00d6;
				case 4:
					list5 = list;
					list6 = list2;
					TraceRt.WS((486681335));
					goto IL_00ef;
				case 2:
					list4.Clear();
					list5 = self.HurtColliders;
					list6 = Colliders;
					if (TraceRt.On)
					{
						list2 = list6;
						list = list5;
						num = 4;
						continue;
					}
					goto IL_00ef;
				case 3:
					list3 = list4;
					TraceRt.WS((348497885));
					goto IL_00d6;
				case 0:
					{
						list.AddRange(list2);
						return;
					}
					IL_00d6:
					list4 = list3;
					num = 2;
					continue;
					IL_00ef:
					list2 = list6;
					list = list5;
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Add((883051776), (-376335417))));
			goto IL_00bf;
		}

		public static void GetHurtColliders(this ColliderComponent self, List<ColliderInfo> Colliders)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_0044;
			IL_0044:
			num = 4;
			goto IL_0008;
			IL_0008:
			List<ColliderInfo> list6 = default;
			List<ColliderInfo> list2 = default;
			List<ColliderInfo> list = default;
			while (true)
			{
				List<ColliderInfo> list3;
				List<ColliderInfo> list4;
				List<ColliderInfo> list5;
				switch (num)
				{
				case 0:
					list6.Clear();
					list3 = Colliders;
					list4 = self.HurtColliders;
					if (TraceRt.On)
					{
						list2 = list4;
						list = list3;
						num = 5;
						continue;
					}
					goto IL_00d8;
				case 4:
					list5 = Colliders;
					if (TraceRt.On)
					{
						list6 = list5;
						num = 3;
						continue;
					}
					goto IL_00bf;
				case 3:
					list5 = list6;
					TraceRt.WS((ExprUtility.Multiply((-1064234999), (-1226570793))));
					goto IL_00bf;
				case 5:
					list3 = list;
					list4 = list2;
					TraceRt.WS((314012002));
					goto IL_00d8;
				case 1:
					{
						list.AddRange(list2);
						return;
					}
					IL_00d8:
					list2 = list4;
					list = list3;
					num = 1;
					continue;
					IL_00bf:
					list6 = list5;
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E0((170660195));
			goto IL_0044;
		}

		public static void SetPerformAttackColliders(this ColliderComponent self, List<ColliderInfo> Colliders)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_0008;
			}
			goto IL_0042;
			IL_0042:
			num = 0;
			goto IL_0008;
			IL_0008:
			List<ColliderInfo> list2 = default;
			List<ColliderInfo> list = default;
			while (true)
			{
				List<ColliderInfo> list3;
				List<ColliderInfo> list4;
				switch (num)
				{
				case 0:
					ColliderSystem.ResetPerformAttackColliders((ColliderComponent)(self));
					list3 = self.PerformAttackColliders;
					list4 = Colliders;
					if (TraceRt.On)
					{
						list2 = list4;
						list = list3;
						num = 2;
						continue;
					}
					goto IL_0083;
				case 2:
					list3 = list;
					list4 = list2;
					TraceRt.WS((66953174));
					goto IL_0083;
				case 1:
					{
						list.AddRange(list2);
						return;
					}
					IL_0083:
					list2 = list4;
					list = list3;
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((4090793));
			goto IL_0042;
		}

		public static void SetAgainstCollider(this ColliderComponent self, FP range)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_000b;
			}
			goto IL_00e9;
			IL_00e9:
			num = 2;
			goto IL_000b;
			IL_000b:
			ColliderInfo colliderInfo = default;
			List<ColliderInfo> list = default;
			while (true)
			{
				List<ColliderInfo> list2;
				ColliderInfo colliderInfo2;
				switch (num)
				{
				case 2:
					ColliderSystem.ResetPerformAttackColliders((ColliderComponent)(self));
					((ColliderInfo)(self.AgainstCollider)).Center = (new TSVector((ExprUtility.Multiply((-1691519837), (0))), (ExprUtility.Multiply((-1691519837), (0))), range));
					list2 = self.PerformAttackColliders;
					colliderInfo2 = self.AgainstCollider;
					if (TraceRt.On)
					{
						colliderInfo = colliderInfo2;
						list = list2;
						num = 3;
						continue;
					}
					goto IL_0101;
				case 3:
					list2 = list;
					colliderInfo2 = colliderInfo;
					TraceRt.WS((160122065));
					goto IL_0101;
				case 0:
					{
						list.Add(colliderInfo);
						return;
					}
					IL_0101:
					colliderInfo = colliderInfo2;
					list = list2;
					num = 0;
					continue;
				}
				break;
			}
			int num2 = 0x3FC2D9F7 ^ 644429795;
			long serializedValue = range._serializedValue;
			TraceRt.E1((num2), ((int)(serializedValue ^ (serializedValue >> 32))));
			goto IL_00e9;
		}

		public static void SetFakeAttackColliders(this ColliderComponent self, List<ColliderInfo> Colliders)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_0008;
			}
			goto IL_0058;
			IL_0058:
			num = 0;
			goto IL_0008;
			IL_0008:
			List<ColliderInfo> list = default;
			List<ColliderInfo> list2 = default;
			while (true)
			{
				List<ColliderInfo> list3;
				List<ColliderInfo> list4;
				switch (num)
				{
				case 1:
					list3 = list;
					list4 = list2;
					TraceRt.WS((187969553));
					goto IL_0095;
				case 0:
					ColliderSystem.ResetFakeAttackColliders((ColliderComponent)(self));
					list3 = self.FakeAttackColliders;
					list4 = Colliders;
					if (TraceRt.On)
					{
						list2 = list4;
						list = list3;
						num = 1;
						continue;
					}
					goto IL_0095;
				case 2:
					{
						list.AddRange(list2);
						return;
					}
					IL_0095:
					list2 = list4;
					list = list3;
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Xor((350090092), (92106815))));
			goto IL_0058;
		}

		public static void ClearAttack(this ColliderComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0032;
			IL_0032:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				((ColliderComponent)(self)).ClearAttackColliders();
				((ColliderComponent)(self)).ClearPerformAttackColliders();
				((ColliderComponent)(self)).ClearPreDodgeAttackColliders();
				((ColliderComponent)(self)).ClearPreParryAttackColliders();
				((ColliderComponent)(self)).ClearFakeAttackColliders();
				return;
			}
			TraceRt.E0((480212875));
			goto IL_0032;
		}

		public static void Clear(this ColliderComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_000b;
			}
			goto IL_0141;
			IL_0141:
			num = 9;
			goto IL_000b;
			IL_000b:
			List<Unit> list = default;
			List<Unit> list8 = default;
			List<Unit> list3 = default;
			List<Unit> list5 = default;
			while (true)
			{
				List<Unit> list6;
				List<Unit> list2;
				List<Unit> list7;
				List<Unit> list4;
				switch (num)
				{
				case 7:
					list6 = list;
					TraceRt.WS((180532374));
					goto IL_01be;
				case 6:
					list8.Clear();
					list2 = ((ColliderComponent)(self)).DodgeAttackedEnemies;
					if (TraceRt.On)
					{
						list3 = list2;
						num = 4;
						continue;
					}
					goto IL_01a5;
				case 5:
					list3.Clear();
					list6 = ((ColliderComponent)(self)).FakeAttackedEnemies;
					if (TraceRt.On)
					{
						list = list6;
						num = 7;
						continue;
					}
					goto IL_01be;
				case 8:
					list7 = list8;
					TraceRt.WS((500543872));
					goto IL_018d;
				case 0:
					list5.Clear();
					list7 = ((ColliderComponent)(self)).ParryAttackedEnemies;
					if (TraceRt.On)
					{
						list8 = list7;
						num = 8;
						continue;
					}
					goto IL_018d;
				case 9:
					((ColliderComponent)(self)).SetHurtColliders((ColliderInfo)(self.tempHurtCollider));
					((ColliderComponent)(self)).ClearAttack();
					list4 = ((ColliderComponent)(self)).AttackedEnemies;
					if (TraceRt.On)
					{
						list5 = list4;
						num = 1;
						continue;
					}
					goto IL_0175;
				case 1:
					list4 = list5;
					TraceRt.WS((316711854));
					goto IL_0175;
				case 4:
					list2 = list3;
					TraceRt.WS((143957401));
					goto IL_01a5;
				case 3:
					{
						list.Clear();
						return;
					}
					IL_01be:
					list = list6;
					num = 3;
					continue;
					IL_0175:
					list5 = list4;
					num = 0;
					continue;
					IL_01a5:
					list3 = list2;
					num = 5;
					continue;
					IL_018d:
					list8 = list7;
					num = 6;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Multiply((1339900649), (-596632937))));
			goto IL_0141;
		}

		public unsafe static bool CanPerformAttack(this ColliderComponent self, Unit target)
		{
			int num;
			if (TraceRt.On)
			{
				num = 4;
				goto IL_000c;
			}
			goto IL_0074;
			IL_0074:
			num = 1;
			goto IL_000c;
			IL_000c:
			ColliderComponent colliderComponent = default;
			ColliderInfo current = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return (byte)(0) != 0;
				case 3:
					colliderComponent = ((Entity)(target)).GetComponent<ColliderComponent>();
					num = ((colliderComponent == null) ? 5 : 0);
					continue;
				case 5:
					return (byte)(0) != 0;
				case 1:
					num = (((ColliderComponent)(self)).ParryAttackedEnemies.Contains(target) ? 2 : 3);
					continue;
				case 0:
				{
					bool flag = (byte)(0) != 0;
					FP fP = (0);
					List<ColliderInfo>.Enumerator enumerator = colliderComponent.HurtColliders.GetEnumerator();
					try
					{
						while (true)
						{
							IL_0162:
							num = 0;
							while (true)
							{
								switch (num)
								{
								case 2:
									flag = (byte)(1) != 0;
									if ((((ColliderInfo)(current)).Size.z) > (fP))
									{
										num = 3;
										continue;
									}
									break;
								case 3:
									fP = ((ColliderInfo)(current)).Size.z;
									break;
								case 0:
									if (!enumerator.MoveNext())
									{
										goto end_IL_0109;
									}
									num = 1;
									continue;
								default:
									current = enumerator.Current;
									if (current.acceptPerform)
									{
										num = 2;
										continue;
									}
									break;
								}
								goto IL_0162;
								continue;
								end_IL_0109:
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
					switch (flag ? 1 : 0)
					{
					default:
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					case 1:
					{
						fP = (fP) / ((2));
						Unit unit = ((Entity)(self)).GetParent<Unit>();
						enumerator = self.PerformAttackColliders.GetEnumerator();
						try
						{
							while (true)
							{
								IL_0283:
								num = 0;
								while (true)
								{
									switch (num)
									{
									case 0:
										if (!enumerator.MoveNext())
										{
											goto end_IL_025d;
										}
										num = 1;
										continue;
									case 2:
										return (byte)(1) != 0;
									}
									ColliderInfo current2 = enumerator.Current;
									FP fP2 = (((((ColliderInfo)(current2)).Size.z) / ((2))) + (((ColliderInfo)(current2)).Center.z)) + (fP);
									TSVector tSVector = (((Unit)(unit)).Position) - (((Unit)(target)).Position);
									if ((((TSVector*)((nint)(&tSVector)))->magnitude2D) <= (fP2))
									{
										num = 2;
										continue;
									}
									goto IL_0283;
									continue;
									end_IL_025d:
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
							_ => (byte)ExprUtility.Multiply((-1691519837), (0)) != 0, 
						};
					}
					}
				}
				}
				break;
			}
			TraceRt.E0((ExprUtility.Add((2130427013), (-1714464883))));
			goto IL_0074;
		}

		public static bool CanPreParryAttack(this ColliderComponent self, Unit target)
		{
			int num;
			if (TraceRt.On)
			{
				num = 4;
				goto IL_000c;
			}
			goto IL_0087;
			IL_0087:
			num = 3;
			goto IL_000c;
			IL_000c:
			ColliderComponent colliderComponent = default;
			ColliderInfo current2 = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					return (byte)(0) != 0;
				case 2:
					colliderComponent = ((Entity)(target)).GetComponent<ColliderComponent>();
					num = ((colliderComponent == null) ? 5 : 0);
					continue;
				case 3:
					num = (((ColliderComponent)(self)).ParryAttackedEnemies.Contains(target) ? 1 : 2);
					continue;
				case 1:
					return (byte)(0) != 0;
				case 0:
				{
					Unit unit = ((Entity)(self)).GetParent<Unit>();
					List<ColliderInfo>.Enumerator enumerator = self.PreParryAttackColliders.GetEnumerator();
					try
					{
						while (true)
						{
							switch (0)
							{
							default:
							{
								if (!enumerator.MoveNext())
								{
									break;
								}
								switch (0)
								{
								}
								ColliderInfo current = enumerator.Current;
								List<ColliderInfo>.Enumerator enumerator2 = colliderComponent.HurtColliders.GetEnumerator();
								try
								{
									while (true)
									{
										IL_0167:
										num = 3;
										while (true)
										{
											switch (num)
											{
											case 1:
												return (byte)(0) != 0;
											case 0:
												break;
											default:
												current2 = enumerator2.Current;
												num = ((!current2.acceptParry) ? 1 : 0);
												continue;
											case 3:
												if (enumerator2.MoveNext())
												{
													num = 2;
													continue;
												}
												goto end_IL_0125;
											case 4:
												return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
											}
											if (ColliderSystem.Intersects((Unit)(unit), (ColliderInfo)(current), (Unit)(target), (ColliderInfo)(current2)))
											{
												num = 4;
												continue;
											}
											goto IL_0167;
											continue;
											end_IL_0125:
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
										((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
										break;
									}
								}
								continue;
							}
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
						_ => (byte)(0) != 0, 
					};
				}
				}
				break;
			}
			TraceRt.E0((498612996));
			goto IL_0087;
		}

		public static int CanPreDodgeAttack(this ColliderComponent self, Unit target, out ColliderInfo dodgeCollider)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_000c;
			}
			goto IL_0093;
			IL_0093:
			num = 3;
			goto IL_000c;
			IL_000c:
			ColliderComponent colliderComponent = default;
			ColliderInfo current2 = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					return ExprUtility.Xor((-2097817526), (-2097817525));
				case 3:
					dodgeCollider = null;
					num = (((ColliderComponent)(self)).DodgeAttackedEnemies.Contains(target) ? 5 : 4);
					continue;
				case 4:
					colliderComponent = ((Entity)(target)).GetComponent<ColliderComponent>();
					num = ((colliderComponent != null) ? 2 : 1);
					continue;
				case 1:
					return ExprUtility.Xor((-2097817526), (-2097817525));
				case 2:
				{
					Unit unit = ((Entity)(self)).GetParent<Unit>();
					List<ColliderInfo>.Enumerator enumerator = self.PreDodgeAttackColliders.GetEnumerator();
					try
					{
						while (true)
						{
							switch (0)
							{
							default:
							{
								if (!enumerator.MoveNext())
								{
									break;
								}
								switch (0)
								{
								}
								ColliderInfo current = enumerator.Current;
								List<ColliderInfo>.Enumerator enumerator2 = colliderComponent.HurtColliders.GetEnumerator();
								try
								{
									while (true)
									{
										IL_01dc:
										num = 1;
										while (true)
										{
											switch (num)
											{
											case 4:
												num = (current2.acceptDodge ? 3 : 0);
												continue;
											case 0:
												return 2;
											case 1:
												if (enumerator2.MoveNext())
												{
													num = 2;
													continue;
												}
												goto end_IL_0137;
											case 3:
												dodgeCollider = current;
												return ExprUtility.Multiply((-1691519837), (0));
											}
											current2 = enumerator2.Current;
											if (ColliderSystem.Intersects((Unit)(unit), (ColliderInfo)(current), (Unit)(target), (ColliderInfo)(current2)))
											{
												num = 4;
												continue;
											}
											goto IL_01dc;
											continue;
											end_IL_0137:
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
										((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
										break;
									}
								}
								continue;
							}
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
						_ => 1, 
					};
				}
				}
				break;
			}
			TraceRt.E0((169528604));
			goto IL_0093;
		}

		public unsafe static bool CanAttack(this ColliderComponent self, Unit target, out ColliderInfo attackCollider, out ColliderInfo hitCollider)
		{
			int num;
			if (TraceRt.On)
			{
				num = 4;
				goto IL_0009;
			}
			goto IL_002a;
			IL_002a:
			num = 0;
			goto IL_0009;
			IL_0009:
			ColliderComponent colliderComponent = default;
			List<ColliderInfo> list = default;
			ColliderInfo current2 = default;
			List<ColliderInfo> list2 = default;
			ColliderInfo colliderInfo = default;
			ColliderInfo current3 = default;
			TSVector tSVector3 = default;
			OBBClosestPoint.BoxFace boxFace = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return (byte)(0) != 0;
				case 0:
					attackCollider = null;
					hitCollider = null;
					num = ((!((ColliderComponent)(self)).AttackedEnemies.Contains(target)) ? 5 : 3);
					continue;
				case 3:
					return (byte)(0) != 0;
				case 5:
					colliderComponent = ((Entity)(target)).GetComponent<ColliderComponent>();
					num = ((colliderComponent == null) ? 1 : 2);
					continue;
				case 2:
				{
					List<ColliderInfo>.Enumerator enumerator = self.AttackColliders.GetEnumerator();
					try
					{
						while (true)
						{
							switch (0)
							{
							default:
							{
								if (!enumerator.MoveNext())
								{
									break;
								}
								switch (0)
								{
								}
								ColliderInfo current = enumerator.Current;
								PooledObject<List<ColliderInfo>> pooledObject = ListPool<ColliderInfo>.Get(out *(List<ColliderInfo>*)((UIntPtr)(&list)));
								try
								{
									switch (0)
									{
									}
									List<ColliderInfo>.Enumerator enumerator2 = colliderComponent.HurtColliders.GetEnumerator();
									try
									{
										while (true)
										{
											IL_021c:
											num = 0;
											while (true)
											{
												List<ColliderInfo> list3;
												ColliderInfo colliderInfo2;
												switch (num)
												{
												case 5:
													if (ColliderSystem.Intersects((Unit)(((Entity)(self)).GetParent<Unit>()), (ColliderInfo)(current), (Unit)(target), (ColliderInfo)(current2)))
													{
														num = 1;
														continue;
													}
													break;
												case 4:
													list3 = list2;
													colliderInfo2 = colliderInfo;
													TraceRt.WS((ExprUtility.Xor((411634166), (536693851))));
													goto IL_024f;
												case 1:
													list3 = list;
													colliderInfo2 = current2;
													if (TraceRt.On)
													{
														colliderInfo = colliderInfo2;
														list2 = list3;
														num = 4;
														continue;
													}
													goto IL_024f;
												case 0:
													if (!enumerator2.MoveNext())
													{
														goto end_IL_0143;
													}
													num = 2;
													continue;
												case 3:
													return (byte)(0) != 0;
												default:
													current2 = enumerator2.Current;
													num = (current2.acceptAttack ? 5 : 3);
													continue;
												case 6:
													{
														list2.Add(colliderInfo);
														break;
													}
													IL_024f:
													colliderInfo = colliderInfo2;
													list2 = list3;
													num = 6;
													continue;
												}
												goto IL_021c;
												continue;
												end_IL_0143:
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
											((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
											break;
										}
									}
									num = 3;
									while (true)
									{
										switch (num)
										{
										case 1:
											attackCollider = current;
											hitCollider = list[0];
											return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
										case 0:
											num = ((list.Count == ExprUtility.Xor((-2097817526), (-2097817525))) ? 1 : 2);
											continue;
										default:
											if (list.Count > ExprUtility.Multiply((-1691519837), (0)))
											{
												num = 0;
												continue;
											}
											break;
										case 2:
										{
											Unit unit = ((Entity)(self)).GetParent<Unit>();
											TSVector tSVector = ((((Unit)(unit)).Position) + ((((Unit)(unit)).Rotation) * (((ColliderInfo)(current)).Center))) + (((((Unit)(unit)).Rotation) * (((ColliderInfo)(current)).Rotation)) * (current.attackPoint));
											TSVector tSVector2 = TSVector.zero;
											enumerator2 = list.GetEnumerator();
											try
											{
												while (true)
												{
													IL_049d:
													num = 1;
													while (true)
													{
														switch (num)
														{
														default:
															current3 = enumerator2.Current;
															tSVector3 = OBBClosestPoint.ClosestPointOnSurface((((Unit)(target)).Position), (((Unit)(target)).Rotation), (((ColliderInfo)(current3)).Center), (((ColliderInfo)(current3)).Rotation), (((ColliderInfo)(current3)).Size), (tSVector), out *(OBBClosestPoint.BoxFace*)((UIntPtr)(&boxFace)));
															if (hitCollider != null)
															{
																num = 0;
																continue;
															}
															goto IL_04a9;
														case 3:
															tSVector2 = tSVector3;
															hitCollider = current3;
															break;
														case 0:
															if (!(TSVector.Distance((tSVector3), (tSVector))) < (TSVector.Distance((tSVector2), (tSVector))))
															{
																break;
															}
															goto IL_04a9;
														case 1:
															{
																if (enumerator2.MoveNext())
																{
																	num = 2;
																	continue;
																}
																goto end_IL_03e0;
															}
															IL_04a9:
															num = 3;
															continue;
														}
														goto IL_049d;
														continue;
														end_IL_03e0:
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
													((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
													break;
												}
											}
											break;
										}
										}
										break;
									}
									num = 0;
									while (true)
									{
										switch (num)
										{
										default:
											if (hitCollider != null)
											{
												goto IL_0529;
											}
											break;
										case 1:
											attackCollider = current;
											return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
										}
										break;
										IL_0529:
										num = 1;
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
								continue;
							}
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
						_ => (byte)ExprUtility.Multiply((-1691519837), (0)) != 0, 
					};
				}
				}
				break;
			}
			TraceRt.E0((24426303));
			goto IL_002a;
		}

		public static bool CanFakeAttack(this ColliderComponent self, Unit target)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_000c;
			}
			goto IL_002d;
			IL_002d:
			num = 2;
			goto IL_000c;
			IL_000c:
			ColliderComponent colliderComponent = default;
			ColliderInfo current2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num = (((ColliderComponent)(self)).FakeAttackedEnemies.Contains(target) ? 4 : 3);
					continue;
				case 5:
					return (byte)(0) != 0;
				case 3:
					colliderComponent = ((Entity)(target)).GetComponent<ColliderComponent>();
					num = ((colliderComponent != null) ? 1 : 5);
					continue;
				case 4:
					return (byte)(0) != 0;
				case 1:
				{
					List<ColliderInfo>.Enumerator enumerator = self.FakeAttackColliders.GetEnumerator();
					try
					{
						while (true)
						{
							switch (0)
							{
							default:
							{
								if (!enumerator.MoveNext())
								{
									break;
								}
								switch (0)
								{
								}
								ColliderInfo current = enumerator.Current;
								List<ColliderInfo>.Enumerator enumerator2 = colliderComponent.HurtColliders.GetEnumerator();
								try
								{
									while (true)
									{
										IL_0132:
										num = 4;
										while (true)
										{
											switch (num)
											{
											case 4:
												if (!enumerator2.MoveNext())
												{
													goto end_IL_0115;
												}
												num = 0;
												continue;
											default:
												current2 = enumerator2.Current;
												num = (current2.acceptFakeAttack ? 2 : 3);
												continue;
											case 2:
												break;
											case 3:
												return (byte)(0) != 0;
											case 1:
												return (byte)(1) != 0;
											}
											if (ColliderSystem.Intersects((Unit)(((Entity)(self)).GetParent<Unit>()), (ColliderInfo)(current), (Unit)(target), (ColliderInfo)(current2)))
											{
												num = 1;
												continue;
											}
											goto IL_0132;
											continue;
											end_IL_0115:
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
										((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
										break;
									}
								}
								continue;
							}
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
						_ => (byte)(0) != 0, 
					};
				}
				}
				break;
			}
			TraceRt.E0((190881524));
			goto IL_002d;
		}

		public static bool Intersects(Unit unit1, ColliderInfo collider1, Unit unit2, ColliderInfo collider2)
		{
						goto __obf_state_7_default;
			__obf_state_7_default:
				if (!(((ColliderInfo)(collider1)).Size) == (TSVector.zero))
				{
					goto __obf_state_7_1;
				}
				goto IL_0053;
			__obf_state_7_1:
				if ((((ColliderInfo)(collider2)).Size) == (TSVector.zero))
				{
					goto IL_0053;
				}
				goto __obf_state_7_0;
			__obf_state_7_5:
				return (byte)(0) != 0;
			__obf_state_7_2:
				if (collider2.colliderType == EColliderType.Box)
				{
					goto __obf_state_7_4;
				}
				goto IL_0098;
			__obf_state_7_0:
				if (collider1.colliderType == EColliderType.Box)
				{
					goto __obf_state_7_2;
				}
				goto IL_0098;
			__obf_state_7_4:
				{
					FP x = ((Unit)(unit1)).LocalScale.x;
					FP x2 = ((Unit)(unit2)).LocalScale.x;
					OBB oBB = OBB.Create(((((Unit)(unit1)).Position) + (((((Unit)(unit1)).Rotation) * (((ColliderInfo)(collider1)).Center)) * (x))), (((((Unit)(unit1)).Rotation) * (((ColliderInfo)(collider1)).Rotation)) * (TSQuaternion.identity)), ((((ColliderInfo)(collider1)).Size) * (x)));
					OBB oBB2 = OBB.Create(((((Unit)(unit2)).Position) + (((((Unit)(unit2)).Rotation) * (((ColliderInfo)(collider2)).Center)) * (x2))), (((((Unit)(unit2)).Rotation) * (((ColliderInfo)(collider2)).Rotation)) * (TSQuaternion.identity)), ((((ColliderInfo)(collider2)).Size) * (x2)));
					return (oBB).Intersects((oBB2));
				}
			__obf_state_7_6:
				{
					return (byte)(0) != 0;
				}
			IL_0053:
				goto __obf_state_7_5;
			IL_0098:
				goto __obf_state_7_6;


		}

		public static void SetColliderIgnore(this ColliderComponent self, EColliderKey type, bool ignore)
		{
		}
	}
}
