namespace VGame.UniScript.Impl
{
	public class CLIP_CameraAnimationHandler : AActionClipHandler<CLIP_CameraAnimation>
	{
		public override bool CanViewSeek => (byte)(1) != 0;

		public unsafe override void OnEnter(CLIP_CameraAnimation clip)
		{
			int num = 4;
			CameraComponent cameraComponent = default;
			int num2 = default;
			Scene scene = default;
			UnitView unitView = default;
			BattleWorldSnapshot battleWorldSnapshot2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					((CameraComponent)(cameraComponent)).SetAnimationCamera(ref clip.regID, (((byte)(1))) != 0, (num2), ((clip.modifiedTargetTransform ? ((byte)1) : ((byte)0))) != 0, (CameraAnimationCruve)(clip.FinalCamAnimeCruve), (ECameraAnimationType)((int)clip.type), ((((CLIP_CameraAnimation)(clip)).UseMidpointLookAtHeight ? ((byte)1) : ((byte)0))) != 0, (clip.midpointYOffset), ((clip.reverseMidpointSide ? ((byte)1) : ((byte)0))) != 0, ((clip.bChangeBlendIn ? ((byte)1) : ((byte)0))) != 0, (CinemachineBlendDefinition.Style)((int)clip.blendInStyle), (clip.blendInTime), (((FP)(clip.startCutFrame)) * (EngineTime.fixedDeltaTime_Orignal)));
					goto IL_0198;
				case 3:
					((CLIP_CameraAnimation)(clip)).bStart = (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0;
					CLIP_CameraAnimationHandler.SwitchFaceLod((CLIP_CameraAnimation)(clip), (0));
					if (num2 != 0 && scene != null)
					{
						num = 10;
						break;
					}
					return;
				case 13:
					((CameraComponent)(((Entity)(scene)).GetComponent<CameraComponent>())).SetAnimationCamera(ref clip.regID, (((byte)(0))) != 0, (num2), (((byte)(0))) != 0, (CameraAnimationCruve)(null), (ECameraAnimationType)((int)clip.type), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (1913848805), (((byte)(0))) != 0, (((byte)(0))) != 0, (CinemachineBlendDefinition.Style)(0), (1913848805), (default));
					return;
				case 0:
					if (clip.bExitOnStop)
					{
						num = 13;
						break;
					}
					return;
				default:
				{
					((CLIP_CameraAnimation)(clip)).bStart = (((byte)(0))) != 0;
					num2 = BattleViewActor.ParentIdOf((IActor)(((Game.Base.UniScript.TL.ActionClip)(clip)).actor));
					scene = BattleViewActor.Scene;
					unitView = UnitViewRegistry.ViewOf((num2));
					clip.FinalCamAnimeCruve = ((CLIP_CameraAnimation)(clip)).CamAnimeCruve;
					Scene scene2 = scene;
					TraceRt.ViewEnter((498803704));
					BattleWorldSnapshot battleWorldSnapshot = BattleWorldView.Read((Scene)(scene2));
					TraceRt.ViewExit();
					battleWorldSnapshot2 = battleWorldSnapshot;
					if (battleWorldSnapshot2 != null && unitView != null)
					{
						num = 11;
						break;
					}
					goto IL_01bc;
				}
				case 9:
					clip.FinalCamAnimeCruve = ((CLIP_CameraAnimation)(clip)).CamAnimeCruve_Enemy;
					goto IL_01bc;
				case 12:
					if (((CameraAnimationCruve)(clip.FinalCamAnimeCruve)).bVaild)
					{
						num = 3;
						break;
					}
					if (num2 != 0 && scene != null)
					{
						num = 0;
						break;
					}
					return;
				case 11:
					if (((BattleWorldSnapshot)(battleWorldSnapshot2)).MyTeamId != ((UnitView)(unitView)).Group)
					{
						num = 5;
						break;
					}
					goto IL_01bc;
				case 2:
					clip.startPlayTime = ((UnitView)(unitView)).FixedTime;
					return;
				case 5:
					if (!((string)(((CLIP_CameraAnimation)(clip)).CamAnimeCruveKey_Enmey)).IsNullOrWhitespace())
					{
						num = 9;
						break;
					}
					goto IL_01bc;
				case 8:
					if (clip.bIsPvpOpening)
					{
						num = 6;
						break;
					}
					goto IL_0355;
				case 10:
					cameraComponent = ((Entity)(scene)).GetComponent<CameraComponent>();
					num = (clip.bIsPvpOpening ? 7 : 1);
					break;
				case 7:
					((CameraComponent)(cameraComponent)).SetPvpAnimationCamera(ref clip.regID, (((byte)(1))) != 0, (num2), ((clip.modifiedTargetTransform ? ((byte)1) : ((byte)0))) != 0, (CameraAnimationCruve)(clip.FinalCamAnimeCruve), (ECameraAnimationType)((int)clip.type), ((((CLIP_CameraAnimation)(clip)).UseMidpointLookAtHeight ? ((byte)1) : ((byte)0))) != 0, (clip.midpointYOffset), ((clip.reverseMidpointSide ? ((byte)1) : ((byte)0))) != 0);
					goto IL_0198;
				case 6:
					{
						((CameraComponent)(cameraComponent)).OverridePvpAimCamBlendInfo((num2), ((clip.bChangeBlendIn ? ((byte)1) : ((byte)0))) != 0, (CinemachineBlendDefinition.Style)((int)clip.blendInStyle), (clip.blendInTime));
						goto IL_0355;
					}
					IL_0198:
					num = 8;
					break;
					IL_0355:
					if (unitView != null)
					{
						num = 2;
						break;
					}
					return;
					IL_01bc:
					num = 12;
					break;
				}
			}
		}

		public override void OnReverseEnter(CLIP_CameraAnimation clip)
		{
			TraceRt.ViewEnter((ExprUtility.Xor((543518516), (562210191))));
			((AActionClipHandler<CLIP_CameraAnimation>)(this)).OnEnter((CLIP_CameraAnimation)(clip));
			TraceRt.ViewExit();
		}

		public override void OnViewSeek(CLIP_CameraAnimation clip, FP elapsed)
		{
			clip.startPlayTime = (clip.startPlayTime) - (elapsed);
		}

		public unsafe override void OnViewUpdate(CLIP_CameraAnimation clip, FP time)
		{
			int num = 0;
			Scene scene = default;
			FP fP = default;
			UnitView unitView = default;
			CameraComponent cameraComponent = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					if (((CLIP_CameraAnimation)(clip)).bStart && scene != null)
					{
						num = 6;
						break;
					}
					return;
				case 1:
					fP = ((CLIP_CameraAnimationHandler)(this)).GetAnimTime((CLIP_CameraAnimation)(clip), ((((UnitView)(unitView)).InterpolatedTime) - (clip.startPlayTime)));
					cameraComponent = ((Entity)(scene)).GetComponent<CameraComponent>();
					num = (clip.bIsPvpOpening ? 4 : 2);
					break;
				case 2:
					((CameraComponent)(cameraComponent)).SetAnimationCameraTime(ref clip.regID, (fP));
					return;
				case 4:
					((CameraComponent)(cameraComponent)).SetPvpAnimationCameraTime(ref clip.regID, (num2), (fP));
					return;
				default:
					if (UnityEngine.Application.isPlaying)
					{
						num = 5;
						break;
					}
					return;
				case 5:
					num2 = BattleViewActor.IdOf((IActor)(((Game.Base.UniScript.TL.ActionClip)(clip)).actor));
					scene = BattleViewActor.Scene;
					if (num2 != 0)
					{
						num = 3;
						break;
					}
					return;
				case 6:
					unitView = UnitViewRegistry.ViewOf((num2));
					if (unitView != null)
					{
						num = 1;
						break;
					}
					return;
				}
			}
		}

		public override void OnUpdate(CLIP_CameraAnimation clip, FP time)
		{
		}

		private FP GetAnimTime(CLIP_CameraAnimation clip, FP t)
		{
			return (t) + (((FP)(clip.startCutFrame)) * (EngineTime.fixedDeltaTime_Orignal));
		}

		public unsafe override void OnExit(CLIP_CameraAnimation clip)
		{
			int num = 6;
			int num2 = default;
			Scene scene = default;
			CameraComponent cameraComponent = default;
			BattleWorldSnapshot battleWorldSnapshot = default;
			object obj2 = default;
			UnitView unitView = default;
			object obj3 = default;
			while (true)
			{
				object obj;
				object obj4;
				switch (num)
				{
				case 11:
					num2 = BattleViewActor.ParentIdOf((IActor)(((Game.Base.UniScript.TL.ActionClip)(clip)).actor));
					scene = BattleViewActor.Scene;
					if (num2 != 0)
					{
						num = 16;
						break;
					}
					obj = null;
					goto IL_035b;
				case 8:
					((CameraComponent)(cameraComponent)).InvokeDelayChange();
					goto IL_0211;
				case 3:
					((CameraComponent)(cameraComponent)).SetAnimationCamera(ref clip.regID, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (num2), (((byte)(0))) != 0, (CameraAnimationCruve)(null), (ECameraAnimationType)((int)clip.type), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (1913848805), (((byte)(0))) != 0, (((byte)(0))) != 0, (CinemachineBlendDefinition.Style)(0), (1913848805), (default));
					goto IL_0254;
				case 16:
					obj = UnitViewRegistry.ViewOf((num2));
					goto IL_035b;
				case 9:
					battleWorldSnapshot = (BattleWorldSnapshot)obj2;
					if (scene != null)
					{
						num = 14;
						break;
					}
					goto IL_0254;
				case 10:
					if (((CLIP_CameraAnimation)(clip)).bStart)
					{
						num = 5;
						break;
					}
					goto IL_0254;
				case 5:
					((CLIP_CameraAnimation)(clip)).bStart = (((byte)(0))) != 0;
					num = (clip.bSetNextCam ? 1 : 8);
					break;
				case 15:
					BattleViewUtil.RestoreFaceLod((Game.Base.UniScript.TL.ActionClip)(clip));
					goto IL_02da;
				case 7:
				{
					Scene scene2 = scene;
					TraceRt.ViewEnter((ExprUtility.Multiply((1782257469), (1553851954))));
					obj4 = BattleWorldView.Read((Scene)(scene2));
					TraceRt.ViewExit();
					goto IL_0369;
				}
				case 1:
					((CameraComponent)(cameraComponent)).SwitchCamera((num2), (clip.NextCamConf), (((byte)(1))) != 0);
					goto IL_0211;
				case 0:
					unitView = (UnitView)obj3;
					if (num2 != 0)
					{
						num = 7;
						break;
					}
					obj4 = null;
					goto IL_0369;
				case 13:
					((CameraComponent)(cameraComponent)).SetPvpAnimationCamera(ref clip.regID, (((byte)(0))) != 0, (num2), (((byte)(0))) != 0, (CameraAnimationCruve)(null), (ECameraAnimationType)((int)clip.type), (((byte)(1))) != 0, (1913848805), (((byte)(0))) != 0);
					goto IL_0254;
				default:
					if (((CLIP_CameraAnimation)(clip)).bStart)
					{
						num = 15;
						break;
					}
					goto IL_02da;
				case 14:
					if (CLIP_CameraAnimationHandler.UnitStillThere((num2), (UnitView)(unitView), (BattleWorldSnapshot)(battleWorldSnapshot)))
					{
						num = 2;
						break;
					}
					goto IL_0254;
				case 17:
					if (((CameraComponent)(cameraComponent)).IsCurAnimationCamera((clip.regID)))
					{
						num = 10;
						break;
					}
					goto IL_0254;
				case 2:
					cameraComponent = ((Entity)(scene)).GetComponent<CameraComponent>();
					if (clip.bExitOnStop)
					{
						num = 17;
						break;
					}
					goto IL_0254;
				case 4:
					num = ((!clip.bIsPvpOpening) ? 3 : 13);
					break;
				case 12:
					{
						TraceRt.ViewEnter((488098122));
						((AActionClipHandler<CLIP_CameraAnimation>)(this)).OnExit((CLIP_CameraAnimation)(clip));
						TraceRt.ViewExit();
						return;
					}
					IL_0211:
					num = 4;
					break;
					IL_035b:
					obj3 = obj;
					num = 0;
					break;
					IL_0254:
					num = 12;
					break;
					IL_0369:
					obj2 = obj4;
					num = 9;
					break;
					IL_02da:
					num = 11;
					break;
				}
			}
		}

		public unsafe override void OnRootDestroyed(CLIP_CameraAnimation clip)
		{
			int num = 5;
			Scene scene = default;
			UnitView unitView = default;
			object obj3 = default;
			int num2 = default;
			BattleWorldSnapshot battleWorldSnapshot = default;
			CameraComponent cameraComponent = default;
			object obj = default;
			while (true)
			{
				object obj4;
				object obj2;
				switch (num)
				{
				case 13:
				{
					Scene scene2 = scene;
					TraceRt.ViewEnter((291703682));
					obj4 = BattleWorldView.Read((Scene)(scene2));
					TraceRt.ViewExit();
					goto IL_0380;
				}
				case 15:
					unitView = (UnitView)obj3;
					if (num2 == 0)
					{
						obj4 = null;
						goto IL_0380;
					}
					num = 13;
					break;
				case 2:
					((CLIP_CameraAnimation)(clip)).bStart = (((byte)(0))) != 0;
					if (clip.bSetNextCam)
					{
						num = 4;
						break;
					}
					goto IL_00ff;
				case 6:
					num = (clip.bIsPvpOpening ? 0 : 18);
					break;
				case 10:
					if (((CLIP_CameraAnimation)(clip)).bStart)
					{
						num = 2;
						break;
					}
					goto IL_01f2;
				case 4:
					if (!CLIP_CameraAnimationHandler.TeamInForceChange((BattleWorldSnapshot)(battleWorldSnapshot), (num2)))
					{
						num = 14;
						break;
					}
					goto IL_00ff;
				case 18:
					((CameraComponent)(cameraComponent)).SetAnimationCamera(ref clip.regID, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (num2), (((byte)(0))) != 0, (CameraAnimationCruve)(null), (ECameraAnimationType)((int)clip.type), (((byte)(1))) != 0, (1913848805), (((byte)(0))) != 0, (((byte)(0))) != 0, (CinemachineBlendDefinition.Style)(ExprUtility.Multiply((-1691519837), (0))), (1913848805), (default));
					goto IL_01f2;
				case 14:
					((CameraComponent)(cameraComponent)).SwitchCamera((num2), (clip.NextCamConf), (((byte)(1))) != 0);
					goto IL_030d;
				case 1:
					((CameraComponent)(cameraComponent)).InvokeDelayChange();
					goto IL_030d;
				default:
					if (((CLIP_CameraAnimation)(clip)).bStart)
					{
						num = 3;
						break;
					}
					goto IL_01ab;
				case 12:
					num2 = BattleViewActor.ParentIdOf((IActor)(((Game.Base.UniScript.TL.ActionClip)(clip)).actor));
					scene = BattleViewActor.Scene;
					if (num2 == 0)
					{
						obj2 = null;
						goto IL_0372;
					}
					num = 11;
					break;
				case 0:
					((CameraComponent)(cameraComponent)).SetPvpAnimationCamera(ref clip.regID, (((byte)(0))) != 0, (num2), (((byte)(0))) != 0, (CameraAnimationCruve)(null), (ECameraAnimationType)((int)clip.type), (((byte)(1))) != 0, (1913848805), (((byte)(0))) != 0);
					goto IL_01f2;
				case 16:
					if (((CameraComponent)(cameraComponent)).IsCurAnimationCamera((clip.regID)))
					{
						num = 10;
						break;
					}
					goto IL_01f2;
				case 7:
					if (CLIP_CameraAnimationHandler.UnitStillThere((num2), (UnitView)(unitView), (BattleWorldSnapshot)(battleWorldSnapshot)))
					{
						num = 17;
						break;
					}
					goto IL_01f2;
				case 3:
					BattleViewUtil.RestoreFaceLod((Game.Base.UniScript.TL.ActionClip)(clip));
					goto IL_01ab;
				case 17:
					cameraComponent = ((Entity)(scene)).GetComponent<CameraComponent>();
					if (clip.bExitOnStop)
					{
						num = 16;
						break;
					}
					goto IL_01f2;
				case 11:
					obj2 = UnitViewRegistry.ViewOf((num2));
					goto IL_0372;
				case 9:
					battleWorldSnapshot = (BattleWorldSnapshot)obj;
					if (scene != null)
					{
						num = 7;
						break;
					}
					goto IL_01f2;
				case 8:
					{
						TraceRt.ViewEnter((2016860));
						((AActionClipHandler<CLIP_CameraAnimation>)(this)).OnRootDestroyed((CLIP_CameraAnimation)(clip));
						TraceRt.ViewExit();
						return;
					}
					IL_00ff:
					num = 1;
					break;
					IL_01f2:
					num = 8;
					break;
					IL_0372:
					obj3 = obj2;
					num = 15;
					break;
					IL_01ab:
					num = 12;
					break;
					IL_030d:
					num = 6;
					break;
					IL_0380:
					obj = obj4;
					num = 9;
					break;
				}
			}
		}

		private static void SwitchFaceLod(CLIP_CameraAnimation clip, int lod)
		{
			BattleViewUtil.SwitchFaceLod((Game.Base.UniScript.TL.ActionClip)(clip), (lod));
		}

		private FP GetCurveTime(CLIP_CameraAnimation clip, FP t)
		{
			return (t) + (((FP)(clip.startCutFrame)) * (EngineTime.fixedDeltaTime_Orignal));
		}

		private static bool UnitStillThere(int logicId, UnitView view, BattleWorldSnapshot snapshot)
		{
			return ((logicId == 0) ? 2 : ((snapshot != null) ? 0 : 1)) switch
			{
				1 => view != null, 
				0 => ((((BattleWorldSnapshot)(snapshot)).UnitIndexOf((logicId)) < 0) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0)), 
				_ => (byte)(0) != 0, 
			};
		}

		private static bool TeamInForceChange(BattleWorldSnapshot snapshot, int unitId)
		{
			int num = ((snapshot == null) ? 2 : 0);
			int teamId = default;
			int num3 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					teamId = result = ref ((BattleWorldSnapshot)(snapshot)).UnitAt((num3)).TeamId;
					num = ((teamId == 0) ? 1 : 4);
					break;
				case 5:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					num2 = ((BattleWorldSnapshot)(snapshot)).TeamIndexOf((teamId));
					num = ((num2 >= 0) ? 3 : 5);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 7:
					return (byte)(0) != 0;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					num3 = ((BattleWorldSnapshot)(snapshot)).UnitIndexOf((unitId));
					num = ((num3 < 0) ? 7 : 6);
					break;
				case 3:
					return ((BattleWorldSnapshot)(snapshot)).TeamAt((num2)).InForceChange;
				}
			}
		}
	}
}
