namespace VGame.Battle.Model
{
	[Name("所有被动技创建完成", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("Events/Graph")]
	[GraphType(EGraphType.PassiveSkill)]
	[MemoryPackable(GenerateType.Object)]
	public class TG_IvokeAllPSkillFinish : EventNode, IMemoryPackable<TG_IvokeAllPSkillFinish>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class TG_IvokeAllPSkillFinishFormatter : MemoryPackFormatter<TG_IvokeAllPSkillFinish>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TG_IvokeAllPSkillFinish value)
			{
				TG_IvokeAllPSkillFinish.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref TG_IvokeAllPSkillFinish value)
			{
				TG_IvokeAllPSkillFinish.Deserialize(ref reader, ref value);
			}
		}

		[NonSerialized]
		public FlowOutput exec;

		static TG_IvokeAllPSkillFinish()
		{
			TG_IvokeAllPSkillFinish.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2419_default;
			__obf_state_2419_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_2419_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<TG_IvokeAllPSkillFinish[]>)(new ArrayFormatter<TG_IvokeAllPSkillFinish>()));
				goto IL_0074;
			__obf_state_2419_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<TG_IvokeAllPSkillFinish>)(new TG_IvokeAllPSkillFinishFormatter()));
				goto IL_007c;
			__obf_state_2419_4:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_2419_1;
				}
				return;
			__obf_state_2419_0:
				if (!MemoryPackFormatterProvider.IsRegistered<TG_IvokeAllPSkillFinish[]>())
				{
					goto __obf_state_2419_5;
				}
				goto IL_0074;
			__obf_state_2419_default:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<TG_IvokeAllPSkillFinish>())
					{
						goto __obf_state_2419_2;
					}
					goto IL_007c;
				}
			IL_0074:
				goto __obf_state_2419_4;
			IL_007c:
				goto __obf_state_2419_0;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TG_IvokeAllPSkillFinish? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref TG_IvokeAllPSkillFinish? value)
		{
			int num = 49;
			Dictionary<string, object> inputPortValues = default;
			byte b = default;
			int num2 = default;
			int num3 = default;
			int iD = default;
			byte b2 = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			while (true)
			{
				switch (num)
				{
				case 24:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 14;
						break;
					}
					goto IL_0694;
				case 32:
					if (3 <= b)
					{
						num = 27;
						break;
					}
					goto IL_035e;
				case 29:
					if (4 <= b)
					{
						num = 48;
						break;
					}
					goto IL_0869;
				case 35:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 20;
						break;
					}
					goto IL_0694;
				case 37:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 10;
						break;
					}
					goto IL_0694;
				case 52:
					value.nodeIndex = num2;
					return;
				case 6:
					value._UID = uID;
					goto IL_0484;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num3 = ((!MemoryPackSerializer.release) ? 7 : 7);
						num = 1;
					}
					else
					{
						num = 7;
					}
					break;
				case 39:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_085d;
				case 46:
					if (6 <= b)
					{
						num = 54;
						break;
					}
					goto IL_05b1;
				case 55:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 37;
						break;
					}
					goto IL_0694;
				case 3:
					if (3 <= b)
					{
						num = 30;
						break;
					}
					goto IL_0228;
				case 38:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 21;
						break;
					}
					goto IL_0694;
				case 30:
					value._grouptag = grouptag;
					goto IL_0228;
				case 45:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					_ = 7;
					goto IL_0694;
				case 10:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 35;
						break;
					}
					goto IL_0694;
				case 40:
					if (2 <= b)
					{
						num = 25;
						break;
					}
					goto IL_02ff;
				case 21:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 45;
						break;
					}
					goto IL_0694;
				case 9:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 41;
						break;
					}
					goto IL_0694;
				case 18:
					value._ID = iD;
					goto IL_08bf;
				case 36:
					num = ((value == null) ? 39 : 11);
					break;
				case 48:
					value._tag = text2;
					goto IL_0869;
				case 44:
					if ((1) <= b)
					{
						num = 6;
						break;
					}
					goto IL_0484;
				case 5:
					if (7 <= b)
					{
						num = 12;
						break;
					}
					return;
				case 31:
					if (value != null)
					{
						goto IL_0776;
					}
					goto IL_085d;
				case 17:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 8;
						break;
					}
					goto IL_0633;
				case 19:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = ExprUtility.Multiply((-1691519837), (0));
					inputPortValues = null;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_08d9;
				case 20:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 24;
						break;
					}
					goto IL_0694;
				case 8:
					value._UID = uID;
					goto IL_0633;
				case 15:
					if (2 <= b)
					{
						num = 28;
						break;
					}
					goto IL_0429;
				case 13:
					if (7 <= b)
					{
						num = 52;
						break;
					}
					return;
				case 33:
					value._tag = text2;
					goto IL_0875;
				case 26:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(TG_IvokeAllPSkillFinish)), ((b2)), ((b)));
					return;
				case 50:
					if (4 <= b)
					{
						num = 33;
						break;
					}
					goto IL_0875;
				case 34:
					num = ((b > b2) ? 26 : 43);
					break;
				case 25:
					value._name = text;
					goto IL_02ff;
				case 53:
					value._inputPortValues = inputPortValues;
					goto IL_0670;
				case 54:
					value._inputPortValues = inputPortValues;
					goto IL_05b1;
				case 14:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 7)
					{
					}
					goto IL_0694;
				case 27:
					value._grouptag = grouptag;
					goto IL_035e;
				case 7:
					value = null;
					return;
				case 41:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 4;
						break;
					}
					goto IL_0694;
				case 42:
					if (5 <= b)
					{
						num = 18;
						break;
					}
					goto IL_08bf;
				case 51:
					if (6 <= b)
					{
						num = 53;
						break;
					}
					goto IL_0670;
				case 1:
					b2 = (byte)num3;
					num = ((b == b2) ? 36 : 34);
					break;
				case 2:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 38;
						break;
					}
					goto IL_0694;
				case 4:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 2;
						break;
					}
					goto IL_0694;
				case 28:
					value._name = text;
					goto IL_0429;
				case 16:
					if (5 <= b)
					{
						num = 0;
						break;
					}
					goto IL_05c9;
				case 12:
					value.nodeIndex = num2;
					return;
				case 43:
					num = ((value != null) ? 47 : 19);
					break;
				case 23:
					value = new TG_IvokeAllPSkillFinish();
					num = (MemoryPackSerializer.release ? 44 : 17);
					break;
				case 11:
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
					goto IL_0776;
				case 47:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					goto IL_08d9;
				case 0:
					value._ID = iD;
					goto IL_05c9;
				case 22:
					{
						value._UID = uID;
						value._name = text;
						value._grouptag = grouptag;
						value._tag = text2;
						value._ID = iD;
						value._inputPortValues = inputPortValues;
						value.nodeIndex = num2;
						return;
					}
					IL_05c9:
					num = 46;
					break;
					IL_02ff:
					num = 3;
					break;
					IL_0484:
					num = 15;
					break;
					IL_0670:
					num = 5;
					break;
					IL_0228:
					num = 50;
					break;
					IL_0875:
					num = 42;
					break;
					IL_0694:
					num = 31;
					break;
					IL_0429:
					num = 32;
					break;
					IL_08d9:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 9 : 55);
						break;
					}
					goto IL_0694;
					IL_05b1:
					num = 13;
					break;
					IL_085d:
					num = 23;
					break;
					IL_0633:
					num = 40;
					break;
					IL_0776:
					num = 22;
					break;
					IL_035e:
					num = 29;
					break;
					IL_0869:
					num = 16;
					break;
					IL_08bf:
					num = 51;
					break;
				}
			}
		}
	}
}
