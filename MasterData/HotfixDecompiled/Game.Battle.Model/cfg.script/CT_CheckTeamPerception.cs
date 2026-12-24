namespace cfg.script
{
	[Serializable]
	[MemoryPackable(GenerateType.Object)]
	[Name("检测队伍感知", 0)]
	public class CT_CheckTeamPerception : CConditionTask, IMemoryPackable<CT_CheckTeamPerception>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class CT_CheckTeamPerceptionFormatter : MemoryPackFormatter<CT_CheckTeamPerception>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CT_CheckTeamPerception value)
			{
				CT_CheckTeamPerception.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref CT_CheckTeamPerception value)
			{
				cfg.script.CT_CheckTeamPerception.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("ct")]
		[LubanName("cmpType")]
		[MemoryPackOrder(0)]
		public ENumericCmpType CmpType;

		[fsSerializeAs("v")]
		[LubanName("value")]
		[MemoryPackOrder(1)]
		public int Value;

		public const int __ID__ = -1323904609;

		[MemoryPackConstructor]
		public CT_CheckTeamPerception()
		{
		}

		public CT_CheckTeamPerception(ByteBuf _buf)
			: base(_buf)
		{
			CmpType = (ENumericCmpType)((ByteBuf)(_buf)).ReadInt();
			Value = ((ByteBuf)(_buf)).ReadInt();
		}

		public static CT_CheckTeamPerception DeserializeCT_CheckTeamPerception(ByteBuf _buf)
		{
			return new CT_CheckTeamPerception(_buf);
		}

		public override int GetTypeId()
		{
			return -1323904609;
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
			string[] array = new string[7];
			array[ExprUtility.Multiply((-1691519837), (0))] = "{ Invert:";
			array[1] = Invert.ToString();
			array[2] = ",CmpType:";
			array[3] = CmpType.ToString();
			array[4] = ",Value:";
			array[5] = Value.ToString();
			array[6] = ",}";
			return string.Concat(array);
		}

		public new string DisplayName()
		{
			return ToString();
		}

		static CT_CheckTeamPerception()
		{
			cfg.script.CT_CheckTeamPerception.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2027_default;
			__obf_state_2027_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.script.ENumericCmpType>)(new UnmanagedFormatter<ENumericCmpType>()));
				return;
			__obf_state_2027_5:
				if (!MemoryPackFormatterProvider.IsRegistered<cfg.script.CT_CheckTeamPerception[]>())
				{
					goto __obf_state_2027_1;
				}
				goto IL_0026;
			__obf_state_2027_0:
				if (!MemoryPackFormatterProvider.IsRegistered<cfg.script.ENumericCmpType>())
				{
					goto __obf_state_2027_4;
				}
				return;
			__obf_state_2027_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.script.CT_CheckTeamPerception>)(new CT_CheckTeamPerceptionFormatter()));
				goto IL_00ac;
			__obf_state_2027_default:
				if (!MemoryPackFormatterProvider.IsRegistered<cfg.script.CT_CheckTeamPerception>())
				{
					goto __obf_state_2027_3;
				}
				goto IL_00ac;
			__obf_state_2027_1:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.script.CT_CheckTeamPerception[]>)(new ArrayFormatter<CT_CheckTeamPerception>()));
					goto IL_0026;
				}
			IL_00ac:
				goto __obf_state_2027_5;
			IL_0026:
				goto __obf_state_2027_0;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CT_CheckTeamPerception? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? (4) : ExprUtility.Add((2018297415), (-2018297411)));
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled, in value.Invert, in value.CmpType, in value.Value);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CT_CheckTeamPerception? value)
		{
			int num = 12;
			byte b = default;
			bool invert = default;
			bool isUserDisabled = default;
			ENumericCmpType cmpType = default;
			int value2 = default;
			byte b2 = default;
			int num3 = default;
			CT_CheckTeamPerception cT_CheckTeamPerception = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = (MemoryPackSerializer.release ? 39 : 31);
					}
					else
					{
						num = 7;
					}
					break;
				case 21:
					value.Invert = invert;
					goto IL_03bb;
				case 27:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, bool, cfg.script.ENumericCmpType, int>(out isUserDisabled, out invert, out cmpType, out value2);
					goto IL_04b1;
				case 39:
					num2 = 4;
					goto IL_0679;
				case 3:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out value2);
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
					}
					goto IL_0508;
				case 22:
					isUserDisabled = (byte)(0) != 0;
					invert = (byte)(0) != 0;
					cmpType = (ENumericCmpType)(0);
					value2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_02e7;
				case 13:
					value.Invert = invert;
					goto IL_0121;
				case 5:
					value.CmpType = cmpType;
					goto IL_0368;
				case 16:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					if (b != 2)
					{
						num = 38;
						break;
					}
					goto IL_0508;
				case 14:
					if ((1) <= b)
					{
						num = 30;
						break;
					}
					goto IL_0544;
				case 41:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(CT_CheckTeamPerception)), ((b2)), ((b)));
					goto IL_0468;
				case 15:
					value = new CT_CheckTeamPerception();
					num = ((!MemoryPackSerializer.release) ? 19 : 14);
					break;
				case 2:
					num = ((value != null) ? 34 : 22);
					break;
				case 20:
					b2 = (byte)num3;
					num = ((b == b2) ? 25 : 11);
					break;
				case 1:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != (1))
					{
						num = 16;
						break;
					}
					goto IL_0508;
				case 26:
					value._isUserDisabled = isUserDisabled;
					goto IL_04bd;
				case 0:
					if (2 <= b)
					{
						num = 21;
						break;
					}
					goto IL_03bb;
				case 40:
					isUserDisabled = value._isUserDisabled;
					invert = value.Invert;
					cmpType = value.CmpType;
					value2 = value.Value;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.script.ENumericCmpType>(out cmpType);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out value2);
					goto IL_066d;
				case 6:
					value.CmpType = cmpType;
					goto IL_0209;
				case 17:
					if (3 <= b)
					{
						num = 5;
						break;
					}
					goto IL_0368;
				case 30:
					value._isUserDisabled = isUserDisabled;
					goto IL_0544;
				case 7:
					value = null;
					goto IL_0468;
				case 31:
					num2 = ExprUtility.Add((2018297415), (-2018297411));
					goto IL_0679;
				case 34:
					isUserDisabled = value._isUserDisabled;
					invert = value.Invert;
					cmpType = value.CmpType;
					value2 = value.Value;
					goto IL_02e7;
				case 42:
					if (4 <= b)
					{
						num = 37;
						break;
					}
					goto IL_0468;
				case 24:
					return;
				case 35:
					if (value == null)
					{
						goto IL_04b1;
					}
					goto IL_066d;
				case 9:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out value2);
					_ = 4;
					goto IL_0508;
				case 37:
					value.Value = value2;
					goto IL_0468;
				case 11:
					num = ((b > b2) ? 41 : 2);
					break;
				case 25:
					num = ((value == null) ? 27 : 40);
					break;
				case 18:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 10;
						break;
					}
					goto IL_0508;
				case 38:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.script.ENumericCmpType>(out cmpType);
					if (b != 3)
					{
						num = 3;
						break;
					}
					goto IL_0508;
				case 8:
					if (4 <= b)
					{
						num = 36;
						break;
					}
					goto IL_0468;
				case 10:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					if (b != 2)
					{
						num = 32;
						break;
					}
					goto IL_0508;
				case 23:
					if (2 <= b)
					{
						num = 13;
						break;
					}
					goto IL_0121;
				case 32:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.script.ENumericCmpType>(out cmpType);
					if (b != 3)
					{
						num = 9;
						break;
					}
					goto IL_0508;
				case 28:
					value._isUserDisabled = isUserDisabled;
					value.Invert = invert;
					value.CmpType = cmpType;
					value.Value = value2;
					goto IL_0468;
				case 36:
					value.Value = value2;
					goto IL_0468;
				case 33:
					if (3 <= b)
					{
						num = 6;
						break;
					}
					goto IL_0209;
				case 19:
					if ((1) <= b)
					{
						num = 26;
						break;
					}
					goto IL_04bd;
				case 4:
				{
					CT_CheckTeamPerception? obj = value;
					if (obj == null)
					{
						cT_CheckTeamPerception = obj;
						num = 24;
					}
					else
					{
						cT_CheckTeamPerception = obj;
						num = 29;
					}
					break;
				}
				case 29:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(cT_CheckTeamPerception)).OnAfterDeserialize();
						return;
					}
					IL_0508:
					num = 35;
					break;
					IL_0679:
					num3 = num2;
					num = 20;
					break;
					IL_0468:
					num = 4;
					break;
					IL_0544:
					num = 0;
					break;
					IL_04b1:
					num = 15;
					break;
					IL_0368:
					num = 8;
					break;
					IL_0121:
					num = 17;
					break;
					IL_0209:
					num = 42;
					break;
					IL_066d:
					num = 28;
					break;
					IL_02e7:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 1 : 18);
						break;
					}
					goto IL_0508;
					IL_04bd:
					num = 23;
					break;
					IL_03bb:
					num = 33;
					break;
				}
			}
		}
	}
}
