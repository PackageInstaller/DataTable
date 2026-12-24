namespace VGame.ModelView.NewbieGuide
{
	[Game.Base.UniScript.CanvasCore.Design.Name("教练考核-特权是否已激活", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("NewbieGuide/Flow")]
	[MemoryPackable(GenerateType.Object)]
	[ViewScript]
	[Color("009038", "eed9a7")]
	public class GuideCoachPrivilegeActivatedNode : GuideFlowNodeBase, IMemoryPackable<GuideCoachPrivilegeActivatedNode>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class GuideCoachPrivilegeActivatedNodeFormatter : MemoryPackFormatter<GuideCoachPrivilegeActivatedNode>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GuideCoachPrivilegeActivatedNode value)
			{
				GuideCoachPrivilegeActivatedNode.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref GuideCoachPrivilegeActivatedNode value)
			{
				GuideCoachPrivilegeActivatedNode.Deserialize(ref reader, ref value);
			}
		}

		[Game.Base.UniScript.CanvasCore.Design.Name("特权ID(0=自动取第一个特权)", 0)]
		[fsSerializeAs("PrivilegeId")]
		[MemoryPackOrder(1)]
		public int PrivilegeId;

		[fsIgnore]
		public FlowOutput TrueOutput;

		[fsIgnore]
		public FlowOutput FalseOutput;

		static GuideCoachPrivilegeActivatedNode()
		{
			GuideCoachPrivilegeActivatedNode.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_1212_default;
			__obf_state_1212_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GuideCoachPrivilegeActivatedNode[]>)(new ArrayFormatter<GuideCoachPrivilegeActivatedNode>()));
				goto IL_0026;
			__obf_state_1212_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_1212_2:
				if (!MemoryPackFormatterProvider.IsRegistered<GuideCoachPrivilegeActivatedNode[]>())
				{
					goto __obf_state_1212_5;
				}
				goto IL_0026;
			__obf_state_1212_default:
				if (!MemoryPackFormatterProvider.IsRegistered<GuideCoachPrivilegeActivatedNode>())
				{
					goto __obf_state_1212_0;
				}
				goto IL_0060;
			__obf_state_1212_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GuideCoachPrivilegeActivatedNode>)(new GuideCoachPrivilegeActivatedNodeFormatter()));
				goto IL_0060;
			__obf_state_1212_1:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
					{
						goto __obf_state_1212_4;
					}
					return;
				}
			IL_0060:
				goto __obf_state_1212_2;
			IL_0026:
				goto __obf_state_1212_1;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GuideCoachPrivilegeActivatedNode? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte memberCount = (byte)(MemoryPackSerializer.release ? (10) : (10));
			writer.WriteObjectHeader(memberCount);
			writer.WriteString(value._UID);
			writer.WriteString(value._name);
			writer.WriteString(value._grouptag);
			writer.WriteString(value._tag);
			writer.WriteUnmanaged(in value._ID);
			writer.WriteValue(in value._inputPortValues);
			writer.WriteUnmanaged(in value.PrivilegeId, in value.CheckpointStepId, in value.IsCheckpoint, in value.nodeIndex);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref GuideCoachPrivilegeActivatedNode? value)
		{
			int num = 69;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
			int privilegeId = default;
			int checkpointStepId = default;
			bool isCheckpoint = default;
			int num2 = default;
			byte b = default;
			byte b2 = default;
			string uID = default;
			string text2 = default;
			string grouptag = default;
			string text = default;
			int num3 = default;
			while (true)
			{
				int num4;
				switch (num)
				{
				case 48:
					uID = null;
					text2 = null;
					grouptag = null;
					text = null;
					iD = 0;
					inputPortValues = null;
					privilegeId = 0;
					checkpointStepId = 0;
					isCheckpoint = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					num2 = 0;
					goto IL_0c6d;
				case 42:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, int, bool, int>(out *(int*)((UIntPtr)(&privilegeId)), out *(int*)((UIntPtr)(&checkpointStepId)), out *(bool*)((UIntPtr)(&isCheckpoint)), out *(int*)((UIntPtr)(&num2)));
					goto IL_09bf;
				case 7:
					if (9 <= b)
					{
						num = 9;
						break;
					}
					goto IL_0959;
				case 70:
					value.CheckpointStepId = checkpointStepId;
					goto IL_0c41;
				case 1:
					value = null;
					return;
				case 59:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isCheckpoint)));
					if (b != 9)
					{
						num = 3;
						break;
					}
					goto IL_0997;
				case 63:
					value._grouptag = grouptag;
					goto IL_043c;
				case 5:
					if (4 <= b)
					{
						num = 12;
						break;
					}
					goto IL_04d1;
				case 13:
					value._tag = text;
					goto IL_05c0;
				case 9:
					value.IsCheckpoint = isCheckpoint;
					goto IL_0959;
				case 43:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != ExprUtility.Add((-201418147), (201418157)))
					{
					}
					goto IL_0997;
				case 39:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					privilegeId = value.PrivilegeId;
					checkpointStepId = value.CheckpointStepId;
					isCheckpoint = value.IsCheckpoint;
					num2 = value.nodeIndex;
					goto IL_0c6d;
				case 18:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 46;
						break;
					}
					goto IL_0997;
				case 50:
					if (3 <= b)
					{
						num = 34;
						break;
					}
					goto IL_03ff;
				case 2:
					if (7 <= b)
					{
						num = 66;
						break;
					}
					goto IL_07b4;
				case 34:
					value._grouptag = grouptag;
					goto IL_03ff;
				case 64:
					value._UID = uID;
					goto IL_09a3;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = ((!MemoryPackSerializer.release) ? 65 : 51);
					}
					else
					{
						num = 1;
					}
					break;
				case 65:
					num4 = 10;
					goto IL_0cb6;
				case 49:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 29;
						break;
					}
					goto IL_0997;
				case 26:
					if (7 <= b)
					{
						num = 44;
						break;
					}
					goto IL_03dd;
				case 21:
					num = ((value != null) ? 39 : 48);
					break;
				case 32:
					if (10 <= b)
					{
						num = 10;
						break;
					}
					return;
				case 20:
					if (2 <= b)
					{
						num = 15;
						break;
					}
					goto IL_0965;
				case 30:
					if (6 <= b)
					{
						num = 14;
						break;
					}
					goto IL_046b;
				case 28:
					value.IsCheckpoint = isCheckpoint;
					goto IL_03e9;
				case 53:
					if (8 <= b)
					{
						num = 70;
						break;
					}
					goto IL_0c41;
				case 25:
					if (5 <= b)
					{
						num = 31;
						break;
					}
					goto IL_0567;
				case 0:
					num = ((value == null) ? 42 : 55);
					break;
				case 47:
					if (8 <= b)
					{
						num = 41;
						break;
					}
					goto IL_0971;
				case 33:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 52;
						break;
					}
					goto IL_0997;
				case 73:
					if ((1) <= b)
					{
						num = 11;
						break;
					}
					goto IL_0739;
				case 44:
					value.PrivilegeId = privilegeId;
					goto IL_03dd;
				case 27:
					value.nodeIndex = num2;
					return;
				case 66:
					value.PrivilegeId = privilegeId;
					goto IL_07b4;
				case 24:
					value._name = text2;
					goto IL_0ba8;
				case 10:
					value.nodeIndex = num2;
					return;
				case 71:
					if (10 <= b)
					{
						num = 27;
						break;
					}
					return;
				case 4:
					num = ((b <= b2) ? 21 : 62);
					break;
				case 45:
					value = new GuideCoachPrivilegeActivatedNode();
					num = (MemoryPackSerializer.release ? 23 : 73);
					break;
				case 36:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 33;
						break;
					}
					goto IL_0997;
				case 17:
					value._inputPortValues = inputPortValues;
					goto IL_09d9;
				case 46:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&privilegeId)));
					if (b != 7)
					{
						num = 16;
						break;
					}
					goto IL_0997;
				case 23:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 64;
						break;
					}
					goto IL_09a3;
				case 41:
					value.CheckpointStepId = checkpointStepId;
					goto IL_0971;
				case 22:
					if (6 <= b)
					{
						num = 17;
						break;
					}
					goto IL_09d9;
				case 31:
					value._ID = iD;
					goto IL_0567;
				case 52:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 19;
						break;
					}
					goto IL_0997;
				case 54:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 56;
						break;
					}
					goto IL_0997;
				case 75:
					if (value != null)
					{
						goto IL_02bb;
					}
					goto IL_09bf;
				case 62:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(GuideCoachPrivilegeActivatedNode)), ((b2)), ((b)));
					return;
				case 55:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					privilegeId = value.PrivilegeId;
					checkpointStepId = value.CheckpointStepId;
					isCheckpoint = value.IsCheckpoint;
					num2 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&privilegeId)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&checkpointStepId)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isCheckpoint)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					goto IL_02bb;
				case 8:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 36;
						break;
					}
					goto IL_0997;
				case 40:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&privilegeId)));
					if (b != 7)
					{
						num = 35;
						break;
					}
					goto IL_0997;
				case 57:
					if (3 <= b)
					{
						num = 63;
						break;
					}
					goto IL_043c;
				case 58:
					value._ID = iD;
					goto IL_0b0a;
				case 14:
					value._inputPortValues = inputPortValues;
					goto IL_046b;
				case 51:
					num4 = 10;
					goto IL_0cb6;
				case 6:
					value._UID = uID;
					value._name = text2;
					value._grouptag = grouptag;
					value._tag = text;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.PrivilegeId = privilegeId;
					value.CheckpointStepId = checkpointStepId;
					value.IsCheckpoint = isCheckpoint;
					value.nodeIndex = num2;
					return;
				case 72:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 40;
						break;
					}
					goto IL_0997;
				case 35:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&checkpointStepId)));
					if (b != 8)
					{
						num = 59;
						break;
					}
					goto IL_0997;
				case 60:
					if (4 <= b)
					{
						num = 13;
						break;
					}
					goto IL_05c0;
				case 37:
					b2 = (byte)num3;
					num = ((b == b2) ? 0 : 4);
					break;
				case 15:
					value._name = text2;
					goto IL_0965;
				case 38:
					if (2 <= b)
					{
						num = 24;
						break;
					}
					goto IL_0ba8;
				case 61:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isCheckpoint)));
					if (b != 9)
					{
						num = 43;
						break;
					}
					goto IL_0997;
				case 19:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 72;
						break;
					}
					goto IL_0997;
				case 11:
					value._UID = uID;
					goto IL_0739;
				case 29:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 54;
						break;
					}
					goto IL_0997;
				case 56:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 74;
						break;
					}
					goto IL_0997;
				case 12:
					value._tag = text;
					goto IL_04d1;
				case 74:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 18;
						break;
					}
					goto IL_0997;
				case 67:
					if (9 <= b)
					{
						num = 28;
						break;
					}
					goto IL_03e9;
				case 68:
					if (5 <= b)
					{
						num = 58;
						break;
					}
					goto IL_0b0a;
				case 3:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					_ = 10;
					goto IL_0997;
				case 16:
					{
						((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&checkpointStepId)));
						if (b != 8)
						{
							num = 61;
							break;
						}
						goto IL_0997;
					}
					IL_0965:
					num = 57;
					break;
					IL_043c:
					num = 5;
					break;
					IL_0c6d:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 49 : 8);
						break;
					}
					goto IL_0997;
					IL_03dd:
					num = 53;
					break;
					IL_0cb6:
					num3 = num4;
					num = 37;
					break;
					IL_0b0a:
					num = 22;
					break;
					IL_0c41:
					num = 67;
					break;
					IL_02bb:
					num = 6;
					break;
					IL_0997:
					num = 75;
					break;
					IL_09a3:
					num = 20;
					break;
					IL_09d9:
					num = 26;
					break;
					IL_0959:
					num = 71;
					break;
					IL_07b4:
					num = 47;
					break;
					IL_03ff:
					num = 60;
					break;
					IL_0ba8:
					num = 50;
					break;
					IL_09bf:
					num = 45;
					break;
					IL_0739:
					num = 38;
					break;
					IL_0971:
					num = 7;
					break;
					IL_05c0:
					num = 68;
					break;
					IL_0567:
					num = 30;
					break;
					IL_03e9:
					num = 32;
					break;
					IL_046b:
					num = 2;
					break;
					IL_04d1:
					num = 25;
					break;
				}
			}
		}
	}
}
