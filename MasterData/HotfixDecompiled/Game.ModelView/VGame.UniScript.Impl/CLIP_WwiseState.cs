namespace VGame.UniScript.Impl
{
	[Game.Base.UniScript.CanvasCore.Design.Name("WwiseState", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Description("音频状态clip", "")]
	[Game.Base.UniScript.TL.Attachable(new System.Type[] { typeof(WwiseTrack) })]
	[ViewScript]
	[ExecuteInEdit]
	[MemoryPackable(GenerateType.Object)]
	public class CLIP_WwiseState : Game.Base.UniScript.TL.ActionClip, IMemoryPackable<CLIP_WwiseState>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class CLIP_WwiseStateFormatter : MemoryPackFormatter<CLIP_WwiseState>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CLIP_WwiseState value)
			{
				CLIP_WwiseState.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref CLIP_WwiseState value)
			{
				CLIP_WwiseState.Deserialize(ref reader, ref value);
			}
		}

		[NonSerialized]
		private Dictionary<string, List<string>> stateGroupInfoCache = new Dictionary<string, List<string>>();

		[fsSerializeAs("_stateGroup")]
		[MemoryPackOrder(0)]
		[MemoryPackInclude]
		private string _stateGroup;

		[fsSerializeAs("_state")]
		[MemoryPackOrder(1)]
		[MemoryPackInclude]
		private string _state;

		[fsSerializeAs("needStopWhenClipEnd")]
		[MemoryPackOrder(2)]
		public bool needStopWhenClipEnd;

		[fsSerializeAs("needStopWhenTimelineEnd")]
		[MemoryPackOrder(3)]
		public bool needStopWhenTimelineEnd;

		[fsSerializeAs("_length")]
		[MemoryPackOrder(4)]
		[MemoryPackInclude]
		private FP _length = (FP)(1908845755);

		public string stateGroup
		{
			get
			{
				return _stateGroup;
			}
			set
			{
				_stateGroup = value;
			}
		}

		public string state
		{
			get
			{
				return _state;
			}
			set
			{
				_state = value;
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

		private IEnumerable StateGroupConfig()
		{
						goto __obf_state_814_default;
			__obf_state_814_default:
				if (stateGroupInfoCache.Count == 0)
				{
					goto __obf_state_814_1;
				}
				goto IL_0031;
			__obf_state_814_1:
				((CLIP_WwiseState)(this)).LoadStateGroupInfoFromXml();
				goto IL_0031;
			__obf_state_814_2:
				{
					return stateGroupInfoCache.Keys;
				}
			IL_0031:
				goto __obf_state_814_2;


		}

		private void LoadStateGroupInfoFromXml()
		{
			stateGroupInfoCache.Clear();
		}

		private IEnumerable<string> StateConfig()
		{
						goto __obf_state_815_default;
			__obf_state_815_1:
				if (!stateGroupInfoCache.ContainsKey(((CLIP_WwiseState)(this)).stateGroup))
				{
					goto IL_0048;
				}
				goto __obf_state_815_2;
			__obf_state_815_default:
				if (!string.IsNullOrEmpty(((CLIP_WwiseState)(this)).stateGroup))
				{
					goto __obf_state_815_1;
				}
				goto IL_0048;
			__obf_state_815_2:
				{
					return stateGroupInfoCache[((CLIP_WwiseState)(this)).stateGroup];
				}
			IL_0048:
				return null;


		}

		public void OnStateGroupChange()
		{
			((CLIP_WwiseState)(this)).state = (string)(null);
		}

		public void OnStateChange()
		{
			((CLIP_WwiseState)(this)).refreshShowName();
		}

		private void OnBuildOne()
		{
			int num = 3;
			while (true)
			{
				switch (num)
				{
				default:
					((CLIP_WwiseState)(this)).LoadStateGroupInfoFromXml();
					num = ((!stateGroupInfoCache.ContainsKey(((CLIP_WwiseState)(this)).stateGroup)) ? 0 : 2);
					break;
				case 1:
					((CLIP_WwiseState)(this)).state = (string)(null);
					return;
				case 2:
					if (!stateGroupInfoCache[((CLIP_WwiseState)(this)).stateGroup].Contains(((CLIP_WwiseState)(this)).state))
					{
						num = 1;
						break;
					}
					return;
				case 0:
					((CLIP_WwiseState)(this)).stateGroup = (string)(null);
					((CLIP_WwiseState)(this)).state = (string)(null);
					return;
				}
			}
		}

		protected void refreshShowName()
		{
		}

		static CLIP_WwiseState()
		{
			CLIP_WwiseState.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_816_default;
			__obf_state_816_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CLIP_WwiseState[]>)(new ArrayFormatter<CLIP_WwiseState>()));
				return;
			__obf_state_816_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CLIP_WwiseState>)(new CLIP_WwiseStateFormatter()));
				goto IL_0066;
			__obf_state_816_default:
				if (!MemoryPackFormatterProvider.IsRegistered<CLIP_WwiseState>())
				{
					goto __obf_state_816_0;
				}
				goto IL_0066;
			__obf_state_816_3:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<CLIP_WwiseState[]>())
					{
						goto __obf_state_816_2;
					}
					return;
				}
			IL_0066:
				goto __obf_state_816_3;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CLIP_WwiseState? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 9 : 9);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._id, in value._startTime, in value._enable, in value._uid);
			writer.WriteString(value._stateGroup);
			writer.WriteString(value._state);
			writer.WriteUnmanaged(in value.needStopWhenClipEnd, in value.needStopWhenTimelineEnd, in value._length);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CLIP_WwiseState? value)
		{
			int num = 57;
			byte b2 = default;
			int id = default;
			FP fP = default;
			FP fP2 = default;
			byte b = default;
			bool enable = default;
			int uid = default;
			bool flag = default;
			bool flag2 = default;
			int num2 = default;
			string text = default;
			string text2 = default;
			while (true)
			{
				switch (num)
				{
				case 49:
					if (8 <= b2)
					{
						num = 31;
						break;
					}
					goto IL_04fd;
				case 34:
					if (9 <= b2)
					{
						num = 42;
						break;
					}
					return;
				case 35:
					value._state = text2;
					goto IL_0725;
				case 51:
					value._id = id;
					goto IL_095c;
				case 8:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != 6)
					{
						num = 27;
						break;
					}
					goto IL_05d9;
				case 43:
					value._startTime = fP;
					goto IL_06f5;
				case 42:
					value._length = fP2;
					return;
				case 65:
					num = ((b2 > b) ? 22 : 2);
					break;
				case 6:
					id = value._id;
					fP = value._startTime;
					enable = value._enable;
					uid = value._uid;
					text = value._stateGroup;
					text2 = value._state;
					flag = value.needStopWhenClipEnd;
					flag2 = value.needStopWhenTimelineEnd;
					fP2 = value._length;
					goto IL_05b9;
				case 31:
					value.needStopWhenTimelineEnd = flag2;
					goto IL_04fd;
				case 63:
					if (9 <= b2)
					{
						num = 45;
						break;
					}
					return;
				case 18:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP)));
					if (b2 != 2)
					{
						num = 17;
						break;
					}
					goto IL_05d9;
				case 59:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&id)));
					if (b2 != (1))
					{
						num = 18;
						break;
					}
					goto IL_05d9;
				case 58:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag2)));
					if (b2 != 8)
					{
						num = 30;
						break;
					}
					goto IL_05d9;
				case 15:
					num = ((value != null) ? 36 : 19);
					break;
				case 53:
					if (3 <= b2)
					{
						num = 66;
						break;
					}
					goto IL_0444;
				case 54:
					if (2 <= b2)
					{
						num = 43;
						break;
					}
					goto IL_06f5;
				case 29:
					if (6 <= b2)
					{
						num = 25;
						break;
					}
					goto IL_04a5;
				case 39:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&uid)));
					if (b2 != 4)
					{
						num = 55;
						break;
					}
					goto IL_05d9;
				case 56:
					if (2 <= b2)
					{
						num = 26;
						break;
					}
					goto IL_0759;
				case 25:
					value._state = text2;
					goto IL_04a5;
				case 61:
					value._id = id;
					goto IL_02df;
				case 11:
					if ((1) <= b2)
					{
						num = 61;
						break;
					}
					goto IL_02df;
				case 40:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&uid)));
					if (b2 != 4)
					{
						num = 32;
						break;
					}
					goto IL_05d9;
				case 1:
					value._enable = enable;
					goto IL_09ed;
				case 48:
					b = (byte)num2;
					num = ((b2 == b) ? 15 : 65);
					break;
				case 41:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP)));
					if (b2 != 2)
					{
						num = 9;
						break;
					}
					goto IL_05d9;
				case 62:
					if (3 <= b2)
					{
						num = 1;
						break;
					}
					goto IL_09ed;
				case 64:
					if (5 <= b2)
					{
						num = 52;
						break;
					}
					goto IL_087c;
				case 7:
					if (8 <= b2)
					{
						num = 12;
						break;
					}
					goto IL_0741;
				case 46:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&id)));
					if (b2 != (1))
					{
						num = 41;
						break;
					}
					goto IL_05d9;
				case 33:
					value._stateGroup = text;
					goto IL_0870;
				case 55:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != 5)
					{
						num = 24;
						break;
					}
					goto IL_05d9;
				case 47:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP2)));
					if (b2 != 9)
					{
					}
					goto IL_05d9;
				case 17:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&enable)));
					if (b2 != 3)
					{
						num = 40;
						break;
					}
					goto IL_05d9;
				case 2:
					num = ((value == null) ? 21 : 6);
					break;
				case 45:
					value._length = fP2;
					return;
				case 10:
					if (4 <= b2)
					{
						num = 67;
						break;
					}
					goto IL_0977;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b2))))
					{
						num2 = (MemoryPackSerializer.release ? 9 : 9);
						num = 48;
					}
					else
					{
						num = 4;
					}
					break;
				case 60:
					if (5 <= b2)
					{
						num = 33;
						break;
					}
					goto IL_0870;
				case 5:
					value = new CLIP_WwiseState();
					num = ((!MemoryPackSerializer.release) ? 3 : 11);
					break;
				case 38:
					value._uid = uid;
					goto IL_0735;
				case 21:
					id = ExprUtility.Multiply((-1691519837), (0));
					fP = default;
					enable = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					uid = 0;
					text = null;
					text2 = null;
					flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					flag2 = (byte)(0) != 0;
					fP2 = default;
					goto IL_05b9;
				case 50:
					value.needStopWhenClipEnd = flag;
					goto IL_0167;
				case 3:
					if ((1) <= b2)
					{
						num = 51;
						break;
					}
					goto IL_095c;
				case 4:
					value = null;
					return;
				case 67:
					value._uid = uid;
					goto IL_0977;
				case 66:
					value._enable = enable;
					goto IL_0444;
				case 26:
					value._startTime = fP;
					goto IL_0759;
				case 30:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP2)));
					_ = 9;
					goto IL_05d9;
				case 12:
					value.needStopWhenTimelineEnd = flag2;
					goto IL_0741;
				case 9:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&enable)));
					if (b2 != 3)
					{
						num = 39;
						break;
					}
					goto IL_05d9;
				case 19:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, FP, bool, int>(out *(int*)((UIntPtr)(&id)), out *(FP*)((UIntPtr)(&fP)), out *(bool*)((UIntPtr)(&enable)), out *(int*)((UIntPtr)(&uid)));
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, bool, FP>(out *(bool*)((UIntPtr)(&flag)), out *(bool*)((UIntPtr)(&flag2)), out *(FP*)((UIntPtr)(&fP2)));
					goto IL_01b6;
				case 13:
					if (7 <= b2)
					{
						num = 0;
						break;
					}
					goto IL_039b;
				case 44:
					if (6 <= b2)
					{
						num = 35;
						break;
					}
					goto IL_0725;
				case 24:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != 6)
					{
						num = 14;
						break;
					}
					goto IL_05d9;
				case 36:
					id = value._id;
					fP = value._startTime;
					enable = value._enable;
					uid = value._uid;
					text = value._stateGroup;
					text2 = value._state;
					flag = value.needStopWhenClipEnd;
					flag2 = value.needStopWhenTimelineEnd;
					fP2 = value._length;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&id)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&enable)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&uid)));
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag2)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP2)));
					goto IL_0a11;
				case 52:
					value._stateGroup = text;
					goto IL_087c;
				case 37:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag2)));
					if (b2 != 8)
					{
						num = 47;
						break;
					}
					goto IL_05d9;
				case 27:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					if (b2 != 7)
					{
						num = 58;
						break;
					}
					goto IL_05d9;
				case 20:
					if (4 <= b2)
					{
						num = 38;
						break;
					}
					goto IL_0735;
				case 16:
					value._id = id;
					value._startTime = fP;
					value._enable = enable;
					value._uid = uid;
					value._stateGroup = text;
					value._state = text2;
					value.needStopWhenClipEnd = flag;
					value.needStopWhenTimelineEnd = flag2;
					value._length = fP2;
					return;
				case 28:
					if (7 <= b2)
					{
						num = 50;
						break;
					}
					goto IL_0167;
				case 14:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					if (b2 != 7)
					{
						num = 37;
						break;
					}
					goto IL_05d9;
				case 23:
					if (value == null)
					{
						goto IL_01b6;
					}
					goto IL_0a11;
				case 32:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != 5)
					{
						num = 8;
						break;
					}
					goto IL_05d9;
				case 22:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(CLIP_WwiseState)), ((b)), ((b2)));
					return;
				case 0:
					{
						value.needStopWhenClipEnd = flag;
						goto IL_039b;
					}
					IL_02df:
					num = 56;
					break;
					IL_0725:
					num = 28;
					break;
					IL_0a11:
					num = 16;
					break;
					IL_0759:
					num = 53;
					break;
					IL_039b:
					num = 49;
					break;
					IL_01b6:
					num = 5;
					break;
					IL_0167:
					num = 7;
					break;
					IL_0735:
					num = 64;
					break;
					IL_04a5:
					num = 13;
					break;
					IL_04fd:
					num = 63;
					break;
					IL_0444:
					num = 20;
					break;
					IL_06f5:
					num = 62;
					break;
					IL_0977:
					num = 60;
					break;
					IL_0870:
					num = 29;
					break;
					IL_05d9:
					num = 23;
					break;
					IL_0741:
					num = 34;
					break;
					IL_087c:
					num = 44;
					break;
					IL_05b9:
					if (b2 != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 46 : 59);
						break;
					}
					goto IL_05d9;
					IL_09ed:
					num = 10;
					break;
					IL_095c:
					num = 54;
					break;
				}
			}
		}
	}
}
