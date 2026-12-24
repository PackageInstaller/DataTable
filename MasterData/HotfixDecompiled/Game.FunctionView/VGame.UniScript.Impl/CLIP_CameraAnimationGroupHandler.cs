namespace VGame.UniScript.Impl
{
	public class CLIP_CameraAnimationGroupHandler : AActionClipHandler<CLIP_CameraAnimationGroup>
	{
		public override bool CanViewSeek => (byte)(1) != 0;

		public unsafe override void OnEnter(CLIP_CameraAnimationGroup clip)
		{
			int num = 7;
			int num2 = default;
			Scene scene = default;
			CameraComponent cameraComponent = default;
			UnitView unitView = default;
			while (true)
			{
				switch (num)
				{
				case 8:
					num2 = BattleViewActor.ParentIdOf((IActor)(((Game.Base.UniScript.TL.ActionClip)(clip)).actor));
					scene = BattleViewActor.Scene;
					if (num2 != 0 && scene != null)
					{
						num = 3;
						break;
					}
					return;
				case 0:
					CLIP_CameraAnimationGroupHandler.SwitchFaceLod((CLIP_CameraAnimationGroup)(clip), (0));
					((CLIP_CameraAnimationGroup)(clip)).bStart = (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0;
					num = (clip.bIsPvpOpening ? 2 : 4);
					break;
				case 6:
					if (clip.bIsPvpOpening)
					{
						num = 9;
						break;
					}
					goto IL_00b5;
				case 9:
					((CameraComponent)(cameraComponent)).OverridePvpAimCamBlendInfo((num2), ((clip.bChangeBlendIn ? ((byte)1) : ((byte)0))) != 0, (CinemachineBlendDefinition.Style)((int)clip.blendInStyle), (clip.blendInTime));
					goto IL_00b5;
				case 3:
				{
					cameraComponent = ((Entity)(scene)).GetComponent<CameraComponent>();
					int value = Mathf.FloorToInt((ExprUtility.Divide((((CameraComponent)(cameraComponent)).GetCameraAngle((num2))), (360 / clip._camAnimeCruveKeys.Count))));
					value = Math.Clamp(value, 0, clip._camAnimeCruveKeys.Count);
					clip.CamAnimeCruve = ((CLIP_CameraAnimationGroup)(clip)).CamAnimeCruves[value];
					if (((CameraAnimationCruve)(clip.CamAnimeCruve)).bVaild)
					{
						num = 0;
						break;
					}
					return;
				}
				default:
					((CLIP_CameraAnimationGroup)(clip)).bStart = (((byte)(0))) != 0;
					if (clip._camAnimeCruveKeys.Count > ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 8;
						break;
					}
					return;
				case 5:
					clip.startPlayTime = ((UnitView)(unitView)).FixedTime;
					return;
				case 1:
					unitView = UnitViewRegistry.ViewOf((num2));
					if (unitView != null)
					{
						num = 5;
						break;
					}
					return;
				case 2:
					((CameraComponent)(cameraComponent)).SetPvpAnimationCamera(ref clip.regID, (((byte)(1))) != 0, (num2), ((clip.modifiedTargetTransform ? ((byte)1) : ((byte)0))) != 0, (CameraAnimationCruve)(clip.CamAnimeCruve), (ECameraAnimationType)((int)clip.type), ((((CLIP_CameraAnimationGroup)(clip)).UseMidpointLookAtHeight ? ((byte)1) : ((byte)0))) != 0, (clip.midpointYOffset), ((clip.reverseMidpointSide ? ((byte)1) : ((byte)0))) != 0);
					goto IL_00d7;
				case 4:
					{
						((CameraComponent)(cameraComponent)).SetAnimationCamera(ref clip.regID, (((byte)(1))) != 0, (num2), ((clip.modifiedTargetTransform ? ((byte)1) : ((byte)0))) != 0, (CameraAnimationCruve)(clip.CamAnimeCruve), (ECameraAnimationType)((int)clip.type), ((((CLIP_CameraAnimationGroup)(clip)).UseMidpointLookAtHeight ? ((byte)1) : ((byte)0))) != 0, (clip.midpointYOffset), ((clip.reverseMidpointSide ? ((byte)1) : ((byte)0))) != 0, ((clip.bChangeBlendIn ? ((byte)1) : ((byte)0))) != 0, (CinemachineBlendDefinition.Style)((int)clip.blendInStyle), (clip.blendInTime), (((FP)(clip.startCutFrame)) * (EngineTime.fixedDeltaTime_Orignal)));
						goto IL_00d7;
					}
					IL_00d7:
					num = 6;
					break;
					IL_00b5:
					num = 1;
					break;
				}
			}
		}

		public override void OnReverseEnter(CLIP_CameraAnimationGroup clip)
		{
			TraceRt.ViewEnter((ExprUtility.Add((1649577949), (-1429653843))));
			((AActionClipHandler<CLIP_CameraAnimationGroup>)(this)).OnEnter((CLIP_CameraAnimationGroup)(clip));
			TraceRt.ViewExit();
		}

		public override void OnViewSeek(CLIP_CameraAnimationGroup clip, FP elapsed)
		{
			clip.startPlayTime = (clip.startPlayTime) - (elapsed);
		}

		public unsafe override void OnViewUpdate(CLIP_CameraAnimationGroup clip, FP time)
		{
			int num = 0;
			int num2 = default;
			Scene scene = default;
			FP fP = default;
			UnitView unitView = default;
			CameraComponent cameraComponent = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (UnityEngine.Application.isPlaying)
					{
						num = 4;
						break;
					}
					return;
				case 4:
					num2 = BattleViewActor.IdOf((IActor)(((Game.Base.UniScript.TL.ActionClip)(clip)).actor));
					scene = BattleViewActor.Scene;
					if (num2 != 0)
					{
						num = 3;
						break;
					}
					return;
				case 2:
					fP = ((CLIP_CameraAnimationGroupHandler)(this)).GetAnimTime((CLIP_CameraAnimationGroup)(clip), ((((UnitView)(unitView)).InterpolatedTime) - (clip.startPlayTime)));
					cameraComponent = ((Entity)(scene)).GetComponent<CameraComponent>();
					num = (clip.bIsPvpOpening ? 6 : 5);
					break;
				case 3:
					if (((CLIP_CameraAnimationGroup)(clip)).bStart && scene != null)
					{
						num = 1;
						break;
					}
					return;
				case 6:
					((CameraComponent)(cameraComponent)).SetPvpAnimationCameraTime(ref clip.regID, (num2), (fP));
					return;
				case 5:
					((CameraComponent)(cameraComponent)).SetAnimationCameraTime(ref clip.regID, (fP));
					return;
				case 1:
					unitView = UnitViewRegistry.ViewOf((num2));
					if (unitView != null)
					{
						num = 2;
						break;
					}
					return;
				}
			}
		}

		private FP GetAnimTime(CLIP_CameraAnimationGroup clip, FP t)
		{
			return (t) + (((FP)(clip.startCutFrame)) * (EngineTime.fixedDeltaTime_Orignal));
		}

		public unsafe override void OnExit(CLIP_CameraAnimationGroup clip)
		{
			int num = 16;
			int num2 = default;
			Scene scene = default;
			CameraComponent cameraComponent = default;
			BattleWorldSnapshot battleWorldSnapshot = default;
			object obj2 = default;
			UnitView unitView = default;
			object obj4 = default;
			while (true)
			{
				object obj;
				object obj3;
				switch (num)
				{
				case 6:
					num2 = BattleViewActor.ParentIdOf((IActor)(((Game.Base.UniScript.TL.ActionClip)(clip)).actor));
					scene = BattleViewActor.Scene;
					if (num2 == 0)
					{
						obj = null;
						goto IL_03cb;
					}
					num = 11;
					break;
				case 7:
					BattleViewUtil.RestoreFaceLod((Game.Base.UniScript.TL.ActionClip)(clip));
					goto IL_014c;
				case 1:
					((CameraComponent)(cameraComponent)).SetPvpAnimationCamera(ref clip.regID, (((byte)(0))) != 0, (num2), (((byte)(0))) != 0, (CameraAnimationCruve)(null), (ECameraAnimationType)((int)clip.type), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (1913848805), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					goto IL_037b;
				case 3:
					if (((CLIP_CameraAnimationGroup)(clip)).bStart)
					{
						num = 12;
						break;
					}
					goto IL_037b;
				case 0:
					battleWorldSnapshot = (BattleWorldSnapshot)obj2;
					if (scene != null)
					{
						num = 17;
						break;
					}
					goto IL_037b;
				case 11:
					obj = UnitViewRegistry.ViewOf((num2));
					goto IL_03cb;
				case 4:
					((CameraComponent)(cameraComponent)).SwitchCamera((num2), (clip.NextCamConf), (((byte)(1))) != 0);
					goto IL_006c;
				case 8:
					unitView = (UnitView)obj4;
					if (num2 != 0)
					{
						num = 18;
						break;
					}
					obj3 = null;
					goto IL_03d9;
				case 14:
					if (((CameraComponent)(cameraComponent)).IsCurAnimationCamera((clip.regID)))
					{
						num = 3;
						break;
					}
					goto IL_037b;
				case 13:
					num = (clip.bIsPvpOpening ? 1 : 15);
					break;
				case 12:
					if ((UnityEngine.Object)(clip.CamAnimeCruve) != (UnityEngine.Object)(null))
					{
						num = 19;
						break;
					}
					goto IL_037b;
				case 10:
					((CameraComponent)(cameraComponent)).InvokeDelayChange();
					goto IL_006c;
				case 18:
				{
					Scene scene2 = scene;
					TraceRt.ViewEnter((206937360));
					obj3 = BattleWorldView.Read((Scene)(scene2));
					TraceRt.ViewExit();
					goto IL_03d9;
				}
				case 15:
					((CameraComponent)(cameraComponent)).SetAnimationCamera(ref clip.regID, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (num2), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (CameraAnimationCruve)(null), (ECameraAnimationType)((int)clip.type), (((byte)(1))) != 0, (1913848805), (((byte)(0))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (CinemachineBlendDefinition.Style)(0), (1913848805), (default));
					goto IL_037b;
				case 2:
					((CLIP_CameraAnimationGroup)(clip)).bStart = (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0;
					num = (clip.bSetNextCam ? 4 : 10);
					break;
				default:
					if (((CLIP_CameraAnimationGroup)(clip)).bStart)
					{
						num = 7;
						break;
					}
					goto IL_014c;
				case 9:
					cameraComponent = ((Entity)(scene)).GetComponent<CameraComponent>();
					if (clip.bExitOnStop)
					{
						num = 14;
						break;
					}
					goto IL_037b;
				case 19:
					if (((CameraAnimationCruve)(clip.CamAnimeCruve)).bVaild)
					{
						num = 2;
						break;
					}
					goto IL_037b;
				case 17:
					if (CLIP_CameraAnimationGroupHandler.UnitStillThere((num2), (UnitView)(unitView), (BattleWorldSnapshot)(battleWorldSnapshot)))
					{
						num = 9;
						break;
					}
					goto IL_037b;
				case 5:
					{
						TraceRt.ViewEnter((369239788));
						((AActionClipHandler<CLIP_CameraAnimationGroup>)(this)).OnExit((CLIP_CameraAnimationGroup)(clip));
						TraceRt.ViewExit();
						return;
					}
					IL_014c:
					num = 6;
					break;
					IL_006c:
					num = 13;
					break;
					IL_03cb:
					obj4 = obj;
					num = 8;
					break;
					IL_037b:
					num = 5;
					break;
					IL_03d9:
					obj2 = obj3;
					num = 0;
					break;
				}
			}
		}

		public unsafe override void OnRootDestroyed(CLIP_CameraAnimationGroup clip)
		{
			int num = 20;
			int num2 = default;
			UnitView unitView = default;
			BattleWorldSnapshot battleWorldSnapshot = default;
			Scene scene = default;
			object obj4 = default;
			CameraComponent cameraComponent = default;
			object obj = default;
			while (true)
			{
				object obj3;
				object obj2;
				switch (num)
				{
				case 0:
					if (CLIP_CameraAnimationGroupHandler.UnitStillThere((num2), (UnitView)(unitView), (BattleWorldSnapshot)(battleWorldSnapshot)))
					{
						num = 16;
						break;
					}
					goto IL_00c5;
				case 8:
					if (((CLIP_CameraAnimationGroup)(clip)).bStart)
					{
						num = 7;
						break;
					}
					goto IL_00c5;
				case 5:
					num2 = BattleViewActor.ParentIdOf((IActor)(((Game.Base.UniScript.TL.ActionClip)(clip)).actor));
					scene = BattleViewActor.Scene;
					if (num2 == 0)
					{
						obj3 = null;
						goto IL_03dc;
					}
					num = 10;
					break;
				case 12:
					BattleViewUtil.RestoreFaceLod((Game.Base.UniScript.TL.ActionClip)(clip));
					goto IL_0280;
				case 10:
					obj3 = UnitViewRegistry.ViewOf((num2));
					goto IL_03dc;
				default:
					if (((CLIP_CameraAnimationGroup)(clip)).bStart)
					{
						num = 12;
						break;
					}
					goto IL_0280;
				case 14:
					unitView = (UnitView)obj4;
					if (num2 != 0)
					{
						num = 11;
						break;
					}
					obj2 = null;
					goto IL_03ea;
				case 17:
					if (((CameraAnimationCruve)(clip.CamAnimeCruve)).bVaild)
					{
						num = 18;
						break;
					}
					goto IL_00c5;
				case 3:
					if (((CameraComponent)(cameraComponent)).IsCurAnimationCamera((clip.regID)))
					{
						num = 8;
						break;
					}
					goto IL_00c5;
				case 7:
					if ((UnityEngine.Object)(clip.CamAnimeCruve) != (UnityEngine.Object)(null))
					{
						num = 17;
						break;
					}
					goto IL_00c5;
				case 11:
				{
					Scene scene2 = scene;
					TraceRt.ViewEnter((338690976));
					obj2 = BattleWorldView.Read((Scene)(scene2));
					TraceRt.ViewExit();
					goto IL_03ea;
				}
				case 4:
					((CameraComponent)(cameraComponent)).InvokeDelayChange();
					goto IL_00e1;
				case 16:
					cameraComponent = ((Entity)(scene)).GetComponent<CameraComponent>();
					if (clip.bExitOnStop)
					{
						num = 3;
						break;
					}
					goto IL_00c5;
				case 15:
					((CameraComponent)(cameraComponent)).SwitchCamera((num2), (clip.NextCamConf), (((byte)(1))) != 0);
					goto IL_00e1;
				case 1:
					battleWorldSnapshot = (BattleWorldSnapshot)obj;
					if (scene != null)
					{
						num = 0;
						break;
					}
					goto IL_00c5;
				case 13:
					((CameraComponent)(cameraComponent)).SetAnimationCamera(ref clip.regID, (((byte)(0))) != 0, (num2), (((byte)(0))) != 0, (CameraAnimationCruve)(null), (ECameraAnimationType)((int)clip.type), (((byte)(1))) != 0, (1913848805), (((byte)(0))) != 0, (((byte)(0))) != 0, (CinemachineBlendDefinition.Style)(0), (1913848805), (default));
					goto IL_00c5;
				case 19:
					if (!CLIP_CameraAnimationGroupHandler.TeamInForceChange((BattleWorldSnapshot)(battleWorldSnapshot), (num2)))
					{
						num = 15;
						break;
					}
					goto IL_030d;
				case 6:
					((CameraComponent)(cameraComponent)).SetPvpAnimationCamera(ref clip.regID, (((byte)(0))) != 0, (num2), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (CameraAnimationCruve)(null), (ECameraAnimationType)((int)clip.type), (((byte)(1))) != 0, (1913848805), (((byte)(0))) != 0);
					goto IL_00c5;
				case 2:
					num = (clip.bIsPvpOpening ? 6 : 13);
					break;
				case 18:
					((CLIP_CameraAnimationGroup)(clip)).bStart = (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0;
					if (clip.bSetNextCam)
					{
						num = 19;
						break;
					}
					goto IL_030d;
				case 9:
					{
						TraceRt.ViewEnter((17309133));
						((AActionClipHandler<CLIP_CameraAnimationGroup>)(this)).OnRootDestroyed((CLIP_CameraAnimationGroup)(clip));
						TraceRt.ViewExit();
						return;
					}
					IL_03ea:
					obj = obj2;
					num = 1;
					break;
					IL_030d:
					num = 4;
					break;
					IL_00e1:
					num = 2;
					break;
					IL_0280:
					num = 5;
					break;
					IL_00c5:
					num = 9;
					break;
					IL_03dc:
					obj4 = obj3;
					num = 14;
					break;
				}
			}
		}

		private static void SwitchFaceLod(CLIP_CameraAnimationGroup clip, int lod)
		{
			BattleViewUtil.SwitchFaceLod((Game.Base.UniScript.TL.ActionClip)(clip), (lod));
		}

		private FP GetCurveTime(CLIP_CameraAnimationGroup clip, FP t)
		{
			return (t) + (((FP)(clip.startCutFrame)) * (EngineTime.fixedDeltaTime_Orignal));
		}

		private static bool UnitStillThere(int logicId, UnitView view, BattleWorldSnapshot snapshot)
		{
			return ((logicId != 0) ? ((snapshot != null) ? 2 : 0) : 1) switch
			{
				0 => view != null, 
				2 => ((((BattleWorldSnapshot)(snapshot)).UnitIndexOf((logicId)) < 0) ? 1 : 0) == 0, 
				_ => (byte)(0) != 0, 
			};
		}

		private static bool TeamInForceChange(BattleWorldSnapshot snapshot, int unitId)
		{
			int num = ((snapshot == null) ? 5 : 6);
			int num2 = default;
			int teamId = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num2 = ((BattleWorldSnapshot)(snapshot)).TeamIndexOf((teamId));
					num = ((num2 < 0) ? 4 : 7);
					break;
				case 3:
					teamId = result = ref ((BattleWorldSnapshot)(snapshot)).UnitAt((num3)).TeamId;
					num = ((teamId == 0) ? 2 : 0);
					break;
				default:
					return (byte)(0) != 0;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					return (byte)(0) != 0;
				case 1:
					return (byte)(0) != 0;
				case 6:
					num3 = ((BattleWorldSnapshot)(snapshot)).UnitIndexOf((unitId));
					num = ((num3 < ExprUtility.Multiply((-1691519837), (0))) ? 1 : 3);
					break;
				case 7:
					return ((BattleWorldSnapshot)(snapshot)).TeamAt((num2)).InForceChange;
				}
			}
		}
	}
}
