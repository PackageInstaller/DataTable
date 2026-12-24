namespace VGame.ModelView
{
	[Game.Base.UniScript.CanvasCore.Design.Name("关闭指定UI", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("Functions/VGame")]
	[Color("FFE4C4", "eed9a7")]
	[MemoryPackable(GenerateType.Object)]
	[ViewScript]
	public class CloseUINode : TriggerNode, IMemoryPackable<CloseUINode>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class CloseUINodeFormatter : MemoryPackFormatter<CloseUINode>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CloseUINode value)
			{
				CloseUINode.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref CloseUINode value)
			{
				CloseUINode.Deserialize(ref reader, ref value);
			}
		}

		[NonSerialized]
		public Flow cachedFlow;

		[fsSerializeAs("UIName")]
		[Game.Base.UniScript.CanvasCore.Design.Name("UI名", 0)]
		[MemoryPackOrder(1)]
		public string UIName;

		[fsSerializeAs("Delay")]
		[Game.Base.UniScript.CanvasCore.Design.Name("延迟关闭", 0)]
		[MemoryPackOrder(2)]
		public float Delay;

		static CloseUINode()
		{
			CloseUINode.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_902_default;
			__obf_state_902_3:
				if (!MemoryPackFormatterProvider.IsRegistered<CloseUINode[]>())
				{
					goto __obf_state_902_2;
				}
				goto IL_0026;
			__obf_state_902_1:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_902_5;
				}
				return;
			__obf_state_902_default:
				if (!MemoryPackFormatterProvider.IsRegistered<CloseUINode>())
				{
					goto __obf_state_902_0;
				}
				goto IL_009a;
			__obf_state_902_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CloseUINode>)(new CloseUINodeFormatter()));
				goto IL_009a;
			__obf_state_902_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CloseUINode[]>)(new ArrayFormatter<CloseUINode>()));
				goto IL_0026;
			__obf_state_902_5:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
					return;
				}
			IL_009a:
				goto __obf_state_902_3;
			IL_0026:
				goto __obf_state_902_1;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CloseUINode? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte memberCount = (byte)(MemoryPackSerializer.release ? 9 : 9);
			writer.WriteObjectHeader(memberCount);
			writer.WriteString(value._UID);
			writer.WriteString(value._name);
			writer.WriteString(value._grouptag);
			writer.WriteString(value._tag);
			writer.WriteUnmanaged(in value._ID);
			writer.WriteValue(in value._inputPortValues);
			writer.WriteString(value.UIName);
			writer.WriteUnmanaged(in value.Delay, in value.nodeIndex);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CloseUINode? value)
		{
			int num = 34;
			Dictionary<string, object> inputPortValues = default;
			byte b = default;
			float delay = default;
			int iD = default;
			int num2 = default;
			string uID = default;
			string text2 = default;
			string grouptag = default;
			string text = default;
			string uIName = default;
			byte b2 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 30:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 15;
						break;
					}
					goto IL_07b4;
				case 3:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 9;
						break;
					}
					goto IL_07b4;
				case 4:
					if (5 <= b)
					{
						num = 41;
						break;
					}
					goto IL_07fd;
				case 31:
					if (8 <= b)
					{
						num = 39;
						break;
					}
					goto IL_0594;
				case 20:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 49;
						break;
					}
					goto IL_07b4;
				case 58:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 5;
						break;
					}
					goto IL_07b4;
				case 22:
					if (3 <= b)
					{
						num = 38;
						break;
					}
					goto IL_065d;
				case 39:
					value.Delay = delay;
					goto IL_0594;
				case 37:
					if (6 <= b)
					{
						num = 67;
						break;
					}
					goto IL_09af;
				case 18:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 51;
						break;
					}
					goto IL_07b4;
				case 6:
					value.UIName = uIName;
					goto IL_08ad;
				case 15:
					uIName = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 7)
					{
						num = 60;
						break;
					}
					goto IL_07b4;
				case 64:
					if (8 <= b)
					{
						num = 55;
						break;
					}
					goto IL_090b;
				case 52:
					value._UID = uID;
					value._name = text2;
					value._grouptag = grouptag;
					value._tag = text;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.UIName = uIName;
					value.Delay = delay;
					value.nodeIndex = num2;
					return;
				case 36:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 42;
						break;
					}
					goto IL_0540;
				case 9:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 58;
						break;
					}
					goto IL_07b4;
				case 19:
					if (2 <= b)
					{
						num = 43;
						break;
					}
					goto IL_05d4;
				case 59:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 35;
						break;
					}
					goto IL_0974;
				case 13:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					uIName = value.UIName;
					delay = value.Delay;
					num2 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					uIName = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&delay)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					goto IL_0a09;
				case 11:
					b2 = (byte)num3;
					num = ((b != b2) ? 65 : 28);
					break;
				case 0:
					if (7 <= b)
					{
						num = 6;
						break;
					}
					goto IL_08ad;
				case 5:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 30;
						break;
					}
					goto IL_07b4;
				case 45:
					value._ID = iD;
					goto IL_021f;
				case 54:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 44;
						break;
					}
					goto IL_0368;
				case 43:
					value._name = text2;
					goto IL_05d4;
				case 40:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(CloseUINode)), ((b2)), ((b)));
					return;
				case 61:
					value = new CloseUINode();
					num = (MemoryPackSerializer.release ? 54 : 59);
					break;
				case 21:
					if (value == null)
					{
						goto IL_0968;
					}
					goto IL_0a09;
				case 50:
					value = null;
					return;
				case 53:
					if (6 <= b)
					{
						num = 17;
						break;
					}
					goto IL_07a8;
				case 33:
					uIName = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 7)
					{
						num = 66;
						break;
					}
					goto IL_07b4;
				case 65:
					num = ((b <= b2) ? 63 : 40);
					break;
				case 55:
					value.Delay = delay;
					goto IL_090b;
				case 57:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					uIName = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float, int>(out *(float*)((UIntPtr)(&delay)), out *(int*)((UIntPtr)(&num2)));
					goto IL_0968;
				case 49:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 12;
						break;
					}
					goto IL_07b4;
				case 32:
					value._name = text2;
					goto IL_04c0;
				case 47:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 3;
						break;
					}
					goto IL_07b4;
				case 63:
					num = ((value != null) ? 27 : 1);
					break;
				case 41:
					value._ID = iD;
					goto IL_07fd;
				case 7:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					_ = 9;
					goto IL_07b4;
				case 14:
					if (7 <= b)
					{
						num = 25;
						break;
					}
					goto IL_0621;
				case 67:
					value._inputPortValues = inputPortValues;
					goto IL_09af;
				case 48:
					if (3 <= b)
					{
						num = 23;
						break;
					}
					goto IL_095c;
				case 24:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 20;
						break;
					}
					goto IL_07b4;
				case 62:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != 9)
					{
					}
					goto IL_07b4;
				case 25:
					value.UIName = uIName;
					goto IL_0621;
				case 66:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&delay)));
					if (b != 8)
					{
						num = 7;
						break;
					}
					goto IL_07b4;
				case 12:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 18;
						break;
					}
					goto IL_07b4;
				case 2:
					if (5 <= b)
					{
						num = 45;
						break;
					}
					goto IL_021f;
				case 35:
					value._UID = uID;
					goto IL_0974;
				case 51:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 33;
						break;
					}
					goto IL_07b4;
				case 44:
					value._UID = uID;
					goto IL_0368;
				case 26:
					if (9 <= b)
					{
						num = 56;
						break;
					}
					return;
				case 8:
					if (2 <= b)
					{
						num = 32;
						break;
					}
					goto IL_04c0;
				case 29:
					value.nodeIndex = num2;
					return;
				case 38:
					value._grouptag = grouptag;
					goto IL_065d;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num3 = ((!MemoryPackSerializer.release) ? 9 : 9);
						num = 11;
					}
					else
					{
						num = 50;
					}
					break;
				case 23:
					value._grouptag = grouptag;
					goto IL_095c;
				case 46:
					if (9 <= b)
					{
						num = 29;
						break;
					}
					return;
				case 60:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&delay)));
					if (b != 8)
					{
						num = 62;
						break;
					}
					goto IL_07b4;
				case 56:
					value.nodeIndex = num2;
					return;
				case 27:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					uIName = value.UIName;
					delay = value.Delay;
					num2 = value.nodeIndex;
					goto IL_0258;
				case 17:
					value._inputPortValues = inputPortValues;
					goto IL_07a8;
				case 10:
					if (4 <= b)
					{
						num = 16;
						break;
					}
					goto IL_0af7;
				case 28:
					num = ((value == null) ? 57 : 13);
					break;
				case 1:
					uID = null;
					text2 = null;
					grouptag = null;
					text = null;
					iD = ExprUtility.Multiply((-1691519837), (0));
					inputPortValues = null;
					uIName = null;
					delay = 1913848805;
					num2 = 0;
					goto IL_0258;
				case 16:
					value._tag = text;
					goto IL_0af7;
				case 42:
					{
						value._tag = text;
						goto IL_0540;
					}
					IL_0af7:
					num = 4;
					break;
					IL_0258:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 47 : 24);
						break;
					}
					goto IL_07b4;
					IL_065d:
					num = 10;
					break;
					IL_0a09:
					num = 52;
					break;
					IL_0974:
					num = 19;
					break;
					IL_07fd:
					num = 53;
					break;
					IL_05d4:
					num = 48;
					break;
					IL_0540:
					num = 2;
					break;
					IL_095c:
					num = 36;
					break;
					IL_0621:
					num = 31;
					break;
					IL_090b:
					num = 46;
					break;
					IL_04c0:
					num = 22;
					break;
					IL_07b4:
					num = 21;
					break;
					IL_08ad:
					num = 64;
					break;
					IL_0594:
					num = 26;
					break;
					IL_07a8:
					num = 14;
					break;
					IL_0968:
					num = 61;
					break;
					IL_09af:
					num = 0;
					break;
					IL_0368:
					num = 8;
					break;
					IL_021f:
					num = 37;
					break;
				}
			}
		}
	}
}
