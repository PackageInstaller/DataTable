namespace VGame.UniScript.Impl
{
	[Name("获取换人相关角色", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/脚本")]
	[Game.Base.UniScript.CanvasCore.Design.Description("获取Owner队伍在换人时的相关角色：当前主控、被换下的旧成员、被换上的新成员。", "")]
	[MemoryPackable(GenerateType.Object)]
	public class TS_GetTeamChangeMember : ATargetScriptBase, IMemoryPackable<TS_GetTeamChangeMember>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class TS_GetTeamChangeMemberFormatter : MemoryPackFormatter<TS_GetTeamChangeMember>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TS_GetTeamChangeMember value)
			{
				TS_GetTeamChangeMember.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref TS_GetTeamChangeMember value)
			{
				TS_GetTeamChangeMember.Deserialize(ref reader, ref value);
			}
		}

		static TS_GetTeamChangeMember()
		{
			TS_GetTeamChangeMember.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2239_default;
			__obf_state_2239_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_2239_0:
				if (!MemoryPackFormatterProvider.IsRegistered<TS_GetTeamChangeMember[]>())
				{
					goto __obf_state_2239_5;
				}
				goto IL_0069;
			__obf_state_2239_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<TS_GetTeamChangeMember>)(new TS_GetTeamChangeMemberFormatter()));
				goto IL_003a;
			__obf_state_2239_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<TS_GetTeamChangeMember[]>)(new ArrayFormatter<TS_GetTeamChangeMember>()));
				goto IL_0069;
			__obf_state_2239_4:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_2239_1;
				}
				return;
			__obf_state_2239_default:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<TS_GetTeamChangeMember>())
					{
						goto __obf_state_2239_2;
					}
					goto IL_003a;
				}
			IL_0069:
				goto __obf_state_2239_4;
			IL_003a:
				goto __obf_state_2239_0;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TS_GetTeamChangeMember? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref TS_GetTeamChangeMember? value)
		{
			int num = 51;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
			int num2 = default;
			byte b = default;
			int num3 = default;
			byte b2 = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			while (true)
			{
				switch (num)
				{
				case 43:
					value._tag = text2;
					goto IL_0556;
				case 0:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					goto IL_0888;
				case 18:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 35;
						break;
					}
					goto IL_029f;
				case 6:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_0142;
				case 9:
					if (4 <= b)
					{
						num = 43;
						break;
					}
					goto IL_0556;
				case 24:
					value._name = text;
					goto IL_03be;
				case 32:
					if (7 <= b)
					{
						num = 4;
						break;
					}
					return;
				case 40:
					value._ID = iD;
					goto IL_06cd;
				case 49:
					if (4 <= b)
					{
						num = 27;
						break;
					}
					goto IL_014e;
				case 50:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 18;
						break;
					}
					goto IL_029f;
				case 44:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 41;
						break;
					}
					goto IL_029f;
				case 35:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 13;
						break;
					}
					goto IL_029f;
				case 10:
					value._UID = uID;
					goto IL_061e;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num3 = ((!MemoryPackSerializer.release) ? 7 : 7);
						num = 33;
					}
					else
					{
						num = 25;
					}
					break;
				case 3:
					value.nodeIndex = num2;
					return;
				case 38:
					value._grouptag = grouptag;
					goto IL_0597;
				case 19:
					if (7 <= b)
					{
						num = 3;
						break;
					}
					return;
				case 37:
					if (6 <= b)
					{
						num = 5;
						break;
					}
					goto IL_0505;
				case 2:
					if (2 <= b)
					{
						num = 48;
						break;
					}
					goto IL_015a;
				case 30:
					value = new TS_GetTeamChangeMember();
					num = (MemoryPackSerializer.release ? 1 : 29);
					break;
				case 29:
					if ((1) <= b)
					{
						num = 28;
						break;
					}
					goto IL_01df;
				case 52:
					if (5 <= b)
					{
						num = 40;
						break;
					}
					goto IL_06cd;
				case 14:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 12;
						break;
					}
					goto IL_029f;
				case 47:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					_ = 7;
					goto IL_029f;
				case 7:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num2;
					return;
				case 36:
					value._ID = iD;
					goto IL_0562;
				case 13:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 11;
						break;
					}
					goto IL_029f;
				case 28:
					value._UID = uID;
					goto IL_01df;
				case 27:
					value._tag = text2;
					goto IL_014e;
				case 16:
					num = ((value != null) ? 20 : 6);
					break;
				case 26:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					inputPortValues = null;
					num2 = 0;
					goto IL_0888;
				case 25:
					value = null;
					return;
				case 42:
					if (3 <= b)
					{
						num = 38;
						break;
					}
					goto IL_0597;
				case 5:
					value._inputPortValues = inputPortValues;
					goto IL_0505;
				case 8:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 47;
						break;
					}
					goto IL_029f;
				case 48:
					value._name = text;
					goto IL_015a;
				case 45:
					num = ((value != null) ? 0 : 26);
					break;
				case 23:
					if (6 <= b)
					{
						num = 53;
						break;
					}
					goto IL_064f;
				case 34:
					if (5 <= b)
					{
						num = 36;
						break;
					}
					goto IL_0562;
				case 54:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(TS_GetTeamChangeMember)), ((b2)), ((b)));
					return;
				case 11:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 8;
						break;
					}
					goto IL_029f;
				case 41:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 14;
						break;
					}
					goto IL_029f;
				case 17:
					if (2 <= b)
					{
						num = 24;
						break;
					}
					goto IL_03be;
				case 4:
					value.nodeIndex = num2;
					return;
				case 22:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 44;
						break;
					}
					goto IL_029f;
				case 53:
					value._inputPortValues = inputPortValues;
					goto IL_064f;
				case 21:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 22;
						break;
					}
					goto IL_029f;
				case 46:
					if (3 <= b)
					{
						num = 55;
						break;
					}
					goto IL_04f9;
				case 39:
					num = ((b <= b2) ? 45 : 54);
					break;
				case 31:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 21;
						break;
					}
					goto IL_029f;
				case 33:
					b2 = (byte)num3;
					num = ((b != b2) ? 39 : 16);
					break;
				case 1:
					if ((1) <= b)
					{
						num = 10;
						break;
					}
					goto IL_061e;
				case 15:
					if (value == null)
					{
						goto IL_0142;
					}
					goto IL_04ed;
				case 12:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 7)
					{
					}
					goto IL_029f;
				case 55:
					value._grouptag = grouptag;
					goto IL_04f9;
				case 20:
					{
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
						goto IL_04ed;
					}
					IL_04ed:
					num = 7;
					break;
					IL_029f:
					num = 15;
					break;
					IL_0505:
					num = 19;
					break;
					IL_0597:
					num = 9;
					break;
					IL_04f9:
					num = 49;
					break;
					IL_03be:
					num = 42;
					break;
					IL_0142:
					num = 30;
					break;
					IL_064f:
					num = 32;
					break;
					IL_061e:
					num = 17;
					break;
					IL_0556:
					num = 34;
					break;
					IL_0562:
					num = 37;
					break;
					IL_0888:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 50 : 31);
						break;
					}
					goto IL_029f;
					IL_014e:
					num = 52;
					break;
					IL_01df:
					num = 2;
					break;
					IL_06cd:
					num = 23;
					break;
					IL_015a:
					num = 46;
					break;
				}
			}
		}
	}
}
