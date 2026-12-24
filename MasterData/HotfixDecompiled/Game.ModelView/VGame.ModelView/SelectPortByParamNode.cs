namespace VGame.ModelView
{
	[Game.Base.UniScript.CanvasCore.Design.Name("根据参数选择路径节点", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("Functions/VGame")]
	[Color("E79038", "eed9a7")]
	[MemoryPackable(GenerateType.Object)]
	[ViewScript]
	public class SelectPortByParamNode : TriggerNode, IMemoryPackable<SelectPortByParamNode>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class SelectPortByParamNodeFormatter : MemoryPackFormatter<SelectPortByParamNode>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref SelectPortByParamNode value)
			{
				SelectPortByParamNode.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref SelectPortByParamNode value)
			{
				SelectPortByParamNode.Deserialize(ref reader, ref value);
			}
		}

		[NonSerialized]
		public List<FlowOutput> outSelectionFlows;

		[fsSerializeAs("characterNum")]
		[Game.Base.UniScript.CanvasCore.Design.Name("子节点最大数量", 0)]
		[MemoryPackOrder(1)]
		public int MaxCount;

		static SelectPortByParamNode()
		{
			SelectPortByParamNode.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_998_default;
			__obf_state_998_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<SelectPortByParamNode[]>)(new ArrayFormatter<SelectPortByParamNode>()));
				goto IL_0076;
			__obf_state_998_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<SelectPortByParamNode>)(new SelectPortByParamNodeFormatter()));
				goto IL_002e;
			__obf_state_998_default:
				if (!MemoryPackFormatterProvider.IsRegistered<SelectPortByParamNode>())
				{
					goto __obf_state_998_1;
				}
				goto IL_002e;
			__obf_state_998_4:
				if (!MemoryPackFormatterProvider.IsRegistered<SelectPortByParamNode[]>())
				{
					goto __obf_state_998_3;
				}
				goto IL_0076;
			__obf_state_998_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_998_2:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
					{
						goto __obf_state_998_0;
					}
					return;
				}
			IL_002e:
				goto __obf_state_998_4;
			IL_0076:
				goto __obf_state_998_2;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref SelectPortByParamNode? value) where TBufferWriter : class, IBufferWriter<byte>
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
			writer.WriteUnmanaged(in value.MaxCount, in value.nodeIndex);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref SelectPortByParamNode? value)
		{
			int num = 10;
			byte b = default;
			byte b2 = default;
			string uID = default;
			string text2 = default;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
			int maxCount = default;
			int num2 = default;
			string text = default;
			string grouptag = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 12:
					if (2 <= b)
					{
						num = 53;
						break;
					}
					goto IL_0846;
				case 60:
					value._UID = uID;
					goto IL_024f;
				case 13:
					value._tag = text2;
					goto IL_0273;
				case 39:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(SelectPortByParamNode)), ((b2)), ((b)));
					return;
				case 19:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					maxCount = value.MaxCount;
					num2 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&maxCount)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					goto IL_0953;
				case 55:
					value.nodeIndex = num2;
					return;
				case 38:
					num = ((b > b2) ? 39 : 48);
					break;
				case 32:
					num = ((value == null) ? 18 : 19);
					break;
				case 41:
					value._inputPortValues = inputPortValues;
					goto IL_07ed;
				case 34:
					if (value == null)
					{
						goto IL_0496;
					}
					goto IL_0953;
				case 20:
					value.MaxCount = maxCount;
					goto IL_07f9;
				case 29:
					if (5 <= b)
					{
						num = 3;
						break;
					}
					goto IL_07ac;
				case 58:
					if (3 <= b)
					{
						num = 5;
						break;
					}
					goto IL_02b6;
				case 3:
					value._ID = iD;
					goto IL_07ac;
				case 18:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, int>(out *(int*)((UIntPtr)(&maxCount)), out *(int*)((UIntPtr)(&num2)));
					goto IL_0496;
				case 14:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 61;
						break;
					}
					goto IL_025b;
				case 7:
					if ((1) <= b)
					{
						num = 1;
						break;
					}
					goto IL_063d;
				case 1:
					value._UID = uID;
					goto IL_063d;
				case 11:
					value._inputPortValues = inputPortValues;
					goto IL_092a;
				case 35:
					value._ID = iD;
					goto IL_08c7;
				case 26:
					if (2 <= b)
					{
						num = 42;
						break;
					}
					goto IL_04ed;
				case 23:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 54;
						break;
					}
					goto IL_025b;
				case 16:
					b2 = (byte)num3;
					num = ((b == b2) ? 32 : 38);
					break;
				case 31:
					if (4 <= b)
					{
						num = 15;
						break;
					}
					goto IL_0649;
				case 48:
					num = ((value != null) ? 56 : 57);
					break;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num3 = ((!MemoryPackSerializer.release) ? 8 : 8);
						num = 16;
					}
					else
					{
						num = 24;
					}
					break;
				case 53:
					value._name = text;
					goto IL_0846;
				case 28:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&maxCount)));
					if (b != 7)
					{
						num = 46;
						break;
					}
					goto IL_025b;
				case 40:
					if (8 <= b)
					{
						num = 55;
						break;
					}
					return;
				case 25:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 13;
						break;
					}
					goto IL_0273;
				case 37:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 51;
						break;
					}
					goto IL_025b;
				case 44:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.MaxCount = maxCount;
					value.nodeIndex = num2;
					return;
				case 24:
					value = null;
					return;
				case 57:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					inputPortValues = null;
					maxCount = 0;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0452;
				case 51:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&maxCount)));
					if (b != 7)
					{
						num = 27;
						break;
					}
					goto IL_025b;
				case 49:
					if ((1) <= b)
					{
						num = 60;
						break;
					}
					goto IL_024f;
				case 17:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 2;
						break;
					}
					goto IL_025b;
				case 4:
					value = new SelectPortByParamNode();
					num = ((!MemoryPackSerializer.release) ? 7 : 49);
					break;
				case 8:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 30;
						break;
					}
					goto IL_025b;
				case 5:
					value._grouptag = grouptag;
					goto IL_02b6;
				case 47:
					value.MaxCount = maxCount;
					goto IL_041d;
				case 0:
					if (5 <= b)
					{
						num = 35;
						break;
					}
					goto IL_08c7;
				case 33:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 28;
						break;
					}
					goto IL_025b;
				case 6:
					value._grouptag = grouptag;
					goto IL_027f;
				case 52:
					if (7 <= b)
					{
						num = 47;
						break;
					}
					goto IL_041d;
				case 61:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 37;
						break;
					}
					goto IL_025b;
				case 59:
					if (7 <= b)
					{
						num = 20;
						break;
					}
					goto IL_07f9;
				case 27:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					_ = 8;
					goto IL_025b;
				case 36:
					value.nodeIndex = num2;
					return;
				case 43:
					if (6 <= b)
					{
						num = 11;
						break;
					}
					goto IL_092a;
				case 30:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 9;
						break;
					}
					goto IL_025b;
				case 50:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 17;
						break;
					}
					goto IL_025b;
				case 46:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != 8)
					{
					}
					goto IL_025b;
				case 54:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 8;
						break;
					}
					goto IL_025b;
				case 2:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 14;
						break;
					}
					goto IL_025b;
				case 15:
					value._tag = text2;
					goto IL_0649;
				case 9:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 33;
						break;
					}
					goto IL_025b;
				case 45:
					if (8 <= b)
					{
						num = 36;
						break;
					}
					return;
				case 42:
					value._name = text;
					goto IL_04ed;
				case 56:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					maxCount = value.MaxCount;
					num2 = value.nodeIndex;
					goto IL_0452;
				case 21:
					if (6 <= b)
					{
						num = 41;
						break;
					}
					goto IL_07ed;
				case 22:
					{
						if (3 <= b)
						{
							num = 6;
							break;
						}
						goto IL_027f;
					}
					IL_0846:
					num = 58;
					break;
					IL_04ed:
					num = 22;
					break;
					IL_08c7:
					num = 21;
					break;
					IL_092a:
					num = 59;
					break;
					IL_027f:
					num = 25;
					break;
					IL_0953:
					num = 44;
					break;
					IL_063d:
					num = 12;
					break;
					IL_041d:
					num = 40;
					break;
					IL_025b:
					num = 34;
					break;
					IL_0452:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 23 : 50);
						break;
					}
					goto IL_025b;
					IL_02b6:
					num = 31;
					break;
					IL_0273:
					num = 29;
					break;
					IL_07ac:
					num = 43;
					break;
					IL_07f9:
					num = 45;
					break;
					IL_0496:
					num = 4;
					break;
					IL_07ed:
					num = 52;
					break;
					IL_024f:
					num = 26;
					break;
					IL_0649:
					num = 0;
					break;
				}
			}
		}
	}
}
