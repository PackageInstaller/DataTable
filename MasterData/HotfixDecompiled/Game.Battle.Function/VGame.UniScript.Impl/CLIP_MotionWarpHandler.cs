namespace VGame.UniScript.Impl
{
	[Attachable(new Type[] { typeof(ActorActionTrack) })]
	public class CLIP_MotionWarpHandler : AActionClipHandler<CLIP_MotionWarp>
	{
		public override void OnEnter(CLIP_MotionWarp clip)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_000b;
			}
			goto IL_00a2;
			IL_00a2:
			num = 10;
			goto IL_000b;
			IL_000b:
			CLIP_MotionWarp cLIP_MotionWarp3 = default;
			FP fP = default;
			CLIP_MotionWarp cLIP_MotionWarp5 = default;
			object obj2 = default;
			ConditionTask conditionTask = default;
			SerializableUnit serializableUnit = default;
			CLIP_MotionWarp cLIP_MotionWarp2 = default;
			int num3 = default;
			while (true)
			{
				CLIP_MotionWarp cLIP_MotionWarp6;
				FP fP2;
				CLIP_MotionWarp cLIP_MotionWarp4;
				object obj;
				CLIP_MotionWarp cLIP_MotionWarp;
				int num2;
				switch (num)
				{
				case 0:
					cLIP_MotionWarp6 = cLIP_MotionWarp3;
					fP2 = __TraceHelpers.W_FP((fP), (432399171));
					goto IL_01d3;
				case 5:
					cLIP_MotionWarp4 = cLIP_MotionWarp5;
					obj = obj2;
					TraceRt.WO((obj), (145083336));
					goto IL_01f1;
				case 4:
					cLIP_MotionWarp3.lastTime = fP;
					cLIP_MotionWarp4 = clip;
					obj = null;
					if (TraceRt.On)
					{
						obj2 = obj;
						cLIP_MotionWarp5 = cLIP_MotionWarp4;
						num = 5;
						continue;
					}
					goto IL_01f1;
				case 9:
					return;
				case 7:
				{
					ConditionTask warpCondition = clip.warpCondition;
					if (warpCondition == null)
					{
						conditionTask = warpCondition;
						num = 9;
					}
					else
					{
						conditionTask = warpCondition;
						num = 3;
					}
					continue;
				}
				case 3:
					((ConditionTask)(conditionTask)).Enable((IUniAgent)(((SerializableUnit)(serializableUnit)).Unit), (IBlackboard)(((Task)(clip.warpCondition)).ownerSystemBlackboard));
					return;
				case 2:
					cLIP_MotionWarp5.rootMotionClip = (CLIP_RootMotion)obj2;
					serializableUnit = ((ActionClip)(clip)).actor as SerializableUnit;
					if (serializableUnit != null)
					{
						num = 7;
						continue;
					}
					return;
				case 6:
					cLIP_MotionWarp2.bEnter = (byte)num3 != 0;
					cLIP_MotionWarp6 = clip;
					fP2 = (0);
					if (TraceRt.On)
					{
						fP = fP2;
						cLIP_MotionWarp3 = cLIP_MotionWarp6;
						num = 0;
						continue;
					}
					goto IL_01d3;
				case 10:
					((AActionClipHandler<CLIP_MotionWarp>)(this)).OnEnter((CLIP_MotionWarp)(clip));
					cLIP_MotionWarp = clip;
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (TraceRt.On)
					{
						num3 = num2;
						cLIP_MotionWarp2 = cLIP_MotionWarp;
						num = 8;
						continue;
					}
					goto IL_01b7;
				case 8:
					{
						cLIP_MotionWarp = cLIP_MotionWarp2;
						num2 = TraceRt.WI((num3), (409334095));
						goto IL_01b7;
					}
					IL_01b7:
					num3 = num2;
					cLIP_MotionWarp2 = cLIP_MotionWarp;
					num = 6;
					continue;
					IL_01d3:
					fP = fP2;
					cLIP_MotionWarp3 = cLIP_MotionWarp6;
					num = 4;
					continue;
					IL_01f1:
					obj2 = obj;
					cLIP_MotionWarp5 = cLIP_MotionWarp4;
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E0((2139540609 ^ 0x65BEE92F));
			goto IL_00a2;
		}

		public override void OnRootDestroyed(CLIP_MotionWarp clip)
		{
			int num;
			if (TraceRt.On)
			{
				num = 5;
				goto IL_0008;
			}
			goto IL_008a;
			IL_008a:
			num = 0;
			goto IL_0008;
			IL_0008:
			CLIP_MotionWarp cLIP_MotionWarp = default;
			int num2 = default;
			while (true)
			{
				CLIP_MotionWarp cLIP_MotionWarp2;
				int num3;
				switch (num)
				{
				case 4:
					cLIP_MotionWarp.bEnter = (byte)num2 != 0;
					goto IL_00ab;
				case 3:
					cLIP_MotionWarp2 = cLIP_MotionWarp;
					num3 = TraceRt.WI((num2), (4814350));
					goto IL_00c3;
				case 2:
					cLIP_MotionWarp2 = clip;
					num3 = 0;
					if (TraceRt.On)
					{
						num2 = num3;
						cLIP_MotionWarp = cLIP_MotionWarp2;
						num = 3;
						continue;
					}
					goto IL_00c3;
				case 0:
					if (clip.bEnter)
					{
						num = 2;
						continue;
					}
					goto IL_00ab;
				case 1:
					{
						((AActionClipHandler<CLIP_MotionWarp>)(this)).OnRootDestroyed((CLIP_MotionWarp)(clip));
						return;
					}
					IL_00ab:
					num = 1;
					continue;
					IL_00c3:
					num2 = num3;
					cLIP_MotionWarp = cLIP_MotionWarp2;
					num = 4;
					continue;
				}
				break;
			}
			TraceRt.E0((21884043));
			goto IL_008a;
		}

		public override void Exit(CLIP_MotionWarp clip)
		{
			int num;
			if (TraceRt.On)
			{
				num = 5;
				goto IL_0008;
			}
			goto IL_0028;
			IL_0028:
			num = 0;
			goto IL_0008;
			IL_0008:
			int num3 = default;
			CLIP_MotionWarp cLIP_MotionWarp2 = default;
			while (true)
			{
				CLIP_MotionWarp cLIP_MotionWarp;
				int num2;
				switch (num)
				{
				case 0:
					if (clip.bEnter)
					{
						num = 2;
						continue;
					}
					goto IL_0072;
				case 2:
					cLIP_MotionWarp = clip;
					num2 = 0;
					if (TraceRt.On)
					{
						num3 = num2;
						cLIP_MotionWarp2 = cLIP_MotionWarp;
						num = 3;
						continue;
					}
					goto IL_00ae;
				case 4:
					cLIP_MotionWarp2.bEnter = (byte)num3 != 0;
					goto IL_0072;
				case 3:
					cLIP_MotionWarp = cLIP_MotionWarp2;
					num2 = TraceRt.WI((num3), (100583615));
					goto IL_00ae;
				case 1:
					{
						((AActionClipHandler<CLIP_MotionWarp>)(this)).Exit((CLIP_MotionWarp)(clip));
						return;
					}
					IL_0072:
					num = 1;
					continue;
					IL_00ae:
					num3 = num2;
					cLIP_MotionWarp2 = cLIP_MotionWarp;
					num = 4;
					continue;
				}
				break;
			}
			TraceRt.E0((506617643));
			goto IL_0028;
		}

		private unsafe void GetSampleData(CLIP_MotionWarp clip, FP time, ref TSVector localDisplacement, ref TSQuaternion localRotation)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (clip.rootMotionClip == null)
					{
						return;
					}
					break;
				case 0:
				{
					FP fP = (((ExprUtility.Add((ExprUtility.Subtract((((ActionClip)(clip)).startFrameIndex), (((ActionClip)(clip.rootMotionClip)).startFrameIndex))), (clip.rootMotionClip.startCutFrame)))) * (EngineTime.fixedDeltaTime_Orignal)) + (time);
					((CLIP_RootMotion)(clip.rootMotionClip)).GetSampleData((fP), ref *(TSVector*)((UIntPtr)Unsafe.AsPointer(ref localDisplacement)), ref *(TSQuaternion*)((UIntPtr)Unsafe.AsPointer(ref localRotation)));
					return;
				}
				}
				num = 0;
			}
		}

		private static bool UseWarpRatio(FP delta, FP rest)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 3:
					num = ((!(delta) == (FP.Zero)) ? 0 : 1);
					break;
				case 4:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					if ((FP.Abs((delta))) > (FP.Abs((rest))))
					{
						goto IL_00d3;
					}
					num = 3;
					break;
				case 0:
					return ((delta) * (rest)) > (FP.Zero);
				default:
					if (!(FP.Abs((rest))) <= (FP.EN2))
					{
						num = 5;
						break;
					}
					goto IL_00d3;
				case 1:
					{
						return (byte)(1) != 0;
					}
					IL_00d3:
					num = 4;
					break;
				}
			}
		}

		public unsafe override void OnTimeUpdate(CLIP_MotionWarp clip, FP time)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_000c;
			}
			goto IL_03db;
			IL_03db:
			num = 24;
			goto IL_000c;
			IL_000c:
			FP fP5 = default;
			int num2 = default;
			TSVector tSVector4 = default;
			Unit unit = default;
			TSVector tSVector3 = default;
			TSVector tSVector = default;
			bool flag = default;
			CLIP_MotionWarp cLIP_MotionWarp6 = default;
			MotionAccumulateComponent motionAccumulateComponent3 = default;
			PuppetOwnerComponent puppetOwnerComponent = default;
			ref TSVector reference9 = default;
			FP z = default;
			TSVector vector = default;
			ref TSVector reference7 = default;
			FP x = default;
			TSVector tSVector2 = default;
			ref TSVector reference6 = default;
			CLIP_MotionWarp cLIP_MotionWarp4 = default;
			object obj2 = default;
			SerializableUnit serializableUnit = default;
			CLIP_MotionWarp cLIP_MotionWarp7 = default;
			object obj4 = default;
			ref TSVector reference4 = default;
			ConditionTask conditionTask = default;
			ref TSVector reference = default;
			MotionAccumulateComponent motionAccumulateComponent = default;
			FP fP = default;
			CLIP_MotionWarp cLIP_MotionWarp = default;
			int num3 = default;
			ref TSVector reference3 = default;
			FP y = default;
			while (true)
			{
				CLIP_MotionWarp cLIP_MotionWarp5;
				object obj3;
				int num4;
				CLIP_MotionWarp cLIP_MotionWarp3;
				object obj;
				ref TSVector reference8;
				FP fP7;
				ref TSVector reference5;
				FP fP6;
				ref TSVector reference2;
				FP fP3;
				CLIP_MotionWarp cLIP_MotionWarp2;
				FP fP2;
				switch (num)
				{
				case 9:
				{
					FP fP4 = (fP5) / (EngineTime.fixedDeltaTime_Orignal);
					num2 = TSMath.Max((((FP*)((nint)(&fP4)))->AsInt()), (1));
					tSVector4 = ((CLIP_MotionWarpHandler)(this)).GetTargetPos((Unit)(unit), (CLIP_MotionWarp)(clip));
					tSVector3 = tSVector;
					flag = clip.rootMotionClip != null;
					if (!(TSVector.Dot((tSVector), (tSVector4))) > ((0)))
					{
						num = 39;
						continue;
					}
					goto IL_071a;
				}
				case 33:
					cLIP_MotionWarp5 = cLIP_MotionWarp6;
					obj3 = ((MotionAccumulateComponent)(motionAccumulateComponent3)).CurrentRootMotion;
					goto IL_0951;
				case 44:
					puppetOwnerComponent = ((Entity)(unit)).GetComponent<PuppetOwnerComponent>();
					if (puppetOwnerComponent != null)
					{
						num = 14;
						continue;
					}
					goto IL_08a9;
				case 13:
					reference9.z = z;
					goto IL_05ad;
				case 12:
				{
					MotionAccumulateComponent motionAccumulateComponent2 = ((Entity)(unit)).GetComponent<MotionAccumulateComponent>();
					if (motionAccumulateComponent2 == null)
					{
						motionAccumulateComponent3 = motionAccumulateComponent2;
						cLIP_MotionWarp6 = clip;
						num = 26;
					}
					else
					{
						motionAccumulateComponent3 = motionAccumulateComponent2;
						cLIP_MotionWarp6 = clip;
						num = 33;
					}
					continue;
				}
				case 20:
					vector.y = (((Unit)(unit)).Position.y) + ((((Unit)(unit)).Rotation) * (tSVector).y);
					goto IL_0737;
				case 38:
					reference7.x = x;
					if (!CLIP_MotionWarpHandler.UseWarpRatio((tSVector.y), (tSVector2.y)))
					{
						reference6 = ref tSVector;
						num = 41;
					}
					else
					{
						reference6 = ref tSVector;
						num = 37;
					}
					continue;
				case 5:
					if (clip.rootMotionClip == null)
					{
						num = 12;
						continue;
					}
					goto IL_08b5;
				case 26:
					cLIP_MotionWarp5 = cLIP_MotionWarp6;
					obj3 = null;
					goto IL_0951;
				case 29:
					if ((time) > (FP.Zero))
					{
						num = 8;
						continue;
					}
					goto IL_019b;
				case 4:
					num = ((((Unit)(unit)).Type == (EEntityType)3) ? 27 : 44);
					continue;
				case 43:
					cLIP_MotionWarp4.rootMotionClip = (CLIP_RootMotion)obj2;
					goto IL_08b5;
				case 7:
					if ((time) > (FP.Zero))
					{
						num = 6;
						continue;
					}
					goto IL_0859;
				case 17:
					num4 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_099d;
				case 42:
					unit = ((SerializableUnit)(serializableUnit)).Unit;
					if (unit != null)
					{
						num = 5;
						continue;
					}
					return;
				case 32:
					tSVector = ((PuppetOwnerComponent)(((Entity)(((Unit)(unit)).RootUnit)).GetComponent<PuppetOwnerComponent>())).DeltaMotionWarp;
					goto IL_08a9;
				case 3:
					cLIP_MotionWarp3 = cLIP_MotionWarp7;
					obj = obj4;
					if (TraceRt.On)
					{
						obj2 = obj;
						cLIP_MotionWarp4 = cLIP_MotionWarp3;
						num = 21;
						continue;
					}
					goto IL_0971;
				case 19:
					reference8 = ref reference4;
					fP7 = (tSVector4.z) / ((num2));
					goto IL_0a1f;
				case 11:
					num4 = (((ConditionTask)(conditionTask)).Check((IUniAgent)(unit), (IBlackboard)(((Task)(clip.warpCondition)).ownerSystemBlackboard)) ? 1 : 0);
					goto IL_099d;
				case 14:
					((PuppetOwnerComponent)(puppetOwnerComponent)).DeltaMotionWarp = (tSVector);
					goto IL_08a9;
				case 41:
					reference5 = ref reference6;
					fP6 = (tSVector4.y) / ((num2));
					goto IL_09f3;
				case 40:
					if (!((Unit)(unit)).PauseOrFreeze)
					{
						num = 30;
						continue;
					}
					goto IL_019b;
				case 27:
					if (clip.followRootUnit)
					{
						num = 32;
						continue;
					}
					goto IL_08a9;
				case 2:
					reference2 = ref reference;
					fP3 = ((tSVector.x) * (tSVector4.x)) / (tSVector2.x);
					goto IL_09c7;
				case 15:
					reference8 = ref reference4;
					fP7 = ((tSVector.z) * (tSVector4.z)) / (tSVector2.z);
					goto IL_0a1f;
				case 16:
					motionAccumulateComponent = ((Entity)(unit)).GetComponent<MotionAccumulateComponent>();
					if (clip.forceAlign)
					{
						num = 23;
						continue;
					}
					goto IL_02e5;
				case 18:
				{
					TSVector zero = TSVector.zero;
					TSQuaternion identity = TSQuaternion.identity;
					TSVector zero2 = TSVector.zero;
					TSQuaternion identity2 = TSQuaternion.identity;
					TSVector zero3 = TSVector.zero;
					TSQuaternion identity3 = TSQuaternion.identity;
					((CLIP_MotionWarpHandler)(this)).GetSampleData((CLIP_MotionWarp)(clip), (time), ref *(TSVector*)((UIntPtr)(&zero)), ref *(TSQuaternion*)((UIntPtr)(&identity)));
					((CLIP_MotionWarpHandler)(this)).GetSampleData((CLIP_MotionWarp)(clip), (clip.lastTime), ref *(TSVector*)((UIntPtr)(&zero2)), ref *(TSQuaternion*)((UIntPtr)(&identity2)));
					((CLIP_MotionWarpHandler)(this)).GetSampleData((CLIP_MotionWarp)(clip), (((ActionClip)(clip)).length), ref *(TSVector*)((UIntPtr)(&zero3)), ref *(TSQuaternion*)((UIntPtr)(&identity3)));
					tSVector2 = (zero3) - (zero2);
					tSVector = (TSQuaternion.Inverse((identity2))) * ((zero) - (zero2));
					(TSQuaternion.Inverse((identity2))) * (identity);
					fP5 = (((ActionClip)(clip)).length) - (time);
					if ((fP5) < (FP.Zero))
					{
						fP5 = FP.Zero;
					}
					num = 9;
					continue;
				}
				case 23:
					if (((time) + (((Entity)(unit)).BattleFixedDeltaTime())) > (((ActionClip)(clip)).length))
					{
						num = 31;
						continue;
					}
					goto IL_02e5;
				case 31:
					vector = ((Unit)(unit)).TransformPoint((tSVector4));
					if (flag)
					{
						num = 20;
						continue;
					}
					goto IL_0737;
				case 37:
					reference5 = ref reference6;
					fP6 = ((tSVector.y) * (tSVector4.y)) / (tSVector2.y);
					goto IL_09f3;
				case 8:
				{
					TSVector vector2 = (((Unit)(unit)).Rotation) * (tSVector);
					((MotionAccumulateComponent)(motionAccumulateComponent)).Submit((new MotionCommand
					{
						Type = (EMotionCommandType)2,
						Channel = (EMotionChannel)ExprUtility.Xor((-2097817526), (-2097817525)),
						Op = (EMotionOp)(0),
						Priority = ExprUtility.Multiply((-1222258517), (-646131112)),
						Vector = vector2
					}));
					goto IL_019b;
				}
				case 25:
					cLIP_MotionWarp2 = clip;
					fP2 = time;
					if (TraceRt.On)
					{
						fP = fP2;
						cLIP_MotionWarp = cLIP_MotionWarp2;
						num = 36;
						continue;
					}
					goto IL_0a3f;
				case 24:
					((AActionClipHandler<CLIP_MotionWarp>)(this)).OnTimeUpdate((CLIP_MotionWarp)(clip), (time));
					serializableUnit = ((ActionClip)(clip)).actor as SerializableUnit;
					if (serializableUnit == null)
					{
						return;
					}
					num = 42;
					continue;
				case 28:
					if (num3 != 0)
					{
						num = 18;
						continue;
					}
					goto IL_019b;
				case 35:
					((MotionAccumulateComponent)(motionAccumulateComponent)).Submit((new MotionCommand
					{
						Type = (EMotionCommandType)2,
						Channel = (EMotionChannel)(1),
						Op = (EMotionOp)(1),
						Priority = 200,
						Vector = vector
					}));
					goto IL_019b;
				case 10:
					reference3.y = y;
					if (!CLIP_MotionWarpHandler.UseWarpRatio((tSVector.z), (tSVector2.z)))
					{
						reference4 = ref tSVector;
						num = 19;
					}
					else
					{
						reference4 = ref tSVector;
						num = 15;
					}
					continue;
				case 30:
				{
					ConditionTask warpCondition = clip.warpCondition;
					if (warpCondition == null)
					{
						conditionTask = warpCondition;
						num = 17;
					}
					else
					{
						conditionTask = warpCondition;
						num = 11;
					}
					continue;
				}
				case 39:
					if (clip.forceAlign)
					{
						goto IL_071a;
					}
					goto IL_0859;
				case 34:
					reference2 = ref reference;
					fP3 = (tSVector4.x) / ((num2));
					goto IL_09c7;
				case 22:
					tSVector.y = tSVector3.y;
					goto IL_0803;
				case 6:
					if (!CLIP_MotionWarpHandler.UseWarpRatio((tSVector.x), (tSVector2.x)))
					{
						reference = ref tSVector;
						num = 34;
					}
					else
					{
						reference = ref tSVector;
						num = 2;
					}
					continue;
				case 21:
					cLIP_MotionWarp3 = cLIP_MotionWarp4;
					obj = obj2;
					TraceRt.WO((obj), (516715423));
					goto IL_0971;
				case 36:
					cLIP_MotionWarp2 = cLIP_MotionWarp;
					fP2 = __TraceHelpers.W_FP((fP), (305694118));
					goto IL_0a3f;
				case 1:
					{
						cLIP_MotionWarp.lastTime = fP;
						return;
					}
					IL_05ad:
					if (flag)
					{
						num = 22;
						continue;
					}
					goto IL_0803;
					IL_0803:
					num = 4;
					continue;
					IL_019b:
					num = 25;
					continue;
					IL_0a3f:
					fP = fP2;
					cLIP_MotionWarp = cLIP_MotionWarp2;
					num = 1;
					continue;
					IL_08b5:
					num = 40;
					continue;
					IL_08a9:
					num = 16;
					continue;
					IL_071a:
					num = 7;
					continue;
					IL_02e5:
					num = 29;
					continue;
					IL_09c7:
					x = fP3;
					reference7 = ref reference2;
					num = 38;
					continue;
					IL_0737:
					num = 35;
					continue;
					IL_09f3:
					y = fP6;
					reference3 = ref reference5;
					num = 10;
					continue;
					IL_0a1f:
					z = fP7;
					reference9 = ref reference8;
					num = 13;
					continue;
					IL_0971:
					obj2 = obj;
					cLIP_MotionWarp4 = cLIP_MotionWarp3;
					num = 43;
					continue;
					IL_0951:
					obj4 = obj3;
					cLIP_MotionWarp7 = cLIP_MotionWarp5;
					num = 3;
					continue;
					IL_099d:
					num3 = num4;
					num = 28;
					continue;
					IL_0859:
					tSVector = TSVector.zero;
					goto IL_05ad;
				}
				break;
			}
			int num5 = 344514985;
			long serializedValue = time._serializedValue;
			TraceRt.E1((num5), ((int)(serializedValue ^ ExprUtility.ShiftRight((serializedValue), (32)))));
			goto IL_03db;
		}

		private TSVector GetTargetPos(Unit unit, CLIP_MotionWarp clip)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_000c;
			}
			goto IL_0121;
			IL_0121:
			num = 7;
			goto IL_000c;
			IL_000c:
			Unit unit2 = default;
			TSVector tSVector3 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					unit2 = ((Unit)(unit)).RootUnit;
					goto IL_0139;
				case 2:
					unit2 = ((HurtComponent)(((Entity)(unit)).GetComponent<HurtComponent>())).GetLastRealAtker();
					goto IL_0139;
				case 10:
					tSVector3 = ((Unit)(((Unit)(unit)).RootUnit)).Position;
					if (!clip.followRootUnit)
					{
						num = 8;
						continue;
					}
					goto IL_0181;
				case 4:
				{
					TSVector tSVector4 = ((CLIP_MotionWarpHandler)(this)).GetMidPosPos((Unit)(unit), (CLIP_MotionWarp)(clip));
					return (((Unit)(unit)).InverseTransformPoint((tSVector4))) + (clip.offset);
				}
				case 0:
					unit2 = BattleUtil.GetEnemyTarget((Unit)(unit));
					goto IL_0139;
				case 7:
					num = (clip.bToAgainstMidPoint ? 4 : 10);
					continue;
				case 6:
					num = (clip.targetRootUnit ? 3 : 0);
					continue;
				case 8:
					tSVector3 = ((Unit)(unit)).Position;
					goto IL_0181;
				case 5:
					num = ((!clip.bToLastAttker) ? 6 : 2);
					continue;
				case 9:
					{
						TSVector tSVector = ((CLIP_MotionWarpHandler)(this)).GetTargetUnitPos((Unit)(unit2), (CLIP_MotionWarp)(clip));
						TSVector tSVector2 = (tSVector3) + (((tSVector) - (tSVector3)) * (clip.percentToEnemy));
						return (((Unit)(unit)).InverseTransformPoint((tSVector2))) + (clip.offset);
					}
					IL_0139:
					num = 9;
					continue;
					IL_0181:
					num = 5;
					continue;
				}
				break;
			}
			TraceRt.E0((308643569));
			goto IL_0121;
		}

		private TSVector GetTargetUnitPos(Unit targetUnit, CLIP_MotionWarp clip)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_000b;
			}
			goto IL_0122;
			IL_0122:
			num = 0;
			goto IL_000b;
			IL_000b:
			TSVector tSVector = default;
			CCharacter cCharacter = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					if (clip.applyTargetOffset)
					{
						num = 4;
						continue;
					}
					goto IL_003e;
				case 2:
				{
					ref FP x = ref tSVector.x;
					x = (x) + (((CCharacter)(cCharacter)).DefaultHurtOffsetX);
					ref FP y = ref tSVector.y;
					y = (y) + (((CCharacter)(cCharacter)).DefaultHurtOffsetY);
					ref FP z = ref tSVector.z;
					z = (z) + (((CCharacter)(cCharacter)).DefaultHurtOffsetZ);
					goto IL_012d;
				}
				case 4:
					tSVector = (tSVector) + (((SimpleMoveComponent)(((Entity)(targetUnit)).GetComponent<SimpleMoveComponent>())).SelfPosOffset);
					goto IL_003e;
				case 0:
					tSVector = TSVector.zero;
					cCharacter = ((Unit)(targetUnit)).GetConfig<CCharacter>();
					if (cCharacter != null)
					{
						num = 2;
						continue;
					}
					goto IL_012d;
				case 1:
					{
						return (((Unit)(targetUnit)).Position) + ((((Unit)(targetUnit)).Rotation) * (tSVector));
					}
					IL_003e:
					num = 1;
					continue;
					IL_012d:
					num = 5;
					continue;
				}
				break;
			}
			TraceRt.E0((151791451));
			goto IL_0122;
		}

		private TSVector GetMidPosPos(Unit unit, CLIP_MotionWarp clip)
		{
			int num = 2;
			TSVector tSVector2 = default;
			TSVector tSVector = default;
			while (true)
			{
				TSVector tSVector3;
				switch (num)
				{
				default:
					tSVector3 = ((BattleScriptComponent)(((Entity)(((Entity)(unit)).CurrentScene())).GetComponent<BattleScriptComponent>())).GetAgainstMidPoint();
					tSVector2 = TSVector.zero;
					if (clip.applyTargetOffset)
					{
						tSVector = tSVector3;
						num = 0;
						break;
					}
					goto IL_007e;
				case 0:
					tSVector3 = tSVector;
					tSVector2 = (tSVector2) + (((SimpleMoveComponent)(((Entity)(unit)).GetComponent<SimpleMoveComponent>())).SelfAgainstOffset);
					goto IL_007e;
				case 1:
					{
						return (tSVector) + ((((Unit)(unit)).Rotation) * (tSVector2));
					}
					IL_007e:
					tSVector = tSVector3;
					num = 1;
					break;
				}
			}
		}
	}
}
