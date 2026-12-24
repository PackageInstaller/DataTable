namespace VGame.UniScript.Impl
{
	public class CLIP_PlayAnimationViewHandler : IClipPlayAnimationPresentation
	{
		public bool OnInitialize(CLIP_PlayAnimation clip)
		{
			clip.lastViewTime = (FP)(ExprUtility.Multiply((-1691519837), (0)));
			return (byte)(1) != 0;
		}

		public void OnEnter(CLIP_PlayAnimation clip, string variantEffectKey, FP startPlayTime)
		{
			int num = 19;
			Scene scene4 = default;
			BattleWorldSnapshot battleWorldSnapshot = default;
			UnitView unitView = default;
			Scene scene8 = default;
			CLIP_PlayAnimationView cLIP_PlayAnimationView7 = default;
			Scene scene7 = default;
			CLIP_PlayAnimationView cLIP_PlayAnimationView6 = default;
			Scene scene3 = default;
			CharacterAnimator characterAnimator2 = default;
			AnimancerLayer animancerLayer = default;
			CLIP_PlayAnimationView cLIP_PlayAnimationView3 = default;
			Scene scene2 = default;
			CLIP_PlayAnimationView cLIP_PlayAnimationView = default;
			object oldState = default;
			while (true)
			{
				Scene scene5;
				Scene scene6;
				CLIP_PlayAnimationView cLIP_PlayAnimationView5;
				object obj;
				Scene scene;
				switch (num)
				{
				case 0:
					scene5 = scene4;
					if (((BattleWorldSnapshot)(battleWorldSnapshot)).MyTeamId != ((UnitView)(unitView)).Group)
					{
						scene4 = scene5;
						num = 14;
						break;
					}
					goto IL_0695;
				case 15:
					if (((AnimancerNode)(((CLIP_PlayAnimation)(clip)).GetAnimationView()._OldState)).IsValid())
					{
						num = 12;
						break;
					}
					goto IL_01ab;
				case 5:
					scene6 = scene8;
					cLIP_PlayAnimationView5 = cLIP_PlayAnimationView7;
					obj = null;
					goto IL_063d;
				case 21:
					if (clip.useSpecialModel)
					{
						num = 3;
						break;
					}
					goto IL_00dd;
				case 10:
					scene6 = scene7;
					cLIP_PlayAnimationView5 = cLIP_PlayAnimationView6;
					obj = null;
					goto IL_063d;
				case 17:
				{
					scene5 = scene3;
					unitView = BattleViewActor.ViewOf((IActor)(((Game.Base.UniScript.TL.ActionClip)(clip)).actor));
					((CLIP_PlayAnimation)(clip)).GetAnimationView().FinalAnimationClipConfigId = ((CLIP_PlayAnimation)(clip)).animationClipConfigId;
					((CLIP_PlayAnimation)(clip)).GetAnimationView().FinalAnimationClip = ((CLIP_PlayAnimationView)(((CLIP_PlayAnimation)(clip)).GetAnimationView())).AnimationClip;
					CLIP_PlayAnimationView cLIP_PlayAnimationView4 = ((CLIP_PlayAnimation)(clip)).GetAnimationView();
					TraceRt.ViewEnter((20327851));
					string finalAnimationClipKey2 = ((CLIP_PlayAnimation)(clip)).AnimationClipKey;
					TraceRt.ViewExit();
					cLIP_PlayAnimationView4.FinalAnimationClipKey = finalAnimationClipKey2;
					if (unitView != null)
					{
						scene4 = scene5;
						num = 11;
						break;
					}
					goto IL_0695;
				}
				case 11:
				{
					scene5 = scene4;
					((GameObjectComponent)(((Entity)(unitView)).GetComponent<GameObjectComponent>())).bTransformHeld = (((byte)(1))) != 0;
					((EventDispatcherComponent)(((Entity)(unitView)).GetComponent<EventDispatcherComponent>())).RegisterEvent<Evt_AfterGameObjectCreate>((System.Action)(new System.Action(clip.OnSetGameObject)), (((byte)(0))) != 0);
					Scene scene12 = BattleViewActor.Scene;
					TraceRt.ViewEnter((114109522));
					BattleWorldSnapshot battleWorldSnapshot2 = BattleWorldView.Read((Scene)(scene12));
					TraceRt.ViewExit();
					battleWorldSnapshot = battleWorldSnapshot2;
					if (battleWorldSnapshot != null)
					{
						scene4 = scene5;
						num = 0;
						break;
					}
					goto IL_0695;
				}
				case 20:
				{
					float num2 = ((AnimancerState)(((CLIP_PlayAnimation)(clip)).GetAnimationView()._OldState)).Time + 1913848805;
					((AnimancerState)(((CLIP_PlayAnimation)(clip)).GetAnimationView()._OldState)).MoveTime((num2), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					((AnimancerGraph)(((AnimancerNodeBase)(((CLIP_PlayAnimation)(clip)).GetAnimationView()._OldState)).Graph)).Evaluate();
					((CLIP_PlayAnimation)(clip)).GetAnimationView().bNeedResetWeight = (byte)(1) != 0;
					goto IL_01ab;
				}
				case 12:
					if (!((CLIP_PlayAnimation)(clip)).GetAnimationView().bNeedResetWeight)
					{
						num = 13;
						break;
					}
					goto IL_00f5;
				case 6:
				{
					Scene scene11 = scene7;
					CLIP_PlayAnimationView cLIP_PlayAnimationView9 = cLIP_PlayAnimationView6;
					AnimancerLayer animancerLayer2 = ((CharacterAnimator)(characterAnimator2)).BaseLayer;
					if (animancerLayer2 == null)
					{
						animancerLayer = animancerLayer2;
						cLIP_PlayAnimationView7 = cLIP_PlayAnimationView9;
						scene8 = scene11;
						num = 5;
					}
					else
					{
						animancerLayer = animancerLayer2;
						cLIP_PlayAnimationView7 = cLIP_PlayAnimationView9;
						scene8 = scene11;
						num = 9;
					}
					break;
				}
				case 8:
				{
					Scene scene10 = scene3;
					CLIP_PlayAnimationView cLIP_PlayAnimationView8 = ((CLIP_PlayAnimation)(clip)).GetAnimationView();
					CharacterAnimator characterAnimator = ((CLIP_PlayAnimationView)(((CLIP_PlayAnimation)(clip)).GetAnimationView())).AnimationComponent;
					if ((object)characterAnimator == null)
					{
						characterAnimator2 = characterAnimator;
						cLIP_PlayAnimationView6 = cLIP_PlayAnimationView8;
						scene7 = scene10;
						num = 10;
					}
					else
					{
						characterAnimator2 = characterAnimator;
						cLIP_PlayAnimationView6 = cLIP_PlayAnimationView8;
						scene7 = scene10;
						num = 6;
					}
					break;
				}
				case 4:
				{
					Scene scene9 = scene4;
					clip.variantEffectKey = variantEffectKey;
					((CLIP_PlayAnimation)(clip)).GetAnimationView().bNeedResetWeight = (byte)(0) != 0;
					clip.skipThisFrame = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					((CLIP_PlayAnimation)(clip)).StartClip((1913848805), (startPlayTime));
					if (FakeViewComponentSystem.IsFakeView((Scene)(scene9)))
					{
						num = 1;
						break;
					}
					goto IL_01ab;
				}
				case 9:
					scene6 = scene8;
					cLIP_PlayAnimationView5 = cLIP_PlayAnimationView7;
					obj = ((AnimancerLayer)(animancerLayer)).CurrentState;
					goto IL_063d;
				case 3:
					((CLIP_PlayAnimationViewHandler)(this)).UseSpecialModel((CLIP_PlayAnimation)(clip), (((byte)(1))) != 0);
					goto IL_00dd;
				case 1:
					if (((CLIP_PlayAnimation)(clip)).GetAnimationView()._OldState != null)
					{
						num = 15;
						break;
					}
					goto IL_01ab;
				case 14:
				{
					scene5 = scene4;
					TraceRt.ViewEnter((294892241));
					string text = ((CLIP_PlayAnimation)(clip)).AnimationClipKey_enemy;
					TraceRt.ViewExit();
					if (!((string)(text)).IsNullOrWhitespace())
					{
						scene4 = scene5;
						num = 2;
						break;
					}
					goto IL_0695;
				}
				default:
					((CLIP_PlayAnimation)(clip)).GetAnimationView().blendShapeTriggeredStates.Clear();
					((CLIP_PlayAnimation)(clip)).GetAnimationView().cachedSkinRenderers = null;
					((CLIP_PlayAnimation)(clip)).GetAnimationView().cachedParentId = 0;
					((CLIP_PlayAnimation)(clip)).GetAnimationView().entered = (byte)(1) != 0;
					cLIP_PlayAnimationView3 = ((CLIP_PlayAnimation)(clip)).GetAnimationView();
					if (cLIP_PlayAnimationView3.AlignCallback == null)
					{
						num = 16;
						break;
					}
					goto IL_04f6;
				case 13:
					((AnimancerComponent)(((CLIP_PlayAnimation)(clip)).GetAnimationView().animatorComponent)).Play((AnimancerState)(((CLIP_PlayAnimation)(clip)).GetAnimationView()._OldState));
					goto IL_00f5;
				case 16:
					cLIP_PlayAnimationView3.AlignCallback = clip.AlignAnimation;
					goto IL_04f6;
				case 2:
				{
					scene5 = scene4;
					((CLIP_PlayAnimation)(clip)).GetAnimationView().FinalAnimationClipConfigId = ((CLIP_PlayAnimation)(clip)).animationClipConfigId_enemy;
					((CLIP_PlayAnimation)(clip)).GetAnimationView().FinalAnimationClip = ((CLIP_PlayAnimationView)(((CLIP_PlayAnimation)(clip)).GetAnimationView())).AnimationClip_Enemy;
					CLIP_PlayAnimationView cLIP_PlayAnimationView2 = ((CLIP_PlayAnimation)(clip)).GetAnimationView();
					TraceRt.ViewEnter((ExprUtility.Add((947733862), (-874550697))));
					string finalAnimationClipKey = ((CLIP_PlayAnimation)(clip)).AnimationClipKey_enemy;
					TraceRt.ViewExit();
					cLIP_PlayAnimationView2.FinalAnimationClipKey = finalAnimationClipKey;
					goto IL_0695;
				}
				case 7:
					((CLIP_PlayAnimationView)(((CLIP_PlayAnimation)(clip)).GetAnimationView())).RegisterAlignAnimation();
					scene = BattleViewActor.Scene;
					if (FakeViewComponentSystem.IsFakeView((Scene)(scene)))
					{
						scene3 = scene;
						num = 8;
						break;
					}
					goto IL_064f;
				case 18:
					scene = scene2;
					cLIP_PlayAnimationView._OldState = (AnimancerState)oldState;
					goto IL_064f;
				case 22:
					{
						((CLIP_PlayAnimationViewHandler)(this)).ApplyCullingMode((CLIP_PlayAnimation)(clip));
						return;
					}
					IL_0695:
					scene4 = scene5;
					num = 4;
					break;
					IL_064f:
					scene3 = scene;
					num = 17;
					break;
					IL_04f6:
					num = 7;
					break;
					IL_01ab:
					num = 21;
					break;
					IL_00dd:
					num = 22;
					break;
					IL_063d:
					oldState = obj;
					cLIP_PlayAnimationView = cLIP_PlayAnimationView5;
					scene2 = scene6;
					num = 18;
					break;
					IL_00f5:
					num = 20;
					break;
				}
			}
		}

		public void OnUpdate(CLIP_PlayAnimation clip, FP time)
		{
		}

		public unsafe void OnViewUpdate(CLIP_PlayAnimation clip, FP time)
		{
			int num = 11;
			UnitView unitView = default;
			while (true)
			{
				switch (num)
				{
				case 10:
					if (((AnimancerNode)(((CLIP_PlayAnimation)(clip)).GetAnimationView()._state)).IsValid())
					{
						num = 12;
						break;
					}
					return;
				case 8:
					((AnimancerComponent)(((CLIP_PlayAnimation)(clip)).GetAnimationView().animatorComponent)).Play((AnimancerState)(((CLIP_PlayAnimation)(clip)).GetAnimationView()._state));
					((CLIP_PlayAnimation)(clip)).GetAnimationView().bNeedResetWeight = (byte)(0) != 0;
					goto IL_0260;
				case 2:
					if (FakeViewComponentSystem.IsFakeView((Scene)(BattleViewActor.Scene)))
					{
						num = 0;
						break;
					}
					goto IL_028f;
				case 9:
					((CLIP_PlayAnimationView)(((CLIP_PlayAnimation)(clip)).GetAnimationView())).RegisterAlignAnimation();
					goto IL_0234;
				case 4:
				{
					FP fP = ((((AnimancerState)(((CLIP_PlayAnimation)(clip)).GetAnimationView()._OldState)).Time)) + (time);
					((AnimancerState)(((CLIP_PlayAnimation)(clip)).GetAnimationView()._OldState)).MoveTime((((FP*)((nint)(&fP)))->AsFloat()), (((byte)(0))) != 0);
					((AnimancerGraph)(((AnimancerNodeBase)(((CLIP_PlayAnimation)(clip)).GetAnimationView()._OldState)).Graph)).Evaluate();
					((CLIP_PlayAnimation)(clip)).GetAnimationView().bNeedResetWeight = (byte)(1) != 0;
					return;
				}
				case 3:
					clip.skipThisFrame = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					return;
				case 14:
					if (((AnimancerNode)(((CLIP_PlayAnimation)(clip)).GetAnimationView()._OldState)).IsValid())
					{
						num = 4;
						break;
					}
					goto IL_028f;
				default:
					clip.lastViewTime = time;
					if (UnityEngine.Application.isPlaying)
					{
						num = 13;
						break;
					}
					return;
				case 12:
					if (((CLIP_PlayAnimation)(clip)).GetAnimationView().bNeedResetWeight)
					{
						num = 8;
						break;
					}
					goto IL_0260;
				case 0:
					if (((CLIP_PlayAnimation)(clip)).GetAnimationView()._OldState != null)
					{
						num = 14;
						break;
					}
					goto IL_028f;
				case 13:
					if (((CLIP_PlayAnimation)(clip)).GetAnimationView().AlignCallback != null)
					{
						num = 9;
						break;
					}
					goto IL_0234;
				case 7:
				{
					FP fP2 = TSMath.Max((FP.Zero), ((((UnitView)(unitView)).InterpolatedTime) - (clip.startPlayTime)));
					FP fP3 = ((CLIP_PlayAnimation)(clip)).GetAnimTime((fP2));
					((AnimancerState)(((CLIP_PlayAnimation)(clip)).GetAnimationView()._state)).MoveTime((((FP*)((nint)(&fP3)))->AsFloat()), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					return;
				}
				case 5:
					num = ((!clip.skipThisFrame) ? 2 : 3);
					break;
				case 1:
					if (((CLIP_PlayAnimation)(clip)).GetAnimationView()._state != null)
					{
						num = 10;
						break;
					}
					return;
				case 6:
					{
						unitView = BattleViewActor.ViewOf((IActor)(((Game.Base.UniScript.TL.ActionClip)(clip)).actor));
						if (unitView == null)
						{
							return;
						}
						num = 7;
						break;
					}
					IL_0234:
					num = 5;
					break;
					IL_028f:
					num = 1;
					break;
					IL_0260:
					num = 6;
					break;
				}
			}
		}

		public void OnResume(CLIP_PlayAnimation clip, bool inEditor = false)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (((CLIP_PlayAnimation)(clip)).GetAnimationView()._state != null)
					{
						break;
					}
					return;
				case 0:
					((AnimancerState)(((CLIP_PlayAnimation)(clip)).GetAnimationView()._state)).Play();
					return;
				}
				num = 0;
			}
		}

		public unsafe void OnSeek(CLIP_PlayAnimation clip, FP elapsed)
		{
			int num3 = default;
			BattleWorldSnapshot battleWorldSnapshot2 = default;
			int num4 = default;
			UnitView unitView = default;
						goto __obf_state_39_default;
			__obf_state_39_0:
				num3 = result = ref ((BattleWorldSnapshot)(battleWorldSnapshot2)).UnitAt((num4)).FormState;
				goto IL_00b8;
			__obf_state_39_3:
				if (((BattleWorldSnapshot)(battleWorldSnapshot2)).TryGetUnitIndex((((UnitView)(unitView)).LogicId), out *(int*)((UIntPtr)(&num4))))
				{
					goto __obf_state_39_0;
				}
				goto IL_00b8;
			__obf_state_39_2:
				{
					num3 = 0;
					Scene scene = BattleViewActor.Scene;
					TraceRt.ViewEnter((521949156));
					BattleWorldSnapshot battleWorldSnapshot = BattleWorldView.Read((Scene)(scene));
					TraceRt.ViewExit();
					battleWorldSnapshot2 = battleWorldSnapshot;
					if (battleWorldSnapshot2 != null)
					{
						goto __obf_state_39_3;
					}
					goto IL_00b8;
				}
			__obf_state_39_default:
				unitView = BattleViewActor.ViewOf((IActor)(((Game.Base.UniScript.TL.ActionClip)(clip)).actor));
				if (unitView == null)
				{
					return;
				}
				goto __obf_state_39_2;
			__obf_state_39_4:
				{
					((CLIP_PlayAnimationViewHandler)(this)).OnInitialize((CLIP_PlayAnimation)(clip));
					bool flag = ((UnitView)(unitView)).CutBlend;
					((UnitView)(unitView)).CutBlend = (((byte)(1))) != 0;
					int num2 = num3;
					TraceRt.ViewEnter((396607902));
					string text = CLIP_PlayAnimationHandler.VariantEffectKey((CLIP_PlayAnimation)(clip), (num2));
					TraceRt.ViewExit();
					((CLIP_PlayAnimationViewHandler)(this)).OnEnter((CLIP_PlayAnimation)(clip), (string)(text), ((((UnitView)(unitView)).FixedTime) - (elapsed)));
					((UnitView)(unitView)).CutBlend = ((flag ? ((byte)1) : ((byte)0))) != 0;
					return;
				}
			IL_00b8:
				goto __obf_state_39_4;


		}

		public void OnExit(CLIP_PlayAnimation clip, FP alignTime)
		{
			int num = 4;
			GameObject gameObject = default;
			CharacterEffect characterEffect = default;
			while (true)
			{
				switch (num)
				{
				default:
				{
					GameObject gameObject2 = ((IActor)(((Game.Base.UniScript.TL.ActionClip)(clip)).actor)).GameObject();
					if ((object)gameObject2 == null)
					{
						gameObject = gameObject2;
						num = 0;
					}
					else
					{
						gameObject = gameObject2;
						num = 2;
					}
					break;
				}
				case 7:
					((CLIP_PlayAnimationViewHandler)(this)).UseSpecialModel((CLIP_PlayAnimation)(clip), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					goto IL_0088;
				case 0:
				case 1:
					num = 6;
					break;
				case 2:
				{
					CharacterEffect characterEffect2 = ((GameObject)(gameObject)).GetComponent<CharacterEffect>();
					if ((object)characterEffect2 == null)
					{
						characterEffect = characterEffect2;
						num = 1;
					}
					else
					{
						characterEffect = characterEffect2;
						num = 5;
					}
					break;
				}
				case 6:
				{
					((CLIP_PlayAnimation)(clip)).ClearEffectCharSorting();
					((CLIP_PlayAnimation)(clip)).AlignAnimation((alignTime));
					((CLIP_PlayAnimationViewHandler)(this)).RestoreCullingMode((CLIP_PlayAnimation)(clip));
					((CLIP_PlayAnimation)(clip)).GetAnimationView().animatorComponent = null;
					((CLIP_PlayAnimation)(clip)).GetAnimationView()._state = null;
					((CLIP_PlayAnimation)(clip)).GetAnimationView().entered = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					UnitView unitView = BattleViewActor.ViewOf((IActor)(((Game.Base.UniScript.TL.ActionClip)(clip)).actor));
					((CLIP_PlayAnimationView)(((CLIP_PlayAnimation)(clip)).GetAnimationView())).UnregisterAlignAnimation();
					CLIP_PlayAnimationViewHandler.ReleaseView((CLIP_PlayAnimation)(clip), (UnitView)(unitView));
					if (clip.useSpecialModel)
					{
						num = 7;
						break;
					}
					goto IL_0088;
				}
				case 5:
					((CharacterEffect)(characterEffect)).EndCarrierAction((clip));
					goto case 0;
				case 3:
					{
						((CLIP_PlayAnimationView)(((CLIP_PlayAnimation)(clip)).GetAnimationView())).ReleaseCachedAnim();
						return;
					}
					IL_0088:
					num = 3;
					break;
				}
			}
		}

		public void OnRootDestroyed(CLIP_PlayAnimation clip, FP alignTime)
		{
			int num = 4;
			GameObject gameObject = default;
			CharacterEffect characterEffect = default;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((!((CLIP_PlayAnimation)(clip)).GetAnimationView().entered) ? 0 : 7);
					break;
				case 0:
				{
					GameObject gameObject2 = ((IActor)(((Game.Base.UniScript.TL.ActionClip)(clip)).actor)).GameObject();
					if ((object)gameObject2 == null)
					{
						gameObject = gameObject2;
						num = 5;
					}
					else
					{
						gameObject = gameObject2;
						num = 2;
					}
					break;
				}
				case 7:
					((CLIP_PlayAnimationViewHandler)(this)).OnExit((CLIP_PlayAnimation)(clip), (alignTime));
					return;
				case 2:
				{
					CharacterEffect characterEffect2 = ((GameObject)(gameObject)).GetComponent<CharacterEffect>();
					if ((object)characterEffect2 == null)
					{
						characterEffect = characterEffect2;
						num = 3;
					}
					else
					{
						characterEffect = characterEffect2;
						num = 6;
					}
					break;
				}
				case 6:
					((CharacterEffect)(characterEffect)).EndCarrierAction((clip));
					goto case 3;
				case 3:
				case 5:
					num = 1;
					break;
				case 1:
				{
					((CLIP_PlayAnimation)(clip)).ClearEffectCharSorting();
					UnitView unitView = BattleViewActor.ViewOf((IActor)(((Game.Base.UniScript.TL.ActionClip)(clip)).actor));
					((CLIP_PlayAnimationView)(((CLIP_PlayAnimation)(clip)).GetAnimationView())).UnregisterAlignAnimation();
					CLIP_PlayAnimationViewHandler.ReleaseView((CLIP_PlayAnimation)(clip), (UnitView)(unitView));
					((CLIP_PlayAnimationView)(((CLIP_PlayAnimation)(clip)).GetAnimationView())).ReleaseCachedAnim();
					return;
				}
				}
			}
		}

		private void ApplyCullingMode(CLIP_PlayAnimation clip)
		{
			int num = 4;
			Animator animator3 = default;
			Animator animator4 = default;
			CharacterAnimator characterAnimator = default;
			object obj = default;
			Animator animator = default;
			int num2 = default;
			while (true)
			{
				Animator animator2;
				int num3;
				object obj2;
				switch (num)
				{
				case 5:
					animator2 = animator3;
					num3 = 1;
					goto IL_0112;
				case 0:
				{
					((CLIP_PlayAnimation)(clip)).GetAnimationView()._originalCullingMode = ((Animator)(animator4)).cullingMode;
					Animator animator5 = animator4;
					if (!clip.useCulling)
					{
						animator3 = animator5;
						num = 2;
					}
					else
					{
						animator3 = animator5;
						num = 5;
					}
					break;
				}
				case 1:
					obj2 = null;
					goto IL_00ec;
				default:
				{
					CharacterAnimator animatorComponent = ((CLIP_PlayAnimation)(clip)).GetAnimationView().animatorComponent;
					if ((object)animatorComponent == null)
					{
						characterAnimator = animatorComponent;
						num = 1;
					}
					else
					{
						characterAnimator = animatorComponent;
						num = 6;
					}
					break;
				}
				case 6:
					obj2 = ((AnimancerComponent)(characterAnimator)).Animator;
					goto IL_00ec;
				case 7:
					animator4 = (Animator)obj;
					if (!(UnityEngine.Object)(animator4) == (UnityEngine.Object)(null))
					{
						num = 0;
						break;
					}
					return;
				case 2:
					animator2 = animator3;
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0112;
				case 3:
					{
						((Animator)(animator)).cullingMode = (AnimatorCullingMode)(num2);
						return;
					}
					IL_0112:
					num2 = num3;
					animator = animator2;
					num = 3;
					break;
					IL_00ec:
					obj = obj2;
					num = 7;
					break;
				}
			}
		}

		private void RestoreCullingMode(CLIP_PlayAnimation clip)
		{
			int num = 0;
			Animator animator = default;
			object obj2 = default;
			CharacterAnimator characterAnimator = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 3:
					obj = null;
					goto IL_007e;
				case 4:
					animator = (Animator)obj2;
					if ((UnityEngine.Object)(animator) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 1;
					continue;
				case 2:
					obj = ((AnimancerComponent)(characterAnimator)).Animator;
					goto IL_007e;
				case 1:
					{
						((Animator)(animator)).cullingMode = (AnimatorCullingMode)((int)((CLIP_PlayAnimation)(clip)).GetAnimationView()._originalCullingMode);
						return;
					}
					IL_007e:
					obj2 = obj;
					num = 4;
					continue;
				}
				CharacterAnimator animatorComponent = ((CLIP_PlayAnimation)(clip)).GetAnimationView().animatorComponent;
				if ((object)animatorComponent == null)
				{
					characterAnimator = animatorComponent;
					num = 3;
				}
				else
				{
					characterAnimator = animatorComponent;
					num = 2;
				}
			}
		}

		private void UseSpecialModel(CLIP_PlayAnimation clip, bool useSpecialModel)
		{
			int num = 5;
			GameObject gameObject = default;
			CharMaterialController charMaterialController = default;
			GameObjectComponent gameObjectComponent = default;
			UnitView unitView = default;
			object obj2 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 6:
					return;
				case 3:
					obj = null;
					goto IL_00d0;
				case 2:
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
						num = 4;
					}
					break;
				}
				case 0:
					obj = ((GameObjectComponent)(gameObjectComponent)).GameObject;
					goto IL_00d0;
				case 7:
				{
					GameObjectComponent gameObjectComponent2 = ((Entity)(unitView)).GetComponent<GameObjectComponent>();
					if (gameObjectComponent2 == null)
					{
						gameObjectComponent = gameObjectComponent2;
						num = 3;
					}
					else
					{
						gameObjectComponent = gameObjectComponent2;
						num = 0;
					}
					break;
				}
				case 1:
					gameObject = (GameObject)obj2;
					if ((UnityEngine.Object)(gameObject) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 2;
					break;
				default:
					unitView = BattleViewActor.ViewOf((IActor)(((Game.Base.UniScript.TL.ActionClip)(clip)).actor));
					if (unitView == null)
					{
						return;
					}
					num = 7;
					break;
				case 4:
					{
						((CharMaterialController)(charMaterialController)).SetCharToAnimSpModel(((useSpecialModel ? ((byte)1) : ((byte)0))) != 0);
						return;
					}
					IL_00d0:
					obj2 = obj;
					num = 1;
					break;
				}
			}
		}

		private static void ReleaseView(CLIP_PlayAnimation clip, UnitView view)
		{
			if (view != null)
			{
				switch (0)
				{
				}
				((EventDispatcherComponent)(((Entity)(view)).GetComponent<EventDispatcherComponent>())).UnRegisterEvent<Evt_AfterGameObjectCreate>((System.Action)(new System.Action(clip.OnSetGameObject)));
				((GameObjectComponent)(((Entity)(view)).GetComponent<GameObjectComponent>())).bTransformHeld = (((byte)(0))) != 0;
			}
		}

		public void AnimMetaUpdate(CLIP_PlayAnimation clip, FP time, AnimationMeta meta)
		{
			int num = 8;
			GameObject gameObject = default;
			object obj7 = default;
			CLIP_PlayAnimationView cLIP_PlayAnimationView = default;
			CLIP_PlayAnimationView cLIP_PlayAnimationView3 = default;
			object obj4 = default;
			int num2 = default;
			UnitView unitView2 = default;
			object obj6 = default;
			CLIP_PlayAnimationView cLIP_PlayAnimationView4 = default;
			object cachedSkinRenderers = default;
			while (true)
			{
				object obj3;
				CLIP_PlayAnimationView cLIP_PlayAnimationView2;
				object obj;
				object obj2;
				switch (num)
				{
				case 3:
				{
					gameObject = (GameObject)obj7;
					CLIP_PlayAnimationView cLIP_PlayAnimationView5 = cLIP_PlayAnimationView;
					if (!(UnityEngine.Object)(gameObject) != (UnityEngine.Object)(null))
					{
						cLIP_PlayAnimationView3 = cLIP_PlayAnimationView5;
						num = 9;
					}
					else
					{
						cLIP_PlayAnimationView3 = cLIP_PlayAnimationView5;
						num = 12;
					}
					break;
				}
				case 5:
					obj3 = null;
					goto IL_01a8;
				case 1:
					if (cLIP_PlayAnimationView.cachedSkinRenderers == null)
					{
						return;
					}
					num = 10;
					break;
				case 13:
					obj3 = ((GameObjectComponent)(obj4)).GameObject;
					goto IL_01a8;
				default:
					cLIP_PlayAnimationView = ((CLIP_PlayAnimation)(clip)).GetAnimationView();
					num2 = BattleViewActor.ParentIdOf((IActor)(((Game.Base.UniScript.TL.ActionClip)(clip)).actor));
					if (cLIP_PlayAnimationView.cachedParentId == num2)
					{
						num = 4;
						break;
					}
					goto IL_00b7;
				case 9:
					cLIP_PlayAnimationView2 = cLIP_PlayAnimationView3;
					obj = null;
					goto IL_01cf;
				case 11:
					obj2 = ((Entity)(unitView2)).GetComponent<GameObjectComponent>();
					goto IL_0181;
				case 6:
				{
					object obj5 = obj6;
					if (obj5 == null)
					{
						obj4 = obj5;
						num = 5;
					}
					else
					{
						obj4 = obj5;
						num = 13;
					}
					break;
				}
				case 2:
					cLIP_PlayAnimationView4.cachedSkinRenderers = (SkinnedMeshRenderer[])cachedSkinRenderers;
					goto IL_00e6;
				case 0:
				{
					cLIP_PlayAnimationView.cachedParentId = num2;
					UnitView unitView = UnitViewRegistry.ViewOf((num2));
					if (unitView == null)
					{
						unitView2 = unitView;
						num = 7;
					}
					else
					{
						unitView2 = unitView;
						num = 11;
					}
					break;
				}
				case 7:
					obj2 = null;
					goto IL_0181;
				case 12:
					cLIP_PlayAnimationView2 = cLIP_PlayAnimationView3;
					obj = ((GameObject)(gameObject)).GetComponentsInChildren<SkinnedMeshRenderer>((((byte)(1))) != 0);
					goto IL_01cf;
				case 4:
					if (cLIP_PlayAnimationView.cachedSkinRenderers == null)
					{
						goto IL_00b7;
					}
					goto IL_00e6;
				case 10:
					{
						((CLIP_PlayAnimationViewHandler)(this)).ProcessClipCollection_AnimBlendShape((CLIP_PlayAnimation)(clip), (List<AnimBlendShapeClip>)(meta.blendShapeClips), (Dictionary<AnimBlendShapeClip, bool>)(cLIP_PlayAnimationView.blendShapeTriggeredStates), (time));
						return;
					}
					IL_00e6:
					num = 1;
					break;
					IL_0181:
					obj6 = obj2;
					num = 6;
					break;
					IL_01cf:
					cachedSkinRenderers = obj;
					cLIP_PlayAnimationView4 = cLIP_PlayAnimationView2;
					num = 2;
					break;
					IL_01a8:
					obj7 = obj3;
					num = 3;
					break;
					IL_00b7:
					num = 0;
					break;
				}
			}
		}

		private (FP startTime, FP endTime) GetTimeRange(AnimMetaExtra clip)
		{
			return (startTime: clip.StartTime, endTime: clip.EndTime);
		}

		private void ProcessClipCollection_AnimBlendShape(CLIP_PlayAnimation AniClip, List<AnimBlendShapeClip> clips, Dictionary<AnimBlendShapeClip, bool> triggeredStates, FP currentTime)
		{
			if (clips == null)
			{
				return;
			}
			switch (0)
			{
			default:
			{
				List<AnimBlendShapeClip>.Enumerator enumerator = clips.GetEnumerator();
				try
				{
					bool flag = default;
					AnimBlendShapeClip current = default;
					FP fP2 = default;
					bool flag2 = default;
					FP fP = default;
					int num3 = default;
					while (true)
					{
						int num = 0;
						while (true)
						{
							int num2;
							switch (num)
							{
							case 0:
								if (!enumerator.MoveNext())
								{
									return;
								}
								num = 4;
								continue;
							case 9:
								flag = triggeredStates.GetValueOrDefault(current, (byte)(0) != 0);
								num = ((currentTime) >= (fP2) ? 8 : 2);
								continue;
							case 6:
								flag = (byte)(0) != 0;
								((CLIP_PlayAnimationViewHandler)(this)).BlendShape_Exit((AnimBlendShapeClip)(current), (CLIP_PlayAnimation)(AniClip));
								goto IL_017e;
							case 3:
								triggeredStates[current] = flag;
								break;
							case 5:
								if (((flag2 ? 1 : 0) == 0) & flag)
								{
									num = 6;
									continue;
								}
								goto IL_017e;
							default:
								current = enumerator.Current;
								(fP2, fP) = ((CLIP_PlayAnimationViewHandler)(this)).GetTimeRange((AnimMetaExtra)(current));
								if (!(fP) <= ((FP)(0)))
								{
									num = 9;
									continue;
								}
								break;
							case 1:
								flag2 = (byte)num3 != 0;
								num = ((!flag2 || flag) ? 5 : 7);
								continue;
							case 7:
								flag = (byte)(1) != 0;
								((CLIP_PlayAnimationViewHandler)(this)).BlendShape_Enter((AnimBlendShapeClip)(current), (CLIP_PlayAnimation)(AniClip));
								goto IL_017e;
							case 8:
								num2 = ((currentTime) < (fP) ? 1 : 0);
								goto IL_01e6;
							case 2:
								{
									num2 = 0;
									goto IL_01e6;
								}
								IL_01e6:
								num3 = num2;
								num = 1;
								continue;
								IL_017e:
								num = 3;
								continue;
							}
							break;
						}
					}
				}
				finally
				{
					switch (0)
					{
					default:
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
			}
			}
		}

		public unsafe void BlendShape_Enter(AnimBlendShapeClip blendShapeClip, CLIP_PlayAnimation clip)
		{
			int num2 = default;
			SkinnedMeshRenderer[] cachedSkinRenderers = default;
			SkinnedMeshRenderer skinnedMeshRenderer = default;
			string blendShapeName = default;
			float num3 = default;
						goto __obf_state_40_default;
			__obf_state_40_4:
				if (num2 >= cachedSkinRenderers.Length)
				{
					return;
				}
				goto __obf_state_40_3;
			__obf_state_40_3:
				skinnedMeshRenderer = cachedSkinRenderers[num2];
				if (!(UnityEngine.Object)(skinnedMeshRenderer) == (UnityEngine.Object)(null))
				{
					goto __obf_state_40_5;
				}
				goto IL_00c4;
			__obf_state_40_5:
				BlendShapeBridge.PreloadShape((SkinnedMeshRenderer)(skinnedMeshRenderer), (string)(blendShapeName));
				BlendShapeBridge.SetWeightByName((SkinnedMeshRenderer)(skinnedMeshRenderer), (string)(blendShapeName), (num3));
				goto IL_00c4;
			__obf_state_40_default:
				if (((CLIP_PlayAnimation)(clip)).GetAnimationView().cachedSkinRenderers == null || blendShapeClip == null)
				{
					return;
				}
				goto __obf_state_40_0;
			__obf_state_40_0:
				if (string.IsNullOrEmpty(blendShapeClip.BlendShapeName))
				{
					return;
				}
				goto __obf_state_40_6;
			__obf_state_40_6:
				num3 = ((FP*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref blendShapeClip.BlendShapeValue)))->AsFloat();
				blendShapeName = blendShapeClip.BlendShapeName;
				cachedSkinRenderers = ((CLIP_PlayAnimation)(clip)).GetAnimationView().cachedSkinRenderers;
				num2 = ExprUtility.Multiply((-1691519837), (0));
				goto IL_0053;
			__obf_state_40_2:
				{
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_0053;
				}
			IL_0053:
				goto __obf_state_40_4;
			IL_00c4:
				goto __obf_state_40_2;


		}

		public void BlendShape_Exit(AnimBlendShapeClip blendShapeClip, CLIP_PlayAnimation clip)
		{
			int num = 1;
			int num2 = default;
			SkinnedMeshRenderer[] cachedSkinRenderers = default;
			SkinnedMeshRenderer skinnedMeshRenderer = default;
			string blendShapeName = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					if (num2 >= cachedSkinRenderers.Length)
					{
						return;
					}
					num = 4;
					continue;
				case 4:
					skinnedMeshRenderer = cachedSkinRenderers[num2];
					if (!(UnityEngine.Object)(skinnedMeshRenderer) == (UnityEngine.Object)(null))
					{
						num = 5;
						continue;
					}
					goto IL_006d;
				case 5:
					BlendShapeBridge.SetWeightByName((SkinnedMeshRenderer)(skinnedMeshRenderer), (string)(blendShapeName), (1913848805));
					goto IL_006d;
				case 2:
					if (string.IsNullOrEmpty(blendShapeClip.BlendShapeName))
					{
						return;
					}
					num = 0;
					continue;
				default:
					if (((CLIP_PlayAnimation)(clip)).GetAnimationView().cachedSkinRenderers == null || blendShapeClip == null)
					{
						return;
					}
					num = 2;
					continue;
				case 0:
					blendShapeName = blendShapeClip.BlendShapeName;
					cachedSkinRenderers = ((CLIP_PlayAnimation)(clip)).GetAnimationView().cachedSkinRenderers;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					break;
				case 6:
					{
						num2 += 1;
						break;
					}
					IL_006d:
					num = 6;
					continue;
				}
				num = 3;
			}
		}
	}
}
