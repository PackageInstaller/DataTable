namespace VGame.ModelView
{
	[Game.Base.UniScript.CanvasCore.Design.Name("设置延迟Finish", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("Functions/VGame")]
	[Color("bf7fff", "eed9a7")]
	[MemoryPackable(GenerateType.Object)]
	[ViewScript]
	public class SetDelayFinishNode : TriggerNode, IMemoryPackable<SetDelayFinishNode>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class SetDelayFinishNodeFormatter : MemoryPackFormatter<SetDelayFinishNode>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref SetDelayFinishNode value)
			{
				SetDelayFinishNode.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref SetDelayFinishNode value)
			{
				SetDelayFinishNode.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("Delay")]
		[Game.Base.UniScript.CanvasCore.Design.Name("延迟Finish时间(秒)", 0)]
		[MemoryPackOrder(0)]
		public int Delay = 3;

		static SetDelayFinishNode()
		{
			SetDelayFinishNode.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_999_default;
			__obf_state_999_default:
				if (!MemoryPackFormatterProvider.IsRegistered<SetDelayFinishNode>())
				{
					goto __obf_state_999_5;
				}
				goto IL_0073;
			__obf_state_999_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<SetDelayFinishNode>)(new SetDelayFinishNodeFormatter()));
				goto IL_0073;
			__obf_state_999_0:
				if (!MemoryPackFormatterProvider.IsRegistered<SetDelayFinishNode[]>())
				{
					goto __obf_state_999_1;
				}
				goto IL_003c;
			__obf_state_999_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_999_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<SetDelayFinishNode[]>)(new ArrayFormatter<SetDelayFinishNode>()));
				goto IL_003c;
			__obf_state_999_4:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
					{
						goto __obf_state_999_2;
					}
					return;
				}
			IL_0073:
				goto __obf_state_999_0;
			IL_003c:
				goto __obf_state_999_4;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref SetDelayFinishNode? value) where TBufferWriter : class, IBufferWriter<byte>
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
			writer.WriteUnmanaged(in value.Delay, in value.nodeIndex);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref SetDelayFinishNode? value)
		{
			int num = 34;
			Dictionary<string, object> inputPortValues = default;
			byte b = default;
			int delay = default;
			int iD = default;
			int num2 = default;
			int num3 = default;
			byte b2 = default;
			string uID = default;
			string text2 = default;
			string grouptag = default;
			string text = default;
			while (true)
			{
				switch (num)
				{
				case 27:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 53;
						break;
					}
					goto IL_03aa;
				case 16:
					value.Delay = delay;
					goto IL_0769;
				case 9:
					uID = null;
					text2 = null;
					grouptag = null;
					text = null;
					iD = ExprUtility.Multiply((-1691519837), (0));
					inputPortValues = null;
					delay = ExprUtility.Multiply((-1691519837), (0));
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0367;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = 35;
						break;
					}
					num3 = ((!MemoryPackSerializer.release) ? 8 : 8);
					num = 13;
					break;
				case 38:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 57;
						break;
					}
					goto IL_03aa;
				case 50:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 28;
						break;
					}
					goto IL_022a;
				case 15:
					if (4 <= b)
					{
						num = 48;
						break;
					}
					goto IL_03df;
				case 25:
					value.Delay = delay;
					goto IL_039e;
				case 37:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					delay = value.Delay;
					num2 = value.nodeIndex;
					goto IL_0367;
				case 7:
					if (4 <= b)
					{
						num = 2;
						break;
					}
					goto IL_0456;
				case 59:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 39;
						break;
					}
					goto IL_03aa;
				case 32:
					num = ((value != null) ? 37 : 9);
					break;
				case 46:
					value._ID = iD;
					goto IL_02f0;
				case 45:
					if (8 <= b)
					{
						num = 1;
						break;
					}
					return;
				case 52:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 43;
						break;
					}
					goto IL_03aa;
				case 5:
					if (5 <= b)
					{
						num = 46;
						break;
					}
					goto IL_02f0;
				case 3:
					value._UID = uID;
					goto IL_05aa;
				case 42:
					num = ((b <= b2) ? 32 : 19);
					break;
				case 30:
					if (6 <= b)
					{
						num = 47;
						break;
					}
					goto IL_01a6;
				case 14:
					value.nodeIndex = num2;
					return;
				case 39:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 17;
						break;
					}
					goto IL_03aa;
				case 8:
					if (6 <= b)
					{
						num = 26;
						break;
					}
					goto IL_090b;
				case 41:
					if (5 <= b)
					{
						num = 55;
						break;
					}
					goto IL_010b;
				case 2:
					value._tag = text;
					goto IL_0456;
				case 23:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&delay)));
					if (b != 7)
					{
						num = 6;
						break;
					}
					goto IL_03aa;
				case 1:
					value.nodeIndex = num2;
					return;
				case 13:
					b2 = (byte)num3;
					num = ((b == b2) ? 24 : 42);
					break;
				case 28:
					value._UID = uID;
					goto IL_022a;
				case 58:
					if (3 <= b)
					{
						num = 10;
						break;
					}
					goto IL_071c;
				case 12:
					if (7 <= b)
					{
						num = 25;
						break;
					}
					goto IL_039e;
				case 31:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 38;
						break;
					}
					goto IL_03aa;
				case 56:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 59;
						break;
					}
					goto IL_03aa;
				case 47:
					value._inputPortValues = inputPortValues;
					goto IL_01a6;
				case 43:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 31;
						break;
					}
					goto IL_03aa;
				case 24:
					num = ((value == null) ? 49 : 40);
					break;
				case 49:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, int>(out *(int*)((UIntPtr)(&delay)), out *(int*)((UIntPtr)(&num2)));
					goto IL_06c0;
				case 19:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(SetDelayFinishNode)), ((b2)), ((b)));
					return;
				case 29:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					_ = 8;
					goto IL_03aa;
				case 4:
					if (7 <= b)
					{
						num = 16;
						break;
					}
					goto IL_0769;
				case 26:
					value._inputPortValues = inputPortValues;
					goto IL_090b;
				case 48:
					value._tag = text;
					goto IL_03df;
				case 60:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 3;
						break;
					}
					goto IL_05aa;
				case 36:
					value._grouptag = grouptag;
					goto IL_066a;
				case 18:
					if (3 <= b)
					{
						num = 36;
						break;
					}
					goto IL_066a;
				case 44:
					value = new SetDelayFinishNode();
					num = ((!MemoryPackSerializer.release) ? 50 : 60);
					break;
				case 11:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 22;
						break;
					}
					goto IL_03aa;
				case 51:
					if (value == null)
					{
						goto IL_06c0;
					}
					goto IL_09d9;
				case 20:
					value._name = text2;
					goto IL_0a34;
				case 61:
					value._name = text2;
					goto IL_065e;
				case 53:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&delay)));
					if (b != 7)
					{
						num = 29;
						break;
					}
					goto IL_03aa;
				case 40:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					delay = value.Delay;
					num2 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&delay)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					goto IL_09d9;
				case 35:
					value = null;
					return;
				case 54:
					if (8 <= b)
					{
						num = 14;
						break;
					}
					return;
				case 0:
					if (2 <= b)
					{
						num = 61;
						break;
					}
					goto IL_065e;
				case 55:
					value._ID = iD;
					goto IL_010b;
				case 21:
					value._UID = uID;
					value._name = text2;
					value._grouptag = grouptag;
					value._tag = text;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.Delay = delay;
					value.nodeIndex = num2;
					return;
				case 57:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 27;
						break;
					}
					goto IL_03aa;
				case 10:
					value._grouptag = grouptag;
					goto IL_071c;
				case 17:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 11;
						break;
					}
					goto IL_03aa;
				case 22:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 23;
						break;
					}
					goto IL_03aa;
				case 6:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != 8)
					{
					}
					goto IL_03aa;
				case 33:
					{
						if (2 <= b)
						{
							num = 20;
							break;
						}
						goto IL_0a34;
					}
					IL_05aa:
					num = 33;
					break;
					IL_022a:
					num = 0;
					break;
					IL_065e:
					num = 58;
					break;
					IL_0a34:
					num = 18;
					break;
					IL_09d9:
					num = 21;
					break;
					IL_066a:
					num = 7;
					break;
					IL_02f0:
					num = 30;
					break;
					IL_06c0:
					num = 44;
					break;
					IL_0367:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 56 : 52);
						break;
					}
					goto IL_03aa;
					IL_0769:
					num = 45;
					break;
					IL_03aa:
					num = 51;
					break;
					IL_071c:
					num = 15;
					break;
					IL_0456:
					num = 41;
					break;
					IL_039e:
					num = 54;
					break;
					IL_010b:
					num = 8;
					break;
					IL_090b:
					num = 4;
					break;
					IL_03df:
					num = 5;
					break;
					IL_01a6:
					num = 12;
					break;
				}
			}
		}
	}
}
