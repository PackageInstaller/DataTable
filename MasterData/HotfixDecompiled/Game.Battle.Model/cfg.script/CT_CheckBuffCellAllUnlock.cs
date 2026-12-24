namespace cfg.script
{
	[Serializable]
	[MemoryPackable(GenerateType.Object)]
	[Name("强化格子全解锁", 0)]
	public class CT_CheckBuffCellAllUnlock : CConditionTask, IMemoryPackable<CT_CheckBuffCellAllUnlock>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class CT_CheckBuffCellAllUnlockFormatter : MemoryPackFormatter<CT_CheckBuffCellAllUnlock>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CT_CheckBuffCellAllUnlock value)
			{
				CT_CheckBuffCellAllUnlock.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref CT_CheckBuffCellAllUnlock value)
			{
				cfg.script.CT_CheckBuffCellAllUnlock.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("b")]
		[LubanName("BuffType")]
		[MemoryPackOrder(0)]
		public cfg.Board.ECellBuff BuffType;

		public const int __ID__ = -907693165;

		[MemoryPackConstructor]
		public CT_CheckBuffCellAllUnlock()
		{
		}

		public CT_CheckBuffCellAllUnlock(ByteBuf _buf)
			: base(_buf)
		{
			BuffType = (cfg.Board.ECellBuff)((ByteBuf)(_buf)).ReadInt();
		}

		public static CT_CheckBuffCellAllUnlock DeserializeCT_CheckBuffCellAllUnlock(ByteBuf _buf)
		{
			return new CT_CheckBuffCellAllUnlock(_buf);
		}

		public override int GetTypeId()
		{
			return -907693165;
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
			array[0] = "{ Invert:";
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = Invert.ToString();
			array[2] = ",BuffType:";
			array[3] = BuffType.ToString();
			array[4] = ",}";
			return string.Concat(array);
		}

		public new string DisplayName()
		{
			return ToString();
		}

		static CT_CheckBuffCellAllUnlock()
		{
			cfg.script.CT_CheckBuffCellAllUnlock.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2001_default;
			__obf_state_2001_default:
				if (!MemoryPackFormatterProvider.IsRegistered<cfg.script.CT_CheckBuffCellAllUnlock>())
				{
					goto __obf_state_2001_1;
				}
				goto IL_009b;
			__obf_state_2001_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.script.CT_CheckBuffCellAllUnlock>)(new CT_CheckBuffCellAllUnlockFormatter()));
				goto IL_009b;
			__obf_state_2001_5:
				if (!MemoryPackFormatterProvider.IsRegistered<cfg.Board.ECellBuff>())
				{
					goto __obf_state_2001_3;
				}
				return;
			__obf_state_2001_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.script.CT_CheckBuffCellAllUnlock[]>)(new ArrayFormatter<CT_CheckBuffCellAllUnlock>()));
				goto IL_00a6;
			__obf_state_2001_2:
				if (!MemoryPackFormatterProvider.IsRegistered<cfg.script.CT_CheckBuffCellAllUnlock[]>())
				{
					goto __obf_state_2001_4;
				}
				goto IL_00a6;
			__obf_state_2001_3:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.Board.ECellBuff>)(new UnmanagedFormatter<cfg.Board.ECellBuff>()));
					return;
				}
			IL_00a6:
				goto __obf_state_2001_5;
			IL_009b:
				goto __obf_state_2001_2;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CT_CheckBuffCellAllUnlock? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CT_CheckBuffCellAllUnlock? value)
		{
			int num = 5;
			cfg.Board.ECellBuff buffType = default;
			byte b = default;
			bool isUserDisabled = default;
			bool invert = default;
			int num2 = default;
			byte b2 = default;
			CT_CheckBuffCellAllUnlock cT_CheckBuffCellAllUnlock = default;
			while (true)
			{
				switch (num)
				{
				case 17:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.Board.ECellBuff>(out buffType);
					if (b != 3)
					{
					}
					goto IL_04f9;
				case 9:
					value._isUserDisabled = isUserDisabled;
					goto IL_04ed;
				case 22:
					value = null;
					goto IL_039e;
				case 11:
					if ((1) <= b)
					{
						num = 9;
						break;
					}
					goto IL_04ed;
				case 1:
					return;
				case 2:
					isUserDisabled = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					invert = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					buffType = (cfg.Board.ECellBuff)ExprUtility.Multiply((-1691519837), (0));
					goto IL_0342;
				case 20:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != (1))
					{
						num = 13;
						break;
					}
					goto IL_04f9;
				case 29:
					value.BuffType = buffType;
					goto IL_039e;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num2 = ((!MemoryPackSerializer.release) ? 3 : 3);
						num = 32;
					}
					else
					{
						num = 22;
					}
					break;
				case 8:
					value._isUserDisabled = isUserDisabled;
					goto IL_00ed;
				case 26:
					value = new CT_CheckBuffCellAllUnlock();
					num = ((!MemoryPackSerializer.release) ? 34 : 11);
					break;
				case 33:
					value._isUserDisabled = isUserDisabled;
					value.Invert = invert;
					value.BuffType = buffType;
					goto IL_039e;
				case 32:
					b2 = (byte)num2;
					num = ((b != b2) ? 28 : 16);
					break;
				case 3:
					if (2 <= b)
					{
						num = 27;
						break;
					}
					goto IL_00d5;
				case 24:
					if (value != null)
					{
						goto IL_00f9;
					}
					goto IL_01fb;
				case 25:
				{
					CT_CheckBuffCellAllUnlock? obj = value;
					if (obj == null)
					{
						cT_CheckBuffCellAllUnlock = obj;
						num = 1;
					}
					else
					{
						cT_CheckBuffCellAllUnlock = obj;
						num = 7;
					}
					break;
				}
				case 18:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != (1))
					{
						num = 21;
						break;
					}
					goto IL_04f9;
				case 10:
					if (2 <= b)
					{
						num = 14;
						break;
					}
					goto IL_02a7;
				case 14:
					value.Invert = invert;
					goto IL_02a7;
				case 12:
					isUserDisabled = value._isUserDisabled;
					invert = value.Invert;
					buffType = value.BuffType;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.Board.ECellBuff>(out buffType);
					goto IL_00f9;
				case 0:
					value.BuffType = buffType;
					goto IL_039e;
				case 23:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(CT_CheckBuffCellAllUnlock)), ((b2)), ((b)));
					goto IL_039e;
				case 13:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					if (b != 2)
					{
						num = 15;
						break;
					}
					goto IL_04f9;
				case 16:
					num = ((value != null) ? 12 : 31);
					break;
				case 28:
					num = ((b > b2) ? 23 : 4);
					break;
				case 27:
					value.Invert = invert;
					goto IL_00d5;
				case 34:
					if ((1) <= b)
					{
						num = 8;
						break;
					}
					goto IL_00ed;
				case 6:
					isUserDisabled = value._isUserDisabled;
					invert = value.Invert;
					buffType = value.BuffType;
					goto IL_0342;
				case 31:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, bool, cfg.Board.ECellBuff>(out isUserDisabled, out invert, out buffType);
					goto IL_01fb;
				case 19:
					if (3 <= b)
					{
						num = 29;
						break;
					}
					goto IL_039e;
				case 4:
					num = ((value == null) ? 2 : 6);
					break;
				case 30:
					if (3 <= b)
					{
						num = 0;
						break;
					}
					goto IL_039e;
				case 15:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.Board.ECellBuff>(out buffType);
					_ = 3;
					goto IL_04f9;
				case 21:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					if (b != 2)
					{
						num = 17;
						break;
					}
					goto IL_04f9;
				case 7:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(cT_CheckBuffCellAllUnlock)).OnAfterDeserialize();
						return;
					}
					IL_039e:
					num = 25;
					break;
					IL_0342:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 18 : 20);
						break;
					}
					goto IL_04f9;
					IL_00ed:
					num = 10;
					break;
					IL_04ed:
					num = 3;
					break;
					IL_04f9:
					num = 24;
					break;
					IL_02a7:
					num = 30;
					break;
					IL_00f9:
					num = 33;
					break;
					IL_01fb:
					num = 26;
					break;
					IL_00d5:
					num = 19;
					break;
				}
			}
		}
	}
}
