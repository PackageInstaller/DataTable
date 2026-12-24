namespace VGame.UniScript.Impl
{
	[Name("获取Expression结果", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame")]
	[Game.Base.UniScript.CanvasCore.Design.Description("按指定表达式(Expression)对Owner进行公式计算，输出计算结果。", "")]
	[HasRefreshButton]
	[MemoryPackable(GenerateType.Object)]
	public class TS_GetExpressionResult : ATargetScriptBase, IMemoryPackable<TS_GetExpressionResult>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class TS_GetExpressionResultFormatter : MemoryPackFormatter<TS_GetExpressionResult>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TS_GetExpressionResult value)
			{
				TS_GetExpressionResult.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref TS_GetExpressionResult value)
			{
				TS_GetExpressionResult.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("exp")]
		[MemoryPackOrder(0)]
		public cfg.numeric.EExpression expression;

		public override string name => ZString.Concat((string)("公式:"), (string)(((cfg.numeric.EExpression)((int)expression)).ToLabelString()));

		static TS_GetExpressionResult()
		{
			TS_GetExpressionResult.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2226_default;
			__obf_state_2226_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.numeric.EExpression>)(new UnmanagedFormatter<cfg.numeric.EExpression>()));
				return;
			__obf_state_2226_6:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<TS_GetExpressionResult[]>)(new ArrayFormatter<TS_GetExpressionResult>()));
				goto IL_00b1;
			__obf_state_2226_7:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_2226_0;
				}
				goto IL_0090;
			__obf_state_2226_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				goto IL_0090;
			__obf_state_2226_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<TS_GetExpressionResult>)(new TS_GetExpressionResultFormatter()));
				goto IL_00bc;
			__obf_state_2226_default:
				if (!MemoryPackFormatterProvider.IsRegistered<TS_GetExpressionResult>())
				{
					goto __obf_state_2226_5;
				}
				goto IL_00bc;
			__obf_state_2226_1:
				if (!MemoryPackFormatterProvider.IsRegistered<TS_GetExpressionResult[]>())
				{
					goto __obf_state_2226_6;
				}
				goto IL_00b1;
			__obf_state_2226_2:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<cfg.numeric.EExpression>())
					{
						goto __obf_state_2226_4;
					}
					return;
				}
			IL_0090:
				goto __obf_state_2226_2;
			IL_00b1:
				goto __obf_state_2226_7;
			IL_00bc:
				goto __obf_state_2226_1;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TS_GetExpressionResult? value) where TBufferWriter : class, IBufferWriter<byte>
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
			writer.WriteUnmanaged(in value.expression, in value.nodeIndex);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref TS_GetExpressionResult? value)
		{
			int num = 61;
			byte b = default;
			cfg.numeric.EExpression eExpression = default;
			Dictionary<string, object> inputPortValues = default;
			int num2 = default;
			byte b2 = default;
			int num3 = default;
			string uID = default;
			string grouptag = default;
			string text2 = default;
			int iD = default;
			string text = default;
			while (true)
			{
				switch (num)
				{
				case 54:
					if (4 <= b)
					{
						num = 58;
						break;
					}
					goto IL_06e7;
				case 8:
					if (6 <= b)
					{
						num = 12;
						break;
					}
					goto IL_0510;
				case 6:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 24;
						break;
					}
					goto IL_04ad;
				case 46:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.numeric.EExpression>(out eExpression);
					if (b != 7)
					{
						num = 57;
						break;
					}
					goto IL_04ad;
				case 29:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 23;
						break;
					}
					goto IL_04ad;
				case 38:
					if (5 <= b)
					{
						num = 53;
						break;
					}
					goto IL_0889;
				case 47:
					if (8 <= b)
					{
						num = 60;
						break;
					}
					return;
				case 50:
					value._grouptag = grouptag;
					goto IL_054d;
				case 20:
					value._tag = text2;
					goto IL_07d0;
				case 21:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 34;
						break;
					}
					goto IL_04ad;
				case 57:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 8)
					{
					}
					goto IL_04ad;
				case 10:
					if (5 <= b)
					{
						num = 17;
						break;
					}
					goto IL_023b;
				case 60:
					value.nodeIndex = num2;
					return;
				case 28:
					if (4 <= b)
					{
						num = 20;
						break;
					}
					goto IL_07d0;
				case 36:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 0;
						break;
					}
					goto IL_04ad;
				case 40:
					b2 = (byte)num3;
					num = ((b != b2) ? 19 : 13);
					break;
				case 41:
					if (3 <= b)
					{
						num = 52;
						break;
					}
					goto IL_08b1;
				case 43:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 9;
						break;
					}
					goto IL_0623;
				case 14:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					eExpression = value.expression;
					num2 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.numeric.EExpression>(out eExpression);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_03fd;
				case 13:
					num = ((value != null) ? 14 : 35);
					break;
				case 30:
					value._inputPortValues = inputPortValues;
					goto IL_06f3;
				case 11:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					eExpression = value.expression;
					num2 = value.nodeIndex;
					goto IL_010b;
				case 22:
					value._UID = uID;
					goto IL_0669;
				case 3:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 31;
						break;
					}
					goto IL_04ad;
				case 16:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 36;
						break;
					}
					goto IL_04ad;
				case 15:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 16;
						break;
					}
					goto IL_04ad;
				case 39:
					if (2 <= b)
					{
						num = 33;
						break;
					}
					goto IL_06a3;
				case 18:
					if (8 <= b)
					{
						num = 48;
						break;
					}
					return;
				case 42:
					value._name = text;
					goto IL_08f2;
				case 55:
					if (7 <= b)
					{
						num = 27;
						break;
					}
					goto IL_0617;
				case 5:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 21;
						break;
					}
					goto IL_04ad;
				case 23:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 6;
						break;
					}
					goto IL_04ad;
				case 0:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 5;
						break;
					}
					goto IL_04ad;
				case 4:
					if (3 <= b)
					{
						num = 50;
						break;
					}
					goto IL_054d;
				case 45:
					if (2 <= b)
					{
						num = 42;
						break;
					}
					goto IL_08f2;
				case 49:
					value.expression = eExpression;
					goto IL_014f;
				case 37:
					value = new TS_GetExpressionResult();
					num = ((!MemoryPackSerializer.release) ? 51 : 43);
					break;
				case 34:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.numeric.EExpression>(out eExpression);
					if (b != 7)
					{
						num = 25;
						break;
					}
					goto IL_04ad;
				case 53:
					value._ID = iD;
					goto IL_0889;
				case 1:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					inputPortValues = null;
					eExpression = (cfg.numeric.EExpression)(0);
					num2 = 0;
					goto IL_010b;
				case 9:
					value._UID = uID;
					goto IL_0623;
				case 27:
					value.expression = eExpression;
					goto IL_0617;
				case 19:
					num = ((b > b2) ? 56 : 44);
					break;
				case 58:
					value._tag = text2;
					goto IL_06e7;
				case 33:
					value._name = text;
					goto IL_06a3;
				case 25:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					_ = 8;
					goto IL_04ad;
				case 35:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.numeric.EExpression, int>(out eExpression, out num2);
					goto IL_0a11;
				case 59:
					value = null;
					return;
				case 56:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(TS_GetExpressionResult)), ((b2)), ((b)));
					return;
				case 7:
					if (6 <= b)
					{
						num = 30;
						break;
					}
					goto IL_06f3;
				case 26:
					if (value != null)
					{
						goto IL_03fd;
					}
					goto IL_0a11;
				case 31:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 46;
						break;
					}
					goto IL_04ad;
				case 32:
					if (7 <= b)
					{
						num = 49;
						break;
					}
					goto IL_014f;
				case 24:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 3;
						break;
					}
					goto IL_04ad;
				case 12:
					value._inputPortValues = inputPortValues;
					goto IL_0510;
				case 2:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.expression = eExpression;
					value.nodeIndex = num2;
					return;
				case 17:
					value._ID = iD;
					goto IL_023b;
				case 51:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 22;
						break;
					}
					goto IL_0669;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 59;
						break;
					}
					num3 = (MemoryPackSerializer.release ? 8 : 8);
					num = 40;
					break;
				case 48:
					value.nodeIndex = num2;
					return;
				case 52:
					value._grouptag = grouptag;
					goto IL_08b1;
				case 44:
					{
						num = ((value == null) ? 1 : 11);
						break;
					}
					IL_06f3:
					num = 55;
					break;
					IL_04ad:
					num = 26;
					break;
					IL_03fd:
					num = 2;
					break;
					IL_0623:
					num = 45;
					break;
					IL_0889:
					num = 8;
					break;
					IL_08b1:
					num = 54;
					break;
					IL_0a11:
					num = 37;
					break;
					IL_06e7:
					num = 10;
					break;
					IL_014f:
					num = 18;
					break;
					IL_0510:
					num = 32;
					break;
					IL_023b:
					num = 7;
					break;
					IL_0617:
					num = 47;
					break;
					IL_08f2:
					num = 4;
					break;
					IL_06a3:
					num = 41;
					break;
					IL_07d0:
					num = 38;
					break;
					IL_0669:
					num = 39;
					break;
					IL_010b:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 15 : 29);
						break;
					}
					goto IL_04ad;
					IL_054d:
					num = 28;
					break;
				}
			}
		}
	}
}
