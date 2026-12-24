namespace VGame.Battle.Model
{
	[Serializable]
	[MemoryPackable(GenerateType.Object)]
	[FriendOf(typeof(TeamComponent))]
	[FriendOf(typeof(TeamEntity))]
	public class SerializableUnit : IActor, IEquatable<IActor>, ITransform, IMemoryPackable<SerializableUnit>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class SerializableUnitFormatter : MemoryPackFormatter<SerializableUnit>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref SerializableUnit value)
			{
				SerializableUnit.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref SerializableUnit value)
			{
				SerializableUnit.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("configId")]
		[MemoryPackOrder(0)]
		[MemoryPackInclude]
		internal int configId;

		private Unit _unit;

		private int logicId;

		private int parentLogicId;

		public int ConfigId
		{
			get
			{
				return configId;
			}
			set
			{
				int num;
				if (TraceRt.On)
				{
					num = 1;
					goto IL_0008;
				}
				goto IL_0035;
				IL_0035:
				num = 2;
				goto IL_0008;
				IL_0008:
				int num2 = default;
				SerializableUnit serializableUnit = default;
				while (true)
				{
					SerializableUnit serializableUnit2;
					int num3;
					switch (num)
					{
					case 2:
						serializableUnit2 = this;
						num3 = value;
						if (TraceRt.On)
						{
							num2 = num3;
							serializableUnit = serializableUnit2;
							num = 3;
							continue;
						}
						goto IL_0074;
					case 3:
						serializableUnit2 = serializableUnit;
						num3 = TraceRt.WI((num2), (462971767));
						goto IL_0074;
					case 0:
						{
							serializableUnit.configId = num2;
							return;
						}
						IL_0074:
						num2 = num3;
						serializableUnit = serializableUnit2;
						num = 0;
						continue;
					}
					break;
				}
				TraceRt.E1((515740554), (value));
				goto IL_0035;
			}
		}

		public IUniAgent Agent => ((SerializableUnit)(this)).Unit;

		public Unit Unit
		{
			get
			{
				return _unit;
			}
			set
			{
				int num;
				if (TraceRt.On)
				{
					num = 8;
					goto IL_000b;
				}
				goto IL_0183;
				IL_0183:
				num = 11;
				goto IL_000b;
				IL_000b:
				SerializableUnit serializableUnit3 = default;
				Unit unit = default;
				SerializableUnit serializableUnit5 = default;
				SerializableUnit serializableUnit = default;
				int num2 = default;
				SerializableUnit serializableUnit13 = default;
				int num11 = default;
				SerializableUnit serializableUnit9 = default;
				int num7 = default;
				SerializableUnit serializableUnit17 = default;
				SerializableUnit serializableUnit6 = default;
				int num5 = default;
				SerializableUnit serializableUnit16 = default;
				Unit unit3 = default;
				SerializableUnit serializableUnit14 = default;
				int num12 = default;
				SerializableUnit serializableUnit11 = default;
				int num9 = default;
				while (true)
				{
					SerializableUnit serializableUnit2;
					int num3;
					SerializableUnit serializableUnit4;
					int num4;
					SerializableUnit serializableUnit12;
					int num10;
					SerializableUnit serializableUnit8;
					int num6;
					SerializableUnit serializableUnit18;
					int num13;
					SerializableUnit serializableUnit10;
					int num8;
					SerializableUnit serializableUnit15;
					Unit unit2;
					SerializableUnit serializableUnit7;
					switch (num)
					{
					case 12:
						serializableUnit2 = serializableUnit3;
						num3 = ((Unit)(unit)).LogicId;
						goto IL_0324;
					case 0:
						serializableUnit4 = serializableUnit5;
						num4 = ((Unit)(value)).LogicId;
						goto IL_02d0;
					case 10:
						serializableUnit12 = serializableUnit;
						num10 = TraceRt.WI((num2), (ExprUtility.Add((-856459161), (1059189949))));
						goto IL_0342;
					case 9:
						serializableUnit12 = serializableUnit13;
						num10 = num11;
						if (TraceRt.On)
						{
							num2 = num10;
							serializableUnit = serializableUnit12;
							num = 10;
							continue;
						}
						goto IL_0342;
					case 5:
						serializableUnit8 = serializableUnit9;
						num6 = TraceRt.WI((num7), (735839564 ^ 0x27772F7F));
						goto IL_02a7;
					case 15:
						serializableUnit9.configId = num7;
						if (value != null)
						{
							serializableUnit5 = this;
							num = 0;
						}
						else
						{
							serializableUnit5 = this;
							num = 18;
						}
						continue;
					case 19:
						serializableUnit18 = serializableUnit17;
						num13 = 0;
						goto IL_0289;
					case 17:
						serializableUnit18 = serializableUnit17;
						num13 = ((Unit)(value)).ConfigId;
						goto IL_0289;
					case 3:
						serializableUnit10 = serializableUnit6;
						num8 = TraceRt.WI((num5), (ExprUtility.Multiply((-1532127061), (-690292136))));
						goto IL_02ee;
					case 1:
						serializableUnit16._unit = unit3;
						if (value != null)
						{
							serializableUnit17 = this;
							num = 17;
						}
						else
						{
							serializableUnit17 = this;
							num = 19;
						}
						continue;
					case 16:
						serializableUnit15 = serializableUnit16;
						unit2 = unit3;
						TraceRt.WO((unit2), (ExprUtility.Add((-877074995), (1304678477))));
						goto IL_0262;
					case 11:
						serializableUnit15 = this;
						unit2 = value;
						if (TraceRt.On)
						{
							unit3 = unit2;
							serializableUnit16 = serializableUnit15;
							num = 16;
							continue;
						}
						goto IL_0262;
					case 4:
						serializableUnit8 = serializableUnit14;
						num6 = num12;
						if (TraceRt.On)
						{
							num7 = num6;
							serializableUnit9 = serializableUnit8;
							num = 5;
							continue;
						}
						goto IL_02a7;
					case 6:
						serializableUnit10 = serializableUnit11;
						num8 = num9;
						if (TraceRt.On)
						{
							num5 = num8;
							serializableUnit6 = serializableUnit10;
							num = 3;
							continue;
						}
						goto IL_02ee;
					case 2:
						serializableUnit7 = serializableUnit3;
						unit = ((SerializableUnit)(this)).Parent() as Unit;
						if (unit == null)
						{
							goto IL_030a;
						}
						serializableUnit3 = serializableUnit7;
						num = 12;
						continue;
					case 7:
						serializableUnit6.logicId = num5;
						serializableUnit7 = this;
						if (value != null)
						{
							serializableUnit3 = serializableUnit7;
							num = 2;
							continue;
						}
						goto IL_030a;
					case 18:
						serializableUnit4 = serializableUnit5;
						num4 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_02d0;
					case 14:
						serializableUnit2 = serializableUnit3;
						num3 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_0324;
					case 13:
						{
							serializableUnit.parentLogicId = num2;
							return;
						}
						IL_030a:
						serializableUnit3 = serializableUnit7;
						num = 14;
						continue;
						IL_02a7:
						num7 = num6;
						serializableUnit9 = serializableUnit8;
						num = 15;
						continue;
						IL_0324:
						num11 = num3;
						serializableUnit13 = serializableUnit2;
						num = 9;
						continue;
						IL_0262:
						unit3 = unit2;
						serializableUnit16 = serializableUnit15;
						num = 1;
						continue;
						IL_0342:
						num2 = num10;
						serializableUnit = serializableUnit12;
						num = 13;
						continue;
						IL_02ee:
						num5 = num8;
						serializableUnit6 = serializableUnit10;
						num = 7;
						continue;
						IL_0289:
						num12 = num13;
						serializableUnit14 = serializableUnit18;
						num = 4;
						continue;
						IL_02d0:
						num9 = num4;
						serializableUnit11 = serializableUnit4;
						num = 6;
						continue;
					}
					break;
				}
				TraceRt.E0((0x37862570 ^ 739134951));
				goto IL_0183;
			}
		}

		[MemoryPackIgnore]
		public int LogicId
		{
			get
			{
				int num;
				if (TraceRt.On)
				{
					num = 0;
					goto IL_000b;
				}
				goto IL_009e;
				IL_009e:
				num = 4;
				goto IL_000b;
				IL_000b:
				SerializableUnit serializableUnit = default;
				int num2 = default;
				while (true)
				{
					SerializableUnit serializableUnit2;
					int num3;
					switch (num)
					{
					case 3:
						serializableUnit2 = serializableUnit;
						num3 = TraceRt.WI((num2), (441079929));
						goto IL_00db;
					case 4:
						if (logicId == 0)
						{
							num = 1;
							continue;
						}
						goto IL_002f;
					case 6:
						serializableUnit2 = this;
						num3 = ((Unit)(_unit)).LogicId;
						if (TraceRt.On)
						{
							num2 = num3;
							serializableUnit = serializableUnit2;
							num = 3;
							continue;
						}
						goto IL_00db;
					case 2:
						serializableUnit.logicId = num2;
						goto IL_002f;
					case 1:
						if (_unit != null)
						{
							num = 6;
							continue;
						}
						goto IL_002f;
					case 5:
						{
							return logicId;
						}
						IL_002f:
						num = 5;
						continue;
						IL_00db:
						num2 = num3;
						serializableUnit = serializableUnit2;
						num = 2;
						continue;
					}
					break;
				}
				TraceRt.E0((78269279));
				goto IL_009e;
			}
		}

		[MemoryPackIgnore]
		public int ParentLogicId
		{
			get
			{
				int num;
				if (TraceRt.On)
				{
					num = 3;
					goto IL_000b;
				}
				goto IL_00a8;
				IL_00a8:
				num = 5;
				goto IL_000b;
				IL_000b:
				SerializableUnit serializableUnit = default;
				int num2 = default;
				Unit unit = default;
				while (true)
				{
					SerializableUnit serializableUnit2;
					int num3;
					switch (num)
					{
					case 7:
						serializableUnit2 = serializableUnit;
						num3 = TraceRt.WI((num2), (0x452B743C ^ 1155191487));
						goto IL_0116;
					case 0:
						unit = ((SerializableUnit)(this)).Parent() as Unit;
						if (unit != null)
						{
							num = 6;
							continue;
						}
						goto IL_0033;
					case 5:
						if (parentLogicId == 0)
						{
							num = 2;
							continue;
						}
						goto IL_0033;
					case 6:
						serializableUnit2 = this;
						num3 = ((Unit)(unit)).LogicId;
						if (TraceRt.On)
						{
							num2 = num3;
							serializableUnit = serializableUnit2;
							num = 7;
							continue;
						}
						goto IL_0116;
					case 4:
						serializableUnit.parentLogicId = num2;
						goto IL_0033;
					case 2:
						if (_unit != null)
						{
							num = 0;
							continue;
						}
						goto IL_0033;
					case 1:
						{
							return parentLogicId;
						}
						IL_0116:
						num2 = num3;
						serializableUnit = serializableUnit2;
						num = 4;
						continue;
						IL_0033:
						num = 1;
						continue;
					}
					break;
				}
				TraceRt.E0((ExprUtility.Add((1476915248), (-1476903129))));
				goto IL_00a8;
			}
		}

		public TSQuaternion Rotation
		{
			get
			{
				int num;
				if (TraceRt.On)
				{
					num = 1;
					goto IL_0008;
				}
				goto IL_0018;
				IL_0018:
				num = 0;
				goto IL_0008;
				IL_0008:
				switch (num)
				{
				case 0:
					return ((Unit)(((SerializableUnit)(this)).Unit)).Rotation;
				}
				TraceRt.E0((ExprUtility.Add((-1538102680), (2031934343))));
				goto IL_0018;
			}
			set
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
					((Unit)(((SerializableUnit)(this)).Unit)).Rotation = (value);
					return;
				}
				TraceRt.E0((ExprUtility.Xor((1279015241), (1589774719))));
				goto IL_0049;
			}
		}

		public TSVector Position
		{
			get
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
					return ((Unit)(((SerializableUnit)(this)).Unit)).Position;
				}
				TraceRt.E0((160331553));
				goto IL_0029;
			}
			set
			{
				int num;
				if (TraceRt.On)
				{
					num = 0;
					goto IL_0008;
				}
				goto IL_0040;
				IL_0040:
				num = 1;
				goto IL_0008;
				IL_0008:
				switch (num)
				{
				case 1:
					((Unit)(((SerializableUnit)(this)).Unit)).Position = (value);
					return;
				}
				TraceRt.E0((437365824));
				goto IL_0040;
			}
		}

		public TSVector LocalScale
		{
			get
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
					return ((Unit)(((SerializableUnit)(this)).Unit)).LocalScale;
				}
				TraceRt.E0((342894905));
				goto IL_0020;
			}
		}

		public bool Equals(IActor other)
		{
			int num = 1;
			SerializableUnit serializableUnit = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					num = ((serializableUnit.configId != configId) ? 2 : 0);
					break;
				case 3:
					return (byte)(0) != 0;
				case 0:
					return ((SerializableUnit)(serializableUnit)).Unit == ((SerializableUnit)(this)).Unit;
				default:
					serializableUnit = other as SerializableUnit;
					num = ((serializableUnit == null) ? 3 : 4);
					break;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		public void Dispose()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					((DisposeObject)(_unit)).Dispose();
					return;
				}
				if (_unit != null)
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		public void LoadRef()
		{
			throw new NotImplementedException();
		}

		public override string ToString()
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0030;
			IL_0030:
			num = 2;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 2:
					num = ((((SerializableUnit)(this)).Unit != null) ? 3 : 0);
					continue;
				case 3:
					return ((SerializableUnit)(this)).Unit.ToString();
				case 0:
					return base.ToString();
				}
				break;
			}
			TraceRt.E0((6522302));
			goto IL_0030;
		}

		public string Name()
		{
			return "Empty";
		}

		public TimelineGroup.ActorReferenceMode ReferenceMode()
		{
			return (TimelineGroup.ActorReferenceMode)(0);
		}

		public ITransform Parent()
		{
			int num = 0;
			Entity entity = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					entity = ((Entity)(entity)).Parent;
					if (entity is Unit result)
					{
						return result;
					}
					goto IL_005a;
				default:
					entity = ((SerializableUnit)(this)).Unit;
					goto IL_005a;
				case 1:
					{
						return ((SerializableUnit)(this)).Unit;
					}
					IL_005a:
					num = ((entity != null) ? 2 : 1);
					break;
				}
			}
		}

		public TSVector TransformPoint(TSVector p)
		{
			return ((Unit)(((SerializableUnit)(this)).Unit)).TransformPoint((p));
		}

		public TSVector InverseTransformPoint(TSVector p)
		{
			return ((Unit)(((SerializableUnit)(this)).Unit)).InverseTransformPoint((p));
		}

		public void SetHost(bool value)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_001c;
			IL_001c:
			num = 1;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 0:
					((Unit)(((SerializableUnit)(this)).Unit)).bHost = ((value ? ((byte)1) : ((byte)0))) != 0;
					return;
				case 1:
					if (((Unit)(((SerializableUnit)(this)).Unit)).bHost != value)
					{
						goto IL_007a;
					}
					return;
				}
				break;
				IL_007a:
				num = 0;
			}
			TraceRt.E1((84107806), (value ? 1 : 0));
			goto IL_001c;
		}

		public bool GetHostState()
		{
			return ((Unit)(((SerializableUnit)(this)).Unit)).bHost;
		}

		public IActor GetOtherContext(int configID, bool bEnemy, bool bGeneral, int idx)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0009;
			}
			goto IL_0071;
			IL_0071:
			num = 0;
			goto IL_0009;
			IL_0009:
			TeamComponent teamComponent = default;
			TeamEntity teamEntity = default;
			TeamEntity current2 = default;
			TeamEntity current = default;
			Unit current3 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
				{
					teamComponent = ((Entity)(((Entity)(((SerializableUnit)(this)).Unit)).CurrentScene())).GetComponent<TeamComponent>();
					teamEntity = null;
					if (bEnemy)
					{
						goto IL_007a;
					}
					switch (0)
					{
					}
					List<TeamEntity>.Enumerator enumerator = teamComponent.teamList.GetEnumerator();
					try
					{
						while (true)
						{
							IL_018a:
							num = 0;
							while (true)
							{
								switch (num)
								{
								case 0:
									if (enumerator.MoveNext())
									{
										num = 2;
										continue;
									}
									goto end_IL_016a;
								case 1:
									teamEntity = current2;
									goto end_IL_016a;
								}
								current2 = enumerator.Current;
								if (((TeamEntity)(current2)).TeamId == ((Unit)(((SerializableUnit)(this)).Unit)).Group)
								{
									num = 1;
									continue;
								}
								goto IL_018a;
								continue;
								end_IL_016a:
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
					goto IL_021d;
				}
				case 1:
					{
						List<TeamEntity>.Enumerator enumerator = teamComponent.teamList.GetEnumerator();
						try
						{
							while (true)
							{
								IL_00ca:
								num = 0;
								while (true)
								{
									switch (num)
									{
									case 2:
										teamEntity = current;
										goto end_IL_0098;
									case 0:
										if (enumerator.MoveNext())
										{
											num = 1;
											continue;
										}
										goto end_IL_0098;
									}
									current = enumerator.Current;
									if (((TeamEntity)(current)).TeamId != ((Unit)(((SerializableUnit)(this)).Unit)).Group)
									{
										num = 2;
										continue;
									}
									goto IL_00ca;
									continue;
									end_IL_0098:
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
						goto IL_021d;
					}
					IL_021d:
					if (teamEntity != null)
					{
						if (!bGeneral)
						{
							switch (0)
							{
							}
							List<Unit>.Enumerator enumerator2 = ((TeamEntity)(teamEntity)).TeamMember.GetEnumerator();
							try
							{
								while (true)
								{
									IL_0273:
									num = 2;
									while (true)
									{
										switch (num)
										{
										case 2:
											if (!enumerator2.MoveNext())
											{
												goto end_IL_0251;
											}
											num = 0;
											continue;
										case 1:
										{
											SerializableUnit serializableUnit = new SerializableUnit();
											((SerializableUnit)(serializableUnit)).Unit = (Unit)(current3);
											return serializableUnit;
										}
										}
										current3 = enumerator2.Current;
										if (((Unit)(current3)).ConfigId == configID)
										{
											num = 1;
											continue;
										}
										goto IL_0273;
										continue;
										end_IL_0251:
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
						}
						else
						{
							num = 0;
							while (true)
							{
								switch (num)
								{
								case 1:
								{
									SerializableUnit serializableUnit2 = new SerializableUnit();
									((SerializableUnit)(serializableUnit2)).Unit = (Unit)(((TeamEntity)(teamEntity)).TeamMember[idx]);
									return serializableUnit2;
								}
								}
								if (((IEnumerable<Unit>)(((TeamEntity)(teamEntity)).TeamMember)).Count() <= idx)
								{
									break;
								}
								num = 1;
							}
						}
					}
					return null;
				}
				break;
				IL_007a:
				num = 1;
			}
			TraceRt.E4((388022859), (configID), (bEnemy ? 1 : 0), (bGeneral ? 1 : 0), (idx));
			goto IL_0071;
		}

		static SerializableUnit()
		{
			SerializableUnit.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2517_default;
			__obf_state_2517_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<SerializableUnit>)(new SerializableUnitFormatter()));
				goto IL_003f;
			__obf_state_2517_default:
				if (!MemoryPackFormatterProvider.IsRegistered<SerializableUnit>())
				{
					goto __obf_state_2517_0;
				}
				goto IL_003f;
			__obf_state_2517_2:
				if (!MemoryPackFormatterProvider.IsRegistered<SerializableUnit[]>())
				{
					goto __obf_state_2517_1;
				}
				return;
			__obf_state_2517_1:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<SerializableUnit[]>)(new ArrayFormatter<SerializableUnit>()));
					return;
				}
			IL_003f:
				goto __obf_state_2517_2;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref SerializableUnit? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? (1) : ExprUtility.Xor((-2097817526), (-2097817525)));
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value.configId);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref SerializableUnit? value)
		{
			int num = 4;
			int num2 = default;
			byte b2 = default;
			int num3 = default;
			byte b = default;
			while (true)
			{
				int num4;
				switch (num)
				{
				case 5:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					_ = 1;
					goto IL_01f2;
				case 14:
					b2 = (byte)num3;
					num = ((b == b2) ? 20 : 9);
					break;
				case 17:
					if ((1) <= b)
					{
						num = 10;
						break;
					}
					return;
				case 9:
					num = ((b > b2) ? 3 : 6);
					break;
				case 20:
					num = ((value != null) ? 2 : 0);
					break;
				case 19:
					num2 = value.configId;
					goto IL_00c9;
				case 0:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_0273;
				case 2:
					num2 = value.configId;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_0221;
				case 15:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
					}
					goto IL_01f2;
				case 3:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(SerializableUnit)), ((b2)), ((b)));
					return;
				case 10:
					value.configId = num2;
					return;
				case 7:
					num4 = 1;
					goto IL_02f5;
				case 18:
					if (value != null)
					{
						goto IL_0221;
					}
					goto IL_0273;
				case 13:
					value = new SerializableUnit();
					num = ((!MemoryPackSerializer.release) ? 8 : 17);
					break;
				case 16:
					value.configId = num2;
					return;
				case 12:
					num4 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_02f5;
				case 11:
					value = null;
					return;
				case 8:
					if ((1) <= b)
					{
						num = 21;
						break;
					}
					return;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = ((!MemoryPackSerializer.release) ? 7 : 12);
					}
					else
					{
						num = 11;
					}
					break;
				case 6:
					num = ((value != null) ? 19 : 1);
					break;
				case 1:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00c9;
				case 21:
					{
						value.configId = num2;
						return;
					}
					IL_0273:
					num = 13;
					break;
					IL_00c9:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 15 : 5);
						break;
					}
					goto IL_01f2;
					IL_01f2:
					num = 18;
					break;
					IL_02f5:
					num3 = num4;
					num = 14;
					break;
					IL_0221:
					num = 16;
					break;
				}
			}
		}
	}
}
