namespace VGame.UniScript.Impl
{
	public class CLIP_CameraSegmentAnimHandler : AActionClipHandler<CLIP_CameraSegmentAnim>
	{
		public override bool CanViewSeek => (byte)(1) != 0;

		public unsafe override void OnEnter(CLIP_CameraSegmentAnim clip)
		{
			int num = 4;
			CameraComponent cameraComponent = default;
			Scene scene = default;
			UnitView unitView = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 9:
					cameraComponent = ((Entity)(scene)).GetComponent<CameraComponent>();
					num = ((!clip.bIsPvpOpening) ? 3 : 6);
					continue;
				case 7:
					unitView = UnitViewRegistry.ViewOf((num2));
					if (unitView != null)
					{
						num = 5;
						continue;
					}
					return;
				case 0:
					((CameraComponent)(cameraComponent)).OverridePvpAimCamBlendInfo((num2), ((clip.bChangeBlendIn ? ((byte)1) : ((byte)0))) != 0, (CinemachineBlendDefinition.Style)((int)clip.blendInStyle), (clip.blendInTime));
					goto IL_0171;
				case 1:
					((CLIP_CameraSegmentAnim)(clip)).bStart = (((byte)(1))) != 0;
					if (num2 != 0 && scene != null)
					{
						num = 9;
						continue;
					}
					return;
				case 5:
					clip.startPlayTime = ((UnitView)(unitView)).FixedTime;
					return;
				case 8:
					if (clip.bIsPvpOpening)
					{
						num = 0;
						continue;
					}
					goto IL_0171;
				case 10:
					if (clip.bExitOnStop)
					{
						num = 2;
						continue;
					}
					return;
				case 3:
					((CameraComponent)(cameraComponent)).SetAnimationCamera(ref clip.regID, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (num2), ((clip.modifiedTargetTransform ? ((byte)1) : ((byte)0))) != 0, (CameraAnimationCruve)(((CLIP_CameraSegmentAnim)(clip)).CamAnimeCruve), (ECameraAnimationType)((int)clip.type), ((((CLIP_CameraSegmentAnim)(clip)).UseMidpointLookAtHeight ? ((byte)1) : ((byte)0))) != 0, (clip.midpointYOffset), ((clip.reverseMidpointSide ? ((byte)1) : ((byte)0))) != 0, ((clip.bChangeBlendIn ? ((byte)1) : ((byte)0))) != 0, (CinemachineBlendDefinition.Style)((int)clip.blendInStyle), (clip.blendInTime), (((FP)(clip.startCutFrame)) * (EngineTime.fixedDeltaTime_Orignal)));
					goto IL_01a9;
				case 6:
					((CameraComponent)(cameraComponent)).SetPvpAnimationCamera(ref clip.regID, (((byte)(1))) != 0, (num2), ((clip.modifiedTargetTransform ? ((byte)1) : ((byte)0))) != 0, (CameraAnimationCruve)(((CLIP_CameraSegmentAnim)(clip)).CamAnimeCruve), (ECameraAnimationType)((int)clip.type), ((((CLIP_CameraSegmentAnim)(clip)).UseMidpointLookAtHeight ? ((byte)1) : ((byte)0))) != 0, (clip.midpointYOffset), ((clip.reverseMidpointSide ? ((byte)1) : ((byte)0))) != 0);
					goto IL_01a9;
				case 2:
					{
						((CameraComponent)(((Entity)(scene)).GetComponent<CameraComponent>())).SetAnimationCamera(ref clip.regID, (((byte)(0))) != 0, (num2), (((byte)(0))) != 0, (CameraAnimationCruve)(null), (ECameraAnimationType)((int)clip.type), (((byte)(1))) != 0, (1913848805), (((byte)(0))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (CinemachineBlendDefinition.Style)(0), (1913848805), (default));
						return;
					}
					IL_01a9:
					num = 8;
					continue;
					IL_0171:
					num = 7;
					continue;
				}
				((CLIP_CameraSegmentAnim)(clip)).bStart = (((byte)(0))) != 0;
				num2 = BattleViewActor.ParentIdOf((IActor)(((Game.Base.UniScript.TL.ActionClip)(clip)).actor));
				scene = BattleViewActor.Scene;
				if (((CameraAnimationCruve)(((CLIP_CameraSegmentAnim)(clip)).CamAnimeCruve)).bVaild)
				{
					num = 1;
					continue;
				}
				if (num2 != 0 && scene != null)
				{
					num = 10;
					continue;
				}
				return;
			}
		}

		public override void OnReverseEnter(CLIP_CameraSegmentAnim clip)
		{
			TraceRt.ViewEnter((221888123));
			((AActionClipHandler<CLIP_CameraSegmentAnim>)(this)).OnEnter((CLIP_CameraSegmentAnim)(clip));
			TraceRt.ViewExit();
		}

		public override void OnViewSeek(CLIP_CameraSegmentAnim clip, FP elapsed)
		{
			clip.startPlayTime = (clip.startPlayTime) - (elapsed);
		}

		public unsafe override void OnViewUpdate(CLIP_CameraSegmentAnim clip, FP time)
		{
			int num = 6;
			CameraComponent cameraComponent = default;
			int num2 = default;
			FP fP = default;
			Scene scene = default;
			UnitView unitView = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					((CameraComponent)(cameraComponent)).SetPvpAnimationCameraTime(ref clip.regID, (num2), (fP));
					return;
				case 2:
					num2 = BattleViewActor.IdOf((IActor)(((Game.Base.UniScript.TL.ActionClip)(clip)).actor));
					scene = BattleViewActor.Scene;
					if (num2 != 0)
					{
						num = 3;
						break;
					}
					return;
				case 1:
					fP = ((CLIP_CameraSegmentAnimHandler)(this)).GetAnimTime((CLIP_CameraSegmentAnim)(clip), ((((UnitView)(unitView)).InterpolatedTime) - (clip.startPlayTime)));
					cameraComponent = ((Entity)(scene)).GetComponent<CameraComponent>();
					num = ((!clip.bIsPvpOpening) ? 0 : 4);
					break;
				case 5:
					unitView = UnitViewRegistry.ViewOf((num2));
					if (unitView == null)
					{
						return;
					}
					num = 1;
					break;
				default:
					if (UnityEngine.Application.isPlaying)
					{
						num = 2;
						break;
					}
					return;
				case 0:
					((CameraComponent)(cameraComponent)).SetAnimationCameraTime(ref clip.regID, (fP));
					return;
				case 3:
					if (((CLIP_CameraSegmentAnim)(clip)).bStart && scene != null)
					{
						num = 5;
						break;
					}
					return;
				}
			}
		}

		public override void OnUpdate(CLIP_CameraSegmentAnim clip, FP time)
		{
		}

		private FP GetAnimTime(CLIP_CameraSegmentAnim clip, FP t)
		{
			return (t) + (((FP)(clip.startCutFrame)) * (EngineTime.fixedDeltaTime_Orignal));
		}

		public unsafe override void OnExit(CLIP_CameraSegmentAnim clip)
		{
			int num = 13;
			CameraComponent cameraComponent = default;
			int num2 = default;
			BattleWorldSnapshot battleWorldSnapshot = default;
			object obj = default;
			Scene scene = default;
			UnitView unitView = default;
			object obj4 = default;
			while (true)
			{
				object obj2;
				object obj3;
				switch (num)
				{
				case 8:
					((CameraComponent)(cameraComponent)).SetPvpAnimationCamera(ref clip.regID, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (num2), (((byte)(0))) != 0, (CameraAnimationCruve)(null), (ECameraAnimationType)((int)clip.type), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (1913848805), (((byte)(0))) != 0);
					goto IL_02d2;
				case 4:
					battleWorldSnapshot = (BattleWorldSnapshot)obj;
					if (scene != null)
					{
						num = 15;
						break;
					}
					goto IL_02d2;
				case 1:
					if (((CameraComponent)(cameraComponent)).IsCurAnimationCamera((clip.regID)))
					{
						num = 7;
						break;
					}
					goto IL_02d2;
				case 9:
					((CameraComponent)(cameraComponent)).InvokeDelayChange();
					goto IL_005c;
				case 7:
					if (((CLIP_CameraSegmentAnim)(clip)).bStart)
					{
						num = 0;
						break;
					}
					goto IL_02d2;
				case 14:
				{
					Scene scene2 = scene;
					TraceRt.ViewEnter((59143512));
					obj2 = BattleWorldView.Read((Scene)(scene2));
					TraceRt.ViewExit();
					goto IL_0336;
				}
				case 11:
					unitView = (UnitView)obj4;
					if (num2 == 0)
					{
						obj2 = null;
						goto IL_0336;
					}
					num = 14;
					break;
				case 12:
					num = ((!clip.bIsPvpOpening) ? 10 : 8);
					break;
				case 6:
					((CameraComponent)(cameraComponent)).SwitchCamera((num2), (clip.NextCamConf), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					goto IL_005c;
				case 5:
					obj3 = UnitViewRegistry.ViewOf((num2));
					goto IL_0328;
				case 10:
					((CameraComponent)(cameraComponent)).SetAnimationCamera(ref clip.regID, (((byte)(0))) != 0, (num2), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (CameraAnimationCruve)(null), (ECameraAnimationType)((int)clip.type), (((byte)(1))) != 0, (1913848805), (((byte)(0))) != 0, (((byte)(0))) != 0, (CinemachineBlendDefinition.Style)(ExprUtility.Multiply((-1691519837), (0))), (1913848805), (default));
					goto IL_02d2;
				case 2:
					cameraComponent = ((Entity)(scene)).GetComponent<CameraComponent>();
					if (clip.bExitOnStop)
					{
						num = 1;
						break;
					}
					goto IL_02d2;
				default:
					num2 = BattleViewActor.ParentIdOf((IActor)(((Game.Base.UniScript.TL.ActionClip)(clip)).actor));
					scene = BattleViewActor.Scene;
					if (num2 != 0)
					{
						num = 5;
						break;
					}
					obj3 = null;
					goto IL_0328;
				case 15:
					if (CLIP_CameraSegmentAnimHandler.UnitStillThere((num2), (UnitView)(unitView), (BattleWorldSnapshot)(battleWorldSnapshot)))
					{
						num = 2;
						break;
					}
					goto IL_02d2;
				case 0:
					((CLIP_CameraSegmentAnim)(clip)).bStart = (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0;
					num = (clip.bSetNextCam ? 6 : 9);
					break;
				case 3:
					{
						TraceRt.ViewEnter((147412451));
						((AActionClipHandler<CLIP_CameraSegmentAnim>)(this)).OnExit((CLIP_CameraSegmentAnim)(clip));
						TraceRt.ViewExit();
						return;
					}
					IL_0336:
					obj = obj2;
					num = 4;
					break;
					IL_02d2:
					num = 3;
					break;
					IL_0328:
					obj4 = obj3;
					num = 11;
					break;
					IL_005c:
					num = 12;
					break;
				}
			}
		}

		public unsafe override void OnRootDestroyed(CLIP_CameraSegmentAnim clip)
		{
			int num = 8;
			CameraComponent cameraComponent = default;
			int num2 = default;
			BattleWorldSnapshot battleWorldSnapshot = default;
			object obj4 = default;
			Scene scene = default;
			UnitView unitView = default;
			object obj2 = default;
			while (true)
			{
				object obj;
				object obj3;
				switch (num)
				{
				case 4:
					((CameraComponent)(cameraComponent)).SwitchCamera((num2), (clip.NextCamConf), (((byte)(1))) != 0);
					goto IL_00e5;
				case 15:
					((CameraComponent)(cameraComponent)).SetPvpAnimationCamera(ref clip.regID, (((byte)(0))) != 0, (num2), (((byte)(0))) != 0, (CameraAnimationCruve)(null), (ECameraAnimationType)((int)clip.type), (((byte)(1))) != 0, (1913848805), (((byte)(0))) != 0);
					goto IL_0080;
				case 13:
					if (!CLIP_CameraSegmentAnimHandler.TeamInForceChange((BattleWorldSnapshot)(battleWorldSnapshot), (num2)))
					{
						num = 4;
						break;
					}
					goto IL_0206;
				case 3:
					battleWorldSnapshot = (BattleWorldSnapshot)obj4;
					if (scene != null)
					{
						num = 14;
						break;
					}
					goto IL_0080;
				default:
					num2 = BattleViewActor.ParentIdOf((IActor)(((Game.Base.UniScript.TL.ActionClip)(clip)).actor));
					scene = BattleViewActor.Scene;
					if (num2 != 0)
					{
						num = 2;
						break;
					}
					obj = null;
					goto IL_033c;
				case 12:
					cameraComponent = ((Entity)(scene)).GetComponent<CameraComponent>();
					if (clip.bExitOnStop)
					{
						num = 5;
						break;
					}
					goto IL_0080;
				case 16:
					((CameraComponent)(cameraComponent)).SetAnimationCamera(ref clip.regID, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (num2), (((byte)(0))) != 0, (CameraAnimationCruve)(null), (ECameraAnimationType)((int)clip.type), (((byte)(1))) != 0, (1913848805), (((byte)(0))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (CinemachineBlendDefinition.Style)(ExprUtility.Multiply((-1691519837), (0))), (1913848805), (default));
					goto IL_0080;
				case 1:
					if (((CLIP_CameraSegmentAnim)(clip)).bStart)
					{
						num = 11;
						break;
					}
					goto IL_0080;
				case 7:
					unitView = (UnitView)obj2;
					if (num2 == 0)
					{
						obj3 = null;
						goto IL_034a;
					}
					num = 10;
					break;
				case 11:
					((CLIP_CameraSegmentAnim)(clip)).bStart = (((byte)(0))) != 0;
					if (clip.bSetNextCam)
					{
						num = 13;
						break;
					}
					goto IL_0206;
				case 10:
				{
					Scene scene2 = scene;
					TraceRt.ViewEnter((88504559));
					obj3 = BattleWorldView.Read((Scene)(scene2));
					TraceRt.ViewExit();
					goto IL_034a;
				}
				case 2:
					obj = UnitViewRegistry.ViewOf((num2));
					goto IL_033c;
				case 14:
					if (CLIP_CameraSegmentAnimHandler.UnitStillThere((num2), (UnitView)(unitView), (BattleWorldSnapshot)(battleWorldSnapshot)))
					{
						num = 12;
						break;
					}
					goto IL_0080;
				case 9:
					num = ((!clip.bIsPvpOpening) ? 16 : 15);
					break;
				case 5:
					if (((CameraComponent)(cameraComponent)).IsCurAnimationCamera((clip.regID)))
					{
						num = 1;
						break;
					}
					goto IL_0080;
				case 0:
					((CameraComponent)(cameraComponent)).InvokeDelayChange();
					goto IL_00e5;
				case 6:
					{
						TraceRt.ViewEnter((35481005));
						((AActionClipHandler<CLIP_CameraSegmentAnim>)(this)).OnRootDestroyed((CLIP_CameraSegmentAnim)(clip));
						TraceRt.ViewExit();
						return;
					}
					IL_033c:
					obj2 = obj;
					num = 7;
					break;
					IL_0080:
					num = 6;
					break;
					IL_034a:
					obj4 = obj3;
					num = 3;
					break;
					IL_00e5:
					num = 9;
					break;
					IL_0206:
					num = 0;
					break;
				}
			}
		}

		private FP GetCurveTime(CLIP_CameraSegmentAnim clip, FP t)
		{
			return (t) + (((FP)(clip.startCutFrame)) * (EngineTime.fixedDeltaTime_Orignal));
		}

		private static bool UnitStillThere(int logicId, UnitView view, BattleWorldSnapshot snapshot)
		{
			return ((logicId == 0) ? 0 : ((snapshot == null) ? 1 : 2)) switch
			{
				1 => view != null, 
				2 => ((((BattleWorldSnapshot)(snapshot)).UnitIndexOf((logicId)) < 0) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0)), 
				_ => (byte)(0) != 0, 
			};
		}

		private static bool TeamInForceChange(BattleWorldSnapshot snapshot, int unitId)
		{
			int num = ((snapshot == null) ? 7 : 6);
			int teamId = default;
			int num3 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)(0) != 0;
				case 1:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 2:
					return (byte)(0) != 0;
				case 5:
					teamId = result = ref ((BattleWorldSnapshot)(snapshot)).UnitAt((num3)).TeamId;
					num = ((teamId == 0) ? 2 : 4);
					break;
				case 4:
					num2 = ((BattleWorldSnapshot)(snapshot)).TeamIndexOf((teamId));
					num = ((num2 >= 0) ? 3 : 0);
					break;
				case 6:
					num3 = ((BattleWorldSnapshot)(snapshot)).UnitIndexOf((unitId));
					num = ((num3 < 0) ? 1 : 5);
					break;
				case 3:
					return ((BattleWorldSnapshot)(snapshot)).TeamAt((num2)).InForceChange;
				}
			}
		}
	}
}
