namespace VGame.UniScript.Impl
{
	[Name("启用触发器", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/脚本")]
	[MemoryPackable(GenerateType.Object)]
	public class GS_EnableTrigger : AGlobalScriptBase, IMemoryPackable<GS_EnableTrigger>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class GS_EnableTriggerFormatter : MemoryPackFormatter<GS_EnableTrigger>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_EnableTrigger value)
			{
				GS_EnableTrigger.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref GS_EnableTrigger value)
			{
				GS_EnableTrigger.Deserialize(ref reader, ref value);
			}
		}

		public ValueInput<int> triggerGroupId;

		public ValueInput<int> triggerId;

		[fsSerializeAs("e")]
		[MemoryPackOrder(0)]
		public bool enable = (byte)(1) != 0;

		[NonSerialized]
		public FlowOutput output;

		static GS_EnableTrigger()
		{
			GS_EnableTrigger.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2094_default;
			__obf_state_2094_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_2094_2:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_EnableTrigger[]>())
				{
					goto __obf_state_2094_4;
				}
				goto IL_0047;
			__obf_state_2094_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_EnableTrigger>)(new GS_EnableTriggerFormatter()));
				goto IL_003f;
			__obf_state_2094_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_EnableTrigger[]>)(new ArrayFormatter<GS_EnableTrigger>()));
				goto IL_0047;
			__obf_state_2094_1:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_2094_0;
				}
				return;
			__obf_state_2094_default:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<GS_EnableTrigger>())
					{
						goto __obf_state_2094_3;
					}
					goto IL_003f;
				}
			IL_0047:
				goto __obf_state_2094_1;
			IL_003f:
				goto __obf_state_2094_2;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_EnableTrigger? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref GS_EnableTrigger? value)
		{
			int num = 41;
			byte b = default;
			int iD = default;
			int num2 = default;
			byte b2 = default;
			Dictionary<string, object> inputPortValues = default;
			bool flag = default;
			int num3 = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			while (true)
			{
				switch (num)
				{
				case 39:
					if (4 <= b)
					{
						num = 59;
						break;
					}
					goto IL_059e;
				case 26:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 60;
						break;
					}
					goto IL_0896;
				case 31:
					value.nodeIndex = num2;
					return;
				case 28:
					value._grouptag = grouptag;
					goto IL_091f;
				case 8:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(GS_EnableTrigger)), ((b2)), ((b)));
					return;
				case 23:
					value._UID = uID;
					goto IL_0279;
				case 7:
					value._inputPortValues = inputPortValues;
					goto IL_02be;
				case 19:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 0;
						break;
					}
					goto IL_0896;
				case 45:
					if (6 <= b)
					{
						num = 18;
						break;
					}
					goto IL_08e1;
				case 14:
					if (3 <= b)
					{
						num = 10;
						break;
					}
					goto IL_046f;
				case 30:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 40;
						break;
					}
					goto IL_0896;
				case 42:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					if (b != 7)
					{
						num = 22;
						break;
					}
					goto IL_0896;
				case 1:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 21;
						break;
					}
					goto IL_0896;
				case 22:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 8)
					{
					}
					goto IL_0896;
				case 57:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 36;
						break;
					}
					goto IL_0896;
				case 9:
					if (3 <= b)
					{
						num = 28;
						break;
					}
					goto IL_091f;
				case 25:
					value._tag = text2;
					goto IL_0313;
				case 2:
					value._name = text;
					goto IL_0200;
				case 35:
					num = ((value != null) ? 16 : 56);
					break;
				case 51:
					if ((1) <= b)
					{
						num = 23;
						break;
					}
					goto IL_0279;
				case 5:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 52;
						break;
					}
					goto IL_0896;
				case 54:
					value = null;
					return;
				case 17:
					value.enable = flag;
					goto IL_0568;
				case 48:
					if (8 <= b)
					{
						num = 33;
						break;
					}
					return;
				case 52:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 1;
						break;
					}
					goto IL_0896;
				case 37:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 57;
						break;
					}
					goto IL_0896;
				case 34:
					if (7 <= b)
					{
						num = 44;
						break;
					}
					goto IL_07f1;
				case 50:
					b2 = (byte)num3;
					num = ((b != b2) ? 53 : 3);
					break;
				case 20:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					_ = 8;
					goto IL_0896;
				case 15:
					if (8 <= b)
					{
						num = 31;
						break;
					}
					return;
				case 11:
					value._name = text;
					goto IL_0592;
				case 60:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 42;
						break;
					}
					goto IL_0896;
				case 33:
					value.nodeIndex = num2;
					return;
				case 4:
					value._ID = iD;
					goto IL_08f9;
				case 29:
					if (6 <= b)
					{
						num = 7;
						break;
					}
					goto IL_02be;
				case 47:
					if (2 <= b)
					{
						num = 2;
						break;
					}
					goto IL_0200;
				case 56:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					inputPortValues = null;
					flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					num2 = 0;
					goto IL_055d;
				case 6:
					value._ID = iD;
					goto IL_03dc;
				case 38:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, int>(out flag, out num2);
					goto IL_0402;
				case 18:
					value._inputPortValues = inputPortValues;
					goto IL_08e1;
				case 43:
					value = new GS_EnableTrigger();
					num = ((!MemoryPackSerializer.release) ? 58 : 51);
					break;
				case 3:
					num = ((value == null) ? 38 : 12);
					break;
				case 58:
					if ((1) <= b)
					{
						num = 32;
						break;
					}
					goto IL_0769;
				case 27:
					if (4 <= b)
					{
						num = 25;
						break;
					}
					goto IL_0313;
				case 40:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					if (b != 7)
					{
						num = 20;
						break;
					}
					goto IL_0896;
				case 0:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 30;
						break;
					}
					goto IL_0896;
				case 10:
					value._grouptag = grouptag;
					goto IL_046f;
				case 55:
					if (5 <= b)
					{
						num = 6;
						break;
					}
					goto IL_03dc;
				case 49:
					if (value == null)
					{
						goto IL_0402;
					}
					goto IL_0733;
				case 16:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					flag = value.enable;
					num2 = value.nodeIndex;
					goto IL_055d;
				case 53:
					num = ((b > b2) ? 8 : 35);
					break;
				case 46:
					if (2 <= b)
					{
						num = 11;
						break;
					}
					goto IL_0592;
				case 21:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 26;
						break;
					}
					goto IL_0896;
				case 61:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.enable = flag;
					value.nodeIndex = num2;
					return;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 54;
						break;
					}
					num3 = (MemoryPackSerializer.release ? 8 : 8);
					num = 50;
					break;
				case 44:
					value.enable = flag;
					goto IL_07f1;
				case 36:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 19;
						break;
					}
					goto IL_0896;
				case 59:
					value._tag = text2;
					goto IL_059e;
				case 24:
					if (5 <= b)
					{
						num = 4;
						break;
					}
					goto IL_08f9;
				case 12:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					flag = value.enable;
					num2 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_0733;
				case 32:
					value._UID = uID;
					goto IL_0769;
				case 13:
					{
						if (7 <= b)
						{
							num = 17;
							break;
						}
						goto IL_0568;
					}
					IL_0568:
					num = 48;
					break;
					IL_02be:
					num = 34;
					break;
					IL_0279:
					num = 46;
					break;
					IL_0733:
					num = 61;
					break;
					IL_0200:
					num = 9;
					break;
					IL_0313:
					num = 24;
					break;
					IL_0769:
					num = 47;
					break;
					IL_0402:
					num = 43;
					break;
					IL_03dc:
					num = 29;
					break;
					IL_055d:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 5 : 37);
						break;
					}
					goto IL_0896;
					IL_091f:
					num = 27;
					break;
					IL_08f9:
					num = 45;
					break;
					IL_0592:
					num = 14;
					break;
					IL_059e:
					num = 55;
					break;
					IL_046f:
					num = 39;
					break;
					IL_0896:
					num = 49;
					break;
					IL_07f1:
					num = 15;
					break;
					IL_08e1:
					num = 13;
					break;
				}
			}
		}
	}
}
