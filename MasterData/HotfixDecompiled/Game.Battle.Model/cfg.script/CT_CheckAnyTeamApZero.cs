namespace cfg.script
{
	[Serializable]
	[MemoryPackable(GenerateType.Object)]
	[Name("检测任意方AP为0", 0)]
	public class CT_CheckAnyTeamApZero : CConditionTask, IMemoryPackable<CT_CheckAnyTeamApZero>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class CT_CheckAnyTeamApZeroFormatter : MemoryPackFormatter<CT_CheckAnyTeamApZero>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CT_CheckAnyTeamApZero value)
			{
				CT_CheckAnyTeamApZero.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref CT_CheckAnyTeamApZero value)
			{
				cfg.script.CT_CheckAnyTeamApZero.Deserialize(ref reader, ref value);
			}
		}

		public const int __ID__ = -1492052765;

		[MemoryPackConstructor]
		public CT_CheckAnyTeamApZero()
		{
		}

		public CT_CheckAnyTeamApZero(ByteBuf _buf)
			: base(_buf)
		{
		}

		public static CT_CheckAnyTeamApZero DeserializeCT_CheckAnyTeamApZero(ByteBuf _buf)
		{
			return new CT_CheckAnyTeamApZero(_buf);
		}

		public override int GetTypeId()
		{
			return ExprUtility.Xor((2008930972), (-793981313));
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

		static CT_CheckAnyTeamApZero()
		{
			cfg.script.CT_CheckAnyTeamApZero.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_1999_default;
			__obf_state_1999_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.script.CT_CheckAnyTeamApZero>)(new CT_CheckAnyTeamApZeroFormatter()));
				goto IL_001e;
			__obf_state_1999_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.script.CT_CheckAnyTeamApZero[]>)(new ArrayFormatter<CT_CheckAnyTeamApZero>()));
				return;
			__obf_state_1999_default:
				if (!MemoryPackFormatterProvider.IsRegistered<cfg.script.CT_CheckAnyTeamApZero>())
				{
					goto __obf_state_1999_3;
				}
				goto IL_001e;
			__obf_state_1999_1:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<cfg.script.CT_CheckAnyTeamApZero[]>())
					{
						goto __obf_state_1999_2;
					}
					return;
				}
			IL_001e:
				goto __obf_state_1999_1;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CT_CheckAnyTeamApZero? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CT_CheckAnyTeamApZero? value)
		{
			int num = 18;
			bool isUserDisabled = default;
			byte b = default;
			bool invert = default;
			CT_CheckAnyTeamApZero cT_CheckAnyTeamApZero = default;
			byte b2 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 9:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != (1))
					{
						num = 1;
						break;
					}
					goto IL_03b9;
				case 24:
					isUserDisabled = (byte)(0) != 0;
					invert = (byte)(0) != 0;
					goto IL_0313;
				case 14:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					if (b != 2)
					{
					}
					goto IL_03b9;
				case 1:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					_ = 2;
					goto IL_03b9;
				case 19:
				{
					CT_CheckAnyTeamApZero? obj = value;
					if (obj == null)
					{
						cT_CheckAnyTeamApZero = obj;
						num = 12;
					}
					else
					{
						cT_CheckAnyTeamApZero = obj;
						num = 11;
					}
					break;
				}
				case 25:
					num = ((b > b2) ? 22 : 10);
					break;
				case 6:
					value.Invert = invert;
					goto IL_0225;
				case 10:
					num = ((value != null) ? 27 : 24);
					break;
				case 8:
					value = new CT_CheckAnyTeamApZero();
					num = ((!MemoryPackSerializer.release) ? 5 : 13);
					break;
				case 26:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != (1))
					{
						num = 14;
						break;
					}
					goto IL_03b9;
				case 15:
					value.Invert = invert;
					goto IL_0225;
				case 16:
					if (value != null)
					{
						goto IL_00e2;
					}
					goto IL_0284;
				case 21:
					isUserDisabled = value._isUserDisabled;
					invert = value.Invert;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					goto IL_00e2;
				case 27:
					isUserDisabled = value._isUserDisabled;
					invert = value.Invert;
					goto IL_0313;
				case 20:
					value._isUserDisabled = isUserDisabled;
					goto IL_016b;
				case 23:
					value._isUserDisabled = isUserDisabled;
					value.Invert = invert;
					goto IL_0225;
				case 5:
					if ((1) <= b)
					{
						num = 3;
						break;
					}
					goto IL_037a;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num2 = ((!MemoryPackSerializer.release) ? 2 : 2);
						num = 4;
					}
					else
					{
						num = 2;
					}
					break;
				case 7:
					if (2 <= b)
					{
						num = 6;
						break;
					}
					goto IL_0225;
				case 13:
					if ((1) <= b)
					{
						num = 20;
						break;
					}
					goto IL_016b;
				case 0:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, bool>(out isUserDisabled, out invert);
					goto IL_0284;
				case 2:
					value = null;
					goto IL_0225;
				case 4:
					b2 = (byte)num2;
					num = ((b != b2) ? 25 : 28);
					break;
				case 12:
					return;
				case 3:
					value._isUserDisabled = isUserDisabled;
					goto IL_037a;
				case 22:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(CT_CheckAnyTeamApZero)), ((b2)), ((b)));
					goto IL_0225;
				case 28:
					num = ((value == null) ? 0 : 21);
					break;
				case 17:
					if (2 <= b)
					{
						num = 15;
						break;
					}
					goto IL_0225;
				case 11:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(cT_CheckAnyTeamApZero)).OnAfterDeserialize();
						return;
					}
					IL_03b9:
					num = 16;
					break;
					IL_0225:
					num = 19;
					break;
					IL_0313:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 9 : 26);
						break;
					}
					goto IL_03b9;
					IL_037a:
					num = 17;
					break;
					IL_016b:
					num = 7;
					break;
					IL_00e2:
					num = 23;
					break;
					IL_0284:
					num = 8;
					break;
				}
			}
		}
	}
}
