namespace cfg.script
{
	[Serializable]
	[MemoryPackable(GenerateType.Object)]
	[Name("检测棋子类型", 0)]
	public class CT_CheckChessTag : CConditionTask, IGetChessBuffCTDesc, IMemoryPackable<CT_CheckChessTag>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class CT_CheckChessTagFormatter : MemoryPackFormatter<CT_CheckChessTag>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CT_CheckChessTag value)
			{
				CT_CheckChessTag.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref CT_CheckChessTag value)
			{
				cfg.script.CT_CheckChessTag.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("cr")]
		[LubanName("CheckRange")]
		[MemoryPackOrder(0)]
		public EChessCheckRange CheckRange;

		[fsSerializeAs("ct")]
		[LubanName("cmpType")]
		[MemoryPackOrder(1)]
		public ENumericCmpType CmpType;

		[fsSerializeAs("t")]
		[LubanName("tag")]
		[MemoryPackOrder(2)]
		public cfg.Board.EChessTag Tag;

		[fsSerializeAs("bu")]
		[LubanName("Buff")]
		[MemoryPackOrder(3)]
		public cfg.Board.ECellBuff Buff;

		[fsSerializeAs("v")]
		[LubanName("value")]
		[MemoryPackOrder(4)]
		public int Value;

		public const int __ID__ = -181529353;

		public string GetBuffDesc()
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 1:
					return ZString.Format((string)("{0}获得强化的{1}心得卡数量{2}"), (string)(((cfg.script.EChessCheckRange)((int)CheckRange)).Desc()), (string)(((cfg.Board.EChessTag)((int)Tag)).Desc()), (string)(((cfg.script.ENumericCmpType)((int)CmpType)).Desc(((Invert ? ((byte)1) : ((byte)0))) != 0, (Value))));
				case 0:
					return ZString.Format((string)("{0}的{1}心得卡数量{2}"), (string)(((cfg.script.EChessCheckRange)((int)CheckRange)).Desc()), (string)(((cfg.Board.EChessTag)((int)Tag)).Desc()), (string)(((cfg.script.ENumericCmpType)((int)CmpType)).Desc(((Invert ? ((byte)1) : ((byte)0))) != 0, (Value))));
				}
				num = ((Buff != cfg.Board.ECellBuff.Nan) ? 1 : 0);
			}
		}

		[MemoryPackConstructor]
		public CT_CheckChessTag()
		{
		}

		public CT_CheckChessTag(ByteBuf _buf)
			: base(_buf)
		{
			CheckRange = (EChessCheckRange)((ByteBuf)(_buf)).ReadInt();
			CmpType = (ENumericCmpType)((ByteBuf)(_buf)).ReadInt();
			Tag = (cfg.Board.EChessTag)((ByteBuf)(_buf)).ReadInt();
			Buff = (cfg.Board.ECellBuff)((ByteBuf)(_buf)).ReadInt();
			Value = ((ByteBuf)(_buf)).ReadInt();
		}

		public static CT_CheckChessTag DeserializeCT_CheckChessTag(ByteBuf _buf)
		{
			return new CT_CheckChessTag(_buf);
		}

		public override int GetTypeId()
		{
			return ExprUtility.Multiply((-1523476015), (1892985927));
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
			string[] array = new string[13];
			array[ExprUtility.Multiply((-1691519837), (0))] = "{ Invert:";
			array[1] = Invert.ToString();
			array[2] = ",CheckRange:";
			array[3] = CheckRange.ToString();
			array[4] = ",CmpType:";
			array[5] = CmpType.ToString();
			array[6] = ",Tag:";
			array[7] = Tag.ToString();
			array[8] = ",Buff:";
			array[9] = Buff.ToString();
			array[ExprUtility.Add((-201418147), (201418157))] = ",Value:";
			array[ExprUtility.Multiply((-1698596379), (-1555418321))] = Value.ToString();
			array[12] = ",}";
			return string.Concat(array);
		}

		public new string DisplayName()
		{
			return ToString();
		}

		static CT_CheckChessTag()
		{
			cfg.script.CT_CheckChessTag.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_1983_default;
			__obf_state_1983_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.Board.ECellBuff>)(new UnmanagedFormatter<cfg.Board.ECellBuff>()));
				return;
			__obf_state_1983_10:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.script.EChessCheckRange>)(new UnmanagedFormatter<EChessCheckRange>()));
				goto IL_0041;
			__obf_state_1983_6:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.script.CT_CheckChessTag>)(new CT_CheckChessTagFormatter()));
				goto IL_017d;
			__obf_state_1983_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.script.ENumericCmpType>)(new UnmanagedFormatter<ENumericCmpType>()));
				goto IL_0161;
			__obf_state_1983_7:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.script.CT_CheckChessTag[]>)(new ArrayFormatter<CT_CheckChessTag>()));
				goto IL_0096;
			__obf_state_1983_3:
				if (!MemoryPackFormatterProvider.IsRegistered<cfg.Board.EChessTag>())
				{
					goto __obf_state_1983_5;
				}
				goto IL_0107;
			__obf_state_1983_8:
				if (!MemoryPackFormatterProvider.IsRegistered<cfg.script.EChessCheckRange>())
				{
					goto __obf_state_1983_10;
				}
				goto IL_0041;
			__obf_state_1983_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.Board.EChessTag>)(new UnmanagedFormatter<cfg.Board.EChessTag>()));
				goto IL_0107;
			__obf_state_1983_9:
				if (!MemoryPackFormatterProvider.IsRegistered<cfg.script.ENumericCmpType>())
				{
					goto __obf_state_1983_0;
				}
				goto IL_0161;
			__obf_state_1983_1:
				if (!MemoryPackFormatterProvider.IsRegistered<cfg.Board.ECellBuff>())
				{
					goto __obf_state_1983_2;
				}
				return;
			__obf_state_1983_11:
				if (!MemoryPackFormatterProvider.IsRegistered<cfg.script.CT_CheckChessTag[]>())
				{
					goto __obf_state_1983_7;
				}
				goto IL_0096;
			__obf_state_1983_default:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<cfg.script.CT_CheckChessTag>())
					{
						goto __obf_state_1983_6;
					}
					goto IL_017d;
				}
			IL_0161:
				goto __obf_state_1983_3;
			IL_017d:
				goto __obf_state_1983_11;
			IL_0041:
				goto __obf_state_1983_9;
			IL_0107:
				goto __obf_state_1983_1;
			IL_0096:
				goto __obf_state_1983_8;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CT_CheckChessTag? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 7 : 7);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled, in value.Invert, in value.CheckRange, in value.CmpType, in value.Tag, in value.Buff, in value.Value);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CT_CheckChessTag? value)
		{
			int num = 43;
			bool invert = default;
			byte b = default;
			byte b2 = default;
			EChessCheckRange checkRange = default;
			cfg.Board.EChessTag tag = default;
			bool isUserDisabled = default;
			ENumericCmpType cmpType = default;
			cfg.Board.ECellBuff buff = default;
			int value2 = default;
			int num2 = default;
			CT_CheckChessTag cT_CheckChessTag = default;
			while (true)
			{
				switch (num)
				{
				case 42:
					num = ((value != null) ? 40 : 7);
					break;
				case 13:
					value.Invert = invert;
					goto IL_058f;
				case 9:
					num = ((b > b2) ? 47 : 5);
					break;
				case 51:
					if (3 <= b)
					{
						num = 25;
						break;
					}
					goto IL_076c;
				case 25:
					value.CheckRange = checkRange;
					goto IL_076c;
				case 50:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.Board.EChessTag>(out tag);
					if (b != 5)
					{
						num = 11;
						break;
					}
					goto IL_07f8;
				case 54:
					value = new CT_CheckChessTag();
					num = (MemoryPackSerializer.release ? 26 : 41);
					break;
				case 53:
					isUserDisabled = value._isUserDisabled;
					invert = value.Invert;
					checkRange = value.CheckRange;
					cmpType = value.CmpType;
					tag = value.Tag;
					buff = value.Buff;
					value2 = value.Value;
					goto IL_0334;
				case 33:
					if (4 <= b)
					{
						num = 30;
						break;
					}
					goto IL_0921;
				case 20:
					value = null;
					goto IL_0744;
				case 2:
					value.CheckRange = checkRange;
					goto IL_01c8;
				case 52:
					if (value == null)
					{
						goto IL_0374;
					}
					goto IL_055f;
				case 32:
					value.Tag = tag;
					goto IL_0117;
				case 27:
					return;
				case 22:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out value2);
					_ = 7;
					goto IL_07f8;
				case 30:
					value.CmpType = cmpType;
					goto IL_0921;
				case 41:
					if ((1) <= b)
					{
						num = 14;
						break;
					}
					goto IL_00ff;
				case 3:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out value2);
					if (b != 7)
					{
					}
					goto IL_07f8;
				case 8:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.script.EChessCheckRange>(out checkRange);
					if (b != 3)
					{
						num = 4;
						break;
					}
					goto IL_07f8;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 20;
						break;
					}
					num2 = (MemoryPackSerializer.release ? 7 : 7);
					num = 23;
					break;
				case 37:
					isUserDisabled = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					invert = (byte)(0) != 0;
					checkRange = (EChessCheckRange)(0);
					cmpType = (ENumericCmpType)(0);
					tag = (cfg.Board.EChessTag)ExprUtility.Multiply((-1691519837), (0));
					buff = (cfg.Board.ECellBuff)ExprUtility.Multiply((-1691519837), (0));
					value2 = 0;
					goto IL_0334;
				case 29:
					value.Buff = buff;
					goto IL_02c2;
				case 16:
					value.CmpType = cmpType;
					goto IL_081d;
				case 38:
					value.Buff = buff;
					goto IL_0698;
				case 39:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.script.EChessCheckRange>(out checkRange);
					if (b != 3)
					{
						num = 46;
						break;
					}
					goto IL_07f8;
				case 7:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, bool, cfg.script.EChessCheckRange, cfg.script.ENumericCmpType, cfg.Board.EChessTag, cfg.Board.ECellBuff, int>(out isUserDisabled, out invert, out checkRange, out cmpType, out tag, out buff, out value2);
					goto IL_0374;
				case 34:
					value.Value = value2;
					goto IL_0744;
				case 47:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(CT_CheckChessTag)), ((b2)), ((b)));
					goto IL_0744;
				case 46:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.script.ENumericCmpType>(out cmpType);
					if (b != 4)
					{
						num = 58;
						break;
					}
					goto IL_07f8;
				case 36:
					if (4 <= b)
					{
						num = 16;
						break;
					}
					goto IL_081d;
				case 56:
					if (2 <= b)
					{
						num = 13;
						break;
					}
					goto IL_058f;
				case 31:
					if (5 <= b)
					{
						num = 32;
						break;
					}
					goto IL_0117;
				case 10:
					value._isUserDisabled = isUserDisabled;
					goto IL_02ce;
				case 14:
					value._isUserDisabled = isUserDisabled;
					goto IL_00ff;
				case 11:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.Board.ECellBuff>(out buff);
					if (b != 6)
					{
						num = 3;
						break;
					}
					goto IL_07f8;
				case 6:
					if (6 <= b)
					{
						num = 38;
						break;
					}
					goto IL_0698;
				case 55:
					value._isUserDisabled = isUserDisabled;
					value.Invert = invert;
					value.CheckRange = checkRange;
					value.CmpType = cmpType;
					value.Tag = tag;
					value.Buff = buff;
					value.Value = value2;
					goto IL_0744;
				case 4:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.script.ENumericCmpType>(out cmpType);
					if (b != 4)
					{
						num = 50;
						break;
					}
					goto IL_07f8;
				case 12:
					value.Tag = tag;
					goto IL_0147;
				case 21:
					if (7 <= b)
					{
						num = 35;
						break;
					}
					goto IL_0744;
				case 35:
					value.Value = value2;
					goto IL_0744;
				case 26:
					if ((1) <= b)
					{
						num = 10;
						break;
					}
					goto IL_02ce;
				case 1:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != (1))
					{
						num = 24;
						break;
					}
					goto IL_07f8;
				case 48:
				{
					CT_CheckChessTag? obj = value;
					if (obj == null)
					{
						cT_CheckChessTag = obj;
						num = 27;
					}
					else
					{
						cT_CheckChessTag = obj;
						num = 49;
					}
					break;
				}
				case 45:
					if (3 <= b)
					{
						num = 2;
						break;
					}
					goto IL_01c8;
				case 19:
					if (6 <= b)
					{
						num = 29;
						break;
					}
					goto IL_02c2;
				case 57:
					if (5 <= b)
					{
						num = 12;
						break;
					}
					goto IL_0147;
				case 18:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					if (b != 2)
					{
						num = 8;
						break;
					}
					goto IL_07f8;
				case 0:
					if (7 <= b)
					{
						num = 34;
						break;
					}
					goto IL_0744;
				case 23:
					b2 = (byte)num2;
					num = ((b != b2) ? 9 : 42);
					break;
				case 15:
					value.Invert = invert;
					goto IL_090e;
				case 17:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != (1))
					{
						num = 18;
						break;
					}
					goto IL_07f8;
				case 40:
					isUserDisabled = value._isUserDisabled;
					invert = value.Invert;
					checkRange = value.CheckRange;
					cmpType = value.CmpType;
					tag = value.Tag;
					buff = value.Buff;
					value2 = value.Value;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.script.EChessCheckRange>(out checkRange);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.script.ENumericCmpType>(out cmpType);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.Board.EChessTag>(out tag);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.Board.ECellBuff>(out buff);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out value2);
					goto IL_055f;
				case 58:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.Board.EChessTag>(out tag);
					if (b != 5)
					{
						num = 28;
						break;
					}
					goto IL_07f8;
				case 5:
					num = ((value == null) ? 37 : 53);
					break;
				case 28:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.Board.ECellBuff>(out buff);
					if (b != 6)
					{
						num = 22;
						break;
					}
					goto IL_07f8;
				case 44:
					if (2 <= b)
					{
						num = 15;
						break;
					}
					goto IL_090e;
				case 24:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					if (b != 2)
					{
						num = 39;
						break;
					}
					goto IL_07f8;
				case 49:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(cT_CheckChessTag)).OnAfterDeserialize();
						return;
					}
					IL_058f:
					num = 51;
					break;
					IL_090e:
					num = 45;
					break;
					IL_07f8:
					num = 52;
					break;
					IL_00ff:
					num = 44;
					break;
					IL_0117:
					num = 6;
					break;
					IL_055f:
					num = 55;
					break;
					IL_0374:
					num = 54;
					break;
					IL_01c8:
					num = 33;
					break;
					IL_0147:
					num = 19;
					break;
					IL_0744:
					num = 48;
					break;
					IL_02ce:
					num = 56;
					break;
					IL_0921:
					num = 57;
					break;
					IL_0334:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 17 : 1);
						break;
					}
					goto IL_07f8;
					IL_0698:
					num = 21;
					break;
					IL_081d:
					num = 31;
					break;
					IL_02c2:
					num = 0;
					break;
					IL_076c:
					num = 36;
					break;
				}
			}
		}
	}
}
