namespace cfg.script
{
	[Serializable]
	[MemoryPackable(GenerateType.Object)]
	[Name("轮次第一回合", 0)]
	public class CT_CheckRoundFirstTurn : CConditionTask, IMemoryPackable<CT_CheckRoundFirstTurn>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class CT_CheckRoundFirstTurnFormatter : MemoryPackFormatter<CT_CheckRoundFirstTurn>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CT_CheckRoundFirstTurn value)
			{
				CT_CheckRoundFirstTurn.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref CT_CheckRoundFirstTurn value)
			{
				cfg.script.CT_CheckRoundFirstTurn.Deserialize(ref reader, ref value);
			}
		}

		public const int __ID__ = 424886300;

		[MemoryPackConstructor]
		public CT_CheckRoundFirstTurn()
		{
		}

		public CT_CheckRoundFirstTurn(ByteBuf _buf)
			: base(_buf)
		{
		}

		public static CT_CheckRoundFirstTurn DeserializeCT_CheckRoundFirstTurn(ByteBuf _buf)
		{
			return new CT_CheckRoundFirstTurn(_buf);
		}

		public override int GetTypeId()
		{
			return 424886300;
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

		static CT_CheckRoundFirstTurn()
		{
			cfg.script.CT_CheckRoundFirstTurn.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2021_default;
			__obf_state_2021_3:
				if (!MemoryPackFormatterProvider.IsRegistered<cfg.script.CT_CheckRoundFirstTurn[]>())
				{
					goto __obf_state_2021_1;
				}
				return;
			__obf_state_2021_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.script.CT_CheckRoundFirstTurn[]>)(new ArrayFormatter<CT_CheckRoundFirstTurn>()));
				return;
			__obf_state_2021_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.script.CT_CheckRoundFirstTurn>)(new CT_CheckRoundFirstTurnFormatter()));
				goto IL_001e;
			__obf_state_2021_default:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<cfg.script.CT_CheckRoundFirstTurn>())
					{
						goto __obf_state_2021_0;
					}
					goto IL_001e;
				}
			IL_001e:
				goto __obf_state_2021_3;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CT_CheckRoundFirstTurn? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CT_CheckRoundFirstTurn? value)
		{
			int num = 24;
			bool isUserDisabled = default;
			bool invert = default;
			byte b = default;
			int num2 = default;
			CT_CheckRoundFirstTurn cT_CheckRoundFirstTurn = default;
			byte b2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					value._isUserDisabled = isUserDisabled;
					value.Invert = invert;
					goto IL_0357;
				case 16:
					isUserDisabled = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					invert = (byte)(0) != 0;
					goto IL_02cb;
				case 26:
					value = null;
					goto IL_0357;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 26;
						break;
					}
					num2 = ((!MemoryPackSerializer.release) ? 2 : 2);
					num = 8;
					break;
				case 25:
					return;
				case 20:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					if (b != 2)
					{
					}
					goto IL_0335;
				case 4:
					num = ((value != null) ? 19 : 5);
					break;
				case 27:
					if (2 <= b)
					{
						num = 10;
						break;
					}
					goto IL_0357;
				case 11:
				{
					CT_CheckRoundFirstTurn? obj = value;
					if (obj == null)
					{
						cT_CheckRoundFirstTurn = obj;
						num = 25;
					}
					else
					{
						cT_CheckRoundFirstTurn = obj;
						num = 13;
					}
					break;
				}
				case 7:
					value.Invert = invert;
					goto IL_0357;
				case 22:
					num = ((b > b2) ? 9 : 17);
					break;
				case 14:
					if (2 <= b)
					{
						num = 7;
						break;
					}
					goto IL_0357;
				case 19:
					isUserDisabled = value._isUserDisabled;
					invert = value.Invert;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					goto IL_021c;
				case 17:
					num = ((value != null) ? 1 : 16);
					break;
				case 12:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					_ = 2;
					goto IL_0335;
				case 15:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != (1))
					{
						num = 20;
						break;
					}
					goto IL_0335;
				case 5:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, bool>(out isUserDisabled, out invert);
					goto IL_03ec;
				case 28:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != (1))
					{
						num = 12;
						break;
					}
					goto IL_0335;
				case 2:
					value._isUserDisabled = isUserDisabled;
					goto IL_014c;
				case 0:
					value._isUserDisabled = isUserDisabled;
					goto IL_00bf;
				case 23:
					if ((1) <= b)
					{
						num = 2;
						break;
					}
					goto IL_014c;
				case 21:
					if (value != null)
					{
						goto IL_021c;
					}
					goto IL_03ec;
				case 10:
					value.Invert = invert;
					goto IL_0357;
				case 9:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(CT_CheckRoundFirstTurn)), ((b2)), ((b)));
					goto IL_0357;
				case 1:
					isUserDisabled = value._isUserDisabled;
					invert = value.Invert;
					goto IL_02cb;
				case 18:
					value = new CT_CheckRoundFirstTurn();
					num = (MemoryPackSerializer.release ? 23 : 6);
					break;
				case 8:
					b2 = (byte)num2;
					num = ((b != b2) ? 22 : 4);
					break;
				case 6:
					if ((1) <= b)
					{
						num = 0;
						break;
					}
					goto IL_00bf;
				case 13:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(cT_CheckRoundFirstTurn)).OnAfterDeserialize();
						return;
					}
					IL_02cb:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 15 : 28);
						break;
					}
					goto IL_0335;
					IL_00bf:
					num = 14;
					break;
					IL_014c:
					num = 27;
					break;
					IL_0357:
					num = 11;
					break;
					IL_03ec:
					num = 18;
					break;
					IL_0335:
					num = 21;
					break;
					IL_021c:
					num = 3;
					break;
				}
			}
		}
	}
}
