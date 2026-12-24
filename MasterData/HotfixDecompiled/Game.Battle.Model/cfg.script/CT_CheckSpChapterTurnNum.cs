namespace cfg.script
{
	[Serializable]
	[MemoryPackable(GenerateType.Object)]
	[Name("当前特殊大回合轮数", 0)]
	public class CT_CheckSpChapterTurnNum : CConditionTask, IMemoryPackable<CT_CheckSpChapterTurnNum>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class CT_CheckSpChapterTurnNumFormatter : MemoryPackFormatter<CT_CheckSpChapterTurnNum>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CT_CheckSpChapterTurnNum value)
			{
				CT_CheckSpChapterTurnNum.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref CT_CheckSpChapterTurnNum value)
			{
				cfg.script.CT_CheckSpChapterTurnNum.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("v")]
		[LubanName("Num")]
		[MemoryPackOrder(0)]
		public int Num;

		public const int __ID__ = 438754294;

		[MemoryPackConstructor]
		public CT_CheckSpChapterTurnNum()
		{
		}

		public CT_CheckSpChapterTurnNum(ByteBuf _buf)
			: base(_buf)
		{
			Num = ((ByteBuf)(_buf)).ReadInt();
		}

		public static CT_CheckSpChapterTurnNum DeserializeCT_CheckSpChapterTurnNum(ByteBuf _buf)
		{
			return new CT_CheckSpChapterTurnNum(_buf);
		}

		public override int GetTypeId()
		{
			return 438754294;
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
			array[1] = Invert.ToString();
			array[2] = ",Num:";
			array[3] = Num.ToString();
			array[4] = ",}";
			return string.Concat(array);
		}

		public new string DisplayName()
		{
			return ToString();
		}

		static CT_CheckSpChapterTurnNum()
		{
			cfg.script.CT_CheckSpChapterTurnNum.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2024_default;
			__obf_state_2024_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.script.CT_CheckSpChapterTurnNum[]>)(new ArrayFormatter<CT_CheckSpChapterTurnNum>()));
				return;
			__obf_state_2024_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.script.CT_CheckSpChapterTurnNum>)(new CT_CheckSpChapterTurnNumFormatter()));
				goto IL_0040;
			__obf_state_2024_default:
				if (!MemoryPackFormatterProvider.IsRegistered<cfg.script.CT_CheckSpChapterTurnNum>())
				{
					goto __obf_state_2024_2;
				}
				goto IL_0040;
			__obf_state_2024_3:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<cfg.script.CT_CheckSpChapterTurnNum[]>())
					{
						goto __obf_state_2024_0;
					}
					return;
				}
			IL_0040:
				goto __obf_state_2024_3;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CT_CheckSpChapterTurnNum? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 3 : 3);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled, in value.Invert, in value.Num);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CT_CheckSpChapterTurnNum? value)
		{
			int num = 4;
			int num2 = default;
			bool isUserDisabled = default;
			bool invert = default;
			byte b = default;
			int num3 = default;
			byte b2 = default;
			CT_CheckSpChapterTurnNum cT_CheckSpChapterTurnNum = default;
			while (true)
			{
				switch (num)
				{
				case 22:
					value.Num = num2;
					goto IL_044c;
				case 0:
					isUserDisabled = value._isUserDisabled;
					invert = value.Invert;
					num2 = value.Num;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_01c4;
				case 3:
					value._isUserDisabled = isUserDisabled;
					value.Invert = invert;
					value.Num = num2;
					goto IL_044c;
				case 15:
					num = ((value != null) ? 0 : 31);
					break;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 18;
						break;
					}
					num3 = (MemoryPackSerializer.release ? 3 : 3);
					num = 14;
					break;
				case 25:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != (1))
					{
						num = 23;
						break;
					}
					goto IL_047d;
				case 9:
					value._isUserDisabled = isUserDisabled;
					goto IL_03c9;
				case 31:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, bool, int>(out isUserDisabled, out invert, out num2);
					goto IL_01f9;
				case 27:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					if (b != 2)
					{
						num = 19;
						break;
					}
					goto IL_047d;
				case 13:
					value = new CT_CheckSpChapterTurnNum();
					num = ((!MemoryPackSerializer.release) ? 29 : 28);
					break;
				case 20:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(CT_CheckSpChapterTurnNum)), ((b2)), ((b)));
					goto IL_044c;
				case 29:
					if ((1) <= b)
					{
						num = 9;
						break;
					}
					goto IL_03c9;
				case 21:
				{
					CT_CheckSpChapterTurnNum? obj = value;
					if (obj == null)
					{
						cT_CheckSpChapterTurnNum = obj;
						num = 32;
					}
					else
					{
						cT_CheckSpChapterTurnNum = obj;
						num = 12;
					}
					break;
				}
				case 16:
					value.Invert = invert;
					goto IL_0409;
				case 19:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 3)
					{
					}
					goto IL_047d;
				case 5:
					if (2 <= b)
					{
						num = 17;
						break;
					}
					goto IL_04f2;
				case 1:
					isUserDisabled = (byte)(0) != 0;
					invert = (byte)(0) != 0;
					num2 = 0;
					goto IL_027b;
				case 26:
					value.Num = num2;
					goto IL_044c;
				case 30:
					num = ((b > b2) ? 20 : 34);
					break;
				case 28:
					if ((1) <= b)
					{
						num = 8;
						break;
					}
					goto IL_03bd;
				case 7:
					isUserDisabled = value._isUserDisabled;
					invert = value.Invert;
					num2 = value.Num;
					goto IL_027b;
				case 34:
					num = ((value == null) ? 1 : 7);
					break;
				case 24:
					if (3 <= b)
					{
						num = 26;
						break;
					}
					goto IL_044c;
				case 23:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					if (b != 2)
					{
						num = 10;
						break;
					}
					goto IL_047d;
				case 8:
					value._isUserDisabled = isUserDisabled;
					goto IL_03bd;
				case 33:
					if (2 <= b)
					{
						num = 16;
						break;
					}
					goto IL_0409;
				case 14:
					b2 = (byte)num3;
					num = ((b != b2) ? 30 : 15);
					break;
				case 6:
					if (3 <= b)
					{
						num = 22;
						break;
					}
					goto IL_044c;
				case 10:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					_ = 3;
					goto IL_047d;
				case 2:
					if (value != null)
					{
						goto IL_01c4;
					}
					goto IL_01f9;
				case 18:
					value = null;
					goto IL_044c;
				case 17:
					value.Invert = invert;
					goto IL_04f2;
				case 32:
					return;
				case 11:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != (1))
					{
						num = 27;
						break;
					}
					goto IL_047d;
				case 12:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(cT_CheckSpChapterTurnNum)).OnAfterDeserialize();
						return;
					}
					IL_044c:
					num = 21;
					break;
					IL_01c4:
					num = 3;
					break;
					IL_03bd:
					num = 33;
					break;
					IL_01f9:
					num = 13;
					break;
					IL_027b:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 11 : 25);
						break;
					}
					goto IL_047d;
					IL_03c9:
					num = 5;
					break;
					IL_047d:
					num = 2;
					break;
					IL_04f2:
					num = 24;
					break;
					IL_0409:
					num = 6;
					break;
				}
			}
		}
	}
}
