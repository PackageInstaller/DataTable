namespace VGame.UniScript.Impl
{
	[Name("设置Buff数值状态", 0)]
	[GraphType(EGraphType.PassiveSkill)]
	[MemoryPackable(GenerateType.Object)]
	public class AT_SetBuffValueState : SimpleTask, IMemoryPackable<AT_SetBuffValueState>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class AT_SetBuffValueStateFormatter : MemoryPackFormatter<AT_SetBuffValueState>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_SetBuffValueState value)
			{
				AT_SetBuffValueState.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref AT_SetBuffValueState value)
			{
				AT_SetBuffValueState.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("k")]
		[MemoryPackOrder(0)]
		public string key = "Default";

		[fsSerializeAs("st")]
		[MemoryPackOrder(1)]
		public EBuffValueState state;

		static AT_SetBuffValueState()
		{
			AT_SetBuffValueState.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2293_default;
			__obf_state_2293_0:
				if (!MemoryPackFormatterProvider.IsRegistered<EBuffValueState>())
				{
					goto __obf_state_2293_5;
				}
				return;
			__obf_state_2293_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<EBuffValueState>)(new UnmanagedFormatter<EBuffValueState>()));
				return;
			__obf_state_2293_default:
				if (!MemoryPackFormatterProvider.IsRegistered<AT_SetBuffValueState>())
				{
					goto __obf_state_2293_4;
				}
				goto IL_004d;
			__obf_state_2293_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_SetBuffValueState>)(new AT_SetBuffValueStateFormatter()));
				goto IL_004d;
			__obf_state_2293_3:
				if (!MemoryPackFormatterProvider.IsRegistered<AT_SetBuffValueState[]>())
				{
					goto __obf_state_2293_2;
				}
				goto IL_0026;
			__obf_state_2293_2:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_SetBuffValueState[]>)(new ArrayFormatter<AT_SetBuffValueState>()));
					goto IL_0026;
				}
			IL_0026:
				goto __obf_state_2293_0;
			IL_004d:
				goto __obf_state_2293_3;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_SetBuffValueState? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 3 : 3);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled);
			writer.WriteString(value.key);
			writer.WriteUnmanaged(in value.state);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref AT_SetBuffValueState? value)
		{
			int num = 33;
			byte b2 = default;
			bool isUserDisabled = default;
			EBuffValueState eBuffValueState = default;
			int num2 = default;
			AT_SetBuffValueState aT_SetBuffValueState = default;
			string text = default;
			byte b = default;
			while (true)
			{
				switch (num)
				{
				case 31:
					num = ((value == null) ? 7 : 22);
					break;
				case 30:
					if (2 <= b2)
					{
						num = 4;
						break;
					}
					goto IL_0465;
				case 27:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != 2)
					{
						num = 2;
						break;
					}
					goto IL_01c7;
				case 7:
					isUserDisabled = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					text = null;
					eBuffValueState = (EBuffValueState)(0);
					goto IL_04be;
				case 18:
					if (value != null)
					{
						goto IL_0156;
					}
					goto IL_0429;
				case 1:
					if (2 <= b2)
					{
						num = 24;
						break;
					}
					goto IL_0493;
				case 22:
					isUserDisabled = value._isUserDisabled;
					text = value.key;
					eBuffValueState = value.state;
					goto IL_04be;
				case 20:
					num = ((value == null) ? 5 : 26);
					break;
				case 11:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<EBuffValueState>(out eBuffValueState);
					_ = 3;
					goto IL_01c7;
				case 8:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b2 != (1))
					{
						num = 15;
						break;
					}
					goto IL_01c7;
				case 6:
					if ((1) <= b2)
					{
						num = 34;
						break;
					}
					goto IL_013e;
				case 9:
					value.state = eBuffValueState;
					goto IL_011d;
				case 14:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b2 != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 27;
						break;
					}
					goto IL_01c7;
				case 16:
					if ((1) <= b2)
					{
						num = 12;
						break;
					}
					goto IL_02d7;
				case 3:
					if (3 <= b2)
					{
						num = 0;
						break;
					}
					goto IL_011d;
				case 34:
					value._isUserDisabled = isUserDisabled;
					goto IL_013e;
				case 17:
					value._isUserDisabled = isUserDisabled;
					value.key = text;
					value.state = eBuffValueState;
					goto IL_011d;
				case 5:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<EBuffValueState>(out eBuffValueState);
					goto IL_0429;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b2))
					{
						num2 = (MemoryPackSerializer.release ? 3 : 3);
						num = 21;
					}
					else
					{
						num = 19;
					}
					break;
				case 2:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<EBuffValueState>(out eBuffValueState);
					if (b2 != 3)
					{
					}
					goto IL_01c7;
				case 10:
					if (3 <= b2)
					{
						num = 9;
						break;
					}
					goto IL_011d;
				case 0:
					value.state = eBuffValueState;
					goto IL_011d;
				case 29:
				{
					AT_SetBuffValueState? obj = value;
					if (obj == null)
					{
						aT_SetBuffValueState = obj;
						num = 32;
					}
					else
					{
						aT_SetBuffValueState = obj;
						num = 28;
					}
					break;
				}
				case 26:
					isUserDisabled = value._isUserDisabled;
					text = value.key;
					eBuffValueState = value.state;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<EBuffValueState>(out eBuffValueState);
					goto IL_0156;
				case 32:
					return;
				case 19:
					value = null;
					goto IL_011d;
				case 15:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != 2)
					{
						num = 11;
						break;
					}
					goto IL_01c7;
				case 24:
					value.key = text;
					goto IL_0493;
				case 21:
					b = (byte)num2;
					num = ((b2 != b) ? 25 : 20);
					break;
				case 12:
					value._isUserDisabled = isUserDisabled;
					goto IL_02d7;
				case 4:
					value.key = text;
					goto IL_0465;
				case 23:
					value = new AT_SetBuffValueState();
					num = ((!MemoryPackSerializer.release) ? 16 : 6);
					break;
				case 25:
					num = ((b2 > b) ? 13 : 31);
					break;
				case 13:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(AT_SetBuffValueState)), ((b)), ((b2)));
					goto IL_011d;
				case 28:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(aT_SetBuffValueState)).OnAfterDeserialize();
						return;
					}
					IL_01c7:
					num = 18;
					break;
					IL_013e:
					num = 30;
					break;
					IL_0465:
					num = 10;
					break;
					IL_0156:
					num = 17;
					break;
					IL_0493:
					num = 3;
					break;
					IL_0429:
					num = 23;
					break;
					IL_02d7:
					num = 1;
					break;
					IL_04be:
					if (b2 != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 14 : 8);
						break;
					}
					goto IL_01c7;
					IL_011d:
					num = 29;
					break;
				}
			}
		}
	}
}
