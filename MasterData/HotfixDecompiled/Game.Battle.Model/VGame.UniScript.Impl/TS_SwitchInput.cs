namespace VGame.UniScript.Impl
{
	[Name("按键(事件)分歧", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/技能")]
	[Game.Base.UniScript.CanvasCore.Design.Description("根据Owner当前命中的虚拟输入按键走对应分支，都未命中则走default。", "")]
	[MemoryPackable(GenerateType.Object)]
	public class TS_SwitchInput : ATargetScriptBase, IMemoryPackable<TS_SwitchInput>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class TS_SwitchInputFormatter : MemoryPackFormatter<TS_SwitchInput>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TS_SwitchInput value)
			{
				TS_SwitchInput.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref TS_SwitchInput value)
			{
				TS_SwitchInput.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("inputKeys")]
		[MemoryPackOrder(0)]
		public List<EInputKey> inputKeys = new List<EInputKey>();

		[NonSerialized]
		public List<FlowOutput> flowOutputs = new List<FlowOutput>();

		[NonSerialized]
		public FlowOutput defaultFlowOutput;

		static TS_SwitchInput()
		{
			TS_SwitchInput.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2256_default;
			__obf_state_2256_7:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				goto IL_007f;
			__obf_state_2256_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<EInputKey>)(new UnmanagedFormatter<EInputKey>()));
				return;
			__obf_state_2256_8:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<TS_SwitchInput>)(new TS_SwitchInputFormatter()));
				goto IL_013d;
			__obf_state_2256_default:
				if (!MemoryPackFormatterProvider.IsRegistered<TS_SwitchInput>())
				{
					goto __obf_state_2256_8;
				}
				goto IL_013d;
			__obf_state_2256_5:
				if (!MemoryPackFormatterProvider.IsRegistered<TS_SwitchInput[]>())
				{
					goto __obf_state_2256_0;
				}
				goto IL_00a6;
			__obf_state_2256_3:
				if (!MemoryPackFormatterProvider.IsRegistered<List<EInputKey>>())
				{
					goto __obf_state_2256_9;
				}
				goto IL_011e;
			__obf_state_2256_9:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<EInputKey>>)(new ListFormatter<EInputKey>()));
				goto IL_011e;
			__obf_state_2256_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<TS_SwitchInput[]>)(new ArrayFormatter<TS_SwitchInput>()));
				goto IL_00a6;
			__obf_state_2256_4:
				if (!MemoryPackFormatterProvider.IsRegistered<EInputKey>())
				{
					goto __obf_state_2256_2;
				}
				return;
			__obf_state_2256_1:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
					{
						goto __obf_state_2256_7;
					}
					goto IL_007f;
				}
			IL_013d:
				goto __obf_state_2256_5;
			IL_011e:
				goto __obf_state_2256_4;
			IL_00a6:
				goto __obf_state_2256_1;
			IL_007f:
				goto __obf_state_2256_3;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TS_SwitchInput? value) where TBufferWriter : class, IBufferWriter<byte>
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
			writer.WriteValue(in value.inputKeys);
			writer.WriteUnmanaged(in value.nodeIndex);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref TS_SwitchInput? value)
		{
			int num = 10;
			byte b = default;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
			List<EInputKey> list = default;
			int num2 = default;
			string uID = default;
			string text2 = default;
			string grouptag = default;
			string text = default;
			int num3 = default;
			byte b2 = default;
			while (true)
			{
				switch (num)
				{
				case 42:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 4;
						break;
					}
					goto IL_0596;
				case 30:
					if (3 <= b)
					{
						num = 28;
						break;
					}
					goto IL_01d6;
				case 7:
					value._name = text2;
					goto IL_07c4;
				case 59:
					value._UID = uID;
					value._name = text2;
					value._grouptag = grouptag;
					value._tag = text;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.inputKeys = list;
					value.nodeIndex = num2;
					return;
				case 57:
					uID = null;
					text2 = null;
					grouptag = null;
					text = null;
					iD = 0;
					inputPortValues = null;
					list = null;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_088b;
				case 6:
					if (8 <= b)
					{
						num = 61;
						break;
					}
					return;
				case 48:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 51;
						break;
					}
					goto IL_08fd;
				case 45:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 56;
						break;
					}
					goto IL_0596;
				case 17:
					if (6 <= b)
					{
						num = 5;
						break;
					}
					goto IL_03ec;
				case 43:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 8;
						break;
					}
					goto IL_0596;
				case 3:
					if (7 <= b)
					{
						num = 50;
						break;
					}
					goto IL_082b;
				case 16:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 18;
						break;
					}
					goto IL_0596;
				case 37:
					if (2 <= b)
					{
						num = 27;
						break;
					}
					goto IL_0a3e;
				case 1:
					if (3 <= b)
					{
						num = 44;
						break;
					}
					goto IL_0316;
				case 32:
					num = ((value != null) ? 22 : 57);
					break;
				case 14:
					value = null;
					return;
				case 55:
					value._ID = iD;
					goto IL_02f0;
				case 24:
					value._tag = text;
					goto IL_0613;
				case 41:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref list);
					if (b != 7)
					{
						num = 11;
						break;
					}
					goto IL_0596;
				case 39:
					value.nodeIndex = num2;
					return;
				case 13:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					list = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<List<EInputKey>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_024d;
				case 36:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					list = value.inputKeys;
					num2 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref list);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_0216;
				case 56:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 53;
						break;
					}
					goto IL_0596;
				case 44:
					value._grouptag = grouptag;
					goto IL_0316;
				case 29:
					if (2 <= b)
					{
						num = 7;
						break;
					}
					goto IL_07c4;
				case 11:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 8)
					{
					}
					goto IL_0596;
				case 9:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 42;
						break;
					}
					goto IL_0596;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 14;
						break;
					}
					num3 = (MemoryPackSerializer.release ? 8 : 8);
					num = 52;
					break;
				case 40:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 45;
						break;
					}
					goto IL_0596;
				case 23:
					value._UID = uID;
					goto IL_02be;
				case 46:
					value._ID = iD;
					goto IL_0410;
				case 15:
					value._UID = uID;
					goto IL_061f;
				case 53:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 43;
						break;
					}
					goto IL_0596;
				case 33:
					value.inputKeys = list;
					goto IL_0837;
				case 22:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					list = value.inputKeys;
					num2 = value.nodeIndex;
					goto IL_088b;
				case 28:
					value._grouptag = grouptag;
					goto IL_01d6;
				case 49:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					_ = 8;
					goto IL_0596;
				case 19:
					num = ((value == null) ? 13 : 36);
					break;
				case 4:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 16;
						break;
					}
					goto IL_0596;
				case 34:
					if (value != null)
					{
						goto IL_0216;
					}
					goto IL_024d;
				case 47:
					value._inputPortValues = inputPortValues;
					goto IL_03e0;
				case 27:
					value._name = text2;
					goto IL_0a3e;
				case 26:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(TS_SwitchInput)), ((b2)), ((b)));
					return;
				case 61:
					value.nodeIndex = num2;
					return;
				case 54:
					if ((1) <= b)
					{
						num = 23;
						break;
					}
					goto IL_02be;
				case 25:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 41;
						break;
					}
					goto IL_0596;
				case 20:
					num = ((b > b2) ? 26 : 32);
					break;
				case 51:
					value._tag = text;
					goto IL_08fd;
				case 50:
					value.inputKeys = list;
					goto IL_082b;
				case 18:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 25;
						break;
					}
					goto IL_0596;
				case 38:
					if (4 <= b)
					{
						num = 24;
						break;
					}
					goto IL_0613;
				case 12:
					if (8 <= b)
					{
						num = 39;
						break;
					}
					return;
				case 5:
					value._inputPortValues = inputPortValues;
					goto IL_03ec;
				case 2:
					if ((1) <= b)
					{
						num = 15;
						break;
					}
					goto IL_061f;
				case 21:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 40;
						break;
					}
					goto IL_0596;
				case 52:
					b2 = (byte)num3;
					num = ((b == b2) ? 19 : 20);
					break;
				case 0:
					if (6 <= b)
					{
						num = 47;
						break;
					}
					goto IL_03e0;
				case 8:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref list);
					if (b != 7)
					{
						num = 49;
						break;
					}
					goto IL_0596;
				case 58:
					if (7 <= b)
					{
						num = 33;
						break;
					}
					goto IL_0837;
				case 35:
					value = new TS_SwitchInput();
					num = ((!MemoryPackSerializer.release) ? 2 : 54);
					break;
				case 31:
					if (5 <= b)
					{
						num = 46;
						break;
					}
					goto IL_0410;
				case 60:
					{
						if (5 <= b)
						{
							num = 55;
							break;
						}
						goto IL_02f0;
					}
					IL_08fd:
					num = 31;
					break;
					IL_0613:
					num = 60;
					break;
					IL_02f0:
					num = 17;
					break;
					IL_0316:
					num = 38;
					break;
					IL_088b:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 9 : 21);
						break;
					}
					goto IL_0596;
					IL_0a3e:
					num = 1;
					break;
					IL_03e0:
					num = 3;
					break;
					IL_0596:
					num = 34;
					break;
					IL_01d6:
					num = 48;
					break;
					IL_0837:
					num = 12;
					break;
					IL_082b:
					num = 6;
					break;
					IL_061f:
					num = 37;
					break;
					IL_0410:
					num = 0;
					break;
					IL_02be:
					num = 29;
					break;
					IL_03ec:
					num = 58;
					break;
					IL_07c4:
					num = 30;
					break;
					IL_0216:
					num = 59;
					break;
					IL_024d:
					num = 35;
					break;
				}
			}
		}
	}
}
