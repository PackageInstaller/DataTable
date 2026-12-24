namespace VGame.UniScript.Impl
{
	[Name("添加默认图标", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/通用")]
	[Game.Base.UniScript.CanvasCore.Design.Description("给当前Buff添加一个默认样式的图标显示，用当前Buff配置的id/level，配合传入的数值、显示状态、数值状态。", "")]
	[MemoryPackable(GenerateType.Object)]
	public class GS_AddDefaultBuffView : AGlobalScriptBase, IMemoryPackable<GS_AddDefaultBuffView>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class GS_AddDefaultBuffViewFormatter : MemoryPackFormatter<GS_AddDefaultBuffView>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_AddDefaultBuffView value)
			{
				GS_AddDefaultBuffView.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref GS_AddDefaultBuffView value)
			{
				GS_AddDefaultBuffView.Deserialize(ref reader, ref value);
			}
		}

		[NonSerialized]
		public ValueInput<FP> value;

		[NonSerialized]
		public ValueInput<EBuffViewState> state;

		[NonSerialized]
		public ValueInput<EBuffValueState> valueState;

		[NonSerialized]
		public FlowOutput output;

		static GS_AddDefaultBuffView()
		{
			GS_AddDefaultBuffView.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2066_default;
			__obf_state_2066_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_2066_default:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_AddDefaultBuffView>())
				{
					goto __obf_state_2066_0;
				}
				goto IL_005d;
			__obf_state_2066_4:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_AddDefaultBuffView[]>())
				{
					goto __obf_state_2066_5;
				}
				goto IL_009a;
			__obf_state_2066_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_AddDefaultBuffView[]>)(new ArrayFormatter<GS_AddDefaultBuffView>()));
				goto IL_009a;
			__obf_state_2066_3:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_2066_1;
				}
				return;
			__obf_state_2066_0:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_AddDefaultBuffView>)(new GS_AddDefaultBuffViewFormatter()));
					goto IL_005d;
				}
			IL_005d:
				goto __obf_state_2066_4;
			IL_009a:
				goto __obf_state_2066_3;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_AddDefaultBuffView? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte memberCount = (byte)(MemoryPackSerializer.release ? 7 : 7);
			writer.WriteObjectHeader(memberCount);
			writer.WriteString(value._UID);
			writer.WriteString(value._name);
			writer.WriteString(value._grouptag);
			writer.WriteString(value._tag);
			writer.WriteUnmanaged(in value._ID);
			writer.WriteValue(in value._inputPortValues);
			writer.WriteUnmanaged(in value.nodeIndex);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref GS_AddDefaultBuffView? value)
		{
			int num = 25;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
			int num2 = default;
			byte b = default;
			byte b2 = default;
			int num3 = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			while (true)
			{
				switch (num)
				{
				case 54:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num2;
					return;
				case 39:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 3;
						break;
					}
					goto IL_091f;
				case 44:
					if (2 <= b)
					{
						num = 10;
						break;
					}
					goto IL_02ae;
				case 16:
					num = ((value == null) ? 26 : 35);
					break;
				case 12:
					value._UID = uID;
					goto IL_08a8;
				case 14:
					value._tag = text2;
					goto IL_0502;
				case 6:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 13;
						break;
					}
					goto IL_091f;
				case 53:
					value.nodeIndex = num2;
					return;
				case 0:
					value = new GS_AddDefaultBuffView();
					num = (MemoryPackSerializer.release ? 18 : 2);
					break;
				case 49:
					value = null;
					return;
				case 22:
					value._name = text;
					goto IL_032c;
				case 20:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 33;
						break;
					}
					goto IL_091f;
				case 40:
					if (7 <= b)
					{
						num = 53;
						break;
					}
					return;
				case 13:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 39;
						break;
					}
					goto IL_091f;
				case 19:
					b2 = (byte)num3;
					num = ((b != b2) ? 24 : 16);
					break;
				case 27:
					if (5 <= b)
					{
						num = 30;
						break;
					}
					goto IL_0148;
				case 32:
					value._grouptag = grouptag;
					goto IL_020e;
				case 15:
					if (value != null)
					{
						goto IL_05ef;
					}
					goto IL_084a;
				case 4:
					if (2 <= b)
					{
						num = 22;
						break;
					}
					goto IL_032c;
				case 2:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 12;
						break;
					}
					goto IL_08a8;
				case 9:
					if (6 <= b)
					{
						num = 42;
						break;
					}
					goto IL_017d;
				case 31:
					if (4 <= b)
					{
						num = 14;
						break;
					}
					goto IL_0502;
				case 26:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_084a;
				case 55:
					if (7 <= b)
					{
						num = 51;
						break;
					}
					return;
				case 36:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 43;
						break;
					}
					goto IL_091f;
				case 29:
					value._ID = iD;
					goto IL_062e;
				case 48:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 36;
						break;
					}
					goto IL_091f;
				case 50:
					if (3 <= b)
					{
						num = 46;
						break;
					}
					goto IL_04ea;
				case 37:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 1;
						break;
					}
					goto IL_091f;
				case 5:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					_ = 7;
					goto IL_091f;
				case 10:
					value._name = text;
					goto IL_02ae;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num3 = (MemoryPackSerializer.release ? 7 : 7);
						num = 19;
					}
					else
					{
						num = 49;
					}
					break;
				case 1:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 6;
						break;
					}
					goto IL_091f;
				case 43:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 5;
						break;
					}
					goto IL_091f;
				case 11:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					goto IL_0577;
				case 8:
					if (3 <= b)
					{
						num = 32;
						break;
					}
					goto IL_020e;
				case 17:
					value._UID = uID;
					goto IL_0350;
				case 7:
					if (6 <= b)
					{
						num = 34;
						break;
					}
					goto IL_06b4;
				case 42:
					value._inputPortValues = inputPortValues;
					goto IL_017d;
				case 28:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(GS_AddDefaultBuffView)), ((b2)), ((b)));
					return;
				case 34:
					value._inputPortValues = inputPortValues;
					goto IL_06b4;
				case 52:
					num = ((value == null) ? 47 : 11);
					break;
				case 38:
					if (5 <= b)
					{
						num = 29;
						break;
					}
					goto IL_062e;
				case 30:
					value._ID = iD;
					goto IL_0148;
				case 51:
					value.nodeIndex = num2;
					return;
				case 35:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_05ef;
				case 18:
					if ((1) <= b)
					{
						num = 17;
						break;
					}
					goto IL_0350;
				case 46:
					value._grouptag = grouptag;
					goto IL_04ea;
				case 33:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 41;
						break;
					}
					goto IL_091f;
				case 23:
					value._tag = text2;
					goto IL_0582;
				case 45:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 23;
						break;
					}
					goto IL_0582;
				case 41:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 48;
						break;
					}
					goto IL_091f;
				case 24:
					num = ((b <= b2) ? 52 : 28);
					break;
				case 47:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					inputPortValues = null;
					num2 = 0;
					goto IL_0577;
				case 3:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 21;
						break;
					}
					goto IL_091f;
				case 21:
					{
						((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
						if (b != 7)
						{
						}
						goto IL_091f;
					}
					IL_02ae:
					num = 50;
					break;
					IL_0582:
					num = 27;
					break;
					IL_05ef:
					num = 54;
					break;
					IL_084a:
					num = 0;
					break;
					IL_020e:
					num = 31;
					break;
					IL_0502:
					num = 38;
					break;
					IL_06b4:
					num = 40;
					break;
					IL_0350:
					num = 44;
					break;
					IL_0148:
					num = 7;
					break;
					IL_0577:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 37 : 20);
						break;
					}
					goto IL_091f;
					IL_08a8:
					num = 4;
					break;
					IL_032c:
					num = 8;
					break;
					IL_04ea:
					num = 45;
					break;
					IL_062e:
					num = 9;
					break;
					IL_091f:
					num = 15;
					break;
					IL_017d:
					num = 55;
					break;
				}
			}
		}
	}
}
