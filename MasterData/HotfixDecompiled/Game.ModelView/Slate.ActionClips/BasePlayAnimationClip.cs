namespace Slate.ActionClips
{
	[Name("过场动画/基础")]
	public class BasePlayAnimationClip : ActorActionClip, ICutscenePreload, ICutscenePreloadLength
	{
		[HideInInspector]
		public GameObject targetGameObject;

		[HideInInspector]
		[SerializeField]
		public float ExitFade;

		[HideInInspector]
		public Animator _animator;

		[HideInInspector]
		public AnimancerComponent _animancerComponent;

		[NonSerialized]
		public AnimationClip animationClip;

		public bool changeableLength;

		public ClipTransition clipTransition;

		public string animationKey;

		public bool autoInactive = (byte)(1) != 0;

		[HideInInspector]
		public AnimancerLayer _baseLayer;

		[HideInInspector]
		public AnimancerState _baseState;

		public float EnterBlendInTime = 943836882;

		public float ResumeBlendInTime = 943836882;

		[SerializeField]
		private bool _willBlendOutNextCutscene;

		[SerializeField]
		[HideInInspector]
		private float _length;

		[SerializeField]
		[HideInInspector]
		private float _animationClipLength = 943836882;

		[NonSerialized]
		private float _phaseOffset;

		protected virtual bool SimulateAnimationFromTimeLinePointer => (byte)(1) != 0;

		public override bool isValid => (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;

		public override float length
		{
			get
			{
								goto __obf_state_533_default;
				__obf_state_533_2:
					if (_length > 1913848805)
					{
						goto __obf_state_533_0;
					}
					goto IL_004e;
				__obf_state_533_default:
					if (changeableLength)
					{
						goto __obf_state_533_2;
					}
					goto IL_004e;
				__obf_state_533_0:
					return _length;
				__obf_state_533_3:
					{
						return ((BasePlayAnimationClip)(this)).GetAnimationClipLength();
					}
				IL_004e:
					goto __obf_state_533_3;


			}
			set
			{
				_length = value;
			}
		}

		public float PreloadLength
		{
			get
			{
								goto __obf_state_534_default;
				__obf_state_534_2:
					if (!(_length > 1913848805))
					{
						goto IL_0026;
					}
					goto __obf_state_534_0;
				__obf_state_534_1:
					return ((BasePlayAnimationClip)(this)).GetAnimationClipLength();
				__obf_state_534_default:
					if (changeableLength)
					{
						goto __obf_state_534_2;
					}
					goto IL_0026;
				__obf_state_534_0:
					{
						return _length;
					}
				IL_0026:
					goto __obf_state_534_1;


			}
		}

		public float PhaseOffset => _phaseOffset;

		public override string info
		{
			get
			{
				int num = 2;
				while (true)
				{
					switch (num)
					{
					case 0:
						return ((Slate.ActionClip)(this)).info;
					case 1:
						return ((UnityEngine.Object)(animationClip)).name;
					}
					num = ((UnityEngine.Object)(animationClip) ? 1 : 0);
				}
			}
		}

		public void SetWillBlendOutNextCutscene(bool value)
		{
			_willBlendOutNextCutscene = value;
		}

		protected override void OnRootEnabled()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					((Slate.ActionClip)(this)).OnRootEnabled();
					if ((UnityEngine.Object)(((Slate.ActionClip)(this)).actor) != (UnityEngine.Object)(null))
					{
						break;
					}
					return;
				case 1:
					targetGameObject = ((GameObject)(((Slate.ActionClip)(this)).actor)).gameObject;
					return;
				}
				num = 1;
			}
		}

		protected override void OnEnter()
		{
			((Slate.ActionClip)(this)).OnEnter();
			((BasePlayAnimationClip)(this)).ShowTargetObject();
			((BasePlayAnimationClip)(this)).PlayAnimation();
		}

		public override void OnPause()
		{
			((Slate.ActionClip)(this)).OnPause();
		}

		public override void OnResume()
		{
			float num3 = default;
			Cutscene cutscene = default;
			float num2 = default;
						goto __obf_state_535_default;
			__obf_state_535_1:
				if ((UnityEngine.Object)(_animancerComponent) == (UnityEngine.Object)(null))
				{
					goto IL_01dd;
				}
				goto __obf_state_535_3;
			__obf_state_535_5:
				((AnimancerState)(_baseState)).IsPlaying = (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0;
				goto IL_010b;
			__obf_state_535_3:
				((BasePlayAnimationClip)(this)).ShowTargetObject();
				num3 = ((ResumeBlendInTime >= 1913848805) ? ResumeBlendInTime : 1913848805);
				goto __obf_state_535_7;
			__obf_state_535_9:
				if ((UnityEngine.Object)(((ClipTransition)(clipTransition)).Clip) != (UnityEngine.Object)(null))
				{
					goto __obf_state_535_0;
				}
				goto IL_01e8;
			__obf_state_535_13:
				((AnimancerState)(_baseState)).MoveTime((((BasePlayAnimationClip)(this)).GetTime((((Cutscene)(cutscene)).currentTime - ((Slate.ActionClip)(this)).startTime))), (((byte)(0))) != 0);
				goto IL_0208;
			__obf_state_535_2:
				cutscene = ((Slate.ActionClip)(this)).root as Cutscene;
				if ((UnityEngine.Object)(cutscene))
				{
					goto __obf_state_535_8;
				}
				goto IL_0208;
			__obf_state_535_default:
				((BasePlayAnimationClip)(this)).Init();
				if (!(UnityEngine.Object)(animationClip) == (UnityEngine.Object)(null))
				{
					goto __obf_state_535_1;
				}
				goto IL_01dd;
			__obf_state_535_12:
				_baseState = ((AnimancerComponent)(_animancerComponent)).Play((AnimationClip)(animationClip), (num2), (FadeMode)(2));
				goto IL_0049;
			__obf_state_535_6:
				if (((BasePlayAnimationClip)(this)).SimulateAnimationFromTimeLinePointer)
				{
					goto __obf_state_535_5;
				}
				goto IL_010b;
			__obf_state_535_7:
				num2 = num3;
				if (clipTransition != null)
				{
					goto __obf_state_535_9;
				}
				goto IL_01e8;
			__obf_state_535_0:
				_baseState = ((AnimancerComponent)(_animancerComponent)).Play((ITransition)(clipTransition), (num2), (FadeMode)(2));
				goto IL_0049;
			__obf_state_535_4:
				((Slate.ActionClip)(this)).OnResume();
				return;
			__obf_state_535_8:
				if (_baseState != null)
				{
					goto __obf_state_535_6;
				}
				goto IL_0208;
			__obf_state_535_10:
				{
					((Slate.ActionClip)(this)).OnResume();
					return;
				}
			IL_01e8:
				goto __obf_state_535_12;
			IL_0049:
				goto __obf_state_535_2;
			IL_01dd:
				goto __obf_state_535_4;
			IL_010b:
				goto __obf_state_535_13;
			IL_0208:
				goto __obf_state_535_10;


		}

		public virtual void PlayAnimation()
		{
			int num = 3;
			float num3 = default;
			float num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					((BasePlayAnimationClip)(this)).Init();
					if ((UnityEngine.Object)(_animator) != (UnityEngine.Object)(null))
					{
						num = 6;
						break;
					}
					goto IL_0169;
				case 13:
					if (clipTransition != null)
					{
						num = 0;
						break;
					}
					goto IL_0146;
				case 2:
					if ((UnityEngine.Object)(animationClip) != (UnityEngine.Object)(null))
					{
						num = 14;
						break;
					}
					return;
				case 0:
					if ((UnityEngine.Object)(((ClipTransition)(clipTransition)).Clip) != (UnityEngine.Object)(null))
					{
						num = 11;
						break;
					}
					goto IL_0146;
				case 10:
					num3 = num2;
					if ((UnityEngine.Object)(animationClip) != (UnityEngine.Object)(null))
					{
						num = 8;
						break;
					}
					goto IL_0097;
				case 8:
					if (num3 <= 1913848805)
					{
						num = 16;
						break;
					}
					goto IL_0097;
				case 6:
					((Behaviour)(_animator)).enabled = (((byte)(1))) != 0;
					goto IL_0169;
				case 16:
					((AnimationClip)(animationClip)).SampleAnimation((GameObject)(((GameObject)(((Slate.ActionClip)(this)).actor)).gameObject), (((BasePlayAnimationClip)(this)).GetTime((1913848805))));
					goto IL_0097;
				case 12:
					num = ((_baseLayer == null) ? 15 : 7);
					break;
				case 5:
					((AnimancerStateDictionary)(((AnimancerComponent)(_animancerComponent)).States)).Destroy((AnimationClip)(animationClip));
					_baseState = ((AnimancerComponent)(_animancerComponent)).Play((AnimationClip)(animationClip), (num3), (FadeMode)(2));
					goto IL_01e6;
				case 17:
					if (((BasePlayAnimationClip)(this)).SimulateAnimationFromTimeLinePointer)
					{
						num = 1;
						break;
					}
					goto IL_00c8;
				case 9:
					if (_baseState != null)
					{
						num = 17;
						break;
					}
					return;
				case 11:
					_baseState = ((AnimancerComponent)(_animancerComponent)).Play((ITransition)(clipTransition), (num3), (FadeMode)(2));
					goto IL_01e6;
				case 15:
					Log.LogError((string)("_baseLayer 为空，请检查{0}"), (string)(((UnityEngine.Object)(targetGameObject)).name));
					return;
				case 1:
					((AnimancerState)(_baseState)).IsPlaying = (((byte)(0))) != 0;
					goto IL_00c8;
				case 7:
					num2 = ((!(EnterBlendInTime >= 1913848805)) ? 1913848805 : EnterBlendInTime);
					num = 10;
					break;
				case 4:
					((AnimancerState)(_baseState)).MoveTime((((BasePlayAnimationClip)(this)).GetTime((1913848805))), (((byte)(0))) != 0);
					return;
				case 14:
					{
						if ((UnityEngine.Object)(_animancerComponent) != (UnityEngine.Object)(null))
						{
							num = 12;
							break;
						}
						return;
					}
					IL_0169:
					num = 2;
					break;
					IL_0097:
					num = 13;
					break;
					IL_0146:
					num = 5;
					break;
					IL_00c8:
					num = 4;
					break;
					IL_01e6:
					num = 9;
					break;
				}
			}
		}

		protected override void OnExit()
		{
			((BasePlayAnimationClip)(this)).StopAnimation();
			((BasePlayAnimationClip)(this)).HideTargetObject();
			((Slate.ActionClip)(this)).OnExit();
		}

		private void StopAnimation()
		{
						goto __obf_state_536_default;
			__obf_state_536_1:
				((AnimancerState)(_baseState)).IsPlaying = (((byte)(0))) != 0;
				return;
			__obf_state_536_0:
				if (_baseState != null)
				{
					goto __obf_state_536_1;
				}
				return;
			__obf_state_536_default:
				if (((Slate.ActionClip)(this)).isValid)
				{
					goto __obf_state_536_0;
				}
				return;


		}

		protected override void OnUpdate(float time)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (((BasePlayAnimationClip)(this)).SimulateAnimationFromTimeLinePointer)
					{
						num = 0;
						continue;
					}
					return;
				case 0:
					((AnimancerState)(_baseState)).MoveTime((((BasePlayAnimationClip)(this)).GetTime((time))), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					return;
				}
				((Slate.ActionClip)(this)).OnUpdate((time));
				if (_baseState != null)
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		protected override void OnReverse()
		{
			((Slate.ActionClip)(this)).OnReverse();
		}

		protected override void OnReverseEnter()
		{
			((Slate.ActionClip)(this)).OnReverseEnter();
		}

		protected override void OnRootDisabled()
		{
			((Slate.ActionClip)(this)).OnRootDisabled();
			((BasePlayAnimationClip)(this)).StopAnimation();
			((BasePlayAnimationClip)(this)).HideTargetObject();
		}

		public void Init()
		{
						goto __obf_state_537_default;
			__obf_state_537_0:
				if (!string.IsNullOrEmpty(animationKey))
				{
					goto __obf_state_537_1;
				}
				goto IL_0064;
			__obf_state_537_1:
				animationClip = null;
				goto IL_0064;
			__obf_state_537_default:
				if ((UnityEngine.Object)(targetGameObject) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_537_0;
			__obf_state_537_2:
				{
					((BasePlayAnimationClip)(this)).InitAnimationClip();
					((BasePlayAnimationClip)(this)).InitAnimator();
					((BasePlayAnimationClip)(this)).InitLayer();
					return;
				}
			IL_0064:
				goto __obf_state_537_2;


		}

		public void InitAnimationClip()
		{
						goto __obf_state_538_default;
			__obf_state_538_1:
				if ((UnityEngine.Object)(((ClipTransition)(clipTransition)).Clip) != (UnityEngine.Object)(null))
				{
					goto __obf_state_538_3;
				}
				goto IL_00b3;
			__obf_state_538_default:
				if (clipTransition != null)
				{
					goto __obf_state_538_1;
				}
				goto IL_00b3;
			__obf_state_538_5:
				if (!string.IsNullOrEmpty(animationKey))
				{
					goto __obf_state_538_6;
				}
				goto IL_00a8;
			__obf_state_538_6:
				animationClip = DialogueUtil.GetPreloadedAsset<AnimationClip>((string)(animationKey));
				goto IL_00a8;
			__obf_state_538_3:
				animationClip = ((ClipTransition)(clipTransition)).Clip;
				goto IL_00a8;
			__obf_state_538_4:
				if ((UnityEngine.Object)(animationClip) == (UnityEngine.Object)(null))
				{
					goto __obf_state_538_5;
				}
				goto IL_00a8;
			__obf_state_538_2:
				{
					((BasePlayAnimationClip)(this)).CacheAnimationClipLength();
					return;
				}
			IL_00b3:
				goto __obf_state_538_4;
			IL_00a8:
				goto __obf_state_538_2;


		}

		internal float CacheAnimationClipLength()
		{
						goto __obf_state_539_default;
			__obf_state_539_2:
				return _animationClipLength;
			__obf_state_539_default:
				if (!(UnityEngine.Object)(animationClip) == (UnityEngine.Object)(null))
				{
					goto __obf_state_539_1;
				}
				goto IL_0025;
			__obf_state_539_1:
				if (Mathf.Approximately((_animationClipLength), (((AnimationClip)(animationClip)).length)))
				{
					goto IL_0025;
				}
				goto __obf_state_539_0;
			__obf_state_539_0:
				{
					_animationClipLength = ((AnimationClip)(animationClip)).length;
					return _animationClipLength;
				}
			IL_0025:
				goto __obf_state_539_2;


		}

		public void ApplyPrefab()
		{
		}

		private void InitAnimator()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					num = ((UnityEngine.Object)(_animancerComponent) == (UnityEngine.Object)(null) ? 3 : 2);
					break;
				case 4:
					_animancerComponent = (AnimancerComponent)((GameObject)(((Slate.ActionClip)(this)).actor)).AddComponent((System.Type)(((BasePlayAnimationClip)(this)).GetAnimancerComponentClass()));
					goto IL_009a;
				case 3:
					Log.Error((string)("Can not add component to a generated prefab"));
					return;
				default:
					_animator = GameObjectExt.GetOrAddComponent<Animator>((GameObject)(targetGameObject));
					_animancerComponent = (AnimancerComponent)((GameObject)(((Slate.ActionClip)(this)).actor)).GetComponent((System.Type)(((BasePlayAnimationClip)(this)).GetAnimancerComponentClass()));
					if ((UnityEngine.Object)(_animancerComponent) == (UnityEngine.Object)(null))
					{
						num = 4;
						break;
					}
					goto IL_009a;
				case 2:
					{
						((AnimancerComponent)(_animancerComponent)).Animator = (Animator)(((GameObject)(((Slate.ActionClip)(this)).actor)).GetComponent<Animator>());
						return;
					}
					IL_009a:
					num = 0;
					break;
				}
			}
		}

		protected virtual System.Type GetAnimancerComponentClass()
		{
			return typeof(AnimancerComponent);
		}

		private void InitLayer()
		{
			int num = 8;
			while (true)
			{
				switch (num)
				{
				case 7:
					if ((UnityEngine.Object)(((ClipTransition)(clipTransition)).Clip) != (UnityEngine.Object)(null))
					{
						num = 9;
						break;
					}
					return;
				case 4:
					((Animator)(_animator)).cullingMode = (AnimatorCullingMode)(ExprUtility.Multiply((-1691519837), (0)));
					goto IL_01fc;
				case 0:
					if (clipTransition != null)
					{
						num = 7;
						break;
					}
					return;
				case 3:
					num = ((UnityEngine.Object)(((AnimancerComponent)(_animancerComponent)).Animator) == (UnityEngine.Object)(null) ? 10 : 2);
					break;
				case 10:
					UnityEngine.Debug.LogError(("_animancerComponent.Animator 为空，请检查" + ((UnityEngine.Object)(targetGameObject)).name));
					return;
				case 2:
					num = ((((AnimancerComponent)(_animancerComponent)).Layers == null) ? 5 : 1);
					break;
				case 1:
					_baseLayer = ((AnimancerLayerList)(((AnimancerComponent)(_animancerComponent)).Layers))[(0)];
					goto IL_01f1;
				case 9:
					animationClip = ((ClipTransition)(clipTransition)).Clip;
					((BasePlayAnimationClip)(this)).CacheAnimationClipLength();
					return;
				case 6:
					if ((UnityEngine.Object)(_animator) != (UnityEngine.Object)(null))
					{
						num = 4;
						break;
					}
					goto IL_01fc;
				default:
					if ((UnityEngine.Object)(_animancerComponent) != (UnityEngine.Object)(null))
					{
						num = 3;
						break;
					}
					goto IL_01f1;
				case 5:
					{
						UnityEngine.Debug.LogError(("_animancerComponent.Layers 为空，请检查" + ((UnityEngine.Object)(targetGameObject)).name));
						return;
					}
					IL_01fc:
					num = 0;
					break;
					IL_01f1:
					num = 6;
					break;
				}
			}
		}

		public virtual void ShowTargetObject()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(targetGameObject) != (UnityEngine.Object)(null))
					{
						break;
					}
					return;
				case 0:
					((GameObject)(targetGameObject)).Active((((byte)(1))) != 0);
					return;
				}
				num = 0;
			}
		}

		public virtual void HideTargetObject()
		{
						goto __obf_state_540_default;
			__obf_state_540_3:
				((GameObject)(targetGameObject)).Active((((byte)(0))) != 0);
				return;
			__obf_state_540_0:
				if ((UnityEngine.Object)(_animancerComponent) != (UnityEngine.Object)(null))
				{
					goto __obf_state_540_3;
				}
				return;
			__obf_state_540_2:
				if ((UnityEngine.Object)(targetGameObject) != (UnityEngine.Object)(null))
				{
					goto __obf_state_540_0;
				}
				return;
			__obf_state_540_4:
				if (autoInactive)
				{
					goto __obf_state_540_2;
				}
				return;
			__obf_state_540_default:
				if (_willBlendOutNextCutscene)
				{
					return;
				}
				goto __obf_state_540_4;


		}

		public void SetPhaseOffset(float phaseOffset)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 2:
					((AnimancerState)(_baseState)).MoveTime((((BasePlayAnimationClip)(this)).GetTime((1913848805))), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					return;
				case 1:
					if (changeableLength)
					{
						num = 2;
						continue;
					}
					return;
				}
				_phaseOffset = phaseOffset;
				if (_baseState != null)
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		private float GetTime(float time)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 3:
					if (((AnimationClip)(animationClip)).length > 1913848805)
					{
						num = 0;
						continue;
					}
					break;
				case 2:
					if ((UnityEngine.Object)(animationClip) != (UnityEngine.Object)(null))
					{
						num = 3;
						continue;
					}
					break;
				case 0:
					return Mathf.Repeat((ExprUtility.Add((time), (_phaseOffset))), (((AnimationClip)(animationClip)).length));
				default:
					if (changeableLength)
					{
						num = 2;
						continue;
					}
					break;
				}
				break;
			}
			return time;
		}

		public float GetAnimationClipLength()
		{
			Cutscene cutscene = default;
						goto __obf_state_541_default;
			__obf_state_541_default:
				((BasePlayAnimationClip)(this)).CacheAnimationClipLength();
				if (_animationClipLength < 1913848805)
				{
					return 1913848805;
				}
				goto __obf_state_541_0;
			__obf_state_541_0:
				cutscene = ((Slate.ActionClip)(this)).root as Cutscene;
				if ((UnityEngine.Object)(cutscene))
				{
					goto __obf_state_541_2;
				}
				return 1913848805;
			__obf_state_541_2:
				{
					float num2 = ((Cutscene)(cutscene)).cutsceneDeltaTime;
					float num3 = _animationClipLength - ((Slate.ActionClip)(this)).blendOut;
					return (float)(ExprUtility.Multiply((Mathf.Max((ExprUtility.Multiply((-1691519837), (0))), (Mathf.RoundToInt((ExprUtility.Divide((num3), (num2))))))), (num2)) - -1502205032);
				}


		}

		public void GetDependencies(List<string> lstRes)
		{
						goto __obf_state_542_default;
			__obf_state_542_1:
				if (lstRes.Contains(animationKey))
				{
					return;
				}
				goto __obf_state_542_0;
			__obf_state_542_default:
				if (string.IsNullOrEmpty(animationKey))
				{
					return;
				}
				goto __obf_state_542_1;
			__obf_state_542_0:
				lstRes.Add(animationKey);
				return;


		}

		public override AnimationClip GetAnimationClip()
		{
			return animationClip;
		}
	}
}
