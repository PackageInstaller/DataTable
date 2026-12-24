namespace cfg.script
{
	[Serializable]
	[MemoryPackable(GenerateType.Object)]
	[Name("特殊格子加星", 0)]
	public class AT_AddStarBySpecialSlot : CActionTask, IMemoryPackable<AT_AddStarBySpecialSlot>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class AT_AddStarBySpecialSlotFormatter : MemoryPackFormatter<AT_AddStarBySpecialSlot>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_AddStarBySpecialSlot value)
			{
				AT_AddStarBySpecialSlot.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref AT_AddStarBySpecialSlot value)
			{
				cfg.script.AT_AddStarBySpecialSlot.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("s")]
		[LubanName("addStar")]
		[MemoryPackOrder(0)]
		public int AddStar;

		public const int __ID__ = -383556042;

		[MemoryPackConstructor]
		public AT_AddStarBySpecialSlot()
		{
		}

		public AT_AddStarBySpecialSlot(ByteBuf _buf)
			: base(_buf)
		{
			AddStar = ((ByteBuf)(_buf)).ReadInt();
		}

		public static AT_AddStarBySpecialSlot DeserializeAT_AddStarBySpecialSlot(ByteBuf _buf)
		{
			return new AT_AddStarBySpecialSlot(_buf);
		}

		public override int GetTypeId()
		{
			return -383556042;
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
			return "{ AddStar:" + AddStar + ",}";
		}

		public new string DisplayName()
		{
			return ToString();
		}

		static AT_AddStarBySpecialSlot()
		{
			cfg.script.AT_AddStarBySpecialSlot.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_1989_default;
			__obf_state_1989_0:
				if (!MemoryPackFormatterProvider.IsRegistered<cfg.script.AT_AddStarBySpecialSlot[]>())
				{
					goto __obf_state_1989_1;
				}
				return;
			__obf_state_1989_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.script.AT_AddStarBySpecialSlot>)(new AT_AddStarBySpecialSlotFormatter()));
				goto IL_004d;
			__obf_state_1989_default:
				if (!MemoryPackFormatterProvider.IsRegistered<cfg.script.AT_AddStarBySpecialSlot>())
				{
					goto __obf_state_1989_2;
				}
				goto IL_004d;
			__obf_state_1989_1:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.script.AT_AddStarBySpecialSlot[]>)(new ArrayFormatter<AT_AddStarBySpecialSlot>()));
					return;
				}
			IL_004d:
				goto __obf_state_1989_0;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_AddStarBySpecialSlot? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 2 : 2);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled, in value.AddStar);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref AT_AddStarBySpecialSlot? value)
		{
			int num = 3;
			bool isUserDisabled = default;
			int addStar = default;
			byte b = default;
			byte b2 = default;
			int num2 = default;
			AT_AddStarBySpecialSlot aT_AddStarBySpecialSlot = default;
			while (true)
			{
				switch (num)
				{
				case 20:
					value._isUserDisabled = isUserDisabled;
					goto IL_00fb;
				case 10:
					isUserDisabled = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					addStar = 0;
					goto IL_00f0;
				case 4:
					if (2 <= b)
					{
						num = 7;
						break;
					}
					goto IL_014d;
				case 16:
					b2 = (byte)num2;
					num = ((b == b2) ? 22 : 0);
					break;
				case 15:
					value.AddStar = addStar;
					goto IL_014d;
				case 14:
					if (2 <= b)
					{
						num = 15;
						break;
					}
					goto IL_014d;
				case 8:
				{
					AT_AddStarBySpecialSlot? obj = value;
					if (obj == null)
					{
						aT_AddStarBySpecialSlot = obj;
						num = 17;
					}
					else
					{
						aT_AddStarBySpecialSlot = obj;
						num = 1;
					}
					break;
				}
				case 9:
					num = ((value != null) ? 6 : 10);
					break;
				case 19:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out addStar);
					if (b != 2)
					{
					}
					goto IL_02f0;
				case 12:
					isUserDisabled = value._isUserDisabled;
					addStar = value.AddStar;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out addStar);
					goto IL_0206;
				case 22:
					num = ((value == null) ? 13 : 12);
					break;
				case 13:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, int>(out isUserDisabled, out addStar);
					goto IL_03d5;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num2 = (MemoryPackSerializer.release ? 2 : 2);
						num = 16;
					}
					else
					{
						num = 18;
					}
					break;
				case 7:
					value.AddStar = addStar;
					goto IL_014d;
				case 24:
					value._isUserDisabled = isUserDisabled;
					value.AddStar = addStar;
					goto IL_014d;
				case 11:
					value = new AT_AddStarBySpecialSlot();
					num = ((!MemoryPackSerializer.release) ? 2 : 5);
					break;
				case 6:
					isUserDisabled = value._isUserDisabled;
					addStar = value.AddStar;
					goto IL_00f0;
				case 5:
					if ((1) <= b)
					{
						num = 20;
						break;
					}
					goto IL_00fb;
				case 21:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out addStar);
					_ = 2;
					goto IL_02f0;
				case 0:
					num = ((b <= b2) ? 9 : 28);
					break;
				case 26:
					value._isUserDisabled = isUserDisabled;
					goto IL_0135;
				case 18:
					value = null;
					goto IL_014d;
				case 2:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 26;
						break;
					}
					goto IL_0135;
				case 28:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(AT_AddStarBySpecialSlot)), ((b2)), ((b)));
					goto IL_014d;
				case 27:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != (1))
					{
						num = 21;
						break;
					}
					goto IL_02f0;
				case 23:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != (1))
					{
						num = 19;
						break;
					}
					goto IL_02f0;
				case 25:
					if (value != null)
					{
						goto IL_0206;
					}
					goto IL_03d5;
				case 17:
					return;
				case 1:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(aT_AddStarBySpecialSlot)).OnAfterDeserialize();
						return;
					}
					IL_0206:
					num = 24;
					break;
					IL_0135:
					num = 14;
					break;
					IL_00fb:
					num = 4;
					break;
					IL_014d:
					num = 8;
					break;
					IL_00f0:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 23 : 27);
						break;
					}
					goto IL_02f0;
					IL_03d5:
					num = 11;
					break;
					IL_02f0:
					num = 25;
					break;
				}
			}
		}
	}
}
