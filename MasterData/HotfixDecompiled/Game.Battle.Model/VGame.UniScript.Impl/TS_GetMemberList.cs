namespace VGame.UniScript.Impl
{
	[Name("获取角色列表", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/脚本")]
	[Game.Base.UniScript.CanvasCore.Design.Description("获取Owner所在队伍的成员，输出完整成员列表、当前主控成员以及第2、3号位成员。", "")]
	[MemoryPackable(GenerateType.Object)]
	public class TS_GetMemberList : ATargetScriptBase, IMemoryPackable<TS_GetMemberList>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class TS_GetMemberListFormatter : MemoryPackFormatter<TS_GetMemberList>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TS_GetMemberList value)
			{
				TS_GetMemberList.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref TS_GetMemberList value)
			{
				TS_GetMemberList.Deserialize(ref reader, ref value);
			}
		}

		static TS_GetMemberList()
		{
			TS_GetMemberList.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2228_default;
			__obf_state_2228_2:
				if (!MemoryPackFormatterProvider.IsRegistered<TS_GetMemberList[]>())
				{
					goto __obf_state_2228_4;
				}
				goto IL_003c;
			__obf_state_2228_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_2228_default:
				if (!MemoryPackFormatterProvider.IsRegistered<TS_GetMemberList>())
				{
					goto __obf_state_2228_3;
				}
				goto IL_0044;
			__obf_state_2228_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<TS_GetMemberList[]>)(new ArrayFormatter<TS_GetMemberList>()));
				goto IL_003c;
			__obf_state_2228_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<TS_GetMemberList>)(new TS_GetMemberListFormatter()));
				goto IL_0044;
			__obf_state_2228_1:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
					{
						goto __obf_state_2228_0;
					}
					return;
				}
			IL_003c:
				goto __obf_state_2228_1;
			IL_0044:
				goto __obf_state_2228_2;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TS_GetMemberList? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref TS_GetMemberList? value)
		{
			int num = 9;
			int num2 = default;
			byte b = default;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
			byte b2 = default;
			int num3 = default;
			string uID = default;
			string text2 = default;
			string grouptag = default;
			string text = default;
			while (true)
			{
				switch (num)
				{
				case 52:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 7)
					{
					}
					goto IL_00f3;
				case 12:
					value._UID = uID;
					goto IL_03d0;
				case 36:
					value._tag = text;
					goto IL_0443;
				case 34:
					if (7 <= b)
					{
						num = 15;
						break;
					}
					return;
				case 22:
					value._UID = uID;
					value._name = text2;
					value._grouptag = grouptag;
					value._tag = text;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num2;
					return;
				case 15:
					value.nodeIndex = num2;
					return;
				case 38:
					if (7 <= b)
					{
						num = 10;
						break;
					}
					return;
				case 54:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					_ = 7;
					goto IL_00f3;
				case 45:
					value._name = text2;
					goto IL_0472;
				case 50:
					b2 = (byte)num3;
					num = ((b != b2) ? 30 : 24);
					break;
				case 48:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 13;
						break;
					}
					goto IL_00f3;
				case 14:
					value._grouptag = grouptag;
					goto IL_048a;
				case 44:
					value._name = text2;
					goto IL_02f6;
				case 21:
					if ((1) <= b)
					{
						num = 27;
						break;
					}
					goto IL_0877;
				case 16:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 42;
						break;
					}
					goto IL_00f3;
				case 37:
					value._ID = iD;
					goto IL_0437;
				case 32:
					if (4 <= b)
					{
						num = 43;
						break;
					}
					goto IL_04ca;
				case 28:
					value._ID = iD;
					goto IL_01bd;
				case 2:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 46;
						break;
					}
					goto IL_00f3;
				case 20:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(TS_GetMemberList)), ((b2)), ((b)));
					return;
				case 42:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 5;
						break;
					}
					goto IL_00f3;
				case 43:
					value._tag = text;
					goto IL_04ca;
				case 55:
					num = ((value != null) ? 19 : 35);
					break;
				case 8:
					if (6 <= b)
					{
						num = 6;
						break;
					}
					goto IL_08ad;
				case 18:
					if (2 <= b)
					{
						num = 45;
						break;
					}
					goto IL_0472;
				case 23:
					if (6 <= b)
					{
						num = 17;
						break;
					}
					goto IL_01fb;
				case 39:
					if ((1) <= b)
					{
						num = 12;
						break;
					}
					goto IL_03d0;
				case 4:
					if (value != null)
					{
						goto IL_0775;
					}
					goto IL_08ed;
				case 40:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 0;
						break;
					}
					goto IL_00f3;
				case 6:
					value._inputPortValues = inputPortValues;
					goto IL_08ad;
				case 51:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_0775;
				case 25:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_08ed;
				case 49:
					value = null;
					return;
				case 31:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 40;
						break;
					}
					goto IL_00f3;
				case 3:
					if (2 <= b)
					{
						num = 44;
						break;
					}
					goto IL_02f6;
				case 1:
					if (4 <= b)
					{
						num = 36;
						break;
					}
					goto IL_0443;
				case 11:
					if (5 <= b)
					{
						num = 37;
						break;
					}
					goto IL_0437;
				case 0:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 48;
						break;
					}
					goto IL_00f3;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num3 = ((!MemoryPackSerializer.release) ? 7 : 7);
						num = 50;
					}
					else
					{
						num = 49;
					}
					break;
				case 27:
					value._UID = uID;
					goto IL_0877;
				case 10:
					value.nodeIndex = num2;
					return;
				case 35:
					uID = null;
					text2 = null;
					grouptag = null;
					text = null;
					iD = 0;
					inputPortValues = null;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_021f;
				case 5:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 52;
						break;
					}
					goto IL_00f3;
				case 41:
					if (3 <= b)
					{
						num = 47;
						break;
					}
					goto IL_0123;
				case 13:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 26;
						break;
					}
					goto IL_00f3;
				case 24:
					num = ((value != null) ? 51 : 25);
					break;
				case 46:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 16;
						break;
					}
					goto IL_00f3;
				case 19:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					goto IL_021f;
				case 33:
					value = new TS_GetMemberList();
					num = (MemoryPackSerializer.release ? 39 : 21);
					break;
				case 29:
					if (5 <= b)
					{
						num = 28;
						break;
					}
					goto IL_01bd;
				case 47:
					value._grouptag = grouptag;
					goto IL_0123;
				case 26:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 54;
						break;
					}
					goto IL_00f3;
				case 53:
					if (3 <= b)
					{
						num = 14;
						break;
					}
					goto IL_048a;
				case 17:
					value._inputPortValues = inputPortValues;
					goto IL_01fb;
				case 7:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 2;
						break;
					}
					goto IL_00f3;
				case 30:
					{
						num = ((b > b2) ? 20 : 55);
						break;
					}
					IL_01bd:
					num = 8;
					break;
					IL_04ca:
					num = 29;
					break;
					IL_0123:
					num = 32;
					break;
					IL_021f:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 7 : 31);
						break;
					}
					goto IL_00f3;
					IL_0437:
					num = 23;
					break;
					IL_00f3:
					num = 4;
					break;
					IL_02f6:
					num = 41;
					break;
					IL_0877:
					num = 3;
					break;
					IL_048a:
					num = 1;
					break;
					IL_0443:
					num = 11;
					break;
					IL_0775:
					num = 22;
					break;
					IL_08ed:
					num = 33;
					break;
					IL_03d0:
					num = 18;
					break;
					IL_01fb:
					num = 34;
					break;
					IL_0472:
					num = 53;
					break;
					IL_08ad:
					num = 38;
					break;
				}
			}
		}
	}
}
