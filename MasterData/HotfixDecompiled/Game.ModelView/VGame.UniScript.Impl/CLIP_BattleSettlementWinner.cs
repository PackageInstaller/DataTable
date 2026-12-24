namespace VGame.UniScript.Impl
{
	[Game.Base.UniScript.TL.Attachable(new System.Type[] { typeof(Game.Base.UniScript.TL.ActorActionTrack) })]
	[Game.Base.UniScript.CanvasCore.Design.Name("战斗胜利结算UI", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("UI")]
	[ViewScript]
	[MemoryPackable(GenerateType.Object)]
	public class CLIP_BattleSettlementWinner : Game.Base.UniScript.TL.ActionClip, IMemoryPackable<CLIP_BattleSettlementWinner>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class CLIP_BattleSettlementWinnerFormatter : MemoryPackFormatter<CLIP_BattleSettlementWinner>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CLIP_BattleSettlementWinner value)
			{
				CLIP_BattleSettlementWinner.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref CLIP_BattleSettlementWinner value)
			{
				CLIP_BattleSettlementWinner.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("_length")]
		[MemoryPackOrder(0)]
		[MemoryPackInclude]
		internal FP _length = (FP)(1908845755);

		public override FP length
		{
			get
			{
				return _length;
			}
			set
			{
				_length = value;
			}
		}

		static CLIP_BattleSettlementWinner()
		{
			CLIP_BattleSettlementWinner.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_766_default;
			__obf_state_766_default:
				if (!MemoryPackFormatterProvider.IsRegistered<CLIP_BattleSettlementWinner>())
				{
					goto __obf_state_766_2;
				}
				goto IL_003c;
			__obf_state_766_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CLIP_BattleSettlementWinner>)(new CLIP_BattleSettlementWinnerFormatter()));
				goto IL_003c;
			__obf_state_766_0:
				if (!MemoryPackFormatterProvider.IsRegistered<CLIP_BattleSettlementWinner[]>())
				{
					goto __obf_state_766_1;
				}
				return;
			__obf_state_766_1:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<CLIP_BattleSettlementWinner[]>)(new ArrayFormatter<CLIP_BattleSettlementWinner>()));
					return;
				}
			IL_003c:
				goto __obf_state_766_0;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CLIP_BattleSettlementWinner? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 5 : 5);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._id, in value._startTime, in value._enable, in value._uid, in value._length);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CLIP_BattleSettlementWinner? value)
		{
			int num = 30;
			byte b = default;
			byte b2 = default;
			int id = default;
			FP fP = default;
			bool enable = default;
			int uid = default;
			FP fP2 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 7:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(CLIP_BattleSettlementWinner)), ((b)), ((b2)));
					return;
				case 19:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, FP, bool, int, FP>(out *(int*)((UIntPtr)(&id)), out *(FP*)((UIntPtr)(&fP)), out *(bool*)((UIntPtr)(&enable)), out *(int*)((UIntPtr)(&uid)), out *(FP*)((UIntPtr)(&fP2)));
					goto IL_0543;
				case 16:
					value = new CLIP_BattleSettlementWinner();
					num = (MemoryPackSerializer.release ? 22 : 11);
					break;
				case 3:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&uid)));
					if (b2 != 4)
					{
						num = 20;
						break;
					}
					goto IL_045d;
				case 37:
					id = 0;
					fP = default;
					enable = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					uid = 0;
					fP2 = default;
					goto IL_0363;
				case 26:
					b = (byte)num2;
					num = ((b2 == b) ? 36 : 12);
					break;
				case 9:
					if (2 <= b2)
					{
						num = 43;
						break;
					}
					goto IL_06f1;
				case 35:
					if (4 <= b2)
					{
						num = 29;
						break;
					}
					goto IL_057a;
				case 15:
					value._startTime = fP;
					goto IL_068c;
				case 43:
					value._startTime = fP;
					goto IL_06f1;
				case 31:
					value._length = fP2;
					return;
				case 18:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&enable)));
					if (b2 != 3)
					{
						num = 21;
						break;
					}
					goto IL_045d;
				case 10:
					if (5 <= b2)
					{
						num = 31;
						break;
					}
					return;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b2))))
					{
						num2 = (MemoryPackSerializer.release ? 5 : 5);
						num = 26;
					}
					else
					{
						num = 14;
					}
					break;
				case 20:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP2)));
					_ = 5;
					goto IL_045d;
				case 21:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&uid)));
					if (b2 != 4)
					{
						num = 24;
						break;
					}
					goto IL_045d;
				case 24:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP2)));
					if (b2 != 5)
					{
					}
					goto IL_045d;
				case 33:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP)));
					if (b2 != 2)
					{
						num = 0;
						break;
					}
					goto IL_045d;
				case 1:
					if (2 <= b2)
					{
						num = 15;
						break;
					}
					goto IL_068c;
				case 42:
					value._enable = enable;
					goto IL_0126;
				case 38:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP)));
					if (b2 != 2)
					{
						num = 18;
						break;
					}
					goto IL_045d;
				case 32:
					value._id = id;
					goto IL_036e;
				case 8:
					value._enable = enable;
					goto IL_013e;
				case 6:
					if (value == null)
					{
						goto IL_0543;
					}
					goto IL_0712;
				case 13:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&id)));
					if (b2 != (1))
					{
						num = 38;
						break;
					}
					goto IL_045d;
				case 27:
					if (3 <= b2)
					{
						num = 8;
						break;
					}
					goto IL_013e;
				case 25:
					value._length = fP2;
					return;
				case 14:
					value = null;
					return;
				case 11:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b2)
					{
						num = 41;
						break;
					}
					goto IL_06a9;
				case 5:
					if (5 <= b2)
					{
						num = 25;
						break;
					}
					return;
				case 40:
					value._id = id;
					value._startTime = fP;
					value._enable = enable;
					value._uid = uid;
					value._length = fP2;
					return;
				case 36:
					num = ((value == null) ? 19 : 28);
					break;
				case 39:
					if (4 <= b2)
					{
						num = 23;
						break;
					}
					goto IL_0230;
				case 12:
					num = ((b2 <= b) ? 34 : 7);
					break;
				case 23:
					value._uid = uid;
					goto IL_0230;
				case 0:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&enable)));
					if (b2 != 3)
					{
						num = 3;
						break;
					}
					goto IL_045d;
				case 17:
					if (3 <= b2)
					{
						num = 42;
						break;
					}
					goto IL_0126;
				case 2:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&id)));
					if (b2 != (1))
					{
						num = 33;
						break;
					}
					goto IL_045d;
				case 4:
					id = value._id;
					fP = value._startTime;
					enable = value._enable;
					uid = value._uid;
					fP2 = value._length;
					goto IL_0363;
				case 41:
					value._id = id;
					goto IL_06a9;
				case 28:
					id = value._id;
					fP = value._startTime;
					enable = value._enable;
					uid = value._uid;
					fP2 = value._length;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&id)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&enable)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&uid)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP2)));
					goto IL_0712;
				case 22:
					if ((1) <= b2)
					{
						num = 32;
						break;
					}
					goto IL_036e;
				case 29:
					value._uid = uid;
					goto IL_057a;
				case 34:
					{
						num = ((value == null) ? 37 : 4);
						break;
					}
					IL_0363:
					if (b2 != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 13 : 2);
						break;
					}
					goto IL_045d;
					IL_045d:
					num = 6;
					break;
					IL_0543:
					num = 16;
					break;
					IL_0230:
					num = 10;
					break;
					IL_068c:
					num = 27;
					break;
					IL_06a9:
					num = 1;
					break;
					IL_0712:
					num = 40;
					break;
					IL_013e:
					num = 39;
					break;
					IL_036e:
					num = 9;
					break;
					IL_057a:
					num = 5;
					break;
					IL_0126:
					num = 35;
					break;
					IL_06f1:
					num = 17;
					break;
				}
			}
		}
	}
}
