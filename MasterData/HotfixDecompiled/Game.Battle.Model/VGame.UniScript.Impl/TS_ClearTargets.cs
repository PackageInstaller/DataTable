namespace VGame.UniScript.Impl
{
	[Name("清空目标", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/脚本")]
	[Game.Base.UniScript.CanvasCore.Design.Description("清空Owner记录的攻击目标/格挡目标/假攻击目标/跳字等信息，具体清空哪些由勾选决定。（已废弃）", "")]
	[MemoryPackable(GenerateType.Object)]
	[Obsolete]
	public class TS_ClearTargets : ATargetScriptBase, IMemoryPackable<TS_ClearTargets>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class TS_ClearTargetsFormatter : MemoryPackFormatter<TS_ClearTargets>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TS_ClearTargets value)
			{
				TS_ClearTargets.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref TS_ClearTargets value)
			{
				TS_ClearTargets.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("clearAttackedTargets")]
		[MemoryPackOrder(0)]
		public bool clearAttackedTargets;

		[fsSerializeAs("clearParryAttackedTargets")]
		[MemoryPackOrder(1)]
		public bool clearParryAttackedTargets;

		[fsSerializeAs("cfat")]
		[MemoryPackOrder(2)]
		public bool clearFakeAttackedTargets;

		[fsSerializeAs("cjt")]
		[MemoryPackOrder(3)]
		public bool clearJumpText;

		[fsSerializeAs("cjts")]
		[MemoryPackOrder(4)]
		public bool clearJumpTextScale;

		static TS_ClearTargets()
		{
			TS_ClearTargets.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2215_default;
			__obf_state_2215_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<TS_ClearTargets>)(new TS_ClearTargetsFormatter()));
				goto IL_009a;
			__obf_state_2215_3:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_2215_0;
				}
				return;
			__obf_state_2215_default:
				if (!MemoryPackFormatterProvider.IsRegistered<TS_ClearTargets>())
				{
					goto __obf_state_2215_5;
				}
				goto IL_009a;
			__obf_state_2215_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<TS_ClearTargets[]>)(new ArrayFormatter<TS_ClearTargets>()));
				goto IL_003f;
			__obf_state_2215_4:
				if (!MemoryPackFormatterProvider.IsRegistered<TS_ClearTargets[]>())
				{
					goto __obf_state_2215_1;
				}
				goto IL_003f;
			__obf_state_2215_0:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
					return;
				}
			IL_009a:
				goto __obf_state_2215_4;
			IL_003f:
				goto __obf_state_2215_3;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TS_ClearTargets? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte memberCount = (byte)(MemoryPackSerializer.release ? ExprUtility.Xor((-2121671537), (-2121671549)) : (12));
			writer.WriteObjectHeader(memberCount);
			writer.WriteString(value._UID);
			writer.WriteString(value._name);
			writer.WriteString(value._grouptag);
			writer.WriteString(value._tag);
			writer.WriteUnmanaged(in value._ID);
			writer.WriteValue(in value._inputPortValues);
			writer.WriteUnmanaged(in value.clearAttackedTargets, in value.clearParryAttackedTargets, in value.clearFakeAttackedTargets, in value.clearJumpText, in value.clearJumpTextScale, in value.nodeIndex);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref TS_ClearTargets? value)
		{
			int num = 87;
			byte b = default;
			int num2 = default;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
			bool flag5 = default;
			bool flag2 = default;
			bool flag = default;
			bool flag3 = default;
			bool flag4 = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			byte b2 = default;
			int num4 = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				case 4:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 6;
						break;
					}
					goto IL_0a48;
				case 28:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != (12))
					{
					}
					goto IL_0a48;
				case 51:
					if (11 <= b)
					{
						num = 66;
						break;
					}
					goto IL_0d30;
				case 40:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 58;
						break;
					}
					goto IL_0702;
				case 0:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					_ = 12;
					goto IL_0a48;
				case 37:
					if (5 <= b)
					{
						num = 44;
						break;
					}
					goto IL_0e7f;
				case 78:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 48;
						break;
					}
					goto IL_0a48;
				case 48:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 34;
						break;
					}
					goto IL_0a48;
				case 29:
					value._name = text;
					goto IL_0eda;
				case 7:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag5);
					if (b != ExprUtility.Add((-201418147), (201418157)))
					{
						num = 31;
						break;
					}
					goto IL_0a48;
				case 63:
					value.clearJumpText = flag5;
					goto IL_0472;
				case 75:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					inputPortValues = null;
					flag2 = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					flag3 = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					flag5 = (byte)(0) != 0;
					flag4 = (byte)(0) != 0;
					num2 = 0;
					goto IL_063d;
				case 84:
					value._inputPortValues = inputPortValues;
					goto IL_050d;
				case 72:
					if (4 <= b)
					{
						num = 30;
						break;
					}
					goto IL_09c0;
				case 34:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag2);
					if (b != 7)
					{
						num = 86;
						break;
					}
					goto IL_0a48;
				case 26:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 12;
						break;
					}
					goto IL_0a48;
				case 31:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag4);
					if (b != ExprUtility.Multiply((-1698596379), (-1555418321)))
					{
						num = 28;
						break;
					}
					goto IL_0a48;
				case 32:
					value.clearJumpText = flag5;
					goto IL_0de0;
				case 2:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					if (b != 8)
					{
						num = 3;
						break;
					}
					goto IL_0a48;
				case 5:
					num3 = 12;
					goto IL_0f54;
				case 82:
					if (5 <= b)
					{
						num = 79;
						break;
					}
					goto IL_0af6;
				case 64:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					flag2 = value.clearAttackedTargets;
					flag = value.clearParryAttackedTargets;
					flag3 = value.clearFakeAttackedTargets;
					flag5 = value.clearJumpText;
					flag4 = value.clearJumpTextScale;
					num2 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag2);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag3);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag5);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag4);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_0a3c;
				case 47:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag2);
					if (b != 7)
					{
						num = 2;
						break;
					}
					goto IL_0a48;
				case 16:
					value._tag = text2;
					goto IL_0974;
				case 18:
					value.clearFakeAttackedTargets = flag3;
					goto IL_07d6;
				case 62:
					value.clearAttackedTargets = flag2;
					goto IL_01b3;
				case 74:
					if (7 <= b)
					{
						num = 62;
						break;
					}
					goto IL_01b3;
				case 53:
					if (3 <= b)
					{
						num = 20;
						break;
					}
					goto IL_06ac;
				case 38:
					if (ExprUtility.Xor((-2121671537), (-2121671549)) <= b)
					{
						num = 8;
						break;
					}
					return;
				case 44:
					value._ID = iD;
					goto IL_0e7f;
				case 76:
					if (ExprUtility.Add((-201418147), (201418157)) <= b)
					{
						num = 63;
						break;
					}
					goto IL_0472;
				case 17:
					value = null;
					return;
				case 49:
					value.clearFakeAttackedTargets = flag3;
					goto IL_071a;
				case 59:
					value._inputPortValues = inputPortValues;
					goto IL_0662;
				case 79:
					value._ID = iD;
					goto IL_0af6;
				case 15:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, bool, bool, bool, bool, int>(out flag2, out flag, out flag3, out flag5, out flag4, out num2);
					goto IL_0b26;
				case 42:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 47;
						break;
					}
					goto IL_0a48;
				case 25:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag4);
					if (b != 11)
					{
						num = 0;
						break;
					}
					goto IL_0a48;
				case 11:
					num3 = 12;
					goto IL_0f54;
				case 22:
					if (ExprUtility.Xor((-2121671537), (-2121671549)) <= b)
					{
						num = 13;
						break;
					}
					return;
				case 43:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 73;
						break;
					}
					goto IL_06f6;
				case 55:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 69;
						break;
					}
					goto IL_0a48;
				case 39:
					if (10 <= b)
					{
						num = 32;
						break;
					}
					goto IL_0de0;
				case 69:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 4;
						break;
					}
					goto IL_0a48;
				case 67:
					if (value != null)
					{
						goto IL_0a3c;
					}
					goto IL_0b26;
				case 21:
					value = new TS_ClearTargets();
					num = ((!MemoryPackSerializer.release) ? 40 : 43);
					break;
				case 24:
					if (3 <= b)
					{
						num = 10;
						break;
					}
					goto IL_0f48;
				case 86:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					if (b != 8)
					{
						num = 41;
						break;
					}
					goto IL_0a48;
				case 58:
					value._UID = uID;
					goto IL_0702;
				case 71:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 42;
						break;
					}
					goto IL_0a48;
				case 61:
					if (8 <= b)
					{
						num = 27;
						break;
					}
					goto IL_0173;
				case 3:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag3);
					if (b != 9)
					{
						num = 54;
						break;
					}
					goto IL_0a48;
				case 70:
					if (7 <= b)
					{
						num = 14;
						break;
					}
					goto IL_0be9;
				case 33:
					if (8 <= b)
					{
						num = 36;
						break;
					}
					goto IL_0b0e;
				case 23:
					if (9 <= b)
					{
						num = 49;
						break;
					}
					goto IL_071a;
				case 9:
					b2 = (byte)num4;
					num = ((b != b2) ? 19 : 50);
					break;
				case 19:
					num = ((b > b2) ? 60 : 45);
					break;
				case 54:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag5);
					if (b != 10)
					{
						num = 25;
						break;
					}
					goto IL_0a48;
				case 73:
					value._UID = uID;
					goto IL_06f6;
				case 45:
					num = ((value != null) ? 77 : 75);
					break;
				case 6:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 71;
						break;
					}
					goto IL_0a48;
				case 20:
					value._grouptag = grouptag;
					goto IL_06ac;
				case 68:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 78;
						break;
					}
					goto IL_0a48;
				case 14:
					value.clearAttackedTargets = flag2;
					goto IL_0be9;
				case 52:
					if (2 <= b)
					{
						num = 57;
						break;
					}
					goto IL_0b1a;
				case 80:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 16;
						break;
					}
					goto IL_0974;
				case 1:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.clearAttackedTargets = flag2;
					value.clearParryAttackedTargets = flag;
					value.clearFakeAttackedTargets = flag3;
					value.clearJumpText = flag5;
					value.clearJumpTextScale = flag4;
					value.nodeIndex = num2;
					return;
				case 41:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag3);
					if (b != 9)
					{
						num = 7;
						break;
					}
					goto IL_0a48;
				case 57:
					value._name = text;
					goto IL_0b1a;
				case 60:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(TS_ClearTargets)), ((b2)), ((b)));
					return;
				case 8:
					value.nodeIndex = num2;
					return;
				case 85:
					if (6 <= b)
					{
						num = 59;
						break;
					}
					goto IL_0662;
				case 36:
					value.clearParryAttackedTargets = flag;
					goto IL_0b0e;
				case 13:
					value.nodeIndex = num2;
					return;
				case 77:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					flag2 = value.clearAttackedTargets;
					flag = value.clearParryAttackedTargets;
					flag3 = value.clearFakeAttackedTargets;
					flag5 = value.clearJumpText;
					flag4 = value.clearJumpTextScale;
					num2 = value.nodeIndex;
					goto IL_063d;
				case 30:
					value._tag = text2;
					goto IL_09c0;
				case 66:
					value.clearJumpTextScale = flag4;
					goto IL_0d30;
				case 35:
					value.clearJumpTextScale = flag4;
					goto IL_0acd;
				case 50:
					num = ((value != null) ? 64 : 15);
					break;
				case 65:
					if (2 <= b)
					{
						num = 29;
						break;
					}
					goto IL_0eda;
				case 12:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 46;
						break;
					}
					goto IL_0a48;
				case 46:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 68;
						break;
					}
					goto IL_0a48;
				case 83:
					if (9 <= b)
					{
						num = 18;
						break;
					}
					goto IL_07d6;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = (MemoryPackSerializer.release ? 5 : 11);
					}
					else
					{
						num = 17;
					}
					break;
				case 81:
					if (6 <= b)
					{
						num = 84;
						break;
					}
					goto IL_050d;
				case 56:
					if (11 <= b)
					{
						num = 35;
						break;
					}
					goto IL_0acd;
				case 10:
					value._grouptag = grouptag;
					goto IL_0f48;
				case 27:
					{
						value.clearParryAttackedTargets = flag;
						goto IL_0173;
					}
					IL_0eda:
					num = 53;
					break;
					IL_06ac:
					num = 72;
					break;
					IL_01b3:
					num = 33;
					break;
					IL_07d6:
					num = 76;
					break;
					IL_0974:
					num = 82;
					break;
					IL_0a48:
					num = 67;
					break;
					IL_0acd:
					num = 22;
					break;
					IL_0a3c:
					num = 1;
					break;
					IL_0b1a:
					num = 24;
					break;
					IL_0af6:
					num = 85;
					break;
					IL_0f54:
					num4 = num3;
					num = 9;
					break;
					IL_0d30:
					num = 38;
					break;
					IL_0de0:
					num = 51;
					break;
					IL_0b0e:
					num = 23;
					break;
					IL_0be9:
					num = 61;
					break;
					IL_0e7f:
					num = 81;
					break;
					IL_0173:
					num = 83;
					break;
					IL_09c0:
					num = 37;
					break;
					IL_0f48:
					num = 80;
					break;
					IL_050d:
					num = 70;
					break;
					IL_063d:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 55 : 26);
						break;
					}
					goto IL_0a48;
					IL_0702:
					num = 52;
					break;
					IL_06f6:
					num = 65;
					break;
					IL_0472:
					num = 56;
					break;
					IL_0b26:
					num = 21;
					break;
					IL_0662:
					num = 74;
					break;
					IL_071a:
					num = 39;
					break;
				}
			}
		}
	}
}
