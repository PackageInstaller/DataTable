namespace cfg.script
{
	[Serializable]
	[MemoryPackable(GenerateType.Object)]
	[Name("判断当前出手权", 0)]
	public class CT_CheckExecutant : CConditionTask, IMemoryPackable<CT_CheckExecutant>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class CT_CheckExecutantFormatter : MemoryPackFormatter<CT_CheckExecutant>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CT_CheckExecutant value)
			{
				CT_CheckExecutant.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref CT_CheckExecutant value)
			{
				cfg.script.CT_CheckExecutant.Deserialize(ref reader, ref value);
			}
		}

		public const int __ID__ = 1007511578;

		[MemoryPackConstructor]
		public CT_CheckExecutant()
		{
		}

		public CT_CheckExecutant(ByteBuf _buf)
			: base(_buf)
		{
		}

		public static CT_CheckExecutant DeserializeCT_CheckExecutant(ByteBuf _buf)
		{
			return new CT_CheckExecutant(_buf);
		}

		public override int GetTypeId()
		{
			return 1007511578;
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
			return "{ Invert:" + Invert + ",}";
		}

		public new string DisplayName()
		{
			return ToString();
		}

		static CT_CheckExecutant()
		{
			cfg.script.CT_CheckExecutant.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2012_default;
			__obf_state_2012_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.script.CT_CheckExecutant[]>)(new ArrayFormatter<CT_CheckExecutant>()));
				return;
			__obf_state_2012_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.script.CT_CheckExecutant>)(new CT_CheckExecutantFormatter()));
				goto IL_0048;
			__obf_state_2012_3:
				if (!MemoryPackFormatterProvider.IsRegistered<cfg.script.CT_CheckExecutant[]>())
				{
					goto __obf_state_2012_0;
				}
				return;
			__obf_state_2012_default:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<cfg.script.CT_CheckExecutant>())
					{
						goto __obf_state_2012_2;
					}
					goto IL_0048;
				}
			IL_0048:
				goto __obf_state_2012_3;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CT_CheckExecutant? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 2 : 2);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled, in value.Invert);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CT_CheckExecutant? value)
		{
			int num = 12;
			byte b = default;
			byte b2 = default;
			bool isUserDisabled = default;
			bool invert = default;
			int num2 = default;
			CT_CheckExecutant cT_CheckExecutant = default;
			while (true)
			{
				switch (num)
				{
				case 27:
					num = ((b <= b2) ? 22 : 10);
					break;
				case 15:
					value._isUserDisabled = isUserDisabled;
					value.Invert = invert;
					goto IL_01c1;
				case 8:
					if (2 <= b)
					{
						num = 2;
						break;
					}
					goto IL_01c1;
				case 24:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, bool>(out isUserDisabled, out invert);
					goto IL_03a7;
				case 19:
					value._isUserDisabled = isUserDisabled;
					goto IL_03c9;
				case 28:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					if (b != 2)
					{
					}
					goto IL_0223;
				case 9:
					if ((1) <= b)
					{
						num = 19;
						break;
					}
					goto IL_03c9;
				case 2:
					value.Invert = invert;
					goto IL_01c1;
				case 10:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(CT_CheckExecutant)), ((b2)), ((b)));
					goto IL_01c1;
				case 0:
					b2 = (byte)num2;
					num = ((b != b2) ? 27 : 11);
					break;
				case 5:
					value._isUserDisabled = isUserDisabled;
					goto IL_010c;
				case 22:
					num = ((value != null) ? 26 : 14);
					break;
				case 14:
					isUserDisabled = (byte)(0) != 0;
					invert = (byte)(0) != 0;
					goto IL_013d;
				case 11:
					num = ((value == null) ? 24 : 4);
					break;
				case 16:
					value = null;
					goto IL_01c1;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 16;
						break;
					}
					num2 = (MemoryPackSerializer.release ? 2 : 2);
					num = 0;
					break;
				case 23:
					if (2 <= b)
					{
						num = 20;
						break;
					}
					goto IL_01c1;
				case 25:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					_ = 2;
					goto IL_0223;
				case 3:
				{
					CT_CheckExecutant? obj = value;
					if (obj == null)
					{
						cT_CheckExecutant = obj;
						num = 17;
					}
					else
					{
						cT_CheckExecutant = obj;
						num = 6;
					}
					break;
				}
				case 26:
					isUserDisabled = value._isUserDisabled;
					invert = value.Invert;
					goto IL_013d;
				case 7:
					if ((1) <= b)
					{
						num = 5;
						break;
					}
					goto IL_010c;
				case 13:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 28;
						break;
					}
					goto IL_0223;
				case 17:
					return;
				case 4:
					isUserDisabled = value._isUserDisabled;
					invert = value.Invert;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					goto IL_026c;
				case 21:
					if (value != null)
					{
						goto IL_026c;
					}
					goto IL_03a7;
				case 1:
					value = new CT_CheckExecutant();
					num = (MemoryPackSerializer.release ? 7 : 9);
					break;
				case 20:
					value.Invert = invert;
					goto IL_01c1;
				case 18:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != (1))
					{
						num = 25;
						break;
					}
					goto IL_0223;
				case 6:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(cT_CheckExecutant)).OnAfterDeserialize();
						return;
					}
					IL_03a7:
					num = 1;
					break;
					IL_026c:
					num = 15;
					break;
					IL_010c:
					num = 23;
					break;
					IL_01c1:
					num = 3;
					break;
					IL_0223:
					num = 21;
					break;
					IL_013d:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 13 : 18);
						break;
					}
					goto IL_0223;
					IL_03c9:
					num = 8;
					break;
				}
			}
		}
	}
}
