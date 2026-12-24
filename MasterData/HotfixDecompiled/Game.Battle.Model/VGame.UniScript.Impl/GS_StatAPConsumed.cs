namespace VGame.UniScript.Impl
{
	[Name("统计AP消耗", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/通用")]
	[Game.Base.UniScript.CanvasCore.Design.Description("累计AP消耗：己方消耗直接累加，listenEnemy开启后敌方消耗也计入；每次累加后触发Exec并通过Ap消耗值输出当前累计值。ReStart/Stop入口把累计值清零。", "")]
	[MemoryPackable(GenerateType.Object)]
	public class GS_StatAPConsumed : AGlobalScriptBase, IMemoryPackable<GS_StatAPConsumed>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class GS_StatAPConsumedFormatter : MemoryPackFormatter<GS_StatAPConsumed>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_StatAPConsumed value)
			{
				GS_StatAPConsumed.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref GS_StatAPConsumed value)
			{
				GS_StatAPConsumed.Deserialize(ref reader, ref value);
			}
		}

		[NonSerialized]
		public ValueInput<bool> backTrigger;

		[NonSerialized]
		public ValueInput<bool> listenEnemy;

		[NonSerialized]
		public FlowOutput exec;

		public FP tempAp;

		static GS_StatAPConsumed()
		{
			GS_StatAPConsumed.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2169_default;
			__obf_state_2169_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_StatAPConsumed[]>)(new ArrayFormatter<GS_StatAPConsumed>()));
				goto IL_00a3;
			__obf_state_2169_0:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_StatAPConsumed[]>())
				{
					goto __obf_state_2169_4;
				}
				goto IL_00a3;
			__obf_state_2169_3:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_2169_2;
				}
				return;
			__obf_state_2169_default:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_StatAPConsumed>())
				{
					goto __obf_state_2169_1;
				}
				goto IL_0026;
			__obf_state_2169_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_StatAPConsumed>)(new GS_StatAPConsumedFormatter()));
				goto IL_0026;
			__obf_state_2169_2:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
					return;
				}
			IL_00a3:
				goto __obf_state_2169_3;
			IL_0026:
				goto __obf_state_2169_0;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_StatAPConsumed? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref GS_StatAPConsumed? value)
		{
			int num = 24;
			byte b = default;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
			int num2 = default;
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
				case 25:
					if (2 <= b)
					{
						num = 14;
						break;
					}
					goto IL_0336;
				case 23:
					if ((1) <= b)
					{
						num = 47;
						break;
					}
					goto IL_0675;
				case 4:
					if (4 <= b)
					{
						num = 42;
						break;
					}
					goto IL_072f;
				case 52:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num2;
					return;
				case 15:
					b2 = (byte)num3;
					num = ((b != b2) ? 0 : 49);
					break;
				case 41:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 37;
						break;
					}
					goto IL_0119;
				case 18:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 41;
						break;
					}
					goto IL_0119;
				case 49:
					num = ((value == null) ? 11 : 43);
					break;
				case 7:
					value._grouptag = grouptag;
					goto IL_08a0;
				case 50:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 2;
						break;
					}
					goto IL_0119;
				case 51:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 48;
						break;
					}
					goto IL_0119;
				case 46:
					value._grouptag = grouptag;
					goto IL_01a4;
				case 22:
					if (5 <= b)
					{
						num = 34;
						break;
					}
					goto IL_090b;
				case 31:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					_ = 7;
					goto IL_0119;
				case 1:
					value._tag = text2;
					goto IL_0602;
				case 39:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 36;
						break;
					}
					goto IL_0119;
				case 19:
					if (7 <= b)
					{
						num = 28;
						break;
					}
					return;
				case 27:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(GS_StatAPConsumed)), ((b2)), ((b)));
					return;
				case 8:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					goto IL_0131;
				case 2:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 7)
					{
					}
					goto IL_0119;
				case 26:
					if (3 <= b)
					{
						num = 46;
						break;
					}
					goto IL_01a4;
				case 14:
					value._name = text;
					goto IL_0336;
				case 12:
					num = ((value != null) ? 8 : 54);
					break;
				case 36:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 35;
						break;
					}
					goto IL_0119;
				case 21:
					if (6 <= b)
					{
						num = 6;
						break;
					}
					goto IL_0379;
				case 38:
					if (6 <= b)
					{
						num = 16;
						break;
					}
					goto IL_05a6;
				case 10:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 44;
						break;
					}
					goto IL_0119;
				case 48:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 18;
						break;
					}
					goto IL_0119;
				case 3:
					value = null;
					return;
				case 35:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 50;
						break;
					}
					goto IL_0119;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 3;
						break;
					}
					num3 = ((!MemoryPackSerializer.release) ? 7 : 7);
					num = 15;
					break;
				case 32:
					if (3 <= b)
					{
						num = 7;
						break;
					}
					goto IL_08a0;
				case 47:
					value._UID = uID;
					goto IL_0675;
				case 30:
					value._UID = uID;
					goto IL_01d7;
				case 13:
					if (5 <= b)
					{
						num = 20;
						break;
					}
					goto IL_0924;
				case 6:
					value._inputPortValues = inputPortValues;
					goto IL_0379;
				case 28:
					value.nodeIndex = num2;
					return;
				case 42:
					value._tag = text2;
					goto IL_072f;
				case 37:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 31;
						break;
					}
					goto IL_0119;
				case 40:
					if (value == null)
					{
						goto IL_04e2;
					}
					goto IL_073b;
				case 11:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_04e2;
				case 44:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 39;
						break;
					}
					goto IL_0119;
				case 5:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 51;
						break;
					}
					goto IL_0119;
				case 9:
					value._name = text;
					goto IL_032a;
				case 33:
					if (7 <= b)
					{
						num = 17;
						break;
					}
					return;
				case 43:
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
					goto IL_073b;
				case 55:
					if (4 <= b)
					{
						num = 1;
						break;
					}
					goto IL_0602;
				case 54:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					inputPortValues = null;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0131;
				case 53:
					if ((1) <= b)
					{
						num = 30;
						break;
					}
					goto IL_01d7;
				case 34:
					value._ID = iD;
					goto IL_090b;
				case 29:
					if (2 <= b)
					{
						num = 9;
						break;
					}
					goto IL_032a;
				case 20:
					value._ID = iD;
					goto IL_0924;
				case 45:
					value = new GS_StatAPConsumed();
					num = (MemoryPackSerializer.release ? 23 : 53);
					break;
				case 16:
					value._inputPortValues = inputPortValues;
					goto IL_05a6;
				case 0:
					num = ((b > b2) ? 27 : 12);
					break;
				case 17:
					{
						value.nodeIndex = num2;
						return;
					}
					IL_0131:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 5 : 10);
						break;
					}
					goto IL_0119;
					IL_072f:
					num = 13;
					break;
					IL_0119:
					num = 40;
					break;
					IL_032a:
					num = 32;
					break;
					IL_073b:
					num = 52;
					break;
					IL_04e2:
					num = 45;
					break;
					IL_0602:
					num = 22;
					break;
					IL_0924:
					num = 21;
					break;
					IL_01d7:
					num = 29;
					break;
					IL_0336:
					num = 26;
					break;
					IL_090b:
					num = 38;
					break;
					IL_01a4:
					num = 4;
					break;
					IL_0675:
					num = 25;
					break;
					IL_05a6:
					num = 19;
					break;
					IL_08a0:
					num = 55;
					break;
					IL_0379:
					num = 33;
					break;
				}
			}
		}
	}
}
