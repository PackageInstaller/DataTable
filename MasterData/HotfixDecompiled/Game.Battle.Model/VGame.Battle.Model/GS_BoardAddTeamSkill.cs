namespace VGame.Battle.Model
{
	[Game.Base.UniScript.CanvasCore.Design.Category("Board/脚本")]
	[GraphType(EGraphType.Board)]
	[MemoryPackable(GenerateType.Object)]
	public class GS_BoardAddTeamSkill : AGlobalScriptBase, IMemoryPackable<GS_BoardAddTeamSkill>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class GS_BoardAddTeamSkillFormatter : MemoryPackFormatter<GS_BoardAddTeamSkill>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_BoardAddTeamSkill value)
			{
				GS_BoardAddTeamSkill.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref GS_BoardAddTeamSkill value)
			{
				GS_BoardAddTeamSkill.Deserialize(ref reader, ref value);
			}
		}

		public ValueInput<int> featureID;

		public ValueInput<int> pskillID;

		public ValueInput<int> level;

		public FlowOutput output;

		static GS_BoardAddTeamSkill()
		{
			GS_BoardAddTeamSkill.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2378_default;
			__obf_state_2378_5:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_2378_4;
				}
				return;
			__obf_state_2378_default:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_BoardAddTeamSkill>())
				{
					goto __obf_state_2378_1;
				}
				goto IL_008d;
			__obf_state_2378_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_BoardAddTeamSkill[]>)(new ArrayFormatter<GS_BoardAddTeamSkill>()));
				goto IL_0077;
			__obf_state_2378_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_BoardAddTeamSkill>)(new GS_BoardAddTeamSkillFormatter()));
				goto IL_008d;
			__obf_state_2378_0:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_BoardAddTeamSkill[]>())
				{
					goto __obf_state_2378_3;
				}
				goto IL_0077;
			__obf_state_2378_4:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
					return;
				}
			IL_008d:
				goto __obf_state_2378_0;
			IL_0077:
				goto __obf_state_2378_5;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_BoardAddTeamSkill? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte memberCount = (byte)(MemoryPackSerializer.release ? 7 : 7);
			writer.WriteObjectHeader(memberCount);
			writer.WriteString(value._UID);
			writer.WriteString(value._name);
			writer.WriteString(value._grouptag);
			writer.WriteString(value._tag);
			writer.WriteUnmanaged(in value._ID);
			writer.WriteValue(in value._inputPortValues);
			writer.WriteUnmanaged(in value.nodeIndex);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref GS_BoardAddTeamSkill? value)
		{
			int num = 11;
			int iD = default;
			byte b = default;
			int num2 = default;
			Dictionary<string, object> inputPortValues = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			string uID = default;
			byte b2 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					value._ID = iD;
					goto IL_0748;
				case 32:
					if (5 <= b)
					{
						num = 1;
						break;
					}
					goto IL_0748;
				case 35:
					value._grouptag = grouptag;
					goto IL_02f8;
				case 18:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 6;
						break;
					}
					goto IL_02ec;
				case 48:
					if (6 <= b)
					{
						num = 13;
						break;
					}
					goto IL_023e;
				case 26:
					value.nodeIndex = num2;
					return;
				case 33:
					value._inputPortValues = inputPortValues;
					goto IL_07e6;
				case 45:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 42;
						break;
					}
					goto IL_02ec;
				case 19:
					if (4 <= b)
					{
						num = 4;
						break;
					}
					goto IL_0294;
				case 12:
					value._name = text;
					goto IL_0590;
				case 37:
					value._name = text;
					goto IL_03d3;
				case 31:
					if (3 <= b)
					{
						num = 17;
						break;
					}
					goto IL_0664;
				case 30:
					if (2 <= b)
					{
						num = 12;
						break;
					}
					goto IL_0590;
				case 44:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 39;
						break;
					}
					goto IL_00ff;
				case 52:
					value.nodeIndex = num2;
					return;
				case 4:
					value._tag = text2;
					goto IL_0294;
				case 22:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_03c7;
				case 5:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 45;
						break;
					}
					goto IL_02ec;
				case 24:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					goto IL_06b7;
				case 55:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 23;
						break;
					}
					goto IL_05e9;
				case 16:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 40;
						break;
					}
					goto IL_02ec;
				case 49:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 7)
					{
					}
					goto IL_02ec;
				case 41:
					if (3 <= b)
					{
						num = 35;
						break;
					}
					goto IL_02f8;
				case 8:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 5;
						break;
					}
					goto IL_02ec;
				case 34:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num2;
					return;
				case 47:
					num = ((value == null) ? 20 : 22);
					break;
				case 3:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					inputPortValues = null;
					num2 = 0;
					goto IL_06b7;
				case 29:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 15;
						break;
					}
					goto IL_02ec;
				case 38:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 16;
						break;
					}
					goto IL_02ec;
				case 13:
					value._inputPortValues = inputPortValues;
					goto IL_023e;
				case 54:
					b2 = (byte)num3;
					num = ((b != b2) ? 14 : 47);
					break;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 21;
						break;
					}
					num3 = ((!MemoryPackSerializer.release) ? 7 : 7);
					num = 54;
					break;
				case 14:
					num = ((b <= b2) ? 9 : 27);
					break;
				case 17:
					value._grouptag = grouptag;
					goto IL_0664;
				case 36:
					if ((1) <= b)
					{
						num = 2;
						break;
					}
					goto IL_013e;
				case 39:
					value._UID = uID;
					goto IL_00ff;
				case 0:
					value._ID = iD;
					goto IL_0904;
				case 6:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 29;
						break;
					}
					goto IL_02ec;
				case 20:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_067a;
				case 9:
					num = ((value == null) ? 3 : 24);
					break;
				case 21:
					value = null;
					return;
				case 15:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					_ = 7;
					goto IL_02ec;
				case 25:
					if (5 <= b)
					{
						num = 0;
						break;
					}
					goto IL_0904;
				case 10:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 8;
						break;
					}
					goto IL_02ec;
				case 43:
					if (value != null)
					{
						goto IL_03c7;
					}
					goto IL_067a;
				case 27:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(GS_BoardAddTeamSkill)), ((b2)), ((b)));
					return;
				case 23:
					value._tag = text2;
					goto IL_05e9;
				case 53:
					if (6 <= b)
					{
						num = 33;
						break;
					}
					goto IL_07e6;
				case 2:
					value._UID = uID;
					goto IL_013e;
				case 46:
					if (7 <= b)
					{
						num = 52;
						break;
					}
					return;
				case 7:
					if (2 <= b)
					{
						num = 37;
						break;
					}
					goto IL_03d3;
				case 28:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 10;
						break;
					}
					goto IL_02ec;
				case 50:
					if (7 <= b)
					{
						num = 26;
						break;
					}
					return;
				case 40:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 18;
						break;
					}
					goto IL_02ec;
				case 51:
					value = new GS_BoardAddTeamSkill();
					num = (MemoryPackSerializer.release ? 36 : 44);
					break;
				case 42:
					{
						((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
						if (b != 6)
						{
							num = 49;
							break;
						}
						goto IL_02ec;
					}
					IL_05e9:
					num = 32;
					break;
					IL_06b7:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 38 : 28);
						break;
					}
					goto IL_02ec;
					IL_0748:
					num = 53;
					break;
					IL_023e:
					num = 50;
					break;
					IL_03c7:
					num = 34;
					break;
					IL_067a:
					num = 51;
					break;
					IL_0904:
					num = 48;
					break;
					IL_00ff:
					num = 30;
					break;
					IL_013e:
					num = 7;
					break;
					IL_02ec:
					num = 43;
					break;
					IL_03d3:
					num = 41;
					break;
					IL_0664:
					num = 55;
					break;
					IL_0590:
					num = 31;
					break;
					IL_02f8:
					num = 19;
					break;
					IL_0294:
					num = 25;
					break;
					IL_07e6:
					num = 46;
					break;
				}
			}
		}
	}
}
