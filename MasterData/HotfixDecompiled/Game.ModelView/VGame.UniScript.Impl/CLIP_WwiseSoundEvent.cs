namespace VGame.UniScript.Impl
{
	[Game.Base.UniScript.CanvasCore.Design.Name("WwiseSoundEvent", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Description("按角色皮肤分资产的音频clip，只需配soundId，皮肤区分由运行时的Unit.ConfigId自动决定", "")]
	[Game.Base.UniScript.TL.Attachable(new System.Type[] { typeof(WwiseSoundTrack) })]
	[ViewScript]
	[ExecuteInEdit]
	[MemoryPackable(GenerateType.Object)]
	public class CLIP_WwiseSoundEvent : Game.Base.UniScript.TL.ActionClip, IMemoryPackable<CLIP_WwiseSoundEvent>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class CLIP_WwiseSoundEventFormatter : MemoryPackFormatter<CLIP_WwiseSoundEvent>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CLIP_WwiseSoundEvent value)
			{
				CLIP_WwiseSoundEvent.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref CLIP_WwiseSoundEvent value)
			{
				CLIP_WwiseSoundEvent.Deserialize(ref reader, ref value);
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

		[Tooltip("手输数字，编辑器实时生效。")]
		[fsSerializeAs("volumeDb")]
		[MemoryPackOrder(4)]
		public float volumeDb;

		[fsSerializeAs("pan")]
		[MemoryPackOrder(5)]
		[HideInInspector]
		public float pan;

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

		[Tooltip("范围 -100 ~ +100 的整数。-100=纯左，0=居中，+100=纯右。依赖 Wwise 工程中的 Volume_Pan RTPC。")]
		private int panInt
		{
			get
			{
				return Mathf.Clamp((Mathf.RoundToInt((pan))), (-100), (100));
			}
			set
			{
				pan = Mathf.Clamp((value), (-100), (ExprUtility.Add((-2060908889), (2060908989))));
			}
		}

		private IEnumerable SoundIdConfig()
		{
			return new List<ValueDropdownItem<int>>();
		}

		public void OnSoundIdChange()
		{
			((CLIP_WwiseSoundEvent)(this)).refreshShowName();
		}

		private void refreshShowName()
		{
		}

		static CLIP_WwiseSoundEvent()
		{
			CLIP_WwiseSoundEvent.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_813_default;
			__obf_state_813_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CLIP_WwiseSoundEvent[]>)(new ArrayFormatter<CLIP_WwiseSoundEvent>()));
				return;
			__obf_state_813_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CLIP_WwiseSoundEvent>)(new CLIP_WwiseSoundEventFormatter()));
				goto IL_0040;
			__obf_state_813_3:
				if (!MemoryPackFormatterProvider.IsRegistered<CLIP_WwiseSoundEvent[]>())
				{
					goto __obf_state_813_1;
				}
				return;
			__obf_state_813_default:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<CLIP_WwiseSoundEvent>())
					{
						goto __obf_state_813_0;
					}
					goto IL_0040;
				}
			IL_0040:
				goto __obf_state_813_3;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CLIP_WwiseSoundEvent? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? ExprUtility.Add((-201418147), (201418157)) : (10));
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._id, in value._startTime, in value._enable, in value._uid, in value.soundId, in value.needStopWhenClipEnd, in value.needStopWhenTimelineEnd, in value._length, in value.volumeDb, in value.pan);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CLIP_WwiseSoundEvent? value)
		{
			int num = 0;
			float num2 = default;
			byte b = default;
			int num3 = default;
			int id = default;
			FP fP2 = default;
			bool enable = default;
			int uid = default;
			bool flag = default;
			bool flag2 = default;
			FP fP = default;
			float num4 = default;
			byte b2 = default;
			int num6 = default;
			while (true)
			{
				int num5;
				switch (num)
				{
				case 2:
					value.pan = num2;
					return;
				case 18:
					if (3 <= b)
					{
						num = 75;
						break;
					}
					goto IL_07ac;
				case 27:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					if (b != 5)
					{
						num = 28;
						break;
					}
					goto IL_09c0;
				case 39:
					if (6 <= b)
					{
						num = 33;
						break;
					}
					goto IL_0a91;
				case 25:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, FP, bool, int, int, bool, bool, FP, float, float>(out *(int*)((UIntPtr)(&id)), out *(FP*)((UIntPtr)(&fP2)), out *(bool*)((UIntPtr)(&enable)), out *(int*)((UIntPtr)(&uid)), out *(int*)((UIntPtr)(&num3)), out *(bool*)((UIntPtr)(&flag)), out *(bool*)((UIntPtr)(&flag2)), out *(FP*)((UIntPtr)(&fP)), out *(float*)((UIntPtr)(&num4)), out *(float*)((UIntPtr)(&num2)));
					goto IL_081f;
				case 3:
					num = ((value != null) ? 59 : 25);
					break;
				case 63:
					value._id = id;
					goto IL_0631;
				case 33:
					value.needStopWhenClipEnd = flag;
					goto IL_0a91;
				case 66:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 48;
						break;
					}
					goto IL_045b;
				case 24:
					value = new CLIP_WwiseSoundEvent();
					num = (MemoryPackSerializer.release ? 35 : 44);
					break;
				case 59:
					id = value._id;
					fP2 = value._startTime;
					enable = value._enable;
					uid = value._uid;
					num3 = value.soundId;
					flag = value.needStopWhenClipEnd;
					flag2 = value.needStopWhenTimelineEnd;
					fP = value._length;
					num4 = value.volumeDb;
					num2 = value.pan;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&id)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP2)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&enable)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&uid)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag2)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num4)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num2)));
					goto IL_0391;
				case 10:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&enable)));
					if (b != 3)
					{
						num = 52;
						break;
					}
					goto IL_09c0;
				case 41:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num4)));
					if (b != 9)
					{
						num = 31;
						break;
					}
					goto IL_09c0;
				case 7:
					b2 = (byte)num6;
					num = ((b != b2) ? 42 : 3);
					break;
				case 56:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP)));
					if (b != 8)
					{
						num = 41;
						break;
					}
					goto IL_09c0;
				case 65:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP2)));
					if (b != 2)
					{
						num = 71;
						break;
					}
					goto IL_09c0;
				case 14:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag2)));
					if (b != 7)
					{
						num = 56;
						break;
					}
					goto IL_09c0;
				case 43:
					num = ((value == null) ? 40 : 37);
					break;
				case 11:
					if (4 <= b)
					{
						num = 19;
						break;
					}
					goto IL_04ca;
				case 42:
					num = ((b > b2) ? 34 : 43);
					break;
				case 29:
					if (5 <= b)
					{
						num = 15;
						break;
					}
					goto IL_0551;
				case 57:
					if (8 <= b)
					{
						num = 30;
						break;
					}
					goto IL_04ef;
				case 74:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag2)));
					if (b != 7)
					{
						num = 6;
						break;
					}
					goto IL_09c0;
				case 37:
					id = value._id;
					fP2 = value._startTime;
					enable = value._enable;
					uid = value._uid;
					num3 = value.soundId;
					flag = value.needStopWhenClipEnd;
					flag2 = value.needStopWhenTimelineEnd;
					fP = value._length;
					num4 = value.volumeDb;
					num2 = value.pan;
					goto IL_09f2;
				case 54:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP2)));
					if (b != 2)
					{
						num = 10;
						break;
					}
					goto IL_09c0;
				case 46:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					if (b != 6)
					{
						num = 14;
						break;
					}
					goto IL_09c0;
				case 8:
					value.needStopWhenTimelineEnd = flag2;
					goto IL_0723;
				case 60:
					if (8 <= b)
					{
						num = 62;
						break;
					}
					goto IL_05ff;
				case 45:
					value._enable = enable;
					goto IL_0b76;
				case 71:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&enable)));
					if (b != 3)
					{
						num = 32;
						break;
					}
					goto IL_09c0;
				case 30:
					value._length = fP;
					goto IL_04ef;
				case 53:
					if (9 <= b)
					{
						num = 23;
						break;
					}
					goto IL_0afa;
				case 35:
					if ((1) <= b)
					{
						num = 21;
						break;
					}
					goto IL_0521;
				case 22:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&id)));
					if (b != (1))
					{
						num = 54;
						break;
					}
					goto IL_09c0;
				case 72:
					value._startTime = fP2;
					goto IL_0a75;
				case 44:
					if ((1) <= b)
					{
						num = 63;
						break;
					}
					goto IL_0631;
				case 28:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					if (b != 6)
					{
						num = 74;
						break;
					}
					goto IL_09c0;
				case 64:
					value.volumeDb = num4;
					goto IL_0270;
				case 23:
					value.volumeDb = num4;
					goto IL_0afa;
				case 5:
					value.needStopWhenTimelineEnd = flag2;
					goto IL_0239;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = (MemoryPackSerializer.release ? 51 : 36);
					}
					else
					{
						num = 68;
					}
					break;
				case 49:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num4)));
					if (b != 9)
					{
						num = 58;
						break;
					}
					goto IL_09c0;
				case 1:
					if (2 <= b)
					{
						num = 70;
						break;
					}
					goto IL_04a3;
				case 61:
					if (10 <= b)
					{
						num = 2;
						break;
					}
					return;
				case 34:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(CLIP_WwiseSoundEvent)), ((b2)), ((b)));
					return;
				case 4:
					if (7 <= b)
					{
						num = 8;
						break;
					}
					goto IL_0723;
				case 50:
					if (10 <= b)
					{
						num = 38;
						break;
					}
					return;
				case 52:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&uid)));
					if (b != 4)
					{
						num = 27;
						break;
					}
					goto IL_09c0;
				case 70:
					value._startTime = fP2;
					goto IL_04a3;
				case 21:
					value._id = id;
					goto IL_0521;
				case 20:
					if (2 <= b)
					{
						num = 72;
						break;
					}
					goto IL_0a75;
				case 31:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num2)));
					_ = 10;
					goto IL_09c0;
				case 9:
					if (9 <= b)
					{
						num = 64;
						break;
					}
					goto IL_0270;
				case 47:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					if (b != 5)
					{
						num = 46;
						break;
					}
					goto IL_09c0;
				case 16:
					value.soundId = num3;
					goto IL_08d6;
				case 36:
					num5 = 10;
					goto IL_0c88;
				case 26:
					if (6 <= b)
					{
						num = 13;
						break;
					}
					goto IL_04e3;
				case 17:
					if (value != null)
					{
						goto IL_0391;
					}
					goto IL_081f;
				case 48:
					value._uid = uid;
					goto IL_045b;
				case 12:
					if (3 <= b)
					{
						num = 45;
						break;
					}
					goto IL_0b76;
				case 32:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&uid)));
					if (b != 4)
					{
						num = 47;
						break;
					}
					goto IL_09c0;
				case 55:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&id)));
					if (b != (1))
					{
						num = 65;
						break;
					}
					goto IL_09c0;
				case 51:
					num5 = 10;
					goto IL_0c88;
				case 67:
					if (7 <= b)
					{
						num = 5;
						break;
					}
					goto IL_0239;
				case 19:
					value._uid = uid;
					goto IL_04ca;
				case 13:
					value.needStopWhenClipEnd = flag;
					goto IL_04e3;
				case 68:
					value = null;
					return;
				case 75:
					value._enable = enable;
					goto IL_07ac;
				case 38:
					value.pan = num2;
					return;
				case 15:
					value.soundId = num3;
					goto IL_0551;
				case 73:
					value._id = id;
					value._startTime = fP2;
					value._enable = enable;
					value._uid = uid;
					value.soundId = num3;
					value.needStopWhenClipEnd = flag;
					value.needStopWhenTimelineEnd = flag2;
					value._length = fP;
					value.volumeDb = num4;
					value.pan = num2;
					return;
				case 40:
					id = 0;
					fP2 = default;
					enable = (byte)(0) != 0;
					uid = 0;
					num3 = 0;
					flag = (byte)(0) != 0;
					flag2 = (byte)(0) != 0;
					fP = default;
					num4 = 1913848805;
					num2 = 1913848805;
					goto IL_09f2;
				case 69:
					if (5 <= b)
					{
						num = 16;
						break;
					}
					goto IL_08d6;
				case 6:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP)));
					if (b != 8)
					{
						num = 49;
						break;
					}
					goto IL_09c0;
				case 62:
					value._length = fP;
					goto IL_05ff;
				case 58:
					{
						((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num2)));
						if (b != 10)
						{
						}
						goto IL_09c0;
					}
					IL_0a91:
					num = 67;
					break;
					IL_04ef:
					num = 53;
					break;
					IL_0551:
					num = 39;
					break;
					IL_04e3:
					num = 4;
					break;
					IL_0c88:
					num6 = num5;
					num = 7;
					break;
					IL_08d6:
					num = 26;
					break;
					IL_07ac:
					num = 11;
					break;
					IL_045b:
					num = 69;
					break;
					IL_04ca:
					num = 29;
					break;
					IL_04a3:
					num = 18;
					break;
					IL_0631:
					num = 1;
					break;
					IL_09c0:
					num = 17;
					break;
					IL_0239:
					num = 57;
					break;
					IL_0270:
					num = 61;
					break;
					IL_0a75:
					num = 12;
					break;
					IL_0521:
					num = 20;
					break;
					IL_081f:
					num = 24;
					break;
					IL_0afa:
					num = 50;
					break;
					IL_0b76:
					num = 66;
					break;
					IL_05ff:
					num = 9;
					break;
					IL_0723:
					num = 60;
					break;
					IL_09f2:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 55 : 22);
						break;
					}
					goto IL_09c0;
					IL_0391:
					num = 73;
					break;
				}
			}
		}
	}
}
