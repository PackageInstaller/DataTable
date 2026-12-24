namespace VGame.UniScript.Impl
{
	[Name("使用Token", 0)]
	[MemoryPackable(GenerateType.Object)]
	public class AT_UseToken : SimpleTask, IMemoryPackable<AT_UseToken>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class AT_UseTokenFormatter : MemoryPackFormatter<AT_UseToken>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_UseToken value)
			{
				AT_UseToken.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref AT_UseToken value)
			{
				AT_UseToken.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("t")]
		[MemoryPackOrder(0)]
		[ArgIndex(0)]
		public cfg.token.ETokenType type;

		[fsSerializeAs("n")]
		[MemoryPackOrder(1)]
		[ArgIndex(1)]
		public int num = 1;

		static AT_UseToken()
		{
			AT_UseToken.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 3:
					if (!MemoryPackFormatterProvider.IsRegistered<cfg.token.ETokenType>())
					{
						num = 1;
						continue;
					}
					return;
				case 1:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.token.ETokenType>)(new UnmanagedFormatter<cfg.token.ETokenType>()));
					return;
				case 4:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_UseToken[]>)(new ArrayFormatter<AT_UseToken>()));
					break;
				default:
					if (!MemoryPackFormatterProvider.IsRegistered<AT_UseToken>())
					{
						num = 2;
						continue;
					}
					goto IL_0058;
				case 5:
					if (!MemoryPackFormatterProvider.IsRegistered<AT_UseToken[]>())
					{
						num = 4;
						continue;
					}
					break;
				case 2:
					{
						MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_UseToken>)(new AT_UseTokenFormatter()));
						goto IL_0058;
					}
					IL_0058:
					num = 5;
					continue;
				}
				num = 3;
			}
		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_UseToken? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref AT_UseToken? value)
		{
			int num = 34;
			byte b = default;
			bool isUserDisabled = default;
			cfg.token.ETokenType eTokenType = default;
			int num2 = default;
			byte b2 = default;
			int num3 = default;
			AT_UseToken aT_UseToken = default;
			while (true)
			{
				switch (num)
				{
				case 19:
					if (2 <= b)
					{
						num = 7;
						break;
					}
					goto IL_03d0;
				case 25:
					if (value != null)
					{
						goto IL_0275;
					}
					goto IL_04c5;
				case 14:
					if (3 <= b)
					{
						num = 8;
						break;
					}
					goto IL_03dc;
				case 10:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != (1))
					{
						num = 32;
						break;
					}
					goto IL_0490;
				case 24:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, cfg.token.ETokenType, int>(out isUserDisabled, out eTokenType, out num2);
					goto IL_04c5;
				case 29:
					value._isUserDisabled = isUserDisabled;
					goto IL_0173;
				case 2:
					isUserDisabled = value._isUserDisabled;
					eTokenType = value.type;
					num2 = value.num;
					goto IL_0391;
				case 30:
					num = ((value != null) ? 5 : 24);
					break;
				case 5:
					isUserDisabled = value._isUserDisabled;
					eTokenType = value.type;
					num2 = value.num;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.token.ETokenType>(out eTokenType);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_0275;
				case 8:
					value.num = num2;
					goto IL_03dc;
				case 9:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(AT_UseToken)), ((b2)), ((b)));
					goto IL_03dc;
				case 18:
					if ((1) <= b)
					{
						num = 11;
						break;
					}
					goto IL_0427;
				case 32:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.token.ETokenType>(out eTokenType);
					if (b != 2)
					{
						num = 6;
						break;
					}
					goto IL_0490;
				case 26:
					value._isUserDisabled = isUserDisabled;
					value.type = eTokenType;
					value.num = num2;
					goto IL_03dc;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num3 = ((!MemoryPackSerializer.release) ? 3 : 3);
						num = 22;
					}
					else
					{
						num = 0;
					}
					break;
				case 20:
					if (2 <= b)
					{
						num = 3;
						break;
					}
					goto IL_0433;
				case 7:
					value.type = eTokenType;
					goto IL_03d0;
				case 12:
					isUserDisabled = (byte)(0) != 0;
					eTokenType = (cfg.token.ETokenType)(0);
					num2 = 0;
					goto IL_0391;
				case 0:
					value = null;
					goto IL_03dc;
				case 4:
				{
					AT_UseToken? obj = value;
					if (obj == null)
					{
						aT_UseToken = obj;
						num = 33;
					}
					else
					{
						aT_UseToken = obj;
						num = 13;
					}
					break;
				}
				case 11:
					value._isUserDisabled = isUserDisabled;
					goto IL_0427;
				case 33:
					return;
				case 1:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					_ = 3;
					goto IL_0490;
				case 17:
					num = ((b <= b2) ? 15 : 9);
					break;
				case 16:
					if (3 <= b)
					{
						num = 31;
						break;
					}
					goto IL_03dc;
				case 15:
					num = ((value != null) ? 2 : 12);
					break;
				case 6:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 3)
					{
					}
					goto IL_0490;
				case 23:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 29;
						break;
					}
					goto IL_0173;
				case 22:
					b2 = (byte)num3;
					num = ((b == b2) ? 30 : 17);
					break;
				case 3:
					value.type = eTokenType;
					goto IL_0433;
				case 21:
					value = new AT_UseToken();
					num = ((!MemoryPackSerializer.release) ? 23 : 18);
					break;
				case 27:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.token.ETokenType>(out eTokenType);
					if (b != 2)
					{
						num = 1;
						break;
					}
					goto IL_0490;
				case 28:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != (1))
					{
						num = 27;
						break;
					}
					goto IL_0490;
				case 31:
					value.num = num2;
					goto IL_03dc;
				case 13:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(aT_UseToken)).OnAfterDeserialize();
						return;
					}
					IL_0490:
					num = 25;
					break;
					IL_0427:
					num = 20;
					break;
					IL_03d0:
					num = 14;
					break;
					IL_03dc:
					num = 4;
					break;
					IL_0391:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 28 : 10);
						break;
					}
					goto IL_0490;
					IL_0275:
					num = 26;
					break;
					IL_04c5:
					num = 21;
					break;
					IL_0433:
					num = 16;
					break;
					IL_0173:
					num = 19;
					break;
				}
			}
		}
	}
}
