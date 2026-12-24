namespace VGame.UniScript.Impl
{
	[Name("获取僵持结果", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/技能")]
	[Game.Base.UniScript.CanvasCore.Design.Description("读取最近一次「触发僵持」的胜负：执行者所在队伍获胜→胜；对方获胜→负；尚无结果（未触发或注册失败）→无结果。只读，不产生任何影响。", "")]
	[MemoryPackable(GenerateType.Object)]
	public class GS_GetAgainstResult : AGlobalScriptBase, IMemoryPackable<GS_GetAgainstResult>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class GS_GetAgainstResultFormatter : MemoryPackFormatter<GS_GetAgainstResult>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_GetAgainstResult value)
			{
				GS_GetAgainstResult.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref GS_GetAgainstResult value)
			{
				GS_GetAgainstResult.Deserialize(ref reader, ref value);
			}
		}

		[NonSerialized]
		public FlowOutput outWin;

		[NonSerialized]
		public FlowOutput outLose;

		[NonSerialized]
		public FlowOutput outNone;

		static GS_GetAgainstResult()
		{
			GS_GetAgainstResult.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2100_default;
			__obf_state_2100_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_GetAgainstResult>)(new GS_GetAgainstResultFormatter()));
				goto IL_004d;
			__obf_state_2100_3:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_2100_5;
				}
				return;
			__obf_state_2100_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_GetAgainstResult[]>)(new ArrayFormatter<GS_GetAgainstResult>()));
				goto IL_0055;
			__obf_state_2100_4:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_GetAgainstResult[]>())
				{
					goto __obf_state_2100_0;
				}
				goto IL_0055;
			__obf_state_2100_default:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_GetAgainstResult>())
				{
					goto __obf_state_2100_2;
				}
				goto IL_004d;
			__obf_state_2100_5:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
					return;
				}
			IL_004d:
				goto __obf_state_2100_4;
			IL_0055:
				goto __obf_state_2100_3;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_GetAgainstResult? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref GS_GetAgainstResult? value)
		{
			int num = 39;
			byte b = default;
			byte b2 = default;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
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
				case 19:
					if (5 <= b)
					{
						num = 6;
						break;
					}
					goto IL_0167;
				case 12:
					num = ((b > b2) ? 40 : 49);
					break;
				case 4:
					value._UID = uID;
					goto IL_0750;
				case 44:
					if (6 <= b)
					{
						num = 34;
						break;
					}
					goto IL_0320;
				case 46:
					value._grouptag = grouptag;
					goto IL_0201;
				case 52:
					value = new GS_GetAgainstResult();
					num = (MemoryPackSerializer.release ? 36 : 37);
					break;
				case 11:
					value._name = text;
					goto IL_08fd;
				case 41:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 33;
						break;
					}
					goto IL_0772;
				case 1:
					if (2 <= b)
					{
						num = 10;
						break;
					}
					goto IL_06ff;
				case 28:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num2;
					return;
				case 17:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					goto IL_0403;
				case 6:
					value._ID = iD;
					goto IL_0167;
				case 32:
					if (3 <= b)
					{
						num = 46;
						break;
					}
					goto IL_0201;
				case 5:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 54;
						break;
					}
					goto IL_0456;
				case 47:
					if (6 <= b)
					{
						num = 55;
						break;
					}
					goto IL_0142;
				case 16:
					if (3 <= b)
					{
						num = 53;
						break;
					}
					goto IL_06e7;
				case 15:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 2;
						break;
					}
					goto IL_0772;
				case 45:
					if (5 <= b)
					{
						num = 27;
						break;
					}
					goto IL_04d6;
				case 30:
					if (7 <= b)
					{
						num = 7;
						break;
					}
					return;
				case 33:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 20;
						break;
					}
					goto IL_0772;
				case 7:
					value.nodeIndex = num2;
					return;
				case 55:
					value._inputPortValues = inputPortValues;
					goto IL_0142;
				case 38:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 25;
						break;
					}
					goto IL_0772;
				case 22:
					if (value != null)
					{
						goto IL_014e;
					}
					goto IL_0533;
				case 24:
					if (2 <= b)
					{
						num = 11;
						break;
					}
					goto IL_08fd;
				case 18:
					num = ((value == null) ? 13 : 31);
					break;
				case 50:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 7)
					{
					}
					goto IL_0772;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 42;
						break;
					}
					num3 = ((!MemoryPackSerializer.release) ? 7 : 7);
					num = 51;
					break;
				case 54:
					value._tag = text2;
					goto IL_0456;
				case 42:
					value = null;
					return;
				case 51:
					b2 = (byte)num3;
					num = ((b != b2) ? 12 : 18);
					break;
				case 40:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(GS_GetAgainstResult)), ((b2)), ((b)));
					return;
				case 20:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 15;
						break;
					}
					goto IL_0772;
				case 21:
					value._tag = text2;
					goto IL_0380;
				case 13:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_0533;
				case 35:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 41;
						break;
					}
					goto IL_0772;
				case 43:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 50;
						break;
					}
					goto IL_0772;
				case 34:
					value._inputPortValues = inputPortValues;
					goto IL_0320;
				case 14:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 38;
						break;
					}
					goto IL_0772;
				case 49:
					num = ((value == null) ? 9 : 17);
					break;
				case 0:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 26;
						break;
					}
					goto IL_0772;
				case 37:
					if ((1) <= b)
					{
						num = 4;
						break;
					}
					goto IL_0750;
				case 53:
					value._grouptag = grouptag;
					goto IL_06e7;
				case 25:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 43;
						break;
					}
					goto IL_0772;
				case 48:
					if (7 <= b)
					{
						num = 3;
						break;
					}
					return;
				case 10:
					value._name = text;
					goto IL_06ff;
				case 23:
					if (4 <= b)
					{
						num = 21;
						break;
					}
					goto IL_0380;
				case 26:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 14;
						break;
					}
					goto IL_0772;
				case 2:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 8;
						break;
					}
					goto IL_0772;
				case 29:
					value._UID = uID;
					goto IL_02db;
				case 3:
					value.nodeIndex = num2;
					return;
				case 31:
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
					goto IL_014e;
				case 9:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					inputPortValues = null;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0403;
				case 27:
					value._ID = iD;
					goto IL_04d6;
				case 36:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 29;
						break;
					}
					goto IL_02db;
				case 8:
					{
						((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
						_ = 7;
						goto IL_0772;
					}
					IL_02db:
					num = 24;
					break;
					IL_06e7:
					num = 5;
					break;
					IL_0142:
					num = 30;
					break;
					IL_0456:
					num = 19;
					break;
					IL_0201:
					num = 23;
					break;
					IL_0380:
					num = 45;
					break;
					IL_0403:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 35 : 0);
						break;
					}
					goto IL_0772;
					IL_0167:
					num = 44;
					break;
					IL_0320:
					num = 48;
					break;
					IL_06ff:
					num = 32;
					break;
					IL_014e:
					num = 28;
					break;
					IL_0533:
					num = 52;
					break;
					IL_0750:
					num = 1;
					break;
					IL_0772:
					num = 22;
					break;
					IL_08fd:
					num = 16;
					break;
					IL_04d6:
					num = 47;
					break;
				}
			}
		}
	}
}
