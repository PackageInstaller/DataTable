namespace VGame.UniScript.Impl
{
	[Name("获取当前回合攻击者", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/脚本")]
	[Game.Base.UniScript.CanvasCore.Design.Description("获取当前回合的攻击者Unit；如果处于Perform表演阶段则返回表演的攻击者。", "")]
	[MemoryPackable(GenerateType.Object)]
	public class GS_GetCurTurnAttacker : AGlobalScriptBase, IMemoryPackable<GS_GetCurTurnAttacker>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class GS_GetCurTurnAttackerFormatter : MemoryPackFormatter<GS_GetCurTurnAttacker>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_GetCurTurnAttacker value)
			{
				GS_GetCurTurnAttacker.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref GS_GetCurTurnAttacker value)
			{
				GS_GetCurTurnAttacker.Deserialize(ref reader, ref value);
			}
		}

		static GS_GetCurTurnAttacker()
		{
			GS_GetCurTurnAttacker.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2102_default;
			__obf_state_2102_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_GetCurTurnAttacker[]>)(new ArrayFormatter<GS_GetCurTurnAttacker>()));
				goto IL_0055;
			__obf_state_2102_4:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_2102_2;
				}
				return;
			__obf_state_2102_3:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_GetCurTurnAttacker[]>())
				{
					goto __obf_state_2102_5;
				}
				goto IL_0055;
			__obf_state_2102_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_2102_default:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_GetCurTurnAttacker>())
				{
					goto __obf_state_2102_0;
				}
				goto IL_005d;
			__obf_state_2102_0:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_GetCurTurnAttacker>)(new GS_GetCurTurnAttackerFormatter()));
					goto IL_005d;
				}
			IL_0055:
				goto __obf_state_2102_4;
			IL_005d:
				goto __obf_state_2102_3;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_GetCurTurnAttacker? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref GS_GetCurTurnAttacker? value)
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
				case 12:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 7)
					{
					}
					goto IL_034c;
				case 11:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_08f8;
				case 27:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(GS_GetCurTurnAttacker)), ((b2)), ((b)));
					return;
				case 22:
					num = ((value != null) ? 1 : 21);
					break;
				case 54:
					value._inputPortValues = inputPortValues;
					goto IL_06dc;
				case 28:
					value.nodeIndex = num2;
					return;
				case 3:
					if (7 <= b)
					{
						num = 28;
						break;
					}
					return;
				case 47:
					value._grouptag = grouptag;
					goto IL_06c2;
				case 33:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 7;
						break;
					}
					goto IL_034c;
				case 55:
					num = ((b <= b2) ? 22 : 27);
					break;
				case 43:
					value = null;
					return;
				case 24:
					if (3 <= b)
					{
						num = 50;
						break;
					}
					goto IL_0512;
				case 38:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 18;
						break;
					}
					goto IL_034c;
				case 16:
					value._inputPortValues = inputPortValues;
					goto IL_0904;
				case 30:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 49;
						break;
					}
					goto IL_034c;
				case 26:
					value._tag = text;
					goto IL_051e;
				case 25:
					if (2 <= b)
					{
						num = 2;
						break;
					}
					goto IL_0825;
				case 15:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 12;
						break;
					}
					goto IL_034c;
				case 1:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					goto IL_0635;
				case 13:
					value._UID = uID;
					goto IL_01ab;
				case 19:
					value._name = text2;
					goto IL_07af;
				case 37:
					if (6 <= b)
					{
						num = 54;
						break;
					}
					goto IL_06dc;
				case 17:
					if (5 <= b)
					{
						num = 48;
						break;
					}
					goto IL_0358;
				case 41:
					if ((1) <= b)
					{
						num = 13;
						break;
					}
					goto IL_01ab;
				case 2:
					value._name = text2;
					goto IL_0825;
				case 42:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 0;
						break;
					}
					goto IL_034c;
				case 52:
					b2 = (byte)num3;
					num = ((b != b2) ? 55 : 36);
					break;
				case 50:
					value._grouptag = grouptag;
					goto IL_0512;
				case 29:
					if (5 <= b)
					{
						num = 35;
						break;
					}
					goto IL_05e8;
				case 10:
					if (6 <= b)
					{
						num = 16;
						break;
					}
					goto IL_0904;
				case 35:
					value._ID = iD;
					goto IL_05e8;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 43;
						break;
					}
					num3 = (MemoryPackSerializer.release ? 7 : 7);
					num = 52;
					break;
				case 21:
					uID = null;
					text2 = null;
					grouptag = null;
					text = null;
					iD = 0;
					inputPortValues = null;
					num2 = 0;
					goto IL_0635;
				case 51:
					value = new GS_GetCurTurnAttacker();
					num = (MemoryPackSerializer.release ? 41 : 31);
					break;
				case 23:
					if (3 <= b)
					{
						num = 47;
						break;
					}
					goto IL_06c2;
				case 53:
					value.nodeIndex = num2;
					return;
				case 34:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 42;
						break;
					}
					goto IL_034c;
				case 45:
					if (7 <= b)
					{
						num = 53;
						break;
					}
					return;
				case 18:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 33;
						break;
					}
					goto IL_034c;
				case 0:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 30;
						break;
					}
					goto IL_034c;
				case 5:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 34;
						break;
					}
					goto IL_034c;
				case 46:
					value._tag = text;
					goto IL_00f3;
				case 31:
					if ((1) <= b)
					{
						num = 6;
						break;
					}
					goto IL_05dc;
				case 36:
					num = ((value == null) ? 11 : 4);
					break;
				case 4:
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
					goto IL_037e;
				case 32:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					_ = 7;
					goto IL_034c;
				case 20:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 15;
						break;
					}
					goto IL_034c;
				case 14:
					if (2 <= b)
					{
						num = 19;
						break;
					}
					goto IL_07af;
				case 49:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 32;
						break;
					}
					goto IL_034c;
				case 44:
					if (4 <= b)
					{
						num = 26;
						break;
					}
					goto IL_051e;
				case 6:
					value._UID = uID;
					goto IL_05dc;
				case 8:
					value._UID = uID;
					value._name = text2;
					value._grouptag = grouptag;
					value._tag = text;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num2;
					return;
				case 40:
					if (4 <= b)
					{
						num = 46;
						break;
					}
					goto IL_00f3;
				case 48:
					value._ID = iD;
					goto IL_0358;
				case 39:
					if (value != null)
					{
						goto IL_037e;
					}
					goto IL_08f8;
				case 7:
					{
						text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
						if (b != ExprUtility.Add((2018297415), (-2018297411)))
						{
							num = 20;
							break;
						}
						goto IL_034c;
					}
					IL_01ab:
					num = 14;
					break;
					IL_0635:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 5 : 38);
						break;
					}
					goto IL_034c;
					IL_06c2:
					num = 40;
					break;
					IL_037e:
					num = 8;
					break;
					IL_08f8:
					num = 51;
					break;
					IL_05dc:
					num = 25;
					break;
					IL_00f3:
					num = 17;
					break;
					IL_0825:
					num = 24;
					break;
					IL_051e:
					num = 29;
					break;
					IL_06dc:
					num = 3;
					break;
					IL_0904:
					num = 45;
					break;
					IL_0512:
					num = 44;
					break;
					IL_05e8:
					num = 37;
					break;
					IL_034c:
					num = 39;
					break;
					IL_0358:
					num = 10;
					break;
					IL_07af:
					num = 23;
					break;
				}
			}
		}
	}
}
