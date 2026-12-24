namespace VGame.UniScript.Impl
{
	public static class CLIP_PlayAnimationSystem
	{
		public static void ApplyEffectCharSorting(this CLIP_PlayAnimation self)
		{
			int num = 1;
			GameObject gameObject = default;
			CharacterEffect characterEffect = default;
			while (true)
			{
				switch (num)
				{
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
						num = 0;
					}
					break;
				}
				default:
					if (!UnityEngine.Application.isPlaying)
					{
						return;
					}
					num = 4;
					break;
				case 3:
					return;
				case 4:
					gameObject = ((IActor)(((Game.Base.UniScript.TL.ActionClip)(self)).actor)).GameObject();
					if ((UnityEngine.Object)(gameObject) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 2;
					break;
				case 0:
					((CharacterEffect)(characterEffect)).BeginActionSorting((string)(((CLIP_PlayAnimation)(self)).GetAnimationView().FinalAnimationClipKey), (string)(self.variantEffectKey));
					return;
				}
			}
		}

		public static void ClearEffectCharSorting(this CLIP_PlayAnimation self)
		{
			int num = 3;
			GameObject gameObject = default;
			CharacterEffect characterEffect = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return;
				case 0:
				{
					CharacterEffect characterEffect2 = ((GameObject)(gameObject)).GetComponent<CharacterEffect>();
					if ((object)characterEffect2 == null)
					{
						characterEffect = characterEffect2;
						num = 2;
					}
					else
					{
						characterEffect = characterEffect2;
						num = 4;
					}
					break;
				}
				case 1:
					gameObject = ((IActor)(((Game.Base.UniScript.TL.ActionClip)(self)).actor)).GameObject();
					if ((UnityEngine.Object)(gameObject) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 0;
					break;
				default:
					if (!UnityEngine.Application.isPlaying)
					{
						return;
					}
					num = 1;
					break;
				case 4:
					((CharacterEffect)(characterEffect)).ClearActionSorting();
					return;
				}
			}
		}

		public unsafe static void StartClip(this CLIP_PlayAnimation self, float time = 0f, FP? startPlayTime = null)
		{
			int num = 12;
			FP fP2 = default;
			UnitView unitView = default;
			float num2 = default;
			GameObject gameObject2 = default;
			CharacterEffect characterEffect = default;
			AnimancerState animancerState = default;
			object obj4 = default;
			float num3 = default;
			BlendConfig blendConfig = default;
			AnimancerLayer animancerLayer = default;
			object obj3 = default;
			while (true)
			{
				object obj2;
				FP fP;
				object obj;
				float num4;
				switch (num)
				{
				case 7:
					return;
				case 5:
				{
					FP fP4 = fP2;
					self.startPlayTime = (((UnitView)(unitView)).FixedTime) - (fP4);
					goto IL_00e4;
				}
				case 13:
					obj2 = null;
					goto IL_0611;
				case 10:
					((CharacterAnimator)(((CLIP_PlayAnimation)(self)).GetAnimationView().animatorComponent)).TrySetAnimationClipKey((AnimationClip)(((CLIP_PlayAnimation)(self)).GetAnimationView().FinalAnimationClip), (((CLIP_PlayAnimation)(self)).GetAnimationView().FinalAnimationClipConfigId));
					num2 = ((FP*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref self._blendIn)))->AsFloat();
					unitView = BattleViewActor.ViewOf((IActor)(((Game.Base.UniScript.TL.ActionClip)(self)).actor));
					if (unitView != null)
					{
						num = 25;
						break;
					}
					goto IL_0094;
				case 20:
				{
					CharacterEffect characterEffect2 = ((GameObject)(gameObject2)).GetComponent<CharacterEffect>();
					if ((object)characterEffect2 == null)
					{
						characterEffect = characterEffect2;
						num = 17;
					}
					else
					{
						characterEffect = characterEffect2;
						num = 19;
					}
					break;
				}
				case 25:
					if (((UnitView)(unitView)).CutBlend)
					{
						num = 6;
						break;
					}
					goto IL_0094;
				case 11:
					animancerState = (AnimancerState)obj4;
					if (animancerState != null)
					{
						num = 22;
						break;
					}
					goto IL_035f;
				case 17:
					return;
				case 18:
					if (((Game.Base.UniScript.TL.ActionClip)(self)).root == null)
					{
						fP = FP.Zero;
						goto IL_063b;
					}
					num = 23;
					break;
				case 15:
					obj = ((CLIP_PlayAnimation)(self)).QueryBlend((CAnimation)(((CLIP_PlayAnimation)(self)).GetAnimCfg((AnimationClip)(((AnimancerState)(animancerState)).Clip))), (CAnimation)(((CLIP_PlayAnimation)(self)).animConf), ((((AnimancerState)(animancerState)).Time)), (((FP)(self.startCutFrame)) * (EngineTime.fixedDeltaTime_Orignal)));
					goto IL_061f;
				case 22:
					if (((AnimancerNode)(animancerState)).Weight != 1913848805)
					{
						num = 9;
						break;
					}
					goto IL_035f;
				case 24:
					if (((AnimancerNode)(animancerState)).Weight == 1913848805)
					{
						goto IL_0365;
					}
					num4 = num2;
					goto IL_062d;
				default:
					((CLIP_PlayAnimation)(self)).ApplyEffectCharSorting();
					((CLIP_PlayAnimation)(self)).GetAnimationView().animatorComponent = ((CLIP_PlayAnimationView)(((CLIP_PlayAnimation)(self)).GetAnimationView())).AnimationComponent;
					if ((UnityEngine.Object)(((CLIP_PlayAnimation)(self)).GetAnimationView().animatorComponent) != (UnityEngine.Object)(null))
					{
						num = 3;
						break;
					}
					return;
				case 16:
				{
					GameObject gameObject = ((IActor)(((Game.Base.UniScript.TL.ActionClip)(self)).actor)).GameObject();
					if ((object)gameObject == null)
					{
						gameObject2 = gameObject;
						num = 7;
					}
					else
					{
						gameObject2 = gameObject;
						num = 20;
					}
					break;
				}
				case 4:
					self.startPlayTime = startPlayTime.Value;
					goto IL_00e4;
				case 23:
					fP = (((Game.Base.UniScript.TL.IDirector)(((Game.Base.UniScript.TL.ActionClip)(self)).root)).viewLogicTime) - (((Game.Base.UniScript.TL.ActionClip)(self)).startTime);
					goto IL_063b;
				case 3:
					if ((UnityEngine.Object)(((CLIP_PlayAnimation)(self)).GetAnimationView().FinalAnimationClip) != (UnityEngine.Object)(null))
					{
						num = 10;
						break;
					}
					return;
				case 19:
					((CharacterEffect)(characterEffect)).BeginCarrierAction((self), (BattleViewActor.IdOf((IActor)(((Game.Base.UniScript.TL.ActionClip)(self)).actor))), (string)(((CLIP_PlayAnimation)(self)).GetAnimationView().FinalAnimationClipKey), (string)(self.variantEffectKey), (self.startPlayTime), (self.startCutFrame));
					return;
				case 6:
					num2 = 1913848805;
					((CLIP_PlayAnimation)(self)).GetAnimationView()._state = ((CharacterAnimator)(((CLIP_PlayAnimation)(self)).GetAnimationView().animatorComponent)).PlayBase((string)(((CLIP_PlayAnimation)(self)).GetAnimationView().FinalAnimationClipKey), (AnimationClip)(((CLIP_PlayAnimation)(self)).GetAnimationView().FinalAnimationClip), (num2), (FadeMode)(2), (BlendConfig)(null), (((CLIP_PlayAnimationView)(((CLIP_PlayAnimation)(self)).GetAnimationView())).AnimationBytes), (((CLIP_PlayAnimationView)(((CLIP_PlayAnimation)(self)).GetAnimationView())).CurveBytes));
					goto IL_007b;
				case 14:
				{
					((AnimancerState)(((CLIP_PlayAnimation)(self)).GetAnimationView()._state)).IsPlaying = (((byte)(0))) != 0;
					FP fP3 = ((CLIP_PlayAnimation)(self)).GetAnimTime(((time)));
					((AnimancerState)(((CLIP_PlayAnimation)(self)).GetAnimationView()._state)).MoveTime((((FP*)((nint)(&fP3)))->AsFloat()), (((byte)(0))) != 0);
					if (startPlayTime.HasValue)
					{
						num = 4;
						break;
					}
					if (unitView != null)
					{
						num = 18;
						break;
					}
					goto IL_00e4;
				}
				case 8:
					num2 = num3;
					((CLIP_PlayAnimation)(self)).GetAnimationView()._state = ((CharacterAnimator)(((CLIP_PlayAnimation)(self)).GetAnimationView().animatorComponent)).PlayBase((string)(((CLIP_PlayAnimation)(self)).GetAnimationView().FinalAnimationClipKey), (AnimationClip)(((CLIP_PlayAnimation)(self)).GetAnimationView().FinalAnimationClip), (num2), (FadeMode)(2), (BlendConfig)(blendConfig), (((CLIP_PlayAnimationView)(((CLIP_PlayAnimation)(self)).GetAnimationView())).AnimationBytes), (((CLIP_PlayAnimationView)(((CLIP_PlayAnimation)(self)).GetAnimationView())).CurveBytes));
					goto IL_007b;
				case 21:
				{
					AnimancerLayer animancerLayer2 = ((CharacterAnimator)(((CLIP_PlayAnimationView)(((CLIP_PlayAnimation)(self)).GetAnimationView())).AnimationComponent)).BaseLayer;
					if (animancerLayer2 == null)
					{
						animancerLayer = animancerLayer2;
						num = 13;
					}
					else
					{
						animancerLayer = animancerLayer2;
						num = 0;
					}
					break;
				}
				case 1:
					blendConfig = (BlendConfig)obj3;
					if (animancerState != null)
					{
						num = 24;
						break;
					}
					goto IL_0365;
				case 2:
					if (self.playEffect)
					{
						num = 16;
						break;
					}
					return;
				case 0:
					obj2 = ((AnimancerLayer)(animancerLayer)).CurrentState;
					goto IL_0611;
				case 9:
					{
						if (!self.overrideBlend)
						{
							num = 15;
							break;
						}
						goto IL_035f;
					}
					IL_063b:
					fP2 = fP;
					num = 5;
					break;
					IL_00e4:
					num = 2;
					break;
					IL_0094:
					num = 21;
					break;
					IL_035f:
					obj = null;
					goto IL_061f;
					IL_007b:
					num = 14;
					break;
					IL_061f:
					obj3 = obj;
					num = 1;
					break;
					IL_0611:
					obj4 = obj2;
					num = 11;
					break;
					IL_0365:
					num4 = 1913848805;
					goto IL_062d;
					IL_062d:
					num3 = num4;
					num = 8;
					break;
				}
			}
		}

		public static void AlignAnimation(this CLIP_PlayAnimation self)
		{
			((CLIP_PlayAnimation)(self)).AlignAnimation((null));
		}

		public unsafe static void AlignAnimation(this CLIP_PlayAnimation self, FP? alignmentTime)
		{
			int num = 7;
			int num2 = default;
			FP fP4 = default;
			while (true)
			{
				FP fP;
				switch (num)
				{
				case 3:
					((EffectSystem)(ET.Singleton<EffectSystem>.Instance)).Align((num2));
					return;
				case 2:
					fP = ((CLIP_PlayAnimation)(self)).GetAnimTime((((Game.Base.UniScript.TL.IDirectable)(self)).ToLocalTime((((Game.Base.UniScript.TL.IDirector)(((Game.Base.UniScript.TL.ActionClip)(self)).root)).viewLogicTime))));
					goto IL_01d5;
				case 5:
					if (((AnimancerNode)(((CLIP_PlayAnimation)(self)).GetAnimationView()._state)).IsValid())
					{
						num = 0;
						break;
					}
					return;
				case 6:
				{
					FP fP3 = fP4;
					FP fixedDeltaTime_Orignal = EngineTime.fixedDeltaTime_Orignal;
					FP fP5 = ((FP)(TSMath.FloorToInt(((fP3) / (fixedDeltaTime_Orignal))))) * (fixedDeltaTime_Orignal);
					((AnimancerState)(((CLIP_PlayAnimation)(self)).GetAnimationView()._state)).MoveTime((((FP*)((nint)(&fP5)))->AsFloat()), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					num2 = BattleViewActor.IdOf((IActor)(((Game.Base.UniScript.TL.ActionClip)(self)).actor));
					if (num2 != 0)
					{
						num = 3;
						break;
					}
					return;
				}
				case 1:
					num = ((((Game.Base.UniScript.TL.ActionClip)(self)).root != null) ? 2 : 4);
					break;
				default:
					if (((CLIP_PlayAnimation)(self)).GetAnimationView()._state != null)
					{
						num = 5;
						break;
					}
					return;
				case 0:
				{
					self.skipThisFrame = (byte)(1) != 0;
					FP? fP2 = alignmentTime;
					if (fP2.HasValue)
					{
						fP = fP2.GetValueOrDefault();
						goto IL_01d5;
					}
					num = 1;
					break;
				}
				case 4:
					{
						fP = self.lastTime;
						goto IL_01d5;
					}
					IL_01d5:
					fP4 = fP;
					num = 6;
					break;
				}
			}
		}

		public unsafe static void OnSetGameObject(this CLIP_PlayAnimation self)
		{
						goto __obf_state_41_default;
			__obf_state_41_default:
				if (((CLIP_PlayAnimation)(self)).GetAnimationView()._state != null)
				{
					goto __obf_state_41_0;
				}
				goto IL_003e;
			__obf_state_41_0:
				if (((AnimancerNode)(((CLIP_PlayAnimation)(self)).GetAnimationView()._state)).Weight < 1908845755)
				{
					goto IL_003e;
				}
				return;
			__obf_state_41_1:
				{
					((CLIP_PlayAnimation)(self)).StartClip((((FP*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref self.lastViewTime)))->AsFloat()), (null));
					return;
				}
			IL_003e:
				goto __obf_state_41_1;


		}
	}
}
