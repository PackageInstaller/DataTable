namespace VGame.ModelView
{
	[Game.Base.UniScript.CanvasCore.Design.Name("触发剧本结局", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/ServersCmd")]
	[Color("3a8c21", "eed9a7")]
	[MemoryPackable(GenerateType.Object)]
	[ViewScript]
	public class TriggerScriptEndingNode : StoryCmdNodeBase, IStoryServersCmdNode, IMemoryPackable<TriggerScriptEndingNode>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class TriggerScriptEndingNodeFormatter : MemoryPackFormatter<TriggerScriptEndingNode>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TriggerScriptEndingNode value)
			{
				TriggerScriptEndingNode.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref TriggerScriptEndingNode value)
			{
				TriggerScriptEndingNode.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("scriptID")]
		[fsHideInInspector]
		[Game.Base.UniScript.CanvasCore.Design.Name("剧本ID", 0)]
		[MemoryPackOrder(1)]
		public int scriptID;

		[fsSerializeAs("scriptResultID")]
		[fsHideInInspector]
		[Game.Base.UniScript.CanvasCore.Design.Name("剧本结局ID", 0)]
		[MemoryPackOrder(2)]
		public int scriptResultID;

		private const int CmdID = 12;

		public override StoryServersCmdData GetCmdData()
		{
			return new StoryServersCmdData(CmdNodeID, ExclusionGroup, 12)
			{
				args = { (object)scriptResultID }
			};
		}

		static TriggerScriptEndingNode()
		{
			TriggerScriptEndingNode.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_1028_default;
			__obf_state_1028_default:
				if (!MemoryPackFormatterProvider.IsRegistered<TriggerScriptEndingNode>())
				{
					goto __obf_state_1028_2;
				}
				goto IL_007f;
			__obf_state_1028_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<TriggerScriptEndingNode[]>)(new ArrayFormatter<TriggerScriptEndingNode>()));
				goto IL_00a3;
			__obf_state_1028_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_1028_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<TriggerScriptEndingNode>)(new TriggerScriptEndingNodeFormatter()));
				goto IL_007f;
			__obf_state_1028_0:
				if (!MemoryPackFormatterProvider.IsRegistered<TriggerScriptEndingNode[]>())
				{
					goto __obf_state_1028_5;
				}
				goto IL_00a3;
			__obf_state_1028_1:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
					{
						goto __obf_state_1028_4;
					}
					return;
				}
			IL_007f:
				goto __obf_state_1028_0;
			IL_00a3:
				goto __obf_state_1028_1;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TriggerScriptEndingNode? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte memberCount = (byte)(MemoryPackSerializer.release ? ExprUtility.Multiply((-1698596379), (-1555418321)) : (11));
			writer.WriteObjectHeader(memberCount);
			writer.WriteString(value._UID);
			writer.WriteString(value._name);
			writer.WriteString(value._grouptag);
			writer.WriteString(value._tag);
			writer.WriteUnmanaged(in value._ID);
			writer.WriteValue(in value._inputPortValues);
			writer.WriteUnmanaged(in value.CmdNodeID, in value.ExclusionGroup, in value.scriptID, in value.scriptResultID, in value.nodeIndex);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref TriggerScriptEndingNode? value)
		{
			int num = 76;
			int exclusionGroup = default;
			Dictionary<string, object> inputPortValues = default;
			byte b = default;
			int num2 = default;
			int num3 = default;
			int num4 = default;
			int iD = default;
			int cmdNodeID = default;
			byte b2 = default;
			int num6 = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			while (true)
			{
				int num5;
				switch (num)
				{
				case 53:
					value.ExclusionGroup = exclusionGroup;
					goto IL_0898;
				case 46:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 0;
						break;
					}
					goto IL_07bb;
				case 50:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != 10)
					{
						num = 77;
						break;
					}
					goto IL_07bb;
				case 29:
					if (ExprUtility.Add((-201418147), (201418157)) <= b)
					{
						num = 4;
						break;
					}
					goto IL_0c28;
				case 42:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					if (b != 9)
					{
						num = 74;
						break;
					}
					goto IL_07bb;
				case 62:
					value._UID = uID;
					goto IL_0826;
				case 40:
					value.nodeIndex = num4;
					return;
				case 48:
					if (value != null)
					{
						goto IL_04da;
					}
					goto IL_060f;
				case 13:
					if (8 <= b)
					{
						num = 25;
						break;
					}
					goto IL_0656;
				case 17:
					if (2 <= b)
					{
						num = 63;
						break;
					}
					goto IL_0449;
				case 34:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					if (b != 9)
					{
						num = 50;
						break;
					}
					goto IL_07bb;
				case 10:
					value = null;
					return;
				case 5:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, int, int, int, int>(out *(int*)((UIntPtr)(&cmdNodeID)), out *(int*)((UIntPtr)(&exclusionGroup)), out *(int*)((UIntPtr)(&num3)), out *(int*)((UIntPtr)(&num2)), out *(int*)((UIntPtr)(&num4)));
					goto IL_060f;
				case 64:
					if (7 <= b)
					{
						num = 12;
						break;
					}
					goto IL_0d6a;
				case 57:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 54;
						break;
					}
					goto IL_07bb;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = ((!MemoryPackSerializer.release) ? 3 : 26);
					}
					else
					{
						num = 10;
					}
					break;
				case 70:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&exclusionGroup)));
					if (b != 8)
					{
						num = 42;
						break;
					}
					goto IL_07bb;
				case 27:
					if (9 <= b)
					{
						num = 65;
						break;
					}
					goto IL_0dd9;
				case 71:
					if (ExprUtility.Multiply((-1698596379), (-1555418321)) <= b)
					{
						num = 40;
						break;
					}
					return;
				case 59:
					num = ((value != null) ? 79 : 5);
					break;
				case 37:
					value._grouptag = grouptag;
					goto IL_07c7;
				case 7:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(TriggerScriptEndingNode)), ((b2)), ((b)));
					return;
				case 23:
					if (3 <= b)
					{
						num = 37;
						break;
					}
					goto IL_07c7;
				case 78:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&exclusionGroup)));
					if (b != 8)
					{
						num = 34;
						break;
					}
					goto IL_07bb;
				case 25:
					value.ExclusionGroup = exclusionGroup;
					goto IL_0656;
				case 6:
					if ((1) <= b)
					{
						num = 73;
						break;
					}
					goto IL_0243;
				case 33:
					if (11 <= b)
					{
						num = 81;
						break;
					}
					return;
				case 22:
					value._name = text;
					goto IL_049e;
				case 51:
					if (6 <= b)
					{
						num = 72;
						break;
					}
					goto IL_0169;
				case 65:
					value.scriptID = num3;
					goto IL_0dd9;
				case 39:
					b2 = (byte)num6;
					num = ((b != b2) ? 24 : 59);
					break;
				case 3:
					num5 = 11;
					goto IL_0e38;
				case 35:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&cmdNodeID)));
					if (b != 7)
					{
						num = 78;
						break;
					}
					goto IL_07bb;
				case 52:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 36;
						break;
					}
					goto IL_07bb;
				case 77:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num4)));
					if (b != 11)
					{
					}
					goto IL_07bb;
				case 56:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 46;
						break;
					}
					goto IL_07bb;
				case 55:
					if (3 <= b)
					{
						num = 67;
						break;
					}
					goto IL_061b;
				case 28:
					value.CmdNodeID = cmdNodeID;
					goto IL_0565;
				case 79:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					cmdNodeID = value.CmdNodeID;
					exclusionGroup = value.ExclusionGroup;
					num3 = value.scriptID;
					num2 = value.scriptResultID;
					num4 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&cmdNodeID)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&exclusionGroup)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num4)));
					goto IL_04da;
				case 38:
					value.scriptID = num3;
					goto IL_0419;
				case 26:
					num5 = 11;
					goto IL_0e38;
				case 24:
					num = ((b > b2) ? 7 : 21);
					break;
				case 8:
					if (9 <= b)
					{
						num = 38;
						break;
					}
					goto IL_0419;
				case 61:
					if (5 <= b)
					{
						num = 32;
						break;
					}
					goto IL_0bba;
				case 0:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&cmdNodeID)));
					if (b != 7)
					{
						num = 70;
						break;
					}
					goto IL_07bb;
				case 30:
					if ((1) <= b)
					{
						num = 62;
						break;
					}
					goto IL_0826;
				case 80:
					value._tag = text2;
					goto IL_0d76;
				case 32:
					value._ID = iD;
					goto IL_0bba;
				case 54:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 11;
						break;
					}
					goto IL_07bb;
				case 63:
					value._name = text;
					goto IL_0449;
				case 49:
					if (5 <= b)
					{
						num = 44;
						break;
					}
					goto IL_084e;
				case 44:
					value._ID = iD;
					goto IL_084e;
				case 45:
					if (6 <= b)
					{
						num = 15;
						break;
					}
					goto IL_047a;
				case 14:
					value = new TriggerScriptEndingNode();
					num = ((!MemoryPackSerializer.release) ? 6 : 30);
					break;
				case 69:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 56;
						break;
					}
					goto IL_07bb;
				case 2:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					inputPortValues = null;
					cmdNodeID = 0;
					exclusionGroup = ExprUtility.Multiply((-1691519837), (0));
					num3 = ExprUtility.Multiply((-1691519837), (0));
					num2 = ExprUtility.Multiply((-1691519837), (0));
					num4 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0192;
				case 36:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 9;
						break;
					}
					goto IL_07bb;
				case 15:
					value._inputPortValues = inputPortValues;
					goto IL_047a;
				case 72:
					value._inputPortValues = inputPortValues;
					goto IL_0169;
				case 81:
					value.nodeIndex = num4;
					return;
				case 41:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.CmdNodeID = cmdNodeID;
					value.ExclusionGroup = exclusionGroup;
					value.scriptID = num3;
					value.scriptResultID = num2;
					value.nodeIndex = num4;
					return;
				case 4:
					value.scriptResultID = num2;
					goto IL_0c28;
				case 31:
					if (7 <= b)
					{
						num = 28;
						break;
					}
					goto IL_0565;
				case 12:
					value.CmdNodeID = cmdNodeID;
					goto IL_0d6a;
				case 9:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 60;
						break;
					}
					goto IL_07bb;
				case 21:
					num = ((value != null) ? 20 : 2);
					break;
				case 74:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != ExprUtility.Add((-201418147), (201418157)))
					{
						num = 47;
						break;
					}
					goto IL_07bb;
				case 75:
					if (ExprUtility.Add((-201418147), (201418157)) <= b)
					{
						num = 43;
						break;
					}
					goto IL_0289;
				case 66:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 52;
						break;
					}
					goto IL_07bb;
				case 60:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 35;
						break;
					}
					goto IL_07bb;
				case 19:
					value._tag = text2;
					goto IL_0571;
				case 47:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num4)));
					_ = 11;
					goto IL_07bb;
				case 16:
					if (2 <= b)
					{
						num = 22;
						break;
					}
					goto IL_049e;
				case 73:
					value._UID = uID;
					goto IL_0243;
				case 68:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 80;
						break;
					}
					goto IL_0d76;
				case 20:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					cmdNodeID = value.CmdNodeID;
					exclusionGroup = value.ExclusionGroup;
					num3 = value.scriptID;
					num2 = value.scriptResultID;
					num4 = value.nodeIndex;
					goto IL_0192;
				case 43:
					value.scriptResultID = num2;
					goto IL_0289;
				case 67:
					value._grouptag = grouptag;
					goto IL_061b;
				case 1:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 66;
						break;
					}
					goto IL_07bb;
				case 58:
					if (8 <= b)
					{
						num = 53;
						break;
					}
					goto IL_0898;
				case 11:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 69;
						break;
					}
					goto IL_07bb;
				case 18:
					{
						if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
						{
							num = 19;
							break;
						}
						goto IL_0571;
					}
					IL_0243:
					num = 16;
					break;
					IL_0571:
					num = 61;
					break;
					IL_0656:
					num = 27;
					break;
					IL_0289:
					num = 71;
					break;
					IL_07c7:
					num = 68;
					break;
					IL_04da:
					num = 41;
					break;
					IL_0192:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 1 : 57);
						break;
					}
					goto IL_07bb;
					IL_060f:
					num = 14;
					break;
					IL_0dd9:
					num = 75;
					break;
					IL_047a:
					num = 31;
					break;
					IL_0826:
					num = 17;
					break;
					IL_084e:
					num = 51;
					break;
					IL_0d76:
					num = 49;
					break;
					IL_0898:
					num = 8;
					break;
					IL_0bba:
					num = 45;
					break;
					IL_07bb:
					num = 48;
					break;
					IL_0c28:
					num = 33;
					break;
					IL_0419:
					num = 29;
					break;
					IL_0565:
					num = 13;
					break;
					IL_0d6a:
					num = 58;
					break;
					IL_061b:
					num = 18;
					break;
					IL_0e38:
					num6 = num5;
					num = 39;
					break;
					IL_0169:
					num = 64;
					break;
					IL_049e:
					num = 55;
					break;
					IL_0449:
					num = 23;
					break;
				}
			}
		}
	}
}
