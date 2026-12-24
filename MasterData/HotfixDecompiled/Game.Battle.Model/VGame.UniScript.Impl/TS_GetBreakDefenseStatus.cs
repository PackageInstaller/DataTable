namespace VGame.UniScript.Impl
{
	[Name("获取破防状态", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/脚本")]
	[Game.Base.UniScript.CanvasCore.Design.Description("获取Owner当前的破防状态。", "")]
	[MemoryPackable(GenerateType.Object)]
	public class TS_GetBreakDefenseStatus : ATargetScriptBase, IMemoryPackable<TS_GetBreakDefenseStatus>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class TS_GetBreakDefenseStatusFormatter : MemoryPackFormatter<TS_GetBreakDefenseStatus>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TS_GetBreakDefenseStatus value)
			{
				TS_GetBreakDefenseStatus.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref TS_GetBreakDefenseStatus value)
			{
				TS_GetBreakDefenseStatus.Deserialize(ref reader, ref value);
			}
		}

		static TS_GetBreakDefenseStatus()
		{
			TS_GetBreakDefenseStatus.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2222_default;
			__obf_state_2222_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<TS_GetBreakDefenseStatus>)(new TS_GetBreakDefenseStatusFormatter()));
				goto IL_0026;
			__obf_state_2222_1:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_2222_0;
				}
				return;
			__obf_state_2222_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_2222_default:
				if (!MemoryPackFormatterProvider.IsRegistered<TS_GetBreakDefenseStatus>())
				{
					goto __obf_state_2222_5;
				}
				goto IL_0026;
			__obf_state_2222_3:
				if (!MemoryPackFormatterProvider.IsRegistered<TS_GetBreakDefenseStatus[]>())
				{
					goto __obf_state_2222_4;
				}
				goto IL_0076;
			__obf_state_2222_4:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<TS_GetBreakDefenseStatus[]>)(new ArrayFormatter<TS_GetBreakDefenseStatus>()));
					goto IL_0076;
				}
			IL_0026:
				goto __obf_state_2222_3;
			IL_0076:
				goto __obf_state_2222_1;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TS_GetBreakDefenseStatus? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref TS_GetBreakDefenseStatus? value)
		{
			int num = 48;
			byte b = default;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
			int num2 = default;
			byte b2 = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 11:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 12;
						break;
					}
					goto IL_092c;
				case 41:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					goto IL_08d6;
				case 55:
					if (6 <= b)
					{
						num = 37;
						break;
					}
					goto IL_07bf;
				case 4:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 7)
					{
					}
					goto IL_092c;
				case 42:
					if (7 <= b)
					{
						num = 0;
						break;
					}
					return;
				case 31:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 34;
						break;
					}
					goto IL_092c;
				case 26:
					if (4 <= b)
					{
						num = 28;
						break;
					}
					goto IL_086a;
				case 30:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 4;
						break;
					}
					goto IL_092c;
				case 29:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(TS_GetBreakDefenseStatus)), ((b2)), ((b)));
					return;
				case 36:
					value._UID = uID;
					goto IL_02bd;
				case 21:
					if (2 <= b)
					{
						num = 18;
						break;
					}
					goto IL_01de;
				case 8:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 23;
						break;
					}
					goto IL_0920;
				case 23:
					value._tag = text2;
					goto IL_0920;
				case 27:
					value = null;
					return;
				case 22:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 49;
						break;
					}
					goto IL_092c;
				case 35:
					value._grouptag = grouptag;
					goto IL_0318;
				case 33:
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
					goto IL_02d9;
				case 13:
					value._grouptag = grouptag;
					goto IL_01ea;
				case 43:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 32;
						break;
					}
					goto IL_092c;
				case 17:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					inputPortValues = null;
					num2 = 0;
					goto IL_08d6;
				case 2:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 36;
						break;
					}
					goto IL_02bd;
				case 19:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 6;
						break;
					}
					goto IL_092c;
				case 38:
					value._inputPortValues = inputPortValues;
					goto IL_0241;
				case 1:
					value = new TS_GetBreakDefenseStatus();
					num = ((!MemoryPackSerializer.release) ? 3 : 2);
					break;
				case 12:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 22;
						break;
					}
					goto IL_092c;
				case 39:
					num = ((value == null) ? 15 : 33);
					break;
				case 7:
					num = ((b <= b2) ? 50 : 29);
					break;
				case 0:
					value.nodeIndex = num2;
					return;
				case 32:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 47;
						break;
					}
					goto IL_092c;
				case 5:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					_ = 7;
					goto IL_092c;
				case 52:
					if (value != null)
					{
						goto IL_02d9;
					}
					goto IL_08b3;
				case 9:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num2;
					return;
				case 37:
					value._inputPortValues = inputPortValues;
					goto IL_07bf;
				case 49:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 5;
						break;
					}
					goto IL_092c;
				case 15:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_08b3;
				case 25:
					if (3 <= b)
					{
						num = 13;
						break;
					}
					goto IL_01ea;
				case 46:
					value._ID = iD;
					goto IL_04b2;
				case 3:
					if ((1) <= b)
					{
						num = 51;
						break;
					}
					goto IL_070f;
				case 24:
					if (3 <= b)
					{
						num = 35;
						break;
					}
					goto IL_0318;
				case 53:
					value.nodeIndex = num2;
					return;
				case 20:
					if (2 <= b)
					{
						num = 45;
						break;
					}
					goto IL_07a3;
				case 44:
					if (5 <= b)
					{
						num = 10;
						break;
					}
					goto IL_00f3;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num3 = (MemoryPackSerializer.release ? 7 : 7);
						num = 16;
					}
					else
					{
						num = 27;
					}
					break;
				case 16:
					b2 = (byte)num3;
					num = ((b == b2) ? 39 : 7);
					break;
				case 6:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 11;
						break;
					}
					goto IL_092c;
				case 34:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 30;
						break;
					}
					goto IL_092c;
				case 40:
					if (7 <= b)
					{
						num = 53;
						break;
					}
					return;
				case 18:
					value._name = text;
					goto IL_01de;
				case 45:
					value._name = text;
					goto IL_07a3;
				case 10:
					value._ID = iD;
					goto IL_00f3;
				case 50:
					num = ((value == null) ? 17 : 41);
					break;
				case 28:
					value._tag = text2;
					goto IL_086a;
				case 51:
					value._UID = uID;
					goto IL_070f;
				case 14:
					if (6 <= b)
					{
						num = 38;
						break;
					}
					goto IL_0241;
				case 47:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 31;
						break;
					}
					goto IL_092c;
				case 54:
					{
						if (5 <= b)
						{
							num = 46;
							break;
						}
						goto IL_04b2;
					}
					IL_092c:
					num = 52;
					break;
					IL_01ea:
					num = 8;
					break;
					IL_02d9:
					num = 9;
					break;
					IL_0318:
					num = 26;
					break;
					IL_00f3:
					num = 14;
					break;
					IL_0920:
					num = 44;
					break;
					IL_07a3:
					num = 25;
					break;
					IL_070f:
					num = 20;
					break;
					IL_04b2:
					num = 55;
					break;
					IL_01de:
					num = 24;
					break;
					IL_08b3:
					num = 1;
					break;
					IL_02bd:
					num = 21;
					break;
					IL_07bf:
					num = 40;
					break;
					IL_086a:
					num = 54;
					break;
					IL_0241:
					num = 42;
					break;
					IL_08d6:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 43 : 19);
						break;
					}
					goto IL_092c;
				}
			}
		}
	}
}
