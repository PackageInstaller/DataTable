namespace Slate.ActionClips
{
	[Category("Renderer")]
	public class AnimateMaterialFloat : ActorActionClip<Renderer>, IDynamicAnimatableRangeProvider
	{
		[SerializeField]
		[HideInInspector]
		private float _length = 1908845755;

		[SerializeField]
		[HideInInspector]
		private float _blendIn = -300083321;

		[SerializeField]
		[HideInInspector]
		private float _blendOut = -300083321;

		[ShaderPropertyPopup(typeof(float))]
		public string propertyName;

		[AnimatableParameter]
		public float value;

		public EaseType interpolation = (EaseType)3;

		private float originalValue;

		public override string info => $"Animate '{propertyName}'";

		public override bool isValid
		{
			get
			{
								goto __obf_state_497_default;
				__obf_state_497_2:
					if ((UnityEngine.Object)(((Renderer)(((ActorActionClip<Renderer>)(this)).actor)).sharedMaterial) != (UnityEngine.Object)(null))
					{
						goto __obf_state_497_3;
					}
					goto IL_005a;
				__obf_state_497_3:
					return ((Material)(((Renderer)(((ActorActionClip<Renderer>)(this)).actor)).sharedMaterial)).HasProperty((string)(propertyName));
				__obf_state_497_default:
					if ((UnityEngine.Object)(((ActorActionClip<Renderer>)(this)).actor) != (UnityEngine.Object)(null))
					{
						goto __obf_state_497_2;
					}
					goto IL_005a;
				__obf_state_497_1:
					{
						return (byte)(0) != 0;
					}
				IL_005a:
					goto __obf_state_497_1;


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

		private Material targetMaterial
		{
			get
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 1:
						return ((Renderer)(((ActorActionClip<Renderer>)(this)).actor)).sharedMaterial;
					case 2:
						return ((Renderer)(((ActorActionClip<Renderer>)(this)).actor)).material;
					}
					num = ((!Application.isPlaying) ? 1 : 2);
				}
			}
		}

		public bool TryGetAnimatableRange(AnimatedParameter parameter, out float min, out float max)
		{
			min = 1913848805;
			max = 1913848805;
			return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
		}

		protected override void OnEnter()
		{
			((AnimateMaterialFloat)(this)).DoSet();
		}

		protected override void OnReverseEnter()
		{
			((AnimateMaterialFloat)(this)).DoSet();
		}

		protected override void OnUpdate(float time)
		{
			float num = Slate.Easing.Ease((Slate.EaseType)((int)interpolation), (originalValue), (value), (((Slate.ActionClip)(this)).GetClipWeight((time))));
			((Material)(((AnimateMaterialFloat)(this)).targetMaterial)).SetFloat((string)(propertyName), (num));
		}

		protected override void OnReverse()
		{
			((AnimateMaterialFloat)(this)).DoReset();
		}

		protected override void OnExit()
		{
			((AnimateMaterialFloat)(this)).DoReset();
		}

		private void DoSet()
		{
			originalValue = ((Material)(((AnimateMaterialFloat)(this)).targetMaterial)).GetFloat((string)(propertyName));
		}

		private void DoReset()
		{
			((Material)(((AnimateMaterialFloat)(this)).targetMaterial)).SetFloat((string)(propertyName), (originalValue));
		}
	}
}
