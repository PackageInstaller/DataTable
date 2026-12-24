namespace Slate.ActionClips
{
	[Category("Renderer")]
	[Description("Scroll/Offset the material texture. Usefull for scrolling backgrounds, screens, or other similar effects.")]
	public class ScrollMaterialTexture : ActorActionClip<Renderer>
	{
		[SerializeField]
		[HideInInspector]
		private float _length = 1908845755;

		[ShaderPropertyPopup(typeof(UnityEngine.Texture))]
		public string propertyName = "_MainTex";

		public Vector2 speed = new Vector2(1908845755, 1913848805);

		public EaseType interpolation = (EaseType)3;

		private Vector2 originalOffset;

		public override string info => $"Scroll Texture / sec\n{speed}";

		public override bool isValid
		{
			get
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 1:
						return ((Material)(((Renderer)(((ActorActionClip<Renderer>)(this)).actor)).sharedMaterial)).HasProperty((string)(propertyName));
					case 2:
						return (byte)(0) != 0;
					}
					num = ((UnityEngine.Object)(((ActorActionClip<Renderer>)(this)).actor) != (UnityEngine.Object)(null) ? 1 : 2);
				}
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

		public override float blendIn => ((Slate.ActionClip)(this)).length;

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
					num = ((!Application.isPlaying) ? 2 : 0);
				}
			}
		}

		protected override void OnEnter()
		{
			originalOffset = ((Material)(((ScrollMaterialTexture)(this)).targetMaterial)).GetTextureOffset((string)(propertyName));
		}

		protected override void OnUpdate(float time)
		{
			Vector3 vector = Slate.Easing.Ease((Slate.EaseType)((int)interpolation), ((Vector3)(originalOffset)), ((Vector3)((originalOffset) + ((speed) * (((Slate.ActionClip)(this)).length)))), (((Slate.ActionClip)(this)).GetClipWeight((time))));
			((Material)(((ScrollMaterialTexture)(this)).targetMaterial)).SetTextureOffset((string)(propertyName), ((Vector2)(vector)));
		}

		protected override void OnReverse()
		{
			((Material)(((ScrollMaterialTexture)(this)).targetMaterial)).SetTextureOffset((string)(propertyName), (originalOffset));
		}
	}
}
