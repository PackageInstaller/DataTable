namespace VGame.ModelView
{
	[Game.Base.UniScript.CanvasCore.Design.Name("解锁爆点", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/ServersCmd")]
	[Color("3a8c21", "eed9a7")]
	[MemoryPackable(GenerateType.Object)]
	[ViewScript]
	public class UnlockExplosionPointsNode : StoryCmdNodeBase, IStoryServersCmdNode, IStoryWithTipsNode, IMemoryPackable<UnlockExplosionPointsNode>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class UnlockExplosionPointsNodeFormatter : MemoryPackFormatter<UnlockExplosionPointsNode>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref UnlockExplosionPointsNode value)
			{
				UnlockExplosionPointsNode.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref UnlockExplosionPointsNode value)
			{
				UnlockExplosionPointsNode.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("RoundID")]
		[Game.Base.UniScript.CanvasCore.Design.Name("回合数", 0)]
		[MemoryPackOrder(1)]
		public int RoundID;

		[fsSerializeAs("TipsOn")]
		[Game.Base.UniScript.CanvasCore.Design.Name("UI提示", 0)]
		[MemoryPackOrder(2)]
		public bool TipsOn;

		[fsSerializeAs("TextID")]
		[Game.Base.UniScript.CanvasCore.Design.Name("提示文本", 0)]
		[MemoryPackOrder(3)]
		[PreViewTextIDField]
		public int TextID;

		private const int CmdID = 5;

		public override StoryServersCmdData GetCmdData()
		{
			return new StoryServersCmdData(CmdNodeID, ExclusionGroup, 5)
			{
				args = { (object)RoundID }
			};
		}

		public void CollectTipsData(List<IStoryTipsData> tipsDatas)
		{
			tipsDatas.Add(new UnlockExplosionPointsTips
			{
				RoundID = RoundID
			});
		}

		static UnlockExplosionPointsNode()
		{
			UnlockExplosionPointsNode.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_1029_default;
			__obf_state_1029_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_1029_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<UnlockExplosionPointsNode>)(new UnlockExplosionPointsNodeFormatter()));
				goto IL_0071;
			__obf_state_1029_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<UnlockExplosionPointsNode[]>)(new ArrayFormatter<UnlockExplosionPointsNode>()));
				goto IL_003f;
			__obf_state_1029_default:
				if (!MemoryPackFormatterProvider.IsRegistered<UnlockExplosionPointsNode>())
				{
					goto __obf_state_1029_0;
				}
				goto IL_0071;
			__obf_state_1029_2:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_1029_1;
				}
				return;
			__obf_state_1029_4:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<UnlockExplosionPointsNode[]>())
					{
						goto __obf_state_1029_5;
					}
					goto IL_003f;
				}
			IL_0071:
				goto __obf_state_1029_4;
			IL_003f:
				goto __obf_state_1029_2;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref UnlockExplosionPointsNode? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte memberCount = (byte)(MemoryPackSerializer.release ? ExprUtility.Xor((-2121671537), (-2121671549)) : (12));
			writer.WriteObjectHeader(memberCount);
			writer.WriteString(value._UID);
			writer.WriteString(value._name);
			writer.WriteString(value._grouptag);
			writer.WriteString(value._tag);
			writer.WriteUnmanaged(in value._ID);
			writer.WriteValue(in value._inputPortValues);
			writer.WriteUnmanaged(in value.CmdNodeID, in value.ExclusionGroup, in value.RoundID, in value.TipsOn, in value.TextID, in value.nodeIndex);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref UnlockExplosionPointsNode? value)
		{
			int num = 72;
			int exclusionGroup = default;
			byte b2 = default;
			int num4 = default;
			byte b = default;
			bool tipsOn = default;
			int roundID = default;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
			int cmdNodeID = default;
			int textID = default;
			int num2 = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				case 36:
					value._grouptag = grouptag;
					goto IL_0b5c;
				case 2:
					value.ExclusionGroup = exclusionGroup;
					goto IL_0975;
				case 86:
					b2 = (byte)num4;
					num = ((b == b2) ? 57 : 16);
					break;
				case 54:
					if ((12) <= b)
					{
						num = 75;
						break;
					}
					return;
				case 80:
					value.TipsOn = tipsOn;
					goto IL_027c;
				case 55:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&roundID)));
					if (b != 9)
					{
						num = 4;
						break;
					}
					goto IL_0b2a;
				case 39:
					if (11 <= b)
					{
						num = 79;
						break;
					}
					goto IL_01eb;
				case 35:
					value._tag = text2;
					goto IL_0ba2;
				case 68:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					inputPortValues = null;
					cmdNodeID = ExprUtility.Multiply((-1691519837), (0));
					exclusionGroup = 0;
					roundID = 0;
					tipsOn = (byte)(0) != 0;
					textID = 0;
					num2 = 0;
					goto IL_01a9;
				case 85:
					if ((1) <= b)
					{
						num = 41;
						break;
					}
					goto IL_0d3a;
				case 62:
					if (5 <= b)
					{
						num = 73;
						break;
					}
					goto IL_06ad;
				case 28:
					if (7 <= b)
					{
						num = 12;
						break;
					}
					goto IL_03ec;
				case 40:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 82;
						break;
					}
					goto IL_0b2a;
				case 13:
					value._name = text;
					goto IL_01c7;
				case 58:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 0;
						break;
					}
					goto IL_0b2a;
				case 66:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 17;
						break;
					}
					goto IL_0b2a;
				case 12:
					value.CmdNodeID = cmdNodeID;
					goto IL_03ec;
				case 70:
					value.nodeIndex = num2;
					return;
				case 29:
					if (9 <= b)
					{
						num = 6;
						break;
					}
					goto IL_0270;
				case 0:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 66;
						break;
					}
					goto IL_0b2a;
				case 9:
					if (3 <= b)
					{
						num = 42;
						break;
					}
					goto IL_0519;
				case 84:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 65;
						break;
					}
					goto IL_0b2a;
				case 23:
					if (9 <= b)
					{
						num = 11;
						break;
					}
					goto IL_0b44;
				case 60:
					value._inputPortValues = inputPortValues;
					goto IL_0b96;
				case 18:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, int, int, bool, int, int>(out *(int*)((UIntPtr)(&cmdNodeID)), out *(int*)((UIntPtr)(&exclusionGroup)), out *(int*)((UIntPtr)(&roundID)), out *(bool*)((UIntPtr)(&tipsOn)), out *(int*)((UIntPtr)(&textID)), out *(int*)((UIntPtr)(&num2)));
					goto IL_0e64;
				case 59:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					cmdNodeID = value.CmdNodeID;
					exclusionGroup = value.ExclusionGroup;
					roundID = value.RoundID;
					tipsOn = value.TipsOn;
					textID = value.TextID;
					num2 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&cmdNodeID)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&exclusionGroup)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&roundID)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&tipsOn)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&textID)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					goto IL_0309;
				case 5:
					if ((1) <= b)
					{
						num = 10;
						break;
					}
					goto IL_084c;
				case 16:
					num = ((b <= b2) ? 15 : 78);
					break;
				case 41:
					value._UID = uID;
					goto IL_0d3a;
				case 49:
					if (10 <= b)
					{
						num = 80;
						break;
					}
					goto IL_027c;
				case 10:
					value._UID = uID;
					goto IL_084c;
				case 42:
					value._grouptag = grouptag;
					goto IL_0519;
				case 48:
					if (8 <= b)
					{
						num = 2;
						break;
					}
					goto IL_0975;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = (MemoryPackSerializer.release ? 8 : 69);
					}
					else
					{
						num = 3;
					}
					break;
				case 17:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 40;
						break;
					}
					goto IL_0b2a;
				case 3:
					value = null;
					return;
				case 8:
					num3 = 12;
					goto IL_0f00;
				case 34:
					if (6 <= b)
					{
						num = 22;
						break;
					}
					goto IL_08a7;
				case 71:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&roundID)));
					if (b != 9)
					{
						num = 63;
						break;
					}
					goto IL_0b2a;
				case 43:
					if (4 <= b)
					{
						num = 27;
						break;
					}
					goto IL_04f1;
				case 21:
					value = new UnlockExplosionPointsNode();
					num = (MemoryPackSerializer.release ? 85 : 5);
					break;
				case 32:
					if (6 <= b)
					{
						num = 60;
						break;
					}
					goto IL_0b96;
				case 50:
					if (value != null)
					{
						goto IL_0309;
					}
					goto IL_0e64;
				case 30:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 47;
						break;
					}
					goto IL_0b2a;
				case 11:
					value.RoundID = roundID;
					goto IL_0b44;
				case 79:
					value.TextID = textID;
					goto IL_01eb;
				case 74:
					value._name = text;
					goto IL_07c2;
				case 83:
					if (3 <= b)
					{
						num = 36;
						break;
					}
					goto IL_0b5c;
				case 6:
					value.RoundID = roundID;
					goto IL_0270;
				case 22:
					value._inputPortValues = inputPortValues;
					goto IL_08a7;
				case 81:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&exclusionGroup)));
					if (b != 8)
					{
						num = 71;
						break;
					}
					goto IL_0b2a;
				case 73:
					value._ID = iD;
					goto IL_06ad;
				case 46:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 84;
						break;
					}
					goto IL_0b2a;
				case 63:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&tipsOn)));
					if (b != ExprUtility.Add((-201418147), (201418157)))
					{
						num = 52;
						break;
					}
					goto IL_0b2a;
				case 69:
					num3 = 12;
					goto IL_0f00;
				case 57:
					num = ((value == null) ? 18 : 59);
					break;
				case 65:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 30;
						break;
					}
					goto IL_0b2a;
				case 24:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					cmdNodeID = value.CmdNodeID;
					exclusionGroup = value.ExclusionGroup;
					roundID = value.RoundID;
					tipsOn = value.TipsOn;
					textID = value.TextID;
					num2 = value.nodeIndex;
					goto IL_01a9;
				case 31:
					if (2 <= b)
					{
						num = 74;
						break;
					}
					goto IL_07c2;
				case 82:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 61;
						break;
					}
					goto IL_0b2a;
				case 27:
					value._tag = text2;
					goto IL_04f1;
				case 75:
					value.nodeIndex = num2;
					return;
				case 19:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					_ = 12;
					goto IL_0b2a;
				case 52:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&textID)));
					if (b != 11)
					{
						num = 19;
						break;
					}
					goto IL_0b2a;
				case 47:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&cmdNodeID)));
					if (b != 7)
					{
						num = 87;
						break;
					}
					goto IL_0b2a;
				case 61:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&cmdNodeID)));
					if (b != 7)
					{
						num = 81;
						break;
					}
					goto IL_0b2a;
				case 87:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&exclusionGroup)));
					if (b != 8)
					{
						num = 55;
						break;
					}
					goto IL_0b2a;
				case 33:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&textID)));
					if (b != 11)
					{
						num = 1;
						break;
					}
					goto IL_0b2a;
				case 14:
					if (11 <= b)
					{
						num = 64;
						break;
					}
					goto IL_088f;
				case 44:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 46;
						break;
					}
					goto IL_0b2a;
				case 1:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != (12))
					{
					}
					goto IL_0b2a;
				case 25:
					if (7 <= b)
					{
						num = 26;
						break;
					}
					goto IL_0180;
				case 56:
					if (10 <= b)
					{
						num = 77;
						break;
					}
					goto IL_0256;
				case 45:
					if ((12) <= b)
					{
						num = 70;
						break;
					}
					return;
				case 67:
					value._ID = iD;
					goto IL_0b50;
				case 53:
					if (4 <= b)
					{
						num = 35;
						break;
					}
					goto IL_0ba2;
				case 4:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&tipsOn)));
					if (b != 10)
					{
						num = 33;
						break;
					}
					goto IL_0b2a;
				case 7:
					value.ExclusionGroup = exclusionGroup;
					goto IL_03d4;
				case 51:
					if (8 <= b)
					{
						num = 7;
						break;
					}
					goto IL_03d4;
				case 38:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.CmdNodeID = cmdNodeID;
					value.ExclusionGroup = exclusionGroup;
					value.RoundID = roundID;
					value.TipsOn = tipsOn;
					value.TextID = textID;
					value.nodeIndex = num2;
					return;
				case 15:
					num = ((value != null) ? 24 : 68);
					break;
				case 76:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 44;
						break;
					}
					goto IL_0b2a;
				case 20:
					if (5 <= b)
					{
						num = 67;
						break;
					}
					goto IL_0b50;
				case 78:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(UnlockExplosionPointsNode)), ((b2)), ((b)));
					return;
				case 77:
					value.TipsOn = tipsOn;
					goto IL_0256;
				case 37:
					if (2 <= b)
					{
						num = 13;
						break;
					}
					goto IL_01c7;
				case 26:
					value.CmdNodeID = cmdNodeID;
					goto IL_0180;
				case 64:
					{
						value.TextID = textID;
						goto IL_088f;
					}
					IL_084c:
					num = 37;
					break;
					IL_0309:
					num = 38;
					break;
					IL_0e64:
					num = 21;
					break;
					IL_03d4:
					num = 23;
					break;
					IL_0b96:
					num = 28;
					break;
					IL_0b50:
					num = 32;
					break;
					IL_0b44:
					num = 56;
					break;
					IL_0256:
					num = 14;
					break;
					IL_0180:
					num = 51;
					break;
					IL_0ba2:
					num = 62;
					break;
					IL_088f:
					num = 45;
					break;
					IL_0519:
					num = 53;
					break;
					IL_0b5c:
					num = 43;
					break;
					IL_01eb:
					num = 54;
					break;
					IL_0270:
					num = 49;
					break;
					IL_07c2:
					num = 9;
					break;
					IL_01c7:
					num = 83;
					break;
					IL_0b2a:
					num = 50;
					break;
					IL_04f1:
					num = 20;
					break;
					IL_03ec:
					num = 48;
					break;
					IL_08a7:
					num = 25;
					break;
					IL_0f00:
					num4 = num3;
					num = 86;
					break;
					IL_027c:
					num = 39;
					break;
					IL_06ad:
					num = 34;
					break;
					IL_0d3a:
					num = 31;
					break;
					IL_01a9:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 58 : 76);
						break;
					}
					goto IL_0b2a;
					IL_0975:
					num = 29;
					break;
				}
			}
		}
	}
}
