namespace VGame.UniScript.Impl
{
	[Name("获取敌方队伍主控", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/脚本")]
	[Game.Base.UniScript.CanvasCore.Design.Description("获取Owner敌方队伍当前的主控成员。", "")]
	[MemoryPackable(GenerateType.Object)]
	public class TS_GetOtherTeamMainMember : ATargetScriptBase, IMemoryPackable<TS_GetOtherTeamMainMember>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class TS_GetOtherTeamMainMemberFormatter : MemoryPackFormatter<TS_GetOtherTeamMainMember>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TS_GetOtherTeamMainMember value)
			{
				TS_GetOtherTeamMainMember.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref TS_GetOtherTeamMainMember value)
			{
				TS_GetOtherTeamMainMember.Deserialize(ref reader, ref value);
			}
		}

		static TS_GetOtherTeamMainMember()
		{
			TS_GetOtherTeamMainMember.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2232_default;
			__obf_state_2232_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_2232_default:
				if (!MemoryPackFormatterProvider.IsRegistered<TS_GetOtherTeamMainMember>())
				{
					goto __obf_state_2232_2;
				}
				goto IL_0048;
			__obf_state_2232_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<TS_GetOtherTeamMainMember[]>)(new ArrayFormatter<TS_GetOtherTeamMainMember>()));
				goto IL_00ac;
			__obf_state_2232_4:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_2232_1;
				}
				return;
			__obf_state_2232_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<TS_GetOtherTeamMainMember>)(new TS_GetOtherTeamMainMemberFormatter()));
				goto IL_0048;
			__obf_state_2232_5:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<TS_GetOtherTeamMainMember[]>())
					{
						goto __obf_state_2232_3;
					}
					goto IL_00ac;
				}
			IL_0048:
				goto __obf_state_2232_5;
			IL_00ac:
				goto __obf_state_2232_4;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TS_GetOtherTeamMainMember? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref TS_GetOtherTeamMainMember? value)
		{
			int num = 50;
			Dictionary<string, object> inputPortValues = default;
			byte b = default;
			byte b2 = default;
			int iD = default;
			int num2 = default;
			int num3 = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			while (true)
			{
				switch (num)
				{
				case 42:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 33;
						break;
					}
					goto IL_077f;
				case 48:
					value._UID = uID;
					goto IL_0446;
				case 34:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 41;
						break;
					}
					goto IL_077f;
				case 36:
					num = ((b > b2) ? 29 : 31);
					break;
				case 44:
					value = null;
					return;
				case 53:
					if (6 <= b)
					{
						num = 14;
						break;
					}
					goto IL_073f;
				case 46:
					num = ((value != null) ? 8 : 32);
					break;
				case 0:
					value._UID = uID;
					goto IL_0227;
				case 55:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					goto IL_0233;
				case 5:
					if (7 <= b)
					{
						num = 6;
						break;
					}
					return;
				case 29:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(TS_GetOtherTeamMainMember)), ((b2)), ((b)));
					return;
				case 26:
					if (5 <= b)
					{
						num = 12;
						break;
					}
					goto IL_03cd;
				case 27:
					if (3 <= b)
					{
						num = 49;
						break;
					}
					goto IL_07f2;
				case 20:
					value._name = text;
					goto IL_0556;
				case 12:
					value._ID = iD;
					goto IL_03cd;
				case 40:
					if (7 <= b)
					{
						num = 45;
						break;
					}
					return;
				case 51:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 16;
						break;
					}
					goto IL_077f;
				case 37:
					if (6 <= b)
					{
						num = 52;
						break;
					}
					goto IL_06c5;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 44;
						break;
					}
					num3 = (MemoryPackSerializer.release ? 7 : 7);
					num = 15;
					break;
				case 22:
					if (2 <= b)
					{
						num = 10;
						break;
					}
					goto IL_027e;
				case 52:
					value._inputPortValues = inputPortValues;
					goto IL_06c5;
				case 49:
					value._grouptag = grouptag;
					goto IL_07f2;
				case 1:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = ExprUtility.Multiply((-1691519837), (0));
					inputPortValues = null;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0233;
				case 35:
					value._tag = text2;
					goto IL_0452;
				case 18:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 42;
						break;
					}
					goto IL_077f;
				case 17:
					value._grouptag = grouptag;
					goto IL_0422;
				case 38:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 9;
						break;
					}
					goto IL_077f;
				case 13:
					if (value != null)
					{
						goto IL_0352;
					}
					goto IL_043a;
				case 39:
					value._ID = iD;
					goto IL_071a;
				case 6:
					value.nodeIndex = num2;
					return;
				case 47:
					if (4 <= b)
					{
						num = 54;
						break;
					}
					goto IL_0873;
				case 25:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 18;
						break;
					}
					goto IL_077f;
				case 7:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num2;
					return;
				case 30:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 51;
						break;
					}
					goto IL_077f;
				case 11:
					if ((1) <= b)
					{
						num = 0;
						break;
					}
					goto IL_0227;
				case 2:
					value = new TS_GetOtherTeamMainMember();
					num = (MemoryPackSerializer.release ? 19 : 11);
					break;
				case 23:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 35;
						break;
					}
					goto IL_0452;
				case 54:
					value._tag = text2;
					goto IL_0873;
				case 14:
					value._inputPortValues = inputPortValues;
					goto IL_073f;
				case 32:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_043a;
				case 4:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 38;
						break;
					}
					goto IL_077f;
				case 15:
					b2 = (byte)num3;
					num = ((b != b2) ? 36 : 46);
					break;
				case 9:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 24;
						break;
					}
					goto IL_077f;
				case 43:
					if (2 <= b)
					{
						num = 20;
						break;
					}
					goto IL_0556;
				case 31:
					num = ((value != null) ? 55 : 1);
					break;
				case 10:
					value._name = text;
					goto IL_027e;
				case 3:
					if (5 <= b)
					{
						num = 39;
						break;
					}
					goto IL_071a;
				case 28:
					if (3 <= b)
					{
						num = 17;
						break;
					}
					goto IL_0422;
				case 21:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 25;
						break;
					}
					goto IL_077f;
				case 19:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 48;
						break;
					}
					goto IL_0446;
				case 24:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 30;
						break;
					}
					goto IL_077f;
				case 16:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					_ = 7;
					goto IL_077f;
				case 45:
					value.nodeIndex = num2;
					return;
				case 41:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 21;
						break;
					}
					goto IL_077f;
				case 8:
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
					goto IL_0352;
				case 33:
					{
						((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
						if (b != 7)
						{
						}
						goto IL_077f;
					}
					IL_06c5:
					num = 5;
					break;
					IL_077f:
					num = 13;
					break;
					IL_0556:
					num = 27;
					break;
					IL_07f2:
					num = 47;
					break;
					IL_073f:
					num = 40;
					break;
					IL_03cd:
					num = 37;
					break;
					IL_0873:
					num = 26;
					break;
					IL_071a:
					num = 53;
					break;
					IL_0352:
					num = 7;
					break;
					IL_043a:
					num = 2;
					break;
					IL_0422:
					num = 23;
					break;
					IL_0233:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 4 : 34);
						break;
					}
					goto IL_077f;
					IL_0452:
					num = 3;
					break;
					IL_027e:
					num = 28;
					break;
					IL_0446:
					num = 43;
					break;
					IL_0227:
					num = 22;
					break;
				}
			}
		}
	}
}
