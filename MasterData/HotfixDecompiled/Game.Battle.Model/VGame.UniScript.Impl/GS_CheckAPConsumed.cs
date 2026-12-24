namespace VGame.UniScript.Impl
{
	[Name("判断累计消耗AP", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/战斗统计")]
	[Game.Base.UniScript.CanvasCore.Design.Description("按本场战斗对应队伍累计实际消耗的PP判断，AP阈值按统一的每AP对应PP数量换算。扣AP补充PP时不计入，转入PPCache的余量不计入，PP恢复与初始化不计入。请在使用PP后驱动In。累计值大于等于换算阈值时，先清零对应PP累计值再走True，否则走False并保留累计；阈值必须大于0。双方总计成功时清零双方；我方/敌方相对于挂图对象，多个节点共享同一队伍累计值。", "")]
	[MemoryPackable(GenerateType.Object)]
	public class GS_CheckAPConsumed : AGlobalScriptBase, IMemoryPackable<GS_CheckAPConsumed>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class GS_CheckAPConsumedFormatter : MemoryPackFormatter<GS_CheckAPConsumed>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_CheckAPConsumed value)
			{
				GS_CheckAPConsumed.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref GS_CheckAPConsumed value)
			{
				GS_CheckAPConsumed.Deserialize(ref reader, ref value);
			}
		}

		[Name("统计队伍", 0)]
		[fsSerializeAs("team")]
		[MemoryPackOrder(0)]
		public EStatisticTeam teamSelection;

		[NonSerialized]
		public ValueInput<FP> threshold;

		[NonSerialized]
		public FlowOutput outputTrue;

		[NonSerialized]
		public FlowOutput outputFalse;

		static GS_CheckAPConsumed()
		{
			GS_CheckAPConsumed.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2081_default;
			__obf_state_2081_0:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_2081_2;
				}
				goto IL_00eb;
			__obf_state_2081_4:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_CheckAPConsumed[]>())
				{
					goto __obf_state_2081_3;
				}
				goto IL_0036;
			__obf_state_2081_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_CheckAPConsumed[]>)(new ArrayFormatter<GS_CheckAPConsumed>()));
				goto IL_0036;
			__obf_state_2081_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				goto IL_00eb;
			__obf_state_2081_1:
				if (!MemoryPackFormatterProvider.IsRegistered<EStatisticTeam>())
				{
					goto __obf_state_2081_7;
				}
				return;
			__obf_state_2081_default:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_CheckAPConsumed>())
				{
					goto __obf_state_2081_6;
				}
				goto IL_003e;
			__obf_state_2081_6:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_CheckAPConsumed>)(new GS_CheckAPConsumedFormatter()));
				goto IL_003e;
			__obf_state_2081_7:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<EStatisticTeam>)(new UnmanagedFormatter<EStatisticTeam>()));
					return;
				}
			IL_0036:
				goto __obf_state_2081_0;
			IL_003e:
				goto __obf_state_2081_4;
			IL_00eb:
				goto __obf_state_2081_1;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_CheckAPConsumed? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte memberCount = (byte)(MemoryPackSerializer.release ? 8 : 8);
			writer.WriteObjectHeader(memberCount);
			writer.WriteString(value._UID);
			writer.WriteString(value._name);
			writer.WriteString(value._grouptag);
			writer.WriteString(value._tag);
			writer.WriteUnmanaged(in value._ID);
			writer.WriteValue(in value._inputPortValues);
			writer.WriteUnmanaged(in value.teamSelection, in value.nodeIndex);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref GS_CheckAPConsumed? value)
		{
			int num = 50;
			int num2 = default;
			byte b = default;
			Dictionary<string, object> inputPortValues = default;
			int iD = default;
			EStatisticTeam eStatisticTeam = default;
			byte b2 = default;
			int num3 = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			while (true)
			{
				switch (num)
				{
				case 16:
					value.nodeIndex = num2;
					return;
				case 9:
					if (5 <= b)
					{
						num = 11;
						break;
					}
					goto IL_0125;
				case 30:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 60;
						break;
					}
					goto IL_073d;
				case 23:
					value._UID = uID;
					goto IL_0275;
				case 36:
					value._tag = text2;
					goto IL_02c0;
				case 15:
					value._ID = iD;
					goto IL_063b;
				case 34:
					value.teamSelection = eStatisticTeam;
					goto IL_0450;
				case 17:
					if (7 <= b)
					{
						num = 12;
						break;
					}
					goto IL_057f;
				case 2:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<EStatisticTeam>(out eStatisticTeam);
					if (b != 7)
					{
						num = 37;
						break;
					}
					goto IL_073d;
				case 35:
					if ((1) <= b)
					{
						num = 23;
						break;
					}
					goto IL_0275;
				case 41:
					value = new GS_CheckAPConsumed();
					num = (MemoryPackSerializer.release ? 35 : 8);
					break;
				case 33:
					if (8 <= b)
					{
						num = 55;
						break;
					}
					return;
				case 14:
					if (2 <= b)
					{
						num = 43;
						break;
					}
					goto IL_02cc;
				case 11:
					value._ID = iD;
					goto IL_0125;
				case 54:
					b2 = (byte)num3;
					num = ((b != b2) ? 10 : 53);
					break;
				case 7:
					value._grouptag = grouptag;
					goto IL_01d8;
				case 13:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 58;
						break;
					}
					goto IL_073d;
				case 28:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 38;
						break;
					}
					goto IL_0617;
				case 51:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					eStatisticTeam = value.teamSelection;
					num2 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<EStatisticTeam>(out eStatisticTeam);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_010b;
				case 21:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 27;
						break;
					}
					goto IL_073d;
				case 18:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<EStatisticTeam, int>(out eStatisticTeam, out num2);
					goto IL_067e;
				case 4:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 21;
						break;
					}
					goto IL_073d;
				case 59:
					if (5 <= b)
					{
						num = 15;
						break;
					}
					goto IL_063b;
				case 8:
					if ((1) <= b)
					{
						num = 5;
						break;
					}
					goto IL_04e3;
				case 12:
					value.teamSelection = eStatisticTeam;
					goto IL_057f;
				case 1:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 46;
						break;
					}
					goto IL_073d;
				case 43:
					value._name = text;
					goto IL_02cc;
				case 46:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 30;
						break;
					}
					goto IL_073d;
				case 56:
					num = ((value != null) ? 49 : 57);
					break;
				case 61:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 13;
						break;
					}
					goto IL_073d;
				case 44:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.teamSelection = eStatisticTeam;
					value.nodeIndex = num2;
					return;
				case 26:
					value._inputPortValues = inputPortValues;
					goto IL_02b4;
				case 60:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<EStatisticTeam>(out eStatisticTeam);
					if (b != 7)
					{
						num = 52;
						break;
					}
					goto IL_073d;
				case 0:
					value._name = text;
					goto IL_05ff;
				case 27:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 39;
						break;
					}
					goto IL_073d;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num3 = (MemoryPackSerializer.release ? 8 : 8);
						num = 54;
					}
					else
					{
						num = 45;
					}
					break;
				case 25:
					if (3 <= b)
					{
						num = 31;
						break;
					}
					goto IL_08fe;
				case 24:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(GS_CheckAPConsumed)), ((b2)), ((b)));
					return;
				case 53:
					num = ((value == null) ? 18 : 51);
					break;
				case 40:
					if (4 <= b)
					{
						num = 36;
						break;
					}
					goto IL_02c0;
				case 52:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					_ = 8;
					goto IL_073d;
				case 6:
					if (value != null)
					{
						goto IL_010b;
					}
					goto IL_067e;
				case 57:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					inputPortValues = null;
					eStatisticTeam = (EStatisticTeam)ExprUtility.Multiply((-1691519837), (0));
					num2 = 0;
					goto IL_06e0;
				case 20:
					if (6 <= b)
					{
						num = 3;
						break;
					}
					goto IL_04d7;
				case 49:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					eStatisticTeam = value.teamSelection;
					num2 = value.nodeIndex;
					goto IL_06e0;
				case 55:
					value.nodeIndex = num2;
					return;
				case 45:
					value = null;
					return;
				case 37:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 8)
					{
					}
					goto IL_073d;
				case 42:
					if (6 <= b)
					{
						num = 26;
						break;
					}
					goto IL_02b4;
				case 31:
					value._grouptag = grouptag;
					goto IL_08fe;
				case 32:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 2;
						break;
					}
					goto IL_073d;
				case 48:
					if (2 <= b)
					{
						num = 0;
						break;
					}
					goto IL_05ff;
				case 10:
					num = ((b > b2) ? 24 : 56);
					break;
				case 3:
					value._inputPortValues = inputPortValues;
					goto IL_04d7;
				case 22:
					if (8 <= b)
					{
						num = 16;
						break;
					}
					return;
				case 58:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 1;
						break;
					}
					goto IL_073d;
				case 5:
					value._UID = uID;
					goto IL_04e3;
				case 38:
					value._tag = text2;
					goto IL_0617;
				case 47:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 4;
						break;
					}
					goto IL_073d;
				case 19:
					if (7 <= b)
					{
						num = 34;
						break;
					}
					goto IL_0450;
				case 29:
					if (3 <= b)
					{
						num = 7;
						break;
					}
					goto IL_01d8;
				case 39:
					{
						((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
						if (b != 5)
						{
							num = 32;
							break;
						}
						goto IL_073d;
					}
					IL_067e:
					num = 41;
					break;
					IL_0450:
					num = 22;
					break;
					IL_010b:
					num = 44;
					break;
					IL_0617:
					num = 59;
					break;
					IL_063b:
					num = 42;
					break;
					IL_04d7:
					num = 17;
					break;
					IL_06e0:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 61 : 47);
						break;
					}
					goto IL_073d;
					IL_01d8:
					num = 28;
					break;
					IL_02c0:
					num = 9;
					break;
					IL_08fe:
					num = 40;
					break;
					IL_02cc:
					num = 29;
					break;
					IL_0275:
					num = 14;
					break;
					IL_05ff:
					num = 25;
					break;
					IL_0125:
					num = 20;
					break;
					IL_02b4:
					num = 19;
					break;
					IL_073d:
					num = 6;
					break;
					IL_04e3:
					num = 48;
					break;
					IL_057f:
					num = 33;
					break;
				}
			}
		}
	}
}
