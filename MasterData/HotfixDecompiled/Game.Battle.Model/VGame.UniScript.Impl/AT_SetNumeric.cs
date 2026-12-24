namespace VGame.UniScript.Impl
{
	[Name("写数值", 0)]
	[MemoryPackable(GenerateType.Object)]
	public class AT_SetNumeric : SimpleTask, IMemoryPackable<AT_SetNumeric>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class AT_SetNumericFormatter : MemoryPackFormatter<AT_SetNumeric>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_SetNumeric value)
			{
				AT_SetNumeric.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref AT_SetNumeric value)
			{
				AT_SetNumeric.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("nid")]
		[MemoryPackOrder(0)]
		public cfg.numeric.ENumericId numericId;

		[fsSerializeAs("v")]
		[MemoryPackOrder(1)]
		public FP value;

		[fsSerializeAs("se")]
		[MemoryPackOrder(2)]
		public bool setEnemy;

		static AT_SetNumeric()
		{
			AT_SetNumeric.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2301_default;
			__obf_state_2301_0:
				if (!MemoryPackFormatterProvider.IsRegistered<cfg.numeric.ENumericId>())
				{
					goto __obf_state_2301_5;
				}
				return;
			__obf_state_2301_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_SetNumeric[]>)(new ArrayFormatter<AT_SetNumeric>()));
				goto IL_009d;
			__obf_state_2301_default:
				if (!MemoryPackFormatterProvider.IsRegistered<AT_SetNumeric>())
				{
					goto __obf_state_2301_4;
				}
				goto IL_0050;
			__obf_state_2301_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_SetNumeric>)(new AT_SetNumericFormatter()));
				goto IL_0050;
			__obf_state_2301_3:
				if (!MemoryPackFormatterProvider.IsRegistered<AT_SetNumeric[]>())
				{
					goto __obf_state_2301_2;
				}
				goto IL_009d;
			__obf_state_2301_5:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.numeric.ENumericId>)(new UnmanagedFormatter<cfg.numeric.ENumericId>()));
					return;
				}
			IL_009d:
				goto __obf_state_2301_0;
			IL_0050:
				goto __obf_state_2301_3;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_SetNumeric? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? (4) : (4));
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled, in value.numericId, in value.value, in value.setEnemy);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref AT_SetNumeric? value)
		{
			int num = 22;
			byte b = default;
			byte b2 = default;
			bool isUserDisabled = default;
			int num3 = default;
			bool flag = default;
			cfg.numeric.ENumericId eNumericId = default;
			FP fP = default;
			AT_SetNumeric aT_SetNumeric = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 41:
					num = ((b > b2) ? 34 : 20);
					break;
				case 0:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != (1))
					{
						num = 25;
						break;
					}
					goto IL_02cf;
				case 17:
					value = new AT_SetNumeric();
					num = ((!MemoryPackSerializer.release) ? 10 : 7);
					break;
				case 28:
					b2 = (byte)num3;
					num = ((b == b2) ? 30 : 41);
					break;
				case 7:
					if ((1) <= b)
					{
						num = 23;
						break;
					}
					goto IL_0169;
				case 33:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					_ = 4;
					goto IL_02cf;
				case 2:
					if (value == null)
					{
						goto IL_01f4;
					}
					goto IL_03a9;
				case 37:
					num2 = ExprUtility.Add((2018297415), (-2018297411));
					goto IL_067b;
				case 4:
					value._isUserDisabled = isUserDisabled;
					goto IL_05a1;
				case 32:
					value._isUserDisabled = isUserDisabled;
					value.numericId = eNumericId;
					value.value = fP;
					value.setEnemy = flag;
					goto IL_03ff;
				case 9:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 38;
						break;
					}
					goto IL_03ff;
				case 35:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					if (b != 4)
					{
					}
					goto IL_02cf;
				case 40:
					if (4 <= b)
					{
						num = 16;
						break;
					}
					goto IL_03ff;
				case 27:
					isUserDisabled = value._isUserDisabled;
					eNumericId = value.numericId;
					fP = value.value;
					flag = value.setEnemy;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.numeric.ENumericId>(out eNumericId);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					goto IL_03a9;
				case 8:
					value.numericId = eNumericId;
					goto IL_0111;
				case 18:
					num2 = 4;
					goto IL_067b;
				case 39:
					if (2 <= b)
					{
						num = 8;
						break;
					}
					goto IL_0111;
				case 24:
					value = null;
					goto IL_03ff;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = ((!MemoryPackSerializer.release) ? 37 : 18);
					}
					else
					{
						num = 24;
					}
					break;
				case 15:
					value.value = fP;
					goto IL_012f;
				case 25:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.numeric.ENumericId>(out eNumericId);
					if (b != 2)
					{
						num = 31;
						break;
					}
					goto IL_02cf;
				case 23:
					value._isUserDisabled = isUserDisabled;
					goto IL_0169;
				case 29:
					if (3 <= b)
					{
						num = 15;
						break;
					}
					goto IL_012f;
				case 21:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.numeric.ENumericId>(out eNumericId);
					if (b != 2)
					{
						num = 14;
						break;
					}
					goto IL_02cf;
				case 34:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(AT_SetNumeric)), ((b2)), ((b)));
					goto IL_03ff;
				case 16:
					value.setEnemy = flag;
					goto IL_03ff;
				case 1:
					value.value = fP;
					goto IL_0462;
				case 10:
					if ((1) <= b)
					{
						num = 4;
						break;
					}
					goto IL_05a1;
				case 12:
					if (2 <= b)
					{
						num = 19;
						break;
					}
					goto IL_056e;
				case 19:
					value.numericId = eNumericId;
					goto IL_056e;
				case 14:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP);
					if (b != 3)
					{
						num = 35;
						break;
					}
					goto IL_02cf;
				case 31:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP);
					if (b != 3)
					{
						num = 33;
						break;
					}
					goto IL_02cf;
				case 42:
					return;
				case 13:
					isUserDisabled = (byte)(0) != 0;
					eNumericId = (cfg.numeric.ENumericId)(0);
					fP = default;
					flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					goto IL_04a4;
				case 30:
					num = ((value != null) ? 27 : 36);
					break;
				case 11:
					isUserDisabled = value._isUserDisabled;
					eNumericId = value.numericId;
					fP = value.value;
					flag = value.setEnemy;
					goto IL_04a4;
				case 3:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != (1))
					{
						num = 21;
						break;
					}
					goto IL_02cf;
				case 20:
					num = ((value == null) ? 13 : 11);
					break;
				case 36:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, cfg.numeric.ENumericId, FP, bool>(out isUserDisabled, out eNumericId, out fP, out flag);
					goto IL_01f4;
				case 6:
					if (3 <= b)
					{
						num = 1;
						break;
					}
					goto IL_0462;
				case 38:
					value.setEnemy = flag;
					goto IL_03ff;
				case 5:
				{
					AT_SetNumeric? obj = value;
					if (obj == null)
					{
						aT_SetNumeric = obj;
						num = 42;
					}
					else
					{
						aT_SetNumeric = obj;
						num = 26;
					}
					break;
				}
				case 26:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(aT_SetNumeric)).OnAfterDeserialize();
						return;
					}
					IL_0111:
					num = 29;
					break;
					IL_04a4:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 3 : 0);
						break;
					}
					goto IL_02cf;
					IL_03ff:
					num = 5;
					break;
					IL_05a1:
					num = 39;
					break;
					IL_067b:
					num3 = num2;
					num = 28;
					break;
					IL_056e:
					num = 6;
					break;
					IL_0462:
					num = 40;
					break;
					IL_03a9:
					num = 32;
					break;
					IL_01f4:
					num = 17;
					break;
					IL_012f:
					num = 9;
					break;
					IL_0169:
					num = 12;
					break;
					IL_02cf:
					num = 2;
					break;
				}
			}
		}
	}
}
