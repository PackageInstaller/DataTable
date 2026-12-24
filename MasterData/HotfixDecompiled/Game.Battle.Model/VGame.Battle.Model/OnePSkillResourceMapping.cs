namespace VGame.Battle.Model
{
	[Serializable]
	[MemoryPackable(GenerateType.Object)]
	public class OnePSkillResourceMapping : IMemoryPackable<OnePSkillResourceMapping>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class OnePSkillResourceMappingFormatter : MemoryPackFormatter<OnePSkillResourceMapping>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref OnePSkillResourceMapping value)
			{
				OnePSkillResourceMapping.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref OnePSkillResourceMapping value)
			{
				OnePSkillResourceMapping.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("id")]
		[MemoryPackOrder(0)]
		public int pSkillGraphId;

		[fsSerializeAs("sg")]
		[MemoryPackOrder(1)]
		public List<int> refPSkillsGraphs = new List<int>();

		public bool IsEmptyData()
		{
			return refPSkillsGraphs.Count == 0;
		}

		static OnePSkillResourceMapping()
		{
			OnePSkillResourceMapping.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2432_default;
			__obf_state_2432_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<int>>)(new ListFormatter<int>()));
				return;
			__obf_state_2432_3:
				if (!MemoryPackFormatterProvider.IsRegistered<OnePSkillResourceMapping[]>())
				{
					goto __obf_state_2432_2;
				}
				goto IL_005e;
			__obf_state_2432_default:
				if (!MemoryPackFormatterProvider.IsRegistered<OnePSkillResourceMapping>())
				{
					goto __obf_state_2432_5;
				}
				goto IL_0084;
			__obf_state_2432_4:
				if (!MemoryPackFormatterProvider.IsRegistered<List<int>>())
				{
					goto __obf_state_2432_0;
				}
				return;
			__obf_state_2432_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<OnePSkillResourceMapping[]>)(new ArrayFormatter<OnePSkillResourceMapping>()));
				goto IL_005e;
			__obf_state_2432_5:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<OnePSkillResourceMapping>)(new OnePSkillResourceMappingFormatter()));
					goto IL_0084;
				}
			IL_005e:
				goto __obf_state_2432_4;
			IL_0084:
				goto __obf_state_2432_3;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref OnePSkillResourceMapping? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 2 : 2);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value.pSkillGraphId);
			writer.WriteValue(in value.refPSkillsGraphs);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref OnePSkillResourceMapping? value)
		{
			int num = 2;
			byte b = default;
			byte b2 = default;
			int num2 = default;
			List<int> list = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 23:
					num = ((b <= b2) ? 21 : 20);
					continue;
				case 13:
					num2 = 0;
					list = null;
					goto IL_0167;
				case 1:
					if (value == null)
					{
						goto IL_0093;
					}
					goto IL_02fe;
				case 6:
					value.pSkillGraphId = num2;
					goto IL_0087;
				case 7:
					if ((1) <= b)
					{
						num = 10;
						continue;
					}
					goto IL_02f2;
				case 18:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref list);
					_ = 2;
					goto IL_01d5;
				case 16:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref list);
					if (b != 2)
					{
					}
					goto IL_01d5;
				case 11:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					list = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<List<int>>();
					goto IL_0093;
				case 3:
					value.refPSkillsGraphs = list;
					return;
				case 24:
					num = ((value == null) ? 11 : 8);
					continue;
				case 22:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != (1))
					{
						num = 16;
						continue;
					}
					goto IL_01d5;
				case 0:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 6;
						continue;
					}
					goto IL_0087;
				case 9:
					if (2 <= b)
					{
						num = 3;
						continue;
					}
					return;
				case 21:
					num = ((value == null) ? 13 : 12);
					continue;
				case 19:
					value.pSkillGraphId = num2;
					value.refPSkillsGraphs = list;
					return;
				case 4:
					b2 = (byte)num3;
					num = ((b == b2) ? 24 : 23);
					continue;
				case 10:
					value.pSkillGraphId = num2;
					goto IL_02f2;
				case 12:
					num2 = value.pSkillGraphId;
					list = value.refPSkillsGraphs;
					goto IL_0167;
				case 20:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(OnePSkillResourceMapping)), ((b2)), ((b)));
					return;
				case 5:
					value = new OnePSkillResourceMapping();
					num = ((!MemoryPackSerializer.release) ? 7 : 0);
					continue;
				case 8:
					num2 = value.pSkillGraphId;
					list = value.refPSkillsGraphs;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref list);
					goto IL_02fe;
				case 17:
					value.refPSkillsGraphs = list;
					return;
				case 15:
					value = null;
					return;
				case 25:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != (1))
					{
						num = 18;
						continue;
					}
					goto IL_01d5;
				case 14:
					{
						if (2 <= b)
						{
							num = 17;
							continue;
						}
						return;
					}
					IL_0167:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 25 : 22);
						continue;
					}
					goto IL_01d5;
					IL_01d5:
					num = 1;
					continue;
					IL_02f2:
					num = 14;
					continue;
					IL_0087:
					num = 9;
					continue;
					IL_02fe:
					num = 19;
					continue;
					IL_0093:
					num = 5;
					continue;
				}
				if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
				{
					num = 15;
					continue;
				}
				num3 = (MemoryPackSerializer.release ? 2 : 2);
				num = 4;
			}
		}
	}
}
