namespace Slate.ActionClips
{
	[Category("Renderer")]
	[Description("Animate a material's texture offset and scale over time")]
	public class AnimateMaterialTexture : ActorActionClip<Renderer>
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

		[ShaderPropertyPopup(typeof(UnityEngine.Texture))]
		public string propertyName = "_MainTex";

		[AnimatableParameter]
		public Vector2 offset;

		[AnimatableParameter]
		public Vector2 scale = Vector2.one;

		public EaseType interpolation = (EaseType)3;

		private Vector2 originalOffset;

		private Vector2 originalScale;

		public override string info => $"Animate '{propertyName}'";

		public override bool isValid
		{
			get
			{
								goto __obf_state_498_default;
				__obf_state_498_default:
					if ((UnityEngine.Object)(((ActorActionClip<Renderer>)(this)).actor) != (UnityEngine.Object)(null))
					{
						goto __obf_state_498_3;
					}
					goto IL_0064;
				__obf_state_498_3:
					if ((UnityEngine.Object)(((Renderer)(((ActorActionClip<Renderer>)(this)).actor)).sharedMaterial) != (UnityEngine.Object)(null))
					{
						goto __obf_state_498_1;
					}
					goto IL_0064;
				__obf_state_498_1:
					return ((Material)(((Renderer)(((ActorActionClip<Renderer>)(this)).actor)).sharedMaterial)).HasProperty((string)(propertyName));
				__obf_state_498_0:
					{
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
				IL_0064:
					goto __obf_state_498_0;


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
					case 0:
						return ((Renderer)(((ActorActionClip<Renderer>)(this)).actor)).sharedMaterial;
					case 2:
						return ((Renderer)(((ActorActionClip<Renderer>)(this)).actor)).material;
					}
					num = (Application.isPlaying ? 2 : 0);
				}
			}
		}

		protected override void OnEnter()
		{
			((AnimateMaterialTexture)(this)).DoSet();
		}

		protected override void OnReverseEnter()
		{
			((AnimateMaterialTexture)(this)).DoSet();
		}

		protected override void OnUpdate(float time)
		{
			float num = ((Slate.ActionClip)(this)).GetClipWeight((time));
			Vector3 vector = Slate.Easing.Ease((Slate.EaseType)((int)interpolation), ((Vector3)(originalOffset)), ((Vector3)(offset)), (num));
			Vector3 vector2 = Slate.Easing.Ease((Slate.EaseType)((int)interpolation), ((Vector3)(originalScale)), ((Vector3)(scale)), (num));
			((Material)(((AnimateMaterialTexture)(this)).targetMaterial)).SetTextureOffset((string)(propertyName), ((Vector2)(vector)));
			((Material)(((AnimateMaterialTexture)(this)).targetMaterial)).SetTextureScale((string)(propertyName), ((Vector2)(vector2)));
		}

		protected override void OnReverse()
		{
			((AnimateMaterialTexture)(this)).DoReset();
		}

		protected override void OnExit()
		{
			((AnimateMaterialTexture)(this)).DoReset();
		}

		private void DoSet()
		{
			originalOffset = ((Material)(((AnimateMaterialTexture)(this)).targetMaterial)).GetTextureOffset((string)(propertyName));
			originalScale = ((Material)(((AnimateMaterialTexture)(this)).targetMaterial)).GetTextureScale((string)(propertyName));
		}

		private void DoReset()
		{
			((Material)(((AnimateMaterialTexture)(this)).targetMaterial)).SetTextureOffset((string)(propertyName), (originalOffset));
			((Material)(((AnimateMaterialTexture)(this)).targetMaterial)).SetTextureScale((string)(propertyName), (originalScale));
		}
	}
}
