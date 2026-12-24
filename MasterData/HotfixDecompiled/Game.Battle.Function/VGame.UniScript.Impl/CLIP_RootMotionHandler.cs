namespace VGame.UniScript.Impl
{
	public class CLIP_RootMotionHandler : AActionClipHandler<CLIP_RootMotion>
	{
		public override bool OnInitialize(CLIP_RootMotion clip)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0029;
			IL_0029:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
				((CLIP_RootMotion)(clip)).UpdateDynamicKey();
				return ((AActionClipHandler<CLIP_RootMotion>)(this)).OnInitialize((CLIP_RootMotion)(clip));
			}
			TraceRt.E0((187905430));
			goto IL_0029;
		}

		public override void OnEnter(CLIP_RootMotion clip)
		{
			int num;
			if (TraceRt.On)
			{
				num = 10;
				goto IL_000b;
			}
			goto IL_00c3;
			IL_00c3:
			num = 6;
			goto IL_000b;
			IL_000b:
			CLIP_RootMotion cLIP_RootMotion4 = default;
			FP fP2 = default;
			SerializableUnit serializableUnit = default;
			RootMotionData rootMotionData = default;
			CLIP_RootMotion cLIP_RootMotion5 = default;
			int num3 = default;
			CLIP_RootMotion cLIP_RootMotion2 = default;
			Unit unit = default;
			object obj = default;
			MotionAccumulateComponent motionAccumulateComponent = default;
			while (true)
			{
				CLIP_RootMotion cLIP_RootMotion3;
				FP fP;
				object obj2;
				CLIP_RootMotion cLIP_RootMotion6;
				RootMotionData rootMotionData2;
				CLIP_RootMotion cLIP_RootMotion;
				int num2;
				switch (num)
				{
				case 5:
					cLIP_RootMotion3 = cLIP_RootMotion4;
					fP = __TraceHelpers.W_FP((fP2), (10055008));
					goto IL_023e;
				case 0:
					obj2 = ((SerializableUnit)(serializableUnit)).Unit;
					goto IL_0285;
				case 4:
					obj2 = null;
					goto IL_0285;
				case 12:
					cLIP_RootMotion4.lastTime = fP2;
					cLIP_RootMotion6 = clip;
					rootMotionData2 = GameCfgDataCache.Load<RootMotionData>((string)(((CLIP_RootMotion)(clip)).RootMotionPath));
					if (TraceRt.On)
					{
						rootMotionData = rootMotionData2;
						cLIP_RootMotion5 = cLIP_RootMotion6;
						num = 7;
						continue;
					}
					goto IL_025c;
				case 6:
					cLIP_RootMotion = clip;
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (TraceRt.On)
					{
						num3 = num2;
						cLIP_RootMotion2 = cLIP_RootMotion;
						num = 1;
						continue;
					}
					goto IL_0221;
				case 7:
					cLIP_RootMotion6 = cLIP_RootMotion5;
					rootMotionData2 = rootMotionData;
					TraceRt.WO((rootMotionData2), (ExprUtility.Add((449965775), (-157034115))));
					goto IL_025c;
				case 11:
				{
					cLIP_RootMotion5.rootMotionData = rootMotionData;
					_ = clip.rootMotionData;
					SerializableUnit obj3 = ((ActionClip)(clip)).actor as SerializableUnit;
					if (obj3 == null)
					{
						serializableUnit = obj3;
						num = 4;
					}
					else
					{
						serializableUnit = obj3;
						num = 0;
					}
					continue;
				}
				case 8:
					unit = (Unit)obj;
					if (unit != null)
					{
						num = 2;
						continue;
					}
					return;
				case 2:
					((MotionWarpingData)(clip.motionWarppingData)).InitWrap((Entity)(unit));
					((PhysicsComponent)(((Entity)(unit)).GetComponent<PhysicsComponent>())).Stop();
					motionAccumulateComponent = ((Entity)(unit)).GetComponent<MotionAccumulateComponent>();
					if (motionAccumulateComponent != null)
					{
						num = 9;
						continue;
					}
					return;
				case 9:
					((MotionAccumulateComponent)(motionAccumulateComponent)).CurrentRootMotion = (CLIP_RootMotion)(clip);
					return;
				case 3:
					cLIP_RootMotion2.bEnter = (byte)num3 != 0;
					cLIP_RootMotion3 = clip;
					fP = ((clip.startCutFrame)) * (EngineTime.fixedDeltaTime_Orignal);
					if (TraceRt.On)
					{
						fP2 = fP;
						cLIP_RootMotion4 = cLIP_RootMotion3;
						num = 5;
						continue;
					}
					goto IL_023e;
				case 1:
					{
						cLIP_RootMotion = cLIP_RootMotion2;
						num2 = TraceRt.WI((num3), (ExprUtility.Add((-1137167905), (1578282461))));
						goto IL_0221;
					}
					IL_023e:
					fP2 = fP;
					cLIP_RootMotion4 = cLIP_RootMotion3;
					num = 12;
					continue;
					IL_025c:
					rootMotionData = rootMotionData2;
					cLIP_RootMotion5 = cLIP_RootMotion6;
					num = 11;
					continue;
					IL_0285:
					obj = obj2;
					num = 8;
					continue;
					IL_0221:
					num3 = num2;
					cLIP_RootMotion2 = cLIP_RootMotion;
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((244688530));
			goto IL_00c3;
		}

		public override void OnExit(CLIP_RootMotion clip)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_000b;
			}
			goto IL_002b;
			IL_002b:
			num = 4;
			goto IL_000b;
			IL_000b:
			CLIP_RootMotion cLIP_RootMotion2 = default;
			int num3 = default;
			while (true)
			{
				CLIP_RootMotion cLIP_RootMotion;
				int num2;
				switch (num)
				{
				case 5:
					cLIP_RootMotion = cLIP_RootMotion2;
					num2 = TraceRt.WI((num3), (399925350));
					goto IL_00d1;
				case 4:
					CLIP_RootMotionHandler.ClearCurrentRootMotion((CLIP_RootMotion)(clip));
					if (clip.bEnter)
					{
						num = 2;
						continue;
					}
					goto IL_0067;
				case 1:
					cLIP_RootMotion2.bEnter = (byte)num3 != 0;
					goto IL_0067;
				case 2:
					cLIP_RootMotion = clip;
					num2 = 0;
					if (TraceRt.On)
					{
						num3 = num2;
						cLIP_RootMotion2 = cLIP_RootMotion;
						num = 5;
						continue;
					}
					goto IL_00d1;
				case 0:
					{
						((AActionClipHandler<CLIP_RootMotion>)(this)).OnExit((CLIP_RootMotion)(clip));
						return;
					}
					IL_00d1:
					num3 = num2;
					cLIP_RootMotion2 = cLIP_RootMotion;
					num = 1;
					continue;
					IL_0067:
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Xor((442981137), (491077263))));
			goto IL_002b;
		}

		public override void OnRootDestroyed(CLIP_RootMotion clip)
		{
			int num;
			if (TraceRt.On)
			{
				num = 5;
				goto IL_0008;
			}
			goto IL_0057;
			IL_0057:
			num = 0;
			goto IL_0008;
			IL_0008:
			int num2 = default;
			CLIP_RootMotion cLIP_RootMotion = default;
			while (true)
			{
				CLIP_RootMotion cLIP_RootMotion2;
				int num3;
				switch (num)
				{
				case 1:
					cLIP_RootMotion2 = clip;
					num3 = ExprUtility.Multiply((-1691519837), (0));
					if (TraceRt.On)
					{
						num2 = num3;
						cLIP_RootMotion = cLIP_RootMotion2;
						num = 3;
						continue;
					}
					goto IL_00d4;
				case 0:
					CLIP_RootMotionHandler.ClearCurrentRootMotion((CLIP_RootMotion)(clip));
					if (clip.bEnter)
					{
						num = 1;
						continue;
					}
					goto IL_00a8;
				case 3:
					cLIP_RootMotion2 = cLIP_RootMotion;
					num3 = TraceRt.WI((num2), (ExprUtility.Xor((-1717827887), (-2029434225))));
					goto IL_00d4;
				case 2:
					cLIP_RootMotion.bEnter = (byte)num2 != 0;
					goto IL_00a8;
				case 4:
					{
						((AActionClipHandler<CLIP_RootMotion>)(this)).OnRootDestroyed((CLIP_RootMotion)(clip));
						return;
					}
					IL_00d4:
					num2 = num3;
					cLIP_RootMotion = cLIP_RootMotion2;
					num = 2;
					continue;
					IL_00a8:
					num = 4;
					continue;
				}
				break;
			}
			TraceRt.E0((465787255));
			goto IL_0057;
		}

		private static void ClearCurrentRootMotion(CLIP_RootMotion clip)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_000b;
			}
			goto IL_0083;
			IL_0083:
			num = 0;
			goto IL_000b;
			IL_000b:
			MotionAccumulateComponent motionAccumulateComponent = default;
			object obj2 = default;
			SerializableUnit serializableUnit = default;
			Unit unit2 = default;
			while (true)
			{
				object obj3;
				switch (num)
				{
				case 8:
					motionAccumulateComponent = (MotionAccumulateComponent)obj2;
					if (motionAccumulateComponent != null)
					{
						num = 5;
						continue;
					}
					return;
				case 4:
				{
					Unit unit = ((SerializableUnit)(serializableUnit)).Unit;
					if (unit == null)
					{
						unit2 = unit;
						num = 3;
					}
					else
					{
						unit2 = unit;
						num = 2;
					}
					continue;
				}
				case 5:
					if (((MotionAccumulateComponent)(motionAccumulateComponent)).CurrentRootMotion == clip)
					{
						num = 7;
						continue;
					}
					return;
				case 2:
					obj3 = ((Entity)(unit2)).GetComponent<MotionAccumulateComponent>();
					goto IL_011c;
				case 6:
					obj3 = null;
					goto IL_011c;
				case 3:
					obj3 = null;
					goto IL_011c;
				case 0:
				{
					SerializableUnit obj = ((ActionClip)(clip)).actor as SerializableUnit;
					if (obj == null)
					{
						serializableUnit = obj;
						num = 6;
					}
					else
					{
						serializableUnit = obj;
						num = 4;
					}
					continue;
				}
				case 7:
					{
						((MotionAccumulateComponent)(motionAccumulateComponent)).CurrentRootMotion = (CLIP_RootMotion)(null);
						return;
					}
					IL_011c:
					obj2 = obj3;
					num = 8;
					continue;
				}
				break;
			}
			TraceRt.E0((475430543));
			goto IL_0083;
		}

		public unsafe override void OnTimeUpdate(CLIP_RootMotion clip, FP time)
		{
			int num;
			if (TraceRt.On)
			{
				num = 18;
				goto IL_000c;
			}
			goto IL_0b11;
			IL_0b11:
			num = 6;
			goto IL_000c;
			IL_000c:
			TSVector tSVector4 = default;
			TSVector zero3 = default;
			TSVector zero2 = default;
			ref TSVector reference4 = default;
			bool flag = default;
			ref TSVector reference9 = default;
			TSVector tSVector = default;
			TSVector tSVector2 = default;
			TSVector tSVector3 = default;
			TSVector vector = default;
			Unit unit = default;
			MotionAccumulateComponent motionAccumulateComponent2 = default;
			TSQuaternion quat = default;
			SerializableUnit serializableUnit = default;
			SimpleMoveComponent simpleMoveComponent = default;
			int num2 = default;
			ref TSVector reference6 = default;
			FP y = default;
			CPuppetFollowInfo cPuppetFollowInfo = default;
			MotionAccumulateComponent motionAccumulateComponent3 = default;
			int num4 = default;
			CLIP_RootMotion cLIP_RootMotion = default;
			FP fP6 = default;
			ref TSVector reference2 = default;
			ref TSVector reference12 = default;
			FP x = default;
			FP fP7 = default;
			TSQuaternion identity2 = default;
			TSQuaternion identity = default;
			ref TSVector reference5 = default;
			FP z = default;
			while (true)
			{
				ref TSVector reference7;
				ref TSVector reference8;
				FP fP2;
				ref TSVector reference3;
				FP fP;
				CLIP_RootMotion cLIP_RootMotion2;
				FP fP8;
				ref TSVector reference11;
				FP fP5;
				ref TSVector reference;
				ref TSVector reference10;
				MotionAccumulateComponent motionAccumulateComponent;
				int num3;
				switch (num)
				{
				case 28:
					tSVector4 = (zero3) - (zero2);
					if (!clip.motionWarping)
					{
						num = 8;
						continue;
					}
					goto IL_068a;
				case 16:
					reference7 = ref reference4;
					if (flag)
					{
						reference4 = ref reference7;
						num = 20;
						continue;
					}
					goto IL_0bb9;
				case 19:
					reference8 = ref reference9;
					fP2 = ((tSVector.y) * (tSVector2.y)) / (tSVector3.y);
					goto IL_0b8d;
				case 20:
					reference3 = ref reference4;
					fP = ((tSVector.z) * (tSVector2.z)) / (tSVector3.z);
					goto IL_0bc7;
				case 14:
				{
					vector = (((Unit)(unit)).Rotation) * (tSVector);
					MotionAccumulateComponent motionAccumulateComponent4 = ((Entity)(unit)).GetComponent<MotionAccumulateComponent>();
					if (!clip.applyInWarp)
					{
						motionAccumulateComponent2 = motionAccumulateComponent4;
						num = 25;
					}
					else
					{
						motionAccumulateComponent2 = motionAccumulateComponent4;
						num = 3;
					}
					continue;
				}
				case 23:
				{
					TSVector tSVector7 = new TSVector(tSVector.x, tSVector.y, tSVector.z);
					TSQuaternion tSQuaternion = new TSQuaternion(quat.x, quat.y, quat.z, quat.w);
					TSVector tSVector8 = (((SerializableUnit)(serializableUnit)).Rotation) * (tSVector7);
					SerializableUnit serializableUnit2 = serializableUnit;
					((SerializableUnit)(serializableUnit2)).Position = ((((SerializableUnit)(serializableUnit2)).Position) + (tSVector8));
					SerializableUnit serializableUnit3 = serializableUnit;
					((SerializableUnit)(serializableUnit3)).Rotation = ((((SerializableUnit)(serializableUnit3)).Rotation) * (tSQuaternion));
					goto IL_0ad6;
				}
				case 38:
				{
					TSVector tSVector5 = ((Unit)(unit)).Position;
					TSVector tSVector6 = ((Unit)(BattleUtil.GetEnemyTarget((Unit)(unit)))).Position;
					tSVector2 = (tSVector5) + (((tSVector6) - (tSVector5)) * (clip.motionWarppingData.percentToEnemy));
					if (((Unit)(((SerializableUnit)(serializableUnit)).Unit)).Type == (EEntityType)3)
					{
						num = 26;
						continue;
					}
					goto IL_061b;
				}
				case 11:
				{
					((MotionWarpingData)(clip.motionWarppingData)).GetOrCacheTarget(ref *(TSVector*)((UIntPtr)(&tSVector2)));
					tSVector2 = ((Unit)(unit)).InverseTransformPoint((tSVector2));
					tSVector2 = (tSVector2) + ((clip.motionWarppingData.offset) + (((SimpleMoveComponent)(simpleMoveComponent)).SelfPosOffset));
					TSVector zero = TSVector.zero;
					TSQuaternion identity3 = TSQuaternion.identity;
					FP fP3 = (clip.motionWarppingData.endTime) + (((clip.startCutFrame)) * (EngineTime.fixedDeltaTime_Orignal));
					FP fP4 = ((clip.motionWarppingData.endTime) - (time)) / (EngineTime.fixedDeltaTime_Orignal);
					num2 = TSMath.Max((((FP*)((nint)(&fP4)))->AsInt()), (1));
					((RootMotionData)(clip.rootMotionData)).GetSampleData((fP3), ref *(TSVector*)((UIntPtr)(&zero)), ref *(TSQuaternion*)((UIntPtr)(&identity3)));
					tSVector3 = (zero) - (zero2);
					flag = (TSVector.Dot((tSVector), (tSVector2))) > ((ExprUtility.Multiply((-1691519837), (0))));
					bool forceAlign = clip.motionWarppingData.forceAlign;
					if (ExprUtility.Or((flag ? 1 : 0), (forceAlign ? 1 : 0)) != 0)
					{
						num = 13;
						continue;
					}
					tSVector = TSVector.zero;
					goto IL_0b1d;
				}
				case 27:
					reference6.y = y;
					reference7 = ref tSVector;
					if (!(tSVector3.z) <= (FP.EN2))
					{
						reference4 = ref reference7;
						num = 16;
						continue;
					}
					goto IL_0bb9;
				case 26:
					cPuppetFollowInfo = ((TbPuppetFollowInfo)(((Tables)(CfgManager.tables)).TbPuppetFollowInfo)).Get((((Unit)(((SerializableUnit)(serializableUnit)).Unit)).ConfigId), (((Unit)(((Unit)(((SerializableUnit)(serializableUnit)).Unit)).FollowUnit)).ConfigId));
					num = ((cPuppetFollowInfo != null) ? 30 : 36);
					continue;
				case 1:
					reference3 = ref reference4;
					fP = (tSVector2.z) / ((num2));
					goto IL_0bc7;
				case 5:
				{
					MotionAccumulateComponent motionAccumulateComponent5 = motionAccumulateComponent3;
					EMotionGroup groupMask = (EMotionGroup)num4;
					((MotionAccumulateComponent)(motionAccumulateComponent5)).Submit((new MotionCommand
					{
						Type = (EMotionCommandType)(1),
						Channel = (EMotionChannel)(1),
						Op = (EMotionOp)(0),
						Priority = 100,
						GroupMask = groupMask,
						Vector = vector
					}));
					((MotionAccumulateComponent)(motionAccumulateComponent5)).Submit((new MotionCommand
					{
						Type = (EMotionCommandType)(1),
						Channel = (EMotionChannel)2,
						Op = (EMotionOp)(0),
						Priority = 100,
						GroupMask = groupMask,
						Quat = quat
					}));
					goto IL_0ad6;
				}
				case 31:
					cLIP_RootMotion2 = cLIP_RootMotion;
					fP8 = __TraceHelpers.W_FP((fP6), (69468909));
					goto IL_0c13;
				case 30:
					tSVector2 = (tSVector2) + ((((Unit)(((Unit)(((SerializableUnit)(serializableUnit)).Unit)).FollowUnit)).Rotation) * (new TSVector(((CPuppetFollowInfo)(cPuppetFollowInfo)).OffsetX, ((CPuppetFollowInfo)(cPuppetFollowInfo)).OffsetY, ((CPuppetFollowInfo)(cPuppetFollowInfo)).OffsetZ)));
					goto IL_061b;
				case 29:
					if (((MotionWarpingData)(clip.motionWarppingData)).CheckWrapResult((Entity)(((SerializableUnit)(serializableUnit)).Unit)))
					{
						num = 38;
						continue;
					}
					goto IL_0b1d;
				case 24:
					reference11 = ref reference2;
					fP5 = ((tSVector.x) * (tSVector2.x)) / (tSVector3.x);
					goto IL_0b53;
				case 8:
					tSVector4 = (tSVector4) * (clip.rootScale);
					goto IL_068a;
				case 13:
					reference = ref tSVector;
					if (!(tSVector3.x) <= (FP.EN2))
					{
						reference2 = ref reference;
						num = 10;
						continue;
					}
					goto IL_0b45;
				case 9:
					if (clip.motionWarping)
					{
						num = 32;
						continue;
					}
					goto IL_0b1d;
				case 35:
					reference12.x = x;
					reference10 = ref tSVector;
					if (!(tSVector3.y) <= (FP.EN2))
					{
						reference9 = ref reference10;
						num = 15;
						continue;
					}
					goto IL_0b7f;
				case 17:
					if ((clip.motionWarppingData.endTime) >= (time))
					{
						num = 29;
						continue;
					}
					goto IL_0b1d;
				case 34:
					fP7 = (time) + (((clip.startCutFrame)) * (EngineTime.fixedDeltaTime_Orignal));
					if (!((((Timeline)(((ActionClip)(clip)).root as Timeline)).previousTime) + (((ActionClip)(clip)).startTime)) == (time))
					{
						num = 2;
						continue;
					}
					return;
				case 3:
					motionAccumulateComponent = motionAccumulateComponent2;
					num3 = 1;
					goto IL_0bf3;
				case 25:
					motionAccumulateComponent = motionAccumulateComponent2;
					num3 = 0;
					goto IL_0bf3;
				case 32:
					if ((clip.motionWarppingData.startTime) < (time))
					{
						num = 17;
						continue;
					}
					goto IL_0b1d;
				case 12:
					cLIP_RootMotion2 = clip;
					fP8 = fP7;
					if (TraceRt.On)
					{
						fP6 = fP8;
						cLIP_RootMotion = cLIP_RootMotion2;
						num = 31;
						continue;
					}
					goto IL_0c13;
				case 2:
					((AActionClipHandler<CLIP_RootMotion>)(this)).OnTimeUpdate((CLIP_RootMotion)(clip), (fP7));
					zero3 = TSVector.zero;
					identity2 = TSQuaternion.identity;
					zero2 = TSVector.zero;
					identity = TSQuaternion.identity;
					_ = TSVector.one;
					((CLIP_RootMotion)(clip)).GetSampleData((fP7), ref *(TSVector*)((UIntPtr)(&zero3)), ref *(TSQuaternion*)((UIntPtr)(&identity2)));
					((CLIP_RootMotion)(clip)).GetSampleData((clip.lastTime), ref *(TSVector*)((UIntPtr)(&zero2)), ref *(TSQuaternion*)((UIntPtr)(&identity)));
					serializableUnit = ((ActionClip)(clip)).actor as SerializableUnit;
					if (serializableUnit != null)
					{
						num = 28;
						continue;
					}
					return;
				case 36:
					Log.LogError((string)("傀儡的跟随信息为空，puppetId={0}，characterId={1}"), (((Unit)(((SerializableUnit)(serializableUnit)).Unit)).ConfigId), (((Unit)(((Unit)(((SerializableUnit)(serializableUnit)).Unit)).FollowUnit)).ConfigId));
					goto IL_061b;
				case 6:
					if (clip.rootMotionData != null)
					{
						num = 34;
						continue;
					}
					return;
				case 4:
					reference5.z = z;
					if (((time) + (((Entity)(unit)).BattleFixedDeltaTime())) > (clip.motionWarppingData.endTime))
					{
						num = 0;
						continue;
					}
					goto IL_0b1d;
				case 22:
					cLIP_RootMotion.lastTime = fP6;
					return;
				case 21:
					reference11 = ref reference2;
					fP5 = (tSVector2.x) / ((num2));
					goto IL_0b53;
				case 7:
					reference8 = ref reference9;
					fP2 = (tSVector2.y) / ((num2));
					goto IL_0b8d;
				case 15:
					reference10 = ref reference9;
					if (flag)
					{
						reference9 = ref reference10;
						num = 19;
						continue;
					}
					goto IL_0b7f;
				case 33:
					tSVector = (TSQuaternion.Inverse((identity))) * (tSVector4);
					quat = (TSQuaternion.Inverse((identity))) * (identity2);
					if (((SerializableUnit)(serializableUnit)).Unit != null)
					{
						num = 37;
						continue;
					}
					if (UnityUtil.IsEditor)
					{
						num = 23;
						continue;
					}
					goto IL_0ad6;
				case 0:
					((Unit)(((SerializableUnit)(serializableUnit)).Unit)).Position = (((Unit)(unit)).TransformPoint((tSVector2)));
					tSVector = TSVector.zero;
					goto IL_0b1d;
				case 10:
					reference = ref reference2;
					if (flag)
					{
						reference2 = ref reference;
						num = 24;
						continue;
					}
					goto IL_0b45;
				case 37:
					{
						unit = ((SerializableUnit)(serializableUnit)).Unit;
						simpleMoveComponent = ((Entity)(unit)).GetComponent<SimpleMoveComponent>();
						if (!((Unit)(unit)).PauseOrFreeze)
						{
							num = 9;
							continue;
						}
						goto IL_0b1d;
					}
					IL_0bc7:
					z = fP;
					reference5 = ref reference3;
					num = 4;
					continue;
					IL_0b8d:
					y = fP2;
					reference6 = ref reference8;
					num = 27;
					continue;
					IL_0b1d:
					num = 14;
					continue;
					IL_068a:
					num = 33;
					continue;
					IL_0bf3:
					num4 = num3;
					motionAccumulateComponent3 = motionAccumulateComponent;
					num = 5;
					continue;
					IL_061b:
					num = 11;
					continue;
					IL_0ad6:
					num = 12;
					continue;
					IL_0b7f:
					reference9 = ref reference10;
					num = 7;
					continue;
					IL_0bb9:
					reference4 = ref reference7;
					num = 1;
					continue;
					IL_0b45:
					reference2 = ref reference;
					num = 21;
					continue;
					IL_0b53:
					x = fP5;
					reference12 = ref reference11;
					num = 35;
					continue;
					IL_0c13:
					fP6 = fP8;
					cLIP_RootMotion = cLIP_RootMotion2;
					num = 22;
					continue;
				}
				break;
			}
			int num5 = 441378593;
			long serializedValue = time._serializedValue;
			TraceRt.E1((num5), ((int)(serializedValue ^ ExprUtility.ShiftRight((serializedValue), (32)))));
			goto IL_0b11;
		}

		public override void OnRootDisabled(CLIP_RootMotion clip)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_000b;
			}
			goto IL_002f;
			IL_002f:
			num = 6;
			goto IL_000b;
			IL_000b:
			SerializableUnit serializableUnit = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					if (UnityUtil.IsEditor)
					{
						num = 2;
						continue;
					}
					return;
				case 1:
					if (((SerializableUnit)(serializableUnit)).Unit != null)
					{
						num = 4;
						continue;
					}
					return;
				case 4:
					if (((Unit)(((SerializableUnit)(serializableUnit)).Unit)).PauseOrFreeze)
					{
						goto IL_006e;
					}
					return;
				case 0:
					if (UnityUtil.IsPlaying)
					{
						num = 1;
						continue;
					}
					goto IL_006e;
				case 5:
					((AActionClipHandler<CLIP_RootMotion>)(this)).OnUpdate((CLIP_RootMotion)(clip), ((ExprUtility.Multiply((-1691519837), (0)))));
					return;
				case 2:
					{
						serializableUnit = ((ActionClip)(clip)).actor as SerializableUnit;
						if (serializableUnit != null)
						{
							num = 0;
							continue;
						}
						return;
					}
					IL_006e:
					num = 5;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Multiply((79643901), (-801755022))));
			goto IL_002f;
		}
	}
}
