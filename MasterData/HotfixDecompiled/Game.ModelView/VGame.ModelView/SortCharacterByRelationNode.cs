namespace VGame.ModelView
{
	[Game.Base.UniScript.CanvasCore.Design.Name("好感度过滤节点", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("Functions/VGame")]
	[Color("E79038", "eed9a7")]
	[MemoryPackable(GenerateType.Object)]
	[ViewScript]
	public class SortCharacterByRelationNode : TriggerNode, IMemoryPackable<SortCharacterByRelationNode>, IMemoryPackFormatterRegister
	{
		public enum ETeamType
		{
			Cultivation,
			Battle
		}

		[MemoryPack.Internal.Preserve]
		private sealed class SortCharacterByRelationNodeFormatter : MemoryPackFormatter<SortCharacterByRelationNode>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref SortCharacterByRelationNode value)
			{
				SortCharacterByRelationNode.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref SortCharacterByRelationNode value)
			{
				SortCharacterByRelationNode.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("TeamType")]
		[MemoryPackOrder(0)]
		[Game.Base.UniScript.CanvasCore.Design.Name("队伍类型", 0)]
		public ETeamType TeamType;

		[fsSerializeAs("BattleId")]
		[MemoryPackOrder(1)]
		[Game.Base.UniScript.CanvasCore.Design.Name("战斗ID", 0)]
		public int BattleId;

		[NonSerialized]
		public List<ValueOutput<int>> SlotOutputLs = new List<ValueOutput<int>>();

		[NonSerialized]
		public List<CultivationCharacterData> CharacterLs;

		static SortCharacterByRelationNode()
		{
			SortCharacterByRelationNode.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_1002_default;
			__obf_state_1002_0:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_1002_4;
				}
				goto IL_009a;
			__obf_state_1002_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<SortCharacterByRelationNode[]>)(new ArrayFormatter<SortCharacterByRelationNode>()));
				goto IL_0044;
			__obf_state_1002_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				goto IL_009a;
			__obf_state_1002_6:
				if (!MemoryPackFormatterProvider.IsRegistered<SortCharacterByRelationNode[]>())
				{
					goto __obf_state_1002_1;
				}
				goto IL_0044;
			__obf_state_1002_default:
				if (!MemoryPackFormatterProvider.IsRegistered<SortCharacterByRelationNode>())
				{
					goto __obf_state_1002_5;
				}
				goto IL_005d;
			__obf_state_1002_7:
				if (!MemoryPackFormatterProvider.IsRegistered<SortCharacterByRelationNode.ETeamType>())
				{
					goto __obf_state_1002_3;
				}
				return;
			__obf_state_1002_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<SortCharacterByRelationNode.ETeamType>)(new UnmanagedFormatter<ETeamType>()));
				return;
			__obf_state_1002_5:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<SortCharacterByRelationNode>)(new SortCharacterByRelationNodeFormatter()));
					goto IL_005d;
				}
			IL_0044:
				goto __obf_state_1002_0;
			IL_005d:
				goto __obf_state_1002_6;
			IL_009a:
				goto __obf_state_1002_7;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref SortCharacterByRelationNode? value) where TBufferWriter : class, IBufferWriter<byte>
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
			writer.WriteUnmanaged(in value.TeamType, in value.BattleId, in value.nodeIndex);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref SortCharacterByRelationNode? value)
		{
			int num = 27;
			Dictionary<string, object> inputPortValues = default;
			byte b = default;
			byte b2 = default;
			int iD = default;
			ETeamType teamType = default;
			int battleId = default;
			int num2 = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					value._inputPortValues = inputPortValues;
					goto IL_080e;
				case 11:
					if (5 <= b)
					{
						num = 8;
						break;
					}
					goto IL_0586;
				case 47:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 20;
						break;
					}
					goto IL_0852;
				case 14:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 46;
						break;
					}
					goto IL_0883;
				case 57:
					num = ((b > b2) ? 21 : 39);
					break;
				case 54:
					value = new SortCharacterByRelationNode();
					num = ((!MemoryPackSerializer.release) ? 14 : 24);
					break;
				case 64:
					if (2 <= b)
					{
						num = 45;
						break;
					}
					goto IL_056e;
				case 61:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 37;
						break;
					}
					goto IL_0852;
				case 67:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = ExprUtility.Multiply((-1691519837), (0));
					inputPortValues = null;
					teamType = (ETeamType)ExprUtility.Multiply((-1691519837), (0));
					battleId = 0;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0939;
				case 6:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 53;
						break;
					}
					goto IL_0852;
				case 22:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 52;
						break;
					}
					goto IL_0852;
				case 42:
					if (4 <= b)
					{
						num = 49;
						break;
					}
					goto IL_071a;
				case 29:
					value._name = text;
					goto IL_0966;
				case 23:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&battleId)));
					if (b != 8)
					{
						num = 58;
						break;
					}
					goto IL_0852;
				case 40:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.TeamType = teamType;
					value.BattleId = battleId;
					value.nodeIndex = num2;
					return;
				case 24:
					if ((1) <= b)
					{
						num = 35;
						break;
					}
					goto IL_05e9;
				case 38:
					if (4 <= b)
					{
						num = 33;
						break;
					}
					goto IL_06e0;
				case 19:
					value._ID = iD;
					goto IL_0b1d;
				case 21:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(SortCharacterByRelationNode)), ((b2)), ((b)));
					return;
				case 39:
					num = ((value != null) ? 5 : 67);
					break;
				case 7:
					value._grouptag = grouptag;
					goto IL_0b74;
				case 66:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					teamType = value.TeamType;
					battleId = value.BattleId;
					num2 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<SortCharacterByRelationNode.ETeamType>(out *(SortCharacterByRelationNode.ETeamType*)((UIntPtr)(&teamType)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&battleId)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					goto IL_085e;
				case 5:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					teamType = value.TeamType;
					battleId = value.BattleId;
					num2 = value.nodeIndex;
					goto IL_0939;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num3 = (MemoryPackSerializer.release ? 9 : 9);
						num = 59;
					}
					else
					{
						num = 26;
					}
					break;
				case 63:
					if (7 <= b)
					{
						num = 25;
						break;
					}
					goto IL_0159;
				case 15:
					value.BattleId = battleId;
					goto IL_0297;
				case 45:
					value._name = text;
					goto IL_056e;
				case 20:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 22;
						break;
					}
					goto IL_0852;
				case 49:
					value._tag = text2;
					goto IL_071a;
				case 12:
					if (3 <= b)
					{
						num = 7;
						break;
					}
					goto IL_0b74;
				case 46:
					value._UID = uID;
					goto IL_0883;
				case 37:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 0;
						break;
					}
					goto IL_0852;
				case 31:
					if (value == null)
					{
						goto IL_05c5;
					}
					goto IL_085e;
				case 28:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 6;
						break;
					}
					goto IL_0852;
				case 13:
					if (9 <= b)
					{
						num = 43;
						break;
					}
					return;
				case 59:
					b2 = (byte)num3;
					num = ((b != b2) ? 57 : 34);
					break;
				case 26:
					value = null;
					return;
				case 58:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					_ = 9;
					goto IL_0852;
				case 18:
					if (8 <= b)
					{
						num = 51;
						break;
					}
					goto IL_0683;
				case 1:
					if (7 <= b)
					{
						num = 56;
						break;
					}
					goto IL_06c4;
				case 0:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 28;
						break;
					}
					goto IL_0852;
				case 17:
					if (6 <= b)
					{
						num = 3;
						break;
					}
					goto IL_080e;
				case 10:
					if (8 <= b)
					{
						num = 15;
						break;
					}
					goto IL_0297;
				case 33:
					value._tag = text2;
					goto IL_06e0;
				case 51:
					value.BattleId = battleId;
					goto IL_0683;
				case 25:
					value.TeamType = teamType;
					goto IL_0159;
				case 44:
					if (2 <= b)
					{
						num = 29;
						break;
					}
					goto IL_0966;
				case 35:
					value._UID = uID;
					goto IL_05e9;
				case 48:
					value._grouptag = grouptag;
					goto IL_09b5;
				case 50:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != 9)
					{
					}
					goto IL_0852;
				case 2:
					if (5 <= b)
					{
						num = 19;
						break;
					}
					goto IL_0b1d;
				case 32:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 36;
						break;
					}
					goto IL_0852;
				case 60:
					value.nodeIndex = num2;
					return;
				case 4:
					if (6 <= b)
					{
						num = 9;
						break;
					}
					goto IL_081a;
				case 34:
					num = ((value == null) ? 30 : 66);
					break;
				case 9:
					value._inputPortValues = inputPortValues;
					goto IL_081a;
				case 56:
					value.TeamType = teamType;
					goto IL_06c4;
				case 8:
					value._ID = iD;
					goto IL_0586;
				case 43:
					value.nodeIndex = num2;
					return;
				case 53:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<SortCharacterByRelationNode.ETeamType>(out *(SortCharacterByRelationNode.ETeamType*)((UIntPtr)(&teamType)));
					if (b != 7)
					{
						num = 23;
						break;
					}
					goto IL_0852;
				case 65:
					if (3 <= b)
					{
						num = 48;
						break;
					}
					goto IL_09b5;
				case 36:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 47;
						break;
					}
					goto IL_0852;
				case 16:
					if (9 <= b)
					{
						num = 60;
						break;
					}
					return;
				case 52:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 55;
						break;
					}
					goto IL_0852;
				case 55:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<SortCharacterByRelationNode.ETeamType>(out *(SortCharacterByRelationNode.ETeamType*)((UIntPtr)(&teamType)));
					if (b != 7)
					{
						num = 62;
						break;
					}
					goto IL_0852;
				case 30:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<SortCharacterByRelationNode.ETeamType, int, int>(out *(SortCharacterByRelationNode.ETeamType*)((UIntPtr)(&teamType)), out *(int*)((UIntPtr)(&battleId)), out *(int*)((UIntPtr)(&num2)));
					goto IL_05c5;
				case 41:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 61;
						break;
					}
					goto IL_0852;
				case 62:
					{
						((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&battleId)));
						if (b != 8)
						{
							num = 50;
							break;
						}
						goto IL_0852;
					}
					IL_0b74:
					num = 38;
					break;
					IL_0b1d:
					num = 4;
					break;
					IL_056e:
					num = 12;
					break;
					IL_06e0:
					num = 11;
					break;
					IL_081a:
					num = 63;
					break;
					IL_05e9:
					num = 44;
					break;
					IL_09b5:
					num = 42;
					break;
					IL_0966:
					num = 65;
					break;
					IL_06c4:
					num = 10;
					break;
					IL_0683:
					num = 13;
					break;
					IL_0852:
					num = 31;
					break;
					IL_071a:
					num = 2;
					break;
					IL_05c5:
					num = 54;
					break;
					IL_0297:
					num = 16;
					break;
					IL_0939:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 32 : 41);
						break;
					}
					goto IL_0852;
					IL_0159:
					num = 18;
					break;
					IL_080e:
					num = 1;
					break;
					IL_0883:
					num = 64;
					break;
					IL_0586:
					num = 17;
					break;
					IL_085e:
					num = 40;
					break;
				}
			}
		}
	}
}
