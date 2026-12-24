namespace cfg.script
{
	[Serializable]
	[MemoryPackable(GenerateType.Object)]
	[Name("判断是否浮空", 0)]
	public class CT_OnAir : CConditionTask, IMemoryPackable<CT_OnAir>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class CT_OnAirFormatter : MemoryPackFormatter<CT_OnAir>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CT_OnAir value)
			{
				CT_OnAir.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref CT_OnAir value)
			{
				cfg.script.CT_OnAir.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("b")]
		[LubanName("bEnemy")]
		[MemoryPackOrder(0)]
		public bool BEnemy;

		public const int __ID__ = -1068520640;

		[MemoryPackConstructor]
		public CT_OnAir()
		{
		}

		public CT_OnAir(ByteBuf _buf)
			: base(_buf)
		{
			BEnemy = ((ByteBuf)(_buf)).ReadBool();
		}

		public static CT_OnAir DeserializeCT_OnAir(ByteBuf _buf)
		{
			return new CT_OnAir(_buf);
		}

		public override int GetTypeId()
		{
			return ExprUtility.Multiply((-821138461), (2087979968));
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
			array[2] = ",BEnemy:";
			array[3] = BEnemy.ToString();
			array[4] = ",}";
			return string.Concat(array);
		}

		public new string DisplayName()
		{
			return ToString();
		}

		static CT_OnAir()
		{
			cfg.script.CT_OnAir.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2037_default;
			__obf_state_2037_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.script.CT_OnAir>)(new CT_OnAirFormatter()));
				goto IL_0045;
			__obf_state_2037_default:
				if (!MemoryPackFormatterProvider.IsRegistered<cfg.script.CT_OnAir>())
				{
					goto __obf_state_2037_2;
				}
				goto IL_0045;
			__obf_state_2037_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.script.CT_OnAir[]>)(new ArrayFormatter<CT_OnAir>()));
				return;
			__obf_state_2037_3:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<cfg.script.CT_OnAir[]>())
					{
						goto __obf_state_2037_0;
					}
					return;
				}
			IL_0045:
				goto __obf_state_2037_3;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CT_OnAir? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 3 : 3);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled, in value.Invert, in value.BEnemy);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CT_OnAir? value)
		{
			int num = 17;
			byte b = default;
			bool isUserDisabled = default;
			bool invert = default;
			bool bEnemy = default;
			byte b2 = default;
			int num2 = default;
			CT_OnAir cT_OnAir = default;
			while (true)
			{
				switch (num)
				{
				case 20:
					if ((1) <= b)
					{
						num = 18;
						break;
					}
					goto IL_0387;
				case 12:
					isUserDisabled = value._isUserDisabled;
					invert = value.Invert;
					bEnemy = value.BEnemy;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out bEnemy);
					goto IL_0175;
				case 26:
					num = ((value == null) ? 22 : 1);
					break;
				case 22:
					isUserDisabled = (byte)(0) != 0;
					invert = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					bEnemy = (byte)(0) != 0;
					goto IL_02cd;
				case 19:
					b2 = (byte)num2;
					num = ((b == b2) ? 21 : 4);
					break;
				case 29:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(CT_OnAir)), ((b2)), ((b)));
					goto IL_029d;
				case 27:
					value = new CT_OnAir();
					num = (MemoryPackSerializer.release ? 20 : 28);
					break;
				case 10:
					value.BEnemy = bEnemy;
					goto IL_029d;
				case 9:
					value = null;
					goto IL_029d;
				case 18:
					value._isUserDisabled = isUserDisabled;
					goto IL_0387;
				case 34:
					value.Invert = invert;
					goto IL_04bf;
				case 7:
					if (3 <= b)
					{
						num = 10;
						break;
					}
					goto IL_029d;
				case 5:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != (1))
					{
						num = 31;
						break;
					}
					goto IL_01c3;
				case 23:
					if (2 <= b)
					{
						num = 33;
						break;
					}
					goto IL_046d;
				case 0:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					if (b != 2)
					{
						num = 11;
						break;
					}
					goto IL_01c3;
				case 33:
					value.Invert = invert;
					goto IL_046d;
				case 24:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, bool, bool>(out isUserDisabled, out invert, out bEnemy);
					goto IL_02a9;
				case 28:
					if ((1) <= b)
					{
						num = 14;
						break;
					}
					goto IL_04f4;
				case 32:
				{
					CT_OnAir? obj = value;
					if (obj == null)
					{
						cT_OnAir = obj;
						num = 8;
					}
					else
					{
						cT_OnAir = obj;
						num = 15;
					}
					break;
				}
				case 31:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					if (b != 2)
					{
						num = 30;
						break;
					}
					goto IL_01c3;
				case 2:
					value.BEnemy = bEnemy;
					goto IL_029d;
				case 13:
					if (value != null)
					{
						goto IL_0175;
					}
					goto IL_02a9;
				case 25:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != (1))
					{
						num = 0;
						break;
					}
					goto IL_01c3;
				case 14:
					value._isUserDisabled = isUserDisabled;
					goto IL_04f4;
				case 16:
					value._isUserDisabled = isUserDisabled;
					value.Invert = invert;
					value.BEnemy = bEnemy;
					goto IL_029d;
				case 30:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out bEnemy);
					_ = 3;
					goto IL_01c3;
				case 3:
					if (3 <= b)
					{
						num = 2;
						break;
					}
					goto IL_029d;
				case 4:
					num = ((b <= b2) ? 26 : 29);
					break;
				case 6:
					if (2 <= b)
					{
						num = 34;
						break;
					}
					goto IL_04bf;
				case 11:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out bEnemy);
					if (b != 3)
					{
					}
					goto IL_01c3;
				case 1:
					isUserDisabled = value._isUserDisabled;
					invert = value.Invert;
					bEnemy = value.BEnemy;
					goto IL_02cd;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num2 = (MemoryPackSerializer.release ? 3 : 3);
						num = 19;
					}
					else
					{
						num = 9;
					}
					break;
				case 21:
					num = ((value == null) ? 24 : 12);
					break;
				case 8:
					return;
				case 15:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(cT_OnAir)).OnAfterDeserialize();
						return;
					}
					IL_0387:
					num = 23;
					break;
					IL_04bf:
					num = 7;
					break;
					IL_0175:
					num = 16;
					break;
					IL_01c3:
					num = 13;
					break;
					IL_029d:
					num = 32;
					break;
					IL_04f4:
					num = 6;
					break;
					IL_02a9:
					num = 27;
					break;
					IL_02cd:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 5 : 25);
						break;
					}
					goto IL_01c3;
					IL_046d:
					num = 3;
					break;
				}
			}
		}
	}
}
