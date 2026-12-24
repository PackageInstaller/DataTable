namespace cfg.script
{
	[Serializable]
	[MemoryPackable(GenerateType.Object)]
	[Name("检测角色棋子数量", 0)]
	public class CT_CheckCharacterChessCnt : CConditionTask, IGetChessBuffCTDesc, IMemoryPackable<CT_CheckCharacterChessCnt>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class CT_CheckCharacterChessCntFormatter : MemoryPackFormatter<CT_CheckCharacterChessCnt>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CT_CheckCharacterChessCnt value)
			{
				CT_CheckCharacterChessCnt.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref CT_CheckCharacterChessCnt value)
			{
				cfg.script.CT_CheckCharacterChessCnt.Deserialize(ref reader, ref value);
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

		[fsSerializeAs("v")]
		[LubanName("value")]
		[MemoryPackOrder(2)]
		public int Value;

		[fsSerializeAs("ips")]
		[LubanName("ipList")]
		[MemoryPackOrder(3)]
		public List<cfg.ip_character.IPCharacterEnum> IpList;

		public const int __ID__ = 1583698101;

		public string GetBuffDesc()
		{
						goto __obf_state_1979_default;
			__obf_state_1979_3:
				if (CmpType == ENumericCmpType.Equal)
				{
					goto __obf_state_1979_1;
				}
				goto IL_00f5;
			__obf_state_1979_4:
				if (Value == (1))
				{
					return "仅与[[1]]个角色相邻";
				}
				goto IL_004b;
			__obf_state_1979_1:
				if (Value == 0)
				{
					return "不与角色相邻";
				}
				goto IL_00f5;
			__obf_state_1979_default:
				if (CheckRange == (EChessCheckRange)3)
				{
					goto __obf_state_1979_3;
				}
				goto IL_00f5;
			__obf_state_1979_8:
				if (CheckRange == (EChessCheckRange)3)
				{
					goto __obf_state_1979_5;
				}
				goto IL_00b1;
			__obf_state_1979_9:
				if (Value == 0)
				{
					return "与任意角色相邻";
				}
				goto IL_00b1;
			__obf_state_1979_6:
				if (CheckRange == (EChessCheckRange)3)
				{
					goto __obf_state_1979_0;
				}
				goto IL_004b;
			__obf_state_1979_0:
				if (CmpType == ENumericCmpType.Equal)
				{
					goto __obf_state_1979_4;
				}
				goto IL_004b;
			__obf_state_1979_5:
				if (CmpType == (ENumericCmpType)(1))
				{
					goto __obf_state_1979_9;
				}
				goto IL_00b1;
			__obf_state_1979_2:
				{
					return ZString.Format((string)("{0}角色数量{1}"), (string)(((cfg.script.EChessCheckRange)((int)CheckRange)).Desc()), (string)(((cfg.script.ENumericCmpType)((int)CmpType)).Desc(((Invert ? ((byte)1) : ((byte)0))) != 0, (Value))));
				}
			IL_004b:
				goto __obf_state_1979_2;
			IL_00f5:
				goto __obf_state_1979_8;
			IL_00b1:
				goto __obf_state_1979_6;


		}

		[MemoryPackConstructor]
		public CT_CheckCharacterChessCnt()
		{
		}

		public CT_CheckCharacterChessCnt(ByteBuf _buf)
		{
			int num = 1;
			int num2 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (num2 >= num3)
					{
						return;
					}
					num = 0;
					continue;
				default:
					base..ctor(_buf);
					CheckRange = (EChessCheckRange)((ByteBuf)(_buf)).ReadInt();
					CmpType = (ENumericCmpType)((ByteBuf)(_buf)).ReadInt();
					Value = ((ByteBuf)(_buf)).ReadInt();
					num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					IpList = new List<cfg.ip_character.IPCharacterEnum>(num3);
					num2 = 0;
					break;
				case 0:
				{
					cfg.ip_character.IPCharacterEnum item = (cfg.ip_character.IPCharacterEnum)((ByteBuf)(_buf)).ReadInt();
					IpList.Add(item);
					num2 += 1;
					break;
				}
				}
				num = 2;
			}
		}

		public static CT_CheckCharacterChessCnt DeserializeCT_CheckCharacterChessCnt(ByteBuf _buf)
		{
			return new CT_CheckCharacterChessCnt(_buf);
		}

		public override int GetTypeId()
		{
			return 1583698101;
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
			string[] array = new string[11];
			array[0] = "{ Invert:";
			array[1] = Invert.ToString();
			array[2] = ",CheckRange:";
			array[3] = CheckRange.ToString();
			array[4] = ",CmpType:";
			array[5] = CmpType.ToString();
			array[6] = ",Value:";
			array[7] = Value.ToString();
			array[8] = ",IpList:";
			array[9] = StringUtil.CollectionToString((IEnumerable<cfg.ip_character.IPCharacterEnum>)(IpList));
			array[10] = ",}";
			return string.Concat(array);
		}

		public new string DisplayName()
		{
			return ToString();
		}

		static CT_CheckCharacterChessCnt()
		{
			cfg.script.CT_CheckCharacterChessCnt.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_1980_default;
			__obf_state_1980_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.script.CT_CheckCharacterChessCnt>)(new CT_CheckCharacterChessCntFormatter()));
				goto IL_0087;
			__obf_state_1980_0:
				if (!MemoryPackFormatterProvider.IsRegistered<cfg.script.EChessCheckRange>())
				{
					goto __obf_state_1980_8;
				}
				goto IL_017d;
			__obf_state_1980_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.script.ENumericCmpType>)(new UnmanagedFormatter<ENumericCmpType>()));
				goto IL_0118;
			__obf_state_1980_1:
				if (!MemoryPackFormatterProvider.IsRegistered<List<cfg.ip_character.IPCharacterEnum>>())
				{
					goto __obf_state_1980_6;
				}
				goto IL_00f4;
			__obf_state_1980_6:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<cfg.ip_character.IPCharacterEnum>>)(new ListFormatter<cfg.ip_character.IPCharacterEnum>()));
				goto IL_00f4;
			__obf_state_1980_9:
				if (!MemoryPackFormatterProvider.IsRegistered<cfg.script.CT_CheckCharacterChessCnt[]>())
				{
					goto __obf_state_1980_7;
				}
				goto IL_00ff;
			__obf_state_1980_8:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.script.EChessCheckRange>)(new UnmanagedFormatter<EChessCheckRange>()));
				goto IL_017d;
			__obf_state_1980_10:
				if (!MemoryPackFormatterProvider.IsRegistered<cfg.ip_character.IPCharacterEnum>())
				{
					goto __obf_state_1980_4;
				}
				return;
			__obf_state_1980_11:
				if (!MemoryPackFormatterProvider.IsRegistered<cfg.script.ENumericCmpType>())
				{
					goto __obf_state_1980_2;
				}
				goto IL_0118;
			__obf_state_1980_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.ip_character.IPCharacterEnum>)(new UnmanagedFormatter<cfg.ip_character.IPCharacterEnum>()));
				return;
			__obf_state_1980_7:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.script.CT_CheckCharacterChessCnt[]>)(new ArrayFormatter<CT_CheckCharacterChessCnt>()));
				goto IL_00ff;
			__obf_state_1980_default:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<cfg.script.CT_CheckCharacterChessCnt>())
					{
						goto __obf_state_1980_5;
					}
					goto IL_0087;
				}
			IL_0118:
				goto __obf_state_1980_1;
			IL_0087:
				goto __obf_state_1980_9;
			IL_017d:
				goto __obf_state_1980_11;
			IL_00ff:
				goto __obf_state_1980_0;
			IL_00f4:
				goto __obf_state_1980_10;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CT_CheckCharacterChessCnt? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 6 : 6);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled, in value.Invert, in value.CheckRange, in value.CmpType, in value.Value);
			writer.WriteValue(in value.IpList);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CT_CheckCharacterChessCnt? value)
		{
			int num = 42;
			byte b = default;
			ENumericCmpType cmpType = default;
			int value2 = default;
			bool invert = default;
			bool isUserDisabled = default;
			List<cfg.ip_character.IPCharacterEnum> ipList = default;
			EChessCheckRange checkRange = default;
			CT_CheckCharacterChessCnt cT_CheckCharacterChessCnt = default;
			int num2 = default;
			byte b2 = default;
			while (true)
			{
				switch (num)
				{
				case 26:
					if (5 <= b)
					{
						num = 44;
						break;
					}
					goto IL_0768;
				case 46:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.script.ENumericCmpType>(out cmpType);
					if (b != 4)
					{
						num = 49;
						break;
					}
					goto IL_017e;
				case 24:
					if (5 <= b)
					{
						num = 48;
						break;
					}
					goto IL_0868;
				case 25:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out value2);
					if (b != 5)
					{
						num = 43;
						break;
					}
					goto IL_017e;
				case 29:
					value.Invert = invert;
					goto IL_00f7;
				case 39:
					value = new CT_CheckCharacterChessCnt();
					num = ((!MemoryPackSerializer.release) ? 7 : 5);
					break;
				case 37:
					value._isUserDisabled = isUserDisabled;
					goto IL_03d3;
				case 43:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref ipList);
					if (b != 6)
					{
					}
					goto IL_017e;
				case 16:
					if (3 <= b)
					{
						num = 28;
						break;
					}
					goto IL_060a;
				case 35:
					isUserDisabled = value._isUserDisabled;
					invert = value.Invert;
					checkRange = value.CheckRange;
					cmpType = value.CmpType;
					value2 = value.Value;
					ipList = value.IpList;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.script.EChessCheckRange>(out checkRange);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.script.ENumericCmpType>(out cmpType);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out value2);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref ipList);
					goto IL_06df;
				case 19:
					isUserDisabled = value._isUserDisabled;
					invert = value.Invert;
					checkRange = value.CheckRange;
					cmpType = value.CmpType;
					value2 = value.Value;
					ipList = value.IpList;
					goto IL_06a4;
				case 10:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.script.EChessCheckRange>(out checkRange);
					if (b != 3)
					{
						num = 46;
						break;
					}
					goto IL_017e;
				case 45:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref ipList);
					_ = 6;
					goto IL_017e;
				case 14:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, bool, cfg.script.EChessCheckRange, cfg.script.ENumericCmpType, int>(out isUserDisabled, out invert, out checkRange, out cmpType, out value2);
					ipList = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<List<cfg.ip_character.IPCharacterEnum>>();
					goto IL_0123;
				case 28:
					value.CheckRange = checkRange;
					goto IL_060a;
				case 0:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.script.EChessCheckRange>(out checkRange);
					if (b != 3)
					{
						num = 41;
						break;
					}
					goto IL_017e;
				case 21:
					return;
				case 27:
					num = ((value != null) ? 35 : 14);
					break;
				case 50:
					value.CheckRange = checkRange;
					goto IL_07a9;
				case 48:
					value.Value = value2;
					goto IL_0868;
				case 20:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					if (b != 2)
					{
						num = 0;
						break;
					}
					goto IL_017e;
				case 2:
					value._isUserDisabled = isUserDisabled;
					goto IL_081b;
				case 23:
					value.IpList = ipList;
					goto IL_036e;
				case 31:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 20;
						break;
					}
					goto IL_017e;
				case 5:
					if ((1) <= b)
					{
						num = 37;
						break;
					}
					goto IL_03d3;
				case 36:
				{
					CT_CheckCharacterChessCnt? obj = value;
					if (obj == null)
					{
						cT_CheckCharacterChessCnt = obj;
						num = 21;
					}
					else
					{
						cT_CheckCharacterChessCnt = obj;
						num = 8;
					}
					break;
				}
				case 1:
					value.Invert = invert;
					goto IL_0508;
				case 3:
					value._isUserDisabled = isUserDisabled;
					value.Invert = invert;
					value.CheckRange = checkRange;
					value.CmpType = cmpType;
					value.Value = value2;
					value.IpList = ipList;
					goto IL_036e;
				case 49:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out value2);
					if (b != 5)
					{
						num = 45;
						break;
					}
					goto IL_017e;
				case 32:
					if (2 <= b)
					{
						num = 1;
						break;
					}
					goto IL_0508;
				case 40:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != (1))
					{
						num = 12;
						break;
					}
					goto IL_017e;
				case 44:
					value.Value = value2;
					goto IL_0768;
				case 41:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.script.ENumericCmpType>(out cmpType);
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 25;
						break;
					}
					goto IL_017e;
				case 47:
					value.CmpType = cmpType;
					goto IL_05ee;
				case 15:
					if (value == null)
					{
						goto IL_0123;
					}
					goto IL_06df;
				case 13:
					if (6 <= b)
					{
						num = 23;
						break;
					}
					goto IL_036e;
				case 51:
					value = null;
					goto IL_036e;
				case 7:
					if ((1) <= b)
					{
						num = 2;
						break;
					}
					goto IL_081b;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 51;
						break;
					}
					num2 = (MemoryPackSerializer.release ? 6 : 6);
					num = 22;
					break;
				case 22:
					b2 = (byte)num2;
					num = ((b == b2) ? 27 : 34);
					break;
				case 18:
					if (4 <= b)
					{
						num = 33;
						break;
					}
					goto IL_0669;
				case 17:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(CT_CheckCharacterChessCnt)), ((b2)), ((b)));
					goto IL_036e;
				case 52:
					num = ((value == null) ? 4 : 19);
					break;
				case 4:
					isUserDisabled = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					invert = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					checkRange = (EChessCheckRange)(0);
					cmpType = (ENumericCmpType)(0);
					value2 = 0;
					ipList = null;
					goto IL_06a4;
				case 9:
					if (3 <= b)
					{
						num = 50;
						break;
					}
					goto IL_07a9;
				case 30:
					value.IpList = ipList;
					goto IL_036e;
				case 38:
					if (6 <= b)
					{
						num = 30;
						break;
					}
					goto IL_036e;
				case 11:
					if (4 <= b)
					{
						num = 47;
						break;
					}
					goto IL_05ee;
				case 6:
					if (2 <= b)
					{
						num = 29;
						break;
					}
					goto IL_00f7;
				case 33:
					value.CmpType = cmpType;
					goto IL_0669;
				case 34:
					num = ((b > b2) ? 17 : 52);
					break;
				case 12:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					if (b != 2)
					{
						num = 10;
						break;
					}
					goto IL_017e;
				case 8:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(cT_CheckCharacterChessCnt)).OnAfterDeserialize();
						return;
					}
					IL_07a9:
					num = 18;
					break;
					IL_0768:
					num = 38;
					break;
					IL_00f7:
					num = 16;
					break;
					IL_0123:
					num = 39;
					break;
					IL_0669:
					num = 26;
					break;
					IL_017e:
					num = 15;
					break;
					IL_06a4:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 40 : 31);
						break;
					}
					goto IL_017e;
					IL_05ee:
					num = 24;
					break;
					IL_06df:
					num = 3;
					break;
					IL_0868:
					num = 13;
					break;
					IL_060a:
					num = 11;
					break;
					IL_0508:
					num = 9;
					break;
					IL_03d3:
					num = 6;
					break;
					IL_036e:
					num = 36;
					break;
					IL_081b:
					num = 32;
					break;
				}
			}
		}
	}
}
