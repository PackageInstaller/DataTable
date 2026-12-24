namespace VGame.UniScript.Impl
{
	[Name("援护防御技能弹出", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/通用")]
	[Game.Base.UniScript.CanvasCore.Design.Description("援护防御技能弹出", "")]
	[GraphType(EGraphType.PassiveSkill)]
	[MemoryPackable(GenerateType.Object)]
	public class GS_ShowChangeDefSkillTips : AGlobalScriptBase, IMemoryPackable<GS_ShowChangeDefSkillTips>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class GS_ShowChangeDefSkillTipsFormatter : MemoryPackFormatter<GS_ShowChangeDefSkillTips>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_ShowChangeDefSkillTips value)
			{
				GS_ShowChangeDefSkillTips.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref GS_ShowChangeDefSkillTips value)
			{
				GS_ShowChangeDefSkillTips.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("Target")]
		[MemoryPackOrder(0)]
		public ETokenTransferRole target;

		[fsSerializeAs("ChangeID")]
		[MemoryPackOrder(1)]
		public int changeId;

		[NonSerialized]
		public FlowOutput output;

		[NonSerialized]
		public EntityRef<Unit> defUnit;

		[NonSerialized]
		public ChangeDefSkillInfo info;

		static GS_ShowChangeDefSkillTips()
		{
			GS_ShowChangeDefSkillTips.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2155_default;
			__obf_state_2155_2:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_ShowChangeDefSkillTips[]>())
				{
					goto __obf_state_2155_6;
				}
				goto IL_0036;
			__obf_state_2155_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<ETokenTransferRole>)(new UnmanagedFormatter<ETokenTransferRole>()));
				return;
			__obf_state_2155_1:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_2155_7;
				}
				goto IL_0087;
			__obf_state_2155_4:
				if (!MemoryPackFormatterProvider.IsRegistered<ETokenTransferRole>())
				{
					goto __obf_state_2155_0;
				}
				return;
			__obf_state_2155_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_ShowChangeDefSkillTips>)(new GS_ShowChangeDefSkillTipsFormatter()));
				goto IL_003e;
			__obf_state_2155_default:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_ShowChangeDefSkillTips>())
				{
					goto __obf_state_2155_3;
				}
				goto IL_003e;
			__obf_state_2155_7:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				goto IL_0087;
			__obf_state_2155_6:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_ShowChangeDefSkillTips[]>)(new ArrayFormatter<GS_ShowChangeDefSkillTips>()));
					goto IL_0036;
				}
			IL_003e:
				goto __obf_state_2155_2;
			IL_0036:
				goto __obf_state_2155_1;
			IL_0087:
				goto __obf_state_2155_4;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_ShowChangeDefSkillTips? value) where TBufferWriter : class, IBufferWriter<byte>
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
			writer.WriteUnmanaged(in value.target, in value.changeId, in value.nodeIndex);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref GS_ShowChangeDefSkillTips? value)
		{
			int num = 35;
			byte b = default;
			int num3 = default;
			int num2 = default;
			ETokenTransferRole eTokenTransferRole = default;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
			int num4 = default;
			byte b2 = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			while (true)
			{
				switch (num)
				{
				case 66:
					if (3 <= b)
					{
						num = 34;
						break;
					}
					goto IL_09d6;
				case 13:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 63;
						break;
					}
					goto IL_066c;
				case 60:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					_ = 9;
					goto IL_066c;
				case 49:
					value.changeId = num2;
					goto IL_02bb;
				case 25:
					value.target = eTokenTransferRole;
					goto IL_0a74;
				case 55:
					if (2 <= b)
					{
						num = 9;
						break;
					}
					goto IL_0af0;
				case 8:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.target = eTokenTransferRole;
					value.changeId = num2;
					value.nodeIndex = num3;
					return;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num4 = ((!MemoryPackSerializer.release) ? 9 : 9);
						num = 43;
					}
					else
					{
						num = 10;
					}
					break;
				case 11:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 53;
						break;
					}
					goto IL_066c;
				case 41:
					value._name = text;
					goto IL_0904;
				case 29:
					if (9 <= b)
					{
						num = 42;
						break;
					}
					return;
				case 16:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 45;
						break;
					}
					goto IL_066c;
				case 0:
					if (5 <= b)
					{
						num = 24;
						break;
					}
					goto IL_0698;
				case 27:
					if (7 <= b)
					{
						num = 64;
						break;
					}
					goto IL_0a42;
				case 36:
					value._UID = uID;
					goto IL_017f;
				case 12:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 8)
					{
						num = 44;
						break;
					}
					goto IL_066c;
				case 17:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<ETokenTransferRole, int, int>(out eTokenTransferRole, out num2, out num3);
					goto IL_02c7;
				case 33:
					value.changeId = num2;
					goto IL_018b;
				case 22:
					value._inputPortValues = inputPortValues;
					goto IL_0197;
				case 1:
					value._tag = text2;
					goto IL_01fd;
				case 52:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 67;
						break;
					}
					goto IL_066c;
				case 45:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 52;
						break;
					}
					goto IL_066c;
				case 5:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(GS_ShowChangeDefSkillTips)), ((b2)), ((b)));
					return;
				case 34:
					value._grouptag = grouptag;
					goto IL_09d6;
				case 59:
					value._UID = uID;
					goto IL_09ca;
				case 38:
					num = ((value == null) ? 3 : 14);
					break;
				case 62:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 11;
						break;
					}
					goto IL_066c;
				case 10:
					value = null;
					return;
				case 67:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<ETokenTransferRole>(out eTokenTransferRole);
					if (b != 7)
					{
						num = 39;
						break;
					}
					goto IL_066c;
				case 9:
					value._name = text;
					goto IL_0af0;
				case 26:
					if (2 <= b)
					{
						num = 41;
						break;
					}
					goto IL_0904;
				case 19:
					if (5 <= b)
					{
						num = 37;
						break;
					}
					goto IL_08a8;
				case 50:
					value.nodeIndex = num3;
					return;
				case 65:
					value._grouptag = grouptag;
					goto IL_0aa8;
				case 14:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					eTokenTransferRole = value.target;
					num2 = value.changeId;
					num3 = value.nodeIndex;
					goto IL_0acd;
				case 64:
					value.target = eTokenTransferRole;
					goto IL_0a42;
				case 7:
					if ((1) <= b)
					{
						num = 36;
						break;
					}
					goto IL_017f;
				case 48:
					num = ((value == null) ? 17 : 46);
					break;
				case 28:
					if (8 <= b)
					{
						num = 49;
						break;
					}
					goto IL_02bb;
				case 4:
					if (6 <= b)
					{
						num = 22;
						break;
					}
					goto IL_0197;
				case 20:
					if (8 <= b)
					{
						num = 33;
						break;
					}
					goto IL_018b;
				case 56:
					if (6 <= b)
					{
						num = 2;
						break;
					}
					goto IL_08f8;
				case 39:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 8)
					{
						num = 60;
						break;
					}
					goto IL_066c;
				case 6:
					if (4 <= b)
					{
						num = 1;
						break;
					}
					goto IL_01fd;
				case 51:
					if (9 <= b)
					{
						num = 50;
						break;
					}
					return;
				case 23:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 13;
						break;
					}
					goto IL_066c;
				case 46:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					eTokenTransferRole = value.target;
					num2 = value.changeId;
					num3 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<ETokenTransferRole>(out eTokenTransferRole);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					goto IL_03f5;
				case 30:
					if (value == null)
					{
						goto IL_02c7;
					}
					goto IL_03f5;
				case 57:
					if (7 <= b)
					{
						num = 25;
						break;
					}
					goto IL_0a74;
				case 31:
					if (4 <= b)
					{
						num = 54;
						break;
					}
					goto IL_0231;
				case 42:
					value.nodeIndex = num3;
					return;
				case 21:
					value = new GS_ShowChangeDefSkillTips();
					num = (MemoryPackSerializer.release ? 7 : 61);
					break;
				case 58:
					if (3 <= b)
					{
						num = 65;
						break;
					}
					goto IL_0aa8;
				case 44:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					if (b != 9)
					{
					}
					goto IL_066c;
				case 53:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<ETokenTransferRole>(out eTokenTransferRole);
					if (b != 7)
					{
						num = 12;
						break;
					}
					goto IL_066c;
				case 24:
					value._ID = iD;
					goto IL_0698;
				case 32:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 16;
						break;
					}
					goto IL_066c;
				case 15:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 32;
						break;
					}
					goto IL_066c;
				case 40:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 15;
						break;
					}
					goto IL_066c;
				case 37:
					value._ID = iD;
					goto IL_08a8;
				case 43:
					b2 = (byte)num4;
					num = ((b != b2) ? 18 : 48);
					break;
				case 47:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 62;
						break;
					}
					goto IL_066c;
				case 61:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 59;
						break;
					}
					goto IL_09ca;
				case 2:
					value._inputPortValues = inputPortValues;
					goto IL_08f8;
				case 54:
					value._tag = text2;
					goto IL_0231;
				case 63:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 47;
						break;
					}
					goto IL_066c;
				case 18:
					num = ((b <= b2) ? 38 : 5);
					break;
				case 3:
					{
						uID = null;
						text = null;
						grouptag = null;
						text2 = null;
						iD = 0;
						inputPortValues = null;
						eTokenTransferRole = (ETokenTransferRole)(0);
						num2 = ExprUtility.Multiply((-1691519837), (0));
						num3 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_0acd;
					}
					IL_01fd:
					num = 19;
					break;
					IL_0197:
					num = 57;
					break;
					IL_018b:
					num = 51;
					break;
					IL_02c7:
					num = 21;
					break;
					IL_0231:
					num = 0;
					break;
					IL_03f5:
					num = 8;
					break;
					IL_017f:
					num = 26;
					break;
					IL_0a42:
					num = 28;
					break;
					IL_08f8:
					num = 27;
					break;
					IL_0af0:
					num = 66;
					break;
					IL_0698:
					num = 4;
					break;
					IL_0a74:
					num = 20;
					break;
					IL_0acd:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 23 : 40);
						break;
					}
					goto IL_066c;
					IL_0904:
					num = 58;
					break;
					IL_0aa8:
					num = 31;
					break;
					IL_08a8:
					num = 56;
					break;
					IL_02bb:
					num = 29;
					break;
					IL_09d6:
					num = 6;
					break;
					IL_066c:
					num = 30;
					break;
					IL_09ca:
					num = 55;
					break;
				}
			}
		}
	}
}
