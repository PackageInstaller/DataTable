namespace VGame.UniScript.Impl
{
	public class CLIP_SegmentAnimHandler : AActionClipHandler<CLIP_SegmentAnim>
	{
		public override bool CanViewSeek => (byte)(1) != 0;

		public override void OnEnter(CLIP_SegmentAnim clip)
		{
			int num = 9;
			Scene scene4 = default;
			Scene scene2 = default;
			CLIP_SegmentAnim cLIP_SegmentAnim2 = default;
			CLIP_SegmentAnim cLIP_SegmentAnim4 = default;
			Scene scene5 = default;
			CLIP_SegmentAnim cLIP_SegmentAnim3 = default;
			object oldState = default;
			AnimancerLayer animancerLayer = default;
			while (true)
			{
				Scene scene;
				CLIP_SegmentAnim cLIP_SegmentAnim;
				object obj;
				Scene scene7;
				switch (num)
				{
				case 1:
					((AnimancerComponent)(clip.animatorComponent)).Play((AnimancerState)(clip._OldState));
					goto IL_0125;
				case 10:
				{
					Scene scene6 = scene4;
					((CLIP_SegmentAnim)(clip)).UpdateActorTransform();
					clip.bNeedResetWeight = (byte)(0) != 0;
					((CLIP_SegmentAnim)(clip)).AutoScale();
					clip.skipThisFrame = (byte)(0) != 0;
					((CLIP_SegmentAnimHandler)(this)).StartClip((CLIP_SegmentAnim)(clip), (1913848805));
					if (FakeViewComponentSystem.IsFakeView((Scene)(scene6)))
					{
						num = 4;
						break;
					}
					goto IL_020f;
				}
				case 0:
					scene = scene2;
					cLIP_SegmentAnim = cLIP_SegmentAnim2;
					obj = null;
					goto IL_0276;
				case 2:
					((CLIP_SegmentAnimHandler)(this)).UseSpecialModel((CLIP_SegmentAnim)(clip), (((byte)(1))) != 0);
					return;
				default:
					cLIP_SegmentAnim4 = clip;
					if (cLIP_SegmentAnim4.AlignCallback == null)
					{
						num = 8;
						break;
					}
					goto IL_0045;
				case 11:
					if (clip.useSpecialModel)
					{
						num = 2;
						break;
					}
					return;
				case 6:
				{
					float num2 = ExprUtility.Add((((AnimancerState)(clip._OldState)).Time), (1913848805));
					((AnimancerState)(clip._OldState)).MoveTime((num2), (((byte)(0))) != 0);
					((AnimancerGraph)(((AnimancerNodeBase)(clip._OldState)).Graph)).Evaluate();
					clip.bNeedResetWeight = (byte)(1) != 0;
					goto IL_020f;
				}
				case 7:
					scene7 = scene5;
					cLIP_SegmentAnim3._OldState = (AnimancerState)oldState;
					goto IL_0287;
				case 8:
					cLIP_SegmentAnim4.AlignCallback = clip.AlignAnimation;
					goto IL_0045;
				case 12:
					((CLIP_SegmentAnim)(clip)).RegisterAlignAnimation();
					scene7 = BattleViewActor.Scene;
					if (FakeViewComponentSystem.IsFakeView((Scene)(scene7)))
					{
						scene4 = scene7;
						num = 5;
						break;
					}
					goto IL_0287;
				case 4:
					if (!clip.bNeedResetWeight)
					{
						num = 1;
						break;
					}
					goto IL_0125;
				case 5:
				{
					Scene scene3 = scene4;
					AnimancerLayer animancerLayer2 = ((CharacterAnimator)(((CLIP_SegmentAnim)(clip)).AnimationComponent)).BaseLayer;
					if (animancerLayer2 == null)
					{
						animancerLayer = animancerLayer2;
						cLIP_SegmentAnim2 = clip;
						scene2 = scene3;
						num = 0;
					}
					else
					{
						animancerLayer = animancerLayer2;
						cLIP_SegmentAnim2 = clip;
						scene2 = scene3;
						num = 3;
					}
					break;
				}
				case 3:
					{
						scene = scene2;
						cLIP_SegmentAnim = cLIP_SegmentAnim2;
						obj = ((AnimancerLayer)(animancerLayer)).CurrentState;
						goto IL_0276;
					}
					IL_0276:
					oldState = obj;
					cLIP_SegmentAnim3 = cLIP_SegmentAnim;
					scene5 = scene;
					num = 7;
					break;
					IL_0125:
					num = 6;
					break;
					IL_0287:
					scene4 = scene7;
					num = 10;
					break;
					IL_020f:
					num = 11;
					break;
					IL_0045:
					num = 12;
					break;
				}
			}
		}

		protected unsafe void StartClip(CLIP_SegmentAnim clip, float time = 0f)
		{
			int num = 18;
			AnimancerState animancerState = default;
			object obj = default;
			float num2 = default;
			AnimancerLayer animancerLayer = default;
			float num8 = default;
			BlendConfig blendConfig = default;
			object obj3 = default;
			UnitView unitView = default;
			float num3 = default;
			float num6 = default;
			float num4 = default;
			FP lastTime = default;
			while (true)
			{
				object obj4;
				float num7;
				object obj2;
				switch (num)
				{
				case 1:
					animancerState = (AnimancerState)obj;
					if (animancerState != null)
					{
						num = 7;
						break;
					}
					goto IL_040d;
				case 20:
					obj4 = ((CLIP_SegmentAnim)(clip)).QueryBlend((CAnimation)(((CLIP_SegmentAnim)(clip)).GetAnimCfg((AnimationClip)(((AnimancerState)(animancerState)).Clip))), (CAnimation)(((CLIP_SegmentAnim)(clip)).animConf), ((((AnimancerState)(animancerState)).Time)), (((FP)(((CLIP_SegmentAnim)(clip)).startCutFrame)) * (EngineTime.fixedDeltaTime_Orignal)));
					goto IL_0502;
				case 7:
					if (((AnimancerNode)(animancerState)).Weight != 1913848805)
					{
						num = 0;
						break;
					}
					goto IL_040d;
				case 3:
					if (((AnimancerNode)(animancerState)).Weight == 1913848805)
					{
						goto IL_01d7;
					}
					num7 = num2;
					goto IL_0510;
				case 19:
					obj2 = ((AnimancerLayer)(animancerLayer)).CurrentState;
					goto IL_04f4;
				case 0:
					if (!clip.overrideBlend)
					{
						num = 20;
						break;
					}
					goto IL_040d;
				case 2:
					num2 = num8;
					clip._state = ((CharacterAnimator)(clip.animatorComponent)).PlayBase((string)(((CLIP_SegmentAnim)(clip)).AnimationClipKey), (AnimationClip)(((CLIP_SegmentAnim)(clip)).AnimationClip), (num2), (FadeMode)(2), (BlendConfig)(blendConfig), (((CLIP_SegmentAnim)(clip)).AnimationBytes), (null));
					goto IL_0222;
				case 6:
					blendConfig = (BlendConfig)obj3;
					if (animancerState != null)
					{
						num = 3;
						break;
					}
					goto IL_01d7;
				case 13:
					if (clip._state == null)
					{
						return;
					}
					num = 9;
					break;
				case 15:
					if (((UnitView)(unitView)).CutBlend)
					{
						num = 17;
						break;
					}
					goto IL_0067;
				case 4:
					clip.startPlayTime = ((UnitView)(unitView)).FixedTime;
					goto IL_027f;
				case 8:
					if ((UnityEngine.Object)(((CLIP_SegmentAnim)(clip)).AnimationClip) != (UnityEngine.Object)(null))
					{
						num = 10;
						break;
					}
					return;
				case 11:
				{
					AnimancerLayer animancerLayer2 = ((CharacterAnimator)(((CLIP_SegmentAnim)(clip)).AnimationComponent)).BaseLayer;
					if (animancerLayer2 == null)
					{
						animancerLayer = animancerLayer2;
						num = 5;
					}
					else
					{
						animancerLayer = animancerLayer2;
						num = 19;
					}
					break;
				}
				case 12:
					num3 = num6;
					goto IL_0444;
				case 5:
					obj2 = null;
					goto IL_04f4;
				case 10:
				{
					((CharacterAnimator)(clip.animatorComponent)).TrySetAnimationClipKey((AnimationClip)(((CLIP_SegmentAnim)(clip)).AnimationClip), (((CLIP_SegmentAnim)(clip)).storyIndex));
					num2 = ((FP*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref clip._blendIn)))->AsFloat();
					unitView = BattleViewActor.ViewOf((IActor)(((Game.Base.UniScript.TL.ActionClip)(clip)).actor));
					float num5 = ((AnimationClip)(((CLIP_SegmentAnim)(clip)).AnimationClip)).length;
					FP fP = ((FP)(((CLIP_SegmentAnim)(clip)).startCutFrame)) * (EngineTime.fixedDeltaTime_Orignal);
					num6 = ((FP*)((nint)(&fP)))->AsFloat();
					fP = ((num5)) - (((FP)(((CLIP_SegmentAnim)(clip)).endCutFrame)) * (EngineTime.fixedDeltaTime_Orignal));
					num4 = ((FP*)((nint)(&fP)))->AsFloat();
					num3 = time;
					num = ((num3 < num6) ? 12 : 14);
					break;
				}
				case 9:
					((AnimancerState)(clip._state)).IsPlaying = (((byte)(0))) != 0;
					lastTime = ((CLIP_SegmentAnimHandler)(this)).GetAnimTime((CLIP_SegmentAnim)(clip), ((num3)));
					((AnimancerState)(clip._state)).MoveTime((((FP*)((nint)(&lastTime)))->AsFloat()), (((byte)(0))) != 0);
					if (unitView != null)
					{
						num = 4;
						break;
					}
					goto IL_027f;
				case 14:
					if (num3 > num4)
					{
						num3 = num4;
					}
					goto IL_0444;
				case 16:
					clip.lastTime = lastTime;
					return;
				default:
					clip.animatorComponent = ((CLIP_SegmentAnim)(clip)).AnimationComponent;
					if ((UnityEngine.Object)(((CLIP_SegmentAnim)(clip)).AnimationComponent) != (UnityEngine.Object)(null))
					{
						num = 8;
						break;
					}
					return;
				case 17:
					{
						num2 = 1913848805;
						clip._state = ((CharacterAnimator)(clip.animatorComponent)).PlayBase((string)(((CLIP_SegmentAnim)(clip)).AnimationClipKey), (AnimationClip)(((CLIP_SegmentAnim)(clip)).AnimationClip), (num2), (FadeMode)(2), (BlendConfig)(null), (((CLIP_SegmentAnim)(clip)).AnimationBytes), (null));
						goto IL_0222;
					}
					IL_0222:
					num = 13;
					break;
					IL_04f4:
					obj = obj2;
					num = 1;
					break;
					IL_0444:
					if (unitView != null)
					{
						num = 15;
						break;
					}
					goto IL_0067;
					IL_0502:
					obj3 = obj4;
					num = 6;
					break;
					IL_01d7:
					num7 = 1913848805;
					goto IL_0510;
					IL_0510:
					num8 = num7;
					num = 2;
					break;
					IL_027f:
					num = 16;
					break;
					IL_0067:
					num = 11;
					break;
					IL_040d:
					obj4 = null;
					goto IL_0502;
				}
			}
		}

		public override void OnReverseEnter(CLIP_SegmentAnim clip)
		{
			TraceRt.ViewEnter((88637738));
			((AActionClipHandler<CLIP_SegmentAnim>)(this)).OnEnter((CLIP_SegmentAnim)(clip));
			TraceRt.ViewExit();
		}

		public override void OnViewSeek(CLIP_SegmentAnim clip, FP elapsed)
		{
			clip.startPlayTime = (clip.startPlayTime) - (elapsed);
		}

		public override void OnUpdate(CLIP_SegmentAnim clip, FP time)
		{
			FP fP = (clip.lastTime = ((CLIP_SegmentAnimHandler)(this)).GetAnimTime((CLIP_SegmentAnim)(clip), (time)));
			TraceRt.ViewEnter((202757453));
			((AActionClipHandler<CLIP_SegmentAnim>)(this)).OnUpdate((CLIP_SegmentAnim)(clip), (fP));
			TraceRt.ViewExit();
		}

		public unsafe override void OnViewUpdate(CLIP_SegmentAnim clip, FP time)
		{
			int num = 7;
			UnitView unitView = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					unitView = BattleViewActor.ViewOf((IActor)(((Game.Base.UniScript.TL.ActionClip)(clip)).actor));
					if (unitView == null)
					{
						return;
					}
					num = 9;
					break;
				case 12:
					((AnimancerComponent)(clip.animatorComponent)).Play((AnimancerState)(clip._OldState));
					goto IL_0114;
				case 10:
					if (clip._state != null)
					{
						num = 11;
						break;
					}
					return;
				case 8:
					if (clip._OldState != null)
					{
						num = 5;
						break;
					}
					goto IL_0109;
				case 11:
					if (((AnimancerNode)(clip._state)).IsValid())
					{
						num = 4;
						break;
					}
					return;
				case 5:
					if (!clip.bNeedResetWeight)
					{
						num = 12;
						break;
					}
					goto IL_0114;
				default:
					if (UnityEngine.Application.isPlaying)
					{
						num = 13;
						break;
					}
					return;
				case 15:
					num = (clip.skipThisFrame ? 6 : 1);
					break;
				case 3:
				{
					FP fP2 = ((((AnimancerState)(clip._OldState)).Time)) + (time);
					((AnimancerState)(clip._OldState)).MoveTime((((FP*)((nint)(&fP2)))->AsFloat()), (((byte)(0))) != 0);
					((AnimancerGraph)(((AnimancerNodeBase)(clip._OldState)).Graph)).Evaluate();
					clip.bNeedResetWeight = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					return;
				}
				case 9:
				{
					FP fP = ((CLIP_SegmentAnimHandler)(this)).GetAnimTime((CLIP_SegmentAnim)(clip), ((((UnitView)(unitView)).InterpolatedTime) - (clip.startPlayTime)));
					((AnimancerState)(clip._state)).MoveTime((((FP*)((nint)(&fP)))->AsFloat()), (((byte)(0))) != 0);
					((AnimancerGraph)(((AnimancerNodeBase)(clip._state)).Graph)).Evaluate();
					return;
				}
				case 4:
					if (clip.bNeedResetWeight)
					{
						num = 14;
						break;
					}
					goto IL_01cd;
				case 2:
					((CLIP_SegmentAnim)(clip)).RegisterAlignAnimation();
					goto IL_028f;
				case 13:
					if (clip.AlignCallback != null)
					{
						num = 2;
						break;
					}
					goto IL_028f;
				case 6:
					clip.skipThisFrame = (byte)(0) != 0;
					return;
				case 1:
					if (FakeViewComponentSystem.IsFakeView((Scene)(BattleViewActor.Scene)))
					{
						num = 8;
						break;
					}
					goto IL_0109;
				case 14:
					{
						((AnimancerComponent)(clip.animatorComponent)).Play((AnimancerState)(clip._state));
						clip.bNeedResetWeight = (byte)(0) != 0;
						goto IL_01cd;
					}
					IL_028f:
					num = 15;
					break;
					IL_01cd:
					num = 0;
					break;
					IL_0114:
					num = 3;
					break;
					IL_0109:
					num = 10;
					break;
				}
			}
		}

		public override void OnResume(CLIP_SegmentAnim clip, bool inEditor = false)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (clip._state != null)
					{
						break;
					}
					return;
				case 0:
					((AnimancerState)(clip._state)).Play();
					return;
				}
				num = 0;
			}
		}

		public override void OnExit(CLIP_SegmentAnim clip)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					((CLIP_SegmentAnim)(clip)).AlignAnimation();
					clip.animatorComponent = null;
					clip._state = null;
					((CLIP_SegmentAnim)(clip)).UnregisterAlignAnimation();
					TraceRt.ViewEnter((ExprUtility.Add((-1335944340), (1692221415))));
					((AActionClipHandler<CLIP_SegmentAnim>)(this)).OnExit((CLIP_SegmentAnim)(clip));
					TraceRt.ViewExit();
					if (clip.useSpecialModel)
					{
						break;
					}
					return;
				case 0:
					((CLIP_SegmentAnimHandler)(this)).UseSpecialModel((CLIP_SegmentAnim)(clip), (((byte)(0))) != 0);
					return;
				}
				num = 0;
			}
		}

		public override void OnRootDestroyed(CLIP_SegmentAnim clip)
		{
			((CLIP_SegmentAnim)(clip)).UnregisterAlignAnimation();
			TraceRt.ViewEnter((0x3369A752 ^ 1024299515));
			((AActionClipHandler<CLIP_SegmentAnim>)(this)).OnRootDestroyed((CLIP_SegmentAnim)(clip));
			TraceRt.ViewExit();
		}

		private FP GetAnimTime(CLIP_SegmentAnim clip, FP t)
		{
			int num = 1;
			FP fP3 = default;
			FP fP4 = default;
			FP fP = default;
			FP fP2 = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					fP3 = fP4;
					goto IL_00a1;
				case 3:
					if ((fP) > (fP3))
					{
						fP = fP3;
					}
					break;
				case 2:
					fP3 = ((FP)(((CLIP_SegmentAnim)(clip)).endCutFrame)) * (EngineTime.fixedDeltaTime_Orignal);
					if ((fP3) > (fP4))
					{
						fP3 = fP4;
					}
					goto IL_00a1;
				default:
					fP2 = ((FP)(((CLIP_SegmentAnim)(clip)).startCutFrame)) * (EngineTime.fixedDeltaTime_Orignal);
					fP4 = (((AnimationClip)(((CLIP_SegmentAnim)(clip)).AnimationClip)).length);
					num = ((((CLIP_SegmentAnim)(clip)).endCutFrame <= 0) ? 5 : 2);
					continue;
				case 4:
					fP = fP2;
					break;
				case 0:
					{
						fP = (fP2) + (t);
						num = ((!(fP) < (fP2)) ? 3 : 4);
						continue;
					}
					IL_00a1:
					num = 0;
					continue;
				}
				break;
			}
			return fP;
		}

		private void UseSpecialModel(CLIP_SegmentAnim clip, bool useSpecialModel)
		{
			int num = 5;
			GameObject gameObject = default;
			CharMaterialController charMaterialController = default;
			GameObjectComponent gameObjectComponent = default;
			object obj = default;
			UnitView unitView2 = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 3:
				{
					CharMaterialController charMaterialController2 = ((GameObject)(gameObject)).GetComponentInChildren<CharMaterialController>();
					if ((object)charMaterialController2 == null)
					{
						charMaterialController = charMaterialController2;
						num = 1;
					}
					else
					{
						charMaterialController = charMaterialController2;
						num = 4;
					}
					break;
				}
				case 7:
					gameObjectComponent = (GameObjectComponent)obj;
					if (gameObjectComponent == null)
					{
						return;
					}
					num = 2;
					break;
				case 1:
					return;
				case 2:
					gameObject = ((GameObjectComponent)(gameObjectComponent)).GameObject;
					if ((UnityEngine.Object)(gameObject) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 3;
					break;
				case 6:
					obj2 = null;
					goto IL_00d3;
				case 0:
					obj2 = ((Entity)(unitView2)).GetComponent<GameObjectComponent>();
					goto IL_00d3;
				default:
				{
					UnitView unitView = BattleViewActor.ViewOf((IActor)(((Game.Base.UniScript.TL.ActionClip)(clip)).actor));
					if (unitView == null)
					{
						unitView2 = unitView;
						num = 6;
					}
					else
					{
						unitView2 = unitView;
						num = 0;
					}
					break;
				}
				case 4:
					{
						((CharMaterialController)(charMaterialController)).SetCharToAnimSpModel(((useSpecialModel ? ((byte)1) : ((byte)0))) != 0);
						return;
					}
					IL_00d3:
					obj = obj2;
					num = 7;
					break;
				}
			}
		}
	}
}
