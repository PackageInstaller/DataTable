namespace VGame.UniScript.Impl
{
	[Game.Base.UniScript.CanvasCore.Design.Name("WwiseEvent", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Description("音频事件clip", "")]
	[Game.Base.UniScript.TL.Attachable(new System.Type[] { typeof(WwiseTrack) })]
	[ViewScript]
	[ExecuteInEdit]
	[MemoryPackable(GenerateType.Object)]
	public class CLIP_WwiseEvent : Game.Base.UniScript.TL.ActionClip, IMemoryPackable<CLIP_WwiseEvent>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class CLIP_WwiseEventFormatter : MemoryPackFormatter<CLIP_WwiseEvent>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CLIP_WwiseEvent value)
			{
				CLIP_WwiseEvent.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref CLIP_WwiseEvent value)
			{
				CLIP_WwiseEvent.Deserialize(ref reader, ref value);
			}
		}

		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<KeyValuePair<string, string>, string> <>9__23_0;

			public static Func<KeyValuePair<string, string>, string> <>9__24_1;

			internal string <SoundBankConfig>b__23_0(KeyValuePair<string, string> item)
			{
				return item.Value;
			}

			internal string <SoundEventConfig>b__24_1(KeyValuePair<string, string> item)
			{
				return item.Key;
			}
		}

		[fsSerializeAs("soundId")]
		[MemoryPackOrder(0)]
		public int soundId;

		[fsSerializeAs("_soundBank")]
		[MemoryPackOrder(1)]
		[MemoryPackInclude]
		private string _soundBank;

		[fsSerializeAs("_soundEvent")]
		[MemoryPackOrder(2)]
		[MemoryPackInclude]
		private string _soundEvent;

		[fsSerializeAs("follow")]
		[MemoryPackOrder(3)]
		public bool follow;

		[fsSerializeAs("needStopWhenClipEnd")]
		[MemoryPackOrder(4)]
		public bool needStopWhenClipEnd;

		[fsSerializeAs("needStopWhenTimelineEnd")]
		[MemoryPackOrder(5)]
		public bool needStopWhenTimelineEnd;

		[fsSerializeAs("fadeoutTime")]
		[MemoryPackOrder(6)]
		public int fadeoutTime = -1;

		[fsSerializeAs("fadeoutCurveId")]
		[MemoryPackOrder(7)]
		public int fadeoutCurveId = -1;

		[fsSerializeAs("_length")]
		[MemoryPackOrder(8)]
		[MemoryPackInclude]
		private FP _length = (FP)(1908845755);

		[Tooltip("滑动轨道，范围 -96 ~ +48 dB。依赖 Wwise 工程中的 Realtime_Volume RTPC。")]
		[fsSerializeAs("volumeDb")]
		[MemoryPackOrder(9)]
		public float volumeDb;

		[fsSerializeAs("pan")]
		[MemoryPackOrder(10)]
		[HideInInspector]
		public float pan;

		private Dictionary<string, string> eventBankMap = new Dictionary<string, string>();

		public string soundBank
		{
			get
			{
				return _soundBank;
			}
			set
			{
				_soundBank = value;
			}
		}

		public string soundEvent
		{
			get
			{
				return _soundEvent;
			}
			set
			{
				_soundEvent = value;
			}
		}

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

		[Tooltip("范围 -100 ~ +100 的整数。-100=纯左，0=居中，+100=纯右。依赖 Wwise 工程中的 Realtime_Pan RTPC。")]
		private int panInt
		{
			get
			{
				return Mathf.Clamp((Mathf.RoundToInt((pan))), (-100), (100));
			}
			set
			{
				pan = Mathf.Clamp((value), (-100), (100));
			}
		}

		private IEnumerable SoundBankConfig()
		{
			int num = 4;
			Dictionary<string, string> dictionary = default;
			Func<KeyValuePair<string, string>, string> func = default;
			while (true)
			{
				Dictionary<string, string> dictionary2;
				Func<KeyValuePair<string, string>, string> func2;
				switch (num)
				{
				default:
					if (eventBankMap.Count == 0)
					{
						num = 1;
						break;
					}
					goto IL_0069;
				case 1:
					((CLIP_WwiseEvent)(this)).LoadBankInfoFromXml();
					goto IL_0069;
				case 3:
					dictionary2 = dictionary;
					func2 = (<>c.<>9__23_0 = (KeyValuePair<string, string> item) => item.Value);
					goto IL_008e;
				case 2:
					dictionary2 = eventBankMap;
					func2 = <>c.<>9__23_0;
					if (func2 == null)
					{
						func = func2;
						dictionary = dictionary2;
						num = 3;
						break;
					}
					goto IL_008e;
				case 0:
					{
						List<string> list = new List<string>(((IEnumerable<string>)(((IEnumerable<KeyValuePair<string, string>>)(dictionary)).Select((Func<KeyValuePair<string, string>, string>)(func)))).Distinct());
						list.Insert(0, null);
						return list;
					}
					IL_0069:
					num = 2;
					break;
					IL_008e:
					func = func2;
					dictionary = dictionary2;
					num = 0;
					break;
				}
			}
		}

		private IEnumerable SoundEventConfig()
		{
			int num = 2;
			IEnumerable<KeyValuePair<string, string>> enumerable = default;
			Func<KeyValuePair<string, string>, string> func = default;
			while (true)
			{
				IEnumerable<KeyValuePair<string, string>> enumerable2;
				Func<KeyValuePair<string, string>, string> func2;
				switch (num)
				{
				case 0:
					enumerable2 = enumerable;
					func2 = (<>c.<>9__24_1 = (KeyValuePair<string, string> item) => item.Key);
					goto IL_0092;
				default:
					if (!string.IsNullOrEmpty(((CLIP_WwiseEvent)(this)).soundBank))
					{
						num = 3;
						break;
					}
					return null;
				case 3:
					enumerable2 = ((IEnumerable<KeyValuePair<string, string>>)(eventBankMap)).Where((Func<KeyValuePair<string, string>, bool>)((Func<KeyValuePair<string, string>, bool>)((KeyValuePair<string, string> item) => item.Value == ((CLIP_WwiseEvent)(this)).soundBank)));
					func2 = <>c.<>9__24_1;
					if (func2 == null)
					{
						func = func2;
						enumerable = enumerable2;
						num = 0;
						break;
					}
					goto IL_0092;
				case 1:
					{
						List<string> list = new List<string>(((IEnumerable<string>)(((IEnumerable<KeyValuePair<string, string>>)(enumerable)).Select((Func<KeyValuePair<string, string>, string>)(func)))).Distinct());
						list.Insert(0, null);
						return list;
					}
					IL_0092:
					func = func2;
					enumerable = enumerable2;
					num = 1;
					break;
				}
			}
		}

		private void LoadBankInfoFromXml()
		{
			eventBankMap.Clear();
		}

		public void OnSoundBankChange()
		{
			((CLIP_WwiseEvent)(this)).soundEvent = (string)(null);
		}

		public void OnSoundEventChange()
		{
			((CLIP_WwiseEvent)(this)).refreshShowName();
		}

		private void refreshShowName()
		{
		}

		private void OnBuildOne()
		{
						goto __obf_state_810_default;
			__obf_state_810_0:
				((CLIP_WwiseEvent)(this)).soundBank = (string)(null);
				((CLIP_WwiseEvent)(this)).soundEvent = (string)(null);
				return;
			__obf_state_810_default:
				((CLIP_WwiseEvent)(this)).LoadBankInfoFromXml();
				if (eventBankMap.ContainsKey(((CLIP_WwiseEvent)(this)).soundEvent))
				{
					goto __obf_state_810_1;
				}
				goto IL_0092;
			__obf_state_810_1:
				{
					if (eventBankMap[((CLIP_WwiseEvent)(this)).soundEvent] != ((CLIP_WwiseEvent)(this)).soundBank)
					{
						goto IL_0092;
					}
					return;
				}
			IL_0092:
				goto __obf_state_810_0;


		}

		static CLIP_WwiseEvent()
		{
			CLIP_WwiseEvent.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_811_default;
			__obf_state_811_2:
				if (!MemoryPackFormatterProvider.IsRegistered<CLIP_WwiseEvent[]>())
				{
					goto __obf_state_811_3;
				}
				return;
			__obf_state_811_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CLIP_WwiseEvent[]>)(new ArrayFormatter<CLIP_WwiseEvent>()));
				return;
			__obf_state_811_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CLIP_WwiseEvent>)(new CLIP_WwiseEventFormatter()));
				goto IL_0064;
			__obf_state_811_default:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<CLIP_WwiseEvent>())
					{
						goto __obf_state_811_1;
					}
					goto IL_0064;
				}
			IL_0064:
				goto __obf_state_811_2;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CLIP_WwiseEvent? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? ExprUtility.Xor((2145438344), (2145438343)) : ExprUtility.Xor((2145438344), (2145438343)));
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._id, in value._startTime, in value._enable, in value._uid, in value.soundId);
			writer.WriteString(value._soundBank);
			writer.WriteString(value._soundEvent);
			writer.WriteUnmanaged(in value.follow, in value.needStopWhenClipEnd, in value.needStopWhenTimelineEnd, in value.fadeoutTime, in value.fadeoutCurveId, in value._length, in value.volumeDb, in value.pan);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CLIP_WwiseEvent? value)
		{
			int num = 62;
			byte b = default;
			FP fP = default;
			bool flag = default;
			int num4 = default;
			FP fP2 = default;
			byte b2 = default;
			int num8 = default;
			bool enable = default;
			float num5 = default;
			int uid = default;
			int num3 = default;
			int num2 = default;
			float num6 = default;
			int id = default;
			bool flag2 = default;
			bool flag3 = default;
			string text2 = default;
			string text = default;
			while (true)
			{
				int num7;
				switch (num)
				{
				case 30:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 7)
					{
						num = 103;
						break;
					}
					goto IL_0306;
				case 66:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP)));
					if (b != 2)
					{
						num = 29;
						break;
					}
					goto IL_0306;
				case 12:
					value.follow = flag;
					goto IL_0f40;
				case 87:
					if (7 <= b)
					{
						num = 47;
						break;
					}
					goto IL_084a;
				case 26:
					if (3 <= b)
					{
						num = 84;
						break;
					}
					goto IL_0336;
				case 18:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num4)));
					if (b != (12))
					{
						num = 39;
						break;
					}
					goto IL_0306;
				case 40:
					value = null;
					return;
				case 34:
					if (5 <= b)
					{
						num = 86;
						break;
					}
					goto IL_05c7;
				case 39:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP2)));
					if (b != 13)
					{
						num = 97;
						break;
					}
					goto IL_0306;
				case 32:
					b2 = (byte)num8;
					num = ((b == b2) ? 25 : 71);
					break;
				case 36:
					if (10 <= b)
					{
						num = 46;
						break;
					}
					goto IL_07b1;
				case 99:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num4)));
					if (b != (12))
					{
						num = 89;
						break;
					}
					goto IL_0306;
				case 76:
					if (6 <= b)
					{
						num = 1;
						break;
					}
					goto IL_0b3b;
				case 94:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(CLIP_WwiseEvent)), ((b2)), ((b)));
					return;
				case 24:
					num7 = 0x7FE0CA88 ^ 2145438343;
					goto IL_129c;
				case 21:
					if (14 <= b)
					{
						num = 8;
						break;
					}
					goto IL_1290;
				case 103:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					if (b != 8)
					{
						num = 41;
						break;
					}
					goto IL_0306;
				case 20:
					value._enable = enable;
					goto IL_086f;
				case 97:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num5)));
					if (b != 14)
					{
						num = 69;
						break;
					}
					goto IL_0306;
				case 48:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&uid)));
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 6;
						break;
					}
					goto IL_0306;
				case 17:
					if (4 <= b)
					{
						num = 49;
						break;
					}
					goto IL_0812;
				case 84:
					value._enable = enable;
					goto IL_0336;
				case 37:
					value.fadeoutTime = num3;
					goto IL_032a;
				case 4:
					value.fadeoutCurveId = num4;
					goto IL_0e28;
				case 29:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&enable)));
					if (b != 3)
					{
						num = 48;
						break;
					}
					goto IL_0306;
				case 44:
					value.volumeDb = num5;
					goto IL_0980;
				case 93:
					if (ExprUtility.Add((-201418147), (201418157)) <= b)
					{
						num = 83;
						break;
					}
					goto IL_0629;
				case 63:
					if (value == null)
					{
						goto IL_01c7;
					}
					goto IL_09b0;
				case 57:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&enable)));
					if (b != 3)
					{
						num = 10;
						break;
					}
					goto IL_0306;
				case 28:
					if (5 <= b)
					{
						num = 79;
						break;
					}
					goto IL_0a24;
				case 96:
					value._startTime = fP;
					goto IL_0ba6;
				case 16:
					if ((1) <= b)
					{
						num = 43;
						break;
					}
					goto IL_0c63;
				case 23:
					if (11 <= b)
					{
						num = 37;
						break;
					}
					goto IL_032a;
				case 52:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != 5)
					{
						num = 54;
						break;
					}
					goto IL_0306;
				case 9:
					value.pan = num6;
					return;
				case 61:
					if (ExprUtility.Add((1343776737), (-1343776723)) <= b)
					{
						num = 44;
						break;
					}
					goto IL_0980;
				case 75:
					value._id = id;
					value._startTime = fP;
					value._enable = enable;
					value._uid = uid;
					value.soundId = num2;
					value._soundBank = text2;
					value._soundEvent = text;
					value.follow = flag;
					value.needStopWhenClipEnd = flag2;
					value.needStopWhenTimelineEnd = flag3;
					value.fadeoutTime = num3;
					value.fadeoutCurveId = num4;
					value._length = fP2;
					value.volumeDb = num5;
					value.pan = num6;
					return;
				case 54:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 6)
					{
						num = 68;
						break;
					}
					goto IL_0306;
				case 27:
					value.fadeoutCurveId = num4;
					goto IL_02fa;
				case 90:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num5)));
					if (b != 14)
					{
						num = 2;
						break;
					}
					goto IL_0306;
				case 50:
					if (2 <= b)
					{
						num = 91;
						break;
					}
					goto IL_09a4;
				case 59:
					if ((1) <= b)
					{
						num = 73;
						break;
					}
					goto IL_0863;
				case 33:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&id)));
					if (b != (1))
					{
						num = 92;
						break;
					}
					goto IL_0306;
				case 91:
					value._startTime = fP;
					goto IL_09a4;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = ((!MemoryPackSerializer.release) ? 0 : 24);
					}
					else
					{
						num = 40;
					}
					break;
				case 5:
					if (3 <= b)
					{
						num = 20;
						break;
					}
					goto IL_086f;
				case 2:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num6)));
					_ = 0x7FE0CA88 ^ 2145438343;
					goto IL_0306;
				case 77:
					if (8 <= b)
					{
						num = 15;
						break;
					}
					goto IL_0ae9;
				case 43:
					value._id = id;
					goto IL_0c63;
				case 71:
					num = ((b <= b2) ? 80 : 94);
					break;
				case 22:
					value._length = fP2;
					goto IL_0dda;
				case 104:
					value._soundBank = text2;
					goto IL_116f;
				case 6:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != 5)
					{
						num = 81;
						break;
					}
					goto IL_0306;
				case 19:
					if (7 <= b)
					{
						num = 65;
						break;
					}
					goto IL_02c2;
				case 45:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&id)));
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 66;
						break;
					}
					goto IL_0306;
				case 95:
					value.fadeoutTime = num3;
					goto IL_031e;
				case 10:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&uid)));
					if (b != 4)
					{
						num = 52;
						break;
					}
					goto IL_0306;
				case 56:
					if ((12) <= b)
					{
						num = 4;
						break;
					}
					goto IL_0e28;
				case 3:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					if (b != 11)
					{
						num = 18;
						break;
					}
					goto IL_0306;
				case 86:
					value.soundId = num2;
					goto IL_05c7;
				case 74:
					value.needStopWhenClipEnd = flag2;
					goto IL_0b82;
				case 81:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 6)
					{
						num = 30;
						break;
					}
					goto IL_0306;
				case 69:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num6)));
					if (b != ExprUtility.Xor((2145438344), (2145438343)))
					{
					}
					goto IL_0306;
				case 64:
					if (9 <= b)
					{
						num = 102;
						break;
					}
					goto IL_0404;
				case 7:
					if (13 <= b)
					{
						num = 22;
						break;
					}
					goto IL_0dda;
				case 11:
					if (8 <= b)
					{
						num = 12;
						break;
					}
					goto IL_0f40;
				case 89:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP2)));
					if (b != 13)
					{
						num = 90;
						break;
					}
					goto IL_0306;
				case 85:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag3)));
					if (b != ExprUtility.Add((-201418147), (201418157)))
					{
						num = 3;
						break;
					}
					goto IL_0306;
				case 55:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag3)));
					if (b != 10)
					{
						num = 60;
						break;
					}
					goto IL_0306;
				case 79:
					value.soundId = num2;
					goto IL_0a24;
				case 58:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag2)));
					if (b != 9)
					{
						num = 55;
						break;
					}
					goto IL_0306;
				case 68:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 7)
					{
						num = 67;
						break;
					}
					goto IL_0306;
				case 102:
					value.needStopWhenClipEnd = flag2;
					goto IL_0404;
				case 78:
					value._uid = uid;
					goto IL_027b;
				case 92:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP)));
					if (b != 2)
					{
						num = 57;
						break;
					}
					goto IL_0306;
				case 72:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, FP, bool, int, int>(out *(int*)((UIntPtr)(&id)), out *(FP*)((UIntPtr)(&fP)), out *(bool*)((UIntPtr)(&enable)), out *(int*)((UIntPtr)(&uid)), out *(int*)((UIntPtr)(&num2)));
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, bool, bool, int, int, FP, float, float>(out *(bool*)((UIntPtr)(&flag)), out *(bool*)((UIntPtr)(&flag2)), out *(bool*)((UIntPtr)(&flag3)), out *(int*)((UIntPtr)(&num3)), out *(int*)((UIntPtr)(&num4)), out *(FP*)((UIntPtr)(&fP2)), out *(float*)((UIntPtr)(&num5)), out *(float*)((UIntPtr)(&num6)));
					goto IL_01c7;
				case 73:
					value._id = id;
					goto IL_0863;
				case 82:
					if (11 <= b)
					{
						num = 95;
						break;
					}
					goto IL_031e;
				case 38:
					id = 0;
					fP = default;
					enable = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					uid = ExprUtility.Multiply((-1691519837), (0));
					num2 = 0;
					text2 = null;
					text = null;
					flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					flag2 = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					flag3 = (byte)(0) != 0;
					num3 = 0;
					num4 = ExprUtility.Multiply((-1691519837), (0));
					fP2 = default;
					num5 = 1913848805;
					num6 = 1913848805;
					goto IL_090b;
				case 53:
					if (6 <= b)
					{
						num = 104;
						break;
					}
					goto IL_116f;
				case 98:
					value._length = fP2;
					goto IL_04e7;
				case 49:
					value._uid = uid;
					goto IL_0812;
				case 47:
					value._soundEvent = text;
					goto IL_084a;
				case 1:
					value._soundBank = text2;
					goto IL_0b3b;
				case 13:
					if (4 <= b)
					{
						num = 78;
						break;
					}
					goto IL_027b;
				case 105:
					if (9 <= b)
					{
						num = 74;
						break;
					}
					goto IL_0b82;
				case 46:
					value.needStopWhenTimelineEnd = flag3;
					goto IL_07b1;
				case 31:
					value = new CLIP_WwiseEvent();
					num = ((!MemoryPackSerializer.release) ? 59 : 16);
					break;
				case 51:
					if (13 <= b)
					{
						num = 98;
						break;
					}
					goto IL_04e7;
				case 8:
					value.volumeDb = num5;
					goto IL_1290;
				case 65:
					value._soundEvent = text;
					goto IL_02c2;
				case 25:
					num = ((value != null) ? 14 : 72);
					break;
				case 70:
					value.pan = num6;
					return;
				case 15:
					value.follow = flag;
					goto IL_0ae9;
				case 60:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					if (b != 11)
					{
						num = 99;
						break;
					}
					goto IL_0306;
				case 14:
					id = value._id;
					fP = value._startTime;
					enable = value._enable;
					uid = value._uid;
					num2 = value.soundId;
					text2 = value._soundBank;
					text = value._soundEvent;
					flag = value.follow;
					flag2 = value.needStopWhenClipEnd;
					flag3 = value.needStopWhenTimelineEnd;
					num3 = value.fadeoutTime;
					num4 = value.fadeoutCurveId;
					fP2 = value._length;
					num5 = value.volumeDb;
					num6 = value.pan;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&id)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&enable)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&uid)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag2)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag3)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num4)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP2)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num5)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num6)));
					goto IL_09b0;
				case 42:
					if ((0x7FE0CA88 ^ 2145438343) <= b)
					{
						num = 9;
						break;
					}
					return;
				case 83:
					value.needStopWhenTimelineEnd = flag3;
					goto IL_0629;
				case 101:
					if ((12) <= b)
					{
						num = 27;
						break;
					}
					goto IL_02fa;
				case 41:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag2)));
					if (b != 9)
					{
						num = 85;
						break;
					}
					goto IL_0306;
				case 0:
					num7 = 0x7FE0CA88 ^ 2145438343;
					goto IL_129c;
				case 35:
					if (2 <= b)
					{
						num = 96;
						break;
					}
					goto IL_0ba6;
				case 100:
					if (ExprUtility.Xor((2145438344), (2145438343)) <= b)
					{
						num = 70;
						break;
					}
					return;
				case 67:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					if (b != 8)
					{
						num = 58;
						break;
					}
					goto IL_0306;
				case 88:
					id = value._id;
					fP = value._startTime;
					enable = value._enable;
					uid = value._uid;
					num2 = value.soundId;
					text2 = value._soundBank;
					text = value._soundEvent;
					flag = value.follow;
					flag2 = value.needStopWhenClipEnd;
					flag3 = value.needStopWhenTimelineEnd;
					num3 = value.fadeoutTime;
					num4 = value.fadeoutCurveId;
					fP2 = value._length;
					num5 = value.volumeDb;
					num6 = value.pan;
					goto IL_090b;
				case 80:
					{
						num = ((value == null) ? 38 : 88);
						break;
					}
					IL_084a:
					num = 11;
					break;
					IL_0c63:
					num = 35;
					break;
					IL_0ba6:
					num = 26;
					break;
					IL_0a24:
					num = 76;
					break;
					IL_09b0:
					num = 75;
					break;
					IL_01c7:
					num = 31;
					break;
					IL_04e7:
					num = 21;
					break;
					IL_0629:
					num = 23;
					break;
					IL_090b:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 45 : 33);
						break;
					}
					goto IL_0306;
					IL_0980:
					num = 42;
					break;
					IL_0f40:
					num = 64;
					break;
					IL_027b:
					num = 34;
					break;
					IL_0e28:
					num = 51;
					break;
					IL_032a:
					num = 56;
					break;
					IL_05c7:
					num = 53;
					break;
					IL_0812:
					num = 28;
					break;
					IL_0404:
					num = 36;
					break;
					IL_0b82:
					num = 93;
					break;
					IL_031e:
					num = 101;
					break;
					IL_086f:
					num = 13;
					break;
					IL_02c2:
					num = 77;
					break;
					IL_116f:
					num = 19;
					break;
					IL_0dda:
					num = 61;
					break;
					IL_1290:
					num = 100;
					break;
					IL_0ae9:
					num = 105;
					break;
					IL_129c:
					num8 = num7;
					num = 32;
					break;
					IL_0306:
					num = 63;
					break;
					IL_0b3b:
					num = 87;
					break;
					IL_0863:
					num = 50;
					break;
					IL_0336:
					num = 17;
					break;
					IL_09a4:
					num = 5;
					break;
					IL_02fa:
					num = 7;
					break;
					IL_07b1:
					num = 82;
					break;
				}
			}
		}
	}
}
