namespace VGame.UniScript.Impl
{
	[Name("角色队伍位置", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/通用")]
	[Game.Base.UniScript.CanvasCore.Design.Description("判断owner在队伍中的位置(主/副2/副3)，走对应的Main/Chr2/Chr3流出口；owner不传则默认取自己。", "")]
	[MemoryPackable(GenerateType.Object)]
	public class GS_CharacterTeamPosition : AGlobalScriptBase, IMemoryPackable<GS_CharacterTeamPosition>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class GS_CharacterTeamPositionFormatter : MemoryPackFormatter<GS_CharacterTeamPosition>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_CharacterTeamPosition value)
			{
				GS_CharacterTeamPosition.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref GS_CharacterTeamPosition value)
			{
				GS_CharacterTeamPosition.Deserialize(ref reader, ref value);
			}
		}

		[NonSerialized]
		public ValueInput<Entity> owner;

		[NonSerialized]
		public FlowOutput outMain;

		[NonSerialized]
		public FlowOutput outChr2;

		[NonSerialized]
		public FlowOutput outChr3;

		static GS_CharacterTeamPosition()
		{
			GS_CharacterTeamPosition.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2078_default;
			__obf_state_2078_default:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_CharacterTeamPosition>())
				{
					goto __obf_state_2078_3;
				}
				goto IL_006b;
			__obf_state_2078_0:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_2078_4;
				}
				return;
			__obf_state_2078_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_CharacterTeamPosition[]>)(new ArrayFormatter<GS_CharacterTeamPosition>()));
				goto IL_0052;
			__obf_state_2078_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_CharacterTeamPosition>)(new GS_CharacterTeamPositionFormatter()));
				goto IL_006b;
			__obf_state_2078_1:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_CharacterTeamPosition[]>())
				{
					goto __obf_state_2078_2;
				}
				goto IL_0052;
			__obf_state_2078_4:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
					return;
				}
			IL_0052:
				goto __obf_state_2078_0;
			IL_006b:
				goto __obf_state_2078_1;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_CharacterTeamPosition? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref GS_CharacterTeamPosition? value)
		{
			int num = 27;
			byte b = default;
			byte b2 = default;
			int num3 = default;
			Dictionary<string, object> inputPortValues = default;
			string grouptag = default;
			int iD = default;
			int num2 = default;
			string uID = default;
			string text = default;
			string text2 = default;
			while (true)
			{
				switch (num)
				{
				case 42:
					if (6 <= b)
					{
						num = 46;
						break;
					}
					goto IL_03b6;
				case 38:
					num = ((value == null) ? 12 : 37);
					break;
				case 28:
					b2 = (byte)num3;
					num = ((b == b2) ? 54 : 29);
					break;
				case 22:
					value._grouptag = grouptag;
					goto IL_0468;
				case 35:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 3;
						break;
					}
					goto IL_056e;
				case 36:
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
					goto IL_0610;
				case 16:
					value._UID = uID;
					goto IL_045c;
				case 20:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 49;
						break;
					}
					goto IL_056e;
				case 26:
					value = null;
					return;
				case 44:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 31;
						break;
					}
					goto IL_056e;
				case 33:
					if (2 <= b)
					{
						num = 6;
						break;
					}
					goto IL_027b;
				case 21:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 30;
						break;
					}
					goto IL_056e;
				case 10:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num2;
					return;
				case 39:
					if (7 <= b)
					{
						num = 50;
						break;
					}
					return;
				case 49:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 53;
						break;
					}
					goto IL_056e;
				case 32:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 16;
						break;
					}
					goto IL_045c;
				case 46:
					value._inputPortValues = inputPortValues;
					goto IL_03b6;
				case 1:
					value = new GS_CharacterTeamPosition();
					num = ((!MemoryPackSerializer.release) ? 32 : 8);
					break;
				case 4:
					value._ID = iD;
					goto IL_0287;
				case 48:
					value._tag = text2;
					goto IL_0843;
				case 55:
					value._name = text;
					goto IL_034e;
				case 34:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 44;
						break;
					}
					goto IL_056e;
				case 30:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					_ = 7;
					goto IL_056e;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num3 = (MemoryPackSerializer.release ? 7 : 7);
						num = 28;
					}
					else
					{
						num = 26;
					}
					break;
				case 41:
					if (value != null)
					{
						goto IL_0610;
					}
					goto IL_0636;
				case 5:
					if (3 <= b)
					{
						num = 22;
						break;
					}
					goto IL_0468;
				case 9:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 48;
						break;
					}
					goto IL_0843;
				case 53:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 7;
						break;
					}
					goto IL_056e;
				case 25:
					if (5 <= b)
					{
						num = 4;
						break;
					}
					goto IL_0287;
				case 7:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 21;
						break;
					}
					goto IL_056e;
				case 19:
					if (7 <= b)
					{
						num = 13;
						break;
					}
					return;
				case 47:
					if (2 <= b)
					{
						num = 55;
						break;
					}
					goto IL_034e;
				case 52:
					value._UID = uID;
					goto IL_078e;
				case 8:
					if ((1) <= b)
					{
						num = 52;
						break;
					}
					goto IL_078e;
				case 14:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(GS_CharacterTeamPosition)), ((b2)), ((b)));
					return;
				case 15:
					value._inputPortValues = inputPortValues;
					goto IL_06b5;
				case 40:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 20;
						break;
					}
					goto IL_056e;
				case 24:
					if (5 <= b)
					{
						num = 2;
						break;
					}
					goto IL_053e;
				case 3:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 7)
					{
					}
					goto IL_056e;
				case 29:
					num = ((b <= b2) ? 38 : 14);
					break;
				case 2:
					value._ID = iD;
					goto IL_053e;
				case 12:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					inputPortValues = null;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0499;
				case 13:
					value.nodeIndex = num2;
					return;
				case 54:
					num = ((value != null) ? 36 : 23);
					break;
				case 43:
					if (6 <= b)
					{
						num = 15;
						break;
					}
					goto IL_06b5;
				case 11:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 45;
						break;
					}
					goto IL_056e;
				case 17:
					value._tag = text2;
					goto IL_010f;
				case 0:
					if (4 <= b)
					{
						num = 17;
						break;
					}
					goto IL_010f;
				case 6:
					value._name = text;
					goto IL_027b;
				case 37:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					goto IL_0499;
				case 51:
					if (3 <= b)
					{
						num = 18;
						break;
					}
					goto IL_0859;
				case 23:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_0636;
				case 45:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 34;
						break;
					}
					goto IL_056e;
				case 18:
					value._grouptag = grouptag;
					goto IL_0859;
				case 50:
					value.nodeIndex = num2;
					return;
				case 31:
					{
						((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
						if (b != 5)
						{
							num = 35;
							break;
						}
						goto IL_056e;
					}
					IL_034e:
					num = 5;
					break;
					IL_0843:
					num = 25;
					break;
					IL_0859:
					num = 0;
					break;
					IL_010f:
					num = 24;
					break;
					IL_0287:
					num = 42;
					break;
					IL_0610:
					num = 10;
					break;
					IL_0499:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 11 : 40);
						break;
					}
					goto IL_056e;
					IL_056e:
					num = 41;
					break;
					IL_053e:
					num = 43;
					break;
					IL_06b5:
					num = 39;
					break;
					IL_078e:
					num = 47;
					break;
					IL_0468:
					num = 9;
					break;
					IL_027b:
					num = 51;
					break;
					IL_0636:
					num = 1;
					break;
					IL_045c:
					num = 33;
					break;
					IL_03b6:
					num = 19;
					break;
				}
			}
		}
	}
}
