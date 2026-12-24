namespace VGame.UniScript.Impl
{
	[Name("跳转状态", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/脚本")]
	[Game.Base.UniScript.CanvasCore.Design.Description("让Owner的FSM跳转到指定的Action状态。", "")]
	[MemoryPackable(GenerateType.Object)]
	public class TS_EnterState : ATargetScriptBase, IMemoryPackable<TS_EnterState>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class TS_EnterStateFormatter : MemoryPackFormatter<TS_EnterState>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TS_EnterState value)
			{
				TS_EnterState.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref TS_EnterState value)
			{
				TS_EnterState.Deserialize(ref reader, ref value);
			}
		}

		public ValueInput<cfg.action.EActionType> stateTag;

		static TS_EnterState()
		{
			TS_EnterState.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2219_default;
			__obf_state_2219_4:
				if (!MemoryPackFormatterProvider.IsRegistered<TS_EnterState[]>())
				{
					goto __obf_state_2219_0;
				}
				goto IL_0068;
			__obf_state_2219_3:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_2219_2;
				}
				return;
			__obf_state_2219_default:
				if (!MemoryPackFormatterProvider.IsRegistered<TS_EnterState>())
				{
					goto __obf_state_2219_5;
				}
				goto IL_0078;
			__obf_state_2219_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<TS_EnterState[]>)(new ArrayFormatter<TS_EnterState>()));
				goto IL_0068;
			__obf_state_2219_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<TS_EnterState>)(new TS_EnterStateFormatter()));
				goto IL_0078;
			__obf_state_2219_2:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
					return;
				}
			IL_0078:
				goto __obf_state_2219_4;
			IL_0068:
				goto __obf_state_2219_3;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TS_EnterState? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref TS_EnterState? value)
		{
			int num = 47;
			int num2 = default;
			byte b = default;
			int iD = default;
			string text2 = default;
			Dictionary<string, object> inputPortValues = default;
			string uID = default;
			string grouptag = default;
			string text = default;
			byte b2 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					_ = 7;
					goto IL_07cd;
				case 32:
					if (6 <= b)
					{
						num = 37;
						break;
					}
					goto IL_0899;
				case 31:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 33;
						break;
					}
					goto IL_07cd;
				case 2:
					if (6 <= b)
					{
						num = 10;
						break;
					}
					goto IL_01c9;
				case 36:
					value._ID = iD;
					goto IL_0181;
				case 54:
					if (value != null)
					{
						goto IL_01a5;
					}
					goto IL_0412;
				case 27:
					if (2 <= b)
					{
						num = 0;
						break;
					}
					goto IL_01b1;
				case 49:
					if (5 <= b)
					{
						num = 36;
						break;
					}
					goto IL_0181;
				case 9:
					num = ((value == null) ? 24 : 40);
					break;
				case 40:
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
					goto IL_01a5;
				case 55:
					value = null;
					return;
				case 14:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 7)
					{
					}
					goto IL_07cd;
				case 6:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					goto IL_03d9;
				case 0:
					value._name = text2;
					goto IL_01b1;
				case 45:
					if (3 <= b)
					{
						num = 42;
						break;
					}
					goto IL_06f5;
				case 8:
					if (3 <= b)
					{
						num = 30;
						break;
					}
					goto IL_0169;
				case 43:
					b2 = (byte)num3;
					num = ((b == b2) ? 9 : 48);
					break;
				case 15:
					uID = null;
					text2 = null;
					grouptag = null;
					text = null;
					iD = 0;
					inputPortValues = null;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_03d9;
				case 10:
					value._inputPortValues = inputPortValues;
					goto IL_01c9;
				case 3:
					value._UID = uID;
					goto IL_0119;
				case 7:
					if (2 <= b)
					{
						num = 25;
						break;
					}
					goto IL_0359;
				case 22:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 39;
						break;
					}
					goto IL_07cd;
				case 20:
					if (4 <= b)
					{
						num = 53;
						break;
					}
					goto IL_04c6;
				case 44:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 23;
						break;
					}
					goto IL_07cd;
				case 25:
					value._name = text2;
					goto IL_0359;
				case 21:
					value.nodeIndex = num2;
					return;
				case 52:
					if ((1) <= b)
					{
						num = 29;
						break;
					}
					goto IL_0774;
				case 37:
					value._inputPortValues = inputPortValues;
					goto IL_0899;
				case 28:
					if (5 <= b)
					{
						num = 16;
						break;
					}
					goto IL_03b5;
				case 38:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 26;
						break;
					}
					goto IL_07cd;
				case 1:
					value._tag = text;
					goto IL_050e;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 55;
						break;
					}
					num3 = ((!MemoryPackSerializer.release) ? 7 : 7);
					num = 43;
					break;
				case 46:
					value.nodeIndex = num2;
					return;
				case 41:
					value = new TS_EnterState();
					num = (MemoryPackSerializer.release ? 52 : 18);
					break;
				case 34:
					if (7 <= b)
					{
						num = 21;
						break;
					}
					return;
				case 50:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 31;
						break;
					}
					goto IL_07cd;
				case 11:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 35;
						break;
					}
					goto IL_07cd;
				case 24:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_0412;
				case 48:
					num = ((b <= b2) ? 4 : 19);
					break;
				case 51:
					if (4 <= b)
					{
						num = 1;
						break;
					}
					goto IL_050e;
				case 4:
					num = ((value != null) ? 6 : 15);
					break;
				case 19:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(TS_EnterState)), ((b2)), ((b)));
					return;
				case 30:
					value._grouptag = grouptag;
					goto IL_0169;
				case 16:
					value._ID = iD;
					goto IL_03b5;
				case 17:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 5;
						break;
					}
					goto IL_07cd;
				case 53:
					value._tag = text;
					goto IL_04c6;
				case 33:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 38;
						break;
					}
					goto IL_07cd;
				case 12:
					value._UID = uID;
					value._name = text2;
					value._grouptag = grouptag;
					value._tag = text;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num2;
					return;
				case 18:
					if ((1) <= b)
					{
						num = 3;
						break;
					}
					goto IL_0119;
				case 26:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 17;
						break;
					}
					goto IL_07cd;
				case 42:
					value._grouptag = grouptag;
					goto IL_06f5;
				case 35:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 22;
						break;
					}
					goto IL_07cd;
				case 13:
					if (7 <= b)
					{
						num = 46;
						break;
					}
					return;
				case 23:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 14;
						break;
					}
					goto IL_07cd;
				case 29:
					value._UID = uID;
					goto IL_0774;
				case 39:
					{
						text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
						if (b != 4)
						{
							num = 44;
							break;
						}
						goto IL_07cd;
					}
					IL_0119:
					num = 27;
					break;
					IL_01a5:
					num = 12;
					break;
					IL_0412:
					num = 41;
					break;
					IL_0169:
					num = 51;
					break;
					IL_0181:
					num = 2;
					break;
					IL_06f5:
					num = 20;
					break;
					IL_03d9:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 11 : 50);
						break;
					}
					goto IL_07cd;
					IL_0899:
					num = 34;
					break;
					IL_01c9:
					num = 13;
					break;
					IL_050e:
					num = 49;
					break;
					IL_03b5:
					num = 32;
					break;
					IL_0774:
					num = 7;
					break;
					IL_07cd:
					num = 54;
					break;
					IL_04c6:
					num = 28;
					break;
					IL_01b1:
					num = 45;
					break;
					IL_0359:
					num = 8;
					break;
				}
			}
		}
	}
}
