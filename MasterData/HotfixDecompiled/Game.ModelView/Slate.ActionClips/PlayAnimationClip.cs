namespace Slate.ActionClips
{
	[Name("Animation Clip")]
	[Description("All animation clips in the same track, will play at an animation layer equal to their track layer order. Thus, animations in tracks on top will play over animations in tracks bellow. You can trim or loop the animation by scaling the clip.")]
	[Attachable(new System.Type[] { typeof(AnimationTrack) })]
	public class PlayAnimationClip : ActorActionClip<Animation>, ISubClipContainable, IDirectable
	{
		[SerializeField]
		[HideInInspector]
		private float _length = 1908845755;

		[SerializeField]
		[HideInInspector]
		private float _blendIn;

		[SerializeField]
		[HideInInspector]
		private float _blendOut;

		[Required]
		public AnimationClip animationClip;

		public float clipOffset;

		[Range(0.1f, 5f)]
		public float playbackSpeed = 1908845755;

		private TransformSnapshot snapShot;

		private Transform mixTransform;

		private AnimationState state;

		private bool isListClip;

		float ISubClipContainable.subClipOffset
		{
			get
			{
				return clipOffset;
			}
			set
			{
				clipOffset = value;
			}
		}

		float ISubClipContainable.subClipLength
		{
			get
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					default:
						if (!(UnityEngine.Object)(animationClip) != (UnityEngine.Object)(null))
						{
							return 1913848805;
						}
						break;
					case 1:
						return ((AnimationClip)(animationClip)).length;
					}
					num = 1;
				}
			}
		}

		float ISubClipContainable.subClipSpeed => playbackSpeed;

		public override string info
		{
			get
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 1:
						return ((Slate.ActionClip)(this)).info;
					case 2:
						return ((UnityEngine.Object)(animationClip)).name;
					}
					num = ((!(UnityEngine.Object)(animationClip)) ? 1 : 2);
				}
			}
		}

		public override bool isValid
		{
			get
			{
								goto __obf_state_560_default;
				__obf_state_560_1:
					if ((UnityEngine.Object)(animationClip) != (UnityEngine.Object)(null))
					{
						goto __obf_state_560_2;
					}
					goto IL_0033;
				__obf_state_560_2:
					return ((AnimationClip)(animationClip)).legacy;
				__obf_state_560_default:
					if (((ActorActionClip<Animation>)(this)).isValid)
					{
						goto __obf_state_560_1;
					}
					goto IL_0033;
				__obf_state_560_0:
					{
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
				IL_0033:
					goto __obf_state_560_0;


			}
		}

		public override float length
		{
			get
			{
				return _length;
			}
			set
			{
				_length = value;
			}
		}

		public override float blendIn
		{
			get
			{
				return _blendIn;
			}
			set
			{
				_blendIn = value;
			}
		}

		public override float blendOut
		{
			get
			{
				return _blendOut;
			}
			set
			{
				_blendOut = value;
			}
		}

		public override bool canCrossBlend => (byte)(1) != 0;

		private AnimationTrack track => (AnimationTrack)((Slate.ActionClip)(this)).parent;

		protected override void OnEnter()
		{
						goto __obf_state_561_default;
			__obf_state_561_default:
				snapShot = new TransformSnapshot(((UnityEngine.Component)(((ActorActionClip<Animation>)(this)).actor)).gameObject, (TransformSnapshot.StoreMode)2);
				isListClip = (TrackedReference)(((Animation)(((ActorActionClip<Animation>)(this)).actor))[(string)(((UnityEngine.Object)(animationClip)).name)]) != (TrackedReference)(null);
				if (!isListClip)
				{
					goto __obf_state_561_0;
				}
				goto IL_0119;
			__obf_state_561_1:
				((AnimationState)(((Animation)(((ActorActionClip<Animation>)(this)).actor))[(string)(((UnityEngine.Object)(animationClip)).name)])).AddMixingTransform((Transform)(mixTransform), (((byte)(1))) != 0);
				return;
			__obf_state_561_2:
				mixTransform = ((AnimationTrack)(((PlayAnimationClip)(this)).track)).GetMixTransform();
				if ((UnityEngine.Object)(mixTransform) != (UnityEngine.Object)(null))
				{
					goto __obf_state_561_1;
				}
				return;
			__obf_state_561_0:
				{
					((Animation)(((ActorActionClip<Animation>)(this)).actor)).AddClip((AnimationClip)(animationClip), (string)(((UnityEngine.Object)(animationClip)).name));
					goto IL_0119;
				}
			IL_0119:
				goto __obf_state_561_2;


		}

		protected override void OnUpdate(float time)
		{
			int num = 6;
			float num2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					((AnimationState)(state)).wrapMode = (WrapMode)(ExprUtility.Xor((-2097817526), (-2097817525)));
					((AnimationState)(state)).time = (Mathf.Min((((AnimationState)(state)).time - clipOffset), (((AnimationClip)(animationClip)).length)));
					goto IL_0214;
				default:
					state = ((Animation)(((ActorActionClip<Animation>)(this)).actor))[(string)(((UnityEngine.Object)(animationClip)).name)];
					((AnimationState)(state)).time = (time * playbackSpeed);
					num2 = ((AnimationClip)(animationClip)).length / playbackSpeed;
					if (((Slate.ActionClip)(this)).length <= num2)
					{
						num = 4;
						break;
					}
					goto IL_0214;
				case 5:
					if (((Slate.ActionClip)(this)).length > num2)
					{
						num = 2;
						break;
					}
					goto IL_0094;
				case 1:
					((AnimationState)(state)).wrapMode = (WrapMode)(4);
					((AnimationState)(state)).time = (Mathf.PingPong((((AnimationState)(state)).time - clipOffset), (((AnimationClip)(animationClip)).length)));
					goto IL_0094;
				case 0:
					((AnimationState)(state)).wrapMode = (WrapMode)(2);
					((AnimationState)(state)).time = (Mathf.Repeat((ExprUtility.Subtract((((AnimationState)(state)).time), (clipOffset))), (((AnimationClip)(animationClip)).length)));
					goto IL_0094;
				case 2:
					num = ((((AnimationClip)(animationClip)).wrapMode == (WrapMode)(4)) ? 1 : 0);
					break;
				case 3:
					{
						((AnimationState)(state)).layer = (((CutsceneTrack)(((PlayAnimationClip)(this)).track)).layerOrder + 11);
						((AnimationState)(state)).weight = (((Slate.ActionClip)(this)).GetClipWeight((time)) * ((CutsceneTrack)(((PlayAnimationClip)(this)).track)).GetTrackWeight());
						((AnimationState)(state)).blendMode = (AnimationBlendMode)((int)((AnimationTrack)(((PlayAnimationClip)(this)).track)).animationBlendMode);
						((AnimationState)(state)).enabled = (((byte)(1))) != 0;
						((Animation)(((ActorActionClip<Animation>)(this)).actor)).Sample();
						return;
					}
					IL_0214:
					num = 5;
					break;
					IL_0094:
					num = 3;
					break;
				}
			}
		}

		protected override void OnReverse()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					((TransformSnapshot)(snapShot)).Restore();
					((AnimationState)(state)).enabled = (((byte)(0))) != 0;
					if (!isListClip)
					{
						break;
					}
					return;
				case 1:
					((Animation)(((ActorActionClip<Animation>)(this)).actor)).RemoveClip((AnimationClip)(animationClip));
					return;
				}
				num = 1;
			}
		}

		protected override void OnExit()
		{
			((AnimationState)(state)).enabled = (((byte)(0))) != 0;
		}

		protected override void OnReverseEnter()
		{
			((AnimationState)(state)).enabled = (((byte)(1))) != 0;
		}

		string IDirectable.get_name()
		{
			return ((UnityEngine.Object)(this)).name;
		}
	}
}
