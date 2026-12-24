namespace VGame.ModelView
{
	[Game.Base.UniScript.CanvasCore.Design.Name("概率随机", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("Flow Controllers")]
	[MemoryPackable(GenerateType.Object)]
	[ViewScript]
	public class SplitRandomNode : TriggerNode, IMemoryPackable<SplitRandomNode>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class SplitRandomNodeFormatter : MemoryPackFormatter<SplitRandomNode>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref SplitRandomNode value)
			{
				SplitRandomNode.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref SplitRandomNode value)
			{
				SplitRandomNode.Deserialize(ref reader, ref value);
			}
		}

		[NonSerialized]
		public List<FlowOutput> outSelectionFlows;

		[fsSerializeAs("randomMode")]
		[Game.Base.UniScript.CanvasCore.Design.Name("随机模式", 0)]
		[MemoryPackOrder(1)]
		public RandomMode RandomMode;

		[fsSerializeAs("portCount")]
		[Game.Base.UniScript.CanvasCore.Design.Name("出口数量", 0)]
		[MemoryPackOrder(2)]
		public int PortCount = 2;

		[fsSerializeAs("weights")]
		[Game.Base.UniScript.CanvasCore.Design.Name("权重列表(手动模式)", 0)]
		[MemoryPackOrder(3)]
		public List<int> Weights = new List<int>();

		static SplitRandomNode()
		{
			SplitRandomNode.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_1003_default;
			__obf_state_1003_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<RandomMode>)(new UnmanagedFormatter<RandomMode>()));
				goto IL_008f;
			__obf_state_1003_7:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				goto IL_0132;
			__obf_state_1003_8:
				if (!MemoryPackFormatterProvider.IsRegistered<SplitRandomNode[]>())
				{
					goto __obf_state_1003_6;
				}
				goto IL_013d;
			__obf_state_1003_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<int>>)(new ListFormatter<int>()));
				return;
			__obf_state_1003_9:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<SplitRandomNode>)(new SplitRandomNodeFormatter()));
				goto IL_0041;
			__obf_state_1003_default:
				if (!MemoryPackFormatterProvider.IsRegistered<SplitRandomNode>())
				{
					goto __obf_state_1003_9;
				}
				goto IL_0041;
			__obf_state_1003_0:
				if (!MemoryPackFormatterProvider.IsRegistered<RandomMode>())
				{
					goto __obf_state_1003_4;
				}
				goto IL_008f;
			__obf_state_1003_6:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<SplitRandomNode[]>)(new ArrayFormatter<SplitRandomNode>()));
				goto IL_013d;
			__obf_state_1003_5:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_1003_7;
				}
				goto IL_0132;
			__obf_state_1003_1:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<List<int>>())
					{
						goto __obf_state_1003_2;
					}
					return;
				}
			IL_013d:
				goto __obf_state_1003_5;
			IL_0132:
				goto __obf_state_1003_0;
			IL_0041:
				goto __obf_state_1003_8;
			IL_008f:
				goto __obf_state_1003_1;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref SplitRandomNode? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte memberCount = (byte)(MemoryPackSerializer.release ? ExprUtility.Add((-201418147), (201418157)) : (10));
			writer.WriteObjectHeader(memberCount);
			writer.WriteString(value._UID);
			writer.WriteString(value._name);
			writer.WriteString(value._grouptag);
			writer.WriteString(value._tag);
			writer.WriteUnmanaged(in value._ID);
			writer.WriteValue(in value._inputPortValues);
			writer.WriteUnmanaged(in value.RandomMode, in value.PortCount);
			writer.WriteValue(in value.Weights);
			writer.WriteUnmanaged(in value.nodeIndex);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref SplitRandomNode? value)
		{
			int num = 61;
			byte b = default;
			byte b2 = default;
			Dictionary<string, object> inputPortValues = default;
			List<int> weights = default;
			int iD = default;
			RandomMode randomMode = default;
			int portCount = default;
			int num2 = default;
			int num3 = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			while (true)
			{
				int num4;
				switch (num)
				{
				case 7:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 13;
						break;
					}
					goto IL_08b0;
				case 1:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(SplitRandomNode)), ((b2)), ((b)));
					return;
				case 5:
					value._inputPortValues = inputPortValues;
					goto IL_0270;
				case 40:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 65;
						break;
					}
					goto IL_08b0;
				case 15:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<int>?*)((UIntPtr)(&weights)));
					if (b != 9)
					{
						num = 66;
						break;
					}
					goto IL_08b0;
				case 33:
					if (6 <= b)
					{
						num = 18;
						break;
					}
					goto IL_05b7;
				case 55:
					if (8 <= b)
					{
						num = 64;
						break;
					}
					goto IL_01d6;
				case 58:
					value.Weights = weights;
					goto IL_0198;
				case 53:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					inputPortValues = null;
					randomMode = (RandomMode)(0);
					portCount = 0;
					weights = null;
					num2 = 0;
					goto IL_02cb;
				case 25:
					if (2 <= b)
					{
						num = 10;
						break;
					}
					goto IL_0766;
				case 42:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 39;
						break;
					}
					goto IL_08b0;
				case 39:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 16;
						break;
					}
					goto IL_08b0;
				case 36:
					if (6 <= b)
					{
						num = 5;
						break;
					}
					goto IL_0270;
				case 63:
					if ((1) <= b)
					{
						num = 0;
						break;
					}
					goto IL_05fe;
				case 30:
					if (2 <= b)
					{
						num = 9;
						break;
					}
					goto IL_0a0d;
				case 9:
					value._name = text;
					goto IL_0a0d;
				case 70:
					if (8 <= b)
					{
						num = 14;
						break;
					}
					goto IL_0772;
				case 74:
					b2 = (byte)num3;
					num = ((b != b2) ? 17 : 21);
					break;
				case 17:
					num = ((b <= b2) ? 68 : 1);
					break;
				case 64:
					value.PortCount = portCount;
					goto IL_01d6;
				case 66:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					_ = 10;
					goto IL_08b0;
				case 21:
					num = ((value != null) ? 48 : 47);
					break;
				case 60:
					if (5 <= b)
					{
						num = 27;
						break;
					}
					goto IL_078c;
				case 46:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 49;
						break;
					}
					goto IL_08b0;
				case 38:
					value._tag = text2;
					goto IL_0289;
				case 56:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&portCount)));
					if (b != 8)
					{
						num = 23;
						break;
					}
					goto IL_08b0;
				case 16:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 69;
						break;
					}
					goto IL_08b0;
				case 2:
					num4 = 10;
					goto IL_0cc5;
				case 0:
					value._UID = uID;
					goto IL_05fe;
				case 62:
					if (10 <= b)
					{
						num = 52;
						break;
					}
					return;
				case 8:
					if (3 <= b)
					{
						num = 67;
						break;
					}
					goto IL_04bb;
				case 72:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&portCount)));
					if (b != 8)
					{
						num = 15;
						break;
					}
					goto IL_08b0;
				case 37:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 24;
						break;
					}
					goto IL_08b0;
				case 29:
					value._UID = uID;
					goto IL_06a2;
				case 44:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 40;
						break;
					}
					goto IL_08b0;
				case 45:
					if (4 <= b)
					{
						num = 28;
						break;
					}
					goto IL_0bc3;
				case 73:
					value.RandomMode = randomMode;
					goto IL_0703;
				case 23:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<int>?*)((UIntPtr)(&weights)));
					if (b != 9)
					{
						num = 51;
						break;
					}
					goto IL_08b0;
				case 32:
					value.nodeIndex = num2;
					return;
				case 20:
					if (7 <= b)
					{
						num = 73;
						break;
					}
					goto IL_0703;
				case 59:
					if (10 <= b)
					{
						num = 32;
						break;
					}
					return;
				case 69:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<RandomMode>(out *(RandomMode*)((UIntPtr)(&randomMode)));
					if (b != 7)
					{
						num = 56;
						break;
					}
					goto IL_08b0;
				case 57:
					value._ID = iD;
					goto IL_0821;
				case 34:
					if (9 <= b)
					{
						num = 58;
						break;
					}
					goto IL_0198;
				case 43:
					num4 = ExprUtility.Add((-201418147), (201418157));
					goto IL_0cc5;
				case 4:
					if (9 <= b)
					{
						num = 35;
						break;
					}
					goto IL_05f2;
				case 51:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != 10)
					{
					}
					goto IL_08b0;
				case 65:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<RandomMode>(out *(RandomMode*)((UIntPtr)(&randomMode)));
					if (b != 7)
					{
						num = 72;
						break;
					}
					goto IL_08b0;
				case 31:
					if (7 <= b)
					{
						num = 3;
						break;
					}
					goto IL_020b;
				case 71:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					randomMode = value.RandomMode;
					portCount = value.PortCount;
					weights = value.Weights;
					num2 = value.nodeIndex;
					goto IL_02cb;
				case 24:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 7;
						break;
					}
					goto IL_08b0;
				case 28:
					value._tag = text2;
					goto IL_0bc3;
				case 75:
					if (3 <= b)
					{
						num = 41;
						break;
					}
					goto IL_062e;
				case 48:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					randomMode = value.RandomMode;
					portCount = value.PortCount;
					weights = value.Weights;
					num2 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<RandomMode>(out *(RandomMode*)((UIntPtr)(&randomMode)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&portCount)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<int>?*)((UIntPtr)(&weights)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					goto IL_01b0;
				case 6:
					value = new SplitRandomNode();
					num = (MemoryPackSerializer.release ? 63 : 11);
					break;
				case 68:
					num = ((value == null) ? 53 : 71);
					break;
				case 11:
					if ((1) <= b)
					{
						num = 29;
						break;
					}
					goto IL_06a2;
				case 41:
					value._grouptag = grouptag;
					goto IL_062e;
				case 18:
					value._inputPortValues = inputPortValues;
					goto IL_05b7;
				case 3:
					value.RandomMode = randomMode;
					goto IL_020b;
				case 14:
					value.PortCount = portCount;
					goto IL_0772;
				case 19:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 42;
						break;
					}
					goto IL_08b0;
				case 50:
					value = null;
					return;
				case 22:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.RandomMode = randomMode;
					value.PortCount = portCount;
					value.Weights = weights;
					value.nodeIndex = num2;
					return;
				case 13:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 44;
						break;
					}
					goto IL_08b0;
				case 67:
					value._grouptag = grouptag;
					goto IL_04bb;
				case 35:
					value.Weights = weights;
					goto IL_05f2;
				case 54:
					if (5 <= b)
					{
						num = 57;
						break;
					}
					goto IL_0821;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = ((!MemoryPackSerializer.release) ? 2 : 43);
					}
					else
					{
						num = 50;
					}
					break;
				case 10:
					value._name = text;
					goto IL_0766;
				case 27:
					value._ID = iD;
					goto IL_078c;
				case 49:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 19;
						break;
					}
					goto IL_08b0;
				case 52:
					value.nodeIndex = num2;
					return;
				case 26:
					if (value == null)
					{
						goto IL_018c;
					}
					goto IL_01b0;
				case 12:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 38;
						break;
					}
					goto IL_0289;
				case 47:
					{
						uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
						text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
						grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
						text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
						((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
						inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
						((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<RandomMode, int>(out *(RandomMode*)((UIntPtr)(&randomMode)), out *(int*)((UIntPtr)(&portCount)));
						weights = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<List<int>>();
						((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
						goto IL_018c;
					}
					IL_02cb:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 46 : 37);
						break;
					}
					goto IL_08b0;
					IL_018c:
					num = 6;
					break;
					IL_078c:
					num = 36;
					break;
					IL_08b0:
					num = 26;
					break;
					IL_0198:
					num = 59;
					break;
					IL_01b0:
					num = 22;
					break;
					IL_0270:
					num = 31;
					break;
					IL_062e:
					num = 45;
					break;
					IL_0772:
					num = 34;
					break;
					IL_020b:
					num = 70;
					break;
					IL_01d6:
					num = 4;
					break;
					IL_05f2:
					num = 62;
					break;
					IL_0a0d:
					num = 8;
					break;
					IL_0821:
					num = 33;
					break;
					IL_05fe:
					num = 25;
					break;
					IL_0703:
					num = 55;
					break;
					IL_0bc3:
					num = 54;
					break;
					IL_06a2:
					num = 30;
					break;
					IL_05b7:
					num = 20;
					break;
					IL_04bb:
					num = 12;
					break;
					IL_0cc5:
					num3 = num4;
					num = 74;
					break;
					IL_0766:
					num = 75;
					break;
					IL_0289:
					num = 60;
					break;
				}
			}
		}
	}
}
