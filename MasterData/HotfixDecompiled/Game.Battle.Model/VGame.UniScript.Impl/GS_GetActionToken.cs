namespace VGame.UniScript.Impl
{
	[Name("获得行动Token", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/通用")]
	[Game.Base.UniScript.CanvasCore.Design.Description("给target所在队伍的主角增加num个行动Token(ApTk)；不传target则默认给Owner的队伍。", "")]
	[MemoryPackable(GenerateType.Object)]
	public class GS_GetActionToken : AGlobalScriptBase, IMemoryPackable<GS_GetActionToken>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class GS_GetActionTokenFormatter : MemoryPackFormatter<GS_GetActionToken>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_GetActionToken value)
			{
				GS_GetActionToken.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref GS_GetActionToken value)
			{
				GS_GetActionToken.Deserialize(ref reader, ref value);
			}
		}

		[NonSerialized]
		public ValueInput<Entity> target;

		[NonSerialized]
		public ValueInput<int> num;

		[NonSerialized]
		public FlowOutput output;

		static GS_GetActionToken()
		{
			GS_GetActionToken.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2099_default;
			__obf_state_2099_5:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_2099_3;
				}
				return;
			__obf_state_2099_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_GetActionToken>)(new GS_GetActionTokenFormatter()));
				goto IL_0098;
			__obf_state_2099_2:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_GetActionToken[]>())
				{
					goto __obf_state_2099_1;
				}
				goto IL_008d;
			__obf_state_2099_default:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_GetActionToken>())
				{
					goto __obf_state_2099_4;
				}
				goto IL_0098;
			__obf_state_2099_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_GetActionToken[]>)(new ArrayFormatter<GS_GetActionToken>()));
				goto IL_008d;
			__obf_state_2099_3:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
					return;
				}
			IL_0098:
				goto __obf_state_2099_2;
			IL_008d:
				goto __obf_state_2099_5;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_GetActionToken? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref GS_GetActionToken? value)
		{
			int num = 26;
			Dictionary<string, object> inputPortValues = default;
			byte b = default;
			int iD = default;
			int num3 = default;
			int num2 = default;
			byte b2 = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			while (true)
			{
				switch (num)
				{
				case 39:
					value._inputPortValues = inputPortValues;
					goto IL_05e7;
				case 23:
					value._UID = uID;
					goto IL_03e7;
				case 38:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 32;
						break;
					}
					goto IL_0252;
				case 16:
					if (2 <= b)
					{
						num = 46;
						break;
					}
					goto IL_049c;
				case 17:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 27;
						break;
					}
					goto IL_0252;
				case 10:
					value._tag = text2;
					goto IL_039d;
				case 33:
					if (3 <= b)
					{
						num = 21;
						break;
					}
					goto IL_0438;
				case 52:
					num = ((value == null) ? 54 : 18);
					break;
				case 25:
					if (6 <= b)
					{
						num = 39;
						break;
					}
					goto IL_05e7;
				case 46:
					value._name = text;
					goto IL_049c;
				case 22:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 34;
						break;
					}
					goto IL_0252;
				case 51:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 38;
						break;
					}
					goto IL_0252;
				case 24:
					if (value != null)
					{
						goto IL_02d2;
					}
					goto IL_03cf;
				case 50:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 11;
						break;
					}
					goto IL_0252;
				case 15:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num3;
					return;
				case 5:
					if (4 <= b)
					{
						num = 10;
						break;
					}
					goto IL_039d;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 48;
						break;
					}
					num2 = ((!MemoryPackSerializer.release) ? 7 : 7);
					num = 7;
					break;
				case 4:
					if (7 <= b)
					{
						num = 1;
						break;
					}
					return;
				case 20:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 22;
						break;
					}
					goto IL_0252;
				case 12:
					value._ID = iD;
					goto IL_080e;
				case 32:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 55;
						break;
					}
					goto IL_0252;
				case 21:
					value._grouptag = grouptag;
					goto IL_0438;
				case 34:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					_ = 7;
					goto IL_0252;
				case 40:
					value._name = text;
					goto IL_01cf;
				case 27:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 20;
						break;
					}
					goto IL_0252;
				case 7:
					b2 = (byte)num2;
					num = ((b == b2) ? 52 : 19);
					break;
				case 43:
					value = new GS_GetActionToken();
					num = (MemoryPackSerializer.release ? 37 : 53);
					break;
				case 3:
					value.nodeIndex = num3;
					return;
				case 47:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = ExprUtility.Multiply((-1691519837), (0));
					inputPortValues = null;
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_01db;
				case 55:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 29;
						break;
					}
					goto IL_0252;
				case 13:
					if (6 <= b)
					{
						num = 8;
						break;
					}
					goto IL_0300;
				case 53:
					if ((1) <= b)
					{
						num = 23;
						break;
					}
					goto IL_03e7;
				case 28:
					if (7 <= b)
					{
						num = 3;
						break;
					}
					return;
				case 8:
					value._inputPortValues = inputPortValues;
					goto IL_0300;
				case 30:
					value._grouptag = grouptag;
					goto IL_01fd;
				case 35:
					value._ID = iD;
					goto IL_0462;
				case 31:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num3 = value.nodeIndex;
					goto IL_01db;
				case 18:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num3 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					goto IL_02d2;
				case 41:
					if (5 <= b)
					{
						num = 35;
						break;
					}
					goto IL_0462;
				case 54:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					goto IL_03cf;
				case 37:
					if ((1) <= b)
					{
						num = 45;
						break;
					}
					goto IL_03c3;
				case 6:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 51;
						break;
					}
					goto IL_0252;
				case 36:
					if (3 <= b)
					{
						num = 30;
						break;
					}
					goto IL_01fd;
				case 0:
					if (5 <= b)
					{
						num = 12;
						break;
					}
					goto IL_080e;
				case 1:
					value.nodeIndex = num3;
					return;
				case 19:
					num = ((b <= b2) ? 44 : 2);
					break;
				case 42:
					value._tag = text2;
					goto IL_081a;
				case 44:
					num = ((value != null) ? 31 : 47);
					break;
				case 45:
					value._UID = uID;
					goto IL_03c3;
				case 29:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					if (b != 7)
					{
					}
					goto IL_0252;
				case 11:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 17;
						break;
					}
					goto IL_0252;
				case 9:
					if (2 <= b)
					{
						num = 40;
						break;
					}
					goto IL_01cf;
				case 14:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 42;
						break;
					}
					goto IL_081a;
				case 2:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(GS_GetActionToken)), ((b2)), ((b)));
					return;
				case 49:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 6;
						break;
					}
					goto IL_0252;
				case 48:
					{
						value = null;
						return;
					}
					IL_0252:
					num = 24;
					break;
					IL_0438:
					num = 5;
					break;
					IL_081a:
					num = 0;
					break;
					IL_039d:
					num = 41;
					break;
					IL_03e7:
					num = 16;
					break;
					IL_03c3:
					num = 9;
					break;
					IL_0462:
					num = 13;
					break;
					IL_01fd:
					num = 14;
					break;
					IL_02d2:
					num = 15;
					break;
					IL_0300:
					num = 28;
					break;
					IL_03cf:
					num = 43;
					break;
					IL_01db:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 50 : 49);
						break;
					}
					goto IL_0252;
					IL_049c:
					num = 36;
					break;
					IL_01cf:
					num = 33;
					break;
					IL_05e7:
					num = 4;
					break;
					IL_080e:
					num = 25;
					break;
				}
			}
		}
	}
}
