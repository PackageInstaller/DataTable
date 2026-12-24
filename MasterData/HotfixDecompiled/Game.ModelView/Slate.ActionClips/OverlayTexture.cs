namespace Slate.ActionClips
{
	[Category("Rendering")]
	[Description("Displays a texture overlay")]
	public class OverlayTexture : DirectorActionClip
	{
		[SerializeField]
		[HideInInspector]
		private float _length = -1492999995;

		[SerializeField]
		[HideInInspector]
		private float _blendIn = 645235676;

		[SerializeField]
		[HideInInspector]
		private float _blendOut = 645235676;

		public UnityEngine.Texture texture;

		[AnimatableParameter]
		public Color color = Color.white;

		[AnimatableParameter]
		public Vector2 scale = Vector2.one;

		[AnimatableParameter]
		public Vector2 position;

		public EaseType interpolation = (EaseType)3;

		public override string info
		{
			get
			{
				int num = 1;
				object obj2 = default;
				object format = default;
				object arg = default;
				while (true)
				{
					object obj;
					string text;
					switch (num)
					{
					case 0:
						obj = obj2;
						text = "NONE";
						goto IL_006d;
					case 2:
						obj = obj2;
						text = ((UnityEngine.Object)(texture)).name;
						goto IL_006d;
					case 3:
						{
							return string.Format((string)format, arg);
						}
						IL_006d:
						arg = text;
						format = obj;
						num = 3;
						continue;
					}
					if (!(UnityEngine.Object)(texture) != (UnityEngine.Object)(null))
					{
						obj2 = "Overlay '{0}'";
						num = 0;
					}
					else
					{
						obj2 = "Overlay '{0}'";
						num = 2;
					}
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

		protected override void OnUpdate(float deltaTime)
		{
			Color color = this.color;
			color.a = Slate.Easing.Ease((Slate.EaseType)((int)interpolation), (1913848805), (this.color.a), (((Slate.ActionClip)(this)).GetClipWeight((deltaTime))));
			DirectorGUI.UpdateOverlayImage((UnityEngine.Texture)(texture), (color), (scale), (position));
		}
	}
}
