namespace VGame.ModelView
{
	[Game.Base.UniScript.CanvasCore.Design.Name("切换抗锯齿节点", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("Functions/VGame")]
	[Color("001F54", "eed9a7")]
	[MemoryPackable(GenerateType.Object)]
	[ViewScript]
	public class ChangeAANode : TriggerNode, IMemoryPackable<ChangeAANode>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class ChangeAANodeFormatter : MemoryPackFormatter<ChangeAANode>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref ChangeAANode value)
			{
				ChangeAANode.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref ChangeAANode value)
			{
				ChangeAANode.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("抗锯齿类型")]
		[Game.Base.UniScript.CanvasCore.Design.Name("抗锯齿类型", 0)]
		[MemoryPackOrder(1)]
		public ChangeAAType ChangeAAType;

		public bool hasEnter;

		static ChangeAANode()
		{
			ChangeAANode.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_892_default;
			__obf_state_892_default:
				if (!MemoryPackFormatterProvider.IsRegistered<ChangeAANode>())
				{
					goto __obf_state_892_6;
				}
				goto IL_0068;
			__obf_state_892_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<ChangeAANode[]>)(new ArrayFormatter<ChangeAANode>()));
				goto IL_00dd;
			__obf_state_892_3:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_892_5;
				}
				goto IL_008c;
			__obf_state_892_4:
				if (!MemoryPackFormatterProvider.IsRegistered<ChangeAANode[]>())
				{
					goto __obf_state_892_1;
				}
				goto IL_00dd;
			__obf_state_892_7:
				if (!MemoryPackFormatterProvider.IsRegistered<ChangeAAType>())
				{
					goto __obf_state_892_0;
				}
				return;
			__obf_state_892_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				goto IL_008c;
			__obf_state_892_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<ChangeAAType>)(new UnmanagedFormatter<ChangeAAType>()));
				return;
			__obf_state_892_6:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<ChangeAANode>)(new ChangeAANodeFormatter()));
					goto IL_0068;
				}
			IL_00dd:
				goto __obf_state_892_3;
			IL_0068:
				goto __obf_state_892_4;
			IL_008c:
				goto __obf_state_892_7;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref ChangeAANode? value) where TBufferWriter : class, IBufferWriter<byte>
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
			writer.WriteUnmanaged(in value.ChangeAAType, in value.nodeIndex);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref ChangeAANode? value)
		{
			int num = 43;
			byte b = default;
			byte b2 = default;
			int num3 = default;
			Dictionary<string, object> inputPortValues = default;
			int iD = default;
			string uID = default;
			string text = default;
			ChangeAAType changeAAType = default;
			string grouptag = default;
			string text2 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 38:
					num = ((b > b2) ? 14 : 5);
					break;
				case 27:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 36;
						break;
					}
					goto IL_0918;
				case 55:
					if (7 <= b)
					{
						num = 4;
						break;
					}
					goto IL_0288;
				case 32:
					value.nodeIndex = num3;
					return;
				case 3:
					if (6 <= b)
					{
						num = 61;
						break;
					}
					goto IL_04cb;
				case 2:
					if (value == null)
					{
						goto IL_048a;
					}
					goto IL_06c6;
				case 52:
					value._name = text;
					goto IL_05f5;
				case 31:
					value._inputPortValues = inputPortValues;
					goto IL_0a3f;
				case 49:
					if (8 <= b)
					{
						num = 32;
						break;
					}
					return;
				case 19:
					if (6 <= b)
					{
						num = 31;
						break;
					}
					goto IL_0a3f;
				case 53:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 9;
						break;
					}
					goto IL_0918;
				case 35:
					value._UID = uID;
					goto IL_0707;
				case 54:
					if (7 <= b)
					{
						num = 58;
						break;
					}
					goto IL_0518;
				case 48:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 29;
						break;
					}
					goto IL_0918;
				case 23:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					changeAAType = value.ChangeAAType;
					num3 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<ChangeAAType>(out *(ChangeAAType*)((UIntPtr)(&changeAAType)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					goto IL_06c6;
				case 34:
					if (5 <= b)
					{
						num = 57;
						break;
					}
					goto IL_0a4b;
				case 12:
					if (2 <= b)
					{
						num = 0;
						break;
					}
					goto IL_025f;
				case 50:
					value = null;
					return;
				case 4:
					value.ChangeAAType = changeAAType;
					goto IL_0288;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num2 = (MemoryPackSerializer.release ? 8 : 8);
						num = 28;
					}
					else
					{
						num = 50;
					}
					break;
				case 1:
					if (8 <= b)
					{
						num = 20;
						break;
					}
					return;
				case 59:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 8;
						break;
					}
					goto IL_03da;
				case 46:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = ExprUtility.Multiply((-1691519837), (0));
					inputPortValues = null;
					changeAAType = (ChangeAAType)(0);
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_01ac;
				case 51:
					value._ID = iD;
					goto IL_0649;
				case 20:
					value.nodeIndex = num3;
					return;
				case 39:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<ChangeAAType>(out *(ChangeAAType*)((UIntPtr)(&changeAAType)));
					if (b != 7)
					{
						num = 11;
						break;
					}
					goto IL_0918;
				case 26:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 18;
						break;
					}
					goto IL_0918;
				case 14:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(ChangeAANode)), ((b2)), ((b)));
					return;
				case 24:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 48;
						break;
					}
					goto IL_0918;
				case 45:
					if (3 <= b)
					{
						num = 17;
						break;
					}
					goto IL_02a0;
				case 40:
					value._tag = text2;
					goto IL_07eb;
				case 41:
					if ((1) <= b)
					{
						num = 35;
						break;
					}
					goto IL_0707;
				case 25:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 15;
						break;
					}
					goto IL_0918;
				case 33:
					if (5 <= b)
					{
						num = 51;
						break;
					}
					goto IL_0649;
				case 5:
					num = ((value == null) ? 46 : 30);
					break;
				case 61:
					value._inputPortValues = inputPortValues;
					goto IL_04cb;
				case 7:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 27;
						break;
					}
					goto IL_0918;
				case 44:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 40;
						break;
					}
					goto IL_07eb;
				case 15:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 26;
						break;
					}
					goto IL_0918;
				case 13:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<ChangeAAType, int>(out *(ChangeAAType*)((UIntPtr)(&changeAAType)), out *(int*)((UIntPtr)(&num3)));
					goto IL_048a;
				case 18:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<ChangeAAType>(out *(ChangeAAType*)((UIntPtr)(&changeAAType)));
					if (b != 7)
					{
						num = 6;
						break;
					}
					goto IL_0918;
				case 0:
					value._name = text;
					goto IL_025f;
				case 11:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					_ = 8;
					goto IL_0918;
				case 29:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 39;
						break;
					}
					goto IL_0918;
				case 28:
					b2 = (byte)num2;
					num = ((b != b2) ? 38 : 16);
					break;
				case 47:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 24;
						break;
					}
					goto IL_0918;
				case 30:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					changeAAType = value.ChangeAAType;
					num3 = value.nodeIndex;
					goto IL_01ac;
				case 8:
					value._tag = text2;
					goto IL_03da;
				case 36:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 25;
						break;
					}
					goto IL_0918;
				case 6:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					if (b != 8)
					{
					}
					goto IL_0918;
				case 10:
					value = new ChangeAANode();
					num = ((!MemoryPackSerializer.release) ? 42 : 41);
					break;
				case 21:
					value._grouptag = grouptag;
					goto IL_013e;
				case 16:
					num = ((value != null) ? 23 : 13);
					break;
				case 57:
					value._ID = iD;
					goto IL_0a4b;
				case 9:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 47;
						break;
					}
					goto IL_0918;
				case 56:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.ChangeAAType = changeAAType;
					value.nodeIndex = num3;
					return;
				case 17:
					value._grouptag = grouptag;
					goto IL_02a0;
				case 37:
					if (2 <= b)
					{
						num = 52;
						break;
					}
					goto IL_05f5;
				case 22:
					if (3 <= b)
					{
						num = 21;
						break;
					}
					goto IL_013e;
				case 58:
					value.ChangeAAType = changeAAType;
					goto IL_0518;
				case 42:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 60;
						break;
					}
					goto IL_0547;
				case 60:
					{
						value._UID = uID;
						goto IL_0547;
					}
					IL_0547:
					num = 37;
					break;
					IL_05f5:
					num = 22;
					break;
					IL_048a:
					num = 10;
					break;
					IL_06c6:
					num = 56;
					break;
					IL_013e:
					num = 59;
					break;
					IL_025f:
					num = 45;
					break;
					IL_04cb:
					num = 55;
					break;
					IL_0a4b:
					num = 19;
					break;
					IL_0518:
					num = 49;
					break;
					IL_0707:
					num = 12;
					break;
					IL_07eb:
					num = 33;
					break;
					IL_02a0:
					num = 44;
					break;
					IL_0918:
					num = 2;
					break;
					IL_0288:
					num = 1;
					break;
					IL_0649:
					num = 3;
					break;
					IL_01ac:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 53 : 7);
						break;
					}
					goto IL_0918;
					IL_0a3f:
					num = 54;
					break;
					IL_03da:
					num = 34;
					break;
				}
			}
		}
	}
}
