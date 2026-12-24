namespace VGame.Battle.Model
{
	[Serializable]
	[MemoryPackable(GenerateType.Object)]
	public class MotionWarpingData : IfsSerializationCallbackReceiver, IMemoryPackable<MotionWarpingData>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class MotionWarpingDataFormatter : MemoryPackFormatter<MotionWarpingData>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref MotionWarpingData value)
			{
				MotionWarpingData.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref MotionWarpingData value)
			{
				MotionWarpingData.Deserialize(ref reader, ref value);
			}
		}

		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<System.Type, bool> <>9__20_0;

			internal bool <GetConditionType>b__20_0(System.Type x)
			{
				return typeof(ConditionTask).IsAssignableFrom(x);
			}
		}

		[fsHideInInspector]
		[fsSerializeAs("startTime")]
		[MemoryPackOrder(0)]
		public FP startTime = (FP)(0);

		[fsHideInInspector]
		[fsSerializeAs("endTime")]
		[MemoryPackOrder(1)]
		public FP endTime = FP.MaxValue;

		[fsSerializeAs("utp")]
		[MemoryPackOrder(2)]
		public bool updateTargetPoint = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;

		[fsSerializeAs("fa")]
		[MemoryPackOrder(3)]
		public bool forceAlign;

		[NonSerialized]
		private FP _percentToEnemy = (FP)(1);

		[fsHideInInspector]
		[fsSerializeAs("percentToEnemy")]
		[MemoryPackOrder(4)]
		public FP percentToEnemy = (FP)(1);

		[fsSerializeAs("offset")]
		[MemoryPackOrder(5)]
		public TSVector offset = new TSVector(0, 0, -1);

		[fsSerializeAs("wrapCondition")]
		[MemoryPackOrder(6)]
		public ConditionTask wrapCondition = new CT_CheckInDodge
		{
			Invert = ((byte)ExprUtility.Multiply((-1691519837), (0)) != 0),
			isEnemy = ((byte)(1) != 0),
			value = ((byte)(0) != 0)
		};

		[NonSerialized]
		private bool inWrap;

		[NonSerialized]
		private TSVector targetCache = TSVector.zero;

		private static IEnumerable<System.Type> conditionType;

		public FP Length => (endTime) - (startTime);

		public int TotalFrame => TSMath.RoundToInt(((((MotionWarpingData)(this)).Length) / (EngineTime.fixedDeltaTime_Orignal)));

		public void GetOrCacheTarget(ref TSVector target)
		{
			int num;
			if (TraceRt.On)
			{
				num = 7;
				goto IL_000b;
			}
			goto IL_0070;
			IL_0070:
			num = 5;
			goto IL_000b;
			IL_000b:
			MotionWarpingData motionWarpingData4 = default;
			TSVector tSVector2 = default;
			int num2 = default;
			MotionWarpingData motionWarpingData = default;
			while (true)
			{
				MotionWarpingData motionWarpingData2;
				int num3;
				MotionWarpingData motionWarpingData3;
				TSVector tSVector;
				switch (num)
				{
				case 0:
					motionWarpingData4.targetCache = tSVector2;
					motionWarpingData2 = this;
					num3 = 1;
					if (TraceRt.On)
					{
						num2 = num3;
						motionWarpingData = motionWarpingData2;
						num = 4;
						continue;
					}
					goto IL_013a;
				case 5:
					if (updateTargetPoint)
					{
						return;
					}
					num = 1;
					continue;
				case 3:
					motionWarpingData3 = motionWarpingData4;
					tSVector = __TraceHelpers.W_TSVector((tSVector2), (ExprUtility.Add((1028297044), (-759744889))));
					goto IL_011f;
				case 8:
					motionWarpingData3 = this;
					tSVector = target;
					if (TraceRt.On)
					{
						tSVector2 = tSVector;
						motionWarpingData4 = motionWarpingData3;
						num = 3;
						continue;
					}
					goto IL_011f;
				case 6:
					motionWarpingData.inWrap = (byte)num2 != 0;
					return;
				case 4:
					motionWarpingData2 = motionWarpingData;
					num3 = TraceRt.WI((num2), (90095958));
					goto IL_013a;
				case 1:
					num = ((!inWrap) ? 8 : 2);
					continue;
				case 2:
					{
						target = targetCache;
						return;
					}
					IL_013a:
					num2 = num3;
					motionWarpingData = motionWarpingData2;
					num = 6;
					continue;
					IL_011f:
					tSVector2 = tSVector;
					motionWarpingData4 = motionWarpingData3;
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E0((74438757));
			goto IL_0070;
		}

		public void InitWrap(Entity self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_0030;
			IL_0030:
			num = 0;
			goto IL_0008;
			IL_0008:
			MotionWarpingData motionWarpingData3 = default;
			TSVector tSVector = default;
			ConditionTask conditionTask = default;
			MotionWarpingData motionWarpingData2 = default;
			int num3 = default;
			while (true)
			{
				MotionWarpingData motionWarpingData4;
				TSVector tSVector2;
				MotionWarpingData motionWarpingData;
				int num2;
				switch (num)
				{
				case 4:
				{
					motionWarpingData3.targetCache = tSVector;
					ConditionTask conditionTask2 = wrapCondition;
					if (conditionTask2 == null)
					{
						conditionTask = conditionTask2;
						num = 5;
					}
					else
					{
						conditionTask = conditionTask2;
						num = 3;
					}
					continue;
				}
				case 5:
					return;
				case 6:
					motionWarpingData2.inWrap = (byte)num3 != 0;
					motionWarpingData4 = this;
					tSVector2 = TSVector.zero;
					if (TraceRt.On)
					{
						tSVector = tSVector2;
						motionWarpingData3 = motionWarpingData4;
						num = 1;
						continue;
					}
					goto IL_0116;
				case 1:
					motionWarpingData4 = motionWarpingData3;
					tSVector2 = __TraceHelpers.W_TSVector((tSVector), (ExprUtility.Add((1299643642), (-853185513))));
					goto IL_0116;
				case 0:
					motionWarpingData = this;
					num2 = 0;
					if (TraceRt.On)
					{
						num3 = num2;
						motionWarpingData2 = motionWarpingData;
						num = 7;
						continue;
					}
					goto IL_00fb;
				case 7:
					motionWarpingData = motionWarpingData2;
					num2 = TraceRt.WI((num3), (169432740));
					goto IL_00fb;
				case 3:
					{
						((ConditionTask)(conditionTask)).Enable((IUniAgent)(self as IUniAgent), (IBlackboard)(((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(wrapCondition)).ownerSystemBlackboard));
						return;
					}
					IL_0116:
					tSVector = tSVector2;
					motionWarpingData3 = motionWarpingData4;
					num = 4;
					continue;
					IL_00fb:
					num3 = num2;
					motionWarpingData2 = motionWarpingData;
					num = 6;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Xor((1640182363), (1968532099))));
			goto IL_0030;
		}

		public bool CheckWrapResult(Entity self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0020;
			IL_0020:
			num = 3;
			goto IL_0008;
			IL_0008:
			ConditionTask conditionTask = default;
			while (true)
			{
				switch (num)
				{
				case 3:
				{
					ConditionTask conditionTask2 = wrapCondition;
					if (conditionTask2 == null)
					{
						conditionTask = conditionTask2;
						num = 2;
					}
					else
					{
						conditionTask = conditionTask2;
						num = 1;
					}
					continue;
				}
				case 2:
					return (byte)(1) != 0;
				case 1:
					return ((ConditionTask)(conditionTask)).Check((IUniAgent)(self as IUniAgent), (IBlackboard)(((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(wrapCondition)).ownerSystemBlackboard));
				}
				break;
			}
			TraceRt.E0((398312657));
			goto IL_0020;
		}

		[MemoryPackOnSerializing]
		public void OnBeforeSerialize()
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_0008;
			}
			goto IL_006c;
			IL_006c:
			num = 0;
			goto IL_0008;
			IL_0008:
			FP fP = default;
			MotionWarpingData motionWarpingData = default;
			while (true)
			{
				MotionWarpingData motionWarpingData2;
				FP fP2;
				switch (num)
				{
				case 0:
					motionWarpingData2 = this;
					fP2 = _percentToEnemy;
					if (TraceRt.On)
					{
						fP = fP2;
						motionWarpingData = motionWarpingData2;
						num = 1;
						continue;
					}
					goto IL_007e;
				case 1:
					motionWarpingData2 = motionWarpingData;
					fP2 = __TraceHelpers.W_FP((fP), (188216998));
					goto IL_007e;
				case 2:
					{
						motionWarpingData.percentToEnemy = fP;
						return;
					}
					IL_007e:
					fP = fP2;
					motionWarpingData = motionWarpingData2;
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E0((0x4B64EBF ^ 336459043));
			goto IL_006c;
		}

		[MemoryPackOnDeserialized]
		public void OnAfterDeserialize()
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_0008;
			}
			goto IL_004a;
			IL_004a:
			num = 0;
			goto IL_0008;
			IL_0008:
			FP fP = default;
			MotionWarpingData motionWarpingData = default;
			while (true)
			{
				MotionWarpingData motionWarpingData2;
				FP fP2;
				switch (num)
				{
				case 0:
					motionWarpingData2 = this;
					fP2 = percentToEnemy;
					if (TraceRt.On)
					{
						fP = fP2;
						motionWarpingData = motionWarpingData2;
						num = 2;
						continue;
					}
					goto IL_007e;
				case 2:
					motionWarpingData2 = motionWarpingData;
					fP2 = __TraceHelpers.W_FP((fP), (509004874));
					goto IL_007e;
				case 1:
					{
						motionWarpingData._percentToEnemy = fP;
						return;
					}
					IL_007e:
					fP = fP2;
					motionWarpingData = motionWarpingData2;
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((380771342));
			goto IL_004a;
		}

		private IEnumerable<System.Type> GetConditionType()
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_000b;
			}
			goto IL_00be;
			IL_00be:
			num = 4;
			goto IL_000b;
			IL_000b:
			Func<System.Type, bool> func2 = default;
			System.Type[] array2 = default;
			IEnumerable<System.Type> enumerable5 = default;
			IEnumerable<System.Type> enumerable4 = default;
			IEnumerable<System.Type> result = default;
			while (true)
			{
				System.Type[] array;
				Func<System.Type, bool> func;
				IEnumerable<System.Type> enumerable2;
				IEnumerable<System.Type> enumerable3;
				IEnumerable<System.Type> enumerable;
				switch (num)
				{
				case 5:
					array = typeof(ConditionTask).Assembly.GetTypes();
					func = <>c.<>9__20_0;
					if (func == null)
					{
						func2 = func;
						array2 = array;
						num = 7;
						continue;
					}
					goto IL_0117;
				case 6:
					enumerable2 = enumerable5;
					enumerable3 = enumerable4;
					TraceRt.WO((enumerable3), (152005339));
					goto IL_0133;
				case 7:
					array = array2;
					func = (<>c.<>9__20_0 = (System.Type x) => typeof(ConditionTask).IsAssignableFrom(x));
					goto IL_0117;
				case 1:
					enumerable = enumerable5;
					conditionType = enumerable4;
					goto IL_0142;
				case 2:
					enumerable2 = ((IEnumerable<System.Type>)(array2)).Where((Func<System.Type, bool>)(func2));
					enumerable3 = enumerable2;
					if (TraceRt.On)
					{
						enumerable4 = enumerable3;
						enumerable5 = enumerable2;
						num = 6;
						continue;
					}
					goto IL_0133;
				case 4:
					enumerable = conditionType;
					if (enumerable == null)
					{
						result = enumerable;
						num = 5;
						continue;
					}
					goto IL_0142;
				case 3:
					{
						return result;
					}
					IL_0117:
					func2 = func;
					array2 = array;
					num = 2;
					continue;
					IL_0142:
					result = enumerable;
					num = 3;
					continue;
					IL_0133:
					enumerable4 = enumerable3;
					enumerable5 = enumerable2;
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Multiply((262391391), (1650536004))));
			goto IL_00be;
		}

		static MotionWarpingData()
		{
			MotionWarpingData.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2444_default;
			__obf_state_2444_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<MotionWarpingData[]>)(new ArrayFormatter<MotionWarpingData>()));
				return;
			__obf_state_2444_default:
				if (!MemoryPackFormatterProvider.IsRegistered<MotionWarpingData>())
				{
					goto __obf_state_2444_1;
				}
				goto IL_005c;
			__obf_state_2444_2:
				if (!MemoryPackFormatterProvider.IsRegistered<MotionWarpingData[]>())
				{
					goto __obf_state_2444_3;
				}
				return;
			__obf_state_2444_1:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<MotionWarpingData>)(new MotionWarpingDataFormatter()));
					goto IL_005c;
				}
			IL_005c:
				goto __obf_state_2444_2;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref MotionWarpingData? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			MotionWarpingData? obj = value;
			if (obj != null)
			{
				((MotionWarpingData)(obj)).OnBeforeSerialize();
			}
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 7 : 7);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value.startTime, in value.endTime, in value.updateTargetPoint, in value.forceAlign, in value.percentToEnemy, in value.offset);
			writer.WriteValue(in value.wrapCondition);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref MotionWarpingData? value)
		{
			int num = 18;
			FP fP = default;
			FP fP2 = default;
			bool flag = default;
			bool flag2 = default;
			FP fP3 = default;
			TSVector tSVector = default;
			ConditionTask conditionTask = default;
			byte b = default;
			byte b2 = default;
			int num2 = default;
			MotionWarpingData motionWarpingData = default;
			while (true)
			{
				switch (num)
				{
				case 17:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP, FP, bool, bool, FP, TSVector>(out fP, out fP2, out flag, out flag2, out fP3, out tSVector);
					conditionTask = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<ConditionTask>();
					goto IL_084a;
				case 38:
					value.startTime = fP;
					goto IL_0987;
				case 26:
					if (3 <= b)
					{
						num = 1;
						break;
					}
					goto IL_03e4;
				case 53:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag2);
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 37;
						break;
					}
					goto IL_057e;
				case 24:
					fP = value.startTime;
					fP2 = value.endTime;
					flag = value.updateTargetPoint;
					flag2 = value.forceAlign;
					fP3 = value.percentToEnemy;
					tSVector = value.offset;
					conditionTask = value.wrapCondition;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP2);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag2);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP3);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<TSVector>(out tSVector);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref conditionTask);
					goto IL_03b4;
				case 5:
					if (value != null)
					{
						goto IL_03b4;
					}
					goto IL_084a;
				case 25:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP);
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 55;
						break;
					}
					goto IL_057e;
				case 54:
					value.startTime = fP;
					value.endTime = fP2;
					value.updateTargetPoint = flag;
					value.forceAlign = flag2;
					value.percentToEnemy = fP3;
					value.offset = tSVector;
					value.wrapCondition = conditionTask;
					goto IL_0968;
				case 31:
					num = ((b > b2) ? 49 : 14);
					break;
				case 46:
					if ((1) <= b)
					{
						num = 38;
						break;
					}
					goto IL_0987;
				case 20:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<TSVector>(out tSVector);
					if (b != 6)
					{
						num = 7;
						break;
					}
					goto IL_057e;
				case 30:
					if (7 <= b)
					{
						num = 58;
						break;
					}
					goto IL_0968;
				case 4:
					if (5 <= b)
					{
						num = 6;
						break;
					}
					goto IL_048c;
				case 3:
					value.updateTargetPoint = flag;
					goto IL_0473;
				case 44:
					value = null;
					goto IL_0968;
				case 58:
					value.wrapCondition = conditionTask;
					goto IL_0968;
				case 41:
					num = ((value == null) ? 17 : 24);
					break;
				case 48:
					value.forceAlign = flag2;
					goto IL_0825;
				case 9:
					if (7 <= b)
					{
						num = 32;
						break;
					}
					goto IL_0968;
				case 19:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					if (b != 3)
					{
						num = 53;
						break;
					}
					goto IL_057e;
				case 56:
					if (6 <= b)
					{
						num = 57;
						break;
					}
					goto IL_0297;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num2 = ((!MemoryPackSerializer.release) ? 7 : 7);
						num = 0;
					}
					else
					{
						num = 44;
					}
					break;
				case 39:
					value.offset = tSVector;
					goto IL_043e;
				case 13:
					if (5 <= b)
					{
						num = 40;
						break;
					}
					goto IL_010b;
				case 10:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag2);
					if (b != 4)
					{
						num = 45;
						break;
					}
					goto IL_057e;
				case 2:
					fP = default;
					fP2 = default;
					flag = (byte)(0) != 0;
					flag2 = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					fP3 = default;
					tSVector = default;
					conditionTask = null;
					goto IL_0703;
				case 28:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					if (b != 3)
					{
						num = 10;
						break;
					}
					goto IL_057e;
				case 43:
					if (2 <= b)
					{
						num = 27;
						break;
					}
					goto IL_0422;
				case 57:
					value.offset = tSVector;
					goto IL_0297;
				case 0:
					b2 = (byte)num2;
					num = ((b != b2) ? 31 : 41);
					break;
				case 49:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(MotionWarpingData)), ((b2)), ((b)));
					goto IL_0968;
				case 11:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 48;
						break;
					}
					goto IL_0825;
				case 34:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP);
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 42;
						break;
					}
					goto IL_057e;
				case 21:
					value.endTime = fP2;
					goto IL_031c;
				case 15:
					value.startTime = fP;
					goto IL_0328;
				case 32:
					value.wrapCondition = conditionTask;
					goto IL_0968;
				case 42:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP2);
					if (b != 2)
					{
						num = 28;
						break;
					}
					goto IL_057e;
				case 29:
					return;
				case 14:
					num = ((value == null) ? 2 : 36);
					break;
				case 55:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP2);
					if (b != 2)
					{
						num = 19;
						break;
					}
					goto IL_057e;
				case 52:
					value = new MotionWarpingData();
					num = (MemoryPackSerializer.release ? 46 : 16);
					break;
				case 7:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref conditionTask);
					_ = 7;
					goto IL_057e;
				case 23:
					value.forceAlign = flag2;
					goto IL_06df;
				case 12:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref conditionTask);
					if (b != 7)
					{
					}
					goto IL_057e;
				case 1:
					value.updateTargetPoint = flag;
					goto IL_03e4;
				case 36:
					fP = value.startTime;
					fP2 = value.endTime;
					flag = value.updateTargetPoint;
					flag2 = value.forceAlign;
					fP3 = value.percentToEnemy;
					tSVector = value.offset;
					conditionTask = value.wrapCondition;
					goto IL_0703;
				case 27:
					value.endTime = fP2;
					goto IL_0422;
				case 33:
				{
					MotionWarpingData? obj = value;
					if (obj == null)
					{
						motionWarpingData = obj;
						num = 29;
					}
					else
					{
						motionWarpingData = obj;
						num = 35;
					}
					break;
				}
				case 16:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 15;
						break;
					}
					goto IL_0328;
				case 40:
					value.percentToEnemy = fP3;
					goto IL_010b;
				case 47:
					if (2 <= b)
					{
						num = 21;
						break;
					}
					goto IL_031c;
				case 22:
					if (3 <= b)
					{
						num = 3;
						break;
					}
					goto IL_0473;
				case 37:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP3);
					if (b != 5)
					{
						num = 20;
						break;
					}
					goto IL_057e;
				case 8:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 23;
						break;
					}
					goto IL_06df;
				case 6:
					value.percentToEnemy = fP3;
					goto IL_048c;
				case 45:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP3);
					if (b != 5)
					{
						num = 50;
						break;
					}
					goto IL_057e;
				case 50:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<TSVector>(out tSVector);
					if (b != 6)
					{
						num = 12;
						break;
					}
					goto IL_057e;
				case 51:
					if (6 <= b)
					{
						num = 39;
						break;
					}
					goto IL_043e;
				case 35:
					{
						((MotionWarpingData)(motionWarpingData)).OnAfterDeserialize();
						return;
					}
					IL_0987:
					num = 43;
					break;
					IL_0297:
					num = 9;
					break;
					IL_0825:
					num = 4;
					break;
					IL_06df:
					num = 13;
					break;
					IL_03b4:
					num = 54;
					break;
					IL_0328:
					num = 47;
					break;
					IL_031c:
					num = 22;
					break;
					IL_0473:
					num = 8;
					break;
					IL_048c:
					num = 51;
					break;
					IL_0422:
					num = 26;
					break;
					IL_057e:
					num = 5;
					break;
					IL_0703:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 25 : 34);
						break;
					}
					goto IL_057e;
					IL_084a:
					num = 52;
					break;
					IL_010b:
					num = 56;
					break;
					IL_043e:
					num = 30;
					break;
					IL_03e4:
					num = 11;
					break;
					IL_0968:
					num = 33;
					break;
				}
			}
		}
	}
}
