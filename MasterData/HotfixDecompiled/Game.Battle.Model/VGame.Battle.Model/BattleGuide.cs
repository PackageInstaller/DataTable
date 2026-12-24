namespace VGame.Battle.Model
{
	[Serializable]
	[MemoryPackable(GenerateType.Object)]
	public class BattleGuide : IMemoryPackable<BattleGuide>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class BattleGuideFormatter : MemoryPackFormatter<BattleGuide>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref BattleGuide value)
			{
				BattleGuide.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref BattleGuide value)
			{
				BattleGuide.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("type")]
		[MemoryPackOrder(0)]
		public EBattleGuideType Type;

		[fsSerializeAs("timing")]
		[MemoryPackOrder(1)]
		public EBattleGuideTiming Timing;

		[fsSerializeAs("id")]
		[MemoryPackOrder(2)]
		public int ID;

		static BattleGuide()
		{
			BattleGuide.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2510_default;
			__obf_state_2510_6:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<EBattleGuideType>)(new UnmanagedFormatter<EBattleGuideType>()));
				goto IL_004a;
			__obf_state_2510_2:
				if (!MemoryPackFormatterProvider.IsRegistered<EBattleGuideType>())
				{
					goto __obf_state_2510_6;
				}
				goto IL_004a;
			__obf_state_2510_5:
				if (!MemoryPackFormatterProvider.IsRegistered<BattleGuide[]>())
				{
					goto __obf_state_2510_7;
				}
				goto IL_0063;
			__obf_state_2510_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<BattleGuide>)(new BattleGuideFormatter()));
				goto IL_008c;
			__obf_state_2510_1:
				if (!MemoryPackFormatterProvider.IsRegistered<EBattleGuideTiming>())
				{
					goto __obf_state_2510_3;
				}
				return;
			__obf_state_2510_default:
				if (!MemoryPackFormatterProvider.IsRegistered<BattleGuide>())
				{
					goto __obf_state_2510_4;
				}
				goto IL_008c;
			__obf_state_2510_7:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<BattleGuide[]>)(new ArrayFormatter<BattleGuide>()));
				goto IL_0063;
			__obf_state_2510_3:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<EBattleGuideTiming>)(new UnmanagedFormatter<EBattleGuideTiming>()));
					return;
				}
			IL_004a:
				goto __obf_state_2510_1;
			IL_008c:
				goto __obf_state_2510_5;
			IL_0063:
				goto __obf_state_2510_2;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref BattleGuide? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 3 : 3);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value.Type, in value.Timing, in value.ID);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref BattleGuide? value)
		{
			int num = 20;
			EBattleGuideType eBattleGuideType = default;
			EBattleGuideTiming timing = default;
			int iD = default;
			byte b2 = default;
			int num2 = default;
			byte b = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					value = null;
					return;
				case 12:
					if (value == null)
					{
						goto IL_0192;
					}
					goto IL_032b;
				case 7:
					value.Type = eBattleGuideType;
					value.Timing = timing;
					value.ID = iD;
					return;
				case 10:
					value = new BattleGuide();
					num = (MemoryPackSerializer.release ? 9 : 18);
					break;
				case 17:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					_ = 3;
					goto IL_014b;
				case 4:
					b2 = (byte)num2;
					num = ((b == b2) ? 15 : 11);
					break;
				case 3:
					if (2 <= b)
					{
						num = 16;
						break;
					}
					goto IL_0114;
				case 22:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<EBattleGuideTiming>(out timing);
					if (b != 2)
					{
						num = 26;
						break;
					}
					goto IL_014b;
				case 25:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(BattleGuide)), ((b2)), ((b)));
					return;
				case 15:
					num = ((value != null) ? 27 : 13);
					break;
				case 23:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<EBattleGuideType>(out eBattleGuideType);
					if (b != (1))
					{
						num = 22;
						break;
					}
					goto IL_014b;
				case 5:
					num = ((value == null) ? 2 : 29);
					break;
				case 9:
					if ((1) <= b)
					{
						num = 31;
						break;
					}
					goto IL_0279;
				case 31:
					value.Type = eBattleGuideType;
					goto IL_0279;
				case 29:
					eBattleGuideType = value.Type;
					timing = value.Timing;
					iD = value.ID;
					goto IL_0488;
				case 14:
					value.Type = eBattleGuideType;
					goto IL_0425;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 0;
						break;
					}
					num2 = (MemoryPackSerializer.release ? 3 : 3);
					num = 4;
					break;
				case 28:
					if (3 <= b)
					{
						num = 6;
						break;
					}
					return;
				case 16:
					value.Timing = timing;
					goto IL_0114;
				case 11:
					num = ((b > b2) ? 25 : 5);
					break;
				case 6:
					value.ID = iD;
					return;
				case 26:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 3)
					{
					}
					goto IL_014b;
				case 19:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<EBattleGuideTiming>(out timing);
					if (b != 2)
					{
						num = 17;
						break;
					}
					goto IL_014b;
				case 24:
					if (2 <= b)
					{
						num = 8;
						break;
					}
					goto IL_03b2;
				case 30:
					value.ID = iD;
					return;
				case 2:
					eBattleGuideType = (EBattleGuideType)(0);
					timing = (EBattleGuideTiming)(0);
					iD = 0;
					goto IL_0488;
				case 8:
					value.Timing = timing;
					goto IL_03b2;
				case 18:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 14;
						break;
					}
					goto IL_0425;
				case 13:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<EBattleGuideType, EBattleGuideTiming, int>(out eBattleGuideType, out timing, out iD);
					goto IL_0192;
				case 1:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<EBattleGuideType>(out eBattleGuideType);
					if (b != (1))
					{
						num = 19;
						break;
					}
					goto IL_014b;
				case 21:
					if (3 <= b)
					{
						num = 30;
						break;
					}
					return;
				case 27:
					{
						eBattleGuideType = value.Type;
						timing = value.Timing;
						iD = value.ID;
						((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<EBattleGuideType>(out eBattleGuideType);
						((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<EBattleGuideTiming>(out timing);
						((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
						goto IL_032b;
					}
					IL_0279:
					num = 3;
					break;
					IL_032b:
					num = 7;
					break;
					IL_03b2:
					num = 28;
					break;
					IL_014b:
					num = 12;
					break;
					IL_0192:
					num = 10;
					break;
					IL_0425:
					num = 24;
					break;
					IL_0488:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 1 : 23);
						break;
					}
					goto IL_014b;
					IL_0114:
					num = 21;
					break;
				}
			}
		}
	}
}
