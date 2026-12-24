namespace cfg.script
{
	[Serializable]
	[MemoryPackable(GenerateType.Object)]
	[Name("格子强化类型", 0)]
	public class CT_CheckChessBuffCell : CConditionTask, IMemoryPackable<CT_CheckChessBuffCell>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class CT_CheckChessBuffCellFormatter : MemoryPackFormatter<CT_CheckChessBuffCell>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CT_CheckChessBuffCell value)
			{
				CT_CheckChessBuffCell.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref CT_CheckChessBuffCell value)
			{
				cfg.script.CT_CheckChessBuffCell.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("b")]
		[LubanName("BuffType")]
		[MemoryPackOrder(0)]
		public cfg.Board.ECellBuff BuffType;

		public const int __ID__ = -1238669032;

		[MemoryPackConstructor]
		public CT_CheckChessBuffCell()
		{
		}

		public CT_CheckChessBuffCell(ByteBuf _buf)
			: base(_buf)
		{
			BuffType = (cfg.Board.ECellBuff)((ByteBuf)(_buf)).ReadInt();
		}

		public static CT_CheckChessBuffCell DeserializeCT_CheckChessBuffCell(ByteBuf _buf)
		{
			return new CT_CheckChessBuffCell(_buf);
		}

		public override int GetTypeId()
		{
			return -1238669032;
		}

		public override void Resolve(Dictionary<string, object> _tables)
		{
			((cfg.script.CConditionTask)(this)).Resolve((Dictionary<string, object>)(_tables));
		}

		public override void TranslateText(Func<string, string, string> translator)
		{
			((cfg.script.CConditionTask)(this)).TranslateText((Func<string, string, string>)(translator));
		}

		public override string ToString()
		{
			string[] array = new string[5];
			array[ExprUtility.Multiply((-1691519837), (0))] = "{ Invert:";
			array[1] = Invert.ToString();
			array[2] = ",BuffType:";
			array[3] = BuffType.ToString();
			array[4] = ",}";
			return string.Concat(array);
		}

		public new string DisplayName()
		{
			return ToString();
		}

		static CT_CheckChessBuffCell()
		{
			cfg.script.CT_CheckChessBuffCell.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2008_default;
			__obf_state_2008_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.script.CT_CheckChessBuffCell>)(new CT_CheckChessBuffCellFormatter()));
				goto IL_0074;
			__obf_state_2008_3:
				if (!MemoryPackFormatterProvider.IsRegistered<cfg.script.CT_CheckChessBuffCell[]>())
				{
					goto __obf_state_2008_2;
				}
				goto IL_007c;
			__obf_state_2008_0:
				if (!MemoryPackFormatterProvider.IsRegistered<cfg.Board.ECellBuff>())
				{
					goto __obf_state_2008_5;
				}
				return;
			__obf_state_2008_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.script.CT_CheckChessBuffCell[]>)(new ArrayFormatter<CT_CheckChessBuffCell>()));
				goto IL_007c;
			__obf_state_2008_default:
				if (!MemoryPackFormatterProvider.IsRegistered<cfg.script.CT_CheckChessBuffCell>())
				{
					goto __obf_state_2008_4;
				}
				goto IL_0074;
			__obf_state_2008_5:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.Board.ECellBuff>)(new UnmanagedFormatter<cfg.Board.ECellBuff>()));
					return;
				}
			IL_007c:
				goto __obf_state_2008_0;
			IL_0074:
				goto __obf_state_2008_3;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CT_CheckChessBuffCell? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 3 : 3);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled, in value.Invert, in value.BuffType);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CT_CheckChessBuffCell? value)
		{
			int num = 11;
			cfg.Board.ECellBuff buffType = default;
			byte b = default;
			byte b2 = default;
			bool isUserDisabled = default;
			bool invert = default;
			int num2 = default;
			CT_CheckChessBuffCell cT_CheckChessBuffCell = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.Board.ECellBuff>(out buffType);
					_ = 3;
					goto IL_04c4;
				case 22:
					num = ((b > b2) ? 28 : 23);
					break;
				case 27:
					value.BuffType = buffType;
					goto IL_030b;
				case 16:
					if (3 <= b)
					{
						num = 17;
						break;
					}
					goto IL_030b;
				case 21:
					isUserDisabled = (byte)(0) != 0;
					invert = (byte)(0) != 0;
					buffType = (cfg.Board.ECellBuff)(0);
					goto IL_032d;
				case 30:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					if (b != 2)
					{
						num = 2;
						break;
					}
					goto IL_04c4;
				case 20:
					num = ((value == null) ? 32 : 14);
					break;
				case 29:
					return;
				case 32:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, bool, cfg.Board.ECellBuff>(out isUserDisabled, out invert, out buffType);
					goto IL_0344;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 12;
						break;
					}
					num2 = (MemoryPackSerializer.release ? 3 : 3);
					num = 3;
					break;
				case 15:
					value._isUserDisabled = isUserDisabled;
					value.Invert = invert;
					value.BuffType = buffType;
					goto IL_030b;
				case 3:
					b2 = (byte)num2;
					num = ((b == b2) ? 20 : 22);
					break;
				case 14:
					isUserDisabled = value._isUserDisabled;
					invert = value.Invert;
					buffType = value.BuffType;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.Board.ECellBuff>(out buffType);
					goto IL_0350;
				case 13:
					if (value == null)
					{
						goto IL_0344;
					}
					goto IL_0350;
				case 0:
					isUserDisabled = value._isUserDisabled;
					invert = value.Invert;
					buffType = value.BuffType;
					goto IL_032d;
				case 28:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(CT_CheckChessBuffCell)), ((b2)), ((b)));
					goto IL_030b;
				case 12:
					value = null;
					goto IL_030b;
				case 8:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					if (b != 2)
					{
						num = 1;
						break;
					}
					goto IL_04c4;
				case 24:
					value._isUserDisabled = isUserDisabled;
					goto IL_02cc;
				case 6:
					if (3 <= b)
					{
						num = 27;
						break;
					}
					goto IL_030b;
				case 25:
					value.Invert = invert;
					goto IL_047d;
				case 31:
					value = new CT_CheckChessBuffCell();
					num = ((!MemoryPackSerializer.release) ? 34 : 7);
					break;
				case 7:
					if ((1) <= b)
					{
						num = 5;
						break;
					}
					goto IL_00ef;
				case 19:
					if (2 <= b)
					{
						num = 25;
						break;
					}
					goto IL_047d;
				case 5:
					value._isUserDisabled = isUserDisabled;
					goto IL_00ef;
				case 17:
					value.BuffType = buffType;
					goto IL_030b;
				case 18:
				{
					CT_CheckChessBuffCell? obj = value;
					if (obj == null)
					{
						cT_CheckChessBuffCell = obj;
						num = 29;
					}
					else
					{
						cT_CheckChessBuffCell = obj;
						num = 9;
					}
					break;
				}
				case 2:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.Board.ECellBuff>(out buffType);
					if (b != 3)
					{
					}
					goto IL_04c4;
				case 4:
					if (2 <= b)
					{
						num = 33;
						break;
					}
					goto IL_0381;
				case 23:
					num = ((value == null) ? 21 : 0);
					break;
				case 26:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != (1))
					{
						num = 30;
						break;
					}
					goto IL_04c4;
				case 33:
					value.Invert = invert;
					goto IL_0381;
				case 10:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != (1))
					{
						num = 8;
						break;
					}
					goto IL_04c4;
				case 34:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 24;
						break;
					}
					goto IL_02cc;
				case 9:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(cT_CheckChessBuffCell)).OnAfterDeserialize();
						return;
					}
					IL_032d:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 10 : 26);
						break;
					}
					goto IL_04c4;
					IL_0381:
					num = 6;
					break;
					IL_030b:
					num = 18;
					break;
					IL_00ef:
					num = 4;
					break;
					IL_0344:
					num = 31;
					break;
					IL_047d:
					num = 16;
					break;
					IL_02cc:
					num = 19;
					break;
					IL_04c4:
					num = 13;
					break;
					IL_0350:
					num = 15;
					break;
				}
			}
		}
	}
}
