namespace VGame.UniScript.Impl
{
	[Name("设置队伍状态", 0)]
	[MemoryPackable(GenerateType.Object)]
	public class AT_SetTeamState : SimpleTask, IMemoryPackable<AT_SetTeamState>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class AT_SetTeamStateFormatter : MemoryPackFormatter<AT_SetTeamState>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_SetTeamState value)
			{
				AT_SetTeamState.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref AT_SetTeamState value)
			{
				AT_SetTeamState.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("s")]
		[MemoryPackOrder(0)]
		public ETeamState state = (ETeamState)ExprUtility.Xor((-2097817526), (-2097817525));

		static AT_SetTeamState()
		{
			AT_SetTeamState.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2306_default;
			__obf_state_2306_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_SetTeamState>)(new AT_SetTeamStateFormatter()));
				goto IL_0045;
			__obf_state_2306_4:
				if (!MemoryPackFormatterProvider.IsRegistered<AT_SetTeamState[]>())
				{
					goto __obf_state_2306_2;
				}
				goto IL_005d;
			__obf_state_2306_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<ETeamState>)(new UnmanagedFormatter<ETeamState>()));
				return;
			__obf_state_2306_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_SetTeamState[]>)(new ArrayFormatter<AT_SetTeamState>()));
				goto IL_005d;
			__obf_state_2306_default:
				if (!MemoryPackFormatterProvider.IsRegistered<AT_SetTeamState>())
				{
					goto __obf_state_2306_3;
				}
				goto IL_0045;
			__obf_state_2306_1:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<ETeamState>())
					{
						goto __obf_state_2306_0;
					}
					return;
				}
			IL_005d:
				goto __obf_state_2306_1;
			IL_0045:
				goto __obf_state_2306_4;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_SetTeamState? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 2 : 2);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled, in value.state);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref AT_SetTeamState? value)
		{
			int num = 27;
			bool isUserDisabled = default;
			ETeamState eTeamState = default;
			byte b = default;
			byte b2 = default;
			int num2 = default;
			AT_SetTeamState aT_SetTeamState = default;
			while (true)
			{
				switch (num)
				{
				case 16:
					isUserDisabled = (byte)(0) != 0;
					eTeamState = (ETeamState)(0);
					goto IL_01ef;
				case 5:
					num = ((b <= b2) ? 1 : 14);
					break;
				case 24:
					b2 = (byte)num2;
					num = ((b == b2) ? 28 : 5);
					break;
				case 4:
					value = null;
					goto IL_00e1;
				case 7:
					value._isUserDisabled = isUserDisabled;
					goto IL_021b;
				case 18:
					value._isUserDisabled = isUserDisabled;
					goto IL_00bf;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 4;
						break;
					}
					num2 = (MemoryPackSerializer.release ? 2 : 2);
					num = 24;
					break;
				case 8:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<ETeamState>(out eTeamState);
					_ = 2;
					goto IL_0290;
				case 20:
					if ((1) <= b)
					{
						num = 7;
						break;
					}
					goto IL_021b;
				case 3:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, ETeamState>(out isUserDisabled, out eTeamState);
					goto IL_0096;
				case 19:
					if (2 <= b)
					{
						num = 12;
						break;
					}
					goto IL_00e1;
				case 1:
					num = ((value != null) ? 23 : 16);
					break;
				case 9:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != (1))
					{
						num = 8;
						break;
					}
					goto IL_0290;
				case 10:
					value.state = eTeamState;
					goto IL_00e1;
				case 15:
					if (value == null)
					{
						goto IL_0096;
					}
					goto IL_01af;
				case 11:
					if ((1) <= b)
					{
						num = 18;
						break;
					}
					goto IL_00bf;
				case 6:
					return;
				case 25:
					value._isUserDisabled = isUserDisabled;
					value.state = eTeamState;
					goto IL_00e1;
				case 14:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(AT_SetTeamState)), ((b2)), ((b)));
					goto IL_00e1;
				case 12:
					value.state = eTeamState;
					goto IL_00e1;
				case 28:
					num = ((value != null) ? 22 : 3);
					break;
				case 17:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<ETeamState>(out eTeamState);
					if (b != 2)
					{
					}
					goto IL_0290;
				case 22:
					isUserDisabled = value._isUserDisabled;
					eTeamState = value.state;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<ETeamState>(out eTeamState);
					goto IL_01af;
				case 21:
					value = new AT_SetTeamState();
					num = ((!MemoryPackSerializer.release) ? 11 : 20);
					break;
				case 23:
					isUserDisabled = value._isUserDisabled;
					eTeamState = value.state;
					goto IL_01ef;
				case 2:
				{
					AT_SetTeamState? obj = value;
					if (obj == null)
					{
						aT_SetTeamState = obj;
						num = 6;
					}
					else
					{
						aT_SetTeamState = obj;
						num = 26;
					}
					break;
				}
				case 13:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != (1))
					{
						num = 17;
						break;
					}
					goto IL_0290;
				case 0:
					if (2 <= b)
					{
						num = 10;
						break;
					}
					goto IL_00e1;
				case 26:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(aT_SetTeamState)).OnAfterDeserialize();
						return;
					}
					IL_00e1:
					num = 2;
					break;
					IL_0290:
					num = 15;
					break;
					IL_01ef:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 13 : 9);
						break;
					}
					goto IL_0290;
					IL_01af:
					num = 25;
					break;
					IL_00bf:
					num = 19;
					break;
					IL_021b:
					num = 0;
					break;
					IL_0096:
					num = 21;
					break;
				}
			}
		}
	}
}
