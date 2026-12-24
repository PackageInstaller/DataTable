namespace VGame.Battle.Model
{
	[Name("获取芯盒构筑结果信息", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/脚本")]
	[MemoryPackable(GenerateType.Object)]
	public class TS_GetBoardBuildDetail : ATargetScriptBase, IMemoryPackable<TS_GetBoardBuildDetail>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class TS_GetBoardBuildDetailFormatter : MemoryPackFormatter<TS_GetBoardBuildDetail>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TS_GetBoardBuildDetail value)
			{
				TS_GetBoardBuildDetail.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref TS_GetBoardBuildDetail value)
			{
				TS_GetBoardBuildDetail.Deserialize(ref reader, ref value);
			}
		}

		static TS_GetBoardBuildDetail()
		{
			TS_GetBoardBuildDetail.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2424_default;
			__obf_state_2424_2:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_2424_0;
				}
				return;
			__obf_state_2424_default:
				if (!MemoryPackFormatterProvider.IsRegistered<TS_GetBoardBuildDetail>())
				{
					goto __obf_state_2424_5;
				}
				goto IL_0063;
			__obf_state_2424_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<TS_GetBoardBuildDetail>)(new TS_GetBoardBuildDetailFormatter()));
				goto IL_0063;
			__obf_state_2424_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<TS_GetBoardBuildDetail[]>)(new ArrayFormatter<TS_GetBoardBuildDetail>()));
				goto IL_003c;
			__obf_state_2424_3:
				if (!MemoryPackFormatterProvider.IsRegistered<TS_GetBoardBuildDetail[]>())
				{
					goto __obf_state_2424_1;
				}
				goto IL_003c;
			__obf_state_2424_0:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
					return;
				}
			IL_0063:
				goto __obf_state_2424_3;
			IL_003c:
				goto __obf_state_2424_2;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TS_GetBoardBuildDetail? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref TS_GetBoardBuildDetail? value)
		{
			int num = 4;
			byte b = default;
			int num3 = default;
			int iD = default;
			byte b2 = default;
			Dictionary<string, object> inputPortValues = default;
			int num2 = default;
			string uID = default;
			string text2 = default;
			string grouptag = default;
			string text = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num3 = (MemoryPackSerializer.release ? 7 : 7);
						num = 11;
					}
					else
					{
						num = 35;
					}
					break;
				case 38:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 52;
						break;
					}
					goto IL_02fc;
				case 9:
					if (5 <= b)
					{
						num = 23;
						break;
					}
					goto IL_02d6;
				case 28:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 5;
						break;
					}
					goto IL_02fc;
				case 43:
					num = ((value == null) ? 8 : 27);
					break;
				case 34:
					if ((1) <= b)
					{
						num = 1;
						break;
					}
					goto IL_048d;
				case 5:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 25;
						break;
					}
					goto IL_02fc;
				case 26:
					value._ID = iD;
					goto IL_0199;
				case 55:
					if (5 <= b)
					{
						num = 26;
						break;
					}
					goto IL_0199;
				case 47:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 16;
						break;
					}
					goto IL_02fc;
				case 24:
					if (3 <= b)
					{
						num = 33;
						break;
					}
					goto IL_01fc;
				case 35:
					value = null;
					return;
				case 40:
					value._tag = text;
					goto IL_0320;
				case 31:
					num = ((b > b2) ? 42 : 22);
					break;
				case 25:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 38;
						break;
					}
					goto IL_02fc;
				case 10:
					value._UID = uID;
					value._name = text2;
					value._grouptag = grouptag;
					value._tag = text;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num2;
					return;
				case 39:
					value._tag = text;
					goto IL_04a5;
				case 23:
					value._ID = iD;
					goto IL_02d6;
				case 33:
					value._grouptag = grouptag;
					goto IL_01fc;
				case 45:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 53;
						break;
					}
					goto IL_02fc;
				case 12:
					if (7 <= b)
					{
						num = 19;
						break;
					}
					return;
				case 27:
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
					goto IL_0911;
				case 2:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					_ = 7;
					goto IL_02fc;
				case 53:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 47;
						break;
					}
					goto IL_02fc;
				case 7:
					uID = null;
					text2 = null;
					grouptag = null;
					text = null;
					iD = 0;
					inputPortValues = null;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0714;
				case 0:
					if (6 <= b)
					{
						num = 20;
						break;
					}
					goto IL_0469;
				case 46:
					value._inputPortValues = inputPortValues;
					goto IL_0366;
				case 3:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 2;
						break;
					}
					goto IL_02fc;
				case 18:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 28;
						break;
					}
					goto IL_02fc;
				case 44:
					if (7 <= b)
					{
						num = 29;
						break;
					}
					return;
				case 52:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 49;
						break;
					}
					goto IL_02fc;
				case 21:
					value = new TS_GetBoardBuildDetail();
					num = ((!MemoryPackSerializer.release) ? 34 : 32);
					break;
				case 41:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					goto IL_0714;
				case 6:
					if (2 <= b)
					{
						num = 36;
						break;
					}
					goto IL_032c;
				case 20:
					value._inputPortValues = inputPortValues;
					goto IL_0469;
				case 8:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_0529;
				case 54:
					if (6 <= b)
					{
						num = 46;
						break;
					}
					goto IL_0366;
				case 19:
					value.nodeIndex = num2;
					return;
				case 17:
					if (2 <= b)
					{
						num = 50;
						break;
					}
					goto IL_0215;
				case 14:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 45;
						break;
					}
					goto IL_02fc;
				case 37:
					if (value == null)
					{
						goto IL_0529;
					}
					goto IL_0911;
				case 11:
					b2 = (byte)num3;
					num = ((b != b2) ? 31 : 43);
					break;
				case 16:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 3;
						break;
					}
					goto IL_02fc;
				case 29:
					value.nodeIndex = num2;
					return;
				case 13:
					value._UID = uID;
					goto IL_07c1;
				case 50:
					value._name = text2;
					goto IL_0215;
				case 48:
					if (4 <= b)
					{
						num = 39;
						break;
					}
					goto IL_04a5;
				case 36:
					value._name = text2;
					goto IL_032c;
				case 15:
					if (4 <= b)
					{
						num = 40;
						break;
					}
					goto IL_0320;
				case 22:
					num = ((value == null) ? 7 : 41);
					break;
				case 1:
					value._UID = uID;
					goto IL_048d;
				case 49:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 7)
					{
					}
					goto IL_02fc;
				case 32:
					if ((1) <= b)
					{
						num = 13;
						break;
					}
					goto IL_07c1;
				case 51:
					value._grouptag = grouptag;
					goto IL_0314;
				case 42:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(TS_GetBoardBuildDetail)), ((b2)), ((b)));
					return;
				case 30:
					{
						if (3 <= b)
						{
							num = 51;
							break;
						}
						goto IL_0314;
					}
					IL_0314:
					num = 48;
					break;
					IL_04a5:
					num = 55;
					break;
					IL_07c1:
					num = 6;
					break;
					IL_048d:
					num = 17;
					break;
					IL_02d6:
					num = 0;
					break;
					IL_0215:
					num = 30;
					break;
					IL_0320:
					num = 9;
					break;
					IL_0529:
					num = 21;
					break;
					IL_032c:
					num = 24;
					break;
					IL_01fc:
					num = 15;
					break;
					IL_0366:
					num = 12;
					break;
					IL_0469:
					num = 44;
					break;
					IL_0714:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 18 : 14);
						break;
					}
					goto IL_02fc;
					IL_0199:
					num = 54;
					break;
					IL_0911:
					num = 10;
					break;
					IL_02fc:
					num = 37;
					break;
				}
			}
		}
	}
}
