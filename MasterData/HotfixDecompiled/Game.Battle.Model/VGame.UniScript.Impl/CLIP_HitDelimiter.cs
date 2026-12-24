namespace VGame.UniScript.Impl
{
	[Name("单击分隔", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Description("用于单段时间轴内有多次攻击，且多次攻击中间可打断", "https://iwiki.woa.com/p/4017298874#%E5%8D%95%E5%87%BB%E5%88%86%E9%9A%94")]
	[Attachable(new System.Type[] { typeof(ActorActionTrack) })]
	[MemoryPackable(GenerateType.Object)]
	public class CLIP_HitDelimiter : EventClip, IMemoryPackable<CLIP_HitDelimiter>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class CLIP_HitDelimiterFormatter : MemoryPackFormatter<CLIP_HitDelimiter>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CLIP_HitDelimiter value)
			{
				CLIP_HitDelimiter.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref CLIP_HitDelimiter value)
			{
				CLIP_HitDelimiter.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("_length")]
		[MemoryPackOrder(3)]
		internal new FP _length = (EngineTime.fixedDeltaTime_Orignal) * ((FP)(2));

		[DevOnly]
		[fsSerializeAs("bde")]
		[MemoryPackOrder(2)]
		[MemoryPackInclude]
		public bool bDebug = (byte)(1) != 0;

		[DevOnly]
		[fsSerializeAs("bd")]
		[MemoryPackOrder(1)]
		[MemoryPackInclude]
		public bool bDebugResult;

		[fsSerializeAs("cg")]
		[MemoryPackOrder(0)]
		[MemoryPackInclude]
		public List<CancelInputGroup> cancelInputGroups = new List<CancelInputGroup>
		{
			new CancelInputGroup
			{
				time = (FP)(0),
				keyList = new List<CancelInput>
				{
					new CancelInput
					{
						key = (EInputKey)(200),
						randWeight = (FP)(1)
					}
				}
			}
		};

		[NonSerialized]
		public bool bNeedCancel_t;

		[NonSerialized]
		public FP targetTime = (FP)(0);

		[NonSerialized]
		public EInputKey targetKey;

		[NonSerialized]
		public bool bSetEvent;

		[NonSerialized]
		public List<EInputKey> inputKeyInfos = new List<EInputKey>();

		[NonSerialized]
		[fsHideInInspector]
		public bool bEnter;

		public override FP length
		{
			get
			{
				return TSMath.Max((_length), ((EngineTime.fixedDeltaTime_Orignal) * ((FP)(2))));
			}
			set
			{
				int num;
				if (TraceRt.On)
				{
					num = 0;
					goto IL_000b;
				}
				goto IL_005f;
				IL_005f:
				num = 2;
				goto IL_000b;
				IL_000b:
				FP fP = default;
				CLIP_HitDelimiter cLIP_HitDelimiter = default;
				while (true)
				{
					CLIP_HitDelimiter cLIP_HitDelimiter2;
					FP fP2;
					switch (num)
					{
					case 2:
						cLIP_HitDelimiter2 = this;
						fP2 = TSMath.Max((value), ((EngineTime.fixedDeltaTime_Orignal) * ((FP)(2))));
						if (TraceRt.On)
						{
							fP = fP2;
							cLIP_HitDelimiter = cLIP_HitDelimiter2;
							num = 1;
							continue;
						}
						goto IL_00c5;
					case 1:
						cLIP_HitDelimiter2 = cLIP_HitDelimiter;
						fP2 = __TraceHelpers.W_FP((fP), (13689220));
						goto IL_00c5;
					case 3:
						{
							cLIP_HitDelimiter._length = fP;
							return;
						}
						IL_00c5:
						fP = fP2;
						cLIP_HitDelimiter = cLIP_HitDelimiter2;
						num = 3;
						continue;
					}
					break;
				}
				int num2 = ExprUtility.Add((-665059486), (850332663));
				long serializedValue = value._serializedValue;
				TraceRt.E1((num2), ((int)(serializedValue ^ (serializedValue >> 32))));
				goto IL_005f;
			}
		}

		static CLIP_HitDelimiter()
		{
			CLIP_HitDelimiter.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2333_default;
			__obf_state_2333_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<CancelInputGroup>>)(new ListFormatter<CancelInputGroup>()));
				return;
			__obf_state_2333_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CLIP_HitDelimiter>)(new CLIP_HitDelimiterFormatter()));
				goto IL_0037;
			__obf_state_2333_4:
				if (!MemoryPackFormatterProvider.IsRegistered<CLIP_HitDelimiter[]>())
				{
					goto __obf_state_2333_0;
				}
				goto IL_0050;
			__obf_state_2333_3:
				if (!MemoryPackFormatterProvider.IsRegistered<List<CancelInputGroup>>())
				{
					goto __obf_state_2333_2;
				}
				return;
			__obf_state_2333_default:
				if (!MemoryPackFormatterProvider.IsRegistered<CLIP_HitDelimiter>())
				{
					goto __obf_state_2333_5;
				}
				goto IL_0037;
			__obf_state_2333_0:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<CLIP_HitDelimiter[]>)(new ArrayFormatter<CLIP_HitDelimiter>()));
					goto IL_0050;
				}
			IL_0037:
				goto __obf_state_2333_4;
			IL_0050:
				goto __obf_state_2333_3;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CLIP_HitDelimiter? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 9 : (11));
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._id, in value._startTime, in value._enable, in value.Once);
			writer.WriteString(value.fireEventName);
			writer.WriteString(value.Name);
			writer.WriteUnmanaged(in value._uid);
			ListFormatter.SerializePackable(ref writer, value.cancelInputGroups);
			if (!MemoryPackSerializer.release)
			{
				writer.WriteUnmanaged(in value.bDebugResult);
			}
			if (!MemoryPackSerializer.release)
			{
				writer.WriteUnmanaged(in value.bDebug);
			}
			writer.WriteUnmanaged(in value._length);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CLIP_HitDelimiter? value)
		{
			int num = 83;
			byte b = default;
			FP fP2 = default;
			bool flag2 = default;
			int id = default;
			FP fP = default;
			bool enable = default;
			bool once = default;
			string text = default;
			string text2 = default;
			int uid = default;
			List<CancelInputGroup> list = default;
			bool flag = default;
			byte b2 = default;
			int num2 = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				case 88:
					if ((1) <= b)
					{
						num = 81;
						break;
					}
					goto IL_0a61;
				case 42:
					num3 = 11;
					goto IL_0ff8;
				case 33:
					fP2 = value._length;
					goto IL_0f3d;
				case 97:
					value = new CLIP_HitDelimiter();
					num = ((!MemoryPackSerializer.release) ? 88 : 57);
					break;
				case 24:
					flag2 = (byte)(0) != 0;
					goto IL_0d33;
				case 58:
					id = value._id;
					fP = value._startTime;
					enable = value._enable;
					once = value.Once;
					text = value.fireEventName;
					text2 = value.Name;
					uid = value._uid;
					list = value.cancelInputGroups;
					num = (MemoryPackSerializer.release ? 38 : 68);
					break;
				case 47:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out uid);
					if (b != 7)
					{
						num = 48;
						break;
					}
					goto IL_0421;
				case 38:
					flag = value.bDebugResult;
					goto IL_0f18;
				case 35:
					value.cancelInputGroups = list;
					goto IL_0b04;
				case 74:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out once);
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 45;
						break;
					}
					goto IL_0421;
				case 29:
					flag = (byte)(0) != 0;
					goto IL_0a42;
				case 62:
					value.cancelInputGroups = list;
					goto IL_0fa3;
				case 44:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag2);
					goto IL_0494;
				case 61:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP2);
					goto IL_035d;
				case 64:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP);
					if (b != 2)
					{
						num = 89;
						break;
					}
					goto IL_0421;
				case 71:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 6)
					{
						num = 46;
						break;
					}
					goto IL_0421;
				case 69:
					value.Name = text2;
					goto IL_027b;
				case 87:
					value.bDebugResult = flag;
					goto IL_01d9;
				case 78:
					ListFormatter.DeserializePackable(ref reader, ref list);
					if (b == 8)
					{
						goto IL_0421;
					}
					if (!MemoryPackSerializer.release)
					{
						num = 94;
						break;
					}
					goto IL_0fc2;
				case 63:
					value._enable = enable;
					goto IL_08a0;
				case 79:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(CLIP_HitDelimiter)), ((b2)), ((b)));
					return;
				case 7:
					value = null;
					return;
				case 23:
					flag2 = value.bDebug;
					goto IL_0d33;
				case 28:
					if (3 <= b)
					{
						num = 63;
						break;
					}
					goto IL_08a0;
				case 76:
					value._enable = enable;
					goto IL_07a4;
				case 81:
					value._id = id;
					goto IL_0a61;
				case 89:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out enable);
					if (b != 3)
					{
						num = 80;
						break;
					}
					goto IL_0421;
				case 56:
					if (5 <= b)
					{
						num = 34;
						break;
					}
					goto IL_0e3e;
				case 50:
					id = value._id;
					fP = value._startTime;
					enable = value._enable;
					once = value.Once;
					text = value.fireEventName;
					text2 = value.Name;
					uid = value._uid;
					list = value.cancelInputGroups;
					num = (MemoryPackSerializer.release ? 85 : 84);
					break;
				case 85:
					flag = value.bDebugResult;
					goto IL_0b10;
				case 53:
					fP2 = value._length;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out id);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out enable);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out once);
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out uid);
					ListFormatter.DeserializePackable(ref reader, ref list);
					if (!MemoryPackSerializer.release)
					{
						num = 17;
						break;
					}
					goto IL_04f3;
				case 90:
					value._length = fP2;
					return;
				case 75:
					num = ((value != null) ? 50 : 93);
					break;
				case 49:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP2);
					_ = 9;
					goto IL_0421;
				case 21:
					if (9 <= b)
					{
						num = 12;
						break;
					}
					return;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 7;
						break;
					}
					if (!MemoryPackSerializer.release)
					{
						num = 42;
						break;
					}
					num3 = 9;
					goto IL_0ff8;
				case 25:
					if (4 <= b)
					{
						num = 95;
						break;
					}
					goto IL_0894;
				case 5:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 96;
						break;
					}
					goto IL_0f5a;
				case 40:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out enable);
					if (b != 3)
					{
						num = 74;
						break;
					}
					goto IL_0421;
				case 19:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out id);
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 64;
						break;
					}
					goto IL_0421;
				case 3:
					if (7 <= b)
					{
						num = 82;
						break;
					}
					goto IL_0efa;
				case 16:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 6)
					{
						num = 47;
						break;
					}
					goto IL_0421;
				case 10:
					if (6 <= b)
					{
						num = 32;
						break;
					}
					goto IL_0f7f;
				case 39:
					if (8 <= b)
					{
						num = 62;
						break;
					}
					goto IL_0fa3;
				case 17:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					goto IL_04f3;
				case 92:
					if (9 <= b)
					{
						num = 87;
						break;
					}
					goto IL_01d9;
				case 32:
					value.Name = text2;
					goto IL_0f7f;
				case 12:
					value._length = fP2;
					return;
				case 30:
					value._length = fP2;
					return;
				case 8:
					value.fireEventName = text;
					goto IL_0957;
				case 67:
					if (3 <= b)
					{
						num = 76;
						break;
					}
					goto IL_07a4;
				case 43:
					if (6 <= b)
					{
						num = 69;
						break;
					}
					goto IL_027b;
				case 82:
					value._uid = uid;
					goto IL_0efa;
				case 94:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					goto IL_0fc2;
				case 65:
					value._startTime = fP;
					goto IL_0cd4;
				case 27:
					if (ExprUtility.Multiply((-1698596379), (-1555418321)) <= b)
					{
						num = 90;
						break;
					}
					return;
				case 91:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag2);
					goto IL_0d0a;
				case 86:
					if (value != null)
					{
						goto IL_035d;
					}
					goto IL_0b54;
				case 45:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 5)
					{
						num = 71;
						break;
					}
					goto IL_0421;
				case 68:
					flag = (byte)(0) != 0;
					goto IL_0f18;
				case 41:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag2);
					goto IL_097d;
				case 73:
					value.bDebug = flag2;
					goto IL_0e32;
				case 4:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, FP, bool, bool>(out id, out fP, out enable, out once);
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out uid);
					list = ListFormatter.DeserializePackable<CancelInputGroup>(ref reader);
					num = ((!MemoryPackSerializer.release) ? 2 : 29);
					break;
				case 36:
					value._id = id;
					value._startTime = fP;
					value._enable = enable;
					value.Once = once;
					value.fireEventName = text;
					value.Name = text2;
					value._uid = uid;
					value.cancelInputGroups = list;
					if (MemoryPackSerializer.release)
					{
						num = 6;
						break;
					}
					goto IL_0de3;
				case 26:
					if (8 <= b)
					{
						num = 35;
						break;
					}
					goto IL_0b04;
				case 15:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP2);
					if (b != 11)
					{
					}
					goto IL_0421;
				case 37:
					if (b != 10)
					{
						num = 15;
						break;
					}
					goto IL_0421;
				case 80:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out once);
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 55;
						break;
					}
					goto IL_0421;
				case 77:
					flag2 = value.bDebug;
					goto IL_07cc;
				case 0:
					if (b == 9)
					{
						goto IL_0421;
					}
					if (!MemoryPackSerializer.release)
					{
						num = 44;
						break;
					}
					goto IL_0494;
				case 18:
					if (5 <= b)
					{
						num = 8;
						break;
					}
					goto IL_0957;
				case 54:
					if (7 <= b)
					{
						num = 31;
						break;
					}
					goto IL_0e1a;
				case 20:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP);
					if (b != 2)
					{
						num = 40;
						break;
					}
					goto IL_0421;
				case 11:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out id);
					if (b != (1))
					{
						num = 20;
						break;
					}
					goto IL_0421;
				case 70:
					if (10 <= b)
					{
						num = 73;
						break;
					}
					goto IL_0e32;
				case 93:
					id = ExprUtility.Multiply((-1691519837), (0));
					fP = default;
					enable = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					once = (byte)(0) != 0;
					text = null;
					text2 = null;
					uid = 0;
					list = null;
					flag = (byte)(0) != 0;
					flag2 = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					fP2 = default;
					goto IL_0f3d;
				case 14:
					flag2 = (byte)(0) != 0;
					goto IL_07cc;
				case 72:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP2);
					goto IL_0b54;
				case 84:
					flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					goto IL_0b10;
				case 46:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out uid);
					if (b != 7)
					{
						num = 78;
						break;
					}
					goto IL_0421;
				case 51:
					num = ((b > b2) ? 79 : 75);
					break;
				case 95:
					value.Once = once;
					goto IL_0894;
				case 31:
					value._uid = uid;
					goto IL_0e1a;
				case 48:
					ListFormatter.DeserializePackable(ref reader, ref list);
					if (b != 8)
					{
						num = 49;
						break;
					}
					goto IL_0421;
				case 66:
					value._id = id;
					goto IL_0b60;
				case 52:
					if (2 <= b)
					{
						num = 65;
						break;
					}
					goto IL_0cd4;
				case 57:
					if ((1) <= b)
					{
						num = 66;
						break;
					}
					goto IL_0b60;
				case 9:
					value._startTime = fP;
					goto IL_078c;
				case 55:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 5)
					{
						num = 16;
						break;
					}
					goto IL_0421;
				case 13:
					num = ((value == null) ? 4 : 58);
					break;
				case 59:
					value.bDebug = flag2;
					goto IL_0462;
				case 34:
					value.fireEventName = text;
					goto IL_0e3e;
				case 60:
					b2 = (byte)num2;
					num = ((b == b2) ? 13 : 51);
					break;
				case 96:
					value.Once = once;
					goto IL_0f5a;
				case 6:
					value.bDebugResult = flag;
					goto IL_0de3;
				case 22:
					flag2 = (byte)(0) != 0;
					goto IL_097d;
				case 1:
					if (2 <= b)
					{
						num = 9;
						break;
					}
					goto IL_078c;
				case 2:
					{
						((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
						goto IL_0a42;
					}
					IL_0b10:
					num = (MemoryPackSerializer.release ? 77 : 14);
					break;
					IL_0f18:
					num = ((!MemoryPackSerializer.release) ? 24 : 23);
					break;
					IL_078c:
					num = 28;
					break;
					IL_0f3d:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 19 : 11);
						break;
					}
					goto IL_0421;
					IL_0b60:
					num = 1;
					break;
					IL_0e3e:
					num = 43;
					break;
					IL_0ff8:
					num2 = num3;
					num = 60;
					break;
					IL_07a4:
					num = 25;
					break;
					IL_0e1a:
					num = 26;
					break;
					IL_07cc:
					num = 33;
					break;
					IL_08a0:
					num = 5;
					break;
					IL_0de3:
					if (MemoryPackSerializer.release)
					{
						num = 59;
						break;
					}
					goto IL_0462;
					IL_0462:
					num = 30;
					break;
					IL_0a61:
					num = 52;
					break;
					IL_0fc2:
					num = 0;
					break;
					IL_0e32:
					num = 27;
					break;
					IL_097d:
					num = 72;
					break;
					IL_0b54:
					num = 97;
					break;
					IL_01d9:
					num = 70;
					break;
					IL_0cd4:
					num = 67;
					break;
					IL_027b:
					num = 3;
					break;
					IL_0957:
					num = 10;
					break;
					IL_0f7f:
					num = 54;
					break;
					IL_0d33:
					num = 53;
					break;
					IL_0efa:
					num = 39;
					break;
					IL_035d:
					num = 36;
					break;
					IL_0494:
					num = 37;
					break;
					IL_0f5a:
					num = 18;
					break;
					IL_0894:
					num = 56;
					break;
					IL_0fa3:
					num = 92;
					break;
					IL_0a42:
					num = (MemoryPackSerializer.release ? 22 : 41);
					break;
					IL_0421:
					num = 86;
					break;
					IL_04f3:
					if (!MemoryPackSerializer.release)
					{
						num = 91;
						break;
					}
					goto IL_0d0a;
					IL_0b04:
					num = 21;
					break;
					IL_0d0a:
					num = 61;
					break;
				}
			}
		}
	}
}
