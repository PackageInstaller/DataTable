namespace Slate.ActionClips
{
	[Category("Renderer")]
	public class AnimateMaterialColor : ActorActionClip<Renderer>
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

		[ShaderPropertyPopup(typeof(Color))]
		public string propertyName = "_Color";

		[AnimatableParameter]
		public Color color = Color.white;

		public EaseType interpolation = (EaseType)3;

		private Color originalColor;

		public override string info => $"Animate '{propertyName}'";

		public override bool isValid
		{
			get
			{
								goto __obf_state_496_default;
				__obf_state_496_2:
					return ((Material)(((Renderer)(((ActorActionClip<Renderer>)(this)).actor)).sharedMaterial)).HasProperty((string)(propertyName));
				__obf_state_496_0:
					if ((UnityEngine.Object)(((Renderer)(((ActorActionClip<Renderer>)(this)).actor)).sharedMaterial) != (UnityEngine.Object)(null))
					{
						goto __obf_state_496_2;
					}
					goto IL_004c;
				__obf_state_496_default:
					if ((UnityEngine.Object)(((ActorActionClip<Renderer>)(this)).actor) != (UnityEngine.Object)(null))
					{
						goto __obf_state_496_0;
					}
					goto IL_004c;
				__obf_state_496_3:
					{
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
				IL_004c:
					goto __obf_state_496_3;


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
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 2:
						return ((Renderer)(((ActorActionClip<Renderer>)(this)).actor)).sharedMaterial;
					case 0:
						return ((Renderer)(((ActorActionClip<Renderer>)(this)).actor)).material;
					}
					num = (Application.isPlaying ? 0 : 2);
				}
			}
		}

		protected override void OnEnter()
		{
			((AnimateMaterialColor)(this)).DoSet();
		}

		protected override void OnReverseEnter()
		{
			((AnimateMaterialColor)(this)).DoSet();
		}

		protected override void OnUpdate(float time)
		{
			Color color = Slate.Easing.Ease((Slate.EaseType)((int)interpolation), (originalColor), (this.color), (((Slate.ActionClip)(this)).GetClipWeight((time))));
			((Material)(((AnimateMaterialColor)(this)).targetMaterial)).SetColor((string)(propertyName), (color));
		}

		protected override void OnReverse()
		{
			((AnimateMaterialColor)(this)).DoReset();
		}

		protected override void OnExit()
		{
			((AnimateMaterialColor)(this)).DoReset();
		}

		private void DoSet()
		{
			originalColor = ((Material)(((AnimateMaterialColor)(this)).targetMaterial)).GetColor((string)(propertyName));
		}

		private void DoReset()
		{
			((Material)(((AnimateMaterialColor)(this)).targetMaterial)).SetColor((string)(propertyName), (originalColor));
		}
	}
}
