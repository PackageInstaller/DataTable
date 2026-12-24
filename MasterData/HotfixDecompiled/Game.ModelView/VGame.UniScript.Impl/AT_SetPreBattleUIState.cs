namespace VGame.UniScript.Impl
{
	[Game.Base.UniScript.CanvasCore.Design.Name("设置战前UI状态", 0)]
	[ViewScript]
	[MemoryPackable(GenerateType.Object)]
	public class AT_SetPreBattleUIState : SimpleTask, IMemoryPackable<AT_SetPreBattleUIState>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class AT_SetPreBattleUIStateFormatter : MemoryPackFormatter<AT_SetPreBattleUIState>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_SetPreBattleUIState value)
			{
				AT_SetPreBattleUIState.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref AT_SetPreBattleUIState value)
			{
				AT_SetPreBattleUIState.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("st")]
		[MemoryPackOrder(0)]
		public EPreBattleState state = (EPreBattleState)2;

		static AT_SetPreBattleUIState()
		{
			AT_SetPreBattleUIState.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_750_default;
			__obf_state_750_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_SetPreBattleUIState[]>)(new ArrayFormatter<AT_SetPreBattleUIState>()));
				goto IL_0053;
			__obf_state_750_1:
				if (!MemoryPackFormatterProvider.IsRegistered<EPreBattleState>())
				{
					goto __obf_state_750_0;
				}
				return;
			__obf_state_750_default:
				if (!MemoryPackFormatterProvider.IsRegistered<AT_SetPreBattleUIState>())
				{
					goto __obf_state_750_3;
				}
				goto IL_008d;
			__obf_state_750_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<EPreBattleState>)(new UnmanagedFormatter<EPreBattleState>()));
				return;
			__obf_state_750_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_SetPreBattleUIState>)(new AT_SetPreBattleUIStateFormatter()));
				goto IL_008d;
			__obf_state_750_4:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<AT_SetPreBattleUIState[]>())
					{
						goto __obf_state_750_2;
					}
					goto IL_0053;
				}
			IL_0053:
				goto __obf_state_750_1;
			IL_008d:
				goto __obf_state_750_4;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_SetPreBattleUIState? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 2 : 2);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled, in value.state);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref AT_SetPreBattleUIState? value)
		{
			int num = 21;
			bool isUserDisabled = default;
			byte b = default;
			EPreBattleState ePreBattleState = default;
			int num2 = default;
			byte b2 = default;
			AT_SetPreBattleUIState aT_SetPreBattleUIState = default;
			while (true)
			{
				switch (num)
				{
				case 23:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 3;
						break;
					}
					goto IL_01f8;
				case 22:
					value.state = ePreBattleState;
					goto IL_0293;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = 28;
						break;
					}
					num2 = ((!MemoryPackSerializer.release) ? 2 : 2);
					num = 7;
					break;
				case 25:
					value = new AT_SetPreBattleUIState();
					num = ((!MemoryPackSerializer.release) ? 19 : 18);
					break;
				case 19:
					if ((1) <= b)
					{
						num = 27;
						break;
					}
					goto IL_03f0;
				case 14:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(AT_SetPreBattleUIState)), ((b2)), ((b)));
					goto IL_0293;
				case 18:
					if ((1) <= b)
					{
						num = 6;
						break;
					}
					goto IL_0220;
				case 9:
					return;
				case 11:
					value._isUserDisabled = isUserDisabled;
					value.state = ePreBattleState;
					goto IL_0293;
				case 16:
					num = ((b <= b2) ? 15 : 14);
					break;
				case 4:
					isUserDisabled = (byte)(0) != 0;
					ePreBattleState = (EPreBattleState)(0);
					goto IL_00c9;
				case 8:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<EPreBattleState>(out *(EPreBattleState*)((UIntPtr)(&ePreBattleState)));
					if (b != 2)
					{
					}
					goto IL_01f8;
				case 17:
					if (2 <= b)
					{
						num = 22;
						break;
					}
					goto IL_0293;
				case 7:
					b2 = (byte)num2;
					num = ((b != b2) ? 16 : 10);
					break;
				case 0:
					isUserDisabled = value._isUserDisabled;
					ePreBattleState = value.state;
					goto IL_00c9;
				case 15:
					num = ((value == null) ? 4 : 0);
					break;
				case 13:
					value.state = ePreBattleState;
					goto IL_0293;
				case 28:
					value = null;
					goto IL_0293;
				case 2:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, EPreBattleState>(out *(bool*)((UIntPtr)(&isUserDisabled)), out *(EPreBattleState*)((UIntPtr)(&ePreBattleState)));
					goto IL_0191;
				case 5:
				{
					AT_SetPreBattleUIState? obj = value;
					if (obj == null)
					{
						aT_SetPreBattleUIState = obj;
						num = 9;
					}
					else
					{
						aT_SetPreBattleUIState = obj;
						num = 20;
					}
					break;
				}
				case 1:
					if (value == null)
					{
						goto IL_0191;
					}
					goto IL_0396;
				case 6:
					value._isUserDisabled = isUserDisabled;
					goto IL_0220;
				case 10:
					num = ((value != null) ? 12 : 2);
					break;
				case 3:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<EPreBattleState>(out *(EPreBattleState*)((UIntPtr)(&ePreBattleState)));
					_ = 2;
					goto IL_01f8;
				case 24:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b != (1))
					{
						num = 8;
						break;
					}
					goto IL_01f8;
				case 26:
					if (2 <= b)
					{
						num = 13;
						break;
					}
					goto IL_0293;
				case 27:
					value._isUserDisabled = isUserDisabled;
					goto IL_03f0;
				case 12:
					isUserDisabled = value._isUserDisabled;
					ePreBattleState = value.state;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<EPreBattleState>(out *(EPreBattleState*)((UIntPtr)(&ePreBattleState)));
					goto IL_0396;
				case 20:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(aT_SetPreBattleUIState)).OnAfterDeserialize();
						return;
					}
					IL_01f8:
					num = 1;
					break;
					IL_0396:
					num = 11;
					break;
					IL_0191:
					num = 25;
					break;
					IL_0293:
					num = 5;
					break;
					IL_0220:
					num = 17;
					break;
					IL_00c9:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 24 : 23);
						break;
					}
					goto IL_01f8;
					IL_03f0:
					num = 26;
					break;
				}
			}
		}
	}
}
