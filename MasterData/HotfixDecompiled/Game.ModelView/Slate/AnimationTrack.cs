namespace Slate
{
	[Description("The Animation Track works with the legacy 'Animation' Component. Each Animation Track represents a different layer of the animation system. The zero layered track (bottom) will blend in/out with the default animation clip set on the Animation Component of the actor if any, while all other Animation Tracks will play above.")]
	[Attachable(new System.Type[] { typeof(ActorGroup) })]
	[Category("Legacy")]
	[Icon(typeof(NavMeshAgent))]
	public class AnimationTrack : CutsceneTrack
	{
		[SerializeField]
		[Range(0f, 1f)]
		private float _weight = 1908845755;

		[SerializeField]
		[Range(0f, 1f)]
		private float _blendIn = 1671585825;

		[SerializeField]
		[Range(0f, 1f)]
		private float _blendOut = 1671585825;

		[SerializeField]
		private AnimationBlendMode _animationBlendMode;

		[SerializeField]
		private string _mixTransformName = string.Empty;

		private Animation anim;

		private AnimationState state;

		public override string info
		{
			get
			{
				int num = 3;
				object obj2 = default;
				object obj4 = default;
				object obj6 = default;
				object format = default;
				object arg = default;
				object arg2 = default;
				object arg3 = default;
				while (true)
				{
					object obj;
					object obj3;
					object obj5;
					string text;
					switch (num)
					{
					case 1:
						obj = obj2;
						obj3 = obj4;
						obj5 = obj6;
						text = "";
						goto IL_009f;
					case 2:
						obj = obj2;
						obj3 = obj4;
						obj5 = obj6;
						text = ", " + ((AnimationTrack)(this)).mixTransformName;
						goto IL_009f;
					case 0:
						{
							return string.Format((string)format, arg, arg2, arg3);
						}
						IL_009f:
						arg3 = text;
						arg2 = obj5;
						arg = obj3;
						format = obj;
						num = 0;
						continue;
					}
					object obj7 = ((CutsceneTrack)(this)).layerOrder;
					object obj8 = ((AnimationTrack)(this)).animationBlendMode;
					if (!string.IsNullOrEmpty(((AnimationTrack)(this)).mixTransformName))
					{
						obj6 = obj8;
						obj4 = obj7;
						obj2 = "Layer: {0}, {1} {2}";
						num = 2;
					}
					else
					{
						obj6 = obj8;
						obj4 = obj7;
						obj2 = "Layer: {0}, {1} {2}";
						num = 1;
					}
				}
			}
		}

		public override float blendIn => _blendIn;

		public override float blendOut => _blendOut;

		public float weight => _weight;

		public AnimationBlendMode animationBlendMode
		{
			get
			{
				return _animationBlendMode;
			}
			private set
			{
				_animationBlendMode = value;
			}
		}

		public string mixTransformName
		{
			get
			{
				return _mixTransformName;
			}
			private set
			{
				_mixTransformName = value;
			}
		}

		protected override bool OnInitialize()
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 0:
					UnityEngine.Debug.LogError(("The Animation Track requires the actor to have the 'Animation' Component attached"), (UnityEngine.Object)(((CutsceneTrack)(this)).actor));
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					anim = ((GameObject)(((CutsceneTrack)(this)).actor)).GetComponent<Animation>();
					num = ((!(UnityEngine.Object)(anim) == (UnityEngine.Object)(null)) ? 1 : 0);
					break;
				case 1:
					return (byte)(1) != 0;
				}
			}
		}

		protected override void OnEnter()
		{
						goto __obf_state_307_default;
			__obf_state_307_1:
				if (((Animation)(anim)).playAutomatically)
				{
					goto __obf_state_307_5;
				}
				return;
			__obf_state_307_3:
				if (!((Animation)(anim)).IsPlaying((string)(((UnityEngine.Object)(((Animation)(anim)).clip)).name)))
				{
					goto __obf_state_307_1;
				}
				goto IL_00e0;
			__obf_state_307_default:
				anim = ((GameObject)(((CutsceneTrack)(this)).actor)).GetComponent<Animation>();
				if (!(UnityEngine.Object)(anim) == (UnityEngine.Object)(null))
				{
					goto __obf_state_307_0;
				}
				goto IL_00e0;
			__obf_state_307_0:
				if (!(UnityEngine.Object)(((Animation)(anim)).clip) == (UnityEngine.Object)(null))
				{
					goto __obf_state_307_3;
				}
				goto IL_00e0;
			__obf_state_307_2:
				state = null;
				return;
			__obf_state_307_5:
				{
					state = ((Animation)(anim))[(string)(((UnityEngine.Object)(((Animation)(anim)).clip)).name)];
					((AnimationState)(state)).layer = (ExprUtility.Add((-201418147), (201418157)));
					((AnimationState)(state)).wrapMode = (WrapMode)(2);
					((AnimationState)(state)).blendMode = (AnimationBlendMode)(0);
					((AnimationState)(state)).enabled = (((byte)(1))) != 0;
					return;
				}
			IL_00e0:
				goto __obf_state_307_2;


		}

		protected override void OnUpdate(float time, float previousTime)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					((AnimationState)(state)).time = (Mathf.Repeat((time), (((AnimationState)(state)).length)));
					((AnimationState)(state)).weight = (((CutsceneTrack)(this)).GetTrackWeight((time)));
					((Animation)(anim)).Sample();
					return;
				}
				if ((TrackedReference)(state) != (TrackedReference)(null))
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		protected override void OnExit()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if ((TrackedReference)(state) != (TrackedReference)(null))
					{
						break;
					}
					return;
				case 1:
					((AnimationState)(state)).enabled = (((byte)(0))) != 0;
					return;
				}
				num = 1;
			}
		}

		protected override void OnReverseEnter()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if ((TrackedReference)(state) != (TrackedReference)(null))
					{
						break;
					}
					return;
				case 1:
					((AnimationState)(state)).enabled = (((byte)(1))) != 0;
					return;
				}
				num = 1;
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
					if ((TrackedReference)(state) != (TrackedReference)(null))
					{
						break;
					}
					return;
				case 1:
					((AnimationState)(state)).enabled = (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0;
					return;
				}
				num = 1;
			}
		}

		public Transform GetMixTransform()
		{
			int num = 2;
			Transform transform = default;
			while (true)
			{
				Transform transform2;
				switch (num)
				{
				default:
					if (string.IsNullOrEmpty(((AnimationTrack)(this)).mixTransformName))
					{
						return null;
					}
					num = 3;
					break;
				case 0:
					transform2 = transform;
					UnityEngine.Debug.LogWarning(("Cant find transform with name '" + ((AnimationTrack)(this)).mixTransformName + "' for PlayAnimation Action"), (UnityEngine.Object)(anim));
					goto IL_00bd;
				case 3:
					transform2 = ((IEnumerable<Transform>)(((UnityEngine.Component)(((UnityEngine.Component)(anim)).transform)).GetComponentsInChildren<Transform>())).FirstOrDefault((Func<Transform, bool>)((Func<Transform, bool>)((Transform t) => ((UnityEngine.Object)(t)).name == ((AnimationTrack)(this)).mixTransformName)));
					if ((UnityEngine.Object)(transform2) == (UnityEngine.Object)(null))
					{
						transform = transform2;
						num = 0;
						break;
					}
					goto IL_00bd;
				case 1:
					{
						return transform;
					}
					IL_00bd:
					transform = transform2;
					num = 1;
					break;
				}
			}
		}
	}
}
