namespace VGame.Battle.Model
{
	[Name("获取队伍激活的特性总数", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/脚本")]
	[MemoryPackable(GenerateType.Object)]
	public class TS_GetActiveFeatureCnt : ATargetScriptBase, IMemoryPackable<TS_GetActiveFeatureCnt>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class TS_GetActiveFeatureCntFormatter : MemoryPackFormatter<TS_GetActiveFeatureCnt>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TS_GetActiveFeatureCnt value)
			{
				TS_GetActiveFeatureCnt.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref TS_GetActiveFeatureCnt value)
			{
				TS_GetActiveFeatureCnt.Deserialize(ref reader, ref value);
			}
		}

		static TS_GetActiveFeatureCnt()
		{
			TS_GetActiveFeatureCnt.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2423_default;
			__obf_state_2423_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<TS_GetActiveFeatureCnt[]>)(new ArrayFormatter<TS_GetActiveFeatureCnt>()));
				goto IL_006c;
			__obf_state_2423_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<TS_GetActiveFeatureCnt>)(new TS_GetActiveFeatureCntFormatter()));
				goto IL_0084;
			__obf_state_2423_3:
				if (!MemoryPackFormatterProvider.IsRegistered<TS_GetActiveFeatureCnt[]>())
				{
					goto __obf_state_2423_5;
				}
				goto IL_006c;
			__obf_state_2423_default:
				if (!MemoryPackFormatterProvider.IsRegistered<TS_GetActiveFeatureCnt>())
				{
					goto __obf_state_2423_0;
				}
				goto IL_0084;
			__obf_state_2423_1:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_2423_4;
				}
				return;
			__obf_state_2423_4:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
					return;
				}
			IL_0084:
				goto __obf_state_2423_3;
			IL_006c:
				goto __obf_state_2423_1;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TS_GetActiveFeatureCnt? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref TS_GetActiveFeatureCnt? value)
		{
			int num = 7;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
			int num2 = default;
			byte b = default;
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
				case 47:
					value._UID = uID;
					goto IL_060f;
				case 17:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num2;
					return;
				case 34:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 4;
						break;
					}
					goto IL_0657;
				case 31:
					if (6 <= b)
					{
						num = 45;
						break;
					}
					goto IL_0764;
				case 46:
					value.nodeIndex = num2;
					return;
				case 8:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 25;
						break;
					}
					goto IL_0657;
				case 33:
					value._ID = iD;
					goto IL_06b8;
				case 10:
					value._grouptag = grouptag;
					goto IL_0432;
				case 49:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 16;
						break;
					}
					goto IL_0657;
				case 41:
					value._inputPortValues = inputPortValues;
					goto IL_063f;
				case 52:
					value = null;
					return;
				case 27:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(TS_GetActiveFeatureCnt)), ((b2)), ((b)));
					return;
				case 40:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 8;
						break;
					}
					goto IL_0657;
				case 14:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 36;
						break;
					}
					goto IL_0657;
				case 25:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 3;
						break;
					}
					goto IL_0657;
				case 6:
					if (3 <= b)
					{
						num = 26;
						break;
					}
					goto IL_05cc;
				case 12:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_043e;
				case 42:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					goto IL_0845;
				case 22:
					value._UID = uID;
					goto IL_00f3;
				case 23:
					num = ((value != null) ? 44 : 12);
					break;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 52;
						break;
					}
					num3 = ((!MemoryPackSerializer.release) ? 7 : 7);
					num = 15;
					break;
				case 39:
					if (4 <= b)
					{
						num = 37;
						break;
					}
					goto IL_04ed;
				case 15:
					b2 = (byte)num3;
					num = ((b == b2) ? 23 : 54);
					break;
				case 48:
					if (2 <= b)
					{
						num = 21;
						break;
					}
					goto IL_06ef;
				case 36:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 40;
						break;
					}
					goto IL_0657;
				case 29:
					value._tag = text2;
					goto IL_04cc;
				case 43:
					if (3 <= b)
					{
						num = 10;
						break;
					}
					goto IL_0432;
				case 11:
					if (7 <= b)
					{
						num = 46;
						break;
					}
					return;
				case 18:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					_ = 7;
					goto IL_0657;
				case 24:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 47;
						break;
					}
					goto IL_060f;
				case 51:
					value = new TS_GetActiveFeatureCnt();
					num = (MemoryPackSerializer.release ? 24 : 19);
					break;
				case 38:
					num = ((value == null) ? 0 : 42);
					break;
				case 30:
					value._ID = iD;
					goto IL_02d9;
				case 21:
					value._name = text;
					goto IL_06ef;
				case 45:
					value._inputPortValues = inputPortValues;
					goto IL_0764;
				case 9:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 29;
						break;
					}
					goto IL_04cc;
				case 20:
					if (value != null)
					{
						goto IL_01f0;
					}
					goto IL_043e;
				case 19:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 22;
						break;
					}
					goto IL_00f3;
				case 53:
					if (7 <= b)
					{
						num = 1;
						break;
					}
					return;
				case 32:
					if (6 <= b)
					{
						num = 41;
						break;
					}
					goto IL_063f;
				case 2:
					if (5 <= b)
					{
						num = 33;
						break;
					}
					goto IL_06b8;
				case 5:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 34;
						break;
					}
					goto IL_0657;
				case 26:
					value._grouptag = grouptag;
					goto IL_05cc;
				case 0:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					inputPortValues = null;
					num2 = 0;
					goto IL_0845;
				case 4:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 49;
						break;
					}
					goto IL_0657;
				case 54:
					num = ((b > b2) ? 27 : 38);
					break;
				case 28:
					value._name = text;
					goto IL_04c0;
				case 1:
					value.nodeIndex = num2;
					return;
				case 37:
					value._tag = text2;
					goto IL_04ed;
				case 50:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 18;
						break;
					}
					goto IL_0657;
				case 16:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 50;
						break;
					}
					goto IL_0657;
				case 35:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 14;
						break;
					}
					goto IL_0657;
				case 13:
					if (2 <= b)
					{
						num = 28;
						break;
					}
					goto IL_04c0;
				case 44:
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
					goto IL_01f0;
				case 55:
					if (5 <= b)
					{
						num = 30;
						break;
					}
					goto IL_02d9;
				case 3:
					{
						((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
						if (b != 7)
						{
						}
						goto IL_0657;
					}
					IL_06b8:
					num = 31;
					break;
					IL_04c0:
					num = 6;
					break;
					IL_00f3:
					num = 13;
					break;
					IL_0845:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 35 : 5);
						break;
					}
					goto IL_0657;
					IL_043e:
					num = 51;
					break;
					IL_01f0:
					num = 17;
					break;
					IL_02d9:
					num = 32;
					break;
					IL_05cc:
					num = 9;
					break;
					IL_0764:
					num = 11;
					break;
					IL_04cc:
					num = 2;
					break;
					IL_060f:
					num = 48;
					break;
					IL_06ef:
					num = 43;
					break;
					IL_063f:
					num = 53;
					break;
					IL_04ed:
					num = 55;
					break;
					IL_0657:
					num = 20;
					break;
					IL_0432:
					num = 39;
					break;
				}
			}
		}
	}
}
