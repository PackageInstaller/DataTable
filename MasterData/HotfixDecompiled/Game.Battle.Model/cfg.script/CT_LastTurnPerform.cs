namespace cfg.script
{
	[Serializable]
	[MemoryPackable(GenerateType.Object)]
	[Name("前一回合为表演", 0)]
	public class CT_LastTurnPerform : CConditionTask, IMemoryPackable<CT_LastTurnPerform>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class CT_LastTurnPerformFormatter : MemoryPackFormatter<CT_LastTurnPerform>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CT_LastTurnPerform value)
			{
				CT_LastTurnPerform.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref CT_LastTurnPerform value)
			{
				cfg.script.CT_LastTurnPerform.Deserialize(ref reader, ref value);
			}
		}

		public const int __ID__ = 1632073155;

		[MemoryPackConstructor]
		public CT_LastTurnPerform()
		{
		}

		public CT_LastTurnPerform(ByteBuf _buf)
			: base(_buf)
		{
		}

		public static CT_LastTurnPerform DeserializeCT_LastTurnPerform(ByteBuf _buf)
		{
			return new CT_LastTurnPerform(_buf);
		}

		public override int GetTypeId()
		{
			return ExprUtility.Add((-1458854020), (-1204040121));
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

		static CT_LastTurnPerform()
		{
			cfg.script.CT_LastTurnPerform.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2036_default;
			__obf_state_2036_2:
				if (!MemoryPackFormatterProvider.IsRegistered<cfg.script.CT_LastTurnPerform[]>())
				{
					goto __obf_state_2036_1;
				}
				return;
			__obf_state_2036_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.script.CT_LastTurnPerform>)(new CT_LastTurnPerformFormatter()));
				goto IL_004d;
			__obf_state_2036_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.script.CT_LastTurnPerform[]>)(new ArrayFormatter<CT_LastTurnPerform>()));
				return;
			__obf_state_2036_default:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<cfg.script.CT_LastTurnPerform>())
					{
						goto __obf_state_2036_3;
					}
					goto IL_004d;
				}
			IL_004d:
				goto __obf_state_2036_2;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CT_LastTurnPerform? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CT_LastTurnPerform? value)
		{
			int num = 2;
			bool isUserDisabled = default;
			bool invert = default;
			byte b = default;
			byte b2 = default;
			int num2 = default;
			CT_LastTurnPerform cT_LastTurnPerform = default;
			while (true)
			{
				switch (num)
				{
				case 16:
					value = new CT_LastTurnPerform();
					num = ((!MemoryPackSerializer.release) ? 12 : 24);
					break;
				case 26:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, bool>(out isUserDisabled, out invert);
					goto IL_035c;
				case 4:
					num = ((b > b2) ? 20 : 23);
					break;
				case 17:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					_ = 2;
					goto IL_00e8;
				case 6:
					value.Invert = invert;
					goto IL_017c;
				case 23:
					num = ((value != null) ? 25 : 22);
					break;
				case 21:
					value.Invert = invert;
					goto IL_017c;
				case 1:
					return;
				case 13:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != (1))
					{
						num = 3;
						break;
					}
					goto IL_00e8;
				case 0:
					if (2 <= b)
					{
						num = 6;
						break;
					}
					goto IL_017c;
				case 27:
					b2 = (byte)num2;
					num = ((b == b2) ? 19 : 4);
					break;
				case 22:
					isUserDisabled = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					invert = (byte)(0) != 0;
					goto IL_00e3;
				case 3:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					if (b != 2)
					{
					}
					goto IL_00e8;
				case 15:
					isUserDisabled = value._isUserDisabled;
					invert = value.Invert;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					goto IL_012f;
				case 7:
					if (2 <= b)
					{
						num = 21;
						break;
					}
					goto IL_017c;
				case 24:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 18;
						break;
					}
					goto IL_03f8;
				case 12:
					if ((1) <= b)
					{
						num = 8;
						break;
					}
					goto IL_026b;
				case 20:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(CT_LastTurnPerform)), ((b2)), ((b)));
					goto IL_017c;
				case 14:
					value = null;
					goto IL_017c;
				case 8:
					value._isUserDisabled = isUserDisabled;
					goto IL_026b;
				case 11:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != (1))
					{
						num = 17;
						break;
					}
					goto IL_00e8;
				case 19:
					num = ((value != null) ? 15 : 26);
					break;
				case 25:
					isUserDisabled = value._isUserDisabled;
					invert = value.Invert;
					goto IL_00e3;
				case 28:
					value._isUserDisabled = isUserDisabled;
					value.Invert = invert;
					goto IL_017c;
				case 5:
				{
					CT_LastTurnPerform? obj = value;
					if (obj == null)
					{
						cT_LastTurnPerform = obj;
						num = 1;
					}
					else
					{
						cT_LastTurnPerform = obj;
						num = 9;
					}
					break;
				}
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num2 = ((!MemoryPackSerializer.release) ? 2 : 2);
						num = 27;
					}
					else
					{
						num = 14;
					}
					break;
				case 10:
					if (value != null)
					{
						goto IL_012f;
					}
					goto IL_035c;
				case 18:
					value._isUserDisabled = isUserDisabled;
					goto IL_03f8;
				case 9:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(cT_LastTurnPerform)).OnAfterDeserialize();
						return;
					}
					IL_017c:
					num = 5;
					break;
					IL_00e8:
					num = 10;
					break;
					IL_035c:
					num = 16;
					break;
					IL_026b:
					num = 7;
					break;
					IL_03f8:
					num = 0;
					break;
					IL_012f:
					num = 28;
					break;
					IL_00e3:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 11 : 13);
						break;
					}
					goto IL_00e8;
				}
			}
		}
	}
}
