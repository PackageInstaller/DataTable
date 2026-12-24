namespace VGame.UniScript.Impl
{
	[Name("设置Buff图标状态", 0)]
	[GraphType(EGraphType.PassiveSkill)]
	[MemoryPackable(GenerateType.Object)]
	public class AT_SetBuffViewState : SimpleTask, IMemoryPackable<AT_SetBuffViewState>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class AT_SetBuffViewStateFormatter : MemoryPackFormatter<AT_SetBuffViewState>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_SetBuffViewState value)
			{
				AT_SetBuffViewState.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref AT_SetBuffViewState value)
			{
				AT_SetBuffViewState.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("k")]
		[MemoryPackOrder(0)]
		public string key = "Default";

		[fsSerializeAs("st")]
		[MemoryPackOrder(1)]
		public EBuffViewState state;

		static AT_SetBuffViewState()
		{
			AT_SetBuffViewState.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2294_default;
			__obf_state_2294_3:
				if (!MemoryPackFormatterProvider.IsRegistered<EBuffViewState>())
				{
					goto __obf_state_2294_2;
				}
				return;
			__obf_state_2294_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_SetBuffViewState>)(new AT_SetBuffViewStateFormatter()));
				goto IL_0066;
			__obf_state_2294_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_SetBuffViewState[]>)(new ArrayFormatter<AT_SetBuffViewState>()));
				goto IL_0076;
			__obf_state_2294_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<EBuffViewState>)(new UnmanagedFormatter<EBuffViewState>()));
				return;
			__obf_state_2294_default:
				if (!MemoryPackFormatterProvider.IsRegistered<AT_SetBuffViewState>())
				{
					goto __obf_state_2294_5;
				}
				goto IL_0066;
			__obf_state_2294_0:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<AT_SetBuffViewState[]>())
					{
						goto __obf_state_2294_1;
					}
					goto IL_0076;
				}
			IL_0066:
				goto __obf_state_2294_0;
			IL_0076:
				goto __obf_state_2294_3;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_SetBuffViewState? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref AT_SetBuffViewState? value)
		{
			int num = 14;
			bool isUserDisabled = default;
			EBuffViewState eBuffViewState = default;
			string text = default;
			byte b2 = default;
			byte b = default;
			AT_SetBuffViewState aT_SetBuffViewState = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 21:
					value._isUserDisabled = isUserDisabled;
					goto IL_029d;
				case 16:
					value.state = eBuffViewState;
					goto IL_0335;
				case 4:
					isUserDisabled = value._isUserDisabled;
					text = value.key;
					eBuffViewState = value.state;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<EBuffViewState>(out eBuffViewState);
					goto IL_017f;
				case 7:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(AT_SetBuffViewState)), ((b2)), ((b)));
					goto IL_0335;
				case 13:
					if ((1) <= b)
					{
						num = 0;
						break;
					}
					goto IL_00e9;
				case 20:
					if (2 <= b)
					{
						num = 6;
						break;
					}
					goto IL_00dd;
				case 23:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 9;
						break;
					}
					goto IL_0261;
				case 28:
					isUserDisabled = (byte)(0) != 0;
					text = null;
					eBuffViewState = (EBuffViewState)(0);
					goto IL_04c1;
				case 5:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != (1))
					{
						num = 23;
						break;
					}
					goto IL_0261;
				case 18:
					value.state = eBuffViewState;
					goto IL_0335;
				case 19:
				{
					AT_SetBuffViewState? obj = value;
					if (obj == null)
					{
						aT_SetBuffViewState = obj;
						num = 1;
					}
					else
					{
						aT_SetBuffViewState = obj;
						num = 31;
					}
					break;
				}
				case 17:
					value = new AT_SetBuffViewState();
					num = (MemoryPackSerializer.release ? 3 : 13);
					break;
				case 30:
					num = ((value != null) ? 29 : 28);
					break;
				case 25:
					if (3 <= b)
					{
						num = 18;
						break;
					}
					goto IL_0335;
				case 11:
					value._isUserDisabled = isUserDisabled;
					value.key = text;
					value.state = eBuffViewState;
					goto IL_0335;
				case 3:
					if ((1) <= b)
					{
						num = 21;
						break;
					}
					goto IL_029d;
				case 1:
					return;
				case 33:
					b2 = (byte)num2;
					num = ((b == b2) ? 24 : 10);
					break;
				case 2:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<EBuffViewState>(out eBuffViewState);
					if (b != 3)
					{
					}
					goto IL_0261;
				case 29:
					isUserDisabled = value._isUserDisabled;
					text = value.key;
					eBuffViewState = value.state;
					goto IL_04c1;
				case 27:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<EBuffViewState>(out eBuffViewState);
					goto IL_00c5;
				case 6:
					value.key = text;
					goto IL_00dd;
				case 26:
					if (value == null)
					{
						goto IL_00c5;
					}
					goto IL_017f;
				case 24:
					num = ((value == null) ? 27 : 4);
					break;
				case 32:
					value = null;
					goto IL_0335;
				case 10:
					num = ((b > b2) ? 7 : 30);
					break;
				case 8:
					if (3 <= b)
					{
						num = 16;
						break;
					}
					goto IL_0335;
				case 9:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<EBuffViewState>(out eBuffViewState);
					_ = 3;
					goto IL_0261;
				case 0:
					value._isUserDisabled = isUserDisabled;
					goto IL_00e9;
				case 15:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != (1))
					{
						num = 34;
						break;
					}
					goto IL_0261;
				case 12:
					if (2 <= b)
					{
						num = 22;
						break;
					}
					goto IL_01d8;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 32;
						break;
					}
					num2 = ((!MemoryPackSerializer.release) ? 3 : 3);
					num = 33;
					break;
				case 22:
					value.key = text;
					goto IL_01d8;
				case 34:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 2;
						break;
					}
					goto IL_0261;
				case 31:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(aT_SetBuffViewState)).OnAfterDeserialize();
						return;
					}
					IL_00dd:
					num = 25;
					break;
					IL_029d:
					num = 20;
					break;
					IL_00e9:
					num = 12;
					break;
					IL_01d8:
					num = 8;
					break;
					IL_04c1:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 15 : 5);
						break;
					}
					goto IL_0261;
					IL_017f:
					num = 11;
					break;
					IL_00c5:
					num = 17;
					break;
					IL_0335:
					num = 19;
					break;
					IL_0261:
					num = 26;
					break;
				}
			}
		}
	}
}
