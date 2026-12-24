namespace VGame.ModelView
{
	[Game.Base.UniScript.CanvasCore.Design.Name("更换并揭露爆点", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/ServersCmd")]
	[Color("3a8c21", "eed9a7")]
	[MemoryPackable(GenerateType.Object)]
	[ViewScript]
	public class ChangeExplosionPointsNode : StoryCmdNodeBase, IStoryServersCmdNode, IStoryWithTipsNode, IMemoryPackable<ChangeExplosionPointsNode>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class ChangeExplosionPointsNodeFormatter : MemoryPackFormatter<ChangeExplosionPointsNode>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref ChangeExplosionPointsNode value)
			{
				ChangeExplosionPointsNode.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref ChangeExplosionPointsNode value)
			{
				ChangeExplosionPointsNode.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("RoundID")]
		[Game.Base.UniScript.CanvasCore.Design.Name("回合数", 0)]
		[MemoryPackOrder(1)]
		public int RoundID;

		[fsSerializeAs("ExplosionID")]
		[Game.Base.UniScript.CanvasCore.Design.Name("爆点ID", 0)]
		[MemoryPackOrder(2)]
		public int ExplosionID;

		[fsSerializeAs("TipsOn")]
		[Game.Base.UniScript.CanvasCore.Design.Name("UI提示", 0)]
		[MemoryPackOrder(3)]
		public bool TipsOn;

		[fsSerializeAs("TextID")]
		[Game.Base.UniScript.CanvasCore.Design.Name("提示文本", 0)]
		[MemoryPackOrder(4)]
		[PreViewTextIDField]
		public int TextID;

		private const int CmdID = 9;

		public override StoryServersCmdData GetCmdData()
		{
			return new StoryServersCmdData(CmdNodeID, ExclusionGroup, 9)
			{
				args = 
				{
					(object)RoundID,
					(object)ExplosionID
				}
			};
		}

		public void CollectTipsData(List<IStoryTipsData> tipsDatas)
		{
			tipsDatas.Add(new ChangeExplosionPointsTips
			{
				ExplosionID = ExplosionID
			});
		}

		static ChangeExplosionPointsNode()
		{
			ChangeExplosionPointsNode.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_893_default;
			__obf_state_893_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_893_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<ChangeExplosionPointsNode>)(new ChangeExplosionPointsNodeFormatter()));
				goto IL_00a0;
			__obf_state_893_1:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_893_0;
				}
				return;
			__obf_state_893_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<ChangeExplosionPointsNode[]>)(new ArrayFormatter<ChangeExplosionPointsNode>()));
				goto IL_0071;
			__obf_state_893_4:
				if (!MemoryPackFormatterProvider.IsRegistered<ChangeExplosionPointsNode[]>())
				{
					goto __obf_state_893_2;
				}
				goto IL_0071;
			__obf_state_893_default:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<ChangeExplosionPointsNode>())
					{
						goto __obf_state_893_5;
					}
					goto IL_00a0;
				}
			IL_00a0:
				goto __obf_state_893_4;
			IL_0071:
				goto __obf_state_893_1;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref ChangeExplosionPointsNode? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte memberCount = (byte)(MemoryPackSerializer.release ? 13 : 13);
			writer.WriteObjectHeader(memberCount);
			writer.WriteString(value._UID);
			writer.WriteString(value._name);
			writer.WriteString(value._grouptag);
			writer.WriteString(value._tag);
			writer.WriteUnmanaged(in value._ID);
			writer.WriteValue(in value._inputPortValues);
			writer.WriteUnmanaged(in value.CmdNodeID, in value.ExclusionGroup, in value.RoundID, in value.ExplosionID, in value.TipsOn, in value.TextID, in value.nodeIndex);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref ChangeExplosionPointsNode? value)
		{
			int num = 47;
			int cmdNodeID = default;
			byte b = default;
			Dictionary<string, object> inputPortValues = default;
			bool tipsOn = default;
			int exclusionGroup = default;
			int iD = default;
			int roundID = default;
			int explosionID = default;
			int textID = default;
			int num2 = default;
			byte b2 = default;
			string uID = default;
			string text2 = default;
			string grouptag = default;
			string text = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 54:
					value.CmdNodeID = cmdNodeID;
					goto IL_0da9;
				case 73:
					if (11 <= b)
					{
						num = 50;
						break;
					}
					goto IL_091c;
				case 16:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 89;
						break;
					}
					goto IL_0eeb;
				case 41:
					if (10 <= b)
					{
						num = 72;
						break;
					}
					goto IL_0ff3;
				case 81:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 13;
						break;
					}
					goto IL_0eeb;
				case 50:
					value.TipsOn = tipsOn;
					goto IL_091c;
				case 60:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&exclusionGroup)));
					if (b != 8)
					{
						num = 62;
						break;
					}
					goto IL_0eeb;
				case 18:
					if (10 <= b)
					{
						num = 7;
						break;
					}
					goto IL_025b;
				case 57:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, int, int, int, bool, int, int>(out *(int*)((UIntPtr)(&cmdNodeID)), out *(int*)((UIntPtr)(&exclusionGroup)), out *(int*)((UIntPtr)(&roundID)), out *(int*)((UIntPtr)(&explosionID)), out *(bool*)((UIntPtr)(&tipsOn)), out *(int*)((UIntPtr)(&textID)), out *(int*)((UIntPtr)(&num2)));
					goto IL_094c;
				case 39:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					cmdNodeID = value.CmdNodeID;
					exclusionGroup = value.ExclusionGroup;
					roundID = value.RoundID;
					explosionID = value.ExplosionID;
					tipsOn = value.TipsOn;
					textID = value.TextID;
					num2 = value.nodeIndex;
					goto IL_0958;
				case 74:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 28;
						break;
					}
					goto IL_0eeb;
				case 21:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(ChangeExplosionPointsNode)), ((b2)), ((b)));
					return;
				case 40:
					value._name = text2;
					goto IL_0fa0;
				case 14:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&explosionID)));
					if (b != 10)
					{
						num = 33;
						break;
					}
					goto IL_0eeb;
				case 62:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&roundID)));
					if (b != 9)
					{
						num = 14;
						break;
					}
					goto IL_0eeb;
				case 12:
					if (13 <= b)
					{
						num = 48;
						break;
					}
					return;
				case 24:
					if (11 <= b)
					{
						num = 45;
						break;
					}
					goto IL_0c43;
				case 35:
					if (13 <= b)
					{
						num = 37;
						break;
					}
					return;
				case 34:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&roundID)));
					if (b != 9)
					{
						num = 83;
						break;
					}
					goto IL_0eeb;
				case 85:
					if (3 <= b)
					{
						num = 2;
						break;
					}
					goto IL_0806;
				case 83:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&explosionID)));
					if (b != ExprUtility.Add((-201418147), (201418157)))
					{
						num = 75;
						break;
					}
					goto IL_0eeb;
				case 91:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != 13)
					{
					}
					goto IL_0eeb;
				case 72:
					value.ExplosionID = explosionID;
					goto IL_0ff3;
				case 36:
					value._ID = iD;
					goto IL_0b0f;
				case 27:
					value._UID = uID;
					goto IL_044a;
				case 77:
					value._name = text2;
					goto IL_05e4;
				case 9:
					if ((1) <= b)
					{
						num = 27;
						break;
					}
					goto IL_044a;
				case 26:
					if (9 <= b)
					{
						num = 51;
						break;
					}
					goto IL_0928;
				case 13:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&cmdNodeID)));
					if (b != 7)
					{
						num = 60;
						break;
					}
					goto IL_0eeb;
				case 86:
					if (6 <= b)
					{
						num = 6;
						break;
					}
					goto IL_0d48;
				case 68:
					value = new ChangeExplosionPointsNode();
					num = ((!MemoryPackSerializer.release) ? 9 : 71);
					break;
				case 59:
					if (4 <= b)
					{
						num = 78;
						break;
					}
					goto IL_0582;
				case 3:
					value.TextID = textID;
					goto IL_0ad7;
				case 17:
					value._grouptag = grouptag;
					goto IL_0243;
				case 33:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&tipsOn)));
					if (b != ExprUtility.Multiply((-1698596379), (-1555418321)))
					{
						num = 90;
						break;
					}
					goto IL_0eeb;
				case 66:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					cmdNodeID = value.CmdNodeID;
					exclusionGroup = value.ExclusionGroup;
					roundID = value.RoundID;
					explosionID = value.ExplosionID;
					tipsOn = value.TipsOn;
					textID = value.TextID;
					num2 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&cmdNodeID)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&exclusionGroup)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&roundID)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&explosionID)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&tipsOn)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&textID)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					goto IL_06b4;
				case 1:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 15;
						break;
					}
					goto IL_0eeb;
				case 19:
					if (2 <= b)
					{
						num = 77;
						break;
					}
					goto IL_05e4;
				case 7:
					value.ExplosionID = explosionID;
					goto IL_025b;
				case 0:
					num = ((b > b2) ? 21 : 63);
					break;
				case 23:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 81;
						break;
					}
					goto IL_0eeb;
				case 49:
					if (4 <= b)
					{
						num = 20;
						break;
					}
					goto IL_0205;
				case 71:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 52;
						break;
					}
					goto IL_0e36;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num3 = ((!MemoryPackSerializer.release) ? 13 : 13);
						num = 88;
					}
					else
					{
						num = 5;
					}
					break;
				case 79:
					if (3 <= b)
					{
						num = 17;
						break;
					}
					goto IL_0243;
				case 29:
					num = ((value != null) ? 66 : 57);
					break;
				case 63:
					num = ((value == null) ? 30 : 39);
					break;
				case 32:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&exclusionGroup)));
					if (b != 8)
					{
						num = 34;
						break;
					}
					goto IL_0eeb;
				case 67:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 74;
						break;
					}
					goto IL_0eeb;
				case 90:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&textID)));
					if (b != (12))
					{
						num = 91;
						break;
					}
					goto IL_0eeb;
				case 6:
					value._inputPortValues = inputPortValues;
					goto IL_0d48;
				case 78:
					value._tag = text;
					goto IL_0582;
				case 65:
					value.TextID = textID;
					goto IL_087e;
				case 56:
					value._UID = uID;
					value._name = text2;
					value._grouptag = grouptag;
					value._tag = text;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.CmdNodeID = cmdNodeID;
					value.ExclusionGroup = exclusionGroup;
					value.RoundID = roundID;
					value.ExplosionID = explosionID;
					value.TipsOn = tipsOn;
					value.TextID = textID;
					value.nodeIndex = num2;
					return;
				case 76:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 23;
						break;
					}
					goto IL_0eeb;
				case 38:
					if (6 <= b)
					{
						num = 22;
						break;
					}
					goto IL_0ea0;
				case 87:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 1;
						break;
					}
					goto IL_0eeb;
				case 70:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 67;
						break;
					}
					goto IL_0eeb;
				case 30:
					uID = null;
					text2 = null;
					grouptag = null;
					text = null;
					iD = 0;
					inputPortValues = null;
					cmdNodeID = ExprUtility.Multiply((-1691519837), (0));
					exclusionGroup = 0;
					roundID = ExprUtility.Multiply((-1691519837), (0));
					explosionID = ExprUtility.Multiply((-1691519837), (0));
					tipsOn = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					textID = 0;
					num2 = 0;
					goto IL_0958;
				case 5:
					value = null;
					return;
				case 10:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 76;
						break;
					}
					goto IL_0eeb;
				case 61:
					value._ID = iD;
					goto IL_040f;
				case 69:
					value.CmdNodeID = cmdNodeID;
					goto IL_066f;
				case 43:
					if (7 <= b)
					{
						num = 54;
						break;
					}
					goto IL_0da9;
				case 44:
					value.ExclusionGroup = exclusionGroup;
					goto IL_0ec5;
				case 2:
					value._grouptag = grouptag;
					goto IL_0806;
				case 20:
					value._tag = text;
					goto IL_0205;
				case 31:
					value.RoundID = roundID;
					goto IL_08a9;
				case 51:
					value.RoundID = roundID;
					goto IL_0928;
				case 88:
					b2 = (byte)num3;
					num = ((b == b2) ? 29 : 0);
					break;
				case 11:
					if (9 <= b)
					{
						num = 31;
						break;
					}
					goto IL_08a9;
				case 37:
					value.nodeIndex = num2;
					return;
				case 45:
					value.TipsOn = tipsOn;
					goto IL_0c43;
				case 4:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&textID)));
					if (b != (12))
					{
						num = 25;
						break;
					}
					goto IL_0eeb;
				case 75:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&tipsOn)));
					if (b != 11)
					{
						num = 4;
						break;
					}
					goto IL_0eeb;
				case 46:
					if (ExprUtility.Xor((-2121671537), (-2121671549)) <= b)
					{
						num = 3;
						break;
					}
					goto IL_0ad7;
				case 15:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&cmdNodeID)));
					if (b != 7)
					{
						num = 32;
						break;
					}
					goto IL_0eeb;
				case 52:
					value._UID = uID;
					goto IL_0e36;
				case 22:
					value._inputPortValues = inputPortValues;
					goto IL_0ea0;
				case 55:
					if (8 <= b)
					{
						num = 44;
						break;
					}
					goto IL_0ec5;
				case 58:
					if (7 <= b)
					{
						num = 69;
						break;
					}
					goto IL_066f;
				case 80:
					value.ExclusionGroup = exclusionGroup;
					goto IL_0d22;
				case 89:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 10;
						break;
					}
					goto IL_0eeb;
				case 25:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					_ = 13;
					goto IL_0eeb;
				case 8:
					if (value != null)
					{
						goto IL_06b4;
					}
					goto IL_094c;
				case 42:
					if (5 <= b)
					{
						num = 61;
						break;
					}
					goto IL_040f;
				case 53:
					if ((12) <= b)
					{
						num = 65;
						break;
					}
					goto IL_087e;
				case 48:
					value.nodeIndex = num2;
					return;
				case 82:
					if (5 <= b)
					{
						num = 36;
						break;
					}
					goto IL_0b0f;
				case 64:
					if (8 <= b)
					{
						num = 80;
						break;
					}
					goto IL_0d22;
				case 84:
					if (2 <= b)
					{
						num = 40;
						break;
					}
					goto IL_0fa0;
				case 28:
					{
						text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
						if (b != 4)
						{
							num = 87;
							break;
						}
						goto IL_0eeb;
					}
					IL_0d48:
					num = 43;
					break;
					IL_0d22:
					num = 26;
					break;
					IL_094c:
					num = 68;
					break;
					IL_0928:
					num = 18;
					break;
					IL_05e4:
					num = 85;
					break;
					IL_044a:
					num = 84;
					break;
					IL_08a9:
					num = 41;
					break;
					IL_0ec5:
					num = 11;
					break;
					IL_0b0f:
					num = 86;
					break;
					IL_066f:
					num = 64;
					break;
					IL_040f:
					num = 38;
					break;
					IL_0eeb:
					num = 8;
					break;
					IL_0ea0:
					num = 58;
					break;
					IL_087e:
					num = 12;
					break;
					IL_025b:
					num = 73;
					break;
					IL_0806:
					num = 59;
					break;
					IL_0c43:
					num = 46;
					break;
					IL_0da9:
					num = 55;
					break;
					IL_0e36:
					num = 19;
					break;
					IL_0205:
					num = 82;
					break;
					IL_0fa0:
					num = 79;
					break;
					IL_091c:
					num = 53;
					break;
					IL_06b4:
					num = 56;
					break;
					IL_0243:
					num = 49;
					break;
					IL_0ad7:
					num = 35;
					break;
					IL_0958:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 16 : 70);
						break;
					}
					goto IL_0eeb;
					IL_0582:
					num = 42;
					break;
					IL_0ff3:
					num = 24;
					break;
				}
			}
		}
	}
}
