namespace VGame.UniScript.Impl
{
	[Name("检测Token分类", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/条件")]
	[MemoryPackable(GenerateType.Object)]
	public class CT_CheckTokenFlag : ConditionTask, IMemoryPackable<CT_CheckTokenFlag>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class CT_CheckTokenFlagFormatter : MemoryPackFormatter<CT_CheckTokenFlag>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CT_CheckTokenFlag value)
			{
				CT_CheckTokenFlag.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref CT_CheckTokenFlag value)
			{
				CT_CheckTokenFlag.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("t")]
		[MemoryPackOrder(0)]
		public cfg.token.ETokenType Type;

		[fsSerializeAs("f")]
		[MemoryPackOrder(1)]
		public cfg.token.ETokenFlag Flag;

		static CT_CheckTokenFlag()
		{
			CT_CheckTokenFlag.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2049_default;
			__obf_state_2049_default:
				if (!MemoryPackFormatterProvider.IsRegistered<CT_CheckTokenFlag>())
				{
					goto __obf_state_2049_0;
				}
				goto IL_006b;
			__obf_state_2049_7:
				if (!MemoryPackFormatterProvider.IsRegistered<cfg.token.ETokenType>())
				{
					goto __obf_state_2049_2;
				}
				goto IL_00c1;
			__obf_state_2049_4:
				if (!MemoryPackFormatterProvider.IsRegistered<cfg.token.ETokenFlag>())
				{
					goto __obf_state_2049_3;
				}
				return;
			__obf_state_2049_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.token.ETokenFlag>)(new UnmanagedFormatter<cfg.token.ETokenFlag>()));
				return;
			__obf_state_2049_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.token.ETokenType>)(new UnmanagedFormatter<cfg.token.ETokenType>()));
				goto IL_00c1;
			__obf_state_2049_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CT_CheckTokenFlag>)(new CT_CheckTokenFlagFormatter()));
				goto IL_006b;
			__obf_state_2049_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CT_CheckTokenFlag[]>)(new ArrayFormatter<CT_CheckTokenFlag>()));
				goto IL_00dd;
			__obf_state_2049_1:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<CT_CheckTokenFlag[]>())
					{
						goto __obf_state_2049_5;
					}
					goto IL_00dd;
				}
			IL_00c1:
				goto __obf_state_2049_4;
			IL_00dd:
				goto __obf_state_2049_7;
			IL_006b:
				goto __obf_state_2049_1;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CT_CheckTokenFlag? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? (4) : ExprUtility.Add((2018297415), (-2018297411)));
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled, in value.Invert, in value.Type, in value.Flag);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CT_CheckTokenFlag? value)
		{
			int num = 1;
			byte b = default;
			bool isUserDisabled = default;
			bool invert = default;
			cfg.token.ETokenType eTokenType = default;
			cfg.token.ETokenFlag flag = default;
			byte b2 = default;
			int num2 = default;
			CT_CheckTokenFlag cT_CheckTokenFlag = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				case 21:
					if (2 <= b)
					{
						num = 19;
						break;
					}
					goto IL_04c8;
				case 7:
					num3 = 4;
					goto IL_0697;
				case 14:
					isUserDisabled = value._isUserDisabled;
					invert = value.Invert;
					eTokenType = value.Type;
					flag = value.Flag;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.token.ETokenType>(out eTokenType);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.token.ETokenFlag>(out flag);
					goto IL_0269;
				case 2:
					isUserDisabled = (byte)(0) != 0;
					invert = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					eTokenType = (cfg.token.ETokenType)(0);
					flag = (cfg.token.ETokenFlag)(0);
					goto IL_0520;
				case 37:
					if (3 <= b)
					{
						num = 13;
						break;
					}
					goto IL_05f0;
				case 3:
					num = ((value == null) ? 38 : 14);
					break;
				case 18:
					num = ((value == null) ? 2 : 26);
					break;
				case 42:
					if (4 <= b)
					{
						num = 16;
						break;
					}
					goto IL_059a;
				case 5:
					b2 = (byte)num2;
					num = ((b != b2) ? 12 : 3);
					break;
				case 11:
					value._isUserDisabled = isUserDisabled;
					goto IL_04a4;
				case 38:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, bool, cfg.token.ETokenType, cfg.token.ETokenFlag>(out isUserDisabled, out invert, out eTokenType, out flag);
					goto IL_040f;
				case 23:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					if (b != 2)
					{
						num = 4;
						break;
					}
					goto IL_0192;
				case 30:
					num3 = 4;
					goto IL_0697;
				case 40:
					if ((1) <= b)
					{
						num = 11;
						break;
					}
					goto IL_04a4;
				case 31:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != (1))
					{
						num = 0;
						break;
					}
					goto IL_0192;
				case 17:
					value = new CT_CheckTokenFlag();
					num = ((!MemoryPackSerializer.release) ? 40 : 9);
					break;
				case 25:
					value._isUserDisabled = isUserDisabled;
					value.Invert = invert;
					value.Type = eTokenType;
					value.Flag = flag;
					goto IL_059a;
				case 16:
					value.Flag = flag;
					goto IL_059a;
				case 13:
					value.Type = eTokenType;
					goto IL_05f0;
				case 10:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != (1))
					{
						num = 23;
						break;
					}
					goto IL_0192;
				case 15:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.token.ETokenType>(out eTokenType);
					if (b != 3)
					{
						num = 8;
						break;
					}
					goto IL_0192;
				case 4:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.token.ETokenType>(out eTokenType);
					if (b != 3)
					{
						num = 39;
						break;
					}
					goto IL_0192;
				case 0:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					if (b != 2)
					{
						num = 15;
						break;
					}
					goto IL_0192;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = (MemoryPackSerializer.release ? 30 : 7);
					}
					else
					{
						num = 36;
					}
					break;
				case 6:
					value._isUserDisabled = isUserDisabled;
					goto IL_02a7;
				case 41:
					if (2 <= b)
					{
						num = 20;
						break;
					}
					goto IL_00bf;
				case 33:
					return;
				case 9:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 6;
						break;
					}
					goto IL_02a7;
				case 36:
					value = null;
					goto IL_059a;
				case 32:
					if (value != null)
					{
						goto IL_0269;
					}
					goto IL_040f;
				case 8:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.token.ETokenFlag>(out flag);
					ExprUtility.Add((2018297415), (-2018297411));
					goto IL_0192;
				case 20:
					value.Invert = invert;
					goto IL_00bf;
				case 24:
					if (3 <= b)
					{
						num = 28;
						break;
					}
					goto IL_03a7;
				case 19:
					value.Invert = invert;
					goto IL_04c8;
				case 29:
				{
					CT_CheckTokenFlag? obj = value;
					if (obj == null)
					{
						cT_CheckTokenFlag = obj;
						num = 33;
					}
					else
					{
						cT_CheckTokenFlag = obj;
						num = 22;
					}
					break;
				}
				case 28:
					value.Type = eTokenType;
					goto IL_03a7;
				case 39:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.token.ETokenFlag>(out flag);
					if (b != 4)
					{
					}
					goto IL_0192;
				case 12:
					num = ((b <= b2) ? 18 : 27);
					break;
				case 27:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(CT_CheckTokenFlag)), ((b2)), ((b)));
					goto IL_059a;
				case 26:
					isUserDisabled = value._isUserDisabled;
					invert = value.Invert;
					eTokenType = value.Type;
					flag = value.Flag;
					goto IL_0520;
				case 35:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 34;
						break;
					}
					goto IL_059a;
				case 34:
					value.Flag = flag;
					goto IL_059a;
				case 22:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(cT_CheckTokenFlag)).OnAfterDeserialize();
						return;
					}
					IL_040f:
					num = 17;
					break;
					IL_04a4:
					num = 41;
					break;
					IL_03a7:
					num = 35;
					break;
					IL_0520:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 31 : 10);
						break;
					}
					goto IL_0192;
					IL_0697:
					num2 = num3;
					num = 5;
					break;
					IL_00bf:
					num = 37;
					break;
					IL_02a7:
					num = 21;
					break;
					IL_059a:
					num = 29;
					break;
					IL_04c8:
					num = 24;
					break;
					IL_0192:
					num = 32;
					break;
					IL_0269:
					num = 25;
					break;
					IL_05f0:
					num = 42;
					break;
				}
			}
		}
	}
}
