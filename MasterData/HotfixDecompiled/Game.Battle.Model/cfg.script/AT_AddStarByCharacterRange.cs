namespace cfg.script
{
	[Serializable]
	[MemoryPackable(GenerateType.Object)]
	[Name("给角色指定范围内的心得卡加星", 0)]
	public class AT_AddStarByCharacterRange : CActionTask, IMemoryPackable<AT_AddStarByCharacterRange>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class AT_AddStarByCharacterRangeFormatter : MemoryPackFormatter<AT_AddStarByCharacterRange>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_AddStarByCharacterRange value)
			{
				AT_AddStarByCharacterRange.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref AT_AddStarByCharacterRange value)
			{
				AT_AddStarByCharacterRange.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("CheckRange")]
		[LubanName("CheckRange")]
		[MemoryPackOrder(0)]
		public EChessCheckRange CheckRange;

		[fsSerializeAs("s")]
		[LubanName("addStar")]
		[MemoryPackOrder(1)]
		public int AddStar;

		public const int __ID__ = 489870165;

		[MemoryPackConstructor]
		public AT_AddStarByCharacterRange()
		{
		}

		public AT_AddStarByCharacterRange(ByteBuf _buf)
			: base(_buf)
		{
			CheckRange = (EChessCheckRange)((ByteBuf)(_buf)).ReadInt();
			AddStar = ((ByteBuf)(_buf)).ReadInt();
		}

		public static AT_AddStarByCharacterRange DeserializeAT_AddStarByCharacterRange(ByteBuf _buf)
		{
			return new AT_AddStarByCharacterRange(_buf);
		}

		public override int GetTypeId()
		{
			return 489870165;
		}

		public override void Resolve(Dictionary<string, object> _tables)
		{
			((cfg.script.CActionTask)(this)).Resolve((Dictionary<string, object>)(_tables));
		}

		public override void TranslateText(Func<string, string, string> translator)
		{
			((cfg.script.CActionTask)(this)).TranslateText((Func<string, string, string>)(translator));
		}

		public override string ToString()
		{
			string[] array = new string[5];
			array[0] = "{ CheckRange:";
			array[1] = CheckRange.ToString();
			array[2] = ",AddStar:";
			array[3] = AddStar.ToString();
			array[4] = ",}";
			return string.Concat(array);
		}

		public new string DisplayName()
		{
			return ToString();
		}

		static AT_AddStarByCharacterRange()
		{
			AT_AddStarByCharacterRange.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_1988_default;
			__obf_state_1988_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_AddStarByCharacterRange>)(new AT_AddStarByCharacterRangeFormatter()));
				goto IL_00b1;
			__obf_state_1988_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_AddStarByCharacterRange[]>)(new ArrayFormatter<AT_AddStarByCharacterRange>()));
				goto IL_00a6;
			__obf_state_1988_0:
				if (!MemoryPackFormatterProvider.IsRegistered<AT_AddStarByCharacterRange[]>())
				{
					goto __obf_state_1988_3;
				}
				goto IL_00a6;
			__obf_state_1988_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.script.EChessCheckRange>)(new UnmanagedFormatter<EChessCheckRange>()));
				return;
			__obf_state_1988_default:
				if (!MemoryPackFormatterProvider.IsRegistered<AT_AddStarByCharacterRange>())
				{
					goto __obf_state_1988_1;
				}
				goto IL_00b1;
			__obf_state_1988_5:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<cfg.script.EChessCheckRange>())
					{
						goto __obf_state_1988_2;
					}
					return;
				}
			IL_00a6:
				goto __obf_state_1988_5;
			IL_00b1:
				goto __obf_state_1988_0;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_AddStarByCharacterRange? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 3 : 3);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled, in value.CheckRange, in value.AddStar);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref AT_AddStarByCharacterRange? value)
		{
			int num = 28;
			bool isUserDisabled = default;
			byte b = default;
			EChessCheckRange checkRange = default;
			int addStar = default;
			AT_AddStarByCharacterRange aT_AddStarByCharacterRange = default;
			int num2 = default;
			byte b2 = default;
			while (true)
			{
				switch (num)
				{
				case 15:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != (1))
					{
						num = 14;
						break;
					}
					goto IL_0301;
				case 27:
					return;
				case 3:
					value = new AT_AddStarByCharacterRange();
					num = ((!MemoryPackSerializer.release) ? 2 : 6);
					break;
				case 18:
					isUserDisabled = value._isUserDisabled;
					checkRange = value.CheckRange;
					addStar = value.AddStar;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.script.EChessCheckRange>(out checkRange);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out addStar);
					goto IL_028f;
				case 30:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out addStar);
					_ = 3;
					goto IL_0301;
				case 13:
					if (value != null)
					{
						goto IL_028f;
					}
					goto IL_02ad;
				case 14:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.script.EChessCheckRange>(out checkRange);
					if (b != 2)
					{
						num = 30;
						break;
					}
					goto IL_0301;
				case 1:
				{
					AT_AddStarByCharacterRange? obj = value;
					if (obj == null)
					{
						aT_AddStarByCharacterRange = obj;
						num = 27;
					}
					else
					{
						aT_AddStarByCharacterRange = obj;
						num = 23;
					}
					break;
				}
				case 7:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != (1))
					{
						num = 17;
						break;
					}
					goto IL_0301;
				case 29:
					num = ((value != null) ? 18 : 26);
					break;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 20;
						break;
					}
					num2 = (MemoryPackSerializer.release ? 3 : 3);
					num = 34;
					break;
				case 12:
					isUserDisabled = value._isUserDisabled;
					checkRange = value.CheckRange;
					addStar = value.AddStar;
					goto IL_0165;
				case 8:
					value._isUserDisabled = isUserDisabled;
					goto IL_048c;
				case 4:
					if (3 <= b)
					{
						num = 31;
						break;
					}
					goto IL_039a;
				case 34:
					b2 = (byte)num2;
					num = ((b != b2) ? 32 : 29);
					break;
				case 17:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.script.EChessCheckRange>(out checkRange);
					if (b != 2)
					{
						num = 33;
						break;
					}
					goto IL_0301;
				case 20:
					value = null;
					goto IL_039a;
				case 22:
					if (2 <= b)
					{
						num = 16;
						break;
					}
					goto IL_025b;
				case 32:
					num = ((b <= b2) ? 5 : 9);
					break;
				case 33:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out addStar);
					if (b != 3)
					{
					}
					goto IL_0301;
				case 16:
					value.CheckRange = checkRange;
					goto IL_025b;
				case 31:
					value.AddStar = addStar;
					goto IL_039a;
				case 21:
					value._isUserDisabled = isUserDisabled;
					goto IL_01b3;
				case 10:
					value.CheckRange = checkRange;
					goto IL_00ef;
				case 9:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(AT_AddStarByCharacterRange)), ((b2)), ((b)));
					goto IL_039a;
				case 2:
					if ((1) <= b)
					{
						num = 8;
						break;
					}
					goto IL_048c;
				case 11:
					if (3 <= b)
					{
						num = 25;
						break;
					}
					goto IL_039a;
				case 5:
					num = ((value == null) ? 0 : 12);
					break;
				case 24:
					value._isUserDisabled = isUserDisabled;
					value.CheckRange = checkRange;
					value.AddStar = addStar;
					goto IL_039a;
				case 19:
					if (2 <= b)
					{
						num = 10;
						break;
					}
					goto IL_00ef;
				case 26:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, cfg.script.EChessCheckRange, int>(out isUserDisabled, out checkRange, out addStar);
					goto IL_02ad;
				case 25:
					value.AddStar = addStar;
					goto IL_039a;
				case 0:
					isUserDisabled = (byte)(0) != 0;
					checkRange = (EChessCheckRange)ExprUtility.Multiply((-1691519837), (0));
					addStar = 0;
					goto IL_0165;
				case 6:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 21;
						break;
					}
					goto IL_01b3;
				case 23:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(aT_AddStarByCharacterRange)).OnAfterDeserialize();
						return;
					}
					IL_028f:
					num = 24;
					break;
					IL_00ef:
					num = 11;
					break;
					IL_01b3:
					num = 19;
					break;
					IL_02ad:
					num = 3;
					break;
					IL_0301:
					num = 13;
					break;
					IL_025b:
					num = 4;
					break;
					IL_039a:
					num = 1;
					break;
					IL_048c:
					num = 22;
					break;
					IL_0165:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 15 : 7);
						break;
					}
					goto IL_0301;
				}
			}
		}
	}
}
