namespace VGame.UniScript.Impl
{
	[Name("Switch Random Result", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("Flow Controllers/Switchers")]
	[Game.Base.UniScript.CanvasCore.Design.Description("Switch Random Result", "")]
	[HasRefreshButton]
	[MemoryPackable(GenerateType.Object)]
	public class SwitchRandResult : FlowControlNode, IMemoryPackable<SwitchRandResult>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class SwitchRandResultFormatter : MemoryPackFormatter<SwitchRandResult>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref SwitchRandResult value)
			{
				SwitchRandResult.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref SwitchRandResult value)
			{
				SwitchRandResult.Deserialize(ref reader, ref value);
			}
		}

		[ExposeField]
		[fsSerializeAs("e")]
		[MemoryPackOrder(0)]
		public cfg.numeric.EExpression expression;

		static SwitchRandResult()
		{
			SwitchRandResult.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
			int num = 5;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (!MemoryPackFormatterProvider.IsRegistered<cfg.numeric.EExpression>())
					{
						num = 7;
						continue;
					}
					return;
				case 4:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<SwitchRandResult>)(new SwitchRandResultFormatter()));
					break;
				case 3:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<SwitchRandResult[]>)(new ArrayFormatter<SwitchRandResult>()));
					goto IL_005a;
				case 2:
					if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
					{
						num = 6;
						continue;
					}
					goto IL_0039;
				case 1:
					if (!MemoryPackFormatterProvider.IsRegistered<SwitchRandResult[]>())
					{
						num = 3;
						continue;
					}
					goto IL_005a;
				default:
					if (!MemoryPackFormatterProvider.IsRegistered<SwitchRandResult>())
					{
						num = 4;
						continue;
					}
					break;
				case 7:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.numeric.EExpression>)(new UnmanagedFormatter<cfg.numeric.EExpression>()));
					return;
				case 6:
					{
						MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
						goto IL_0039;
					}
					IL_005a:
					num = 2;
					continue;
					IL_0039:
					num = 0;
					continue;
				}
				num = 1;
			}
		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref SwitchRandResult? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref SwitchRandResult? value)
		{
			int num = 32;
			cfg.numeric.EExpression eExpression = default;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
			int num2 = default;
			byte b = default;
			byte b2 = default;
			string uID = default;
			string text2 = default;
			string grouptag = default;
			string text = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 14:
					value.expression = eExpression;
					goto IL_01ae;
				case 6:
					value._UID = uID;
					value._name = text2;
					value._grouptag = grouptag;
					value._tag = text;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.expression = eExpression;
					value.nodeIndex = num2;
					return;
				case 42:
					if (3 <= b)
					{
						num = 16;
						break;
					}
					goto IL_0198;
				case 22:
					if (7 <= b)
					{
						num = 28;
						break;
					}
					goto IL_06ab;
				case 53:
					if (2 <= b)
					{
						num = 59;
						break;
					}
					goto IL_09b4;
				case 24:
					value._UID = uID;
					goto IL_0691;
				case 23:
					value._inputPortValues = inputPortValues;
					goto IL_0440;
				case 50:
					uID = null;
					text2 = null;
					grouptag = null;
					text = null;
					iD = 0;
					inputPortValues = null;
					eExpression = (cfg.numeric.EExpression)ExprUtility.Multiply((-1691519837), (0));
					num2 = 0;
					goto IL_02ed;
				case 9:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 4;
						break;
					}
					goto IL_0513;
				case 35:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 29;
						break;
					}
					goto IL_0513;
				case 34:
					value._ID = iD;
					goto IL_0469;
				case 61:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 9;
						break;
					}
					goto IL_0513;
				case 51:
					num = ((b <= b2) ? 39 : 49);
					break;
				case 31:
					value._inputPortValues = inputPortValues;
					goto IL_0382;
				case 59:
					value._name = text2;
					goto IL_09b4;
				case 1:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					_ = 8;
					goto IL_0513;
				case 45:
					if (8 <= b)
					{
						num = 38;
						break;
					}
					return;
				case 37:
					if (6 <= b)
					{
						num = 31;
						break;
					}
					goto IL_0382;
				case 27:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.numeric.EExpression>(out eExpression);
					if (b != 7)
					{
						num = 21;
						break;
					}
					goto IL_0513;
				case 25:
					value = new SwitchRandResult();
					num = (MemoryPackSerializer.release ? 46 : 3);
					break;
				case 49:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(SwitchRandResult)), ((b2)), ((b)));
					return;
				case 21:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 8)
					{
					}
					goto IL_0513;
				case 38:
					value.nodeIndex = num2;
					return;
				case 11:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 40;
						break;
					}
					goto IL_0513;
				case 10:
					value._ID = iD;
					goto IL_017c;
				case 55:
					if (7 <= b)
					{
						num = 14;
						break;
					}
					goto IL_01ae;
				case 44:
					if (3 <= b)
					{
						num = 15;
						break;
					}
					goto IL_0a05;
				case 40:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 61;
						break;
					}
					goto IL_0513;
				case 0:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 26;
						break;
					}
					goto IL_0513;
				case 48:
					value._tag = text;
					goto IL_0304;
				case 52:
					if (5 <= b)
					{
						num = 34;
						break;
					}
					goto IL_0469;
				case 30:
					if (value != null)
					{
						goto IL_0310;
					}
					goto IL_0910;
				case 13:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 11;
						break;
					}
					goto IL_0513;
				case 4:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 27;
						break;
					}
					goto IL_0513;
				case 29:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 54;
						break;
					}
					goto IL_0513;
				case 33:
					value = null;
					return;
				case 41:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.numeric.EExpression, int>(out eExpression, out num2);
					goto IL_0910;
				case 26:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.numeric.EExpression>(out eExpression);
					if (b != 7)
					{
						num = 1;
						break;
					}
					goto IL_0513;
				case 15:
					value._grouptag = grouptag;
					goto IL_0a05;
				case 17:
					value._tag = text;
					goto IL_04c2;
				case 28:
					value.expression = eExpression;
					goto IL_06ab;
				case 39:
					num = ((value != null) ? 12 : 50);
					break;
				case 56:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					eExpression = value.expression;
					num2 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.numeric.EExpression>(out eExpression);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_0310;
				case 47:
					if (8 <= b)
					{
						num = 36;
						break;
					}
					return;
				case 58:
					if (4 <= b)
					{
						num = 17;
						break;
					}
					goto IL_04c2;
				case 19:
					if (5 <= b)
					{
						num = 10;
						break;
					}
					goto IL_017c;
				case 46:
					if ((1) <= b)
					{
						num = 24;
						break;
					}
					goto IL_0691;
				case 3:
					if ((1) <= b)
					{
						num = 18;
						break;
					}
					goto IL_02e1;
				case 7:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 48;
						break;
					}
					goto IL_0304;
				case 43:
					value._name = text2;
					goto IL_01ba;
				case 2:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 35;
						break;
					}
					goto IL_0513;
				case 16:
					value._grouptag = grouptag;
					goto IL_0198;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 33;
						break;
					}
					num3 = ((!MemoryPackSerializer.release) ? 8 : 8);
					num = 60;
					break;
				case 8:
					num = ((value != null) ? 56 : 41);
					break;
				case 36:
					value.nodeIndex = num2;
					return;
				case 18:
					value._UID = uID;
					goto IL_02e1;
				case 20:
					if (6 <= b)
					{
						num = 23;
						break;
					}
					goto IL_0440;
				case 12:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					eExpression = value.expression;
					num2 = value.nodeIndex;
					goto IL_02ed;
				case 60:
					b2 = (byte)num3;
					num = ((b != b2) ? 51 : 8);
					break;
				case 54:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 5;
						break;
					}
					goto IL_0513;
				case 57:
					if (2 <= b)
					{
						num = 43;
						break;
					}
					goto IL_01ba;
				case 5:
					{
						((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
						if (b != 5)
						{
							num = 0;
							break;
						}
						goto IL_0513;
					}
					IL_0440:
					num = 55;
					break;
					IL_0691:
					num = 53;
					break;
					IL_01ba:
					num = 42;
					break;
					IL_0382:
					num = 22;
					break;
					IL_02e1:
					num = 57;
					break;
					IL_09b4:
					num = 44;
					break;
					IL_0469:
					num = 37;
					break;
					IL_04c2:
					num = 52;
					break;
					IL_06ab:
					num = 45;
					break;
					IL_0310:
					num = 6;
					break;
					IL_0910:
					num = 25;
					break;
					IL_0304:
					num = 19;
					break;
					IL_02ed:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 2 : 13);
						break;
					}
					goto IL_0513;
					IL_01ae:
					num = 47;
					break;
					IL_0a05:
					num = 58;
					break;
					IL_0198:
					num = 7;
					break;
					IL_017c:
					num = 20;
					break;
					IL_0513:
					num = 30;
					break;
				}
			}
		}
	}
}
