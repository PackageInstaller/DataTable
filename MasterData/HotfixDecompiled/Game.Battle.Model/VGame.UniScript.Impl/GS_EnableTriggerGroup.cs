namespace VGame.UniScript.Impl
{
	[Name("启用触发器组", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/脚本")]
	[MemoryPackable(GenerateType.Object)]
	public class GS_EnableTriggerGroup : AGlobalScriptBase, IMemoryPackable<GS_EnableTriggerGroup>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class GS_EnableTriggerGroupFormatter : MemoryPackFormatter<GS_EnableTriggerGroup>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_EnableTriggerGroup value)
			{
				GS_EnableTriggerGroup.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref GS_EnableTriggerGroup value)
			{
				GS_EnableTriggerGroup.Deserialize(ref reader, ref value);
			}
		}

		public ValueInput<int> triggerGroupId;

		[fsSerializeAs("e")]
		[MemoryPackOrder(0)]
		public bool enable = (byte)(1) != 0;

		[NonSerialized]
		public FlowOutput output;

		static GS_EnableTriggerGroup()
		{
			GS_EnableTriggerGroup.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2095_default;
			__obf_state_2095_default:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_EnableTriggerGroup>())
				{
					goto __obf_state_2095_5;
				}
				goto IL_0073;
			__obf_state_2095_2:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_EnableTriggerGroup[]>())
				{
					goto __obf_state_2095_1;
				}
				goto IL_006b;
			__obf_state_2095_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_EnableTriggerGroup[]>)(new ArrayFormatter<GS_EnableTriggerGroup>()));
				goto IL_006b;
			__obf_state_2095_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_EnableTriggerGroup>)(new GS_EnableTriggerGroupFormatter()));
				goto IL_0073;
			__obf_state_2095_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_2095_4:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
					{
						goto __obf_state_2095_0;
					}
					return;
				}
			IL_0073:
				goto __obf_state_2095_2;
			IL_006b:
				goto __obf_state_2095_4;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_EnableTriggerGroup? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte memberCount = (byte)(MemoryPackSerializer.release ? 8 : 8);
			writer.WriteObjectHeader(memberCount);
			writer.WriteString(value._UID);
			writer.WriteString(value._name);
			writer.WriteString(value._grouptag);
			writer.WriteString(value._tag);
			writer.WriteUnmanaged(in value._ID);
			writer.WriteValue(in value._inputPortValues);
			writer.WriteUnmanaged(in value.enable, in value.nodeIndex);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref GS_EnableTriggerGroup? value)
		{
			int num = 41;
			byte b = default;
			Dictionary<string, object> inputPortValues = default;
			int iD = default;
			bool flag = default;
			int num3 = default;
			int num2 = default;
			byte b2 = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			while (true)
			{
				switch (num)
				{
				case 55:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 27;
						break;
					}
					goto IL_018f;
				case 19:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 42;
						break;
					}
					goto IL_0296;
				case 23:
					if (3 <= b)
					{
						num = 30;
						break;
					}
					goto IL_0561;
				case 15:
					value._inputPortValues = inputPortValues;
					goto IL_0838;
				case 34:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.enable = flag;
					value.nodeIndex = num3;
					return;
				case 60:
					value._UID = uID;
					goto IL_074e;
				case 33:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					if (b != 7)
					{
						num = 57;
						break;
					}
					goto IL_0296;
				case 45:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 33;
						break;
					}
					goto IL_0296;
				case 22:
					value.nodeIndex = num3;
					return;
				case 47:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					_ = 8;
					goto IL_0296;
				case 21:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 25;
						break;
					}
					goto IL_0296;
				case 59:
					if (8 <= b)
					{
						num = 22;
						break;
					}
					return;
				case 0:
					value._ID = iD;
					goto IL_036c;
				case 48:
					value.nodeIndex = num3;
					return;
				case 40:
					if (6 <= b)
					{
						num = 7;
						break;
					}
					goto IL_0313;
				case 46:
					value._name = text;
					goto IL_070c;
				case 8:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 10;
						break;
					}
					goto IL_0296;
				case 20:
					value._name = text;
					goto IL_0a22;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num2 = (MemoryPackSerializer.release ? 8 : 8);
						num = 50;
					}
					else
					{
						num = 44;
					}
					break;
				case 53:
					if (4 <= b)
					{
						num = 56;
						break;
					}
					goto IL_0a3a;
				case 37:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 19;
						break;
					}
					goto IL_0296;
				case 13:
					value = new GS_EnableTriggerGroup();
					num = (MemoryPackSerializer.release ? 6 : 4);
					break;
				case 14:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 49;
						break;
					}
					goto IL_0296;
				case 51:
					if (8 <= b)
					{
						num = 48;
						break;
					}
					return;
				case 1:
					if (3 <= b)
					{
						num = 52;
						break;
					}
					goto IL_06c8;
				case 32:
					value.enable = flag;
					goto IL_010b;
				case 52:
					value._grouptag = grouptag;
					goto IL_06c8;
				case 11:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, int>(out flag, out num3);
					goto IL_03b1;
				case 29:
					if (7 <= b)
					{
						num = 32;
						break;
					}
					goto IL_010b;
				case 16:
					if (6 <= b)
					{
						num = 15;
						break;
					}
					goto IL_0838;
				case 2:
					num = ((value == null) ? 11 : 54);
					break;
				case 27:
					value._tag = text2;
					goto IL_018f;
				case 30:
					value._grouptag = grouptag;
					goto IL_0561;
				case 42:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 14;
						break;
					}
					goto IL_0296;
				case 26:
					if (2 <= b)
					{
						num = 46;
						break;
					}
					goto IL_070c;
				case 31:
					num = ((b <= b2) ? 28 : 12);
					break;
				case 38:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 8;
						break;
					}
					goto IL_0296;
				case 57:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					if (b != 8)
					{
					}
					goto IL_0296;
				case 56:
					value._tag = text2;
					goto IL_0a3a;
				case 7:
					value._inputPortValues = inputPortValues;
					goto IL_0313;
				case 12:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(GS_EnableTriggerGroup)), ((b2)), ((b)));
					return;
				case 5:
					if (7 <= b)
					{
						num = 43;
						break;
					}
					goto IL_082c;
				case 17:
					if (5 <= b)
					{
						num = 35;
						break;
					}
					goto IL_056d;
				case 61:
					if (2 <= b)
					{
						num = 20;
						break;
					}
					goto IL_0a22;
				case 49:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 45;
						break;
					}
					goto IL_0296;
				case 24:
					value._UID = uID;
					goto IL_07d6;
				case 25:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					if (b != 7)
					{
						num = 47;
						break;
					}
					goto IL_0296;
				case 58:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = ExprUtility.Multiply((-1691519837), (0));
					inputPortValues = null;
					flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0a6a;
				case 18:
					if (value == null)
					{
						goto IL_03b1;
					}
					goto IL_0814;
				case 9:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 21;
						break;
					}
					goto IL_0296;
				case 4:
					if ((1) <= b)
					{
						num = 60;
						break;
					}
					goto IL_074e;
				case 6:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 24;
						break;
					}
					goto IL_07d6;
				case 39:
					if (5 <= b)
					{
						num = 0;
						break;
					}
					goto IL_036c;
				case 54:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					flag = value.enable;
					num3 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					goto IL_0814;
				case 10:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 9;
						break;
					}
					goto IL_0296;
				case 36:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					flag = value.enable;
					num3 = value.nodeIndex;
					goto IL_0a6a;
				case 43:
					value.enable = flag;
					goto IL_082c;
				case 3:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 38;
						break;
					}
					goto IL_0296;
				case 35:
					value._ID = iD;
					goto IL_056d;
				case 50:
					b2 = (byte)num2;
					num = ((b != b2) ? 31 : 2);
					break;
				case 28:
					num = ((value != null) ? 36 : 58);
					break;
				case 44:
					{
						value = null;
						return;
					}
					IL_018f:
					num = 39;
					break;
					IL_0296:
					num = 18;
					break;
					IL_0a3a:
					num = 17;
					break;
					IL_074e:
					num = 61;
					break;
					IL_0814:
					num = 34;
					break;
					IL_0a6a:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 37 : 3);
						break;
					}
					goto IL_0296;
					IL_0838:
					num = 5;
					break;
					IL_0a22:
					num = 1;
					break;
					IL_07d6:
					num = 26;
					break;
					IL_056d:
					num = 40;
					break;
					IL_070c:
					num = 23;
					break;
					IL_082c:
					num = 51;
					break;
					IL_0313:
					num = 29;
					break;
					IL_036c:
					num = 16;
					break;
					IL_0561:
					num = 53;
					break;
					IL_03b1:
					num = 13;
					break;
					IL_010b:
					num = 59;
					break;
					IL_06c8:
					num = 55;
					break;
				}
			}
		}
	}
}
