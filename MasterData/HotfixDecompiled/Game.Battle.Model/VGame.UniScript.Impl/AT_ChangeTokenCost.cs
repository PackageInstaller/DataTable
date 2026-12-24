namespace VGame.UniScript.Impl
{
	[Name("修改Token消耗", 0)]
	[MemoryPackable(GenerateType.Object)]
	public class AT_ChangeTokenCost : SimpleTask, IMemoryPackable<AT_ChangeTokenCost>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class AT_ChangeTokenCostFormatter : MemoryPackFormatter<AT_ChangeTokenCost>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_ChangeTokenCost value)
			{
				AT_ChangeTokenCost.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref AT_ChangeTokenCost value)
			{
				AT_ChangeTokenCost.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("t")]
		[MemoryPackOrder(0)]
		[ArgIndex(0)]
		public cfg.token.ETokenType type;

		[fsSerializeAs("n")]
		[MemoryPackOrder(1)]
		[ArgIndex(1)]
		public int num;

		static AT_ChangeTokenCost()
		{
			AT_ChangeTokenCost.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2265_default;
			__obf_state_2265_0:
				if (!MemoryPackFormatterProvider.IsRegistered<cfg.token.ETokenType>())
				{
					goto __obf_state_2265_4;
				}
				return;
			__obf_state_2265_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_ChangeTokenCost[]>)(new ArrayFormatter<AT_ChangeTokenCost>()));
				goto IL_0037;
			__obf_state_2265_default:
				if (!MemoryPackFormatterProvider.IsRegistered<AT_ChangeTokenCost>())
				{
					goto __obf_state_2265_1;
				}
				goto IL_003f;
			__obf_state_2265_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_ChangeTokenCost>)(new AT_ChangeTokenCostFormatter()));
				goto IL_003f;
			__obf_state_2265_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.token.ETokenType>)(new UnmanagedFormatter<cfg.token.ETokenType>()));
				return;
			__obf_state_2265_2:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<AT_ChangeTokenCost[]>())
					{
						goto __obf_state_2265_3;
					}
					goto IL_0037;
				}
			IL_0037:
				goto __obf_state_2265_0;
			IL_003f:
				goto __obf_state_2265_2;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_ChangeTokenCost? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 3 : 3);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled, in value.type, in value.num);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref AT_ChangeTokenCost? value)
		{
			int num = 6;
			byte b = default;
			byte b2 = default;
			AT_ChangeTokenCost aT_ChangeTokenCost = default;
			bool isUserDisabled = default;
			cfg.token.ETokenType eTokenType = default;
			int num2 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 8:
					if (2 <= b)
					{
						num = 34;
						break;
					}
					goto IL_01b9;
				case 25:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(AT_ChangeTokenCost)), ((b2)), ((b)));
					goto IL_04b5;
				case 10:
					if (value != null)
					{
						goto IL_03cd;
					}
					goto IL_04f1;
				case 13:
				{
					AT_ChangeTokenCost? obj = value;
					if (obj == null)
					{
						aT_ChangeTokenCost = obj;
						num = 33;
					}
					else
					{
						aT_ChangeTokenCost = obj;
						num = 26;
					}
					break;
				}
				case 21:
					value._isUserDisabled = isUserDisabled;
					goto IL_028a;
				case 17:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 21;
						break;
					}
					goto IL_028a;
				case 12:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.token.ETokenType>(out eTokenType);
					if (b != 2)
					{
						num = 18;
						break;
					}
					goto IL_02de;
				case 4:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 3)
					{
					}
					goto IL_02de;
				case 1:
					value.type = eTokenType;
					goto IL_04d9;
				case 30:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, cfg.token.ETokenType, int>(out isUserDisabled, out eTokenType, out num2);
					goto IL_04f1;
				case 18:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					_ = 3;
					goto IL_02de;
				case 2:
					isUserDisabled = value._isUserDisabled;
					eTokenType = value.type;
					num2 = value.num;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.token.ETokenType>(out eTokenType);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_03cd;
				case 3:
					value.num = num2;
					goto IL_04b5;
				case 15:
					num = ((value != null) ? 20 : 29);
					break;
				case 5:
					value = new AT_ChangeTokenCost();
					num = ((!MemoryPackSerializer.release) ? 17 : 14);
					break;
				case 23:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.token.ETokenType>(out eTokenType);
					if (b != 2)
					{
						num = 4;
						break;
					}
					goto IL_02de;
				case 11:
					if (3 <= b)
					{
						num = 31;
						break;
					}
					goto IL_04b5;
				case 32:
					b2 = (byte)num3;
					num = ((b != b2) ? 28 : 0);
					break;
				case 20:
					isUserDisabled = value._isUserDisabled;
					eTokenType = value.type;
					num2 = value.num;
					goto IL_03c2;
				case 31:
					value.num = num2;
					goto IL_04b5;
				case 0:
					num = ((value != null) ? 2 : 30);
					break;
				case 7:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != (1))
					{
						num = 23;
						break;
					}
					goto IL_02de;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 9;
						break;
					}
					num3 = (MemoryPackSerializer.release ? 3 : 3);
					num = 32;
					break;
				case 24:
					if (3 <= b)
					{
						num = 3;
						break;
					}
					goto IL_04b5;
				case 27:
					value._isUserDisabled = isUserDisabled;
					goto IL_00e3;
				case 34:
					value.type = eTokenType;
					goto IL_01b9;
				case 29:
					isUserDisabled = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					eTokenType = (cfg.token.ETokenType)ExprUtility.Multiply((-1691519837), (0));
					num2 = 0;
					goto IL_03c2;
				case 16:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != (1))
					{
						num = 12;
						break;
					}
					goto IL_02de;
				case 28:
					num = ((b > b2) ? 25 : 15);
					break;
				case 14:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 27;
						break;
					}
					goto IL_00e3;
				case 33:
					return;
				case 9:
					value = null;
					goto IL_04b5;
				case 22:
					if (2 <= b)
					{
						num = 1;
						break;
					}
					goto IL_04d9;
				case 19:
					value._isUserDisabled = isUserDisabled;
					value.type = eTokenType;
					value.num = num2;
					goto IL_04b5;
				case 26:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(aT_ChangeTokenCost)).OnAfterDeserialize();
						return;
					}
					IL_01b9:
					num = 11;
					break;
					IL_03cd:
					num = 19;
					break;
					IL_04f1:
					num = 5;
					break;
					IL_00e3:
					num = 8;
					break;
					IL_04d9:
					num = 24;
					break;
					IL_03c2:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 16 : 7);
						break;
					}
					goto IL_02de;
					IL_02de:
					num = 10;
					break;
					IL_04b5:
					num = 13;
					break;
					IL_028a:
					num = 22;
					break;
				}
			}
		}
	}
}
