namespace VGame.Battle.Model
{
	[Serializable]
	[MemoryPackable(GenerateType.Object)]
	public class RMDependency : IMemoryPackable<RMDependency>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class RMDependencyFormatter : MemoryPackFormatter<RMDependency>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref RMDependency value)
			{
				RMDependency.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref RMDependency value)
			{
				RMDependency.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("p")]
		[MemoryPackOrder(0)]
		public string path;

		[fsSerializeAs("mt")]
		[MemoryPackOrder(1)]
		public EResourceMappingType mappingType;

		[fsSerializeAs("dt")]
		[MemoryPackOrder(2)]
		public int dataType;

		[MemoryPackConstructor]
		public RMDependency()
		{
		}

		public RMDependency(string p, EResourceMappingType mt, int dt)
		{
			path = p;
			mappingType = mt;
			dataType = dt;
		}

		static RMDependency()
		{
			RMDependency.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2431_default;
			__obf_state_2431_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<EResourceMappingType>)(new UnmanagedFormatter<EResourceMappingType>()));
				return;
			__obf_state_2431_3:
				if (!MemoryPackFormatterProvider.IsRegistered<EResourceMappingType>())
				{
					goto __obf_state_2431_0;
				}
				return;
			__obf_state_2431_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<RMDependency[]>)(new ArrayFormatter<RMDependency>()));
				goto IL_007c;
			__obf_state_2431_default:
				if (!MemoryPackFormatterProvider.IsRegistered<RMDependency>())
				{
					goto __obf_state_2431_4;
				}
				goto IL_0026;
			__obf_state_2431_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<RMDependency>)(new RMDependencyFormatter()));
				goto IL_0026;
			__obf_state_2431_2:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<RMDependency[]>())
					{
						goto __obf_state_2431_1;
					}
					goto IL_007c;
				}
			IL_0026:
				goto __obf_state_2431_2;
			IL_007c:
				goto __obf_state_2431_3;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref RMDependency? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte memberCount = (byte)(MemoryPackSerializer.release ? 3 : 3);
			writer.WriteObjectHeader(memberCount);
			writer.WriteString(value.path);
			writer.WriteUnmanaged(in value.mappingType, in value.dataType);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref RMDependency? value)
		{
			int num = 16;
			EResourceMappingType eResourceMappingType = default;
			int num2 = default;
			byte b = default;
			byte b2 = default;
			string text = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					value.path = text;
					value.mappingType = eResourceMappingType;
					value.dataType = num2;
					return;
				case 30:
					text = value.path;
					eResourceMappingType = value.mappingType;
					num2 = value.dataType;
					goto IL_0133;
				case 0:
					value.path = text;
					goto IL_023f;
				case 11:
					num = ((value == null) ? 18 : 17);
					break;
				case 12:
					value.mappingType = eResourceMappingType;
					goto IL_017e;
				case 18:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<EResourceMappingType, int>(out eResourceMappingType, out num2);
					goto IL_00ea;
				case 13:
					if (value == null)
					{
						goto IL_00ea;
					}
					goto IL_037d;
				case 7:
					value.path = text;
					goto IL_028c;
				case 31:
					if (3 <= b)
					{
						num = 21;
						break;
					}
					return;
				case 6:
					if ((1) <= b)
					{
						num = 7;
						break;
					}
					goto IL_028c;
				case 23:
					if (2 <= b)
					{
						num = 12;
						break;
					}
					goto IL_017e;
				case 15:
					num = ((b > b2) ? 29 : 25);
					break;
				case 20:
					text = null;
					eResourceMappingType = (EResourceMappingType)ExprUtility.Multiply((-1691519837), (0));
					num2 = 0;
					goto IL_0133;
				case 27:
					if (3 <= b)
					{
						num = 24;
						break;
					}
					return;
				case 25:
					num = ((value == null) ? 20 : 30);
					break;
				case 9:
					value = null;
					return;
				case 8:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 3)
					{
					}
					goto IL_04c8;
				case 17:
					text = value.path;
					eResourceMappingType = value.mappingType;
					num2 = value.dataType;
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<EResourceMappingType>(out eResourceMappingType);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_037d;
				case 3:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<EResourceMappingType>(out eResourceMappingType);
					if (b != 2)
					{
						num = 8;
						break;
					}
					goto IL_04c8;
				case 24:
					value.dataType = num2;
					return;
				case 29:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(RMDependency)), ((b2)), ((b)));
					return;
				case 14:
					value.mappingType = eResourceMappingType;
					goto IL_01c3;
				case 28:
					b2 = (byte)num3;
					num = ((b == b2) ? 11 : 15);
					break;
				case 5:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 26;
						break;
					}
					goto IL_04c8;
				case 10:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 3;
						break;
					}
					goto IL_04c8;
				case 22:
					value = new RMDependency();
					num = ((!MemoryPackSerializer.release) ? 4 : 6);
					break;
				case 4:
					if ((1) <= b)
					{
						num = 0;
						break;
					}
					goto IL_023f;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 9;
						break;
					}
					num3 = (MemoryPackSerializer.release ? 3 : 3);
					num = 28;
					break;
				case 2:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					_ = 3;
					goto IL_04c8;
				case 19:
					if (2 <= b)
					{
						num = 14;
						break;
					}
					goto IL_01c3;
				case 21:
					value.dataType = num2;
					return;
				case 26:
					{
						((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<EResourceMappingType>(out eResourceMappingType);
						if (b != 2)
						{
							num = 2;
							break;
						}
						goto IL_04c8;
					}
					IL_04c8:
					num = 13;
					break;
					IL_023f:
					num = 23;
					break;
					IL_0133:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 10 : 5);
						break;
					}
					goto IL_04c8;
					IL_028c:
					num = 19;
					break;
					IL_037d:
					num = 1;
					break;
					IL_00ea:
					num = 22;
					break;
					IL_01c3:
					num = 31;
					break;
					IL_017e:
					num = 27;
					break;
				}
			}
		}
	}
}
