namespace VGame.UniScript.Impl
{
	[Name("添加Token", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/脚本")]
	[Game.Base.UniScript.CanvasCore.Design.Description("给Owner身上添加num个指定类型(type)的Token(用于VTuber爆点位)。", "")]
	[MemoryPackable(GenerateType.Object)]
	public class TS_AddToken : ATargetScriptBase, IMemoryPackable<TS_AddToken>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class TS_AddTokenFormatter : MemoryPackFormatter<TS_AddToken>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TS_AddToken value)
			{
				TS_AddToken.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref TS_AddToken value)
			{
				TS_AddToken.Deserialize(ref reader, ref value);
			}
		}

		public ValueInput<cfg.token.ETokenType> type;

		public ValueInput<int> num;

		[NonSerialized]
		public FlowOutput output;

		static TS_AddToken()
		{
			TS_AddToken.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 5:
					if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
					{
						num = 2;
						continue;
					}
					return;
				case 1:
					if (!MemoryPackFormatterProvider.IsRegistered<TS_AddToken[]>())
					{
						num = 3;
						continue;
					}
					break;
				case 3:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<TS_AddToken[]>)(new ArrayFormatter<TS_AddToken>()));
					break;
				case 2:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
					return;
				default:
					if (!MemoryPackFormatterProvider.IsRegistered<TS_AddToken>())
					{
						num = 4;
						continue;
					}
					goto IL_0098;
				case 4:
					{
						MemoryPackFormatterProvider.Register((MemoryPackFormatter<TS_AddToken>)(new TS_AddTokenFormatter()));
						goto IL_0098;
					}
					IL_0098:
					num = 1;
					continue;
				}
				num = 5;
			}
		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TS_AddToken? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref TS_AddToken? value)
		{
			int num = 5;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
			int num3 = default;
			string uID = default;
			string text2 = default;
			string grouptag = default;
			string text = default;
			byte b = default;
			byte b2 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 19:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num3 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					goto IL_068a;
				case 6:
					value._grouptag = grouptag;
					goto IL_07e0;
				case 21:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 43;
						break;
					}
					goto IL_025f;
				case 39:
					num = ((value != null) ? 50 : 41);
					break;
				case 34:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 49;
						break;
					}
					goto IL_025f;
				case 49:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 14;
						break;
					}
					goto IL_025f;
				case 25:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(TS_AddToken)), ((b2)), ((b)));
					return;
				case 42:
					value.nodeIndex = num3;
					return;
				case 54:
					value._grouptag = grouptag;
					goto IL_089e;
				case 8:
					if (7 <= b)
					{
						num = 42;
						break;
					}
					return;
				case 48:
					value._UID = uID;
					value._name = text2;
					value._grouptag = grouptag;
					value._tag = text;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num3;
					return;
				case 46:
					if (7 <= b)
					{
						num = 16;
						break;
					}
					return;
				case 3:
					num = ((b <= b2) ? 39 : 25);
					break;
				case 17:
					value._inputPortValues = inputPortValues;
					goto IL_0199;
				case 4:
					if (4 <= b)
					{
						num = 27;
						break;
					}
					goto IL_08df;
				case 12:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 53;
						break;
					}
					goto IL_025f;
				case 52:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 36;
						break;
					}
					goto IL_025f;
				case 30:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 0;
						break;
					}
					goto IL_025f;
				case 53:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					if (b != 7)
					{
					}
					goto IL_025f;
				case 33:
					if (2 <= b)
					{
						num = 55;
						break;
					}
					goto IL_01c2;
				case 15:
					if (value != null)
					{
						goto IL_068a;
					}
					goto IL_08f9;
				case 31:
					value._tag = text;
					goto IL_0730;
				case 9:
					value = null;
					return;
				case 43:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					_ = 7;
					goto IL_025f;
				case 38:
					value._ID = iD;
					goto IL_05e5;
				case 55:
					value._name = text2;
					goto IL_01c2;
				case 7:
					if (5 <= b)
					{
						num = 2;
						break;
					}
					goto IL_076e;
				case 51:
					if (6 <= b)
					{
						num = 17;
						break;
					}
					goto IL_0199;
				case 50:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num3 = value.nodeIndex;
					goto IL_06e2;
				case 24:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 26;
						break;
					}
					goto IL_0625;
				case 44:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					goto IL_08f9;
				case 35:
					if (4 <= b)
					{
						num = 31;
						break;
					}
					goto IL_0730;
				case 2:
					value._ID = iD;
					goto IL_076e;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num2 = (MemoryPackSerializer.release ? 7 : 7);
						num = 28;
					}
					else
					{
						num = 9;
					}
					break;
				case 18:
					value._UID = uID;
					goto IL_03cb;
				case 47:
					if (3 <= b)
					{
						num = 6;
						break;
					}
					goto IL_07e0;
				case 45:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 30;
						break;
					}
					goto IL_025f;
				case 16:
					value.nodeIndex = num3;
					return;
				case 10:
					num = ((value != null) ? 19 : 44);
					break;
				case 37:
					if (5 <= b)
					{
						num = 38;
						break;
					}
					goto IL_05e5;
				case 0:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 21;
						break;
					}
					goto IL_025f;
				case 29:
					value._name = text2;
					goto IL_07ec;
				case 22:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 18;
						break;
					}
					goto IL_03cb;
				case 27:
					value._tag = text;
					goto IL_08df;
				case 23:
					value = new TS_AddToken();
					num = (MemoryPackSerializer.release ? 22 : 24);
					break;
				case 40:
					if (3 <= b)
					{
						num = 54;
						break;
					}
					goto IL_089e;
				case 11:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 34;
						break;
					}
					goto IL_025f;
				case 36:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 45;
						break;
					}
					goto IL_025f;
				case 32:
					value._inputPortValues = inputPortValues;
					goto IL_0762;
				case 20:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 11;
						break;
					}
					goto IL_025f;
				case 41:
					uID = null;
					text2 = null;
					grouptag = null;
					text = null;
					iD = ExprUtility.Multiply((-1691519837), (0));
					inputPortValues = null;
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_06e2;
				case 14:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 12;
						break;
					}
					goto IL_025f;
				case 13:
					if (2 <= b)
					{
						num = 29;
						break;
					}
					goto IL_07ec;
				case 26:
					value._UID = uID;
					goto IL_0625;
				case 28:
					b2 = (byte)num2;
					num = ((b == b2) ? 10 : 3);
					break;
				case 1:
					{
						if (6 <= b)
						{
							num = 32;
							break;
						}
						goto IL_0762;
					}
					IL_0730:
					num = 7;
					break;
					IL_08f9:
					num = 23;
					break;
					IL_01c2:
					num = 40;
					break;
					IL_0762:
					num = 8;
					break;
					IL_025f:
					num = 15;
					break;
					IL_07ec:
					num = 47;
					break;
					IL_08df:
					num = 37;
					break;
					IL_0199:
					num = 46;
					break;
					IL_03cb:
					num = 13;
					break;
					IL_07e0:
					num = 4;
					break;
					IL_0625:
					num = 33;
					break;
					IL_06e2:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 20 : 52);
						break;
					}
					goto IL_025f;
					IL_068a:
					num = 48;
					break;
					IL_089e:
					num = 35;
					break;
					IL_076e:
					num = 51;
					break;
					IL_05e5:
					num = 1;
					break;
				}
			}
		}
	}
}
