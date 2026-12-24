namespace VGame.ModelView
{
	[Game.Base.UniScript.CanvasCore.Design.Name("战斗出场判断", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("Functions/VGame/Judgement")]
	[Color("A62098", "eed9a7")]
	[MemoryPackable(GenerateType.Object)]
	[ViewScript]
	public class JudgeHeroJoinBattleNode : TriggerNode, IMemoryPackable<JudgeHeroJoinBattleNode>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class JudgeHeroJoinBattleNodeFormatter : MemoryPackFormatter<JudgeHeroJoinBattleNode>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref JudgeHeroJoinBattleNode value)
			{
				JudgeHeroJoinBattleNode.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref JudgeHeroJoinBattleNode value)
			{
				JudgeHeroJoinBattleNode.Deserialize(ref reader, ref value);
			}
		}

		[NonSerialized]
		public FlowOutput outputTrue;

		[NonSerialized]
		public FlowOutput outputFalse;

		[fsSerializeAs("DungeonID")]
		[Game.Base.UniScript.CanvasCore.Design.Name("战斗ID", 0)]
		[MemoryPackOrder(1)]
		public int DungeonID;

		[fsSerializeAs("CharacterID")]
		[Game.Base.UniScript.CanvasCore.Design.Name("角色ID", 0)]
		[MemoryPackOrder(2)]
		public IPCharacterEnum CharacterID;

		static JudgeHeroJoinBattleNode()
		{
			JudgeHeroJoinBattleNode.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_966_default;
			__obf_state_966_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<JudgeHeroJoinBattleNode>)(new JudgeHeroJoinBattleNodeFormatter()));
				goto IL_00fd;
			__obf_state_966_7:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<IPCharacterEnum>)(new UnmanagedFormatter<IPCharacterEnum>()));
				return;
			__obf_state_966_4:
				if (!MemoryPackFormatterProvider.IsRegistered<JudgeHeroJoinBattleNode[]>())
				{
					goto __obf_state_966_6;
				}
				goto IL_0041;
			__obf_state_966_3:
				if (!MemoryPackFormatterProvider.IsRegistered<IPCharacterEnum>())
				{
					goto __obf_state_966_7;
				}
				return;
			__obf_state_966_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				goto IL_00e7;
			__obf_state_966_6:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<JudgeHeroJoinBattleNode[]>)(new ArrayFormatter<JudgeHeroJoinBattleNode>()));
				goto IL_0041;
			__obf_state_966_0:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_966_2;
				}
				goto IL_00e7;
			__obf_state_966_default:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<JudgeHeroJoinBattleNode>())
					{
						goto __obf_state_966_1;
					}
					goto IL_00fd;
				}
			IL_0041:
				goto __obf_state_966_0;
			IL_00e7:
				goto __obf_state_966_3;
			IL_00fd:
				goto __obf_state_966_4;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref JudgeHeroJoinBattleNode? value) where TBufferWriter : class, IBufferWriter<byte>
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
			writer.WriteUnmanaged(in value.DungeonID, in value.CharacterID, in value.nodeIndex);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref JudgeHeroJoinBattleNode? value)
		{
			int num = 26;
			byte b = default;
			int dungeonID = default;
			string uID = default;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
			IPCharacterEnum characterID = default;
			int num2 = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			int num3 = default;
			byte b2 = default;
			while (true)
			{
				switch (num)
				{
				case 11:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 17;
						break;
					}
					goto IL_08f6;
				case 5:
					if (4 <= b)
					{
						num = 20;
						break;
					}
					goto IL_0123;
				case 37:
					if (3 <= b)
					{
						num = 66;
						break;
					}
					goto IL_0166;
				case 52:
					value.DungeonID = dungeonID;
					goto IL_053e;
				case 12:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 8;
						break;
					}
					goto IL_08f6;
				case 63:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					dungeonID = value.DungeonID;
					characterID = value.CharacterID;
					num2 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&dungeonID)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<IPCharacterEnum>(out *(IPCharacterEnum*)((UIntPtr)(&characterID)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					goto IL_04b1;
				case 16:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&dungeonID)));
					if (b != 7)
					{
						num = 7;
						break;
					}
					goto IL_08f6;
				case 15:
					value._grouptag = grouptag;
					goto IL_0481;
				case 27:
					if (5 <= b)
					{
						num = 59;
						break;
					}
					goto IL_0ad5;
				case 65:
					value._name = text;
					goto IL_062f;
				case 10:
					if (value != null)
					{
						goto IL_04b1;
					}
					goto IL_0827;
				case 9:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 40;
						break;
					}
					goto IL_08f6;
				case 3:
					if (6 <= b)
					{
						num = 36;
						break;
					}
					goto IL_04bd;
				case 17:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 24;
						break;
					}
					goto IL_08f6;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num3 = (MemoryPackSerializer.release ? 9 : 9);
						num = 67;
					}
					else
					{
						num = 32;
					}
					break;
				case 41:
					value._name = text;
					goto IL_0b0d;
				case 1:
					value._inputPortValues = inputPortValues;
					goto IL_06d2;
				case 14:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.DungeonID = dungeonID;
					value.CharacterID = characterID;
					value.nodeIndex = num2;
					return;
				case 18:
					if (3 <= b)
					{
						num = 15;
						break;
					}
					goto IL_0481;
				case 35:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					_ = 9;
					goto IL_08f6;
				case 21:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<IPCharacterEnum>(out *(IPCharacterEnum*)((UIntPtr)(&characterID)));
					if (b != 8)
					{
						num = 48;
						break;
					}
					goto IL_08f6;
				case 22:
					value._UID = uID;
					goto IL_0a25;
				case 60:
					value.CharacterID = characterID;
					goto IL_033d;
				case 31:
					if (4 <= b)
					{
						num = 4;
						break;
					}
					goto IL_046a;
				case 62:
					value.nodeIndex = num2;
					return;
				case 24:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 9;
						break;
					}
					goto IL_08f6;
				case 46:
					value.DungeonID = dungeonID;
					goto IL_09dd;
				case 0:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					dungeonID = value.DungeonID;
					characterID = value.CharacterID;
					num2 = value.nodeIndex;
					goto IL_0476;
				case 45:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, IPCharacterEnum, int>(out *(int*)((UIntPtr)(&dungeonID)), out *(IPCharacterEnum*)((UIntPtr)(&characterID)), out *(int*)((UIntPtr)(&num2)));
					goto IL_0827;
				case 67:
					b2 = (byte)num3;
					num = ((b != b2) ? 64 : 58);
					break;
				case 6:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&dungeonID)));
					if (b != 7)
					{
						num = 21;
						break;
					}
					goto IL_08f6;
				case 47:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 25;
						break;
					}
					goto IL_08f6;
				case 57:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 16;
						break;
					}
					goto IL_08f6;
				case 25:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 19;
						break;
					}
					goto IL_08f6;
				case 33:
					if (5 <= b)
					{
						num = 49;
						break;
					}
					goto IL_015a;
				case 23:
					value._UID = uID;
					goto IL_0ab9;
				case 53:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					inputPortValues = null;
					dungeonID = 0;
					characterID = (IPCharacterEnum)(0);
					num2 = 0;
					goto IL_0476;
				case 7:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<IPCharacterEnum>(out *(IPCharacterEnum*)((UIntPtr)(&characterID)));
					if (b != 8)
					{
						num = 35;
						break;
					}
					goto IL_08f6;
				case 51:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 6;
						break;
					}
					goto IL_08f6;
				case 4:
					value._tag = text2;
					goto IL_046a;
				case 20:
					value._tag = text2;
					goto IL_0123;
				case 58:
					num = ((value != null) ? 63 : 45);
					break;
				case 13:
					value.nodeIndex = num2;
					return;
				case 34:
					if (2 <= b)
					{
						num = 41;
						break;
					}
					goto IL_0b0d;
				case 59:
					value._ID = iD;
					goto IL_0ad5;
				case 39:
					if (9 <= b)
					{
						num = 62;
						break;
					}
					return;
				case 55:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 22;
						break;
					}
					goto IL_0a25;
				case 50:
					num = ((value != null) ? 0 : 53);
					break;
				case 44:
					if (7 <= b)
					{
						num = 46;
						break;
					}
					goto IL_09dd;
				case 66:
					value._grouptag = grouptag;
					goto IL_0166;
				case 38:
					if (8 <= b)
					{
						num = 42;
						break;
					}
					goto IL_019d;
				case 54:
					value = new JudgeHeroJoinBattleNode();
					num = ((!MemoryPackSerializer.release) ? 61 : 55);
					break;
				case 64:
					num = ((b > b2) ? 28 : 50);
					break;
				case 56:
					if (6 <= b)
					{
						num = 1;
						break;
					}
					goto IL_06d2;
				case 19:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 57;
						break;
					}
					goto IL_08f6;
				case 32:
					value = null;
					return;
				case 49:
					value._ID = iD;
					goto IL_015a;
				case 28:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(JudgeHeroJoinBattleNode)), ((b2)), ((b)));
					return;
				case 61:
					if ((1) <= b)
					{
						num = 23;
						break;
					}
					goto IL_0ab9;
				case 42:
					value.CharacterID = characterID;
					goto IL_019d;
				case 48:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != 9)
					{
					}
					goto IL_08f6;
				case 36:
					value._inputPortValues = inputPortValues;
					goto IL_04bd;
				case 30:
					if (9 <= b)
					{
						num = 13;
						break;
					}
					return;
				case 43:
					if (2 <= b)
					{
						num = 65;
						break;
					}
					goto IL_062f;
				case 8:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 47;
						break;
					}
					goto IL_08f6;
				case 29:
					if (7 <= b)
					{
						num = 52;
						break;
					}
					goto IL_053e;
				case 40:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 51;
						break;
					}
					goto IL_08f6;
				case 2:
					{
						if (8 <= b)
						{
							num = 60;
							break;
						}
						goto IL_033d;
					}
					IL_033d:
					num = 39;
					break;
					IL_0a25:
					num = 34;
					break;
					IL_08f6:
					num = 10;
					break;
					IL_06d2:
					num = 44;
					break;
					IL_0b0d:
					num = 37;
					break;
					IL_019d:
					num = 30;
					break;
					IL_04b1:
					num = 14;
					break;
					IL_053e:
					num = 38;
					break;
					IL_0123:
					num = 33;
					break;
					IL_04bd:
					num = 29;
					break;
					IL_0ab9:
					num = 43;
					break;
					IL_015a:
					num = 3;
					break;
					IL_0166:
					num = 5;
					break;
					IL_0827:
					num = 54;
					break;
					IL_062f:
					num = 18;
					break;
					IL_0476:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 11 : 12);
						break;
					}
					goto IL_08f6;
					IL_0ad5:
					num = 56;
					break;
					IL_09dd:
					num = 2;
					break;
					IL_0481:
					num = 31;
					break;
					IL_046a:
					num = 27;
					break;
				}
			}
		}
	}
}
