namespace VGame.Battle.Model
{
	[Game.Base.UniScript.CanvasCore.Design.Category("Chess/脚本")]
	[GraphType(EGraphType.Chess)]
	[MemoryPackable(GenerateType.Object)]
	public class TS_ChessAddCharacterFeature : ATargetScriptBase, IMemoryPackable<TS_ChessAddCharacterFeature>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class TS_ChessAddCharacterFeatureFormatter : MemoryPackFormatter<TS_ChessAddCharacterFeature>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TS_ChessAddCharacterFeature value)
			{
				TS_ChessAddCharacterFeature.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref TS_ChessAddCharacterFeature value)
			{
				TS_ChessAddCharacterFeature.Deserialize(ref reader, ref value);
			}
		}

		public ValueInput<int> pskillID;

		public ValueInput<int> level;

		public FlowOutput output;

		static TS_ChessAddCharacterFeature()
		{
			TS_ChessAddCharacterFeature.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2380_default;
			__obf_state_2380_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<TS_ChessAddCharacterFeature[]>)(new ArrayFormatter<TS_ChessAddCharacterFeature>()));
				goto IL_004d;
			__obf_state_2380_4:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_2380_1;
				}
				return;
			__obf_state_2380_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<TS_ChessAddCharacterFeature>)(new TS_ChessAddCharacterFeatureFormatter()));
				goto IL_006e;
			__obf_state_2380_5:
				if (!MemoryPackFormatterProvider.IsRegistered<TS_ChessAddCharacterFeature[]>())
				{
					goto __obf_state_2380_3;
				}
				goto IL_004d;
			__obf_state_2380_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_2380_default:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<TS_ChessAddCharacterFeature>())
					{
						goto __obf_state_2380_2;
					}
					goto IL_006e;
				}
			IL_004d:
				goto __obf_state_2380_4;
			IL_006e:
				goto __obf_state_2380_5;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TS_ChessAddCharacterFeature? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref TS_ChessAddCharacterFeature? value)
		{
			int num = 30;
			Dictionary<string, object> inputPortValues = default;
			byte b = default;
			byte b2 = default;
			int num2 = default;
			string uID = default;
			int iD = default;
			int num3 = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			while (true)
			{
				switch (num)
				{
				case 40:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 19;
						break;
					}
					goto IL_086c;
				case 43:
					b2 = (byte)num2;
					num = ((b != b2) ? 21 : 25);
					break;
				case 1:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 7;
						break;
					}
					goto IL_086c;
				case 55:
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
					goto IL_082f;
				case 33:
					if (6 <= b)
					{
						num = 38;
						break;
					}
					goto IL_05a2;
				case 47:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 0;
						break;
					}
					goto IL_020a;
				case 25:
					num = ((value == null) ? 46 : 55);
					break;
				case 39:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num3;
					return;
				case 13:
					value._ID = iD;
					goto IL_07a3;
				case 46:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					goto IL_0491;
				case 10:
					if (value == null)
					{
						goto IL_0491;
					}
					goto IL_082f;
				case 9:
					value._name = text;
					goto IL_093f;
				case 12:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 40;
						break;
					}
					goto IL_086c;
				case 45:
					if (6 <= b)
					{
						num = 11;
						break;
					}
					goto IL_088e;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num2 = (MemoryPackSerializer.release ? 7 : 7);
						num = 43;
					}
					else
					{
						num = 20;
					}
					break;
				case 5:
					if (7 <= b)
					{
						num = 48;
						break;
					}
					return;
				case 17:
					if ((1) <= b)
					{
						num = 3;
						break;
					}
					goto IL_08f0;
				case 37:
					if (4 <= b)
					{
						num = 16;
						break;
					}
					goto IL_083b;
				case 24:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(TS_ChessAddCharacterFeature)), ((b2)), ((b)));
					return;
				case 42:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num3 = value.nodeIndex;
					goto IL_078e;
				case 14:
					value = new TS_ChessAddCharacterFeature();
					num = ((!MemoryPackSerializer.release) ? 47 : 17);
					break;
				case 32:
					value._ID = iD;
					goto IL_011c;
				case 18:
					value._name = text;
					goto IL_07af;
				case 19:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					_ = 7;
					goto IL_086c;
				case 38:
					value._inputPortValues = inputPortValues;
					goto IL_05a2;
				case 44:
					if (5 <= b)
					{
						num = 32;
						break;
					}
					goto IL_011c;
				case 7:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 51;
						break;
					}
					goto IL_086c;
				case 3:
					value._UID = uID;
					goto IL_08f0;
				case 4:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					if (b != 7)
					{
					}
					goto IL_086c;
				case 41:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 52;
						break;
					}
					goto IL_086c;
				case 16:
					value._tag = text2;
					goto IL_083b;
				case 50:
					num = ((value != null) ? 42 : 53);
					break;
				case 54:
					value._grouptag = grouptag;
					goto IL_0721;
				case 53:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					inputPortValues = null;
					num3 = 0;
					goto IL_078e;
				case 20:
					value = null;
					return;
				case 48:
					value.nodeIndex = num3;
					return;
				case 0:
					value._UID = uID;
					goto IL_020a;
				case 35:
					if (3 <= b)
					{
						num = 6;
						break;
					}
					goto IL_076c;
				case 26:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 23;
						break;
					}
					goto IL_086c;
				case 2:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 12;
						break;
					}
					goto IL_086c;
				case 36:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 28;
						break;
					}
					goto IL_03bd;
				case 29:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 41;
						break;
					}
					goto IL_086c;
				case 51:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 2;
						break;
					}
					goto IL_086c;
				case 28:
					value._tag = text2;
					goto IL_03bd;
				case 31:
					value.nodeIndex = num3;
					return;
				case 52:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 4;
						break;
					}
					goto IL_086c;
				case 6:
					value._grouptag = grouptag;
					goto IL_076c;
				case 34:
					if (2 <= b)
					{
						num = 18;
						break;
					}
					goto IL_07af;
				case 15:
					if (5 <= b)
					{
						num = 13;
						break;
					}
					goto IL_07a3;
				case 49:
					if (2 <= b)
					{
						num = 9;
						break;
					}
					goto IL_093f;
				case 21:
					num = ((b > b2) ? 24 : 50);
					break;
				case 23:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 8;
						break;
					}
					goto IL_086c;
				case 22:
					if (7 <= b)
					{
						num = 31;
						break;
					}
					return;
				case 8:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 29;
						break;
					}
					goto IL_086c;
				case 11:
					value._inputPortValues = inputPortValues;
					goto IL_088e;
				case 27:
					{
						if (3 <= b)
						{
							num = 54;
							break;
						}
						goto IL_0721;
					}
					IL_083b:
					num = 15;
					break;
					IL_086c:
					num = 10;
					break;
					IL_08f0:
					num = 34;
					break;
					IL_020a:
					num = 49;
					break;
					IL_05a2:
					num = 5;
					break;
					IL_03bd:
					num = 44;
					break;
					IL_088e:
					num = 22;
					break;
					IL_076c:
					num = 37;
					break;
					IL_0721:
					num = 36;
					break;
					IL_082f:
					num = 39;
					break;
					IL_093f:
					num = 35;
					break;
					IL_07af:
					num = 27;
					break;
					IL_011c:
					num = 33;
					break;
					IL_0491:
					num = 14;
					break;
					IL_078e:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 26 : 1);
						break;
					}
					goto IL_086c;
					IL_07a3:
					num = 45;
					break;
				}
			}
		}
	}
}
