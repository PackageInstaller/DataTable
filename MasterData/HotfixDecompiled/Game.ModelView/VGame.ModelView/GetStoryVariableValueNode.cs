namespace VGame.ModelView
{
	[Game.Base.UniScript.CanvasCore.Design.Name("获取剧情变量的值", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("Functions/VGame")]
	[Color("001F54", "eed9a7")]
	[MemoryPackable(GenerateType.Object)]
	[ViewScript]
	public class GetStoryVariableValueNode : TriggerNode, IMemoryPackable<GetStoryVariableValueNode>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class GetStoryVariableValueNodeFormatter : MemoryPackFormatter<GetStoryVariableValueNode>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GetStoryVariableValueNode value)
			{
				GetStoryVariableValueNode.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref GetStoryVariableValueNode value)
			{
				GetStoryVariableValueNode.Deserialize(ref reader, ref value);
			}
		}

		[NonSerialized]
		public new ValueOutput<int> output;

		[NonSerialized]
		public new ValueInput<StoryVariable> input;

		static GetStoryVariableValueNode()
		{
			GetStoryVariableValueNode.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 3:
					if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
					{
						num = 0;
						continue;
					}
					return;
				case 5:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<GetStoryVariableValueNode>)(new GetStoryVariableValueNodeFormatter()));
					break;
				case 0:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
					return;
				default:
					if (!MemoryPackFormatterProvider.IsRegistered<GetStoryVariableValueNode>())
					{
						num = 5;
						continue;
					}
					break;
				case 4:
					if (!MemoryPackFormatterProvider.IsRegistered<GetStoryVariableValueNode[]>())
					{
						num = 1;
						continue;
					}
					goto IL_0058;
				case 1:
					{
						MemoryPackFormatterProvider.Register((MemoryPackFormatter<GetStoryVariableValueNode[]>)(new ArrayFormatter<GetStoryVariableValueNode>()));
						goto IL_0058;
					}
					IL_0058:
					num = 3;
					continue;
				}
				num = 4;
			}
		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GetStoryVariableValueNode? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref GetStoryVariableValueNode? value)
		{
			int num = 39;
			byte b = default;
			byte b2 = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
			int num2 = default;
			string text2 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 7:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 32;
						break;
					}
					goto IL_078b;
				case 47:
					if (2 <= b)
					{
						num = 20;
						break;
					}
					goto IL_094b;
				case 20:
					value._name = text;
					goto IL_094b;
				case 55:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(GetStoryVariableValueNode)), ((b2)), ((b)));
					return;
				case 53:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 23;
						break;
					}
					goto IL_078b;
				case 42:
					if (6 <= b)
					{
						num = 3;
						break;
					}
					goto IL_05c5;
				case 35:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 44;
						break;
					}
					goto IL_078b;
				case 19:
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
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					goto IL_01e6;
				case 6:
					value._grouptag = grouptag;
					goto IL_023d;
				case 36:
					if (2 <= b)
					{
						num = 15;
						break;
					}
					goto IL_05b9;
				case 34:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 31;
						break;
					}
					goto IL_05ee;
				case 14:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 38;
						break;
					}
					goto IL_078b;
				case 33:
					if (4 <= b)
					{
						num = 5;
						break;
					}
					goto IL_0711;
				case 49:
					if ((1) <= b)
					{
						num = 22;
						break;
					}
					goto IL_071d;
				case 37:
					num = ((b > b2) ? 55 : 50);
					break;
				case 41:
					if (4 <= b)
					{
						num = 9;
						break;
					}
					goto IL_0525;
				case 44:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 45;
						break;
					}
					goto IL_078b;
				case 17:
					if (7 <= b)
					{
						num = 26;
						break;
					}
					return;
				case 11:
					if (value != null)
					{
						goto IL_01e6;
					}
					goto IL_08e6;
				case 10:
					value.nodeIndex = num2;
					return;
				case 8:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 52;
						break;
					}
					goto IL_078b;
				case 31:
					value._UID = uID;
					goto IL_05ee;
				case 45:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 8;
						break;
					}
					goto IL_078b;
				case 23:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 24;
						break;
					}
					goto IL_078b;
				case 5:
					value._tag = text2;
					goto IL_0711;
				case 15:
					value._name = text;
					goto IL_05b9;
				case 26:
					value.nodeIndex = num2;
					return;
				case 38:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					_ = 7;
					goto IL_078b;
				case 40:
					value = new GetStoryVariableValueNode();
					num = (MemoryPackSerializer.release ? 49 : 34);
					break;
				case 28:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 48;
						break;
					}
					goto IL_078b;
				case 50:
					num = ((value == null) ? 0 : 51);
					break;
				case 24:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 28;
						break;
					}
					goto IL_078b;
				case 51:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					goto IL_01f2;
				case 22:
					value._UID = uID;
					goto IL_071d;
				case 43:
					if (3 <= b)
					{
						num = 6;
						break;
					}
					goto IL_023d;
				case 52:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 14;
						break;
					}
					goto IL_078b;
				case 13:
					if (3 <= b)
					{
						num = 25;
						break;
					}
					goto IL_08b2;
				case 32:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 53;
						break;
					}
					goto IL_078b;
				case 30:
					if (5 <= b)
					{
						num = 27;
						break;
					}
					goto IL_08a6;
				case 48:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != 7)
					{
					}
					goto IL_078b;
				case 3:
					value._inputPortValues = inputPortValues;
					goto IL_05c5;
				case 25:
					value._grouptag = grouptag;
					goto IL_08b2;
				case 18:
					value._inputPortValues = inputPortValues;
					goto IL_075c;
				case 1:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					goto IL_08e6;
				case 12:
					b2 = (byte)num3;
					num = ((b != b2) ? 37 : 4);
					break;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num3 = (MemoryPackSerializer.release ? 7 : 7);
						num = 12;
					}
					else
					{
						num = 2;
					}
					break;
				case 27:
					value._ID = iD;
					goto IL_08a6;
				case 4:
					num = ((value != null) ? 19 : 1);
					break;
				case 9:
					value._tag = text2;
					goto IL_0525;
				case 16:
					value._ID = iD;
					goto IL_0651;
				case 46:
					if (6 <= b)
					{
						num = 18;
						break;
					}
					goto IL_075c;
				case 2:
					value = null;
					return;
				case 29:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num2;
					return;
				case 21:
					if (5 <= b)
					{
						num = 16;
						break;
					}
					goto IL_0651;
				case 0:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					inputPortValues = null;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_01f2;
				case 54:
					{
						if (7 <= b)
						{
							num = 10;
							break;
						}
						return;
					}
					IL_08e6:
					num = 40;
					break;
					IL_0651:
					num = 46;
					break;
					IL_078b:
					num = 11;
					break;
					IL_094b:
					num = 43;
					break;
					IL_0525:
					num = 21;
					break;
					IL_05c5:
					num = 54;
					break;
					IL_075c:
					num = 17;
					break;
					IL_08a6:
					num = 42;
					break;
					IL_071d:
					num = 36;
					break;
					IL_08b2:
					num = 41;
					break;
					IL_0711:
					num = 30;
					break;
					IL_01f2:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 35 : 7);
						break;
					}
					goto IL_078b;
					IL_05ee:
					num = 47;
					break;
					IL_05b9:
					num = 13;
					break;
					IL_023d:
					num = 33;
					break;
					IL_01e6:
					num = 29;
					break;
				}
			}
		}
	}
}
