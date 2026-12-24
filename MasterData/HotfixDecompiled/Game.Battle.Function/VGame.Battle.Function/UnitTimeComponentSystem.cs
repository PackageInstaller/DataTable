namespace VGame.Battle.Function
{
	[FriendOf(typeof(UnitTimeComponent))]
	public static class UnitTimeComponentSystem
	{
		[EntitySystem]
		public class VGame_Battle_Model_UnitTimeComponent_AwakeSystem : AwakeSystem<UnitTimeComponent>
		{
			protected override void Awake(UnitTimeComponent self)
			{
				UnitTimeComponentSystem.Awake((UnitTimeComponent)(self));
			}
		}

		[EntitySystem]
		public class VGame_Battle_Model_UnitTimeComponent_ResetSystem : ResetSystem<UnitTimeComponent>
		{
			protected override void Reset(UnitTimeComponent self)
			{
				UnitTimeComponentSystem.Reset((UnitTimeComponent)(self));
			}
		}

		[EntitySystem]
		private static void Awake(this UnitTimeComponent self)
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
				UnitTimeComponentSystem.Reset((UnitTimeComponent)(self));
				return;
			}
			TraceRt.E0((434961956));
			goto IL_003a;
		}

		[EntitySystem]
		private static void Reset(this UnitTimeComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0049;
			IL_0049:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				((UnitTimeComponent)(self)).ResetUnitClock();
				return;
			}
			TraceRt.E0((ExprUtility.Multiply((-381681189), (67317640))));
			goto IL_0049;
		}

		internal static void ResetUnitClock(this UnitTimeComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 5;
				goto IL_0008;
			}
			goto IL_008e;
			IL_008e:
			num = 0;
			goto IL_0008;
			IL_0008:
			BattleExecutionContext battleExecutionContext2 = default;
			BattleExecutionContext battleExecutionContext3 = default;
			UnitTimeComponent unitTimeComponent3 = default;
			UnitTimeComponent unitTimeComponent = default;
			FP fP = default;
			while (true)
			{
				BattleExecutionContext battleExecutionContext;
				UnitTimeComponent unitTimeComponent2;
				FP fP2;
				switch (num)
				{
				case 6:
					battleExecutionContext2 = battleExecutionContext3;
					if (battleExecutionContext2 == null)
					{
						unitTimeComponent3 = self;
						num = 4;
					}
					else
					{
						unitTimeComponent3 = self;
						num = 2;
					}
					continue;
				case 0:
					battleExecutionContext = ((Entity)(self)).BattleContext();
					if (battleExecutionContext == null)
					{
						battleExecutionContext3 = battleExecutionContext;
						num = 1;
						continue;
					}
					goto IL_00d2;
				case 2:
					unitTimeComponent2 = unitTimeComponent3;
					fP2 = FP.FromRaw((((BattleLogicClock)(((BattleClock)(((BattleExecutionContext)(battleExecutionContext2)).Clock)).Logic)).ElapsedRaw));
					goto IL_00f6;
				case 1:
					battleExecutionContext = BattleExecutionContext.Current;
					goto IL_00d2;
				case 4:
					unitTimeComponent2 = unitTimeComponent3;
					fP2 = ET.Game.FixedTime;
					goto IL_00f6;
				case 3:
					{
						((UnitTimeComponent)(unitTimeComponent)).FixedTime = (fP);
						return;
					}
					IL_00f6:
					fP = fP2;
					unitTimeComponent = unitTimeComponent2;
					num = 3;
					continue;
					IL_00d2:
					battleExecutionContext3 = battleExecutionContext;
					num = 6;
					continue;
				}
				break;
			}
			TraceRt.E0((92150328));
			goto IL_008e;
		}

		public static void EnterFrame(this UnitTimeComponent self, FP fixedDeltaTime)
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
				((UnitTimeComponent)(self)).FixedTime = ((((UnitTimeComponent)(self)).FixedTime) + (fixedDeltaTime));
				return;
			}
			int num2 = 291613785;
			long serializedValue = fixedDeltaTime._serializedValue;
			TraceRt.E1((num2), ((int)ExprUtility.Xor((serializedValue), (ExprUtility.ShiftRight((serializedValue), (32))))));
			goto IL_0059;
		}

		public static void ClearFreeze(this UnitTimeComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0009;
			}
			goto IL_0045;
			IL_0045:
			num = 2;
			goto IL_0009;
			IL_0009:
			PuppetOwnerComponent puppetOwnerComponent = default;
			PuppetInfo value = default;
			while (true)
			{
				switch (num)
				{
				case 2:
				{
					Unit unit = ((Entity)(self)).GetParent<Unit>();
					((Unit)(unit)).WillFreeze = (((byte)(0))) != 0;
					((Unit)(unit)).WillFreezeFrames = (0);
					puppetOwnerComponent = ((Entity)(unit)).GetComponent<PuppetOwnerComponent>();
					if (puppetOwnerComponent != null)
					{
						num = 1;
						continue;
					}
					return;
				}
				case 1:
					if (((PuppetOwnerComponent)(puppetOwnerComponent)).PuppetKeyList != null)
					{
						num = 3;
						continue;
					}
					return;
				case 3:
				{
					List<string>.Enumerator enumerator = ((PuppetOwnerComponent)(puppetOwnerComponent)).PuppetKeyList.GetEnumerator();
					try
					{
						while (true)
						{
							num = 0;
							while (true)
							{
								switch (num)
								{
								default:
								{
									string current = enumerator.Current;
									if (((PuppetOwnerComponent)(puppetOwnerComponent)).PuppetDic.TryGetValue(current, out value))
									{
										num = 2;
										continue;
									}
									break;
								}
								case 0:
									if (enumerator.MoveNext())
									{
										num = 1;
										continue;
									}
									return;
								case 2:
									((UnitTimeComponent)(((Entity)(value.puppet)).GetComponent<UnitTimeComponent>())).ClearFreeze();
									break;
								}
								break;
							}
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
				break;
			}
			TraceRt.E0((3934737));
			goto IL_0045;
		}

		public static void Freeze(this UnitTimeComponent self, int frames)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0009;
			}
			goto IL_00a9;
			IL_00a9:
			num = 4;
			goto IL_0009;
			IL_0009:
			PuppetOwnerComponent puppetOwnerComponent = default;
			PuppetInfo value = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					if (frames <= 0)
					{
						return;
					}
					num = 0;
					continue;
				case 0:
					if (((Unit)(((Entity)(self)).GetParent<Unit>())).Type == (EEntityType)2)
					{
						return;
					}
					num = 2;
					continue;
				case 3:
					if (((PuppetOwnerComponent)(puppetOwnerComponent)).PuppetKeyList != null)
					{
						num = 5;
						continue;
					}
					return;
				case 2:
				{
					Unit unit = ((Entity)(self)).GetParent<Unit>();
					((Unit)(unit)).WillFreeze = (((byte)(1))) != 0;
					((Unit)(unit)).WillFreezeFrames = (frames);
					puppetOwnerComponent = ((Entity)(unit)).GetComponent<PuppetOwnerComponent>();
					if (puppetOwnerComponent != null)
					{
						num = 3;
						continue;
					}
					return;
				}
				case 5:
				{
					List<string>.Enumerator enumerator = ((PuppetOwnerComponent)(puppetOwnerComponent)).PuppetKeyList.GetEnumerator();
					try
					{
						while (true)
						{
							num = 2;
							while (true)
							{
								switch (num)
								{
								default:
								{
									string current = enumerator.Current;
									if (((PuppetOwnerComponent)(puppetOwnerComponent)).PuppetDic.TryGetValue(current, out value))
									{
										num = 0;
										continue;
									}
									break;
								}
								case 2:
									if (!enumerator.MoveNext())
									{
										return;
									}
									num = 1;
									continue;
								case 0:
									((UnitTimeComponent)(((Entity)(value.puppet)).GetComponent<UnitTimeComponent>())).Freeze((frames));
									break;
								}
								break;
							}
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
				break;
			}
			TraceRt.E1((500521473), (frames));
			goto IL_00a9;
		}
	}
}
