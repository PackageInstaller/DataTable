namespace VGame.UniScript.Impl
{
	[Name("打印双方队伍血量百分比", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/通用")]
	[Game.Base.UniScript.CanvasCore.Design.Description("向战斗日志输出Owner队伍和敌方队伍当前的血量百分比，用于调试。", "")]
	[MemoryPackable(GenerateType.Object)]
	public class GS_PrintTeamHpPercent : AGlobalScriptBase, IMemoryPackable<GS_PrintTeamHpPercent>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class GS_PrintTeamHpPercentFormatter : MemoryPackFormatter<GS_PrintTeamHpPercent>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_PrintTeamHpPercent value)
			{
				GS_PrintTeamHpPercent.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref GS_PrintTeamHpPercent value)
			{
				GS_PrintTeamHpPercent.Deserialize(ref reader, ref value);
			}
		}

		[NonSerialized]
		public FlowOutput output;

		static GS_PrintTeamHpPercent()
		{
			GS_PrintTeamHpPercent.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2135_default;
			__obf_state_2135_default:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_PrintTeamHpPercent>())
				{
					goto __obf_state_2135_4;
				}
				goto IL_004a;
			__obf_state_2135_3:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_2135_2;
				}
				return;
			__obf_state_2135_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_PrintTeamHpPercent[]>)(new ArrayFormatter<GS_PrintTeamHpPercent>()));
				goto IL_00a6;
			__obf_state_2135_5:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_PrintTeamHpPercent[]>())
				{
					goto __obf_state_2135_1;
				}
				goto IL_00a6;
			__obf_state_2135_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_2135_4:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_PrintTeamHpPercent>)(new GS_PrintTeamHpPercentFormatter()));
					goto IL_004a;
				}
			IL_00a6:
				goto __obf_state_2135_3;
			IL_004a:
				goto __obf_state_2135_5;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_PrintTeamHpPercent? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref GS_PrintTeamHpPercent? value)
		{
			int num = 46;
			byte b = default;
			int num3 = default;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
			byte b2 = default;
			int num2 = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (5 <= b)
					{
						num = 50;
						break;
					}
					goto IL_0526;
				case 22:
					value.nodeIndex = num3;
					return;
				case 39:
					value._tag = text2;
					goto IL_030c;
				case 19:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 13;
						break;
					}
					goto IL_0916;
				case 0:
					if (3 <= b)
					{
						num = 27;
						break;
					}
					goto IL_0335;
				case 53:
					if ((1) <= b)
					{
						num = 52;
						break;
					}
					goto IL_0469;
				case 3:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 39;
						break;
					}
					goto IL_030c;
				case 23:
					value.nodeIndex = num3;
					return;
				case 47:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					if (b != 7)
					{
					}
					goto IL_0916;
				case 43:
					value._inputPortValues = inputPortValues;
					goto IL_0785;
				case 32:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					inputPortValues = null;
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0791;
				case 49:
					value._name = text;
					goto IL_03c5;
				case 37:
					value._tag = text2;
					goto IL_0248;
				case 35:
					if (6 <= b)
					{
						num = 17;
						break;
					}
					goto IL_03f4;
				case 4:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 47;
						break;
					}
					goto IL_0916;
				case 12:
					if (6 <= b)
					{
						num = 43;
						break;
					}
					goto IL_0785;
				case 6:
					if (value == null)
					{
						goto IL_0299;
					}
					goto IL_058e;
				case 29:
					value._ID = iD;
					goto IL_051a;
				case 54:
					if (7 <= b)
					{
						num = 23;
						break;
					}
					return;
				case 13:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 34;
						break;
					}
					goto IL_0916;
				case 20:
					if (4 <= b)
					{
						num = 37;
						break;
					}
					goto IL_0248;
				case 18:
					if (2 <= b)
					{
						num = 49;
						break;
					}
					goto IL_03c5;
				case 44:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 11;
						break;
					}
					goto IL_0916;
				case 11:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 19;
						break;
					}
					goto IL_0916;
				case 21:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 9;
						break;
					}
					goto IL_0769;
				case 28:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 14;
						break;
					}
					goto IL_0916;
				case 30:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 25;
						break;
					}
					goto IL_0916;
				case 10:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					goto IL_0299;
				case 26:
					num = ((value == null) ? 10 : 8);
					break;
				case 2:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(GS_PrintTeamHpPercent)), ((b2)), ((b)));
					return;
				case 25:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 48;
						break;
					}
					goto IL_0916;
				case 40:
					num = ((value != null) ? 38 : 32);
					break;
				case 16:
					value._name = text;
					goto IL_0157;
				case 5:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num3;
					return;
				case 7:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 42;
						break;
					}
					goto IL_0916;
				case 24:
					num = ((b <= b2) ? 40 : 2);
					break;
				case 50:
					value._ID = iD;
					goto IL_0526;
				case 42:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 44;
						break;
					}
					goto IL_0916;
				case 9:
					value._UID = uID;
					goto IL_0769;
				case 45:
					value._grouptag = grouptag;
					goto IL_02b1;
				case 27:
					value._grouptag = grouptag;
					goto IL_0335;
				case 34:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					_ = 7;
					goto IL_0916;
				case 31:
					b2 = (byte)num2;
					num = ((b != b2) ? 24 : 26);
					break;
				case 38:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num3 = value.nodeIndex;
					goto IL_0791;
				case 55:
					if (3 <= b)
					{
						num = 45;
						break;
					}
					goto IL_02b1;
				case 51:
					value = null;
					return;
				case 15:
					if (7 <= b)
					{
						num = 22;
						break;
					}
					return;
				case 8:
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
					goto IL_058e;
				case 17:
					value._inputPortValues = inputPortValues;
					goto IL_03f4;
				case 36:
					if (5 <= b)
					{
						num = 29;
						break;
					}
					goto IL_051a;
				case 33:
					value = new GS_PrintTeamHpPercent();
					num = ((!MemoryPackSerializer.release) ? 53 : 21);
					break;
				case 52:
					value._UID = uID;
					goto IL_0469;
				case 41:
					if (2 <= b)
					{
						num = 16;
						break;
					}
					goto IL_0157;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 51;
						break;
					}
					num2 = ((!MemoryPackSerializer.release) ? 7 : 7);
					num = 31;
					break;
				case 14:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 30;
						break;
					}
					goto IL_0916;
				case 48:
					{
						((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
						if (b != 5)
						{
							num = 4;
							break;
						}
						goto IL_0916;
					}
					IL_051a:
					num = 35;
					break;
					IL_058e:
					num = 5;
					break;
					IL_0299:
					num = 33;
					break;
					IL_0335:
					num = 3;
					break;
					IL_03f4:
					num = 54;
					break;
					IL_02b1:
					num = 20;
					break;
					IL_0248:
					num = 1;
					break;
					IL_03c5:
					num = 55;
					break;
					IL_0157:
					num = 0;
					break;
					IL_0791:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 28 : 7);
						break;
					}
					goto IL_0916;
					IL_0526:
					num = 12;
					break;
					IL_0916:
					num = 6;
					break;
					IL_0785:
					num = 15;
					break;
					IL_0769:
					num = 41;
					break;
					IL_030c:
					num = 36;
					break;
					IL_0469:
					num = 18;
					break;
				}
			}
		}
	}
}
