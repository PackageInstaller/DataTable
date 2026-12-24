namespace VGame.UniScript.Impl
{
	[Attachable(new System.Type[] { typeof(ActorActionTrack) })]
	[Game.Base.UniScript.CanvasCore.Design.Category("Root Motion")]
	[Name("Motion Warp", 0)]
	[MemoryPackable(GenerateType.Object)]
	[ExecuteInEdit]
	public class CLIP_MotionWarp : ActionClip, IResourceMapping, IMemoryPackable<CLIP_MotionWarp>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class CLIP_MotionWarpFormatter : MemoryPackFormatter<CLIP_MotionWarp>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CLIP_MotionWarp value)
			{
				CLIP_MotionWarp.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref CLIP_MotionWarp value)
			{
				CLIP_MotionWarp.Deserialize(ref reader, ref value);
			}
		}

		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<System.Type, bool> <>9__24_0;

			internal bool <GetConditionType>b__24_0(System.Type x)
			{
								goto __obf_state_2342_default;
				__obf_state_2342_2:
					return (x.IsInterface ? 1 : 0) == 0;
				__obf_state_2342_3:
					if (!x.IsAbstract)
					{
						goto __obf_state_2342_2;
					}
					goto IL_003c;
				__obf_state_2342_default:
					if (typeof(ConditionTask).IsAssignableFrom(x))
					{
						goto __obf_state_2342_3;
					}
					goto IL_003c;
				__obf_state_2342_0:
					{
						return (byte)(0) != 0;
					}
				IL_003c:
					goto __obf_state_2342_0;


			}
		}

		[fsSerializeAs("_length")]
		[MemoryPackOrder(0)]
		private FP _length = (FP)(-1530698754);

		[fsSerializeAs("bToLastAttker")]
		[MemoryPackOrder(-1)]
		public bool bToLastAttker;

		[fsSerializeAs("bToAgainstMidPoint")]
		[MemoryPackOrder(0)]
		public bool bToAgainstMidPoint;

		[fsSerializeAs("updateTargetPoint")]
		[MemoryPackOrder(1)]
		public bool updateTargetPoint = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;

		[fsSerializeAs("forceAlign")]
		[MemoryPackOrder(2)]
		public bool forceAlign;

		[fsSerializeAs("percentToEnemy")]
		[MemoryPackOrder(3)]
		public FP percentToEnemy = (FP)(1);

		[fsSerializeAs("offset")]
		[MemoryPackOrder(4)]
		public TSVector offset = new TSVector(0, 0, -1);

		[fsSerializeAs("warpCondition")]
		[MemoryPackOrder(5)]
		public ConditionTask warpCondition = new CT_CheckInDodge
		{
			Invert = ((byte)ExprUtility.Multiply((-1691519837), (0)) != 0),
			isEnemy = ((byte)(1) != 0),
			value = ((byte)(0) != 0)
		};

		[fsSerializeAs("followRootUnit")]
		[MemoryPackOrder(6)]
		public bool followRootUnit = (byte)(1) != 0;

		[fsSerializeAs("targetRootUnit")]
		[MemoryPackOrder(7)]
		public bool targetRootUnit;

		[fsSerializeAs("applyTargetOffset")]
		[MemoryPackOrder(8)]
		public bool applyTargetOffset = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;

		[fsSerializeAs("ignoreYAxis")]
		[MemoryPackOrder(9)]
		[fsHideInInspector]
		public bool ignoreYAxis;

		[NonSerialized]
		public CLIP_RootMotion rootMotionClip;

		[NonSerialized]
		public FP lastTime = FP.Zero;

		private TSVector targetCache = TSVector.zero;

		private bool inWarp;

		[NonSerialized]
		[fsHideInInspector]
		public bool bEnter;

		private static IEnumerable<System.Type> conditionTypeCache;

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
				num = 1;
				goto IL_0008;
				IL_0008:
				CLIP_MotionWarp cLIP_MotionWarp = default;
				FP fP = default;
				while (true)
				{
					CLIP_MotionWarp cLIP_MotionWarp2;
					FP fP2;
					switch (num)
					{
					case 0:
						cLIP_MotionWarp2 = cLIP_MotionWarp;
						fP2 = __TraceHelpers.W_FP((fP), (63027720));
						goto IL_0088;
					case 1:
						cLIP_MotionWarp2 = this;
						fP2 = value;
						if (TraceRt.On)
						{
							fP = fP2;
							cLIP_MotionWarp = cLIP_MotionWarp2;
							num = 0;
							continue;
						}
						goto IL_0088;
					case 3:
						{
							cLIP_MotionWarp._length = fP;
							return;
						}
						IL_0088:
						fP = fP2;
						cLIP_MotionWarp = cLIP_MotionWarp2;
						num = 3;
						continue;
					}
					break;
				}
				int num2 = 419209179;
				long serializedValue = value._serializedValue;
				TraceRt.E1((num2), ((int)(serializedValue ^ (serializedValue >> 32))));
				goto IL_0020;
			}
		}

		public override bool preSample => (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;

		public void GetOrCacheTarget(ref TSVector target)
		{
			int num;
			if (TraceRt.On)
			{
				num = 4;
				goto IL_0008;
			}
			goto IL_0088;
			IL_0088:
			num = 3;
			goto IL_0008;
			IL_0008:
			CLIP_MotionWarp cLIP_MotionWarp = default;
			int num2 = default;
			TSVector tSVector = default;
			CLIP_MotionWarp cLIP_MotionWarp2 = default;
			while (true)
			{
				CLIP_MotionWarp cLIP_MotionWarp3;
				int num3;
				CLIP_MotionWarp cLIP_MotionWarp4;
				TSVector tSVector2;
				switch (num)
				{
				case 2:
					num = ((!inWarp) ? 1 : 7);
					continue;
				case 0:
					cLIP_MotionWarp3 = cLIP_MotionWarp;
					num3 = TraceRt.WI((num2), (284632968));
					goto IL_0125;
				case 1:
					cLIP_MotionWarp4 = this;
					tSVector2 = target;
					if (TraceRt.On)
					{
						tSVector = tSVector2;
						cLIP_MotionWarp2 = cLIP_MotionWarp4;
						num = 5;
						continue;
					}
					goto IL_010a;
				case 5:
					cLIP_MotionWarp4 = cLIP_MotionWarp2;
					tSVector2 = __TraceHelpers.W_TSVector((tSVector), (503328463));
					goto IL_010a;
				case 3:
					if (updateTargetPoint)
					{
						return;
					}
					num = 2;
					continue;
				case 8:
					cLIP_MotionWarp2.targetCache = tSVector;
					cLIP_MotionWarp3 = this;
					num3 = 1;
					if (TraceRt.On)
					{
						num2 = num3;
						cLIP_MotionWarp = cLIP_MotionWarp3;
						num = 0;
						continue;
					}
					goto IL_0125;
				case 6:
					cLIP_MotionWarp.inWarp = (byte)num2 != 0;
					return;
				case 7:
					{
						target = targetCache;
						return;
					}
					IL_0125:
					num2 = num3;
					cLIP_MotionWarp = cLIP_MotionWarp3;
					num = 6;
					continue;
					IL_010a:
					tSVector = tSVector2;
					cLIP_MotionWarp2 = cLIP_MotionWarp4;
					num = 8;
					continue;
				}
				break;
			}
			TraceRt.E0((206714220));
			goto IL_0088;
		}

		private IEnumerable<System.Type> GetConditionType()
		{
			int num;
			if (TraceRt.On)
			{
				num = 4;
				goto IL_0008;
			}
			goto IL_0030;
			IL_0030:
			num = 0;
			goto IL_0008;
			IL_0008:
			IEnumerable<System.Type> result = default;
			IEnumerable<System.Type> enumerable5 = default;
			IEnumerable<System.Type> enumerable4 = default;
			System.Type[] array2 = default;
			Func<System.Type, bool> func2 = default;
			while (true)
			{
				IEnumerable<System.Type> enumerable;
				IEnumerable<System.Type> enumerable2;
				IEnumerable<System.Type> enumerable3;
				System.Type[] array;
				Func<System.Type, bool> func;
				switch (num)
				{
				case 0:
					enumerable = conditionTypeCache;
					if (enumerable == null)
					{
						result = enumerable;
						num = 2;
						continue;
					}
					goto IL_012a;
				case 1:
					enumerable2 = enumerable5;
					enumerable3 = enumerable4;
					TraceRt.WO((enumerable3), (295821292));
					goto IL_011b;
				case 6:
					enumerable = enumerable5;
					conditionTypeCache = enumerable4;
					goto IL_012a;
				case 7:
					enumerable2 = ((IEnumerable<System.Type>)(array2)).Where((Func<System.Type, bool>)(func2));
					enumerable3 = enumerable2;
					if (TraceRt.On)
					{
						enumerable4 = enumerable3;
						enumerable5 = enumerable2;
						num = 1;
						continue;
					}
					goto IL_011b;
				case 2:
					array = typeof(ConditionTask).Assembly.GetTypes();
					func = <>c.<>9__24_0;
					if (func == null)
					{
						func2 = func;
						array2 = array;
						num = 5;
						continue;
					}
					goto IL_00ff;
				case 5:
					array = array2;
					func = (<>c.<>9__24_0 = (System.Type x) =>
					{
												goto __obf_state_2343_default;
						__obf_state_2343_2:
							return (x.IsInterface ? 1 : 0) == 0;
						__obf_state_2343_3:
							if (!x.IsAbstract)
							{
								goto __obf_state_2343_2;
							}
							goto IL_003c;
						__obf_state_2343_default:
							if (typeof(ConditionTask).IsAssignableFrom(x))
							{
								goto __obf_state_2343_3;
							}
							goto IL_003c;
						__obf_state_2343_0:
							{
								return (byte)(0) != 0;
							}
						IL_003c:
							goto __obf_state_2343_0;


					});
					goto IL_00ff;
				case 3:
					{
						return result;
					}
					IL_00ff:
					func2 = func;
					array2 = array;
					num = 7;
					continue;
					IL_012a:
					result = enumerable;
					num = 3;
					continue;
					IL_011b:
					enumerable4 = enumerable3;
					enumerable5 = enumerable2;
					num = 6;
					continue;
				}
				break;
			}
			TraceRt.E0((9861273));
			goto IL_0030;
		}

		static CLIP_MotionWarp()
		{
			CLIP_MotionWarp.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2344_default;
			__obf_state_2344_1:
				if (!MemoryPackFormatterProvider.IsRegistered<CLIP_MotionWarp[]>())
				{
					goto __obf_state_2344_2;
				}
				return;
			__obf_state_2344_default:
				if (!MemoryPackFormatterProvider.IsRegistered<CLIP_MotionWarp>())
				{
					goto __obf_state_2344_0;
				}
				goto IL_001e;
			__obf_state_2344_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CLIP_MotionWarp>)(new CLIP_MotionWarpFormatter()));
				goto IL_001e;
			__obf_state_2344_2:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<CLIP_MotionWarp[]>)(new ArrayFormatter<CLIP_MotionWarp>()));
					return;
				}
			IL_001e:
				goto __obf_state_2344_1;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CLIP_MotionWarp? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 16 : 16);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._id, in value._startTime, in value._enable, in value._uid, in value.bToLastAttker, in value._length, in value.bToAgainstMidPoint, in value.updateTargetPoint, in value.forceAlign, in value.percentToEnemy, in value.offset);
			writer.WriteValue(in value.warpCondition);
			writer.WriteUnmanaged(in value.followRootUnit, in value.targetRootUnit, in value.applyTargetOffset, in value.ignoreYAxis);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CLIP_MotionWarp? value)
		{
			int num = 22;
			bool flag4 = default;
			bool flag6 = default;
			byte b = default;
			bool enable = default;
			bool flag7 = default;
			TSVector tSVector = default;
			bool flag5 = default;
			bool flag8 = default;
			int id = default;
			FP fP = default;
			int uid = default;
			FP fP2 = default;
			bool flag2 = default;
			FP fP3 = default;
			ConditionTask conditionTask = default;
			bool flag3 = default;
			bool flag = default;
			int num2 = default;
			byte b2 = default;
			while (true)
			{
				switch (num)
				{
				case 36:
					value.bToAgainstMidPoint = flag4;
					goto IL_1043;
				case 12:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag6);
					if (b != 8)
					{
						num = 31;
						break;
					}
					goto IL_0473;
				case 1:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 91;
						break;
					}
					goto IL_04fd;
				case 59:
					value._enable = enable;
					goto IL_045b;
				case 4:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag7);
					if (b != ExprUtility.Add((1343776737), (-1343776723)))
					{
						num = 39;
						break;
					}
					goto IL_0473;
				case 33:
					value = new CLIP_MotionWarp();
					num = ((!MemoryPackSerializer.release) ? 1 : 2);
					break;
				case 89:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<TSVector>(out tSVector);
					if (b != ExprUtility.Multiply((-1698596379), (-1555418321)))
					{
						num = 14;
						break;
					}
					goto IL_0473;
				case 73:
					value.bToLastAttker = flag5;
					goto IL_0f82;
				case 83:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag8);
					if (b != 16)
					{
					}
					goto IL_0473;
				case 11:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out id);
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 13;
						break;
					}
					goto IL_0473;
				case 46:
					id = ExprUtility.Multiply((-1691519837), (0));
					fP = default;
					enable = (byte)(0) != 0;
					uid = 0;
					flag5 = (byte)(0) != 0;
					fP2 = default;
					flag4 = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					flag6 = (byte)(0) != 0;
					flag2 = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					fP3 = default;
					tSVector = default;
					conditionTask = null;
					flag3 = (byte)(0) != 0;
					flag7 = (byte)(0) != 0;
					flag = (byte)(0) != 0;
					flag8 = (byte)(0) != 0;
					goto IL_09d8;
				case 107:
					value._uid = uid;
					goto IL_0617;
				case 90:
					if ((0x7FE0CA88 ^ 2145438343) <= b)
					{
						num = 92;
						break;
					}
					goto IL_05e8;
				case 66:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag8);
					_ = 16;
					goto IL_0473;
				case 84:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag4);
					if (b != 7)
					{
						num = 12;
						break;
					}
					goto IL_0473;
				case 7:
					if (7 <= b)
					{
						num = 36;
						break;
					}
					goto IL_1043;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num2 = ((!MemoryPackSerializer.release) ? 16 : 16);
						num = 106;
					}
					else
					{
						num = 57;
					}
					break;
				case 60:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag6);
					if (b != 8)
					{
						num = 49;
						break;
					}
					goto IL_0473;
				case 99:
					value.offset = tSVector;
					goto IL_02dc;
				case 77:
					value.bToLastAttker = flag5;
					goto IL_11a3;
				case 27:
					if (ExprUtility.Add((1343776737), (-1343776723)) <= b)
					{
						num = 109;
						break;
					}
					goto IL_1178;
				case 30:
					if (16 <= b)
					{
						num = 75;
						break;
					}
					return;
				case 37:
					if (5 <= b)
					{
						num = 73;
						break;
					}
					goto IL_0f82;
				case 47:
					if (4 <= b)
					{
						num = 107;
						break;
					}
					goto IL_0617;
				case 98:
					if (7 <= b)
					{
						num = 85;
						break;
					}
					goto IL_0414;
				case 43:
					value.percentToEnemy = fP3;
					goto IL_04a5;
				case 79:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out uid);
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 32;
						break;
					}
					goto IL_0473;
				case 103:
					value._uid = uid;
					goto IL_114a;
				case 64:
					value.ignoreYAxis = flag8;
					return;
				case 96:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out id);
					if (b != (1))
					{
						num = 29;
						break;
					}
					goto IL_0473;
				case 92:
					value.applyTargetOffset = flag;
					goto IL_05e8;
				case 91:
					value._id = id;
					goto IL_04fd;
				case 9:
					if (9 <= b)
					{
						num = 16;
						break;
					}
					goto IL_0cbc;
				case 32:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag5);
					if (b != 5)
					{
						num = 78;
						break;
					}
					goto IL_0473;
				case 48:
					value.applyTargetOffset = flag;
					goto IL_062f;
				case 6:
					if (13 <= b)
					{
						num = 88;
						break;
					}
					goto IL_056d;
				case 53:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out uid);
					if (b != 4)
					{
						num = 23;
						break;
					}
					goto IL_0473;
				case 88:
					value.followRootUnit = flag3;
					goto IL_056d;
				case 87:
					if (16 <= b)
					{
						num = 64;
						break;
					}
					return;
				case 28:
					num = ((value != null) ? 18 : 46);
					break;
				case 0:
					value.updateTargetPoint = flag6;
					goto IL_0f66;
				case 49:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag2);
					if (b != 9)
					{
						num = 100;
						break;
					}
					goto IL_0473;
				case 5:
					value._length = fP2;
					goto IL_1378;
				case 75:
					value.ignoreYAxis = flag8;
					return;
				case 56:
					if ((12) <= b)
					{
						num = 54;
						break;
					}
					goto IL_0e9e;
				case 29:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP);
					if (b != 2)
					{
						num = 67;
						break;
					}
					goto IL_0473;
				case 61:
					value._enable = enable;
					goto IL_0771;
				case 54:
					value.warpCondition = conditionTask;
					goto IL_0e9e;
				case 57:
					value = null;
					return;
				case 42:
					if (13 <= b)
					{
						num = 50;
						break;
					}
					goto IL_0ee0;
				case 65:
					value.updateTargetPoint = flag6;
					goto IL_06be;
				case 67:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out enable);
					if (b != 3)
					{
						num = 53;
						break;
					}
					goto IL_0473;
				case 13:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP);
					if (b != 2)
					{
						num = 25;
						break;
					}
					goto IL_0473;
				case 58:
					if (14 <= b)
					{
						num = 74;
						break;
					}
					goto IL_10aa;
				case 14:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref conditionTask);
					if (b != ExprUtility.Xor((-2121671537), (-2121671549)))
					{
						num = 38;
						break;
					}
					goto IL_0473;
				case 86:
					value._id = id;
					value._startTime = fP;
					value._enable = enable;
					value._uid = uid;
					value.bToLastAttker = flag5;
					value._length = fP2;
					value.bToAgainstMidPoint = flag4;
					value.updateTargetPoint = flag6;
					value.forceAlign = flag2;
					value.percentToEnemy = fP3;
					value.offset = tSVector;
					value.warpCondition = conditionTask;
					value.followRootUnit = flag3;
					value.targetRootUnit = flag7;
					value.applyTargetOffset = flag;
					value.ignoreYAxis = flag8;
					return;
				case 40:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, FP, bool, int, bool, FP, bool, bool, bool, FP, TSVector>(out id, out fP, out enable, out uid, out flag5, out fP2, out flag4, out flag6, out flag2, out id0, out id1);
					conditionTask = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<ConditionTask>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, bool, bool, bool>(out flag3, out flag7, out flag, out flag8);
					goto IL_08d2;
				case 76:
					value._length = fP2;
					goto IL_110b;
				case 78:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP2);
					if (b != 6)
					{
						num = 84;
						break;
					}
					goto IL_0473;
				case 70:
					if (value != null)
					{
						goto IL_0595;
					}
					goto IL_08d2;
				case 71:
					id = value._id;
					fP = value._startTime;
					enable = value._enable;
					uid = value._uid;
					flag5 = value.bToLastAttker;
					fP2 = value._length;
					flag4 = value.bToAgainstMidPoint;
					flag6 = value.updateTargetPoint;
					flag2 = value.forceAlign;
					fP3 = value.percentToEnemy;
					tSVector = value.offset;
					conditionTask = value.warpCondition;
					flag3 = value.followRootUnit;
					flag7 = value.targetRootUnit;
					flag = value.applyTargetOffset;
					flag8 = value.ignoreYAxis;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out id);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out enable);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out uid);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag5);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP2);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag4);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag6);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag2);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP3);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<TSVector>(out tSVector);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref conditionTask);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag3);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag7);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag8);
					goto IL_0595;
				case 44:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag7);
					if (b != 14)
					{
						num = 93;
						break;
					}
					goto IL_0473;
				case 35:
					if (3 <= b)
					{
						num = 61;
						break;
					}
					goto IL_0771;
				case 24:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(CLIP_MotionWarp)), ((b2)), ((b)));
					return;
				case 100:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP3);
					if (b != 10)
					{
						num = 68;
						break;
					}
					goto IL_0473;
				case 94:
					if (8 <= b)
					{
						num = 65;
						break;
					}
					goto IL_06be;
				case 19:
					if (9 <= b)
					{
						num = 3;
						break;
					}
					goto IL_10ef;
				case 104:
					value._startTime = fP;
					goto IL_0ae9;
				case 102:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP3);
					if (b != 10)
					{
						num = 89;
						break;
					}
					goto IL_0473;
				case 62:
					value.offset = tSVector;
					goto IL_0420;
				case 45:
					value.warpCondition = conditionTask;
					goto IL_0dbb;
				case 106:
					b2 = (byte)num2;
					num = ((b != b2) ? 15 : 34);
					break;
				case 55:
					if (5 <= b)
					{
						num = 77;
						break;
					}
					goto IL_11a3;
				case 38:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag3);
					if (b != 13)
					{
						num = 44;
						break;
					}
					goto IL_0473;
				case 41:
					if (ExprUtility.Multiply((-1698596379), (-1555418321)) <= b)
					{
						num = 99;
						break;
					}
					goto IL_02dc;
				case 25:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out enable);
					if (b != 3)
					{
						num = 79;
						break;
					}
					goto IL_0473;
				case 51:
					if (11 <= b)
					{
						num = 62;
						break;
					}
					goto IL_0420;
				case 34:
					num = ((value != null) ? 71 : 40);
					break;
				case 21:
					if (2 <= b)
					{
						num = 72;
						break;
					}
					goto IL_0acf;
				case 74:
					value.targetRootUnit = flag7;
					goto IL_10aa;
				case 3:
					value.forceAlign = flag2;
					goto IL_10ef;
				case 10:
					if (8 <= b)
					{
						num = 0;
						break;
					}
					goto IL_0f66;
				case 69:
					if ((0x7FE0CA88 ^ 2145438343) <= b)
					{
						num = 48;
						break;
					}
					goto IL_062f;
				case 95:
					value._id = id;
					goto IL_0499;
				case 85:
					value.bToAgainstMidPoint = flag4;
					goto IL_0414;
				case 63:
					if (3 <= b)
					{
						num = 59;
						break;
					}
					goto IL_045b;
				case 93:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					if (b != ExprUtility.Xor((2145438344), (2145438343)))
					{
						num = 83;
						break;
					}
					goto IL_0473;
				case 108:
					if (6 <= b)
					{
						num = 76;
						break;
					}
					goto IL_110b;
				case 68:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<TSVector>(out tSVector);
					if (b != 11)
					{
						num = 97;
						break;
					}
					goto IL_0473;
				case 109:
					value.targetRootUnit = flag7;
					goto IL_1178;
				case 101:
					value.percentToEnemy = fP3;
					goto IL_0af5;
				case 15:
					num = ((b > b2) ? 24 : 28);
					break;
				case 2:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 95;
						break;
					}
					goto IL_0499;
				case 23:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag5);
					if (b != 5)
					{
						num = 81;
						break;
					}
					goto IL_0473;
				case 8:
					if (2 <= b)
					{
						num = 104;
						break;
					}
					goto IL_0ae9;
				case 105:
					if (6 <= b)
					{
						num = 5;
						break;
					}
					goto IL_1378;
				case 52:
					if ((12) <= b)
					{
						num = 45;
						break;
					}
					goto IL_0dbb;
				case 80:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag3);
					if (b != 13)
					{
						num = 4;
						break;
					}
					goto IL_0473;
				case 20:
					if (10 <= b)
					{
						num = 101;
						break;
					}
					goto IL_0af5;
				case 26:
					if (4 <= b)
					{
						num = 103;
						break;
					}
					goto IL_114a;
				case 97:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref conditionTask);
					if (b != (12))
					{
						num = 80;
						break;
					}
					goto IL_0473;
				case 18:
					id = value._id;
					fP = value._startTime;
					enable = value._enable;
					uid = value._uid;
					flag5 = value.bToLastAttker;
					fP2 = value._length;
					flag4 = value.bToAgainstMidPoint;
					flag6 = value.updateTargetPoint;
					flag2 = value.forceAlign;
					fP3 = value.percentToEnemy;
					tSVector = value.offset;
					conditionTask = value.warpCondition;
					flag3 = value.followRootUnit;
					flag7 = value.targetRootUnit;
					flag = value.applyTargetOffset;
					flag8 = value.ignoreYAxis;
					goto IL_09d8;
				case 31:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag2);
					if (b != 9)
					{
						num = 102;
						break;
					}
					goto IL_0473;
				case 81:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP2);
					if (b != 6)
					{
						num = 17;
						break;
					}
					goto IL_0473;
				case 17:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag4);
					if (b != 7)
					{
						num = 60;
						break;
					}
					goto IL_0473;
				case 72:
					value._startTime = fP;
					goto IL_0acf;
				case 50:
					value.followRootUnit = flag3;
					goto IL_0ee0;
				case 16:
					value.forceAlign = flag2;
					goto IL_0cbc;
				case 82:
					if (10 <= b)
					{
						num = 43;
						break;
					}
					goto IL_04a5;
				case 39:
					{
						((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
						if (b != ExprUtility.Xor((2145438344), (2145438343)))
						{
							num = 66;
							break;
						}
						goto IL_0473;
					}
					IL_056d:
					num = 27;
					break;
					IL_062f:
					num = 30;
					break;
					IL_0617:
					num = 37;
					break;
					IL_0cbc:
					num = 82;
					break;
					IL_09d8:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 11 : 96);
						break;
					}
					goto IL_0473;
					IL_114a:
					num = 55;
					break;
					IL_0af5:
					num = 51;
					break;
					IL_04a5:
					num = 41;
					break;
					IL_0499:
					num = 21;
					break;
					IL_045b:
					num = 26;
					break;
					IL_0414:
					num = 10;
					break;
					IL_0acf:
					num = 63;
					break;
					IL_1178:
					num = 69;
					break;
					IL_0dbb:
					num = 42;
					break;
					IL_0420:
					num = 52;
					break;
					IL_11a3:
					num = 108;
					break;
					IL_0ae9:
					num = 35;
					break;
					IL_10ef:
					num = 20;
					break;
					IL_02dc:
					num = 56;
					break;
					IL_0595:
					num = 86;
					break;
					IL_0f82:
					num = 105;
					break;
					IL_110b:
					num = 98;
					break;
					IL_08d2:
					num = 33;
					break;
					IL_10aa:
					num = 90;
					break;
					IL_04fd:
					num = 8;
					break;
					IL_06be:
					num = 19;
					break;
					IL_0ee0:
					num = 58;
					break;
					IL_0771:
					num = 47;
					break;
					IL_1043:
					num = 94;
					break;
					IL_0e9e:
					num = 6;
					break;
					IL_1378:
					num = 7;
					break;
					IL_0f66:
					num = 9;
					break;
					IL_0473:
					num = 70;
					break;
					IL_05e8:
					num = 87;
					break;
				}
			}
		}
	}
}
