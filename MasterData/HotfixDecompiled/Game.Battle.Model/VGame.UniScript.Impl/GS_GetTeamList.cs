namespace VGame.UniScript.Impl
{
	[Name("获取队伍列表", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/脚本")]
	[Game.Base.UniScript.CanvasCore.Design.Description("获取战斗中所有队伍，输出TeamList全部列表以及Team1、Team2两个队伍。", "")]
	[MemoryPackable(GenerateType.Object)]
	public class GS_GetTeamList : AGlobalScriptBase, IMemoryPackable<GS_GetTeamList>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class GS_GetTeamListFormatter : MemoryPackFormatter<GS_GetTeamList>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_GetTeamList value)
			{
				GS_GetTeamList.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref GS_GetTeamList value)
			{
				GS_GetTeamList.Deserialize(ref reader, ref value);
			}
		}

		static GS_GetTeamList()
		{
			GS_GetTeamList.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2107_default;
			__obf_state_2107_4:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_GetTeamList[]>())
				{
					goto __obf_state_2107_1;
				}
				goto IL_0055;
			__obf_state_2107_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_2107_default:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_GetTeamList>())
				{
					goto __obf_state_2107_3;
				}
				goto IL_00a6;
			__obf_state_2107_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_GetTeamList>)(new GS_GetTeamListFormatter()));
				goto IL_00a6;
			__obf_state_2107_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_GetTeamList[]>)(new ArrayFormatter<GS_GetTeamList>()));
				goto IL_0055;
			__obf_state_2107_2:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
					{
						goto __obf_state_2107_0;
					}
					return;
				}
			IL_0055:
				goto __obf_state_2107_2;
			IL_00a6:
				goto __obf_state_2107_4;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_GetTeamList? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref GS_GetTeamList? value)
		{
			int num = 10;
			byte b = default;
			Dictionary<string, object> inputPortValues = default;
			int num3 = default;
			int num2 = default;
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
				case 46:
					if (2 <= b)
					{
						num = 24;
						break;
					}
					goto IL_08db;
				case 42:
					num = ((value != null) ? 31 : 21);
					break;
				case 38:
					if (4 <= b)
					{
						num = 27;
						break;
					}
					goto IL_0389;
				case 32:
					value._name = text;
					goto IL_0407;
				case 26:
					value._inputPortValues = inputPortValues;
					goto IL_08f2;
				case 7:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 9;
						break;
					}
					goto IL_0654;
				case 18:
					if (value != null)
					{
						goto IL_04ef;
					}
					goto IL_0856;
				case 8:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 23;
						break;
					}
					goto IL_0654;
				case 23:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 28;
						break;
					}
					goto IL_0654;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num3 = (MemoryPackSerializer.release ? 7 : 7);
						num = 49;
					}
					else
					{
						num = 41;
					}
					break;
				case 1:
					value._grouptag = grouptag;
					goto IL_03e3;
				case 12:
					value._UID = uID;
					goto IL_054d;
				case 36:
					if ((1) <= b)
					{
						num = 53;
						break;
					}
					goto IL_031c;
				case 37:
					if (6 <= b)
					{
						num = 4;
						break;
					}
					goto IL_03ae;
				case 53:
					value._UID = uID;
					goto IL_031c;
				case 16:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 7)
					{
					}
					goto IL_0654;
				case 25:
					if (6 <= b)
					{
						num = 26;
						break;
					}
					goto IL_08f2;
				case 3:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					goto IL_0328;
				case 9:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 52;
						break;
					}
					goto IL_0654;
				case 47:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 13;
						break;
					}
					goto IL_0654;
				case 19:
					if (4 <= b)
					{
						num = 5;
						break;
					}
					goto IL_046f;
				case 15:
					if ((1) <= b)
					{
						num = 12;
						break;
					}
					goto IL_054d;
				case 41:
					value = null;
					return;
				case 24:
					value._name = text;
					goto IL_08db;
				case 13:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 39;
						break;
					}
					goto IL_0654;
				case 0:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 30;
						break;
					}
					goto IL_0654;
				case 52:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 47;
						break;
					}
					goto IL_0654;
				case 20:
					value._ID = iD;
					goto IL_0936;
				case 55:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(GS_GetTeamList)), ((b2)), ((b)));
					return;
				case 51:
					if (3 <= b)
					{
						num = 1;
						break;
					}
					goto IL_03e3;
				case 33:
					if (2 <= b)
					{
						num = 32;
						break;
					}
					goto IL_0407;
				case 27:
					value._tag = text2;
					goto IL_0389;
				case 49:
					b2 = (byte)num3;
					num = ((b == b2) ? 42 : 35);
					break;
				case 22:
					value._grouptag = grouptag;
					goto IL_02d9;
				case 50:
					if (3 <= b)
					{
						num = 22;
						break;
					}
					goto IL_02d9;
				case 54:
					if (7 <= b)
					{
						num = 40;
						break;
					}
					return;
				case 21:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_0856;
				case 39:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					_ = 7;
					goto IL_0654;
				case 11:
					value.nodeIndex = num2;
					return;
				case 4:
					value._inputPortValues = inputPortValues;
					goto IL_03ae;
				case 35:
					num = ((b > b2) ? 55 : 29);
					break;
				case 29:
					num = ((value != null) ? 3 : 48);
					break;
				case 6:
					if (5 <= b)
					{
						num = 2;
						break;
					}
					goto IL_0198;
				case 28:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 43;
						break;
					}
					goto IL_0654;
				case 14:
					value = new GS_GetTeamList();
					num = ((!MemoryPackSerializer.release) ? 15 : 36);
					break;
				case 31:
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
					goto IL_04ef;
				case 44:
					if (5 <= b)
					{
						num = 20;
						break;
					}
					goto IL_0936;
				case 5:
					value._tag = text2;
					goto IL_046f;
				case 17:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 7;
						break;
					}
					goto IL_0654;
				case 48:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = ExprUtility.Multiply((-1691519837), (0));
					inputPortValues = null;
					num2 = 0;
					goto IL_0328;
				case 30:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 8;
						break;
					}
					goto IL_0654;
				case 2:
					value._ID = iD;
					goto IL_0198;
				case 43:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 16;
						break;
					}
					goto IL_0654;
				case 45:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num2;
					return;
				case 40:
					value.nodeIndex = num2;
					return;
				case 34:
					{
						if (7 <= b)
						{
							num = 11;
							break;
						}
						return;
					}
					IL_0654:
					num = 18;
					break;
					IL_03ae:
					num = 34;
					break;
					IL_0198:
					num = 37;
					break;
					IL_031c:
					num = 46;
					break;
					IL_054d:
					num = 33;
					break;
					IL_03e3:
					num = 19;
					break;
					IL_02d9:
					num = 38;
					break;
					IL_08f2:
					num = 54;
					break;
					IL_0936:
					num = 25;
					break;
					IL_08db:
					num = 51;
					break;
					IL_0407:
					num = 50;
					break;
					IL_0389:
					num = 6;
					break;
					IL_046f:
					num = 44;
					break;
					IL_0328:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 17 : 0);
						break;
					}
					goto IL_0654;
					IL_04ef:
					num = 45;
					break;
					IL_0856:
					num = 14;
					break;
				}
			}
		}
	}
}
