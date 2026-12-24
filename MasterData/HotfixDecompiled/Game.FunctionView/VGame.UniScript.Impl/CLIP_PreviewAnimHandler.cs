namespace VGame.UniScript.Impl
{
	public class CLIP_PreviewAnimHandler : AActionClipHandler<CLIP_PreviewAnim>
	{
		public override void OnEnter(CLIP_PreviewAnim clip)
		{
			int num = 7;
			CLIP_PreviewAnim cLIP_PreviewAnim = default;
			Scene scene2 = default;
			AnimancerLayer animancerLayer = default;
			CLIP_PreviewAnim cLIP_PreviewAnim3 = default;
			Scene scene5 = default;
			Scene scene6 = default;
			CLIP_PreviewAnim cLIP_PreviewAnim4 = default;
			object oldState = default;
			while (true)
			{
				Scene scene;
				Scene scene4;
				CLIP_PreviewAnim cLIP_PreviewAnim2;
				object obj;
				switch (num)
				{
				default:
					cLIP_PreviewAnim = clip;
					if (cLIP_PreviewAnim.AlignCallback == null)
					{
						num = 11;
						break;
					}
					goto IL_0042;
				case 6:
				{
					Scene scene3 = scene2;
					((CLIP_PreviewAnim)(clip)).UpdateActorTransform();
					clip.bNeedResetWeight = (byte)(0) != 0;
					((CLIP_PreviewAnim)(clip)).AutoScale();
					clip.skipThisFrame = (byte)(0) != 0;
					((CLIP_PreviewAnimHandler)(this)).StartClip((CLIP_PreviewAnim)(clip), (1913848805));
					if (FakeViewComponentSystem.IsFakeView((Scene)(scene3)))
					{
						num = 3;
						break;
					}
					goto IL_015d;
				}
				case 5:
				{
					Scene scene7 = scene2;
					AnimancerLayer animancerLayer2 = ((CharacterAnimator)(((CLIP_PreviewAnim)(clip)).AnimationComponent)).BaseLayer;
					if (animancerLayer2 == null)
					{
						animancerLayer = animancerLayer2;
						cLIP_PreviewAnim3 = clip;
						scene5 = scene7;
						num = 9;
					}
					else
					{
						animancerLayer = animancerLayer2;
						cLIP_PreviewAnim3 = clip;
						scene5 = scene7;
						num = 12;
					}
					break;
				}
				case 3:
					if (!clip.bNeedResetWeight)
					{
						num = 0;
						break;
					}
					goto IL_0237;
				case 1:
					scene = scene6;
					cLIP_PreviewAnim4._OldState = (AnimancerState)oldState;
					goto IL_0281;
				case 9:
					scene4 = scene5;
					cLIP_PreviewAnim2 = cLIP_PreviewAnim3;
					obj = null;
					goto IL_0270;
				case 12:
					scene4 = scene5;
					cLIP_PreviewAnim2 = cLIP_PreviewAnim3;
					obj = ((AnimancerLayer)(animancerLayer)).CurrentState;
					goto IL_0270;
				case 8:
					if (clip.useSpecialModel)
					{
						num = 10;
						break;
					}
					return;
				case 11:
					cLIP_PreviewAnim.AlignCallback = clip.AlignAnimation;
					goto IL_0042;
				case 2:
				{
					float num2 = ((AnimancerState)(clip._OldState)).Time + 1913848805;
					((AnimancerState)(clip._OldState)).MoveTime((num2), (((byte)(0))) != 0);
					((AnimancerGraph)(((AnimancerNodeBase)(clip._OldState)).Graph)).Evaluate();
					clip.bNeedResetWeight = (byte)(1) != 0;
					goto IL_015d;
				}
				case 4:
					((CLIP_PreviewAnim)(clip)).RegisterAlignAnimation();
					scene = BattleViewActor.Scene;
					if (FakeViewComponentSystem.IsFakeView((Scene)(scene)))
					{
						scene2 = scene;
						num = 5;
						break;
					}
					goto IL_0281;
				case 0:
					((AnimancerComponent)(clip.animatorComponent)).Play((AnimancerState)(clip._OldState));
					goto IL_0237;
				case 10:
					{
						((CLIP_PreviewAnimHandler)(this)).UseSpecialModel((CLIP_PreviewAnim)(clip), (((byte)(1))) != 0);
						return;
					}
					IL_0270:
					oldState = obj;
					cLIP_PreviewAnim4 = cLIP_PreviewAnim2;
					scene6 = scene4;
					num = 1;
					break;
					IL_0281:
					scene2 = scene;
					num = 6;
					break;
					IL_0042:
					num = 4;
					break;
					IL_0237:
					num = 2;
					break;
					IL_015d:
					num = 8;
					break;
				}
			}
		}

		protected unsafe void StartClip(CLIP_PreviewAnim clip, float time = 0f)
		{
			int num = 9;
			AnimancerLayer animancerLayer = default;
			AnimancerState animancerState = default;
			object obj4 = default;
			float num2 = default;
			UnitView unitView = default;
			FP lastTime = default;
			BlendConfig blendConfig = default;
			object obj2 = default;
			float num3 = default;
			while (true)
			{
				object obj3;
				float num4;
				object obj;
				switch (num)
				{
				case 0:
				{
					AnimancerLayer animancerLayer2 = ((CharacterAnimator)(((CLIP_PreviewAnim)(clip)).AnimationComponent)).BaseLayer;
					if (animancerLayer2 == null)
					{
						animancerLayer = animancerLayer2;
						num = 17;
					}
					else
					{
						animancerLayer = animancerLayer2;
						num = 11;
					}
					break;
				}
				case 12:
					if (((AnimancerNode)(animancerState)).Weight != 1913848805)
					{
						num = 5;
						break;
					}
					goto IL_0243;
				case 10:
					animancerState = (AnimancerState)obj4;
					if (animancerState != null)
					{
						num = 12;
						break;
					}
					goto IL_0243;
				case 11:
					obj3 = ((AnimancerLayer)(animancerLayer)).CurrentState;
					goto IL_040f;
				case 1:
					((CharacterAnimator)(clip.animatorComponent)).TrySetAnimationClipKey((AnimationClip)(((CLIP_PreviewAnim)(clip)).AnimationClip), (((CLIP_PreviewAnim)(clip)).storyIndex));
					num2 = ((FP*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref clip._blendIn)))->AsFloat();
					unitView = BattleViewActor.ViewOf((IActor)(((Game.Base.UniScript.TL.ActionClip)(clip)).actor));
					if (unitView != null)
					{
						num = 14;
						break;
					}
					goto IL_0088;
				case 15:
					num2 = 1913848805;
					clip._state = ((CharacterAnimator)(clip.animatorComponent)).PlayBase((string)(((CLIP_PreviewAnim)(clip)).AnimationClipKey), (AnimationClip)(((CLIP_PreviewAnim)(clip)).AnimationClip), (num2), (FadeMode)(2), (BlendConfig)(null), (((CLIP_PreviewAnim)(clip)).AnimationBytes), (null));
					goto IL_0385;
				case 17:
					obj3 = null;
					goto IL_040f;
				case 4:
					clip.startPlayTime = ((UnitView)(unitView)).FixedTime;
					goto IL_00d9;
				case 8:
					if (clip._state == null)
					{
						return;
					}
					num = 3;
					break;
				case 6:
					if (((AnimancerNode)(animancerState)).Weight == 1913848805)
					{
						goto IL_0190;
					}
					num4 = num2;
					goto IL_042b;
				case 14:
					if (((UnitView)(unitView)).CutBlend)
					{
						num = 15;
						break;
					}
					goto IL_0088;
				case 2:
					clip.lastTime = lastTime;
					return;
				case 16:
					if ((UnityEngine.Object)(((CLIP_PreviewAnim)(clip)).AnimationClip) != (UnityEngine.Object)(null))
					{
						num = 1;
						break;
					}
					return;
				case 3:
					((AnimancerState)(clip._state)).IsPlaying = (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0;
					lastTime = ((CLIP_PreviewAnimHandler)(this)).GetAnimTime((CLIP_PreviewAnim)(clip), ((time)));
					((AnimancerState)(clip._state)).MoveTime((((FP*)((nint)(&lastTime)))->AsFloat()), (((byte)(0))) != 0);
					if (unitView != null)
					{
						num = 4;
						break;
					}
					goto IL_00d9;
				case 5:
					if (!clip.overrideBlend)
					{
						num = 7;
						break;
					}
					goto IL_0243;
				default:
					clip.animatorComponent = ((CLIP_PreviewAnim)(clip)).AnimationComponent;
					if ((UnityEngine.Object)(((CLIP_PreviewAnim)(clip)).AnimationComponent) != (UnityEngine.Object)(null))
					{
						num = 16;
						break;
					}
					return;
				case 18:
					blendConfig = (BlendConfig)obj2;
					if (animancerState != null)
					{
						num = 6;
						break;
					}
					goto IL_0190;
				case 13:
					num2 = num3;
					clip._state = ((CharacterAnimator)(clip.animatorComponent)).PlayBase((string)(((CLIP_PreviewAnim)(clip)).AnimationClipKey), (AnimationClip)(((CLIP_PreviewAnim)(clip)).AnimationClip), (num2), (FadeMode)(2), (BlendConfig)(blendConfig), (((CLIP_PreviewAnim)(clip)).AnimationBytes), (null));
					goto IL_0385;
				case 7:
					{
						obj = ((CLIP_PreviewAnim)(clip)).QueryBlend((CAnimation)(((CLIP_PreviewAnim)(clip)).GetAnimCfg((AnimationClip)(((AnimancerState)(animancerState)).Clip))), (CAnimation)(((CLIP_PreviewAnim)(clip)).animConf), ((((AnimancerState)(animancerState)).Time)), (((FP)(clip.startCutFrame)) * (EngineTime.fixedDeltaTime_Orignal)));
						goto IL_041d;
					}
					IL_0243:
					obj = null;
					goto IL_041d;
					IL_0088:
					num = 0;
					break;
					IL_040f:
					obj4 = obj3;
					num = 10;
					break;
					IL_041d:
					obj2 = obj;
					num = 18;
					break;
					IL_0190:
					num4 = 1913848805;
					goto IL_042b;
					IL_042b:
					num3 = num4;
					num = 13;
					break;
					IL_00d9:
					num = 2;
					break;
					IL_0385:
					num = 8;
					break;
				}
			}
		}

		public override void OnReverseEnter(CLIP_PreviewAnim clip)
		{
			TraceRt.ViewEnter((224560104));
			((AActionClipHandler<CLIP_PreviewAnim>)(this)).OnEnter((CLIP_PreviewAnim)(clip));
			TraceRt.ViewExit();
		}

		public override void OnUpdate(CLIP_PreviewAnim clip, FP time)
		{
			FP fP = (clip.lastTime = ((CLIP_PreviewAnimHandler)(this)).GetAnimTime((CLIP_PreviewAnim)(clip), (time)));
			TraceRt.ViewEnter((119451024));
			((AActionClipHandler<CLIP_PreviewAnim>)(this)).OnUpdate((CLIP_PreviewAnim)(clip), (fP));
			TraceRt.ViewExit();
		}

		public unsafe override void OnViewUpdate(CLIP_PreviewAnim clip, FP time)
		{
			int num = 10;
			UnitView unitView = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					clip.skipThisFrame = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					return;
				case 13:
				{
					FP fP2 = ((((AnimancerState)(clip._OldState)).Time)) + (time);
					((AnimancerState)(clip._OldState)).MoveTime((((FP*)((nint)(&fP2)))->AsFloat()), (((byte)(0))) != 0);
					((AnimancerGraph)(((AnimancerNodeBase)(clip._OldState)).Graph)).Evaluate();
					clip.bNeedResetWeight = (byte)(1) != 0;
					return;
				}
				case 2:
				{
					FP fP = ((CLIP_PreviewAnimHandler)(this)).GetAnimTime((CLIP_PreviewAnim)(clip), ((((UnitView)(unitView)).InterpolatedTime) - (clip.startPlayTime)));
					((AnimancerState)(clip._state)).MoveTime((((FP*)((nint)(&fP)))->AsFloat()), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					((AnimancerGraph)(((AnimancerNodeBase)(clip._state)).Graph)).Evaluate();
					return;
				}
				case 15:
					if (FakeViewComponentSystem.IsFakeView((Scene)(BattleViewActor.Scene)))
					{
						num = 7;
						break;
					}
					goto IL_0061;
				case 9:
					unitView = BattleViewActor.ViewOf((IActor)(((Game.Base.UniScript.TL.ActionClip)(clip)).actor));
					if (unitView != null)
					{
						num = 2;
						break;
					}
					return;
				case 14:
					if (((AnimancerNode)(clip._state)).IsValid())
					{
						num = 11;
						break;
					}
					return;
				case 4:
					if (!clip.bNeedResetWeight)
					{
						num = 0;
						break;
					}
					goto IL_02ef;
				case 1:
					if (clip._state != null)
					{
						num = 14;
						break;
					}
					return;
				case 12:
					((AnimancerComponent)(clip.animatorComponent)).Play((AnimancerState)(clip._state));
					clip.bNeedResetWeight = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					goto IL_0105;
				case 8:
					num = (clip.skipThisFrame ? 3 : 15);
					break;
				case 5:
					((CLIP_PreviewAnim)(clip)).RegisterAlignAnimation();
					goto IL_02bf;
				case 0:
					((AnimancerComponent)(clip.animatorComponent)).Play((AnimancerState)(clip._OldState));
					goto IL_02ef;
				case 11:
					if (clip.bNeedResetWeight)
					{
						num = 12;
						break;
					}
					goto IL_0105;
				case 6:
					if (clip.AlignCallback != null)
					{
						num = 5;
						break;
					}
					goto IL_02bf;
				case 7:
					if (clip._OldState != null)
					{
						num = 4;
						break;
					}
					goto IL_0061;
				default:
					{
						if (UnityEngine.Application.isPlaying)
						{
							num = 6;
							break;
						}
						return;
					}
					IL_02ef:
					num = 13;
					break;
					IL_02bf:
					num = 8;
					break;
					IL_0105:
					num = 9;
					break;
					IL_0061:
					num = 1;
					break;
				}
			}
		}

		public override void OnResume(CLIP_PreviewAnim clip, bool inEditor = false)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					((AnimancerState)(clip._state)).Play();
					return;
				}
				if (clip._state != null)
				{
					num = 0;
					continue;
				}
				return;
			}
		}

		public override void OnExit(CLIP_PreviewAnim clip)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					((CLIP_PreviewAnim)(clip)).AlignAnimation();
					clip.animatorComponent = null;
					clip._state = null;
					((CLIP_PreviewAnim)(clip)).UnregisterAlignAnimation();
					TraceRt.ViewEnter((208054710));
					((AActionClipHandler<CLIP_PreviewAnim>)(this)).OnExit((CLIP_PreviewAnim)(clip));
					TraceRt.ViewExit();
					if (clip.useSpecialModel)
					{
						break;
					}
					return;
				case 0:
					((CLIP_PreviewAnimHandler)(this)).UseSpecialModel((CLIP_PreviewAnim)(clip), (((byte)(0))) != 0);
					return;
				}
				num = 0;
			}
		}

		public override void OnRootDestroyed(CLIP_PreviewAnim clip)
		{
			((CLIP_PreviewAnim)(clip)).UnregisterAlignAnimation();
			TraceRt.ViewEnter((465136896));
			((AActionClipHandler<CLIP_PreviewAnim>)(this)).OnRootDestroyed((CLIP_PreviewAnim)(clip));
			TraceRt.ViewExit();
		}

		private FP GetAnimTime(CLIP_PreviewAnim clip, FP t)
		{
			return (t) + (((FP)(clip.startCutFrame)) * (EngineTime.fixedDeltaTime_Orignal));
		}

		private void UseSpecialModel(CLIP_PreviewAnim clip, bool useSpecialModel)
		{
			int num = 0;
			GameObject gameObject = default;
			GameObjectComponent gameObjectComponent = default;
			object obj = default;
			CharMaterialController charMaterialController = default;
			UnitView unitView2 = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 4:
					gameObject = ((GameObjectComponent)(gameObjectComponent)).GameObject;
					if ((UnityEngine.Object)(gameObject) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 3;
					break;
				case 2:
					gameObjectComponent = (GameObjectComponent)obj;
					if (gameObjectComponent == null)
					{
						return;
					}
					num = 4;
					break;
				case 3:
				{
					CharMaterialController charMaterialController2 = ((GameObject)(gameObject)).GetComponentInChildren<CharMaterialController>();
					if ((object)charMaterialController2 == null)
					{
						charMaterialController = charMaterialController2;
						num = 6;
					}
					else
					{
						charMaterialController = charMaterialController2;
						num = 1;
					}
					break;
				}
				case 7:
					obj2 = null;
					goto IL_00c4;
				case 5:
					obj2 = ((Entity)(unitView2)).GetComponent<GameObjectComponent>();
					goto IL_00c4;
				default:
				{
					UnitView unitView = BattleViewActor.ViewOf((IActor)(((Game.Base.UniScript.TL.ActionClip)(clip)).actor));
					if (unitView == null)
					{
						unitView2 = unitView;
						num = 7;
					}
					else
					{
						unitView2 = unitView;
						num = 5;
					}
					break;
				}
				case 6:
					return;
				case 1:
					{
						((CharMaterialController)(charMaterialController)).SetCharToAnimSpModel(((useSpecialModel ? ((byte)1) : ((byte)0))) != 0);
						return;
					}
					IL_00c4:
					obj = obj2;
					num = 2;
					break;
				}
			}
		}
	}
}
