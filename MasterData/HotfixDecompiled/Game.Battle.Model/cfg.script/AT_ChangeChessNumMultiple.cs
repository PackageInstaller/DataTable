namespace cfg.script
{
	[Serializable]
	[MemoryPackable(GenerateType.Object)]
	[Name("修改棋子数值倍率", 0)]
	public class AT_ChangeChessNumMultiple : CActionTask, IMemoryPackable<AT_ChangeChessNumMultiple>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class AT_ChangeChessNumMultipleFormatter : MemoryPackFormatter<AT_ChangeChessNumMultiple>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_ChangeChessNumMultiple value)
			{
				AT_ChangeChessNumMultiple.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref AT_ChangeChessNumMultiple value)
			{
				cfg.script.AT_ChangeChessNumMultiple.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("value")]
		[LubanName("value")]
		[MemoryPackOrder(0)]
		public FP Value;

		public const int __ID__ = -455660881;

		[MemoryPackConstructor]
		public AT_ChangeChessNumMultiple()
		{
		}

		public AT_ChangeChessNumMultiple(ByteBuf _buf)
			: base(_buf)
		{
			Value = ((ByteBuf)(_buf)).ReadFP64();
		}

		public static AT_ChangeChessNumMultiple DeserializeAT_ChangeChessNumMultiple(ByteBuf _buf)
		{
			return new AT_ChangeChessNumMultiple(_buf);
		}

		public override int GetTypeId()
		{
			return 0x67876728 ^ -2091889273;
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
			FP value = Value;
			return "{ Value:" + value.ToString() + ",}";
		}

		public new string DisplayName()
		{
			return ToString();
		}

		static AT_ChangeChessNumMultiple()
		{
			cfg.script.AT_ChangeChessNumMultiple.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_1993_default;
			__obf_state_1993_default:
				if (!MemoryPackFormatterProvider.IsRegistered<cfg.script.AT_ChangeChessNumMultiple>())
				{
					goto __obf_state_1993_1;
				}
				goto IL_006c;
			__obf_state_1993_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.script.AT_ChangeChessNumMultiple>)(new AT_ChangeChessNumMultipleFormatter()));
				goto IL_006c;
			__obf_state_1993_2:
				if (!MemoryPackFormatterProvider.IsRegistered<cfg.script.AT_ChangeChessNumMultiple[]>())
				{
					goto __obf_state_1993_3;
				}
				return;
			__obf_state_1993_3:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.script.AT_ChangeChessNumMultiple[]>)(new ArrayFormatter<AT_ChangeChessNumMultiple>()));
					return;
				}
			IL_006c:
				goto __obf_state_1993_2;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_ChangeChessNumMultiple? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 2 : 2);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled, in value.Value);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref AT_ChangeChessNumMultiple? value)
		{
			int num = 17;
			bool isUserDisabled = default;
			FP value2 = default;
			byte b = default;
			int num2 = default;
			AT_ChangeChessNumMultiple aT_ChangeChessNumMultiple = default;
			byte b2 = default;
			while (true)
			{
				switch (num)
				{
				case 22:
					value._isUserDisabled = isUserDisabled;
					goto IL_017c;
				case 1:
					value.Value = value2;
					goto IL_0278;
				case 20:
					value = null;
					goto IL_0278;
				case 19:
					if (2 <= b)
					{
						num = 1;
						break;
					}
					goto IL_0278;
				case 27:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 22;
						break;
					}
					goto IL_017c;
				case 21:
					isUserDisabled = value._isUserDisabled;
					value2 = value.Value;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out value2);
					goto IL_0104;
				case 18:
					if ((1) <= b)
					{
						num = 11;
						break;
					}
					goto IL_029c;
				case 11:
					value._isUserDisabled = isUserDisabled;
					goto IL_029c;
				case 25:
					return;
				case 23:
					num = ((value == null) ? 2 : 8);
					break;
				case 5:
					value = new AT_ChangeChessNumMultiple();
					num = ((!MemoryPackSerializer.release) ? 18 : 27);
					break;
				case 6:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out value2);
					if (b != 2)
					{
					}
					goto IL_011c;
				case 14:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != (1))
					{
						num = 7;
						break;
					}
					goto IL_011c;
				case 10:
					if (value == null)
					{
						goto IL_00d3;
					}
					goto IL_0104;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num2 = (MemoryPackSerializer.release ? 2 : 2);
						num = 4;
					}
					else
					{
						num = 20;
					}
					break;
				case 15:
					value.Value = value2;
					goto IL_0278;
				case 9:
					value._isUserDisabled = isUserDisabled;
					value.Value = value2;
					goto IL_0278;
				case 26:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != (1))
					{
						num = 6;
						break;
					}
					goto IL_011c;
				case 8:
					isUserDisabled = value._isUserDisabled;
					value2 = value.Value;
					goto IL_040e;
				case 28:
				{
					AT_ChangeChessNumMultiple? obj = value;
					if (obj == null)
					{
						aT_ChangeChessNumMultiple = obj;
						num = 25;
					}
					else
					{
						aT_ChangeChessNumMultiple = obj;
						num = 3;
					}
					break;
				}
				case 2:
					isUserDisabled = (byte)(0) != 0;
					value2 = default;
					goto IL_040e;
				case 4:
					b2 = (byte)num2;
					num = ((b == b2) ? 24 : 12);
					break;
				case 7:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out value2);
					_ = 2;
					goto IL_011c;
				case 12:
					num = ((b <= b2) ? 23 : 13);
					break;
				case 0:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, FP>(out isUserDisabled, out value2);
					goto IL_00d3;
				case 24:
					num = ((value == null) ? 0 : 21);
					break;
				case 13:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(AT_ChangeChessNumMultiple)), ((b2)), ((b)));
					goto IL_0278;
				case 16:
					if (2 <= b)
					{
						num = 15;
						break;
					}
					goto IL_0278;
				case 3:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(aT_ChangeChessNumMultiple)).OnAfterDeserialize();
						return;
					}
					IL_00d3:
					num = 5;
					break;
					IL_011c:
					num = 10;
					break;
					IL_017c:
					num = 19;
					break;
					IL_040e:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 14 : 26);
						break;
					}
					goto IL_011c;
					IL_0278:
					num = 28;
					break;
					IL_029c:
					num = 16;
					break;
					IL_0104:
					num = 9;
					break;
				}
			}
		}
	}
}
