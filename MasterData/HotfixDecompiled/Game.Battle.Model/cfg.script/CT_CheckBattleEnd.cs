namespace cfg.script
{
	[Serializable]
	[MemoryPackable(GenerateType.Object)]
	[Name("判断战斗是否结束", 0)]
	public class CT_CheckBattleEnd : CConditionTask, IMemoryPackable<CT_CheckBattleEnd>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class CT_CheckBattleEndFormatter : MemoryPackFormatter<CT_CheckBattleEnd>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CT_CheckBattleEnd value)
			{
				CT_CheckBattleEnd.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref CT_CheckBattleEnd value)
			{
				cfg.script.CT_CheckBattleEnd.Deserialize(ref reader, ref value);
			}
		}

		public const int __ID__ = 1610539046;

		[MemoryPackConstructor]
		public CT_CheckBattleEnd()
		{
		}

		public CT_CheckBattleEnd(ByteBuf _buf)
			: base(_buf)
		{
		}

		public static CT_CheckBattleEnd DeserializeCT_CheckBattleEnd(ByteBuf _buf)
		{
			return new CT_CheckBattleEnd(_buf);
		}

		public override int GetTypeId()
		{
			return 1610539046;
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

		static CT_CheckBattleEnd()
		{
			cfg.script.CT_CheckBattleEnd.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2000_default;
			__obf_state_2000_3:
				if (!MemoryPackFormatterProvider.IsRegistered<cfg.script.CT_CheckBattleEnd[]>())
				{
					goto __obf_state_2000_0;
				}
				return;
			__obf_state_2000_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.script.CT_CheckBattleEnd>)(new CT_CheckBattleEndFormatter()));
				goto IL_003c;
			__obf_state_2000_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.script.CT_CheckBattleEnd[]>)(new ArrayFormatter<CT_CheckBattleEnd>()));
				return;
			__obf_state_2000_default:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<cfg.script.CT_CheckBattleEnd>())
					{
						goto __obf_state_2000_2;
					}
					goto IL_003c;
				}
			IL_003c:
				goto __obf_state_2000_3;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CT_CheckBattleEnd? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CT_CheckBattleEnd? value)
		{
			int num = 19;
			bool isUserDisabled = default;
			byte b = default;
			byte b2 = default;
			CT_CheckBattleEnd cT_CheckBattleEnd = default;
			bool invert = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 10:
					value._isUserDisabled = isUserDisabled;
					goto IL_0179;
				case 16:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(CT_CheckBattleEnd)), ((b)), ((b2)));
					goto IL_0087;
				case 25:
					num = ((value != null) ? 5 : 14);
					break;
				case 15:
				{
					CT_CheckBattleEnd? obj = value;
					if (obj == null)
					{
						cT_CheckBattleEnd = obj;
						num = 6;
					}
					else
					{
						cT_CheckBattleEnd = obj;
						num = 22;
					}
					break;
				}
				case 21:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					_ = 2;
					goto IL_01c8;
				case 26:
					if ((1) <= b2)
					{
						num = 10;
						break;
					}
					goto IL_0179;
				case 14:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, bool>(out isUserDisabled, out invert);
					goto IL_0103;
				case 9:
					value.Invert = invert;
					goto IL_0087;
				case 12:
					isUserDisabled = value._isUserDisabled;
					invert = value.Invert;
					goto IL_0351;
				case 1:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b2 != (1))
					{
						num = 21;
						break;
					}
					goto IL_01c8;
				case 5:
					isUserDisabled = value._isUserDisabled;
					invert = value.Invert;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					goto IL_00b8;
				case 13:
					num = ((b2 <= b) ? 11 : 16);
					break;
				case 11:
					num = ((value != null) ? 12 : 8);
					break;
				case 23:
					if (value != null)
					{
						goto IL_00b8;
					}
					goto IL_0103;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b2))
					{
						num2 = ((!MemoryPackSerializer.release) ? 2 : 2);
						num = 18;
					}
					else
					{
						num = 27;
					}
					break;
				case 7:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					if (b2 != 2)
					{
					}
					goto IL_01c8;
				case 20:
					if ((1) <= b2)
					{
						num = 28;
						break;
					}
					goto IL_0318;
				case 3:
					value._isUserDisabled = isUserDisabled;
					value.Invert = invert;
					goto IL_0087;
				case 17:
					value.Invert = invert;
					goto IL_0087;
				case 28:
					value._isUserDisabled = isUserDisabled;
					goto IL_0318;
				case 4:
					value = new CT_CheckBattleEnd();
					num = (MemoryPackSerializer.release ? 20 : 26);
					break;
				case 27:
					value = null;
					goto IL_0087;
				case 0:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b2 != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 7;
						break;
					}
					goto IL_01c8;
				case 8:
					isUserDisabled = (byte)(0) != 0;
					invert = (byte)(0) != 0;
					goto IL_0351;
				case 2:
					if (2 <= b2)
					{
						num = 17;
						break;
					}
					goto IL_0087;
				case 24:
					if (2 <= b2)
					{
						num = 9;
						break;
					}
					goto IL_0087;
				case 6:
					return;
				case 18:
					b = (byte)num2;
					num = ((b2 != b) ? 13 : 25);
					break;
				case 22:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(cT_CheckBattleEnd)).OnAfterDeserialize();
						return;
					}
					IL_00b8:
					num = 3;
					break;
					IL_0351:
					if (b2 != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 0 : 1);
						break;
					}
					goto IL_01c8;
					IL_0087:
					num = 15;
					break;
					IL_0318:
					num = 2;
					break;
					IL_0103:
					num = 4;
					break;
					IL_0179:
					num = 24;
					break;
					IL_01c8:
					num = 23;
					break;
				}
			}
		}
	}
}
