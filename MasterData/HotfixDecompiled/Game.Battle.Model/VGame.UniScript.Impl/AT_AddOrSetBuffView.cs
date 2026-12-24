namespace VGame.UniScript.Impl
{
	[Name("添加Buff图标", 0)]
	[GraphType(EGraphType.PassiveSkill)]
	[MemoryPackable(GenerateType.Object)]
	public class AT_AddOrSetBuffView : SimpleTask, IMemoryPackable<AT_AddOrSetBuffView>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class AT_AddOrSetBuffViewFormatter : MemoryPackFormatter<AT_AddOrSetBuffView>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_AddOrSetBuffView value)
			{
				AT_AddOrSetBuffView.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref AT_AddOrSetBuffView value)
			{
				AT_AddOrSetBuffView.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("k")]
		[MemoryPackOrder(0)]
		public string key = "Default";

		[fsSerializeAs("Id")]
		[MemoryPackOrder(1)]
		public int id;

		[fsSerializeAs("Lv")]
		[MemoryPackOrder(2)]
		public int level;

		[fsSerializeAs("v")]
		[MemoryPackOrder(3)]
		public FP value;

		[fsSerializeAs("st")]
		[MemoryPackOrder(4)]
		public EBuffViewState state;

		[fsSerializeAs("vs")]
		[MemoryPackOrder(5)]
		public EBuffValueState valueState;

		static AT_AddOrSetBuffView()
		{
			AT_AddOrSetBuffView.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2261_default;
			__obf_state_2261_6:
				if (!MemoryPackFormatterProvider.IsRegistered<EBuffValueState>())
				{
					goto __obf_state_2261_4;
				}
				return;
			__obf_state_2261_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<EBuffValueState>)(new UnmanagedFormatter<EBuffValueState>()));
				return;
			__obf_state_2261_7:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<EBuffViewState>)(new UnmanagedFormatter<EBuffViewState>()));
				goto IL_005e;
			__obf_state_2261_2:
				if (!MemoryPackFormatterProvider.IsRegistered<EBuffViewState>())
				{
					goto __obf_state_2261_7;
				}
				goto IL_005e;
			__obf_state_2261_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_AddOrSetBuffView[]>)(new ArrayFormatter<AT_AddOrSetBuffView>()));
				goto IL_0085;
			__obf_state_2261_default:
				if (!MemoryPackFormatterProvider.IsRegistered<AT_AddOrSetBuffView>())
				{
					goto __obf_state_2261_3;
				}
				goto IL_00e1;
			__obf_state_2261_0:
				if (!MemoryPackFormatterProvider.IsRegistered<AT_AddOrSetBuffView[]>())
				{
					goto __obf_state_2261_1;
				}
				goto IL_0085;
			__obf_state_2261_3:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_AddOrSetBuffView>)(new AT_AddOrSetBuffViewFormatter()));
					goto IL_00e1;
				}
			IL_005e:
				goto __obf_state_2261_6;
			IL_00e1:
				goto __obf_state_2261_0;
			IL_0085:
				goto __obf_state_2261_2;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_AddOrSetBuffView? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 7 : 7);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled);
			writer.WriteString(value.key);
			writer.WriteUnmanaged(in value.id, in value.level, in value.value, in value.state, in value.valueState);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref AT_AddOrSetBuffView? value)
		{
			int num = 45;
			FP fP = default;
			byte b = default;
			int num3 = default;
			int num2 = default;
			EBuffValueState eBuffValueState = default;
			bool isUserDisabled = default;
			EBuffViewState eBuffViewState = default;
			byte b2 = default;
			int num4 = default;
			AT_AddOrSetBuffView aT_AddOrSetBuffView = default;
			string text = default;
			while (true)
			{
				switch (num)
				{
				case 11:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP);
					if (b != 5)
					{
						num = 19;
						break;
					}
					goto IL_0125;
				case 37:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					if (b != 4)
					{
						num = 11;
						break;
					}
					goto IL_0125;
				case 2:
					value.id = num2;
					goto IL_04fd;
				case 20:
					if ((1) <= b)
					{
						num = 5;
						break;
					}
					goto IL_0815;
				case 27:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<EBuffValueState>(out eBuffValueState);
					_ = 7;
					goto IL_0125;
				case 10:
					value.valueState = eBuffValueState;
					goto IL_02e9;
				case 34:
					num = ((value != null) ? 49 : 13);
					break;
				case 33:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, int, FP, EBuffViewState, EBuffValueState>(out num2, out num3, out fP, out eBuffViewState, out eBuffValueState);
					goto IL_05ae;
				case 32:
					if (6 <= b)
					{
						num = 30;
						break;
					}
					goto IL_0388;
				case 15:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 3)
					{
						num = 37;
						break;
					}
					goto IL_0125;
				case 52:
					value.valueState = eBuffValueState;
					goto IL_02e9;
				case 18:
					if (2 <= b)
					{
						num = 24;
						break;
					}
					goto IL_039f;
				case 48:
					value._isUserDisabled = isUserDisabled;
					goto IL_05d7;
				case 46:
					value.level = num3;
					goto IL_0739;
				case 8:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 44;
						break;
					}
					goto IL_0125;
				case 39:
					if (7 <= b)
					{
						num = 10;
						break;
					}
					goto IL_02e9;
				case 51:
					if (2 <= b)
					{
						num = 28;
						break;
					}
					goto IL_0821;
				case 30:
					value.state = eBuffViewState;
					goto IL_0388;
				case 41:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 47;
						break;
					}
					goto IL_0125;
				case 28:
					value.key = text;
					goto IL_0821;
				case 0:
					if (6 <= b)
					{
						num = 7;
						break;
					}
					goto IL_03ab;
				case 4:
					if (3 <= b)
					{
						num = 26;
						break;
					}
					goto IL_0809;
				case 13:
					isUserDisabled = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					text = null;
					num2 = 0;
					num3 = 0;
					fP = default;
					eBuffViewState = (EBuffViewState)(0);
					eBuffValueState = (EBuffValueState)(0);
					goto IL_024d;
				case 35:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 48;
						break;
					}
					goto IL_05d7;
				case 1:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(AT_AddOrSetBuffView)), ((b2)), ((b)));
					goto IL_02e9;
				case 12:
					if (value != null)
					{
						goto IL_04a7;
					}
					goto IL_05ae;
				case 17:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 41;
						break;
					}
					goto IL_0125;
				case 47:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 3)
					{
						num = 29;
						break;
					}
					goto IL_0125;
				case 7:
					value.state = eBuffViewState;
					goto IL_03ab;
				case 49:
					isUserDisabled = value._isUserDisabled;
					text = value.key;
					num2 = value.id;
					num3 = value.level;
					fP = value.value;
					eBuffViewState = value.state;
					eBuffValueState = value.valueState;
					goto IL_024d;
				case 55:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<EBuffViewState>(out eBuffViewState);
					if (b != 6)
					{
						num = 9;
						break;
					}
					goto IL_0125;
				case 43:
					value.level = num3;
					goto IL_0280;
				case 29:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					if (b != 4)
					{
						num = 25;
						break;
					}
					goto IL_0125;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 50;
						break;
					}
					num4 = ((!MemoryPackSerializer.release) ? 7 : 7);
					num = 16;
					break;
				case 26:
					value.id = num2;
					goto IL_0809;
				case 44:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 15;
						break;
					}
					goto IL_0125;
				case 57:
					if (5 <= b)
					{
						num = 31;
						break;
					}
					goto IL_07e4;
				case 5:
					value._isUserDisabled = isUserDisabled;
					goto IL_0815;
				case 9:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<EBuffValueState>(out eBuffValueState);
					if (b != 7)
					{
					}
					goto IL_0125;
				case 6:
					if (5 <= b)
					{
						num = 14;
						break;
					}
					goto IL_01a1;
				case 3:
					value._isUserDisabled = isUserDisabled;
					value.key = text;
					value.id = num2;
					value.level = num3;
					value.value = fP;
					value.state = eBuffViewState;
					value.valueState = eBuffValueState;
					goto IL_02e9;
				case 56:
					if (3 <= b)
					{
						num = 2;
						break;
					}
					goto IL_04fd;
				case 54:
					num = ((b > b2) ? 1 : 34);
					break;
				case 21:
					value = new AT_AddOrSetBuffView();
					num = (MemoryPackSerializer.release ? 20 : 35);
					break;
				case 53:
					if (4 <= b)
					{
						num = 43;
						break;
					}
					goto IL_0280;
				case 16:
					b2 = (byte)num4;
					num = ((b == b2) ? 36 : 54);
					break;
				case 22:
					if (4 <= b)
					{
						num = 46;
						break;
					}
					goto IL_0739;
				case 14:
					value.value = fP;
					goto IL_01a1;
				case 31:
					value.value = fP;
					goto IL_07e4;
				case 50:
					value = null;
					goto IL_02e9;
				case 58:
					if (7 <= b)
					{
						num = 52;
						break;
					}
					goto IL_02e9;
				case 23:
				{
					AT_AddOrSetBuffView? obj = value;
					if (obj == null)
					{
						aT_AddOrSetBuffView = obj;
						num = 38;
					}
					else
					{
						aT_AddOrSetBuffView = obj;
						num = 40;
					}
					break;
				}
				case 38:
					return;
				case 42:
					isUserDisabled = value._isUserDisabled;
					text = value.key;
					num2 = value.id;
					num3 = value.level;
					fP = value.value;
					eBuffViewState = value.state;
					eBuffValueState = value.valueState;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<EBuffViewState>(out eBuffViewState);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<EBuffValueState>(out eBuffValueState);
					goto IL_04a7;
				case 25:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP);
					if (b != 5)
					{
						num = 55;
						break;
					}
					goto IL_0125;
				case 36:
					num = ((value == null) ? 33 : 42);
					break;
				case 24:
					value.key = text;
					goto IL_039f;
				case 19:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<EBuffViewState>(out eBuffViewState);
					if (b != 6)
					{
						num = 27;
						break;
					}
					goto IL_0125;
				case 40:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(aT_AddOrSetBuffView)).OnAfterDeserialize();
						return;
					}
					IL_0809:
					num = 22;
					break;
					IL_03ab:
					num = 39;
					break;
					IL_02e9:
					num = 23;
					break;
					IL_0821:
					num = 56;
					break;
					IL_0739:
					num = 57;
					break;
					IL_01a1:
					num = 32;
					break;
					IL_07e4:
					num = 0;
					break;
					IL_05d7:
					num = 18;
					break;
					IL_0815:
					num = 51;
					break;
					IL_039f:
					num = 4;
					break;
					IL_0280:
					num = 6;
					break;
					IL_04fd:
					num = 53;
					break;
					IL_0388:
					num = 58;
					break;
					IL_04a7:
					num = 3;
					break;
					IL_024d:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 17 : 8);
						break;
					}
					goto IL_0125;
					IL_05ae:
					num = 21;
					break;
					IL_0125:
					num = 12;
					break;
				}
			}
		}
	}
}
