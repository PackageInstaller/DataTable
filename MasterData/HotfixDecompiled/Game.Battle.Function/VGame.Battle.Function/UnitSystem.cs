namespace VGame.Battle.Function
{
	[FriendOf(typeof(Unit))]
	public static class UnitSystem
	{
		public class UnitPreDisposeSystem : PreDisposeSystem<Unit>
		{
			protected override void PreDispose(Unit self)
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
					((Unit)(self)).ClearChangeDefOverride();
					return;
				}
				TraceRt.E0((265354633));
				goto IL_0029;
			}
		}

		public class UnitAwakeSystem : AwakeSystem<Unit, int>
		{
			protected override void Awake(Unit self, int configId)
			{
				int num;
				if (TraceRt.On)
				{
					num = 0;
					goto IL_0008;
				}
				goto IL_003b;
				IL_003b:
				num = 1;
				goto IL_0008;
				IL_0008:
				switch (num)
				{
				case 1:
					((Unit)(self)).ConfigId = (configId);
					return;
				}
				TraceRt.E1((535446448), (configId));
				goto IL_003b;
			}
		}

		public class UnitDestroySystem : DestroySystem<Unit>
		{
			protected override void Destroy(Unit self)
			{
				int num;
				if (TraceRt.On)
				{
					num = 1;
					goto IL_0008;
				}
				goto IL_0031;
				IL_0031:
				num = 0;
				goto IL_0008;
				IL_0008:
				switch (num)
				{
				case 0:
					((Unit)(self)).EmitViewDeleting();
					return;
				}
				TraceRt.E0((43892027));
				goto IL_0031;
			}
		}

		public static bool GetAgainstWinPriority(this Unit self)
		{
			int num;
			if (self != null)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0035;
			IL_0035:
			num = 2;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 0:
					return ((Unit)(self)).AgainstWinPriority;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
				if (((Entity)(self)).IsDisposed)
				{
					break;
				}
				num = 0;
			}
			goto IL_0035;
		}

		public static void SetAgainstWinPriority(this Unit self, bool enabled)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_006e;
			IL_006e:
			num = 2;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 0:
					if (((Entity)(self)).IsDisposed)
					{
						return;
					}
					num = 3;
					continue;
				case 2:
					if (self != null)
					{
						num = 0;
						continue;
					}
					return;
				case 3:
					((Unit)(self)).AgainstWinPriority = ((enabled ? ((byte)1) : ((byte)0))) != 0;
					return;
				}
				break;
			}
			TraceRt.E1((230827373), (enabled ? 1 : 0));
			goto IL_006e;
		}

		public static bool IsEffectSuppressed(this Unit self)
		{
			int num;
			if (self != null)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_003f;
			IL_003f:
			num = 0;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 2:
					return ((Unit)(self)).EffectSuppressed;
				case 0:
					return (byte)(0) != 0;
				}
				if (((Entity)(self)).IsDisposed)
				{
					break;
				}
				num = 2;
			}
			goto IL_003f;
		}

		public static void SetEffectSuppressed(this Unit self, bool suppressed)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_000b;
			}
			goto IL_00ab;
			IL_00ab:
			num = 12;
			goto IL_000b;
			IL_000b:
			NumericComponent numericComponent9 = default;
			NumericComponent numericComponent10 = default;
			NumericComponent numericComponent3 = default;
			NumericComponent numericComponent8 = default;
			NumericComponent numericComponent6 = default;
			bool flag = default;
			int num2 = default;
			NumericComponent numericComponent5 = default;
			NumericComponent numericComponent = default;
			while (true)
			{
				NumericComponent numericComponent7;
				int num3;
				NumericComponent numericComponent2;
				switch (num)
				{
				case 6:
					numericComponent7 = numericComponent9;
					num3 = 0;
					goto IL_016e;
				case 1:
				{
					NumericComponent numericComponent12 = ((Entity)(self)).GetComponent<NumericComponent>();
					if (numericComponent12 == null)
					{
						numericComponent10 = numericComponent12;
						numericComponent9 = numericComponent12;
						num = 6;
					}
					else
					{
						numericComponent10 = numericComponent12;
						numericComponent9 = numericComponent12;
						num = 11;
					}
					continue;
				}
				case 8:
					numericComponent2 = numericComponent3;
					((NumericComponent)(numericComponent8)).RefreshAllTokenNumeric();
					goto IL_019b;
				case 4:
					if (((Unit)(self)).EffectSuppressed != suppressed)
					{
						num = 1;
						continue;
					}
					return;
				case 12:
					if (self != null)
					{
						num = 3;
						continue;
					}
					return;
				case 7:
				{
					NumericComponent numericComponent11 = numericComponent6;
					flag = (byte)num2 != 0;
					((Unit)(self)).EffectSuppressed = ((suppressed ? ((byte)1) : ((byte)0))) != 0;
					if (numericComponent11 == null)
					{
						numericComponent8 = numericComponent11;
						numericComponent3 = numericComponent11;
						num = 9;
					}
					else
					{
						numericComponent8 = numericComponent11;
						numericComponent3 = numericComponent11;
						num = 8;
					}
					continue;
				}
				case 5:
					return;
				case 11:
					numericComponent7 = numericComponent9;
					num3 = (((NumericComponent)(numericComponent10)).IsTokenBuffEffectSuppressed() ? 1 : 0);
					goto IL_016e;
				case 0:
				{
					NumericComponent numericComponent4 = numericComponent5;
					if (numericComponent4 == null)
					{
						numericComponent = numericComponent4;
						num = 5;
					}
					else
					{
						numericComponent = numericComponent4;
						num = 10;
					}
					continue;
				}
				case 9:
					numericComponent2 = numericComponent3;
					goto IL_019b;
				case 3:
					if (!((Entity)(self)).IsDisposed)
					{
						num = 4;
						continue;
					}
					return;
				case 10:
					{
						((NumericComponent)(numericComponent)).RefreshTokenBuffEffectFactor(((flag ? ((byte)1) : ((byte)0))) != 0);
						return;
					}
					IL_016e:
					num2 = num3;
					numericComponent6 = numericComponent7;
					num = 7;
					continue;
					IL_019b:
					numericComponent5 = numericComponent2;
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E1((ExprUtility.Multiply((840423491), (445983955))), (suppressed ? 1 : 0));
			goto IL_00ab;
		}

		public static int GetChangeDefOverrideId(this Unit self)
		{
			int num;
			if (self != null)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_0040;
			IL_0040:
			num = 1;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 1:
					return 0;
				case 0:
					return ((Unit)(self)).ChangeDefOverrideId;
				}
				if (!((Entity)(self)).IsDisposed)
				{
					num = 0;
					continue;
				}
				break;
			}
			goto IL_0040;
		}

		public static void SetChangeDefOverride(this Unit self, int changeId)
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
			switch (num)
			{
			case 0:
				((Unit)(self)).ChangeDefOverrideId = (changeId);
				return;
			}
			TraceRt.E1((496895811), (changeId));
			goto IL_0020;
		}

		public static void ClearChangeDefOverride(this Unit self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0074;
			IL_0074:
			num = 4;
			goto IL_0008;
			IL_0008:
			EventDispatcherComponent eventDispatcherComponent = default;
			while (true)
			{
				switch (num)
				{
				case 0:
				{
					((Unit)(self)).ChangeDefOverrideId = (0);
					EventDispatcherComponent eventDispatcherComponent2 = ((Entity)(self)).GetComponent<EventDispatcherComponent>();
					if (eventDispatcherComponent2 == null)
					{
						eventDispatcherComponent = eventDispatcherComponent2;
						num = 2;
					}
					else
					{
						eventDispatcherComponent = eventDispatcherComponent2;
						num = 3;
					}
					continue;
				}
				case 4:
					if (((Unit)(self)).ChangeDefOverrideId != 0)
					{
						num = 0;
						continue;
					}
					return;
				case 2:
					return;
				case 3:
					((EventDispatcherComponent)(eventDispatcherComponent)).FireLogicLocalEvent((default));
					return;
				}
				break;
			}
			TraceRt.E0((9055381));
			goto IL_0074;
		}

		public static T GetConfig<T>(this Unit self) where T : CUnit
		{
			if (TraceRt.On)
			{
				TraceRt.E0((433183224));
			}
			return ((Unit)(self)).Config as T;
		}

		public static int SearchEntity(this Unit self, string identifier, List<Unit> results, bool includeChild = true)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0033;
			IL_0033:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
			{
				int num2 = 0;
				Dictionary<long, Entity>.ValueCollection.Enumerator enumerator = ((Entity)(self)).Children.Values.GetEnumerator();
				try
				{
					Unit unit2 = default;
					List<Unit> list2 = default;
					Unit unit3 = default;
					while (true)
					{
						num = 3;
						while (true)
						{
							List<Unit> list;
							Unit unit;
							switch (num)
							{
							case 4:
								if (!(((Unit)(unit2)).Identifier == identifier))
								{
									num = 2;
									continue;
								}
								goto IL_0141;
							case 0:
								list2.Add(unit3);
								num2 = ExprUtility.Add((num2), (1));
								goto IL_00b1;
							case 7:
								list = list2;
								unit = unit3;
								TraceRt.WS((0x520DE888 ^ 1609762439));
								goto IL_0194;
							case 3:
								if (enumerator.MoveNext())
								{
									num = 5;
									continue;
								}
								return num2;
							case 2:
								if (!string.IsNullOrEmpty(identifier))
								{
									goto IL_00b1;
								}
								goto IL_0141;
							case 6:
								num2 += ((Unit)(unit2)).SearchEntity((string)(identifier), (List<Unit>)(results), ((includeChild ? ((byte)1) : ((byte)0))) != 0);
								break;
							default:
								unit2 = enumerator.Current as Unit;
								if (unit2 != null)
								{
									num = 4;
									continue;
								}
								break;
							case 1:
								{
									list = results;
									unit = unit2;
									if (TraceRt.On)
									{
										unit3 = unit;
										list2 = list;
										num = 7;
										continue;
									}
									goto IL_0194;
								}
								IL_00b1:
								if (includeChild)
								{
									num = 6;
									continue;
								}
								break;
								IL_0141:
								num = 1;
								continue;
								IL_0194:
								unit3 = unit;
								list2 = list;
								num = 0;
								continue;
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
			TraceRt.E1((299752372), (includeChild ? 1 : 0));
			goto IL_0033;
		}

		public static IEnumerable<Unit> IterUnit(this Unit self, string identifier = null, EEntityType entityType = EEntityType.None)
		{
			return EnumerableComponent<Entity, Unit>.Create((IEnumerable<Entity>)(((Entity)(self)).Children.Values), (EnumerableComponent<Entity, Unit>.CheckHandler)((EnumerableComponent<Entity, Unit>.CheckHandler)((Unit entity) =>
			{
				int num = ((entity == null) ? 7 : 0);
				Unit unit = default;
				while (true)
				{
					switch (num)
					{
					case 6:
						if (entityType != EEntityType.None)
						{
							num = 2;
							break;
						}
						goto IL_0060;
					case 7:
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					case 5:
						return (byte)(1) != 0;
					case 2:
						if (((Unit)(unit)).Type != entityType)
						{
							goto IL_003e;
						}
						goto IL_0060;
					case 1:
						if (string.IsNullOrEmpty(identifier))
						{
							goto IL_0036;
						}
						goto IL_003e;
					default:
						unit = entity;
						num = 6;
						break;
					case 3:
						if (!(((Unit)(unit)).Identifier == identifier))
						{
							num = 1;
							break;
						}
						goto IL_0036;
					case 4:
						{
							return (byte)(0) != 0;
						}
						IL_0060:
						num = 3;
						break;
						IL_0036:
						num = 5;
						break;
						IL_003e:
						num = 4;
						break;
					}
				}
			})), (EnumerableComponent<Entity, Unit>.ConvertHandler)(null));
		}

		public unsafe static int SearchEntityInRange(this Unit self, TSVector searchCenter, float range, List<Unit> results, bool includeChild = true)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0009;
			}
			goto IL_0041;
			IL_0041:
			num = 1;
			goto IL_0009;
			IL_0009:
			switch (num)
			{
			case 1:
			{
				int num2 = ExprUtility.Multiply((-1691519837), (0));
				Dictionary<long, Entity>.ValueCollection.Enumerator enumerator = ((Entity)(self)).Children.Values.GetEnumerator();
				try
				{
					Unit unit = default;
					Unit unit2 = default;
					List<Unit> list = default;
					while (true)
					{
						num = 3;
						while (true)
						{
							List<Unit> list2;
							Unit unit3;
							switch (num)
							{
							case 6:
								list2 = results;
								unit3 = unit;
								if (TraceRt.On)
								{
									unit2 = unit3;
									list = list2;
									num = 5;
									continue;
								}
								goto IL_01b0;
							case 4:
								list.Add(unit2);
								num2 += ExprUtility.Xor((-2097817526), (-2097817525));
								goto IL_00ee;
							case 1:
								num2 += ((Unit)(unit)).SearchEntityInRange((searchCenter), (range), (List<Unit>)(results), ((includeChild ? ((byte)1) : ((byte)0))) != 0);
								break;
							case 2:
							{
								TSVector tSVector = (((Unit)(unit)).Position) - (searchCenter);
								if ((((TSVector*)((nint)(&tSVector)))->sqrMagnitude) <= ((FP)(range * range)))
								{
									num = 6;
									continue;
								}
								goto IL_00ee;
							}
							case 3:
								if (enumerator.MoveNext())
								{
									num = 0;
									continue;
								}
								return num2;
							case 5:
								list2 = list;
								unit3 = unit2;
								TraceRt.WS((389701400));
								goto IL_01b0;
							default:
								{
									unit = enumerator.Current as Unit;
									if (unit != null)
									{
										num = 2;
										continue;
									}
									break;
								}
								IL_00ee:
								if (includeChild)
								{
									num = 1;
									continue;
								}
								break;
								IL_01b0:
								unit2 = unit3;
								list = list2;
								num = 4;
								continue;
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
			TraceRt.E2((139795152), ((int)range), (includeChild ? 1 : 0));
			goto IL_0041;
		}

		public static void GetRelativeEntity(this Entity entity, EOwnerType ownerType, bool isEnemy, List<Entity> lst)
		{
			int num;
			if (TraceRt.On)
			{
				num = 10;
				goto IL_000b;
			}
			goto IL_02f3;
			IL_02f3:
			num = 14;
			goto IL_000b;
			IL_000b:
			List<Entity> list2 = default;
			object obj2 = default;
			TeamEntity teamEntity = default;
			List<Entity> list5 = default;
			int num2 = default;
			List<Entity> list14 = default;
			Unit unit = default;
			List<Unit> list8 = default;
			List<Unit> list9 = default;
			List<Entity> list10 = default;
			Entity entity6 = default;
			List<Entity> list16 = default;
			object obj6 = default;
			List<Entity> list13 = default;
			Entity entity5 = default;
			List<Entity> list17 = default;
			object obj5 = default;
			List<Entity> list4 = default;
			Entity entity3 = default;
			while (true)
			{
				object obj4;
				List<Entity> list11;
				object obj3;
				List<Entity> list6;
				List<Unit> list7;
				List<Entity> list18;
				Entity entity7;
				List<Entity> list;
				object obj;
				List<Entity> list15;
				Unit unit2;
				List<Entity> list12;
				Entity entity4;
				List<Entity> list3;
				Entity entity2;
				switch (num)
				{
				case 6:
					list2.Add((Entity)obj2);
					return;
				case 13:
					obj4 = ((TeamEntity)(teamEntity)).TeamMember;
					goto IL_0375;
				case 17:
					list11 = list5;
					obj3 = ((TeamEntity)(teamEntity)).GetCurMainMember();
					goto IL_0432;
				case 2:
					num2 = 0;
					goto IL_0244;
				case 23:
					list14.Add(unit);
					num2 += 1;
					goto IL_0244;
				case 9:
					list6 = lst;
					list7 = list8;
					if (TraceRt.On)
					{
						list9 = list7;
						list10 = list6;
						num = 24;
						continue;
					}
					goto IL_03eb;
				case 3:
					list18 = lst;
					entity7 = ((Entity)(entity)).GetRelativeEntity((((byte)(0))) != 0, ((isEnemy ? ((byte)1) : ((byte)0))) != 0);
					if (TraceRt.On)
					{
						entity6 = entity7;
						list16 = list18;
						num = 1;
						continue;
					}
					goto IL_0391;
				case 1:
					list18 = list16;
					entity7 = entity6;
					TraceRt.WS((393972195));
					goto IL_0391;
				case 11:
					list8 = (List<Unit>)obj6;
					switch (ownerType)
					{
					default:
						return;
					case EOwnerType.AllMember:
						if (list8 != null)
						{
							num = 2;
							break;
						}
						return;
					case EOwnerType.Character:
						num = 3;
						break;
					case EOwnerType.Team:
						num = 15;
						break;
					case EOwnerType.Main:
						num = 7;
						break;
					case EOwnerType.OtherMember:
						if (list8 != null)
						{
							num = 9;
							break;
						}
						return;
					}
					continue;
				case 25:
					list13.Remove(entity5);
					return;
				case 19:
					list = list17;
					obj = obj5;
					if (TraceRt.On)
					{
						obj2 = obj;
						list2 = list;
						num = 21;
						continue;
					}
					goto IL_0450;
				case 22:
					if (num2 >= list8.Count)
					{
						return;
					}
					num = 0;
					continue;
				case 5:
					list16.Add(entity6);
					return;
				case 14:
					teamEntity = ((Entity)(entity)).GetRelativeEntity((((byte)(1))) != 0, ((isEnemy ? ((byte)1) : ((byte)0))) != 0) as TeamEntity;
					if (teamEntity == null)
					{
						obj4 = null;
						goto IL_0375;
					}
					num = 13;
					continue;
				case 8:
					list15 = list14;
					unit2 = unit;
					TraceRt.WS((37240923));
					goto IL_03cd;
				case 0:
					list15 = lst;
					unit2 = list8[num2];
					if (TraceRt.On)
					{
						unit = unit2;
						list14 = list15;
						num = 8;
						continue;
					}
					goto IL_03cd;
				case 20:
					list12 = list13;
					entity4 = entity5;
					TraceRt.WS((186385737));
					goto IL_0409;
				case 4:
					list4.Add(entity3);
					return;
				case 15:
					list3 = lst;
					entity2 = ((Entity)(entity)).GetRelativeEntity((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, ((isEnemy ? ((byte)1) : ((byte)0))) != 0);
					if (TraceRt.On)
					{
						entity3 = entity2;
						list4 = list3;
						num = 12;
						continue;
					}
					goto IL_03af;
				case 18:
					list10.AddRange(list9);
					list12 = lst;
					entity4 = ((Entity)(entity)).GetRelativeEntity((((byte)(0))) != 0, ((isEnemy ? ((byte)1) : ((byte)0))) != 0);
					if (TraceRt.On)
					{
						entity5 = entity4;
						list13 = list12;
						num = 20;
						continue;
					}
					goto IL_0409;
				case 24:
					list6 = list10;
					list7 = list9;
					TraceRt.WS((300971710));
					goto IL_03eb;
				case 16:
					list11 = list5;
					obj3 = null;
					goto IL_0432;
				case 7:
					if (teamEntity == null)
					{
						list5 = lst;
						num = 16;
					}
					else
					{
						list5 = lst;
						num = 17;
					}
					continue;
				case 12:
					list3 = list4;
					entity2 = entity3;
					TraceRt.WS((436586332));
					goto IL_03af;
				case 21:
					{
						list = list2;
						obj = obj2;
						TraceRt.WS((353702094));
						goto IL_0450;
					}
					IL_03eb:
					list9 = list7;
					list10 = list6;
					num = 18;
					continue;
					IL_03af:
					entity3 = entity2;
					list4 = list3;
					num = 4;
					continue;
					IL_0409:
					entity5 = entity4;
					list13 = list12;
					num = 25;
					continue;
					IL_03cd:
					unit = unit2;
					list14 = list15;
					num = 23;
					continue;
					IL_0244:
					num = 22;
					continue;
					IL_0432:
					obj5 = obj3;
					list17 = list11;
					num = 19;
					continue;
					IL_0450:
					obj2 = obj;
					list2 = list;
					num = 6;
					continue;
					IL_0375:
					obj6 = obj4;
					num = 11;
					continue;
					IL_0391:
					entity6 = entity7;
					list16 = list18;
					num = 5;
					continue;
				}
				break;
			}
			TraceRt.E1((90382501), (isEnemy ? 1 : 0));
			goto IL_02f3;
		}

		public static BattleComponent GetBattleComponent(this Entity entity)
		{
			return ((Entity)(((Entity)(entity)).CurrentScene())).GetComponent<BattleComponent>();
		}

		public static BattleScriptComponent GetBattleScriptComponent(this Entity entity)
		{
			int num = 0;
			Scene scene = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return null;
				case 1:
					return ((Entity)(scene)).GetComponent<BattleScriptComponent>();
				}
				Scene scene2 = ((Entity)(entity)).CurrentScene();
				if (scene2 == null)
				{
					scene = scene2;
					num = 2;
				}
				else
				{
					scene = scene2;
					num = 1;
				}
			}
		}

		[LogTrackIgnore]
		public static string GetDisplayName(this Entity entity)
		{
			int num = 3;
			TeamEntity teamEntity = default;
			Unit unit = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return ZString.Format((string)("Team-{0}"), (((TeamEntity)(teamEntity)).TeamId));
				case 0:
					return ((Unit)(unit)).Name();
				case 1:
					return ZString.Format((string)("Entity-{0}"), (((Entity)(entity)).Id));
				}
				teamEntity = entity as TeamEntity;
				unit = entity as Unit;
				if (unit != null)
				{
					num = 0;
				}
				else
				{
					num = ((teamEntity == null) ? 1 : 2);
				}
			}
		}

		[LogTrackIgnore]
		public static Entity GetRelativeEntity(this Entity entity, bool isTeam, bool isEnemy)
		{
			TeamEntity teamEntity = default;
			Unit unit = default;
			object obj2 = default;
			while (true)
			{
				int num;
				if (entity != null)
				{
					num = 7;
					goto IL_000b;
				}
				goto IL_0131;
				IL_000b:
				while (true)
				{
					switch (num)
					{
					case 4:
						break;
					case 6:
						goto IL_0060;
					case 10:
						goto IL_006e;
					case 2:
						goto IL_007d;
					default:
						goto end_IL_000b;
					case 0:
						goto IL_00d8;
					case 8:
						goto IL_010f;
					case 5:
						goto IL_014f;
					case 9:
						goto IL_0171;
					case 3:
						goto IL_01a3;
					case 7:
						goto IL_01b9;
					}
					teamEntity = entity as TeamEntity;
					unit = entity as Unit;
					if (unit != null)
					{
						num = 6;
						continue;
					}
					goto IL_00e5;
					IL_01b9:
					if (!(entity is TeamEntity))
					{
						num = 0;
						continue;
					}
					goto IL_0131;
					IL_008f:
					if (!isTeam)
					{
						return unit;
					}
					return teamEntity;
					IL_01a3:
					unit = ((TeamEntity)(teamEntity)).GetCurMainMember();
					goto IL_0139;
					IL_0171:
					teamEntity = ((BattleScriptComponent)(((Entity)(((Entity)(unit)).Domain)).GetComponent<BattleScriptComponent>())).GetOtherTeam((TeamEntity)(teamEntity));
					unit = ((TeamEntity)(teamEntity)).GetCurMainMember();
					goto IL_008f;
					IL_014f:
					object obj = ((TeamComponent)(((Entity)(((Entity)(unit)).Domain)).GetComponent<TeamComponent>())).GetTeamByUnit((Unit)(unit));
					goto IL_01df;
					IL_010f:
					if (((Unit)(entity as Unit)).Type == (EEntityType)(4))
					{
						goto end_IL_00f0;
					}
					goto IL_0144;
					IL_00d8:
					if (entity is Unit)
					{
						goto IL_0131;
					}
					num = 1;
					continue;
					IL_01df:
					obj2 = obj;
					num = 2;
					continue;
					IL_007d:
					teamEntity = (TeamEntity)obj2;
					goto IL_01b1;
					IL_006e:
					if (entity is Unit)
					{
						num = 8;
						continue;
					}
					goto IL_0144;
					IL_0139:
					if (isEnemy)
					{
						num = 9;
						continue;
					}
					goto IL_008f;
					IL_0144:
					num = 4;
					continue;
					IL_0060:
					unit = ((Unit)(unit)).RootUnit;
					goto IL_00e5;
					IL_00e5:
					if (teamEntity != null)
					{
						goto IL_01b1;
					}
					if (unit != null)
					{
						num = 5;
						continue;
					}
					obj = null;
					goto IL_01df;
					IL_01b1:
					if (unit == null)
					{
						num = 3;
						continue;
					}
					goto IL_0139;
					continue;
					end_IL_000b:
					break;
				}
				entity = ((Entity)(entity)).Parent;
				continue;
				IL_0131:
				if (entity == null)
				{
					break;
				}
				num = 10;
				goto IL_000b;
				continue;
				end_IL_00f0:
				break;
			}
			return entity;
		}

		[LogTrackIgnore]
		public static int LogicIdOrZero(this Entity entity)
		{
			int num = 2;
			Unit unit = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return 0;
				case 1:
					return ((Unit)(unit)).LogicId;
				}
				unit = entity as Unit;
				num = ((unit == null) ? 0 : 1);
			}
		}

		[LogTrackIgnore]
		public static int BelongTeamId(this Entity entity)
		{
			int num = 6;
			Unit unit2 = default;
			Unit unit = default;
			TeamEntity teamEntity = default;
			while (true)
			{
				Unit unit3;
				switch (num)
				{
				case 7:
					unit3 = ((Unit)(unit2)).RootUnit;
					if (unit3 == null)
					{
						unit = unit3;
						num = 1;
						break;
					}
					goto IL_00f6;
				case 1:
					unit3 = unit2;
					goto IL_00f6;
				case 0:
					return ExprUtility.Multiply((-1691519837), (0));
				default:
					teamEntity = entity as TeamEntity;
					num = ((teamEntity != null) ? 3 : 2);
					break;
				case 4:
					if (((Unit)(unit2)).Type == (EEntityType)ExprUtility.Add((2018297415), (-2018297411)))
					{
						goto IL_00c9;
					}
					num = 7;
					break;
				case 2:
					unit2 = entity as Unit;
					if (unit2 != null)
					{
						num = 4;
						break;
					}
					goto IL_00c9;
				case 3:
					return ((TeamEntity)(teamEntity)).TeamId;
				case 5:
					{
						return ((Unit)(unit)).Group;
					}
					IL_00c9:
					num = 0;
					break;
					IL_00f6:
					unit = unit3;
					num = 5;
					break;
				}
			}
		}

		[LogTrackIgnore]
		public static string Name(this Unit unit)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 1:
					return ((CUnit)(((Unit)(unit)).Config)).Name;
				case 0:
				{
					CCharacter cCharacter = ((Unit)(unit)).Config as CCharacter;
					return ZString.Format((string)("{0}-{1}"), (((Unit)(unit)).Group), (string)(((CUnit)(cCharacter)).Name));
				}
				case 3:
					return ((CUnit)(((Unit)(unit)).Config)).Name;
				}
				EEntityType eEntityType = ((Unit)(unit)).Type;
				switch (eEntityType - (1))
				{
				case EEntityType.VTuber:
					num = 3;
					break;
				case EEntityType.Puppet:
					return "导演";
				case EEntityType.None:
					num = 0;
					break;
				case EEntityType.BattleItem:
					num = 1;
					break;
				default:
					return string.Empty;
				}
			}
		}

		public static void NotifyNumericConsumed(this Entity owner, ENumericId numericId, FP amount)
		{
			int num;
			if (TraceRt.On)
			{
				num = 12;
				goto IL_000b;
			}
			goto IL_00cf;
			IL_00cf:
			num = 7;
			goto IL_000b;
			IL_000b:
			object obj10 = default;
			object obj6 = default;
			ClientSceneManagerComponent clientSceneManagerComponent = default;
			object obj4 = default;
			object obj = default;
			object obj3 = default;
			while (true)
			{
				object obj5;
				object obj7;
				object obj2;
				switch (num)
				{
				case 10:
				{
					object obj9 = obj10;
					if (obj9 == null)
					{
						obj6 = obj9;
						num = 9;
					}
					else
					{
						obj6 = obj9;
						num = 0;
					}
					continue;
				}
				case 7:
					if (owner != null && numericId != ENumericId.None)
					{
						num = 5;
						continue;
					}
					return;
				case 5:
					if ((amount) <= (FP.Zero))
					{
						return;
					}
					num = 2;
					continue;
				case 0:
					obj5 = ((Entity)(obj6)).GetComponent<EventDispatcherComponent>();
					goto IL_0182;
				case 13:
					obj7 = null;
					goto IL_015c;
				case 1:
					obj2 = ((Entity)(owner)).RootDispatcher();
					goto IL_019c;
				case 2:
				{
					ClientSceneManagerComponent instance = ClientSceneManagerComponent.Instance;
					if (instance == null)
					{
						clientSceneManagerComponent = instance;
						num = 13;
					}
					else
					{
						clientSceneManagerComponent = instance;
						num = 8;
					}
					continue;
				}
				case 3:
				{
					object obj8 = obj4;
					if (obj8 == null)
					{
						obj = obj8;
						num = 11;
					}
					else
					{
						obj = obj8;
						num = 4;
					}
					continue;
				}
				case 9:
					obj5 = null;
					goto IL_0182;
				case 8:
					obj7 = ((ClientSceneManagerComponent)(clientSceneManagerComponent)).Get((((Entity)(owner)).DomainZone()));
					goto IL_015c;
				case 6:
					obj2 = obj3;
					if (obj2 == null)
					{
						obj4 = obj2;
						num = 1;
						continue;
					}
					goto IL_019c;
				case 11:
					return;
				case 4:
					{
						((EventDispatcherComponent)(obj)).FireLogicLocalEvent((new Evt_NumericConsumed
						{
							Owner = owner,
							NumericId = numericId,
							Amount = amount
						}));
						return;
					}
					IL_0182:
					obj3 = obj5;
					num = 6;
					continue;
					IL_019c:
					obj4 = obj2;
					num = 3;
					continue;
					IL_015c:
					obj10 = obj7;
					num = 10;
					continue;
				}
				break;
			}
			int num2 = 64172765;
			long serializedValue = amount._serializedValue;
			TraceRt.E1((num2), ((int)(serializedValue ^ (serializedValue >> 32))));
			goto IL_00cf;
		}

		public static void FireBattlePoint(this Entity entity, Evt_PointEvent evt)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_0008;
			}
			goto IL_008f;
			IL_008f:
			num = 9;
			goto IL_0008;
			IL_0008:
			object obj6 = default;
			object obj7 = default;
			object obj = default;
			ClientSceneManagerComponent clientSceneManagerComponent = default;
			object obj4 = default;
			object obj3 = default;
			while (true)
			{
				object obj5;
				object obj8;
				object obj9;
				switch (num)
				{
				case 2:
					obj5 = obj6;
					if (obj5 == null)
					{
						obj7 = obj5;
						num = 1;
						continue;
					}
					goto IL_014f;
				case 8:
					obj8 = null;
					goto IL_0135;
				case 1:
					obj5 = ((Entity)(entity)).RootDispatcher();
					goto IL_014f;
				case 6:
					return;
				case 12:
				{
					object obj10 = obj7;
					if (obj10 == null)
					{
						obj = obj10;
						num = 6;
					}
					else
					{
						obj = obj10;
						num = 4;
					}
					continue;
				}
				case 5:
					obj9 = ((ClientSceneManagerComponent)(clientSceneManagerComponent)).Get((((Entity)(entity)).DomainZone()));
					goto IL_0111;
				case 11:
				{
					ClientSceneManagerComponent instance = ClientSceneManagerComponent.Instance;
					if (instance == null)
					{
						clientSceneManagerComponent = instance;
						num = 0;
					}
					else
					{
						clientSceneManagerComponent = instance;
						num = 5;
					}
					continue;
				}
				case 0:
					obj9 = null;
					goto IL_0111;
				case 9:
					if (entity == null)
					{
						return;
					}
					num = 11;
					continue;
				case 10:
					obj8 = ((Entity)(obj4)).GetComponent<EventDispatcherComponent>();
					goto IL_0135;
				case 7:
				{
					object obj2 = obj3;
					if (obj2 == null)
					{
						obj4 = obj2;
						num = 8;
					}
					else
					{
						obj4 = obj2;
						num = 10;
					}
					continue;
				}
				case 4:
					{
						((EventDispatcherComponent)(obj)).FireLogicAndViewEvent((evt));
						return;
					}
					IL_014f:
					obj7 = obj5;
					num = 12;
					continue;
					IL_0135:
					obj6 = obj8;
					num = 2;
					continue;
					IL_0111:
					obj3 = obj9;
					num = 7;
					continue;
				}
				break;
			}
			TraceRt.E0((107518158));
			goto IL_008f;
		}
	}
}
