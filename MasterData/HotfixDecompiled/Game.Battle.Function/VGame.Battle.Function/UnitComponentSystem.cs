namespace VGame.Battle.Function
{
	[FriendOf(typeof(UnitComponent))]
	public static class UnitComponentSystem
	{
		[EntitySystem]
		public class VGame_Battle_Model_UnitComponent_DestroySystem : DestroySystem<UnitComponent>
		{
			protected override void Destroy(UnitComponent self)
			{
				UnitComponentSystem.Destroy((UnitComponent)(self));
			}
		}

		[EntitySystem]
		private static void Destroy(this UnitComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 4;
				goto IL_0008;
			}
			goto IL_00da;
			IL_00da:
			num = 7;
			goto IL_0008;
			IL_0008:
			Dictionary<int, List<Unit>> dictionary6 = default;
			Dictionary<string, Stack<SkillGraph>> dictionary2 = default;
			Dictionary<Unit, int> dictionary7 = default;
			Dictionary<int, Stack<UniFSM>> dictionary = default;
			while (true)
			{
				Dictionary<int, List<Unit>> dictionary5;
				Dictionary<string, Stack<SkillGraph>> dictionary4;
				Dictionary<Unit, int> dictionary8;
				Dictionary<int, Stack<UniFSM>> dictionary3;
				switch (num)
				{
				case 8:
					dictionary5 = dictionary6;
					TraceRt.WS((30422550));
					goto IL_0149;
				case 1:
					dictionary4 = dictionary2;
					TraceRt.WS((293422544));
					goto IL_0179;
				case 0:
					dictionary6.Clear();
					dictionary8 = self.recycledLogicIds;
					if (TraceRt.On)
					{
						dictionary7 = dictionary8;
						num = 9;
						continue;
					}
					goto IL_0161;
				case 9:
					dictionary8 = dictionary7;
					TraceRt.WS((67166375));
					goto IL_0161;
				case 6:
					dictionary7.Clear();
					dictionary4 = ((UnitComponent)(self)).SkillCache;
					if (TraceRt.On)
					{
						dictionary2 = dictionary4;
						num = 1;
						continue;
					}
					goto IL_0179;
				case 7:
					((DeterministicDictionary<int, Unit>)(((UnitComponent)(self)).AllUnits)).Clear();
					dictionary5 = self.unitCache;
					if (TraceRt.On)
					{
						dictionary6 = dictionary5;
						num = 8;
						continue;
					}
					goto IL_0149;
				case 2:
					dictionary3 = dictionary;
					TraceRt.WS((263954465));
					goto IL_0192;
				case 5:
					dictionary2.Clear();
					dictionary3 = ((UnitComponent)(self)).FSMCache;
					if (TraceRt.On)
					{
						dictionary = dictionary3;
						num = 2;
						continue;
					}
					goto IL_0192;
				case 3:
					{
						dictionary.Clear();
						return;
					}
					IL_0192:
					dictionary = dictionary3;
					num = 3;
					continue;
					IL_0179:
					dictionary2 = dictionary4;
					num = 5;
					continue;
					IL_0149:
					dictionary6 = dictionary5;
					num = 0;
					continue;
					IL_0161:
					dictionary7 = dictionary8;
					num = 6;
					continue;
				}
				break;
			}
			TraceRt.E0((326370877));
			goto IL_00da;
		}

		public static Unit Add(this UnitComponent self, int configId)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_0008;
			}
			goto IL_0082;
			IL_0082:
			num = 0;
			goto IL_0008;
			IL_0008:
			Unit unit3 = default;
			int selfAddId = default;
			int num2 = default;
			UnitComponent unitComponent = default;
			Unit unit2 = default;
			while (true)
			{
				Unit unit4;
				UnitComponent unitComponent2;
				int num3;
				switch (num)
				{
				case 0:
					((Entity)(self)).AssertLogicDomain((string)("UnitComponent.Add"));
					unit3 = ((Entity)(self)).AddChild<Unit, int>((configId), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					unit4 = unit3;
					unitComponent2 = self;
					selfAddId = unitComponent2.selfAddId;
					num3 = selfAddId + (1);
					if (TraceRt.On)
					{
						num2 = num3;
						unitComponent = unitComponent2;
						unit2 = unit4;
						num = 1;
						continue;
					}
					goto IL_00cb;
				case 1:
					unit4 = unit2;
					unitComponent2 = unitComponent;
					num3 = TraceRt.WI((num2), (510302570));
					goto IL_00cb;
				case 2:
					{
						Unit unit = unit2;
						unitComponent.selfAddId = num2;
						((Unit)(unit)).LogicId = (selfAddId);
						((DeterministicDictionary<int, Unit>)(((UnitComponent)(self)).AllUnits)).Add((((Unit)(unit3)).LogicId), (Unit)(unit3));
						return unit3;
					}
					IL_00cb:
					num2 = num3;
					unitComponent = unitComponent2;
					unit2 = unit4;
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E1((329094413), (configId));
			goto IL_0082;
		}

		public unsafe static Unit Get(this UnitComponent self, int id)
		{
			Unit result = default;
			((DeterministicDictionary<int, Unit>)(((UnitComponent)(self)).AllUnits)).TryGetValue((id), out *(Unit*)((UIntPtr)(&result)));
			return result;
		}

		[LogTrackIgnore]
		public static List<Unit> GetActiveUnits(this UnitComponent self)
		{
			self.validUnits.Clear();
			UnitComponentSystem.CopyActiveUnits((UnitComponent)(self), (List<Unit>)(self.validUnits));
			return self.validUnits;
		}

		public unsafe static void GetAllUnits(this UnitComponent self, List<Unit> results)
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
				DeterministicDictionary<int, Unit>.Enumerator enumerator = ((UnitComponent)(self)).AllUnits.GetEnumerator();
				try
				{
					List<Unit> list2 = default;
					Unit unit2 = default;
					while (true)
					{
						num = 1;
						while (true)
						{
							List<Unit> list;
							Unit unit;
							switch (num)
							{
							case 0:
								list = list2;
								unit = unit2;
								TraceRt.WS((184086261));
								break;
							case 1:
								if (((DeterministicDictionary<int, Unit>.Enumerator*)((nint)(&enumerator)))->MoveNext())
								{
									num = 3;
									continue;
								}
								return;
							case 2:
								goto end_IL_005c;
							default:
							{
								KeyValuePair<int, Unit> keyValuePair = ((DeterministicDictionary<int, Unit>.Enumerator*)((nint)(&enumerator)))->Current;
								list = results;
								unit = keyValuePair.Value;
								if (TraceRt.On)
								{
									unit2 = unit;
									list2 = list;
									num = 0;
									continue;
								}
								break;
							}
							}
							unit2 = unit;
							list2 = list;
							num = 2;
							continue;
							end_IL_005c:
							break;
						}
						list2.Add(unit2);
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
			TraceRt.E0((527581172));
			goto IL_0021;
		}

		internal unsafe static void ResetOpeningUnitState(this UnitComponent self)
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
			{
				DeterministicDictionary<int, Unit>.Enumerator enumerator = ((UnitComponent)(self)).AllUnits.GetEnumerator();
				try
				{
					Unit value = default;
					NumericComponent numericComponent = default;
					VirtualInputComponent virtualInputComponent2 = default;
					UnitTimeComponent unitTimeComponent2 = default;
					while (true)
					{
						num = 5;
						while (true)
						{
							switch (num)
							{
							default:
								value = ((DeterministicDictionary<int, Unit>.Enumerator*)((nint)(&enumerator)))->Current.Value;
								if (((Unit)(value)).LogicId != 0)
								{
									num = 8;
									continue;
								}
								break;
							case 3:
							{
								NumericComponent numericComponent2 = ((Entity)(value)).GetComponent<NumericComponent>();
								if (numericComponent2 == null)
								{
									numericComponent = numericComponent2;
									num = 7;
								}
								else
								{
									numericComponent = numericComponent2;
									num = 6;
								}
								continue;
							}
							case 7:
								num = 11;
								continue;
							case 11:
							{
								VirtualInputComponent virtualInputComponent = ((Entity)(value)).GetComponent<VirtualInputComponent>();
								if (virtualInputComponent == null)
								{
									virtualInputComponent2 = virtualInputComponent;
									num = 1;
								}
								else
								{
									virtualInputComponent2 = virtualInputComponent;
									num = 0;
								}
								continue;
							}
							case 0:
								((VirtualInputComponent)(virtualInputComponent2)).ClearOpeningInputValues();
								break;
							case 4:
								((UnitTimeComponent)(unitTimeComponent2)).ResetUnitClock();
								goto case 10;
							case 9:
							{
								UnitTimeComponent unitTimeComponent = ((Entity)(value)).GetComponent<UnitTimeComponent>();
								if (unitTimeComponent == null)
								{
									unitTimeComponent2 = unitTimeComponent;
									num = 10;
								}
								else
								{
									unitTimeComponent2 = unitTimeComponent;
									num = 4;
								}
								continue;
							}
							case 8:
								if (!((Entity)(value)).IsDisposed)
								{
									num = 9;
									continue;
								}
								break;
							case 6:
								((NumericComponent)(numericComponent)).ResetOpeningRandomHistory();
								goto case 7;
							case 1:
								break;
							case 10:
								num = 3;
								continue;
							case 5:
								if (!((DeterministicDictionary<int, Unit>.Enumerator*)((nint)(&enumerator)))->MoveNext())
								{
									return;
								}
								num = 2;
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
			TraceRt.E0((447875623));
			goto IL_0029;
		}

		private unsafe static void CopyActiveUnits(UnitComponent self, List<Unit> results)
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
				DeterministicDictionary<int, Unit>.Enumerator enumerator = ((UnitComponent)(self)).AllUnits.GetEnumerator();
				try
				{
					Unit value = default;
					Unit unit = default;
					List<Unit> list = default;
					while (true)
					{
						num = 1;
						while (true)
						{
							List<Unit> list2;
							Unit unit2;
							switch (num)
							{
							default:
								value = ((DeterministicDictionary<int, Unit>.Enumerator*)((nint)(&enumerator)))->Current.Value;
								if (value != null)
								{
									num = 5;
									continue;
								}
								break;
							case 6:
								list2 = results;
								unit2 = value;
								if (TraceRt.On)
								{
									unit = unit2;
									list = list2;
									num = 0;
									continue;
								}
								goto IL_0135;
							case 5:
								if (!((Entity)(value)).IsDisposed)
								{
									num = 2;
									continue;
								}
								break;
							case 0:
								list2 = list;
								unit2 = unit;
								TraceRt.WS((383115986));
								goto IL_0135;
							case 1:
								if (((DeterministicDictionary<int, Unit>.Enumerator*)((nint)(&enumerator)))->MoveNext())
								{
									num = 3;
									continue;
								}
								return;
							case 2:
								if (!((Unit)(value)).Pause)
								{
									num = 6;
									continue;
								}
								break;
							case 4:
								{
									list.Add(unit);
									break;
								}
								IL_0135:
								unit = unit2;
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
			TraceRt.E0((89213140));
			goto IL_0029;
		}

		public unsafe static void Remove(this UnitComponent self, int id)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0025;
			IL_0025:
			num = 1;
			goto IL_0008;
			IL_0008:
			Unit unit = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					((Entity)(self)).AssertLogicDomain((string)("UnitComponent.Remove"));
					if (((DeterministicDictionary<int, Unit>)(((UnitComponent)(self)).AllUnits)).TryGetValue((id), out *(Unit*)((UIntPtr)(&unit))))
					{
						goto IL_0036;
					}
					return;
				case 2:
					((DeterministicDictionary<int, Unit>)(((UnitComponent)(self)).AllUnits)).Remove((id));
					((Entity)(self)).RemoveChild((((Entity)(unit)).Id));
					return;
				}
				break;
				IL_0036:
				num = 2;
			}
			TraceRt.E1((98068514), (id));
			goto IL_0025;
		}

		public static void GetUnitsByType(this UnitComponent self, EEntityType entityType, List<Unit> results)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0038;
			IL_0038:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
			{
				Dictionary<long, Entity>.ValueCollection.Enumerator enumerator = ((Entity)(self)).Children.Values.GetEnumerator();
				try
				{
					List<Unit> list2 = default;
					Unit unit2 = default;
					Unit unit3 = default;
					while (true)
					{
						num = 4;
						while (true)
						{
							List<Unit> list;
							Unit unit;
							switch (num)
							{
							case 1:
								list2.Add(unit2);
								break;
							case 4:
								if (!enumerator.MoveNext())
								{
									return;
								}
								num = 3;
								continue;
							case 0:
								list = results;
								unit = unit3;
								if (TraceRt.On)
								{
									unit2 = unit;
									list2 = list;
									num = 2;
									continue;
								}
								goto IL_0102;
							default:
								unit3 = enumerator.Current as Unit;
								if (((Unit)(unit3)).Type == entityType)
								{
									num = 0;
									continue;
								}
								break;
							case 2:
								{
									list = list2;
									unit = unit2;
									TraceRt.WS((164743443));
									goto IL_0102;
								}
								IL_0102:
								unit2 = unit;
								list2 = list;
								num = 1;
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
			TraceRt.E0((1341097938 ^ 0x4554CDFB));
			goto IL_0038;
		}

		public static void GetUnitsByConfigId(this UnitComponent self, int configId, List<Unit> results)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0038;
			IL_0038:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
			{
				Dictionary<long, Entity>.ValueCollection.Enumerator enumerator = ((Entity)(self)).Children.Values.GetEnumerator();
				try
				{
					Unit unit3 = default;
					List<Unit> list = default;
					Unit unit = default;
					while (true)
					{
						num = 0;
						while (true)
						{
							List<Unit> list2;
							Unit unit2;
							switch (num)
							{
							case 0:
								if (!enumerator.MoveNext())
								{
									return;
								}
								num = 4;
								continue;
							default:
								unit3 = enumerator.Current as Unit;
								if (((Unit)(unit3)).ConfigId == configId)
								{
									num = 1;
									continue;
								}
								break;
							case 2:
								list2 = list;
								unit2 = unit;
								TraceRt.WS((ExprUtility.Add((-520513553), (809755261))));
								goto IL_0112;
							case 1:
								list2 = results;
								unit2 = unit3;
								if (TraceRt.On)
								{
									unit = unit2;
									list = list2;
									num = 2;
									continue;
								}
								goto IL_0112;
							case 3:
								{
									list.Add(unit);
									break;
								}
								IL_0112:
								unit = unit2;
								list = list2;
								num = 3;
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
			TraceRt.E1((364406528), (configId));
			goto IL_0038;
		}

		public static void GetUnits(this UnitComponent self, List<Unit> res, EEntityType entityType = EEntityType.None, string identifier = null, bool includeChild = true)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0009;
			}
			goto IL_003c;
			IL_003c:
			num = 0;
			goto IL_0009;
			IL_0009:
			switch (num)
			{
			case 0:
			{
				Dictionary<long, Entity>.ValueCollection.Enumerator enumerator = ((Entity)(self)).Children.Values.GetEnumerator();
				try
				{
					Unit unit = default;
					List<Unit> list3 = default;
					Unit unit4 = default;
					List<Unit> list2 = default;
					Unit unit3 = default;
					while (true)
					{
						switch (0)
						{
						}
						if (!enumerator.MoveNext())
						{
							return;
						}
						num = 2;
						while (true)
						{
							List<Unit> list4;
							Unit unit5;
							switch (num)
							{
							case 7:
								if (((Unit)(unit)).Identifier == identifier)
								{
									goto IL_0097;
								}
								goto IL_00c4;
							case 3:
								if (!string.IsNullOrEmpty(identifier))
								{
									num = 7;
									continue;
								}
								goto IL_0097;
							default:
								unit = enumerator.Current as Unit;
								if (unit == null)
								{
									break;
								}
								if (entityType != EEntityType.None)
								{
									num = 0;
									continue;
								}
								goto IL_00cd;
							case 1:
								list4 = list3;
								unit5 = unit4;
								TraceRt.WS((ExprUtility.Xor((-232063452), (-196922513))));
								goto IL_017d;
							case 4:
								list4 = res;
								unit5 = unit;
								if (TraceRt.On)
								{
									unit4 = unit5;
									list3 = list4;
									num = 1;
									continue;
								}
								goto IL_017d;
							case 5:
								list3.Add(unit4);
								goto IL_00c4;
							case 0:
								if (((Unit)(unit)).Type != entityType)
								{
									goto IL_00c4;
								}
								goto IL_00cd;
							case 6:
								{
									using (IEnumerator<Unit> enumerator2 = ((Unit)(unit)).IterUnit((string)(identifier), (EEntityType)((int)entityType)).GetEnumerator())
									{
										while (true)
										{
											IL_01ff:
											num = 1;
											while (true)
											{
												List<Unit> list;
												Unit unit2;
												switch (num)
												{
												case 3:
													goto IL_01c2;
												case 0:
													list = list2;
													unit2 = unit3;
													TraceRt.WS((175431755));
													break;
												default:
												{
													Unit current = enumerator2.Current;
													list = res;
													unit2 = current;
													if (TraceRt.On)
													{
														unit3 = unit2;
														list2 = list;
														num = 0;
														continue;
													}
													break;
												}
												case 1:
													if (enumerator2.MoveNext())
													{
														num = 2;
														continue;
													}
													goto end_IL_01a9;
												}
												unit3 = unit2;
												list2 = list;
												num = 3;
												continue;
												IL_01c2:
												list2.Add(unit3);
												goto IL_01ff;
												continue;
												end_IL_01a9:
												break;
											}
											break;
										}
									}
									break;
								}
								IL_00c4:
								if (includeChild)
								{
									num = 6;
									continue;
								}
								break;
								IL_017d:
								unit4 = unit5;
								list3 = list4;
								num = 5;
								continue;
								IL_0097:
								num = 4;
								continue;
								IL_00cd:
								num = 3;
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
			TraceRt.E1((503306099), (includeChild ? 1 : 0));
			goto IL_003c;
		}

		public static IEnumerable<Unit> IterUnit(this UnitComponent self, EEntityType entityType = EEntityType.None, string identifier = null)
		{
			return EnumerableComponent<Entity, Unit>.Create((IEnumerable<Entity>)(((Entity)(self)).Children.Values), (EnumerableComponent<Entity, Unit>.CheckHandler)((EnumerableComponent<Entity, Unit>.CheckHandler)((Unit entity) =>
			{
				int num = ((entity != null) ? ((entity != null) ? 3 : 0) : 7);
				Unit unit = default;
				while (true)
				{
					switch (num)
					{
					case 5:
						if (((Unit)(unit)).Type == entityType)
						{
							goto IL_0068;
						}
						goto IL_0070;
					default:
						return (byte)(0) != 0;
					case 0:
						return (byte)(0) != 0;
					case 8:
						if (entityType != EEntityType.None)
						{
							num = 5;
							break;
						}
						goto IL_0068;
					case 3:
						unit = entity;
						num = 8;
						break;
					case 4:
						if (!(((Unit)(unit)).Identifier == identifier))
						{
							goto IL_0070;
						}
						goto IL_00af;
					case 6:
						return (byte)(1) != 0;
					case 2:
						if (!string.IsNullOrEmpty(identifier))
						{
							num = 4;
							break;
						}
						goto IL_00af;
					case 1:
						{
							return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
						}
						IL_0068:
						num = 2;
						break;
						IL_00af:
						num = 6;
						break;
						IL_0070:
						num = 1;
						break;
					}
				}
			})), (EnumerableComponent<Entity, Unit>.ConvertHandler)(null));
		}

		public static Unit GetFromCache(this UnitComponent self, int configId)
		{
			int num;
			if (TraceRt.On)
			{
				num = 11;
				goto IL_0009;
			}
			goto IL_0295;
			IL_0295:
			num = 6;
			goto IL_0009;
			IL_0009:
			Dictionary<Unit, int> dictionary2 = default;
			Unit unit6 = default;
			ref int reference2 = default;
			Unit unit = default;
			int num5 = default;
			List<Unit> value = default;
			int num2 = default;
			List<Unit> list = default;
			Unit unit3 = default;
			UnitComponent unitComponent2 = default;
			int num4 = default;
			int selfAddId = default;
			while (true)
			{
				Dictionary<Unit, int> dictionary;
				Unit unit5;
				ref int reference;
				List<Unit> list2;
				int num6;
				Unit unit2;
				UnitComponent unitComponent;
				int num3;
				switch (num)
				{
				case 8:
					dictionary = dictionary2;
					unit5 = unit6;
					reference = ref reference2;
					TraceRt.WS((2858507));
					goto IL_02de;
				case 13:
					((DeterministicDictionary<int, Unit>)(((UnitComponent)(self)).AllUnits)).Add((((Unit)(unit)).LogicId), (Unit)(unit));
					goto IL_01e6;
				case 10:
					((DeterministicDictionary<int, Unit>)(((UnitComponent)(self)).AllUnits)).ReplaceKey((num5), (((Unit)(unit)).LogicId));
					goto IL_01e6;
				case 2:
					if (((DeterministicDictionary<int, Unit>)(((UnitComponent)(self)).AllUnits)).ContainsKey((num5)))
					{
						num = 10;
						continue;
					}
					goto IL_01b0;
				case 6:
					((Entity)(self)).AssertLogicDomain((string)("UnitComponent.GetFromCache"));
					if (!self.unitCache.TryGetValue(configId, out value))
					{
						return null;
					}
					if (value != null)
					{
						num = 0;
						continue;
					}
					goto IL_02a6;
				case 9:
					if (dictionary2.Remove(unit6, out reference2))
					{
						num = 2;
						continue;
					}
					goto IL_01b0;
				case 5:
					UnitComponentSystem.ResetLogicComponents((Unit)(unit));
					((Unit)(unit)).EmitViewRekey((num5));
					((Unit)(unit)).EmitViewHide((((byte)(0))) != 0);
					list2 = value;
					num6 = 0;
					if (TraceRt.On)
					{
						num2 = num6;
						list = list2;
						num = 4;
						continue;
					}
					goto IL_0300;
				case 0:
					if (value.Count != 0)
					{
						num = 7;
						continue;
					}
					goto IL_02a6;
				case 4:
					list2 = list;
					num6 = num2;
					TraceRt.WS((2821255));
					goto IL_0300;
				case 12:
				{
					Unit unit4 = unit3;
					unitComponent2.selfAddId = num4;
					((Unit)(unit4)).LogicId = (selfAddId);
					dictionary = self.recycledLogicIds;
					unit5 = unit;
					reference = ref num5;
					if (TraceRt.On)
					{
						reference2 = ref reference;
						unit6 = unit5;
						dictionary2 = dictionary;
						num = 8;
						continue;
					}
					goto IL_02de;
				}
				case 7:
					unit = value[ExprUtility.Multiply((-1691519837), (0))];
					unit2 = unit;
					unitComponent = self;
					selfAddId = unitComponent.selfAddId;
					num3 = selfAddId + ExprUtility.Xor((-2097817526), (-2097817525));
					if (TraceRt.On)
					{
						num4 = num3;
						unitComponent2 = unitComponent;
						unit3 = unit2;
						num = 3;
						continue;
					}
					goto IL_02ba;
				case 3:
					unit2 = unit3;
					unitComponent = unitComponent2;
					num3 = TraceRt.WI((num4), (ExprUtility.Xor((1430252878), (1403993131))));
					goto IL_02ba;
				case 1:
					{
						list.RemoveAt(num2);
						((Unit)(unit)).ResetPauseFlag((((byte)(0))) != 0);
						return unit;
					}
					IL_02a6:
					return null;
					IL_02ba:
					num4 = num3;
					unitComponent2 = unitComponent;
					unit3 = unit2;
					num = 12;
					continue;
					IL_02de:
					reference2 = ref reference;
					unit6 = unit5;
					dictionary2 = dictionary;
					num = 9;
					continue;
					IL_01b0:
					num = 13;
					continue;
					IL_0300:
					num2 = num6;
					list = list2;
					num = 1;
					continue;
					IL_01e6:
					num = 5;
					continue;
				}
				break;
			}
			TraceRt.E1((182427098), (configId));
			goto IL_0295;
		}

		private unsafe static void ResetLogicComponents(Unit unit)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0009;
			}
			goto IL_002c;
			IL_002c:
			num = 0;
			goto IL_0009;
			IL_0009:
			switch (num)
			{
			case 0:
			{
				List<Entity> list = default;
				PooledObject<List<Entity>> pooledObject = ListPool<Entity>.Get(out *(List<Entity>*)((UIntPtr)(&list)));
				try
				{
					switch (0)
					{
					default:
					{
						Dictionary<Type, Entity>.ValueCollection.Enumerator enumerator = ((Entity)(unit)).Components.Values.GetEnumerator();
						try
						{
							Entity entity2 = default;
							List<Entity> list3 = default;
							while (true)
							{
								IL_00f3:
								num = 3;
								while (true)
								{
									List<Entity> list2;
									Entity entity;
									switch (num)
									{
									case 0:
										goto IL_00b1;
									default:
									{
										Entity current = enumerator.Current;
										list2 = list;
										entity = current;
										if (TraceRt.On)
										{
											entity2 = entity;
											list3 = list2;
											num = 1;
											continue;
										}
										break;
									}
									case 1:
										list2 = list3;
										entity = entity2;
										TraceRt.WS((ExprUtility.Xor((-2126561971), (-1935157289))));
										break;
									case 3:
										if (!enumerator.MoveNext())
										{
											goto end_IL_0096;
										}
										num = 2;
										continue;
									}
									entity2 = entity;
									list3 = list2;
									num = 0;
									continue;
									IL_00b1:
									list3.Add(entity2);
									goto IL_00f3;
									continue;
									end_IL_0096:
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
						num = 2;
						Entity entity3 = default;
						int num2 = default;
						while (true)
						{
							switch (num)
							{
							case 3:
								if (entity3 is IBattleLogicComponent)
								{
									num = 4;
									continue;
								}
								goto IL_01d1;
							default:
								num2 = 0;
								break;
							case 5:
								entity3 = list[num2];
								if (entity3 != null)
								{
									num = 1;
									continue;
								}
								goto IL_01d1;
							case 6:
								num2 += 1;
								break;
							case 1:
								if (!((Entity)(entity3)).IsDisposed)
								{
									num = 3;
									continue;
								}
								goto IL_01d1;
							case 0:
								if (num2 < list.Count)
								{
									num = 5;
									continue;
								}
								return;
							case 4:
								{
									((EventSystem)(Singleton<EventSystem>.Instance)).ResetInternal((Entity)(entity3));
									goto IL_01d1;
								}
								IL_01d1:
								num = 6;
								continue;
							}
							num = 0;
						}
					}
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
			}
			}
			TraceRt.E0((288639405));
			goto IL_002c;
		}

		public static void RecycleUnit(this UnitComponent self, int configId, Unit unit)
		{
			int num;
			if (TraceRt.On)
			{
				num = 9;
				goto IL_000b;
			}
			goto IL_01ee;
			IL_01ee:
			num = 4;
			goto IL_000b;
			IL_000b:
			Dictionary<Unit, int> dictionary2 = default;
			Unit unit4 = default;
			int num3 = default;
			List<Unit> value = default;
			List<Unit> list2 = default;
			int num4 = default;
			Dictionary<int, List<Unit>> dictionary3 = default;
			List<Unit> list = default;
			Unit unit2 = default;
			while (true)
			{
				Dictionary<Unit, int> dictionary;
				Unit unit3;
				int num2;
				Dictionary<int, List<Unit>> dictionary4;
				int num5;
				List<Unit> list3;
				List<Unit> list4;
				Unit unit5;
				switch (num)
				{
				case 0:
					dictionary2[unit4] = num3;
					goto IL_0159;
				case 1:
					dictionary = dictionary2;
					unit3 = unit4;
					num2 = num3;
					TraceRt.WS((208650657));
					goto IL_024e;
				case 2:
					value = new List<Unit>();
					dictionary4 = self.unitCache;
					num5 = configId;
					list3 = value;
					if (TraceRt.On)
					{
						list2 = list3;
						num4 = num5;
						dictionary3 = dictionary4;
						num = 11;
						continue;
					}
					goto IL_022e;
				case 11:
					dictionary4 = dictionary3;
					num5 = num4;
					list3 = list2;
					TraceRt.WS((447446737));
					goto IL_022e;
				case 6:
					dictionary3[num4] = list2;
					goto IL_0214;
				case 5:
					list4 = list;
					unit5 = unit2;
					TraceRt.WS((146984569));
					goto IL_026e;
				case 4:
					((Entity)(self)).AssertLogicDomain((string)("UnitComponent.RecycleUnit"));
					((Unit)(unit)).ClearChangeDefOverride();
					if (!self.unitCache.TryGetValue(configId, out value))
					{
						num = 2;
						continue;
					}
					goto IL_0214;
				case 8:
					((Unit)(unit)).EmitViewHide((((byte)(1))) != 0);
					((Unit)(unit)).ResetPauseFlag((((byte)(1))) != 0);
					if (((Unit)(unit)).LogicId != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0159;
				case 7:
					((Unit)(unit)).LogicId = (ExprUtility.Multiply((-1691519837), (0)));
					((Unit)(unit)).bSetLogicActive = (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0;
					list4 = value;
					unit5 = unit;
					if (TraceRt.On)
					{
						unit2 = unit5;
						list = list4;
						num = 5;
						continue;
					}
					goto IL_026e;
				case 3:
					dictionary = self.recycledLogicIds;
					unit3 = unit;
					num2 = ((Unit)(unit)).LogicId;
					if (TraceRt.On)
					{
						num3 = num2;
						unit4 = unit3;
						dictionary2 = dictionary;
						num = 1;
						continue;
					}
					goto IL_024e;
				case 10:
					{
						list.Add(unit2);
						return;
					}
					IL_022e:
					list2 = list3;
					num4 = num5;
					dictionary3 = dictionary4;
					num = 6;
					continue;
					IL_024e:
					num3 = num2;
					unit4 = unit3;
					dictionary2 = dictionary;
					num = 0;
					continue;
					IL_026e:
					unit2 = unit5;
					list = list4;
					num = 10;
					continue;
					IL_0214:
					num = 8;
					continue;
					IL_0159:
					num = 7;
					continue;
				}
				break;
			}
			TraceRt.E1((ExprUtility.Xor((717670391), (740938723))), (configId));
			goto IL_01ee;
		}

		public static void SetDmgType(this Unit unit, int dmgType, bool writeCostParams = true)
		{
			int num;
			if (TraceRt.On)
			{
				num = 20;
				goto IL_000c;
			}
			goto IL_01f5;
			IL_01f5:
			num = 7;
			goto IL_000c;
			IL_000c:
			List<Entity> list = default;
			Unit unit2 = default;
			Unit unit4 = default;
			List<Entity> list2 = default;
			object obj2 = default;
			Unit unit3 = default;
			TeamEntity teamEntity = default;
			Unit unit9 = default;
			Unit unit6 = default;
			List<Entity> list4 = default;
			CDamageDefine cDamageDefine = default;
			NumericComponent numericComponent = default;
			while (true)
			{
				List<Entity> list3;
				Unit unit5;
				Unit unit7;
				object obj;
				List<Entity> list5;
				Unit unit8;
				switch (num)
				{
				case 19:
					list3 = list;
					unit5 = unit2;
					if (TraceRt.On)
					{
						unit4 = unit5;
						list2 = list3;
						num = 15;
						continue;
					}
					goto IL_0372;
				case 17:
					unit2 = (Unit)obj2;
					if (unit2 != null)
					{
						num = 1;
						continue;
					}
					goto IL_0161;
				case 18:
					dmgType = ((Unit)(unit)).ConfigId;
					goto IL_01e9;
				case 0:
					writeCostParams = (byte)(0) != 0;
					goto IL_00af;
				case 15:
					list3 = list2;
					unit5 = unit4;
					TraceRt.WS((ExprUtility.Multiply((-757524587), (1516635386))));
					goto IL_0372;
				case 10:
				{
					TeamEntity teamEntity2 = ((Entity)(unit3)).获取队伍();
					if (teamEntity2 == null)
					{
						teamEntity = teamEntity2;
						num = 14;
					}
					else
					{
						teamEntity = teamEntity2;
						num = 8;
					}
					continue;
				}
				case 16:
					list = new List<Entity>();
					unit7 = ((Unit)(unit)).RootUnit;
					if (unit7 == null)
					{
						unit9 = unit7;
						num = 3;
						continue;
					}
					goto IL_030a;
				case 8:
					obj = ((TeamEntity)(teamEntity)).GetCurMainMember();
					goto IL_0354;
				case 6:
					unit3 = unit9;
					list5 = list;
					unit8 = unit3;
					if (TraceRt.On)
					{
						unit6 = unit8;
						list4 = list5;
						num = 12;
						continue;
					}
					goto IL_0328;
				case 12:
					list5 = list4;
					unit8 = unit6;
					TraceRt.WS((73840576));
					goto IL_0328;
				case 7:
					if (dmgType == -1)
					{
						return;
					}
					if (dmgType == 0)
					{
						num = 18;
						continue;
					}
					goto IL_01e9;
				case 14:
					obj = null;
					goto IL_0354;
				case 2:
					Log.LogBattleInfo((BattleLogTag)(23), (string)(ZString.Concat((string)("Damage Id 未配置："), (dmgType))));
					return;
				case 5:
					cDamageDefine = ((TbDamageDefine)(((Tables)(CfgManager.tables)).TbDamageDefine)).Get((dmgType), (0));
					goto IL_01a5;
				case 3:
					unit7 = unit;
					goto IL_030a;
				case 13:
					list4.Add(unit6);
					if (((Unit)(unit)).Type == (EEntityType)3)
					{
						num = 0;
						continue;
					}
					goto IL_00af;
				case 11:
				{
					int num2 = ((Unit)(unit)).Style;
					cDamageDefine = ((TbDamageDefine)(((Tables)(CfgManager.tables)).TbDamageDefine)).Get((dmgType), (num2));
					if (cDamageDefine == null)
					{
						num = 5;
						continue;
					}
					goto IL_01a5;
				}
				case 9:
					list2.Add(unit4);
					goto IL_0161;
				case 1:
					if (unit2 != unit3)
					{
						num = 19;
						continue;
					}
					goto IL_0161;
				case 4:
					{
						List<Entity>.Enumerator enumerator = list.GetEnumerator();
						try
						{
							while (true)
							{
								num = 0;
								while (true)
								{
									switch (num)
									{
									case 0:
										if (!enumerator.MoveNext())
										{
											return;
										}
										num = 1;
										continue;
									case 3:
										((NumericComponent)(numericComponent)).Set((ENumericId)(34), ((((CDamageDefine)(cDamageDefine)).Damage) / ((((CDamageDefine)(cDamageDefine)).DmgCnt))));
										if (writeCostParams)
										{
											num = 2;
											continue;
										}
										break;
									case 2:
										((NumericComponent)(numericComponent)).Set((ENumericId)(0x7C58273A ^ 2086152043), (((CDamageDefine)(cDamageDefine)).PPCost));
										((NumericComponent)(numericComponent)).Set((ENumericId)(101), (((CDamageDefine)(cDamageDefine)).ManaAdd));
										break;
									default:
										numericComponent = ((Entity)(enumerator.Current)).GetComponent<NumericComponent>();
										if (numericComponent != null)
										{
											num = 3;
											continue;
										}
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
					IL_0372:
					unit4 = unit5;
					list2 = list3;
					num = 9;
					continue;
					IL_0161:
					num = 4;
					continue;
					IL_01a5:
					num = ((cDamageDefine != null) ? 16 : 2);
					continue;
					IL_00af:
					if (writeCostParams)
					{
						num = 10;
						continue;
					}
					goto IL_0161;
					IL_01e9:
					num = 11;
					continue;
					IL_0328:
					unit6 = unit8;
					list4 = list5;
					num = 13;
					continue;
					IL_0354:
					obj2 = obj;
					num = 17;
					continue;
					IL_030a:
					unit9 = unit7;
					num = 6;
					continue;
				}
				break;
			}
			TraceRt.E2((410569358), (dmgType), (writeCostParams ? 1 : 0));
			goto IL_01f5;
		}
	}
}
