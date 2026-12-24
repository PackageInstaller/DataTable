namespace VGame.UniScript.Impl
{
	[Name("随机概率", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/条件")]
	[MemoryPackable(GenerateType.Object)]
	public class CT_RandomProbability : ConditionTask, IMemoryPackable<CT_RandomProbability>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class CT_RandomProbabilityFormatter : MemoryPackFormatter<CT_RandomProbability>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CT_RandomProbability value)
			{
				CT_RandomProbability.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref CT_RandomProbability value)
			{
				CT_RandomProbability.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("nid")]
		[MemoryPackOrder(0)]
		public cfg.numeric.ENumericId numericID;

		static CT_RandomProbability()
		{
			CT_RandomProbability.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2059_default;
			__obf_state_2059_default:
				if (!MemoryPackFormatterProvider.IsRegistered<CT_RandomProbability>())
				{
					goto __obf_state_2059_4;
				}
				goto IL_0092;
			__obf_state_2059_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CT_RandomProbability>)(new CT_RandomProbabilityFormatter()));
				goto IL_0092;
			__obf_state_2059_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CT_RandomProbability[]>)(new ArrayFormatter<CT_RandomProbability>()));
				goto IL_00ae;
			__obf_state_2059_1:
				if (!MemoryPackFormatterProvider.IsRegistered<cfg.numeric.ENumericId>())
				{
					goto __obf_state_2059_0;
				}
				return;
			__obf_state_2059_2:
				if (!MemoryPackFormatterProvider.IsRegistered<CT_RandomProbability[]>())
				{
					goto __obf_state_2059_3;
				}
				goto IL_00ae;
			__obf_state_2059_0:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.numeric.ENumericId>)(new UnmanagedFormatter<cfg.numeric.ENumericId>()));
					return;
				}
			IL_0092:
				goto __obf_state_2059_2;
			IL_00ae:
				goto __obf_state_2059_1;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CT_RandomProbability? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 3 : 3);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled, in value.Invert, in value.numericID);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CT_RandomProbability? value)
		{
			int num = 15;
			bool invert = default;
			byte b = default;
			bool isUserDisabled = default;
			cfg.numeric.ENumericId eNumericId = default;
			byte b2 = default;
			int num2 = default;
			CT_RandomProbability cT_RandomProbability = default;
			while (true)
			{
				switch (num)
				{
				case 11:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					if (b != 2)
					{
						num = 16;
						break;
					}
					goto IL_00eb;
				case 8:
					isUserDisabled = (byte)(0) != 0;
					invert = (byte)(0) != 0;
					eNumericId = (cfg.numeric.ENumericId)(0);
					goto IL_0138;
				case 20:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 11;
						break;
					}
					goto IL_00eb;
				case 6:
					if (3 <= b)
					{
						num = 4;
						break;
					}
					goto IL_035b;
				case 25:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != (1))
					{
						num = 22;
						break;
					}
					goto IL_00eb;
				case 10:
					isUserDisabled = value._isUserDisabled;
					invert = value.Invert;
					eNumericId = value.numericID;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.numeric.ENumericId>(out eNumericId);
					goto IL_0467;
				case 3:
					if (3 <= b)
					{
						num = 29;
						break;
					}
					goto IL_035b;
				case 14:
					value._isUserDisabled = isUserDisabled;
					goto IL_03ce;
				case 21:
					if (value == null)
					{
						goto IL_03f7;
					}
					goto IL_0467;
				case 17:
					if (2 <= b)
					{
						num = 7;
						break;
					}
					goto IL_014c;
				case 31:
					value.Invert = invert;
					goto IL_02d3;
				case 7:
					value.Invert = invert;
					goto IL_014c;
				case 13:
					value = new CT_RandomProbability();
					num = ((!MemoryPackSerializer.release) ? 32 : 28);
					break;
				case 0:
					num = ((value != null) ? 24 : 8);
					break;
				case 33:
					value = null;
					goto IL_035b;
				case 1:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(CT_RandomProbability)), ((b2)), ((b)));
					goto IL_035b;
				case 32:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 14;
						break;
					}
					goto IL_03ce;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 33;
						break;
					}
					num2 = ((!MemoryPackSerializer.release) ? 3 : 3);
					num = 30;
					break;
				case 5:
					return;
				case 24:
					isUserDisabled = value._isUserDisabled;
					invert = value.Invert;
					eNumericId = value.numericID;
					goto IL_0138;
				case 4:
					value.numericID = eNumericId;
					goto IL_035b;
				case 26:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, bool, cfg.numeric.ENumericId>(out isUserDisabled, out invert, out eNumericId);
					goto IL_03f7;
				case 2:
					value._isUserDisabled = isUserDisabled;
					value.Invert = invert;
					value.numericID = eNumericId;
					goto IL_035b;
				case 16:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.numeric.ENumericId>(out eNumericId);
					_ = 3;
					goto IL_00eb;
				case 30:
					b2 = (byte)num2;
					num = ((b == b2) ? 27 : 19);
					break;
				case 12:
					if (2 <= b)
					{
						num = 31;
						break;
					}
					goto IL_02d3;
				case 34:
					value._isUserDisabled = isUserDisabled;
					goto IL_04ba;
				case 18:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.numeric.ENumericId>(out eNumericId);
					if (b != 3)
					{
					}
					goto IL_00eb;
				case 27:
					num = ((value == null) ? 26 : 10);
					break;
				case 28:
					if ((1) <= b)
					{
						num = 34;
						break;
					}
					goto IL_04ba;
				case 22:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					if (b != 2)
					{
						num = 18;
						break;
					}
					goto IL_00eb;
				case 23:
				{
					CT_RandomProbability? obj = value;
					if (obj == null)
					{
						cT_RandomProbability = obj;
						num = 5;
					}
					else
					{
						cT_RandomProbability = obj;
						num = 9;
					}
					break;
				}
				case 19:
					num = ((b <= b2) ? 0 : 1);
					break;
				case 29:
					value.numericID = eNumericId;
					goto IL_035b;
				case 9:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(cT_RandomProbability)).OnAfterDeserialize();
						return;
					}
					IL_02d3:
					num = 6;
					break;
					IL_014c:
					num = 3;
					break;
					IL_04ba:
					num = 17;
					break;
					IL_03f7:
					num = 13;
					break;
					IL_03ce:
					num = 12;
					break;
					IL_0467:
					num = 2;
					break;
					IL_0138:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 25 : 20);
						break;
					}
					goto IL_00eb;
					IL_00eb:
					num = 21;
					break;
					IL_035b:
					num = 23;
					break;
				}
			}
		}
	}
}
