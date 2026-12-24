namespace VGame.UniScript.Impl
{
	[Name("添加Token", 0)]
	[MemoryPackable(GenerateType.Object)]
	[Obsolete]
	public class AT_AddToken : SimpleTask, IMemoryPackable<AT_AddToken>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class AT_AddTokenFormatter : MemoryPackFormatter<AT_AddToken>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_AddToken value)
			{
				AT_AddToken.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref AT_AddToken value)
			{
				AT_AddToken.Deserialize(ref reader, ref value);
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

		static AT_AddToken()
		{
			AT_AddToken.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 5:
					if (!MemoryPackFormatterProvider.IsRegistered<cfg.token.ETokenType>())
					{
						num = 2;
						continue;
					}
					return;
				default:
					if (!MemoryPackFormatterProvider.IsRegistered<AT_AddToken>())
					{
						num = 4;
						continue;
					}
					break;
				case 4:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_AddToken>)(new AT_AddTokenFormatter()));
					break;
				case 2:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.token.ETokenType>)(new UnmanagedFormatter<cfg.token.ETokenType>()));
					return;
				case 1:
					if (!MemoryPackFormatterProvider.IsRegistered<AT_AddToken[]>())
					{
						num = 3;
						continue;
					}
					goto IL_009e;
				case 3:
					{
						MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_AddToken[]>)(new ArrayFormatter<AT_AddToken>()));
						goto IL_009e;
					}
					IL_009e:
					num = 5;
					continue;
				}
				num = 1;
			}
		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_AddToken? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref AT_AddToken? value)
		{
			int num = 5;
			byte b = default;
			int num3 = default;
			cfg.token.ETokenType eTokenType = default;
			bool isUserDisabled = default;
			int num2 = default;
			AT_AddToken aT_AddToken = default;
			byte b2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num3 = ((!MemoryPackSerializer.release) ? 3 : 3);
						num = 9;
					}
					else
					{
						num = 23;
					}
					break;
				case 18:
					value.type = eTokenType;
					goto IL_0185;
				case 31:
					isUserDisabled = value._isUserDisabled;
					eTokenType = value.type;
					num2 = value.num;
					goto IL_00ef;
				case 2:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, cfg.token.ETokenType, int>(out isUserDisabled, out eTokenType, out num2);
					goto IL_0501;
				case 30:
					value.type = eTokenType;
					goto IL_00d7;
				case 23:
					value = null;
					goto IL_03f2;
				case 8:
				{
					AT_AddToken? obj = value;
					if (obj == null)
					{
						aT_AddToken = obj;
						num = 27;
					}
					else
					{
						aT_AddToken = obj;
						num = 32;
					}
					break;
				}
				case 20:
					if ((1) <= b)
					{
						num = 13;
						break;
					}
					goto IL_0379;
				case 7:
					if (3 <= b)
					{
						num = 3;
						break;
					}
					goto IL_03f2;
				case 33:
					if (2 <= b)
					{
						num = 30;
						break;
					}
					goto IL_00d7;
				case 17:
					if (3 <= b)
					{
						num = 0;
						break;
					}
					goto IL_03f2;
				case 13:
					value._isUserDisabled = isUserDisabled;
					goto IL_0379;
				case 11:
					if (value != null)
					{
						goto IL_03e6;
					}
					goto IL_0501;
				case 15:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 3)
					{
					}
					goto IL_0486;
				case 26:
					num = ((b > b2) ? 12 : 28);
					break;
				case 6:
					value._isUserDisabled = isUserDisabled;
					value.type = eTokenType;
					value.num = num2;
					goto IL_03f2;
				case 25:
					if (2 <= b)
					{
						num = 18;
						break;
					}
					goto IL_0185;
				case 4:
					isUserDisabled = value._isUserDisabled;
					eTokenType = value.type;
					num2 = value.num;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.token.ETokenType>(out eTokenType);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_03e6;
				case 14:
					isUserDisabled = (byte)(0) != 0;
					eTokenType = (cfg.token.ETokenType)(0);
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00ef;
				case 16:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != (1))
					{
						num = 1;
						break;
					}
					goto IL_0486;
				case 34:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.token.ETokenType>(out eTokenType);
					if (b != 2)
					{
						num = 21;
						break;
					}
					goto IL_0486;
				case 21:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					_ = 3;
					goto IL_0486;
				case 1:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.token.ETokenType>(out eTokenType);
					if (b != 2)
					{
						num = 15;
						break;
					}
					goto IL_0486;
				case 22:
					value = new AT_AddToken();
					num = ((!MemoryPackSerializer.release) ? 29 : 20);
					break;
				case 0:
					value.num = num2;
					goto IL_03f2;
				case 9:
					b2 = (byte)num3;
					num = ((b != b2) ? 26 : 19);
					break;
				case 28:
					num = ((value == null) ? 14 : 31);
					break;
				case 24:
					value._isUserDisabled = isUserDisabled;
					goto IL_019e;
				case 12:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(AT_AddToken)), ((b2)), ((b)));
					goto IL_03f2;
				case 10:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != (1))
					{
						num = 34;
						break;
					}
					goto IL_0486;
				case 3:
					value.num = num2;
					goto IL_03f2;
				case 29:
					if ((1) <= b)
					{
						num = 24;
						break;
					}
					goto IL_019e;
				case 27:
					return;
				case 19:
					num = ((value == null) ? 2 : 4);
					break;
				case 32:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(aT_AddToken)).OnAfterDeserialize();
						return;
					}
					IL_00ef:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 10 : 16);
						break;
					}
					goto IL_0486;
					IL_019e:
					num = 33;
					break;
					IL_0185:
					num = 17;
					break;
					IL_0379:
					num = 25;
					break;
					IL_0486:
					num = 11;
					break;
					IL_03f2:
					num = 8;
					break;
					IL_00d7:
					num = 7;
					break;
					IL_0501:
					num = 22;
					break;
					IL_03e6:
					num = 6;
					break;
				}
			}
		}
	}
}
