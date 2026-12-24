namespace VGame.UniScript.Impl
{
	[Game.Base.UniScript.CanvasCore.Design.Name("开启结算僵持阶段", 0)]
	[ViewScript]
	[MemoryPackable(GenerateType.Object)]
	public class AT_OpenBattleSettlementBrutalStage : SimpleTask, IMemoryPackable<AT_OpenBattleSettlementBrutalStage>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class AT_OpenBattleSettlementBrutalStageFormatter : MemoryPackFormatter<AT_OpenBattleSettlementBrutalStage>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_OpenBattleSettlementBrutalStage value)
			{
				AT_OpenBattleSettlementBrutalStage.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref AT_OpenBattleSettlementBrutalStage value)
			{
				AT_OpenBattleSettlementBrutalStage.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("s")]
		[MemoryPackOrder(0)]
		[ArgIndex(0)]
		public int Stage;

		[fsSerializeAs("d")]
		[MemoryPackOrder(1)]
		[ArgIndex(1)]
		public float Duration;

		static AT_OpenBattleSettlementBrutalStage()
		{
			AT_OpenBattleSettlementBrutalStage.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_732_default;
			__obf_state_732_3:
				if (!MemoryPackFormatterProvider.IsRegistered<AT_OpenBattleSettlementBrutalStage[]>())
				{
					goto __obf_state_732_0;
				}
				return;
			__obf_state_732_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_OpenBattleSettlementBrutalStage>)(new AT_OpenBattleSettlementBrutalStageFormatter()));
				goto IL_004d;
			__obf_state_732_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_OpenBattleSettlementBrutalStage[]>)(new ArrayFormatter<AT_OpenBattleSettlementBrutalStage>()));
				return;
			__obf_state_732_default:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<AT_OpenBattleSettlementBrutalStage>())
					{
						goto __obf_state_732_2;
					}
					goto IL_004d;
				}
			IL_004d:
				goto __obf_state_732_3;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_OpenBattleSettlementBrutalStage? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 3 : 3);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled, in value.Stage, in value.Duration);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref AT_OpenBattleSettlementBrutalStage? value)
		{
			int num = 23;
			AT_OpenBattleSettlementBrutalStage aT_OpenBattleSettlementBrutalStage = default;
			float duration = default;
			byte b = default;
			bool isUserDisabled = default;
			int stage = default;
			int num2 = default;
			byte b2 = default;
			while (true)
			{
				switch (num)
				{
				case 22:
				{
					AT_OpenBattleSettlementBrutalStage? obj = value;
					if (obj == null)
					{
						aT_OpenBattleSettlementBrutalStage = obj;
						num = 0;
					}
					else
					{
						aT_OpenBattleSettlementBrutalStage = obj;
						num = 32;
					}
					break;
				}
				case 25:
					if (value == null)
					{
						goto IL_01b0;
					}
					goto IL_01fa;
				case 30:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&duration)));
					_ = 3;
					goto IL_02c4;
				case 10:
					if (3 <= b)
					{
						num = 16;
						break;
					}
					goto IL_01c6;
				case 20:
					value.Duration = duration;
					goto IL_01c6;
				case 0:
					return;
				case 1:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b != (1))
					{
						num = 15;
						break;
					}
					goto IL_02c4;
				case 26:
					isUserDisabled = value._isUserDisabled;
					stage = value.Stage;
					duration = value.Duration;
					goto IL_0304;
				case 12:
					if (2 <= b)
					{
						num = 27;
						break;
					}
					goto IL_02d0;
				case 16:
					value.Duration = duration;
					goto IL_01c6;
				case 34:
					if (2 <= b)
					{
						num = 29;
						break;
					}
					goto IL_048e;
				case 4:
					value._isUserDisabled = isUserDisabled;
					goto IL_04e5;
				case 33:
					isUserDisabled = (byte)(0) != 0;
					stage = ExprUtility.Multiply((-1691519837), (0));
					duration = 1913848805;
					goto IL_0304;
				case 15:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&stage)));
					if (b != 2)
					{
						num = 2;
						break;
					}
					goto IL_02c4;
				case 8:
					value._isUserDisabled = isUserDisabled;
					value.Stage = stage;
					value.Duration = duration;
					goto IL_01c6;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num2 = (MemoryPackSerializer.release ? 3 : 3);
						num = 19;
					}
					else
					{
						num = 21;
					}
					break;
				case 31:
					value._isUserDisabled = isUserDisabled;
					goto IL_01ee;
				case 18:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(AT_OpenBattleSettlementBrutalStage)), ((b2)), ((b)));
					goto IL_01c6;
				case 2:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&duration)));
					if (b != 3)
					{
					}
					goto IL_02c4;
				case 13:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, int, float>(out *(bool*)((UIntPtr)(&isUserDisabled)), out *(int*)((UIntPtr)(&stage)), out *(float*)((UIntPtr)(&duration)));
					goto IL_01b0;
				case 21:
					value = null;
					goto IL_01c6;
				case 29:
					value.Stage = stage;
					goto IL_048e;
				case 17:
					if ((1) <= b)
					{
						num = 31;
						break;
					}
					goto IL_01ee;
				case 3:
					value = new AT_OpenBattleSettlementBrutalStage();
					num = (MemoryPackSerializer.release ? 17 : 7);
					break;
				case 5:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&stage)));
					if (b != 2)
					{
						num = 30;
						break;
					}
					goto IL_02c4;
				case 28:
					num = ((b <= b2) ? 11 : 18);
					break;
				case 27:
					value.Stage = stage;
					goto IL_02d0;
				case 24:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b != (1))
					{
						num = 5;
						break;
					}
					goto IL_02c4;
				case 9:
					if (3 <= b)
					{
						num = 20;
						break;
					}
					goto IL_01c6;
				case 14:
					isUserDisabled = value._isUserDisabled;
					stage = value.Stage;
					duration = value.Duration;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&stage)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&duration)));
					goto IL_01fa;
				case 11:
					num = ((value == null) ? 33 : 26);
					break;
				case 6:
					num = ((value == null) ? 13 : 14);
					break;
				case 19:
					b2 = (byte)num2;
					num = ((b == b2) ? 6 : 28);
					break;
				case 7:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 4;
						break;
					}
					goto IL_04e5;
				case 32:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(aT_OpenBattleSettlementBrutalStage)).OnAfterDeserialize();
						return;
					}
					IL_04e5:
					num = 12;
					break;
					IL_01c6:
					num = 22;
					break;
					IL_048e:
					num = 9;
					break;
					IL_02d0:
					num = 10;
					break;
					IL_0304:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 1 : 24);
						break;
					}
					goto IL_02c4;
					IL_02c4:
					num = 25;
					break;
					IL_01ee:
					num = 34;
					break;
					IL_01fa:
					num = 8;
					break;
					IL_01b0:
					num = 3;
					break;
				}
			}
		}
	}
}
