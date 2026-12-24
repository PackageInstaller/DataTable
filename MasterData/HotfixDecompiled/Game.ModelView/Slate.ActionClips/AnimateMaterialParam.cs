namespace Slate.ActionClips
{
	[Name("材质参数动画")]
	[Category("Renderer")]
	public class AnimateMaterialParam : ActorActionClip<Renderer>
	{
		public enum ParamType
		{
			Float,
			Color,
			Vector4
		}

		[SerializeField]
		[HideInInspector]
		private float _length = 1908845755;

		[SerializeField]
		[HideInInspector]
		private float _blendIn = -300083321;

		[SerializeField]
		[HideInInspector]
		private float _blendOut = -300083321;

		public ParamType paramType;

		[HideInInspector]
		[ShaderPropertyPopup(typeof(float))]
		public string floatPropName;

		[HideInInspector]
		[ShaderPropertyPopup(typeof(Color))]
		public string colorPropName;

		[HideInInspector]
		[ShaderPropertyPopup(typeof(Vector4))]
		public string vectorPropName;

		[AnimatableParameter]
		public float floatValue;

		[AnimatableParameter]
		public Color colorValue = Color.white;

		[AnimatableParameter]
		public Vector4 vectorValue;

		public EaseType interpolation = (EaseType)3;

		private float _origFloat;

		private Color _origColor;

		private Vector4 _origVector;

		public string activePropertyName
		{
			get
			{
				int num = 4;
				ParamType paramType = default;
				while (true)
				{
					switch (num)
					{
					default:
						paramType = this.paramType;
						num = ((paramType != (ParamType)ExprUtility.Xor((-2097817526), (-2097817525))) ? 0 : 3);
						break;
					case 0:
						num = ((paramType != (ParamType)2) ? 2 : 1);
						break;
					case 1:
						return vectorPropName;
					case 3:
						return colorPropName;
					case 2:
						return floatPropName;
					}
				}
			}
		}

		public override string info
		{
			get
			{
				int num = 0;
				string text = default;
				while (true)
				{
					switch (num)
					{
					case 1:
						return $"动画 '{text}'";
					}
					text = ((AnimateMaterialParam)(this)).activePropertyName;
					if (!string.IsNullOrEmpty(text))
					{
						num = 1;
						continue;
					}
					return "(未选择参数)";
				}
			}
		}

		public override bool isValid
		{
			get
			{
				int num = 0;
				string text = default;
				while (true)
				{
					switch (num)
					{
					case 4:
						return (byte)(0) != 0;
					default:
						if (!(UnityEngine.Object)(((ActorActionClip<Renderer>)(this)).actor) == (UnityEngine.Object)(null))
						{
							num = 5;
							break;
						}
						goto IL_0026;
					case 3:
						text = ((AnimateMaterialParam)(this)).activePropertyName;
						num = (string.IsNullOrEmpty(text) ? 1 : 2);
						break;
					case 5:
						if ((UnityEngine.Object)(((Renderer)(((ActorActionClip<Renderer>)(this)).actor)).sharedMaterial) == (UnityEngine.Object)(null))
						{
							goto IL_0026;
						}
						num = 3;
						break;
					case 2:
						return ((Material)(((Renderer)(((ActorActionClip<Renderer>)(this)).actor)).sharedMaterial)).HasProperty((string)(text));
					case 1:
						{
							return (byte)(0) != 0;
						}
						IL_0026:
						num = 4;
						break;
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
					num = ((!Application.isPlaying) ? 0 : 2);
				}
			}
		}

		protected override void OnEnter()
		{
			((AnimateMaterialParam)(this)).CacheOriginals();
		}

		protected override void OnReverseEnter()
		{
			((AnimateMaterialParam)(this)).CacheOriginals();
		}

		protected override void OnReverse()
		{
			((AnimateMaterialParam)(this)).RestoreOriginals();
		}

		protected override void OnExit()
		{
			((AnimateMaterialParam)(this)).RestoreOriginals();
		}

		protected override void OnUpdate(float time)
		{
			int num = 2;
			float num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					((Material)(((AnimateMaterialParam)(this)).targetMaterial)).SetColor((string)(colorPropName), (Slate.Easing.Ease((Slate.EaseType)((int)interpolation), (_origColor), (colorValue), (num2))));
					return;
				case 3:
					((Material)(((AnimateMaterialParam)(this)).targetMaterial)).SetFloat((string)(floatPropName), (Slate.Easing.Ease((Slate.EaseType)((int)interpolation), (_origFloat), (floatValue), (num2))));
					return;
				case 1:
					((Material)(((AnimateMaterialParam)(this)).targetMaterial)).SetVector((string)(vectorPropName), (Vector4.Lerp((_origVector), (vectorValue), (num2))));
					return;
				}
				num2 = ((Slate.ActionClip)(this)).GetClipWeight((time));
				switch (paramType)
				{
				default:
					return;
				case ParamType.Float:
					num = 3;
					break;
				case ParamType.Color:
					num = 0;
					break;
				case ParamType.Vector4:
					num = 1;
					break;
				}
			}
		}

		private void CacheOriginals()
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 0:
					_origFloat = ((Material)(((AnimateMaterialParam)(this)).targetMaterial)).GetFloat((string)(floatPropName));
					return;
				case 3:
					_origColor = ((Material)(((AnimateMaterialParam)(this)).targetMaterial)).GetColor((string)(colorPropName));
					return;
				case 1:
					_origVector = ((Material)(((AnimateMaterialParam)(this)).targetMaterial)).GetVector((string)(vectorPropName));
					return;
				}
				switch (paramType)
				{
				default:
					return;
				case ParamType.Float:
					num = 0;
					break;
				case ParamType.Vector4:
					num = 1;
					break;
				case ParamType.Color:
					num = 3;
					break;
				}
			}
		}

		private void RestoreOriginals()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 2:
					((Material)(((AnimateMaterialParam)(this)).targetMaterial)).SetFloat((string)(floatPropName), (_origFloat));
					return;
				case 3:
					((Material)(((AnimateMaterialParam)(this)).targetMaterial)).SetColor((string)(colorPropName), (_origColor));
					return;
				case 0:
					((Material)(((AnimateMaterialParam)(this)).targetMaterial)).SetVector((string)(vectorPropName), (_origVector));
					return;
				}
				switch (paramType)
				{
				case ParamType.Color:
					num = 3;
					break;
				default:
					return;
				case ParamType.Float:
					num = 2;
					break;
				case ParamType.Vector4:
					num = 0;
					break;
				}
			}
		}
	}
}
