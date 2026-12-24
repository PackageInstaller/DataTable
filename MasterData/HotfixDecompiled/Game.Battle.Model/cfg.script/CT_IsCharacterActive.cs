namespace cfg.script
{
	[Serializable]
	[MemoryPackable(GenerateType.Object)]
	[Name("判断是否在场", 0)]
	public class CT_IsCharacterActive : CConditionTask, IMemoryPackable<CT_IsCharacterActive>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class CT_IsCharacterActiveFormatter : MemoryPackFormatter<CT_IsCharacterActive>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CT_IsCharacterActive value)
			{
				CT_IsCharacterActive.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref CT_IsCharacterActive value)
			{
				cfg.script.CT_IsCharacterActive.Deserialize(ref reader, ref value);
			}
		}

		public const int __ID__ = -452299302;

		[MemoryPackConstructor]
		public CT_IsCharacterActive()
		{
		}

		public CT_IsCharacterActive(ByteBuf _buf)
			: base(_buf)
		{
		}

		public static CT_IsCharacterActive DeserializeCT_IsCharacterActive(ByteBuf _buf)
		{
			return new CT_IsCharacterActive(_buf);
		}

		public override int GetTypeId()
		{
			return -452299302;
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

		static CT_IsCharacterActive()
		{
			cfg.script.CT_IsCharacterActive.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2034_default;
			__obf_state_2034_default:
				if (!MemoryPackFormatterProvider.IsRegistered<cfg.script.CT_IsCharacterActive>())
				{
					goto __obf_state_2034_0;
				}
				goto IL_004d;
			__obf_state_2034_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.script.CT_IsCharacterActive>)(new CT_IsCharacterActiveFormatter()));
				goto IL_004d;
			__obf_state_2034_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.script.CT_IsCharacterActive[]>)(new ArrayFormatter<CT_IsCharacterActive>()));
				return;
			__obf_state_2034_3:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<cfg.script.CT_IsCharacterActive[]>())
					{
						goto __obf_state_2034_1;
					}
					return;
				}
			IL_004d:
				goto __obf_state_2034_3;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CT_IsCharacterActive? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CT_IsCharacterActive? value)
		{
			int num = 6;
			byte b2 = default;
			byte b = default;
			int num2 = default;
			bool isUserDisabled = default;
			bool invert = default;
			CT_IsCharacterActive cT_IsCharacterActive = default;
			while (true)
			{
				switch (num)
				{
				case 26:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(CT_IsCharacterActive)), ((b2)), ((b)));
					goto IL_00a8;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num2 = ((!MemoryPackSerializer.release) ? 2 : 2);
						num = 22;
					}
					else
					{
						num = 8;
					}
					break;
				case 15:
					isUserDisabled = (byte)(0) != 0;
					invert = (byte)(0) != 0;
					goto IL_02a7;
				case 20:
					value._isUserDisabled = isUserDisabled;
					goto IL_029b;
				case 13:
				{
					CT_IsCharacterActive? obj = value;
					if (obj == null)
					{
						cT_IsCharacterActive = obj;
						num = 0;
					}
					else
					{
						cT_IsCharacterActive = obj;
						num = 25;
					}
					break;
				}
				case 24:
					if ((1) <= b)
					{
						num = 10;
						break;
					}
					goto IL_02d5;
				case 18:
					isUserDisabled = value._isUserDisabled;
					invert = value.Invert;
					goto IL_02a7;
				case 11:
					value.Invert = invert;
					goto IL_00a8;
				case 10:
					value._isUserDisabled = isUserDisabled;
					goto IL_02d5;
				case 8:
					value = null;
					goto IL_00a8;
				case 21:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != (1))
					{
						num = 2;
						break;
					}
					goto IL_01f4;
				case 23:
					if (2 <= b)
					{
						num = 11;
						break;
					}
					goto IL_00a8;
				case 3:
					if (value == null)
					{
						goto IL_01df;
					}
					goto IL_02c5;
				case 4:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, bool>(out isUserDisabled, out invert);
					goto IL_01df;
				case 19:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != (1))
					{
						num = 17;
						break;
					}
					goto IL_01f4;
				case 9:
					if (2 <= b)
					{
						num = 5;
						break;
					}
					goto IL_00a8;
				case 7:
					num = ((value == null) ? 4 : 16);
					break;
				case 14:
					value = new CT_IsCharacterActive();
					num = ((!MemoryPackSerializer.release) ? 24 : 27);
					break;
				case 22:
					b2 = (byte)num2;
					num = ((b == b2) ? 7 : 28);
					break;
				case 27:
					if ((1) <= b)
					{
						num = 20;
						break;
					}
					goto IL_029b;
				case 0:
					return;
				case 1:
					value._isUserDisabled = isUserDisabled;
					value.Invert = invert;
					goto IL_00a8;
				case 28:
					num = ((b <= b2) ? 12 : 26);
					break;
				case 12:
					num = ((value == null) ? 15 : 18);
					break;
				case 2:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					_ = 2;
					goto IL_01f4;
				case 16:
					isUserDisabled = value._isUserDisabled;
					invert = value.Invert;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					goto IL_02c5;
				case 17:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					if (b != 2)
					{
					}
					goto IL_01f4;
				case 5:
					value.Invert = invert;
					goto IL_00a8;
				case 25:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(cT_IsCharacterActive)).OnAfterDeserialize();
						return;
					}
					IL_02d5:
					num = 23;
					break;
					IL_00a8:
					num = 13;
					break;
					IL_01f4:
					num = 3;
					break;
					IL_029b:
					num = 9;
					break;
					IL_02c5:
					num = 1;
					break;
					IL_01df:
					num = 14;
					break;
					IL_02a7:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 19 : 21);
						break;
					}
					goto IL_01f4;
				}
			}
		}
	}
}
