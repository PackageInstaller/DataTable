namespace VGame.UniScript.Impl
{
	[Name("向敌方队伍输入按键", 0)]
	[MemoryPackable(GenerateType.Object)]
	public class AT_InputKeyToOtherTeam : SimpleTask, IMemoryPackable<AT_InputKeyToOtherTeam>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class AT_InputKeyToOtherTeamFormatter : MemoryPackFormatter<AT_InputKeyToOtherTeam>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_InputKeyToOtherTeam value)
			{
				AT_InputKeyToOtherTeam.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref AT_InputKeyToOtherTeam value)
			{
				AT_InputKeyToOtherTeam.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("vk")]
		[MemoryPackOrder(1)]
		[ArgIndex(1)]
		public EInputKey vKey;

		static AT_InputKeyToOtherTeam()
		{
			AT_InputKeyToOtherTeam.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2278_default;
			__obf_state_2278_0:
				if (!MemoryPackFormatterProvider.IsRegistered<AT_InputKeyToOtherTeam[]>())
				{
					goto __obf_state_2278_5;
				}
				goto IL_003c;
			__obf_state_2278_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_InputKeyToOtherTeam>)(new AT_InputKeyToOtherTeamFormatter()));
				goto IL_006d;
			__obf_state_2278_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<EInputKey>)(new UnmanagedFormatter<EInputKey>()));
				return;
			__obf_state_2278_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_InputKeyToOtherTeam[]>)(new ArrayFormatter<AT_InputKeyToOtherTeam>()));
				goto IL_003c;
			__obf_state_2278_1:
				if (!MemoryPackFormatterProvider.IsRegistered<EInputKey>())
				{
					goto __obf_state_2278_4;
				}
				return;
			__obf_state_2278_default:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<AT_InputKeyToOtherTeam>())
					{
						goto __obf_state_2278_2;
					}
					goto IL_006d;
				}
			IL_003c:
				goto __obf_state_2278_1;
			IL_006d:
				goto __obf_state_2278_0;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_InputKeyToOtherTeam? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 2 : 2);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled, in value.vKey);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref AT_InputKeyToOtherTeam? value)
		{
			int num = 28;
			byte b = default;
			bool isUserDisabled = default;
			EInputKey eInputKey = default;
			byte b2 = default;
			int num2 = default;
			AT_InputKeyToOtherTeam aT_InputKeyToOtherTeam = default;
			while (true)
			{
				switch (num)
				{
				case 9:
					if (2 <= b)
					{
						num = 23;
						break;
					}
					goto IL_00ac;
				case 18:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 6;
						break;
					}
					goto IL_01c3;
				case 0:
					isUserDisabled = value._isUserDisabled;
					eInputKey = value.vKey;
					goto IL_01a3;
				case 3:
					value._isUserDisabled = isUserDisabled;
					goto IL_02b2;
				case 11:
					value = new AT_InputKeyToOtherTeam();
					num = ((!MemoryPackSerializer.release) ? 27 : 21);
					break;
				case 4:
					num = ((b <= b2) ? 5 : 19);
					break;
				case 24:
					return;
				case 22:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != (1))
					{
						num = 10;
						break;
					}
					goto IL_01c3;
				case 7:
					num = ((value == null) ? 8 : 12);
					break;
				case 13:
					value = null;
					goto IL_00ac;
				case 25:
					if (2 <= b)
					{
						num = 26;
						break;
					}
					goto IL_00ac;
				case 27:
					if ((1) <= b)
					{
						num = 3;
						break;
					}
					goto IL_02b2;
				case 10:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<EInputKey>(out eInputKey);
					if (b != 2)
					{
					}
					goto IL_01c3;
				case 14:
					if (value == null)
					{
						goto IL_01df;
					}
					goto IL_02a6;
				case 6:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<EInputKey>(out eInputKey);
					_ = 2;
					goto IL_01c3;
				case 8:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, EInputKey>(out isUserDisabled, out eInputKey);
					goto IL_01df;
				case 15:
					value._isUserDisabled = isUserDisabled;
					goto IL_00f9;
				case 21:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 15;
						break;
					}
					goto IL_00f9;
				case 1:
					b2 = (byte)num2;
					num = ((b != b2) ? 4 : 7);
					break;
				case 5:
					num = ((value == null) ? 20 : 0);
					break;
				case 23:
					value.vKey = eInputKey;
					goto IL_00ac;
				case 20:
					isUserDisabled = (byte)(0) != 0;
					eInputKey = (EInputKey)ExprUtility.Multiply((-1691519837), (0));
					goto IL_01a3;
				case 19:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(AT_InputKeyToOtherTeam)), ((b2)), ((b)));
					goto IL_00ac;
				case 17:
					value._isUserDisabled = isUserDisabled;
					value.vKey = eInputKey;
					goto IL_00ac;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 13;
						break;
					}
					num2 = (MemoryPackSerializer.release ? 2 : 2);
					num = 1;
					break;
				case 26:
					value.vKey = eInputKey;
					goto IL_00ac;
				case 16:
				{
					AT_InputKeyToOtherTeam? obj = value;
					if (obj == null)
					{
						aT_InputKeyToOtherTeam = obj;
						num = 24;
					}
					else
					{
						aT_InputKeyToOtherTeam = obj;
						num = 2;
					}
					break;
				}
				case 12:
					isUserDisabled = value._isUserDisabled;
					eInputKey = value.vKey;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<EInputKey>(out eInputKey);
					goto IL_02a6;
				case 2:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(aT_InputKeyToOtherTeam)).OnAfterDeserialize();
						return;
					}
					IL_02b2:
					num = 25;
					break;
					IL_01a3:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 22 : 18);
						break;
					}
					goto IL_01c3;
					IL_00ac:
					num = 16;
					break;
					IL_01c3:
					num = 14;
					break;
					IL_00f9:
					num = 9;
					break;
					IL_02a6:
					num = 17;
					break;
					IL_01df:
					num = 11;
					break;
				}
			}
		}
	}
}
