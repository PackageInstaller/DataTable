namespace VGame.UniScript.Impl
{
	[Name("设置即将修改的Token", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/脚本")]
	[Game.Base.UniScript.CanvasCore.Design.Description("给Owner（VTuber）在Buff视图上预告即将修改指定Token的数量，用于UI提前显示待生效的Token变化。", "")]
	[MemoryPackable(GenerateType.Object)]
	public class TS_SetPreModifyToken : ATargetScriptBase, IMemoryPackable<TS_SetPreModifyToken>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class TS_SetPreModifyTokenFormatter : MemoryPackFormatter<TS_SetPreModifyToken>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TS_SetPreModifyToken value)
			{
				TS_SetPreModifyToken.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref TS_SetPreModifyToken value)
			{
				TS_SetPreModifyToken.Deserialize(ref reader, ref value);
			}
		}

		public ValueInput<cfg.token.ETokenType> type;

		public ValueInput<int> num;

		[NonSerialized]
		public FlowOutput output;

		static TS_SetPreModifyToken()
		{
			TS_SetPreModifyToken.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 5:
					if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
					{
						num = 4;
						continue;
					}
					return;
				case 1:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<TS_SetPreModifyToken>)(new TS_SetPreModifyTokenFormatter()));
					break;
				case 4:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
					return;
				default:
					if (!MemoryPackFormatterProvider.IsRegistered<TS_SetPreModifyToken>())
					{
						num = 1;
						continue;
					}
					break;
				case 3:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<TS_SetPreModifyToken[]>)(new ArrayFormatter<TS_SetPreModifyToken>()));
					goto IL_0061;
				case 0:
					{
						if (!MemoryPackFormatterProvider.IsRegistered<TS_SetPreModifyToken[]>())
						{
							num = 3;
							continue;
						}
						goto IL_0061;
					}
					IL_0061:
					num = 5;
					continue;
				}
				num = 0;
			}
		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TS_SetPreModifyToken? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref TS_SetPreModifyToken? value)
		{
			int num = 39;
			byte b = default;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
			int num2 = default;
			int num3 = default;
			byte b2 = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			while (true)
			{
				switch (num)
				{
				case 40:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 31;
						break;
					}
					goto IL_07bd;
				case 1:
					if (2 <= b)
					{
						num = 37;
						break;
					}
					goto IL_0836;
				case 44:
					if (4 <= b)
					{
						num = 12;
						break;
					}
					goto IL_035f;
				case 30:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_077c;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 25;
						break;
					}
					num3 = ((!MemoryPackSerializer.release) ? 7 : 7);
					num = 8;
					break;
				case 28:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = ExprUtility.Multiply((-1691519837), (0));
					inputPortValues = null;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_03ea;
				case 8:
					b2 = (byte)num3;
					num = ((b != b2) ? 27 : 42);
					break;
				case 3:
					value.nodeIndex = num2;
					return;
				case 34:
					if (7 <= b)
					{
						num = 32;
						break;
					}
					return;
				case 19:
					if (4 <= b)
					{
						num = 53;
						break;
					}
					goto IL_04e0;
				case 49:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 20;
						break;
					}
					goto IL_082a;
				case 13:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					_ = 7;
					goto IL_082a;
				case 54:
					if (3 <= b)
					{
						num = 22;
						break;
					}
					goto IL_02e7;
				case 26:
					if (6 <= b)
					{
						num = 24;
						break;
					}
					goto IL_054a;
				case 41:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 23;
						break;
					}
					goto IL_082a;
				case 45:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 11;
						break;
					}
					goto IL_082a;
				case 29:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 41;
						break;
					}
					goto IL_082a;
				case 37:
					value._name = text;
					goto IL_0836;
				case 47:
					if (3 <= b)
					{
						num = 55;
						break;
					}
					goto IL_094b;
				case 16:
					value._inputPortValues = inputPortValues;
					goto IL_00f3;
				case 50:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 17;
						break;
					}
					goto IL_082a;
				case 55:
					value._grouptag = grouptag;
					goto IL_094b;
				case 2:
					value = new TS_SetPreModifyToken();
					num = ((!MemoryPackSerializer.release) ? 40 : 48);
					break;
				case 24:
					value._inputPortValues = inputPortValues;
					goto IL_054a;
				case 14:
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
					goto IL_042e;
				case 43:
					if (5 <= b)
					{
						num = 35;
						break;
					}
					goto IL_07ed;
				case 5:
					value._UID = uID;
					goto IL_08c7;
				case 15:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(TS_SetPreModifyToken)), ((b2)), ((b)));
					return;
				case 11:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 13;
						break;
					}
					goto IL_082a;
				case 12:
					value._tag = text2;
					goto IL_035f;
				case 53:
					value._tag = text2;
					goto IL_04e0;
				case 31:
					value._UID = uID;
					goto IL_07bd;
				case 20:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 7)
					{
					}
					goto IL_082a;
				case 21:
					if (2 <= b)
					{
						num = 9;
						break;
					}
					goto IL_039d;
				case 51:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					goto IL_03ea;
				case 36:
					if (6 <= b)
					{
						num = 16;
						break;
					}
					goto IL_00f3;
				case 46:
					if (7 <= b)
					{
						num = 3;
						break;
					}
					return;
				case 17:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 45;
						break;
					}
					goto IL_082a;
				case 7:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 18;
						break;
					}
					goto IL_082a;
				case 32:
					value.nodeIndex = num2;
					return;
				case 48:
					if ((1) <= b)
					{
						num = 5;
						break;
					}
					goto IL_08c7;
				case 27:
					num = ((b <= b2) ? 6 : 15);
					break;
				case 22:
					value._grouptag = grouptag;
					goto IL_02e7;
				case 35:
					value._ID = iD;
					goto IL_07ed;
				case 25:
					value = null;
					return;
				case 4:
					if (value != null)
					{
						goto IL_042e;
					}
					goto IL_077c;
				case 6:
					num = ((value == null) ? 28 : 51);
					break;
				case 42:
					num = ((value == null) ? 30 : 14);
					break;
				case 18:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 50;
						break;
					}
					goto IL_082a;
				case 38:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num2;
					return;
				case 23:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 0;
						break;
					}
					goto IL_082a;
				case 9:
					value._name = text;
					goto IL_039d;
				case 0:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 49;
						break;
					}
					goto IL_082a;
				case 10:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 29;
						break;
					}
					goto IL_082a;
				case 33:
					value._ID = iD;
					goto IL_0623;
				case 52:
					{
						if (5 <= b)
						{
							num = 33;
							break;
						}
						goto IL_0623;
					}
					IL_077c:
					num = 2;
					break;
					IL_0623:
					num = 26;
					break;
					IL_082a:
					num = 4;
					break;
					IL_054a:
					num = 34;
					break;
					IL_02e7:
					num = 19;
					break;
					IL_035f:
					num = 43;
					break;
					IL_04e0:
					num = 52;
					break;
					IL_07bd:
					num = 21;
					break;
					IL_039d:
					num = 54;
					break;
					IL_08c7:
					num = 1;
					break;
					IL_07ed:
					num = 36;
					break;
					IL_042e:
					num = 38;
					break;
					IL_0836:
					num = 47;
					break;
					IL_00f3:
					num = 46;
					break;
					IL_03ea:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 7 : 10);
						break;
					}
					goto IL_082a;
					IL_094b:
					num = 44;
					break;
				}
			}
		}
	}
}
