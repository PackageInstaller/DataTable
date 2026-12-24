namespace cfg.script
{
	[Serializable]
	[MemoryPackable(GenerateType.Object)]
	[Name("按盘内角色数量增加芯盒总星", 0)]
	public class AT_AddBoardStarByCharacterCount : CActionTask, IMemoryPackable<AT_AddBoardStarByCharacterCount>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class AT_AddBoardStarByCharacterCountFormatter : MemoryPackFormatter<AT_AddBoardStarByCharacterCount>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_AddBoardStarByCharacterCount value)
			{
				AT_AddBoardStarByCharacterCount.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref AT_AddBoardStarByCharacterCount value)
			{
				cfg.script.AT_AddBoardStarByCharacterCount.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("s")]
		[LubanName("starPerCharacter")]
		[MemoryPackOrder(0)]
		public int StarPerCharacter;

		public const int __ID__ = 311614461;

		[MemoryPackConstructor]
		public AT_AddBoardStarByCharacterCount()
		{
		}

		public AT_AddBoardStarByCharacterCount(ByteBuf _buf)
			: base(_buf)
		{
			StarPerCharacter = ((ByteBuf)(_buf)).ReadInt();
		}

		public static AT_AddBoardStarByCharacterCount DeserializeAT_AddBoardStarByCharacterCount(ByteBuf _buf)
		{
			return new AT_AddBoardStarByCharacterCount(_buf);
		}

		public override int GetTypeId()
		{
			return ExprUtility.Add((-136899930), (448514391));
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
			return "{ StarPerCharacter:" + StarPerCharacter + ",}";
		}

		public new string DisplayName()
		{
			return ToString();
		}

		static AT_AddBoardStarByCharacterCount()
		{
			cfg.script.AT_AddBoardStarByCharacterCount.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_1987_default;
			__obf_state_1987_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.script.AT_AddBoardStarByCharacterCount[]>)(new ArrayFormatter<AT_AddBoardStarByCharacterCount>()));
				return;
			__obf_state_1987_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.script.AT_AddBoardStarByCharacterCount>)(new AT_AddBoardStarByCharacterCountFormatter()));
				goto IL_0074;
			__obf_state_1987_default:
				if (!MemoryPackFormatterProvider.IsRegistered<cfg.script.AT_AddBoardStarByCharacterCount>())
				{
					goto __obf_state_1987_3;
				}
				goto IL_0074;
			__obf_state_1987_2:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<cfg.script.AT_AddBoardStarByCharacterCount[]>())
					{
						goto __obf_state_1987_1;
					}
					return;
				}
			IL_0074:
				goto __obf_state_1987_2;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_AddBoardStarByCharacterCount? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 2 : 2);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled, in value.StarPerCharacter);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref AT_AddBoardStarByCharacterCount? value)
		{
			int num = 0;
			AT_AddBoardStarByCharacterCount aT_AddBoardStarByCharacterCount = default;
			int starPerCharacter = default;
			byte b = default;
			bool isUserDisabled = default;
			byte b2 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 17:
					return;
				case 25:
					num = ((value == null) ? 18 : 5);
					break;
				case 1:
					value = null;
					goto IL_01cd;
				case 12:
				{
					AT_AddBoardStarByCharacterCount? obj = value;
					if (obj == null)
					{
						aT_AddBoardStarByCharacterCount = obj;
						num = 17;
					}
					else
					{
						aT_AddBoardStarByCharacterCount = obj;
						num = 13;
					}
					break;
				}
				case 2:
					if (value == null)
					{
						goto IL_00c6;
					}
					goto IL_01e5;
				case 26:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out starPerCharacter);
					if (b != 2)
					{
					}
					goto IL_02ba;
				case 11:
					if (2 <= b)
					{
						num = 4;
						break;
					}
					goto IL_01cd;
				case 18:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, int>(out isUserDisabled, out starPerCharacter);
					goto IL_00c6;
				case 8:
					if ((1) <= b)
					{
						num = 27;
						break;
					}
					goto IL_02c8;
				case 28:
					b2 = (byte)num2;
					num = ((b == b2) ? 25 : 20);
					break;
				case 20:
					num = ((b > b2) ? 10 : 7);
					break;
				case 21:
					isUserDisabled = value._isUserDisabled;
					starPerCharacter = value.StarPerCharacter;
					goto IL_00bb;
				case 23:
					value = new AT_AddBoardStarByCharacterCount();
					num = ((!MemoryPackSerializer.release) ? 16 : 8);
					break;
				case 4:
					value.StarPerCharacter = starPerCharacter;
					goto IL_01cd;
				case 7:
					num = ((value != null) ? 21 : 14);
					break;
				case 24:
					value.StarPerCharacter = starPerCharacter;
					goto IL_01cd;
				case 10:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(AT_AddBoardStarByCharacterCount)), ((b2)), ((b)));
					goto IL_01cd;
				case 3:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 19;
						break;
					}
					goto IL_02ba;
				case 5:
					isUserDisabled = value._isUserDisabled;
					starPerCharacter = value.StarPerCharacter;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out starPerCharacter);
					goto IL_01e5;
				case 15:
					value._isUserDisabled = isUserDisabled;
					value.StarPerCharacter = starPerCharacter;
					goto IL_01cd;
				case 14:
					isUserDisabled = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					starPerCharacter = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00bb;
				case 9:
					if (2 <= b)
					{
						num = 24;
						break;
					}
					goto IL_01cd;
				case 16:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 22;
						break;
					}
					goto IL_0279;
				case 6:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != (1))
					{
						num = 26;
						break;
					}
					goto IL_02ba;
				case 19:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out starPerCharacter);
					_ = 2;
					goto IL_02ba;
				case 27:
					value._isUserDisabled = isUserDisabled;
					goto IL_02c8;
				case 22:
					value._isUserDisabled = isUserDisabled;
					goto IL_0279;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 1;
						break;
					}
					num2 = (MemoryPackSerializer.release ? 2 : 2);
					num = 28;
					break;
				case 13:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(aT_AddBoardStarByCharacterCount)).OnAfterDeserialize();
						return;
					}
					IL_00c6:
					num = 23;
					break;
					IL_01e5:
					num = 15;
					break;
					IL_01cd:
					num = 12;
					break;
					IL_0279:
					num = 9;
					break;
					IL_02c8:
					num = 11;
					break;
					IL_00bb:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 6 : 3);
						break;
					}
					goto IL_02ba;
					IL_02ba:
					num = 2;
					break;
				}
			}
		}
	}
}
