namespace VGame.ModelView
{
	[Game.Base.UniScript.CanvasCore.Design.Name("剧情树起始节点", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("StoryTree")]
	[NodeGroup("StoryTree")]
	[Color("90EE90", "eed9a7")]
	[MemoryPackable(GenerateType.Object)]
	[ViewScript]
	public class StoryTreeStartNode : TriggerNode, IStoryTreeNode, IMemoryPackable<StoryTreeStartNode>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class StoryTreeStartNodeFormatter : MemoryPackFormatter<StoryTreeStartNode>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref StoryTreeStartNode value)
			{
				StoryTreeStartNode.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref StoryTreeStartNode value)
			{
				StoryTreeStartNode.Deserialize(ref reader, ref value);
			}
		}

		protected override void RegisterPorts()
		{
			TraceRt.ViewEnter((ExprUtility.Multiply((359172783), (-327773036))));
			FlowOutput flowOutput = ((FlowNode)(this)).AddFlowOutput((string)("Out"), (string)(""));
			TraceRt.ViewExit();
			output = flowOutput;
		}

		static StoryTreeStartNode()
		{
			StoryTreeStartNode.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
			int num = 5;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
					{
						num = 0;
						continue;
					}
					return;
				case 4:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<StoryTreeStartNode>)(new StoryTreeStartNodeFormatter()));
					goto IL_0092;
				default:
					if (!MemoryPackFormatterProvider.IsRegistered<StoryTreeStartNode>())
					{
						num = 4;
						continue;
					}
					goto IL_0092;
				case 0:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
					return;
				case 2:
					if (!MemoryPackFormatterProvider.IsRegistered<StoryTreeStartNode[]>())
					{
						num = 3;
						continue;
					}
					break;
				case 3:
					{
						MemoryPackFormatterProvider.Register((MemoryPackFormatter<StoryTreeStartNode[]>)(new ArrayFormatter<StoryTreeStartNode>()));
						break;
					}
					IL_0092:
					num = 2;
					continue;
				}
				num = 1;
			}
		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref StoryTreeStartNode? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref StoryTreeStartNode? value)
		{
			int num = 13;
			byte b = default;
			int iD = default;
			byte b2 = default;
			int num2 = default;
			Dictionary<string, object> inputPortValues = default;
			int num3 = default;
			string uID = default;
			string text2 = default;
			string grouptag = default;
			string text = default;
			while (true)
			{
				switch (num)
				{
				case 28:
					num = ((value == null) ? 2 : 31);
					break;
				case 41:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 37;
						break;
					}
					goto IL_0117;
				case 14:
					if (6 <= b)
					{
						num = 30;
						break;
					}
					goto IL_0273;
				case 5:
					if (2 <= b)
					{
						num = 19;
						break;
					}
					goto IL_08a7;
				case 22:
					value._tag = text;
					goto IL_0210;
				case 8:
					if (5 <= b)
					{
						num = 38;
						break;
					}
					goto IL_0657;
				case 27:
					if (3 <= b)
					{
						num = 34;
						break;
					}
					goto IL_03cc;
				case 34:
					value._grouptag = grouptag;
					goto IL_03cc;
				case 51:
					if (4 <= b)
					{
						num = 21;
						break;
					}
					goto IL_032c;
				case 16:
					value._ID = iD;
					goto IL_041f;
				case 38:
					value._ID = iD;
					goto IL_0657;
				case 15:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 0;
						break;
					}
					goto IL_0117;
				case 24:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 40;
						break;
					}
					goto IL_0367;
				case 23:
					num = ((b <= b2) ? 26 : 25);
					break;
				case 20:
					value = null;
					return;
				case 49:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					_ = 7;
					goto IL_0117;
				case 36:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != 7)
					{
					}
					goto IL_0117;
				case 7:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 43;
						break;
					}
					goto IL_0117;
				case 4:
					value.nodeIndex = num2;
					return;
				case 19:
					value._name = text2;
					goto IL_08a7;
				case 50:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 7;
						break;
					}
					goto IL_0117;
				case 21:
					value._tag = text;
					goto IL_032c;
				case 42:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 6;
						break;
					}
					goto IL_0117;
				case 30:
					value._inputPortValues = inputPortValues;
					goto IL_0273;
				case 33:
					if (7 <= b)
					{
						num = 32;
						break;
					}
					return;
				case 47:
					if (6 <= b)
					{
						num = 55;
						break;
					}
					goto IL_0481;
				case 0:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 36;
						break;
					}
					goto IL_0117;
				case 25:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(StoryTreeStartNode)), ((b2)), ((b)));
					return;
				case 10:
					b2 = (byte)num3;
					num = ((b != b2) ? 23 : 28);
					break;
				case 9:
					uID = null;
					text2 = null;
					grouptag = null;
					text = null;
					iD = 0;
					inputPortValues = null;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_08b3;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num3 = (MemoryPackSerializer.release ? 7 : 7);
						num = 10;
					}
					else
					{
						num = 20;
					}
					break;
				case 32:
					value.nodeIndex = num2;
					return;
				case 48:
					if (4 <= b)
					{
						num = 22;
						break;
					}
					goto IL_0210;
				case 1:
					if (2 <= b)
					{
						num = 39;
						break;
					}
					goto IL_059c;
				case 35:
					if (7 <= b)
					{
						num = 4;
						break;
					}
					return;
				case 43:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 41;
						break;
					}
					goto IL_0117;
				case 54:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 15;
						break;
					}
					goto IL_0117;
				case 17:
					value = new StoryTreeStartNode();
					num = ((!MemoryPackSerializer.release) ? 29 : 24);
					break;
				case 52:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					goto IL_08b3;
				case 3:
					if (value != null)
					{
						goto IL_01f6;
					}
					goto IL_083b;
				case 53:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 49;
						break;
					}
					goto IL_0117;
				case 44:
					value._UID = uID;
					goto IL_0123;
				case 31:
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
					goto IL_01f6;
				case 39:
					value._name = text2;
					goto IL_059c;
				case 45:
					if (3 <= b)
					{
						num = 11;
						break;
					}
					goto IL_08be;
				case 2:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					goto IL_083b;
				case 6:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 54;
						break;
					}
					goto IL_0117;
				case 46:
					value._UID = uID;
					value._name = text2;
					value._grouptag = grouptag;
					value._tag = text;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num2;
					return;
				case 29:
					if ((1) <= b)
					{
						num = 44;
						break;
					}
					goto IL_0123;
				case 55:
					value._inputPortValues = inputPortValues;
					goto IL_0481;
				case 26:
					num = ((value != null) ? 52 : 9);
					break;
				case 37:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 53;
						break;
					}
					goto IL_0117;
				case 11:
					value._grouptag = grouptag;
					goto IL_08be;
				case 40:
					value._UID = uID;
					goto IL_0367;
				case 18:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 42;
						break;
					}
					goto IL_0117;
				case 12:
					{
						if (5 <= b)
						{
							num = 16;
							break;
						}
						goto IL_041f;
					}
					IL_0210:
					num = 8;
					break;
					IL_08be:
					num = 51;
					break;
					IL_0123:
					num = 5;
					break;
					IL_01f6:
					num = 46;
					break;
					IL_083b:
					num = 17;
					break;
					IL_08a7:
					num = 45;
					break;
					IL_0367:
					num = 1;
					break;
					IL_059c:
					num = 27;
					break;
					IL_041f:
					num = 47;
					break;
					IL_08b3:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 50 : 18);
						break;
					}
					goto IL_0117;
					IL_0117:
					num = 3;
					break;
					IL_032c:
					num = 12;
					break;
					IL_0273:
					num = 35;
					break;
					IL_03cc:
					num = 48;
					break;
					IL_0481:
					num = 33;
					break;
					IL_0657:
					num = 14;
					break;
				}
			}
		}
	}
}
