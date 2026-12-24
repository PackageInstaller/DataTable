namespace VGame.UniScript.Impl
{
	[Name("判断战斗是否结束", 0)]
	[MemoryPackable(GenerateType.Object)]
	public class CT_CheckBattleEnd : ConditionTask, IMemoryPackable<CT_CheckBattleEnd>, IMemoryPackFormatterRegister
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
				VGame.UniScript.Impl.CT_CheckBattleEnd.Deserialize(ref reader, ref value);
			}
		}

		static CT_CheckBattleEnd()
		{
			VGame.UniScript.Impl.CT_CheckBattleEnd.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2040_default;
			__obf_state_2040_default:
				if (!MemoryPackFormatterProvider.IsRegistered<VGame.UniScript.Impl.CT_CheckBattleEnd>())
				{
					goto __obf_state_2040_0;
				}
				goto IL_0045;
			__obf_state_2040_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<VGame.UniScript.Impl.CT_CheckBattleEnd>)(new CT_CheckBattleEndFormatter()));
				goto IL_0045;
			__obf_state_2040_1:
				if (!MemoryPackFormatterProvider.IsRegistered<VGame.UniScript.Impl.CT_CheckBattleEnd[]>())
				{
					goto __obf_state_2040_2;
				}
				return;
			__obf_state_2040_2:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<VGame.UniScript.Impl.CT_CheckBattleEnd[]>)(new ArrayFormatter<CT_CheckBattleEnd>()));
					return;
				}
			IL_0045:
				goto __obf_state_2040_1;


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
			int num = 24;
			bool isUserDisabled = default;
			bool invert = default;
			byte b = default;
			byte b2 = default;
			int num2 = default;
			CT_CheckBattleEnd cT_CheckBattleEnd = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, bool>(out isUserDisabled, out invert);
					goto IL_018a;
				case 22:
					num = ((value != null) ? 16 : 18);
					break;
				case 20:
					if (2 <= b)
					{
						num = 6;
						break;
					}
					goto IL_0159;
				case 19:
					value.Invert = invert;
					goto IL_0159;
				case 18:
					isUserDisabled = (byte)(0) != 0;
					invert = (byte)(0) != 0;
					goto IL_02b0;
				case 26:
					return;
				case 10:
					if (value == null)
					{
						goto IL_018a;
					}
					goto IL_02e9;
				case 17:
					value._isUserDisabled = isUserDisabled;
					goto IL_00e6;
				case 14:
					if ((1) <= b)
					{
						num = 11;
						break;
					}
					goto IL_01d5;
				case 4:
					b2 = (byte)num2;
					num = ((b == b2) ? 25 : 12);
					break;
				case 23:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(CT_CheckBattleEnd)), ((b2)), ((b)));
					goto IL_0159;
				case 25:
					num = ((value == null) ? 0 : 27);
					break;
				case 13:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 17;
						break;
					}
					goto IL_00e6;
				case 21:
					if (2 <= b)
					{
						num = 19;
						break;
					}
					goto IL_0159;
				case 11:
					value._isUserDisabled = isUserDisabled;
					goto IL_01d5;
				case 6:
					value.Invert = invert;
					goto IL_0159;
				case 3:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					_ = 2;
					goto IL_00f2;
				case 27:
					isUserDisabled = value._isUserDisabled;
					invert = value.Invert;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					goto IL_02e9;
				case 1:
					value = null;
					goto IL_0159;
				case 28:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					if (b != 2)
					{
					}
					goto IL_00f2;
				case 8:
					value = new CT_CheckBattleEnd();
					num = (MemoryPackSerializer.release ? 13 : 14);
					break;
				case 9:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != (1))
					{
						num = 3;
						break;
					}
					goto IL_00f2;
				case 16:
					isUserDisabled = value._isUserDisabled;
					invert = value.Invert;
					goto IL_02b0;
				case 5:
				{
					CT_CheckBattleEnd? obj = value;
					if (obj == null)
					{
						cT_CheckBattleEnd = obj;
						num = 26;
					}
					else
					{
						cT_CheckBattleEnd = obj;
						num = 2;
					}
					break;
				}
				case 15:
					value._isUserDisabled = isUserDisabled;
					value.Invert = invert;
					goto IL_0159;
				case 12:
					num = ((b <= b2) ? 22 : 23);
					break;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num2 = (MemoryPackSerializer.release ? 2 : 2);
						num = 4;
					}
					else
					{
						num = 1;
					}
					break;
				case 7:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != (1))
					{
						num = 28;
						break;
					}
					goto IL_00f2;
				case 2:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(cT_CheckBattleEnd)).OnAfterDeserialize();
						return;
					}
					IL_018a:
					num = 8;
					break;
					IL_01d5:
					num = 21;
					break;
					IL_00e6:
					num = 20;
					break;
					IL_02e9:
					num = 15;
					break;
					IL_02b0:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 7 : 9);
						break;
					}
					goto IL_00f2;
					IL_0159:
					num = 5;
					break;
					IL_00f2:
					num = 10;
					break;
				}
			}
		}
	}
}
