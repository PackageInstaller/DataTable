namespace VGame.ModelView
{
	[Game.Base.UniScript.CanvasCore.Design.Name("手机剧情分支节点", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("Functions/VGame")]
	[Color("FFC1C1", "eed9a7")]
	[MemoryPackable(GenerateType.Object)]
	[ViewScript]
	public class PhoneStoryBranchNode : TriggerNode, IStoryBranch, IMemoryPackable<PhoneStoryBranchNode>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class PhoneStoryBranchNodeFormatter : MemoryPackFormatter<PhoneStoryBranchNode>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref PhoneStoryBranchNode value)
			{
				PhoneStoryBranchNode.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref PhoneStoryBranchNode value)
			{
				PhoneStoryBranchNode.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("branchID")]
		[Game.Base.UniScript.CanvasCore.Design.Name("分支ID", 0)]
		[MemoryPackOrder(2)]
		[HideInInspector]
		public int branchID;

		[fsSerializeAs("branchName")]
		[Game.Base.UniScript.CanvasCore.Design.Name("分支名称", 0)]
		[MemoryPackOrder(3)]
		public string branchName;

		public bool hasEnter;

		public int BranchID
		{
			get
			{
				return branchID;
			}
			set
			{
				branchID = value;
			}
		}

		public string BranchName
		{
			get
			{
				return branchName;
			}
			set
			{
				branchName = value;
			}
		}

		static PhoneStoryBranchNode()
		{
			PhoneStoryBranchNode.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_990_default;
			__obf_state_990_default:
				if (!MemoryPackFormatterProvider.IsRegistered<PhoneStoryBranchNode>())
				{
					goto __obf_state_990_3;
				}
				goto IL_004d;
			__obf_state_990_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<PhoneStoryBranchNode[]>)(new ArrayFormatter<PhoneStoryBranchNode>()));
				goto IL_0095;
			__obf_state_990_4:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_990_0;
				}
				return;
			__obf_state_990_5:
				if (!MemoryPackFormatterProvider.IsRegistered<PhoneStoryBranchNode[]>())
				{
					goto __obf_state_990_1;
				}
				goto IL_0095;
			__obf_state_990_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_990_3:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<PhoneStoryBranchNode>)(new PhoneStoryBranchNodeFormatter()));
					goto IL_004d;
				}
			IL_004d:
				goto __obf_state_990_5;
			IL_0095:
				goto __obf_state_990_4;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref PhoneStoryBranchNode? value) where TBufferWriter : class, IBufferWriter<byte>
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
			writer.WriteUnmanaged(in value.branchID);
			writer.WriteString(value.branchName);
			writer.WriteUnmanaged(in value.nodeIndex);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref PhoneStoryBranchNode? value)
		{
			int num = 60;
			byte b2 = default;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
			int num2 = default;
			int num3 = default;
			byte b = default;
			int num4 = default;
			string uID = default;
			string text2 = default;
			string grouptag = default;
			string text = default;
			string text3 = default;
			while (true)
			{
				switch (num)
				{
				case 7:
					value._UID = uID;
					goto IL_0947;
				case 2:
					value._grouptag = grouptag;
					goto IL_027c;
				case 23:
					if (9 <= b2)
					{
						num = 34;
						break;
					}
					return;
				case 27:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.branchID;
					text3 = value.branchName;
					num3 = value.nodeIndex;
					goto IL_06ab;
				case 12:
					value.branchName = text3;
					goto IL_0b8c;
				case 30:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					text3 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					goto IL_06c2;
				case 42:
					value._UID = uID;
					goto IL_0425;
				case 48:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != 3)
					{
						num = 66;
						break;
					}
					goto IL_02ea;
				case 4:
					value._inputPortValues = inputPortValues;
					goto IL_0b36;
				case 53:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b2)
					{
						num = 7;
						break;
					}
					goto IL_0947;
				case 22:
					value._tag = text;
					goto IL_0afb;
				case 56:
					uID = null;
					text2 = null;
					grouptag = null;
					text = null;
					iD = ExprUtility.Multiply((-1691519837), (0));
					inputPortValues = null;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					text3 = null;
					num3 = 0;
					goto IL_06ab;
				case 17:
					value = null;
					return;
				case 52:
					if (4 <= b2)
					{
						num = 62;
						break;
					}
					goto IL_06b6;
				case 39:
					value._UID = uID;
					value._name = text2;
					value._grouptag = grouptag;
					value._tag = text;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.branchID = num2;
					value.branchName = text3;
					value.nodeIndex = num3;
					return;
				case 0:
					value._ID = iD;
					goto IL_013b;
				case 44:
					if (2 <= b2)
					{
						num = 6;
						break;
					}
					goto IL_0310;
				case 35:
					if (9 <= b2)
					{
						num = 58;
						break;
					}
					return;
				case 1:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != 2)
					{
						num = 24;
						break;
					}
					goto IL_02ea;
				case 34:
					value.nodeIndex = num3;
					return;
				case 24:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != 3)
					{
						num = 40;
						break;
					}
					goto IL_02ea;
				case 6:
					value._name = text2;
					goto IL_0310;
				case 43:
					value._name = text2;
					goto IL_0b4e;
				case 40:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != 4)
					{
						num = 33;
						break;
					}
					goto IL_02ea;
				case 57:
					if (6 <= b2)
					{
						num = 4;
						break;
					}
					goto IL_0b36;
				case 31:
					if (7 <= b2)
					{
						num = 51;
						break;
					}
					goto IL_018c;
				case 64:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != (1))
					{
						num = 1;
						break;
					}
					goto IL_02ea;
				case 61:
					text3 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != 8)
					{
						num = 41;
						break;
					}
					goto IL_02ea;
				case 5:
					b = (byte)num4;
					num = ((b2 == b) ? 67 : 36);
					break;
				case 58:
					value.nodeIndex = num3;
					return;
				case 49:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != 2)
					{
						num = 48;
						break;
					}
					goto IL_02ea;
				case 16:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b2 != 7)
					{
						num = 11;
						break;
					}
					goto IL_02ea;
				case 19:
					num = ((value == null) ? 56 : 27);
					break;
				case 50:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b2 != 7)
					{
						num = 61;
						break;
					}
					goto IL_02ea;
				case 3:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b2 != 5)
					{
						num = 32;
						break;
					}
					goto IL_02ea;
				case 45:
					value = new PhoneStoryBranchNode();
					num = ((!MemoryPackSerializer.release) ? 53 : 8);
					break;
				case 26:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					if (b2 != 9)
					{
					}
					goto IL_02ea;
				case 28:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b2 != 6)
					{
						num = 50;
						break;
					}
					goto IL_02ea;
				case 63:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b2)
					{
						num = 22;
						break;
					}
					goto IL_0afb;
				case 25:
					value._grouptag = grouptag;
					goto IL_02a0;
				case 14:
					value.branchID = num2;
					goto IL_04c8;
				case 33:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b2 != 5)
					{
						num = 28;
						break;
					}
					goto IL_02ea;
				case 54:
					if (2 <= b2)
					{
						num = 43;
						break;
					}
					goto IL_0b4e;
				case 66:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 3;
						break;
					}
					goto IL_02ea;
				case 46:
					if (6 <= b2)
					{
						num = 47;
						break;
					}
					goto IL_0b42;
				case 62:
					value._tag = text;
					goto IL_06b6;
				case 59:
					if (3 <= b2)
					{
						num = 25;
						break;
					}
					goto IL_02a0;
				case 9:
					if (3 <= b2)
					{
						num = 2;
						break;
					}
					goto IL_027c;
				case 41:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					_ = 9;
					goto IL_02ea;
				case 32:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b2 != 6)
					{
						num = 16;
						break;
					}
					goto IL_02ea;
				case 11:
					text3 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != 8)
					{
						num = 26;
						break;
					}
					goto IL_02ea;
				case 18:
					value._ID = iD;
					goto IL_05c1;
				case 37:
					if (8 <= b2)
					{
						num = 38;
						break;
					}
					goto IL_02de;
				case 55:
					if (7 <= b2)
					{
						num = 14;
						break;
					}
					goto IL_04c8;
				case 29:
					if (5 <= b2)
					{
						num = 18;
						break;
					}
					goto IL_05c1;
				case 65:
					if (5 <= b2)
					{
						num = 0;
						break;
					}
					goto IL_013b;
				case 10:
					if (value != null)
					{
						goto IL_0288;
					}
					goto IL_06c2;
				case 38:
					value.branchName = text3;
					goto IL_02de;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b2))))
					{
						num4 = ((!MemoryPackSerializer.release) ? 9 : 9);
						num = 5;
					}
					else
					{
						num = 17;
					}
					break;
				case 13:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.branchID;
					text3 = value.branchName;
					num3 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					text3 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					goto IL_0288;
				case 67:
					num = ((value != null) ? 13 : 30);
					break;
				case 15:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 49;
						break;
					}
					goto IL_02ea;
				case 20:
					if (8 <= b2)
					{
						num = 12;
						break;
					}
					goto IL_0b8c;
				case 47:
					value._inputPortValues = inputPortValues;
					goto IL_0b42;
				case 36:
					num = ((b2 > b) ? 21 : 19);
					break;
				case 8:
					if ((1) <= b2)
					{
						num = 42;
						break;
					}
					goto IL_0425;
				case 21:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(PhoneStoryBranchNode)), ((b)), ((b2)));
					return;
				case 51:
					{
						value.branchID = num2;
						goto IL_018c;
					}
					IL_018c:
					num = 37;
					break;
					IL_0b8c:
					num = 23;
					break;
					IL_0b4e:
					num = 59;
					break;
					IL_06ab:
					if (b2 != 0)
					{
						num = (MemoryPackSerializer.release ? 64 : 15);
						break;
					}
					goto IL_02ea;
					IL_0288:
					num = 39;
					break;
					IL_027c:
					num = 63;
					break;
					IL_02de:
					num = 35;
					break;
					IL_05c1:
					num = 46;
					break;
					IL_0310:
					num = 9;
					break;
					IL_013b:
					num = 57;
					break;
					IL_0b42:
					num = 55;
					break;
					IL_02ea:
					num = 10;
					break;
					IL_06b6:
					num = 65;
					break;
					IL_04c8:
					num = 20;
					break;
					IL_02a0:
					num = 52;
					break;
					IL_0afb:
					num = 29;
					break;
					IL_0b36:
					num = 31;
					break;
					IL_0947:
					num = 54;
					break;
					IL_0425:
					num = 44;
					break;
					IL_06c2:
					num = 45;
					break;
				}
			}
		}
	}
}
