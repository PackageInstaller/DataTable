namespace VGame.UniScript.Impl
{
	[Name("设置即将修改的Token", 0)]
	[MemoryPackable(GenerateType.Object)]
	public class AT_SetPreModifyToken : SimpleTask, IMemoryPackable<AT_SetPreModifyToken>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class AT_SetPreModifyTokenFormatter : MemoryPackFormatter<AT_SetPreModifyToken>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_SetPreModifyToken value)
			{
				AT_SetPreModifyToken.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref AT_SetPreModifyToken value)
			{
				AT_SetPreModifyToken.Deserialize(ref reader, ref value);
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

		static AT_SetPreModifyToken()
		{
			AT_SetPreModifyToken.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2303_default;
			__obf_state_2303_4:
				if (!MemoryPackFormatterProvider.IsRegistered<AT_SetPreModifyToken[]>())
				{
					goto __obf_state_2303_3;
				}
				goto IL_00ae;
			__obf_state_2303_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_SetPreModifyToken[]>)(new ArrayFormatter<AT_SetPreModifyToken>()));
				goto IL_00ae;
			__obf_state_2303_1:
				if (!MemoryPackFormatterProvider.IsRegistered<cfg.token.ETokenType>())
				{
					goto __obf_state_2303_0;
				}
				return;
			__obf_state_2303_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.token.ETokenType>)(new UnmanagedFormatter<cfg.token.ETokenType>()));
				return;
			__obf_state_2303_default:
				if (!MemoryPackFormatterProvider.IsRegistered<AT_SetPreModifyToken>())
				{
					goto __obf_state_2303_2;
				}
				goto IL_0055;
			__obf_state_2303_2:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_SetPreModifyToken>)(new AT_SetPreModifyTokenFormatter()));
					goto IL_0055;
				}
			IL_0055:
				goto __obf_state_2303_4;
			IL_00ae:
				goto __obf_state_2303_1;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_SetPreModifyToken? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref AT_SetPreModifyToken? value)
		{
			int num = 25;
			byte b2 = default;
			byte b = default;
			cfg.token.ETokenType eTokenType = default;
			bool isUserDisabled = default;
			int num3 = default;
			int num2 = default;
			AT_SetPreModifyToken aT_SetPreModifyToken = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(AT_SetPreModifyToken)), ((b2)), ((b)));
					goto IL_00d0;
				case 2:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 8;
						break;
					}
					goto IL_04f3;
				case 10:
					value.type = eTokenType;
					goto IL_0513;
				case 34:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != (1))
					{
						num = 15;
						break;
					}
					goto IL_04b6;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 3;
						break;
					}
					num3 = ((!MemoryPackSerializer.release) ? 3 : 3);
					num = 9;
					break;
				case 6:
					value = new AT_SetPreModifyToken();
					num = (MemoryPackSerializer.release ? 2 : 11);
					break;
				case 29:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, cfg.token.ETokenType, int>(out isUserDisabled, out eTokenType, out num2);
					goto IL_01f9;
				case 31:
					num = ((value == null) ? 12 : 32);
					break;
				case 13:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					_ = 3;
					goto IL_04b6;
				case 30:
					value.type = eTokenType;
					goto IL_01a5;
				case 21:
				{
					AT_SetPreModifyToken? obj = value;
					if (obj == null)
					{
						aT_SetPreModifyToken = obj;
						num = 18;
					}
					else
					{
						aT_SetPreModifyToken = obj;
						num = 16;
					}
					break;
				}
				case 19:
					isUserDisabled = value._isUserDisabled;
					eTokenType = value.type;
					num2 = value.num;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.token.ETokenType>(out eTokenType);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_0263;
				case 17:
					if (3 <= b)
					{
						num = 5;
						break;
					}
					goto IL_00d0;
				case 28:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 33;
						break;
					}
					goto IL_04b6;
				case 20:
					num = ((value == null) ? 29 : 19);
					break;
				case 0:
					value._isUserDisabled = isUserDisabled;
					goto IL_00b8;
				case 27:
					value.num = num2;
					goto IL_00d0;
				case 26:
					value._isUserDisabled = isUserDisabled;
					value.type = eTokenType;
					value.num = num2;
					goto IL_00d0;
				case 18:
					return;
				case 9:
					b2 = (byte)num3;
					num = ((b == b2) ? 20 : 4);
					break;
				case 15:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.token.ETokenType>(out eTokenType);
					if (b != 2)
					{
						num = 13;
						break;
					}
					goto IL_04b6;
				case 22:
					if (2 <= b)
					{
						num = 30;
						break;
					}
					goto IL_01a5;
				case 23:
					if (2 <= b)
					{
						num = 10;
						break;
					}
					goto IL_0513;
				case 8:
					value._isUserDisabled = isUserDisabled;
					goto IL_04f3;
				case 14:
					if (3 <= b)
					{
						num = 27;
						break;
					}
					goto IL_00d0;
				case 12:
					isUserDisabled = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					eTokenType = (cfg.token.ETokenType)(0);
					num2 = 0;
					goto IL_050b;
				case 32:
					isUserDisabled = value._isUserDisabled;
					eTokenType = value.type;
					num2 = value.num;
					goto IL_050b;
				case 33:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.token.ETokenType>(out eTokenType);
					if (b != 2)
					{
						num = 24;
						break;
					}
					goto IL_04b6;
				case 4:
					num = ((b > b2) ? 1 : 31);
					break;
				case 11:
					if ((1) <= b)
					{
						num = 0;
						break;
					}
					goto IL_00b8;
				case 3:
					value = null;
					goto IL_00d0;
				case 7:
					if (value == null)
					{
						goto IL_01f9;
					}
					goto IL_0263;
				case 24:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 3)
					{
					}
					goto IL_04b6;
				case 5:
					value.num = num2;
					goto IL_00d0;
				case 16:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(aT_SetPreModifyToken)).OnAfterDeserialize();
						return;
					}
					IL_00d0:
					num = 21;
					break;
					IL_04f3:
					num = 23;
					break;
					IL_050b:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 28 : 34);
						break;
					}
					goto IL_04b6;
					IL_01a5:
					num = 17;
					break;
					IL_01f9:
					num = 6;
					break;
					IL_00b8:
					num = 22;
					break;
					IL_04b6:
					num = 7;
					break;
					IL_0513:
					num = 14;
					break;
					IL_0263:
					num = 26;
					break;
				}
			}
		}
	}
}
