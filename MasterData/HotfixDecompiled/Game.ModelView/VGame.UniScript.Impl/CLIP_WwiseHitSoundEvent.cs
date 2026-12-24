namespace VGame.UniScript.Impl
{
	[Game.Base.UniScript.CanvasCore.Design.Name("受击音效", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Description("配在受击、格挡等受击时间轴的音频Track上，只需配soundId。受击者皮肤由运行时的Unit.ConfigId决定，武器类型取攻击者那段攻击上配的武器类型标记", "")]
	[Game.Base.UniScript.TL.Attachable(new System.Type[] { typeof(WwiseSoundTrack) })]
	[ViewScript]
	[ExecuteInEdit]
	[MemoryPackable(GenerateType.Object)]
	public class CLIP_WwiseHitSoundEvent : Game.Base.UniScript.TL.ActionClip, IMemoryPackable<CLIP_WwiseHitSoundEvent>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class CLIP_WwiseHitSoundEventFormatter : MemoryPackFormatter<CLIP_WwiseHitSoundEvent>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CLIP_WwiseHitSoundEvent value)
			{
				CLIP_WwiseHitSoundEvent.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref CLIP_WwiseHitSoundEvent value)
			{
				CLIP_WwiseHitSoundEvent.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("soundId")]
		[MemoryPackOrder(0)]
		public int soundId;

		[fsSerializeAs("needStopWhenClipEnd")]
		[MemoryPackOrder(1)]
		public bool needStopWhenClipEnd;

		[fsSerializeAs("needStopWhenTimelineEnd")]
		[MemoryPackOrder(2)]
		public bool needStopWhenTimelineEnd;

		[fsSerializeAs("_length")]
		[MemoryPackOrder(3)]
		[MemoryPackInclude]
		private FP _length = (FP)(1908845755);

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

		private IEnumerable SoundIdConfig()
		{
			return new List<ValueDropdownItem<int>>();
		}

		public void OnSoundIdChange()
		{
			((CLIP_WwiseHitSoundEvent)(this)).refreshShowName();
		}

		private void refreshShowName()
		{
		}

		static CLIP_WwiseHitSoundEvent()
		{
			CLIP_WwiseHitSoundEvent.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_812_default;
			__obf_state_812_0:
				if (!MemoryPackFormatterProvider.IsRegistered<CLIP_WwiseHitSoundEvent[]>())
				{
					goto __obf_state_812_3;
				}
				return;
			__obf_state_812_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CLIP_WwiseHitSoundEvent[]>)(new ArrayFormatter<CLIP_WwiseHitSoundEvent>()));
				return;
			__obf_state_812_default:
				if (!MemoryPackFormatterProvider.IsRegistered<CLIP_WwiseHitSoundEvent>())
				{
					goto __obf_state_812_1;
				}
				goto IL_004b;
			__obf_state_812_1:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<CLIP_WwiseHitSoundEvent>)(new CLIP_WwiseHitSoundEventFormatter()));
					goto IL_004b;
				}
			IL_004b:
				goto __obf_state_812_0;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CLIP_WwiseHitSoundEvent? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 8 : 8);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._id, in value._startTime, in value._enable, in value._uid, in value.soundId, in value.needStopWhenClipEnd, in value.needStopWhenTimelineEnd, in value._length);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CLIP_WwiseHitSoundEvent? value)
		{
			int num = 38;
			byte b = default;
			bool flag = default;
			FP fP = default;
			bool enable = default;
			FP fP2 = default;
			bool flag2 = default;
			int id = default;
			int uid = default;
			int num2 = default;
			byte b2 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 29:
					if (6 <= b)
					{
						num = 7;
						break;
					}
					goto IL_06f9;
				case 13:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					if (b != 6)
					{
						num = 4;
						break;
					}
					goto IL_08b4;
				case 41:
					value._startTime = fP;
					goto IL_0937;
				case 45:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&enable)));
					if (b != 3)
					{
						num = 50;
						break;
					}
					goto IL_08b4;
				case 39:
					value._enable = enable;
					goto IL_0749;
				case 57:
					value._length = fP2;
					return;
				case 21:
					if (2 <= b)
					{
						num = 44;
						break;
					}
					goto IL_01a9;
				case 1:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag2)));
					if (b != 7)
					{
						num = 14;
						break;
					}
					goto IL_08b4;
				case 26:
					id = value._id;
					fP = value._startTime;
					enable = value._enable;
					uid = value._uid;
					num2 = value.soundId;
					flag = value.needStopWhenClipEnd;
					flag2 = value.needStopWhenTimelineEnd;
					fP2 = value._length;
					goto IL_01d0;
				case 31:
					if (7 <= b)
					{
						num = 20;
						break;
					}
					goto IL_0521;
				case 25:
					if (4 <= b)
					{
						num = 12;
						break;
					}
					goto IL_0a1e;
				case 50:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&uid)));
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 30;
						break;
					}
					goto IL_08b4;
				case 8:
					if (3 <= b)
					{
						num = 39;
						break;
					}
					goto IL_0749;
				case 19:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&enable)));
					if (b != 3)
					{
						num = 56;
						break;
					}
					goto IL_08b4;
				case 0:
					value._id = id;
					goto IL_010b;
				case 42:
					num = ((value == null) ? 34 : 15);
					break;
				case 44:
					value._startTime = fP;
					goto IL_01a9;
				case 15:
					id = value._id;
					fP = value._startTime;
					enable = value._enable;
					uid = value._uid;
					num2 = value.soundId;
					flag = value.needStopWhenClipEnd;
					flag2 = value.needStopWhenTimelineEnd;
					fP2 = value._length;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&id)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&enable)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&uid)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag2)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP2)));
					goto IL_01c4;
				case 46:
					value._id = id;
					value._startTime = fP;
					value._enable = enable;
					value._uid = uid;
					value.soundId = num2;
					value.needStopWhenClipEnd = flag;
					value.needStopWhenTimelineEnd = flag2;
					value._length = fP2;
					return;
				case 6:
					b2 = (byte)num3;
					num = ((b != b2) ? 33 : 42);
					break;
				case 27:
					value._enable = enable;
					goto IL_0371;
				case 23:
					if (2 <= b)
					{
						num = 41;
						break;
					}
					goto IL_0937;
				case 11:
					if (4 <= b)
					{
						num = 5;
						break;
					}
					goto IL_0a12;
				case 7:
					value.needStopWhenClipEnd = flag;
					goto IL_06f9;
				case 48:
					if (8 <= b)
					{
						num = 57;
						break;
					}
					return;
				case 16:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP)));
					if (b != 2)
					{
						num = 19;
						break;
					}
					goto IL_08b4;
				case 37:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					if (b != 6)
					{
						num = 1;
						break;
					}
					goto IL_08b4;
				case 10:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP2)));
					if (b != 8)
					{
					}
					goto IL_08b4;
				case 9:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&id)));
					if (b != (1))
					{
						num = 16;
						break;
					}
					goto IL_08b4;
				case 28:
					value = null;
					return;
				case 36:
					num = ((value == null) ? 55 : 26);
					break;
				case 56:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&uid)));
					if (b != 4)
					{
						num = 47;
						break;
					}
					goto IL_08b4;
				case 14:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP2)));
					_ = 8;
					goto IL_08b4;
				case 20:
					value.needStopWhenTimelineEnd = flag2;
					goto IL_0521;
				case 35:
					value._id = id;
					goto IL_0310;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = 28;
						break;
					}
					num3 = (MemoryPackSerializer.release ? 8 : 8);
					num = 6;
					break;
				case 53:
					value.soundId = num2;
					goto IL_0539;
				case 49:
					if (6 <= b)
					{
						num = 18;
						break;
					}
					goto IL_025b;
				case 34:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, FP, bool, int, int, bool, bool, FP>(out *(int*)((UIntPtr)(&id)), out *(FP*)((UIntPtr)(&fP)), out *(bool*)((UIntPtr)(&enable)), out *(int*)((UIntPtr)(&uid)), out *(int*)((UIntPtr)(&num2)), out *(bool*)((UIntPtr)(&flag)), out *(bool*)((UIntPtr)(&flag2)), out *(FP*)((UIntPtr)(&fP2)));
					goto IL_0365;
				case 61:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(CLIP_WwiseHitSoundEvent)), ((b2)), ((b)));
					return;
				case 24:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP)));
					if (b != 2)
					{
						num = 45;
						break;
					}
					goto IL_08b4;
				case 5:
					value._uid = uid;
					goto IL_0a12;
				case 12:
					value._uid = uid;
					goto IL_0a1e;
				case 55:
					id = 0;
					fP = default;
					enable = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					uid = ExprUtility.Multiply((-1691519837), (0));
					num2 = ExprUtility.Multiply((-1691519837), (0));
					flag = (byte)(0) != 0;
					flag2 = (byte)(0) != 0;
					fP2 = default;
					goto IL_01d0;
				case 51:
					value = new CLIP_WwiseHitSoundEvent();
					num = ((!MemoryPackSerializer.release) ? 58 : 59);
					break;
				case 43:
					if (5 <= b)
					{
						num = 54;
						break;
					}
					goto IL_0127;
				case 4:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag2)));
					if (b != 7)
					{
						num = 10;
						break;
					}
					goto IL_08b4;
				case 2:
					if (7 <= b)
					{
						num = 60;
						break;
					}
					goto IL_031c;
				case 60:
					value.needStopWhenTimelineEnd = flag2;
					goto IL_031c;
				case 52:
					if (5 <= b)
					{
						num = 53;
						break;
					}
					goto IL_0539;
				case 33:
					num = ((b > b2) ? 61 : 36);
					break;
				case 32:
					value._length = fP2;
					return;
				case 58:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 0;
						break;
					}
					goto IL_010b;
				case 18:
					value.needStopWhenClipEnd = flag;
					goto IL_025b;
				case 54:
					value.soundId = num2;
					goto IL_0127;
				case 40:
					if (8 <= b)
					{
						num = 32;
						break;
					}
					return;
				case 17:
					if (value != null)
					{
						goto IL_01c4;
					}
					goto IL_0365;
				case 3:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&id)));
					if (b != (1))
					{
						num = 24;
						break;
					}
					goto IL_08b4;
				case 30:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != 5)
					{
						num = 37;
						break;
					}
					goto IL_08b4;
				case 22:
					if (3 <= b)
					{
						num = 27;
						break;
					}
					goto IL_0371;
				case 47:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != 5)
					{
						num = 13;
						break;
					}
					goto IL_08b4;
				case 59:
					{
						if ((1) <= b)
						{
							num = 35;
							break;
						}
						goto IL_0310;
					}
					IL_0371:
					num = 11;
					break;
					IL_06f9:
					num = 2;
					break;
					IL_01c4:
					num = 46;
					break;
					IL_08b4:
					num = 17;
					break;
					IL_01a9:
					num = 22;
					break;
					IL_031c:
					num = 40;
					break;
					IL_010b:
					num = 23;
					break;
					IL_0127:
					num = 49;
					break;
					IL_0365:
					num = 51;
					break;
					IL_025b:
					num = 31;
					break;
					IL_0539:
					num = 29;
					break;
					IL_0749:
					num = 25;
					break;
					IL_0a1e:
					num = 43;
					break;
					IL_0310:
					num = 21;
					break;
					IL_0521:
					num = 48;
					break;
					IL_01d0:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 3 : 9);
						break;
					}
					goto IL_08b4;
					IL_0937:
					num = 8;
					break;
					IL_0a12:
					num = 52;
					break;
				}
			}
		}
	}
}
