namespace VGame.ModelView
{
	[Game.Base.UniScript.CanvasCore.Design.Name("获取上一次养成的队长", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("Functions/VGame")]
	[Color("001F54", "eed9a7")]
	[MemoryPackable(GenerateType.Object)]
	[ViewScript]
	public class GetLastCultivationLeaderNode : TriggerNode, IMemoryPackable<GetLastCultivationLeaderNode>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class GetLastCultivationLeaderNodeFormatter : MemoryPackFormatter<GetLastCultivationLeaderNode>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GetLastCultivationLeaderNode value)
			{
				GetLastCultivationLeaderNode.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref GetLastCultivationLeaderNode value)
			{
				GetLastCultivationLeaderNode.Deserialize(ref reader, ref value);
			}
		}

		[NonSerialized]
		public new ValueOutput<int> output;

		static GetLastCultivationLeaderNode()
		{
			GetLastCultivationLeaderNode.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_965_default;
			__obf_state_965_default:
				if (!MemoryPackFormatterProvider.IsRegistered<GetLastCultivationLeaderNode>())
				{
					goto __obf_state_965_3;
				}
				goto IL_0055;
			__obf_state_965_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_965_5:
				if (!MemoryPackFormatterProvider.IsRegistered<GetLastCultivationLeaderNode[]>())
				{
					goto __obf_state_965_2;
				}
				goto IL_004d;
			__obf_state_965_4:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_965_1;
				}
				return;
			__obf_state_965_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GetLastCultivationLeaderNode>)(new GetLastCultivationLeaderNodeFormatter()));
				goto IL_0055;
			__obf_state_965_2:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<GetLastCultivationLeaderNode[]>)(new ArrayFormatter<GetLastCultivationLeaderNode>()));
					goto IL_004d;
				}
			IL_0055:
				goto __obf_state_965_5;
			IL_004d:
				goto __obf_state_965_4;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GetLastCultivationLeaderNode? value) where TBufferWriter : class, IBufferWriter<byte>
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

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref GetLastCultivationLeaderNode? value)
		{
			int num = 50;
			byte b = default;
			int num2 = default;
			int num3 = default;
			int iD = default;
			byte b2 = default;
			Dictionary<string, object> inputPortValues = default;
			string uID = default;
			string text2 = default;
			string grouptag = default;
			string text = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					num = ((value == null) ? 37 : 9);
					break;
				case 0:
					if (2 <= b)
					{
						num = 12;
						break;
					}
					goto IL_07fa;
				case 30:
					value.nodeIndex = num2;
					return;
				case 49:
					value._UID = uID;
					goto IL_0422;
				case 28:
					value.nodeIndex = num2;
					return;
				case 32:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 13;
						break;
					}
					goto IL_0517;
				case 54:
					if (4 <= b)
					{
						num = 29;
						break;
					}
					goto IL_0570;
				case 21:
					if (7 <= b)
					{
						num = 30;
						break;
					}
					return;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = 3;
						break;
					}
					num3 = ((!MemoryPackSerializer.release) ? 7 : 7);
					num = 24;
					break;
				case 19:
					if (5 <= b)
					{
						num = 35;
						break;
					}
					goto IL_0309;
				case 31:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 45;
						break;
					}
					goto IL_0727;
				case 48:
					value._ID = iD;
					goto IL_0148;
				case 22:
					if (7 <= b)
					{
						num = 28;
						break;
					}
					return;
				case 27:
					value._UID = uID;
					goto IL_02b1;
				case 5:
					if (5 <= b)
					{
						num = 48;
						break;
					}
					goto IL_0148;
				case 43:
					value._grouptag = grouptag;
					goto IL_0610;
				case 55:
					num = ((b > b2) ? 47 : 4);
					break;
				case 33:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 16;
						break;
					}
					goto IL_0517;
				case 24:
					b2 = (byte)num3;
					num = ((b != b2) ? 55 : 2);
					break;
				case 35:
					value._ID = iD;
					goto IL_0309;
				case 25:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 14;
						break;
					}
					goto IL_0517;
				case 15:
					if ((1) <= b)
					{
						num = 49;
						break;
					}
					goto IL_0422;
				case 45:
					value._tag = text;
					goto IL_0727;
				case 51:
					value._grouptag = grouptag;
					goto IL_091e;
				case 38:
					value._inputPortValues = inputPortValues;
					goto IL_061c;
				case 47:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(GetLastCultivationLeaderNode)), ((b2)), ((b)));
					return;
				case 37:
					uID = null;
					text2 = null;
					grouptag = null;
					text = null;
					iD = ExprUtility.Multiply((-1691519837), (0));
					inputPortValues = null;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0250;
				case 26:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 20;
						break;
					}
					goto IL_0517;
				case 52:
					if (2 <= b)
					{
						num = 6;
						break;
					}
					goto IL_02f1;
				case 34:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					goto IL_035c;
				case 18:
					value._inputPortValues = inputPortValues;
					goto IL_02fd;
				case 7:
					if (6 <= b)
					{
						num = 18;
						break;
					}
					goto IL_02fd;
				case 11:
					if (3 <= b)
					{
						num = 51;
						break;
					}
					goto IL_091e;
				case 42:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 32;
						break;
					}
					goto IL_0517;
				case 53:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 42;
						break;
					}
					goto IL_0517;
				case 1:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					_ = 7;
					goto IL_0517;
				case 14:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != 7)
					{
					}
					goto IL_0517;
				case 39:
					if (value != null)
					{
						goto IL_0130;
					}
					goto IL_035c;
				case 3:
					value = null;
					return;
				case 12:
					value._name = text2;
					goto IL_07fa;
				case 46:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 23;
						break;
					}
					goto IL_0517;
				case 44:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 26;
						break;
					}
					goto IL_0517;
				case 13:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 46;
						break;
					}
					goto IL_0517;
				case 41:
					value._UID = uID;
					value._name = text2;
					value._grouptag = grouptag;
					value._tag = text;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num2;
					return;
				case 17:
					if (3 <= b)
					{
						num = 43;
						break;
					}
					goto IL_0610;
				case 36:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					goto IL_0130;
				case 10:
					value = new GetLastCultivationLeaderNode();
					num = ((!MemoryPackSerializer.release) ? 15 : 8);
					break;
				case 9:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					goto IL_0250;
				case 2:
					num = ((value != null) ? 36 : 34);
					break;
				case 8:
					if ((1) <= b)
					{
						num = 27;
						break;
					}
					goto IL_02b1;
				case 20:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 25;
						break;
					}
					goto IL_0517;
				case 23:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 1;
						break;
					}
					goto IL_0517;
				case 40:
					if (6 <= b)
					{
						num = 38;
						break;
					}
					goto IL_061c;
				case 6:
					value._name = text2;
					goto IL_02f1;
				case 16:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 44;
						break;
					}
					goto IL_0517;
				case 29:
					{
						value._tag = text;
						goto IL_0570;
					}
					IL_0610:
					num = 31;
					break;
					IL_02b1:
					num = 52;
					break;
					IL_0570:
					num = 19;
					break;
					IL_0130:
					num = 41;
					break;
					IL_0148:
					num = 40;
					break;
					IL_0727:
					num = 5;
					break;
					IL_02fd:
					num = 21;
					break;
					IL_035c:
					num = 10;
					break;
					IL_02f1:
					num = 11;
					break;
					IL_07fa:
					num = 17;
					break;
					IL_0250:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 33 : 53);
						break;
					}
					goto IL_0517;
					IL_0309:
					num = 7;
					break;
					IL_0517:
					num = 39;
					break;
					IL_061c:
					num = 22;
					break;
					IL_091e:
					num = 54;
					break;
					IL_0422:
					num = 0;
					break;
				}
			}
		}
	}
}
