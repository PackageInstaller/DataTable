namespace VGame.Battle.Model
{
	[MemoryPackable(GenerateType.Object)]
	public class TerrainInfo : IMemoryPackable<TerrainInfo>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class TerrainInfoFormatter : MemoryPackFormatter<TerrainInfo>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TerrainInfo value)
			{
				TerrainInfo.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref TerrainInfo value)
			{
				TerrainInfo.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("ver")]
		[MemoryPackOrder(0)]
		public int version;

		[fsSerializeAs("id")]
		[MemoryPackOrder(1)]
		public int id;

		[fsSerializeAs("desc")]
		[MemoryPackOrder(2)]
		public string desc;

		[fsSerializeAs("fe")]
		[MemoryPackOrder(3)]
		public List<int> sceneFeatures = new List<int>();

		[fsSerializeAs("rfe")]
		[MemoryPackOrder(4)]
		public List<int> sceneRoundFeatures = new List<int>();

		[fsSerializeAs("rdrfe")]
		[MemoryPackOrder(5)]
		public List<List<int>> sceneRoundFeatureRandList = new List<List<int>>();

		[fsSerializeAs("si")]
		[MemoryPackOrder(6)]
		public UnitScatteringInfo scatteringInfo = new UnitScatteringInfo();

		static TerrainInfo()
		{
			TerrainInfo.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2491_default;
			__obf_state_2491_default:
				if (!MemoryPackFormatterProvider.IsRegistered<TerrainInfo>())
				{
					goto __obf_state_2491_0;
				}
				goto IL_0046;
			__obf_state_2491_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<TerrainInfo>)(new TerrainInfoFormatter()));
				goto IL_0046;
			__obf_state_2491_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<List<int>>>)(new ListFormatter<List<int>>()));
				return;
			__obf_state_2491_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<int>>)(new ListFormatter<int>()));
				goto IL_003e;
			__obf_state_2491_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<TerrainInfo[]>)(new ArrayFormatter<TerrainInfo>()));
				goto IL_00b0;
			__obf_state_2491_2:
				if (!MemoryPackFormatterProvider.IsRegistered<List<List<int>>>())
				{
					goto __obf_state_2491_3;
				}
				return;
			__obf_state_2491_7:
				if (!MemoryPackFormatterProvider.IsRegistered<List<int>>())
				{
					goto __obf_state_2491_1;
				}
				goto IL_003e;
			__obf_state_2491_6:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<TerrainInfo[]>())
					{
						goto __obf_state_2491_5;
					}
					goto IL_00b0;
				}
			IL_0046:
				goto __obf_state_2491_6;
			IL_00b0:
				goto __obf_state_2491_7;
			IL_003e:
				goto __obf_state_2491_2;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TerrainInfo? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 7 : 7);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value.version, in value.id);
			writer.WriteString(value.desc);
			writer.WriteValue(in value.sceneFeatures);
			writer.WriteValue(in value.sceneRoundFeatures);
			writer.WriteValue(in value.sceneRoundFeatureRandList);
			writer.WritePackable(in value.scatteringInfo);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref TerrainInfo? value)
		{
			int num = 50;
			byte b = default;
			int num4 = default;
			int num3 = default;
			int num2 = default;
			List<int> list = default;
			List<int> list2 = default;
			List<List<int>> list3 = default;
			UnitScatteringInfo unitScatteringInfo = default;
			string text = default;
			byte b2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 52;
						break;
					}
					num4 = ((!MemoryPackSerializer.release) ? 7 : 7);
					num = 54;
					break;
				case 17:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 34;
						break;
					}
					goto IL_0559;
				case 25:
					num3 = 0;
					num2 = 0;
					text = null;
					list = null;
					list2 = null;
					list3 = null;
					unitScatteringInfo = null;
					goto IL_069f;
				case 18:
					if (6 <= b)
					{
						num = 19;
						break;
					}
					goto IL_063a;
				case 28:
					num3 = value.version;
					num2 = value.id;
					text = value.desc;
					list = value.sceneFeatures;
					list2 = value.sceneRoundFeatures;
					list3 = value.sceneRoundFeatureRandList;
					unitScatteringInfo = value.scatteringInfo;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref list);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref list2);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref list3);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable(ref unitScatteringInfo);
					goto IL_06f0;
				case 32:
					if (7 <= b)
					{
						num = 20;
						break;
					}
					return;
				case 15:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					if (b != (1))
					{
						num = 29;
						break;
					}
					goto IL_013e;
				case 5:
					num3 = value.version;
					num2 = value.id;
					text = value.desc;
					list = value.sceneFeatures;
					list2 = value.sceneRoundFeatures;
					list3 = value.sceneRoundFeatureRandList;
					unitScatteringInfo = value.scatteringInfo;
					goto IL_069f;
				case 16:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref list2);
					if (b != 5)
					{
						num = 37;
						break;
					}
					goto IL_013e;
				case 11:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 8;
						break;
					}
					goto IL_013e;
				case 8:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref list);
					if (b != 4)
					{
						num = 33;
						break;
					}
					goto IL_013e;
				case 12:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref list3);
					if (b != 6)
					{
						num = 7;
						break;
					}
					goto IL_013e;
				case 3:
					if (2 <= b)
					{
						num = 31;
						break;
					}
					goto IL_0759;
				case 55:
					value.sceneFeatures = list;
					goto IL_07d5;
				case 48:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, int>(out num3, out num2);
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					list = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<List<int>>();
					list2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<List<int>>();
					list3 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<List<List<int>>>();
					unitScatteringInfo = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable<UnitScatteringInfo>();
					goto IL_0708;
				case 21:
					value = new TerrainInfo();
					num = ((!MemoryPackSerializer.release) ? 43 : 45);
					break;
				case 49:
					value.sceneRoundFeatures = list2;
					goto IL_0679;
				case 9:
					value.desc = text;
					goto IL_0113;
				case 22:
					value.sceneRoundFeatures = list2;
					goto IL_042f;
				case 23:
					value.scatteringInfo = unitScatteringInfo;
					return;
				case 39:
					if (5 <= b)
					{
						num = 22;
						break;
					}
					goto IL_042f;
				case 26:
					num = ((b > b2) ? 2 : 24);
					break;
				case 51:
					value.version = num3;
					value.id = num2;
					value.desc = text;
					value.sceneFeatures = list;
					value.sceneRoundFeatures = list2;
					value.sceneRoundFeatureRandList = list3;
					value.scatteringInfo = unitScatteringInfo;
					return;
				case 0:
					value.desc = text;
					goto IL_0794;
				case 42:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable(ref unitScatteringInfo);
					if (b != 7)
					{
					}
					goto IL_013e;
				case 45:
					if ((1) <= b)
					{
						num = 4;
						break;
					}
					goto IL_0423;
				case 52:
					value = null;
					return;
				case 38:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					if (b != (1))
					{
						num = 41;
						break;
					}
					goto IL_013e;
				case 36:
					if (6 <= b)
					{
						num = 27;
						break;
					}
					goto IL_06fc;
				case 20:
					value.scatteringInfo = unitScatteringInfo;
					return;
				case 44:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref list);
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 16;
						break;
					}
					goto IL_013e;
				case 7:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable(ref unitScatteringInfo);
					_ = 7;
					goto IL_013e;
				case 14:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 44;
						break;
					}
					goto IL_013e;
				case 4:
					value.version = num3;
					goto IL_0423;
				case 37:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref list3);
					if (b != 6)
					{
						num = 42;
						break;
					}
					goto IL_013e;
				case 2:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(TerrainInfo)), ((b2)), ((b)));
					return;
				case 31:
					value.id = num2;
					goto IL_0759;
				case 29:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 2)
					{
						num = 14;
						break;
					}
					goto IL_013e;
				case 1:
					if (2 <= b)
					{
						num = 6;
						break;
					}
					goto IL_0220;
				case 47:
					if (4 <= b)
					{
						num = 55;
						break;
					}
					goto IL_07d5;
				case 35:
					if (7 <= b)
					{
						num = 23;
						break;
					}
					return;
				case 19:
					value.sceneRoundFeatureRandList = list3;
					goto IL_063a;
				case 27:
					value.sceneRoundFeatureRandList = list3;
					goto IL_06fc;
				case 43:
					if ((1) <= b)
					{
						num = 10;
						break;
					}
					goto IL_073d;
				case 54:
					b2 = (byte)num4;
					num = ((b == b2) ? 46 : 26);
					break;
				case 24:
					num = ((value == null) ? 25 : 5);
					break;
				case 41:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 2)
					{
						num = 11;
						break;
					}
					goto IL_013e;
				case 53:
					if (value != null)
					{
						goto IL_06f0;
					}
					goto IL_0708;
				case 10:
					value.version = num3;
					goto IL_073d;
				case 33:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref list2);
					if (b != 5)
					{
						num = 12;
						break;
					}
					goto IL_013e;
				case 46:
					num = ((value == null) ? 48 : 28);
					break;
				case 13:
					if (5 <= b)
					{
						num = 49;
						break;
					}
					goto IL_0679;
				case 34:
					value.sceneFeatures = list;
					goto IL_0559;
				case 30:
					if (3 <= b)
					{
						num = 9;
						break;
					}
					goto IL_0113;
				case 40:
					if (3 <= b)
					{
						num = 0;
						break;
					}
					goto IL_0794;
				case 6:
					{
						value.id = num2;
						goto IL_0220;
					}
					IL_0679:
					num = 18;
					break;
					IL_06f0:
					num = 51;
					break;
					IL_0708:
					num = 21;
					break;
					IL_07d5:
					num = 39;
					break;
					IL_013e:
					num = 53;
					break;
					IL_0759:
					num = 40;
					break;
					IL_073d:
					num = 1;
					break;
					IL_063a:
					num = 35;
					break;
					IL_0220:
					num = 30;
					break;
					IL_069f:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 38 : 15);
						break;
					}
					goto IL_013e;
					IL_06fc:
					num = 32;
					break;
					IL_0423:
					num = 3;
					break;
					IL_0794:
					num = 17;
					break;
					IL_0559:
					num = 13;
					break;
					IL_042f:
					num = 36;
					break;
					IL_0113:
					num = 47;
					break;
				}
			}
		}
	}
}
