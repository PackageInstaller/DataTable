namespace VGame.UniScript.Impl
{
	[Name("向己方队伍输入按键", 0)]
	[MemoryPackable(GenerateType.Object)]
	public class AT_InputKeyToSelfTeam : SimpleTask, IMemoryPackable<AT_InputKeyToSelfTeam>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class AT_InputKeyToSelfTeamFormatter : MemoryPackFormatter<AT_InputKeyToSelfTeam>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_InputKeyToSelfTeam value)
			{
				AT_InputKeyToSelfTeam.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref AT_InputKeyToSelfTeam value)
			{
				AT_InputKeyToSelfTeam.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("vk")]
		[MemoryPackOrder(1)]
		[ArgIndex(1)]
		public EInputKey vKey;

		static AT_InputKeyToSelfTeam()
		{
			AT_InputKeyToSelfTeam.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2279_default;
			__obf_state_2279_0:
				if (!MemoryPackFormatterProvider.IsRegistered<EInputKey>())
				{
					goto __obf_state_2279_5;
				}
				return;
			__obf_state_2279_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_InputKeyToSelfTeam>)(new AT_InputKeyToSelfTeamFormatter()));
				goto IL_006d;
			__obf_state_2279_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<EInputKey>)(new UnmanagedFormatter<EInputKey>()));
				return;
			__obf_state_2279_default:
				if (!MemoryPackFormatterProvider.IsRegistered<AT_InputKeyToSelfTeam>())
				{
					goto __obf_state_2279_4;
				}
				goto IL_006d;
			__obf_state_2279_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_InputKeyToSelfTeam[]>)(new ArrayFormatter<AT_InputKeyToSelfTeam>()));
				goto IL_002e;
			__obf_state_2279_2:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<AT_InputKeyToSelfTeam[]>())
					{
						goto __obf_state_2279_1;
					}
					goto IL_002e;
				}
			IL_006d:
				goto __obf_state_2279_2;
			IL_002e:
				goto __obf_state_2279_0;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_InputKeyToSelfTeam? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref AT_InputKeyToSelfTeam? value)
		{
			int num = 10;
			AT_InputKeyToSelfTeam aT_InputKeyToSelfTeam = default;
			byte b = default;
			bool isUserDisabled = default;
			EInputKey eInputKey = default;
			byte b2 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
				{
					AT_InputKeyToSelfTeam? obj = value;
					if (obj == null)
					{
						aT_InputKeyToSelfTeam = obj;
						num = 24;
					}
					else
					{
						aT_InputKeyToSelfTeam = obj;
						num = 23;
					}
					break;
				}
				case 22:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 14;
						break;
					}
					goto IL_0232;
				case 18:
					isUserDisabled = (byte)(0) != 0;
					eInputKey = (EInputKey)(0);
					goto IL_037b;
				case 0:
					if (value != null)
					{
						goto IL_010f;
					}
					goto IL_0226;
				case 6:
					value = new AT_InputKeyToSelfTeam();
					num = (MemoryPackSerializer.release ? 19 : 22);
					break;
				case 20:
					value._isUserDisabled = isUserDisabled;
					value.vKey = eInputKey;
					goto IL_03a5;
				case 11:
					if (2 <= b)
					{
						num = 9;
						break;
					}
					goto IL_03a5;
				case 15:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, EInputKey>(out isUserDisabled, out eInputKey);
					goto IL_0226;
				case 17:
					isUserDisabled = value._isUserDisabled;
					eInputKey = value.vKey;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<EInputKey>(out eInputKey);
					goto IL_010f;
				case 27:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(AT_InputKeyToSelfTeam)), ((b2)), ((b)));
					goto IL_03a5;
				case 24:
					return;
				case 28:
					value.vKey = eInputKey;
					goto IL_03a5;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num2 = (MemoryPackSerializer.release ? 2 : 2);
						num = 13;
					}
					else
					{
						num = 25;
					}
					break;
				case 12:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != (1))
					{
						num = 21;
						break;
					}
					goto IL_00c7;
				case 1:
					value._isUserDisabled = isUserDisabled;
					goto IL_0383;
				case 14:
					value._isUserDisabled = isUserDisabled;
					goto IL_0232;
				case 8:
					num = ((b > b2) ? 27 : 7);
					break;
				case 7:
					num = ((value != null) ? 16 : 18);
					break;
				case 19:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 1;
						break;
					}
					goto IL_0383;
				case 4:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<EInputKey>(out eInputKey);
					_ = 2;
					goto IL_00c7;
				case 5:
					if (2 <= b)
					{
						num = 28;
						break;
					}
					goto IL_03a5;
				case 3:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != (1))
					{
						num = 4;
						break;
					}
					goto IL_00c7;
				case 9:
					value.vKey = eInputKey;
					goto IL_03a5;
				case 25:
					value = null;
					goto IL_03a5;
				case 13:
					b2 = (byte)num2;
					num = ((b == b2) ? 26 : 8);
					break;
				case 16:
					isUserDisabled = value._isUserDisabled;
					eInputKey = value.vKey;
					goto IL_037b;
				case 26:
					num = ((value == null) ? 15 : 17);
					break;
				case 21:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<EInputKey>(out eInputKey);
					if (b != 2)
					{
					}
					goto IL_00c7;
				case 23:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(aT_InputKeyToSelfTeam)).OnAfterDeserialize();
						return;
					}
					IL_03a5:
					num = 2;
					break;
					IL_0232:
					num = 11;
					break;
					IL_00c7:
					num = 0;
					break;
					IL_0383:
					num = 5;
					break;
					IL_010f:
					num = 20;
					break;
					IL_0226:
					num = 6;
					break;
					IL_037b:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 3 : 12);
						break;
					}
					goto IL_00c7;
				}
			}
		}
	}
}
