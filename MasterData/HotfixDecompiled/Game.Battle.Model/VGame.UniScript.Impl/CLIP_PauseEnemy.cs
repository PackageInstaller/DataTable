namespace VGame.UniScript.Impl
{
	[Attachable(new System.Type[] { typeof(ActorActionTrack) })]
	[Name("暂停所有敌方", 0)]
	[MemoryPackable(GenerateType.Object)]
	public class CLIP_PauseEnemy : ActionClip, IResourceMapping, IMemoryPackable<CLIP_PauseEnemy>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class CLIP_PauseEnemyFormatter : MemoryPackFormatter<CLIP_PauseEnemy>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CLIP_PauseEnemy value)
			{
				CLIP_PauseEnemy.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref CLIP_PauseEnemy value)
			{
				CLIP_PauseEnemy.Deserialize(ref reader, ref value);
			}
		}

		public List<Unit> pauseUnits = new List<Unit>();

		[fsSerializeAs("_length")]
		[MemoryPackOrder(0)]
		[MemoryPackInclude]
		private FP _length = (FP)(1908845755);

		[NonSerialized]
		[fsHideInInspector]
		public bool bEnter;

		public override FP length
		{
			get
			{
				return _length;
			}
			set
			{
				int num;
				if (TraceRt.On)
				{
					num = 2;
					goto IL_0008;
				}
				goto IL_0020;
				IL_0020:
				num = 3;
				goto IL_0008;
				IL_0008:
				FP fP = default;
				CLIP_PauseEnemy cLIP_PauseEnemy = default;
				while (true)
				{
					CLIP_PauseEnemy cLIP_PauseEnemy2;
					FP fP2;
					switch (num)
					{
					case 3:
						cLIP_PauseEnemy2 = this;
						fP2 = value;
						if (TraceRt.On)
						{
							fP = fP2;
							cLIP_PauseEnemy = cLIP_PauseEnemy2;
							num = 0;
							continue;
						}
						goto IL_0094;
					case 0:
						cLIP_PauseEnemy2 = cLIP_PauseEnemy;
						fP2 = __TraceHelpers.W_FP((fP), (129518877));
						goto IL_0094;
					case 1:
						{
							cLIP_PauseEnemy._length = fP;
							return;
						}
						IL_0094:
						fP = fP2;
						cLIP_PauseEnemy = cLIP_PauseEnemy2;
						num = 1;
						continue;
					}
					break;
				}
				int num2 = 335390141;
				long serializedValue = value._serializedValue;
				TraceRt.E1((num2), ((int)(serializedValue ^ ExprUtility.ShiftRight((serializedValue), (32)))));
				goto IL_0020;
			}
		}

		static CLIP_PauseEnemy()
		{
			CLIP_PauseEnemy.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2353_default;
			__obf_state_2353_default:
				if (!MemoryPackFormatterProvider.IsRegistered<CLIP_PauseEnemy>())
				{
					goto __obf_state_2353_0;
				}
				goto IL_0066;
			__obf_state_2353_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CLIP_PauseEnemy[]>)(new ArrayFormatter<CLIP_PauseEnemy>()));
				return;
			__obf_state_2353_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CLIP_PauseEnemy>)(new CLIP_PauseEnemyFormatter()));
				goto IL_0066;
			__obf_state_2353_3:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<CLIP_PauseEnemy[]>())
					{
						goto __obf_state_2353_2;
					}
					return;
				}
			IL_0066:
				goto __obf_state_2353_3;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CLIP_PauseEnemy? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 5 : 5);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._id, in value._startTime, in value._enable, in value._uid, in value._length);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CLIP_PauseEnemy? value)
		{
			int num = 2;
			byte b = default;
			FP fP = default;
			FP fP2 = default;
			int id = default;
			int uid = default;
			byte b2 = default;
			int num2 = default;
			bool enable = default;
			while (true)
			{
				switch (num)
				{
				case 21:
					if (5 <= b)
					{
						num = 10;
						break;
					}
					return;
				case 22:
					value._startTime = fP;
					goto IL_0525;
				case 1:
					value._length = fP2;
					return;
				case 17:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out id);
					if (b != (1))
					{
						num = 41;
						break;
					}
					goto IL_0146;
				case 24:
					value._uid = uid;
					goto IL_00eb;
				case 5:
					b2 = (byte)num2;
					num = ((b == b2) ? 40 : 26);
					break;
				case 8:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out enable);
					if (b != 3)
					{
						num = 43;
						break;
					}
					goto IL_0146;
				case 33:
					id = value._id;
					fP = value._startTime;
					enable = value._enable;
					uid = value._uid;
					fP2 = value._length;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out id);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out enable);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out uid);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP2);
					goto IL_0505;
				case 43:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out uid);
					if (b != 4)
					{
						num = 39;
						break;
					}
					goto IL_0146;
				case 30:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(CLIP_PauseEnemy)), ((b2)), ((b)));
					return;
				case 4:
					if (4 <= b)
					{
						num = 24;
						break;
					}
					goto IL_00eb;
				case 35:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, FP, bool, int, FP>(out id, out fP, out enable, out uid, out fP2);
					goto IL_04d9;
				case 25:
					value._id = id;
					goto IL_0256;
				case 6:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out uid);
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 15;
						break;
					}
					goto IL_0146;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 28;
						break;
					}
					num2 = ((!MemoryPackSerializer.release) ? 5 : 5);
					num = 5;
					break;
				case 34:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 25;
						break;
					}
					goto IL_0256;
				case 12:
					value._enable = enable;
					goto IL_0552;
				case 40:
					num = ((value == null) ? 35 : 33);
					break;
				case 11:
					value._startTime = fP;
					goto IL_05e0;
				case 42:
					if (3 <= b)
					{
						num = 20;
						break;
					}
					goto IL_0320;
				case 31:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out id);
					if (b != (1))
					{
						num = 3;
						break;
					}
					goto IL_0146;
				case 26:
					num = ((b > b2) ? 30 : 32);
					break;
				case 0:
					value._id = id;
					goto IL_0262;
				case 36:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out enable);
					if (b != 3)
					{
						num = 6;
						break;
					}
					goto IL_0146;
				case 3:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP);
					if (b != 2)
					{
						num = 36;
						break;
					}
					goto IL_0146;
				case 32:
					num = ((value == null) ? 29 : 7);
					break;
				case 37:
					value._uid = uid;
					goto IL_0394;
				case 9:
					if (2 <= b)
					{
						num = 22;
						break;
					}
					goto IL_0525;
				case 19:
					if (2 <= b)
					{
						num = 11;
						break;
					}
					goto IL_05e0;
				case 39:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP2);
					_ = 5;
					goto IL_0146;
				case 18:
					if (value == null)
					{
						goto IL_04d9;
					}
					goto IL_0505;
				case 10:
					value._length = fP2;
					return;
				case 38:
					if (3 <= b)
					{
						num = 12;
						break;
					}
					goto IL_0552;
				case 28:
					value = null;
					return;
				case 15:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP2);
					if (b != 5)
					{
					}
					goto IL_0146;
				case 27:
					value = new CLIP_PauseEnemy();
					num = ((!MemoryPackSerializer.release) ? 34 : 23);
					break;
				case 7:
					id = value._id;
					fP = value._startTime;
					enable = value._enable;
					uid = value._uid;
					fP2 = value._length;
					goto IL_03fb;
				case 20:
					value._enable = enable;
					goto IL_0320;
				case 23:
					if ((1) <= b)
					{
						num = 0;
						break;
					}
					goto IL_0262;
				case 16:
					if (5 <= b)
					{
						num = 1;
						break;
					}
					return;
				case 14:
					if (4 <= b)
					{
						num = 37;
						break;
					}
					goto IL_0394;
				case 13:
					value._id = id;
					value._startTime = fP;
					value._enable = enable;
					value._uid = uid;
					value._length = fP2;
					return;
				case 41:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP);
					if (b != 2)
					{
						num = 8;
						break;
					}
					goto IL_0146;
				case 29:
					{
						id = ExprUtility.Multiply((-1691519837), (0));
						fP = default;
						enable = (byte)(0) != 0;
						uid = ExprUtility.Multiply((-1691519837), (0));
						fP2 = default;
						goto IL_03fb;
					}
					IL_03fb:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 17 : 31);
						break;
					}
					goto IL_0146;
					IL_00eb:
					num = 21;
					break;
					IL_0525:
					num = 38;
					break;
					IL_0256:
					num = 19;
					break;
					IL_0394:
					num = 16;
					break;
					IL_04d9:
					num = 27;
					break;
					IL_0262:
					num = 9;
					break;
					IL_0146:
					num = 18;
					break;
					IL_0320:
					num = 4;
					break;
					IL_05e0:
					num = 42;
					break;
					IL_0505:
					num = 13;
					break;
					IL_0552:
					num = 14;
					break;
				}
			}
		}
	}
}
