namespace cfg.script
{
	[Serializable]
	[MemoryPackable(GenerateType.Object)]
	[Name("当前特殊大回合", 0)]
	public class CT_CheckSpChapter : CConditionTask, IMemoryPackable<CT_CheckSpChapter>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class CT_CheckSpChapterFormatter : MemoryPackFormatter<CT_CheckSpChapter>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CT_CheckSpChapter value)
			{
				CT_CheckSpChapter.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref CT_CheckSpChapter value)
			{
				cfg.script.CT_CheckSpChapter.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("v")]
		[LubanName("SpChapterID")]
		[MemoryPackOrder(0)]
		public int SpChapterID;

		public const int __ID__ = 429592147;

		[MemoryPackConstructor]
		public CT_CheckSpChapter()
		{
		}

		public CT_CheckSpChapter(ByteBuf _buf)
			: base(_buf)
		{
			SpChapterID = ((ByteBuf)(_buf)).ReadInt();
		}

		public static CT_CheckSpChapter DeserializeCT_CheckSpChapter(ByteBuf _buf)
		{
			return new CT_CheckSpChapter(_buf);
		}

		public override int GetTypeId()
		{
			return ExprUtility.Multiply((-1568199571), (-1725895233));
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
			array[2] = ",SpChapterID:";
			array[3] = SpChapterID.ToString();
			array[ExprUtility.Add((2018297415), (-2018297411))] = ",}";
			return string.Concat(array);
		}

		public new string DisplayName()
		{
			return ToString();
		}

		static CT_CheckSpChapter()
		{
			cfg.script.CT_CheckSpChapter.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2023_default;
			__obf_state_2023_default:
				if (!MemoryPackFormatterProvider.IsRegistered<cfg.script.CT_CheckSpChapter>())
				{
					goto __obf_state_2023_3;
				}
				goto IL_0074;
			__obf_state_2023_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.script.CT_CheckSpChapter>)(new CT_CheckSpChapterFormatter()));
				goto IL_0074;
			__obf_state_2023_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.script.CT_CheckSpChapter[]>)(new ArrayFormatter<CT_CheckSpChapter>()));
				return;
			__obf_state_2023_0:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<cfg.script.CT_CheckSpChapter[]>())
					{
						goto __obf_state_2023_1;
					}
					return;
				}
			IL_0074:
				goto __obf_state_2023_0;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CT_CheckSpChapter? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 3 : 3);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled, in value.Invert, in value.SpChapterID);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CT_CheckSpChapter? value)
		{
			int num = 27;
			byte b = default;
			bool invert = default;
			byte b2 = default;
			int num2 = default;
			bool isUserDisabled = default;
			int spChapterID = default;
			CT_CheckSpChapter cT_CheckSpChapter = default;
			while (true)
			{
				switch (num)
				{
				case 26:
					if (3 <= b)
					{
						num = 4;
						break;
					}
					goto IL_01fb;
				case 25:
					value.Invert = invert;
					goto IL_0280;
				case 28:
					b2 = (byte)num2;
					num = ((b != b2) ? 1 : 11);
					break;
				case 16:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, bool, int>(out isUserDisabled, out invert, out spChapterID);
					goto IL_0274;
				case 23:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					if (b != 2)
					{
						num = 9;
						break;
					}
					goto IL_00ab;
				case 14:
					isUserDisabled = value._isUserDisabled;
					invert = value.Invert;
					spChapterID = value.SpChapterID;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out spChapterID);
					goto IL_03ca;
				case 30:
					value.Invert = invert;
					goto IL_01ef;
				case 4:
					value.SpChapterID = spChapterID;
					goto IL_01fb;
				case 0:
					if (3 <= b)
					{
						num = 21;
						break;
					}
					goto IL_01fb;
				case 33:
					if (2 <= b)
					{
						num = 25;
						break;
					}
					goto IL_0280;
				case 24:
					isUserDisabled = (byte)(0) != 0;
					invert = (byte)(0) != 0;
					spChapterID = 0;
					goto IL_04a6;
				case 22:
					value._isUserDisabled = isUserDisabled;
					value.Invert = invert;
					value.SpChapterID = spChapterID;
					goto IL_01fb;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 19;
						break;
					}
					num2 = (MemoryPackSerializer.release ? 3 : 3);
					num = 28;
					break;
				case 11:
					num = ((value == null) ? 16 : 14);
					break;
				case 34:
					num = ((value != null) ? 5 : 24);
					break;
				case 20:
					value = new CT_CheckSpChapter();
					num = ((!MemoryPackSerializer.release) ? 3 : 18);
					break;
				case 3:
					if ((1) <= b)
					{
						num = 10;
						break;
					}
					goto IL_019f;
				case 9:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out spChapterID);
					_ = 3;
					goto IL_00ab;
				case 32:
				{
					CT_CheckSpChapter? obj = value;
					if (obj == null)
					{
						cT_CheckSpChapter = obj;
						num = 12;
					}
					else
					{
						cT_CheckSpChapter = obj;
						num = 29;
					}
					break;
				}
				case 7:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(CT_CheckSpChapter)), ((b2)), ((b)));
					goto IL_01fb;
				case 2:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out spChapterID);
					if (b != 3)
					{
					}
					goto IL_00ab;
				case 19:
					value = null;
					goto IL_01fb;
				case 12:
					return;
				case 10:
					value._isUserDisabled = isUserDisabled;
					goto IL_019f;
				case 1:
					num = ((b > b2) ? 7 : 34);
					break;
				case 8:
					value._isUserDisabled = isUserDisabled;
					goto IL_0349;
				case 17:
					if (2 <= b)
					{
						num = 30;
						break;
					}
					goto IL_01ef;
				case 13:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != (1))
					{
						num = 23;
						break;
					}
					goto IL_00ab;
				case 31:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					if (b != 2)
					{
						num = 2;
						break;
					}
					goto IL_00ab;
				case 15:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != (1))
					{
						num = 31;
						break;
					}
					goto IL_00ab;
				case 5:
					isUserDisabled = value._isUserDisabled;
					invert = value.Invert;
					spChapterID = value.SpChapterID;
					goto IL_04a6;
				case 21:
					value.SpChapterID = spChapterID;
					goto IL_01fb;
				case 6:
					if (value == null)
					{
						goto IL_0274;
					}
					goto IL_03ca;
				case 18:
					if ((1) <= b)
					{
						num = 8;
						break;
					}
					goto IL_0349;
				case 29:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(cT_CheckSpChapter)).OnAfterDeserialize();
						return;
					}
					IL_0280:
					num = 26;
					break;
					IL_04a6:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 15 : 13);
						break;
					}
					goto IL_00ab;
					IL_0349:
					num = 33;
					break;
					IL_0274:
					num = 20;
					break;
					IL_01fb:
					num = 32;
					break;
					IL_019f:
					num = 17;
					break;
					IL_01ef:
					num = 0;
					break;
					IL_03ca:
					num = 22;
					break;
					IL_00ab:
					num = 6;
					break;
				}
			}
		}
	}
}
