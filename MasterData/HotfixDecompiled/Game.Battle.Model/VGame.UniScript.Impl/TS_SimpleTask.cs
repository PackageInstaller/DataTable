namespace VGame.UniScript.Impl
{
	[Name("执行脚本", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/技能")]
	[MemoryPackable(GenerateType.Object)]
	public class TS_SimpleTask : ATargetScriptBase, IMemoryPackable<TS_SimpleTask>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class TS_SimpleTaskFormatter : MemoryPackFormatter<TS_SimpleTask>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TS_SimpleTask value)
			{
				TS_SimpleTask.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref TS_SimpleTask value)
			{
				TS_SimpleTask.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("actionList")]
		[MemoryPackOrder(0)]
		public SimpleActionList actionList;

		[NonSerialized]
		public FlowOutput Out;

		static TS_SimpleTask()
		{
			TS_SimpleTask.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2253_default;
			__obf_state_2253_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<TS_SimpleTask[]>)(new ArrayFormatter<TS_SimpleTask>()));
				goto IL_009a;
			__obf_state_2253_default:
				if (!MemoryPackFormatterProvider.IsRegistered<TS_SimpleTask>())
				{
					goto __obf_state_2253_5;
				}
				goto IL_003f;
			__obf_state_2253_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_2253_3:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_2253_2;
				}
				return;
			__obf_state_2253_4:
				if (!MemoryPackFormatterProvider.IsRegistered<TS_SimpleTask[]>())
				{
					goto __obf_state_2253_0;
				}
				goto IL_009a;
			__obf_state_2253_5:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<TS_SimpleTask>)(new TS_SimpleTaskFormatter()));
					goto IL_003f;
				}
			IL_003f:
				goto __obf_state_2253_4;
			IL_009a:
				goto __obf_state_2253_3;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TS_SimpleTask? value) where TBufferWriter : class, IBufferWriter<byte>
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
			writer.WritePackable(in value.actionList);
			writer.WriteUnmanaged(in value.nodeIndex);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref TS_SimpleTask? value)
		{
			int num = 35;
			Dictionary<string, object> inputPortValues = default;
			byte b = default;
			int iD = default;
			SimpleActionList simpleActionList = default;
			int num3 = default;
			byte b2 = default;
			int num2 = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			while (true)
			{
				switch (num)
				{
				case 39:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 37;
						break;
					}
					goto IL_0957;
				case 15:
					if (8 <= b)
					{
						num = 45;
						break;
					}
					return;
				case 48:
					value = null;
					return;
				case 32:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					inputPortValues = null;
					simpleActionList = null;
					num3 = 0;
					goto IL_0458;
				case 60:
					value.nodeIndex = num3;
					return;
				case 17:
					if (4 <= b)
					{
						num = 9;
						break;
					}
					goto IL_09b7;
				case 8:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 16;
						break;
					}
					goto IL_09c3;
				case 49:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 41;
						break;
					}
					goto IL_0957;
				case 22:
					if (value == null)
					{
						goto IL_02d2;
					}
					goto IL_0985;
				case 38:
					num = ((value != null) ? 0 : 32);
					break;
				case 12:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 2;
						break;
					}
					goto IL_0957;
				case 1:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					_ = 8;
					goto IL_0957;
				case 51:
					num = ((b <= b2) ? 38 : 54);
					break;
				case 56:
					if (6 <= b)
					{
						num = 59;
						break;
					}
					goto IL_0991;
				case 54:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(TS_SimpleTask)), ((b2)), ((b)));
					return;
				case 16:
					value._UID = uID;
					goto IL_09c3;
				case 36:
					if ((1) <= b)
					{
						num = 26;
						break;
					}
					goto IL_0716;
				case 33:
					value._ID = iD;
					goto IL_094b;
				case 58:
					if (5 <= b)
					{
						num = 33;
						break;
					}
					goto IL_094b;
				case 45:
					value.nodeIndex = num3;
					return;
				case 11:
					b2 = (byte)num2;
					num = ((b != b2) ? 51 : 30);
					break;
				case 25:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable(ref simpleActionList);
					if (b != 7)
					{
						num = 1;
						break;
					}
					goto IL_0957;
				case 28:
					if (2 <= b)
					{
						num = 14;
						break;
					}
					goto IL_03ea;
				case 0:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					simpleActionList = value.actionList;
					num3 = value.nodeIndex;
					goto IL_0458;
				case 44:
					if (5 <= b)
					{
						num = 21;
						break;
					}
					goto IL_037d;
				case 4:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 12;
						break;
					}
					goto IL_0957;
				case 57:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.actionList = simpleActionList;
					value.nodeIndex = num3;
					return;
				case 21:
					value._ID = iD;
					goto IL_037d;
				case 30:
					num = ((value == null) ? 47 : 42);
					break;
				case 23:
					value._tag = text2;
					goto IL_047e;
				case 18:
					if (8 <= b)
					{
						num = 60;
						break;
					}
					return;
				case 43:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 61;
						break;
					}
					goto IL_0957;
				case 24:
					if (3 <= b)
					{
						num = 5;
						break;
					}
					goto IL_0354;
				case 20:
					value = new TS_SimpleTask();
					num = ((!MemoryPackSerializer.release) ? 8 : 36);
					break;
				case 42:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					simpleActionList = value.actionList;
					num3 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable(ref simpleActionList);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					goto IL_0985;
				case 10:
					if (2 <= b)
					{
						num = 50;
						break;
					}
					goto IL_07a6;
				case 27:
					if (6 <= b)
					{
						num = 3;
						break;
					}
					goto IL_072c;
				case 2:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 31;
						break;
					}
					goto IL_0957;
				case 5:
					value._grouptag = grouptag;
					goto IL_0354;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num2 = (MemoryPackSerializer.release ? 8 : 8);
						num = 11;
					}
					else
					{
						num = 48;
					}
					break;
				case 61:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 46;
						break;
					}
					goto IL_0957;
				case 53:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 43;
						break;
					}
					goto IL_0957;
				case 19:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					if (b != 8)
					{
					}
					goto IL_0957;
				case 7:
					value.actionList = simpleActionList;
					goto IL_0814;
				case 50:
					value._name = text;
					goto IL_07a6;
				case 40:
					if (7 <= b)
					{
						num = 7;
						break;
					}
					goto IL_0814;
				case 6:
					if (7 <= b)
					{
						num = 52;
						break;
					}
					goto IL_0498;
				case 52:
					value.actionList = simpleActionList;
					goto IL_0498;
				case 55:
					if (3 <= b)
					{
						num = 34;
						break;
					}
					goto IL_02b9;
				case 9:
					value._tag = text2;
					goto IL_09b7;
				case 59:
					value._inputPortValues = inputPortValues;
					goto IL_0991;
				case 29:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 53;
						break;
					}
					goto IL_0957;
				case 14:
					value._name = text;
					goto IL_03ea;
				case 34:
					value._grouptag = grouptag;
					goto IL_02b9;
				case 31:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 25;
						break;
					}
					goto IL_0957;
				case 26:
					value._UID = uID;
					goto IL_0716;
				case 37:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable(ref simpleActionList);
					if (b != 7)
					{
						num = 19;
						break;
					}
					goto IL_0957;
				case 47:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					simpleActionList = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable<SimpleActionList>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					goto IL_02d2;
				case 13:
					if (4 <= b)
					{
						num = 23;
						break;
					}
					goto IL_047e;
				case 3:
					value._inputPortValues = inputPortValues;
					goto IL_072c;
				case 46:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 39;
						break;
					}
					goto IL_0957;
				case 41:
					{
						text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
						if (b != 2)
						{
							num = 4;
							break;
						}
						goto IL_0957;
					}
					IL_09c3:
					num = 28;
					break;
					IL_02b9:
					num = 13;
					break;
					IL_094b:
					num = 27;
					break;
					IL_0498:
					num = 15;
					break;
					IL_0814:
					num = 18;
					break;
					IL_0716:
					num = 10;
					break;
					IL_0991:
					num = 40;
					break;
					IL_09b7:
					num = 44;
					break;
					IL_072c:
					num = 6;
					break;
					IL_07a6:
					num = 55;
					break;
					IL_0354:
					num = 17;
					break;
					IL_0458:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 29 : 49);
						break;
					}
					goto IL_0957;
					IL_047e:
					num = 58;
					break;
					IL_0985:
					num = 57;
					break;
					IL_02d2:
					num = 20;
					break;
					IL_037d:
					num = 56;
					break;
					IL_03ea:
					num = 24;
					break;
					IL_0957:
					num = 22;
					break;
				}
			}
		}
	}
}
