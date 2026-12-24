namespace Slate.ActionClips
{
	[Category("Character")]
	[Description("Animates a single blend shape chosen from within the whole actor gameobject hierarchy.")]
	public class AnimateBlendShape : ActorActionClip
	{
		[SerializeField]
		[HideInInspector]
		private float _length = 1908845755;

		[SerializeField]
		[HideInInspector]
		private float _blendIn = 645235676;

		[SerializeField]
		[HideInInspector]
		private float _blendOut = 645235676;

		[SerializeField]
		[HideInInspector]
		private string _skinName;

		[SerializeField]
		[HideInInspector]
		private string _shapeName;

		[AnimatableParameter(-1f, 2f)]
		public float weight = 1908845755;

		private float originalWeight;

		private bool _shapeAvailable;

		private SkinnedMeshRenderer _skinnedMesh;

		public override string info => $"Animate '{((AnimateBlendShape)(this)).shapeName}'";

		public override bool isValid
		{
			get
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 2:
						return BlendShapeBridge.HasShape((SkinnedMeshRenderer)(((AnimateBlendShape)(this)).skinnedMesh), (string)(((AnimateBlendShape)(this)).shapeName));
					case 1:
						return (byte)(0) != 0;
					}
					num = ((UnityEngine.Object)(((AnimateBlendShape)(this)).skinnedMesh) != (UnityEngine.Object)(null) ? 2 : 1);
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

		public override bool canCrossBlend => (byte)(1) != 0;

		public string skinName
		{
			get
			{
				return _skinName;
			}
			set
			{
				_skinName = value;
				_skinnedMesh = null;
			}
		}

		public string shapeName
		{
			get
			{
				return _shapeName;
			}
			set
			{
				_shapeName = value;
			}
		}

		private SkinnedMeshRenderer skinnedMesh
		{
			get
			{
								goto __obf_state_456_default;
				__obf_state_456_default:
					if ((UnityEngine.Object)(((Slate.ActionClip)(this)).actor) != (UnityEngine.Object)(null))
					{
						goto __obf_state_456_1;
					}
					goto IL_008b;
				__obf_state_456_3:
					_skinnedMesh = ((IEnumerable<SkinnedMeshRenderer>)(((GameObject)(((Slate.ActionClip)(this)).actor)).GetComponentsInChildren<SkinnedMeshRenderer>())).ToList().Find((SkinnedMeshRenderer s) => ((UnityEngine.Object)(s)).name == ((AnimateBlendShape)(this)).skinName);
					goto IL_008b;
				__obf_state_456_1:
					if ((UnityEngine.Object)(_skinnedMesh) == (UnityEngine.Object)(null))
					{
						goto __obf_state_456_3;
					}
					goto IL_008b;
				__obf_state_456_2:
					{
						return _skinnedMesh;
					}
				IL_008b:
					goto __obf_state_456_2;


			}
		}

		protected override void OnEnter()
		{
			int num = 4;
			AnimateBlendShape animateBlendShape3 = default;
			AnimateBlendShape animateBlendShape = default;
			int shapeAvailable = default;
			while (true)
			{
				AnimateBlendShape animateBlendShape2;
				int num2;
				switch (num)
				{
				case 2:
					originalWeight = BlendShapeBridge.GetWeightByName((SkinnedMeshRenderer)(((AnimateBlendShape)(this)).skinnedMesh), (string)(((AnimateBlendShape)(this)).shapeName));
					BlendShapeBridge.PreloadShape((SkinnedMeshRenderer)(((AnimateBlendShape)(this)).skinnedMesh), (string)(((AnimateBlendShape)(this)).shapeName));
					return;
				case 0:
					animateBlendShape2 = animateBlendShape3;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0106;
				case 3:
					animateBlendShape2 = animateBlendShape3;
					num2 = (BlendShapeBridge.HasShape((SkinnedMeshRenderer)(((AnimateBlendShape)(this)).skinnedMesh), (string)(((AnimateBlendShape)(this)).shapeName)) ? 1 : 0);
					goto IL_0106;
				case 1:
					{
						animateBlendShape._shapeAvailable = (byte)shapeAvailable != 0;
						if (_shapeAvailable)
						{
							num = 2;
							continue;
						}
						return;
					}
					IL_0106:
					shapeAvailable = num2;
					animateBlendShape = animateBlendShape2;
					num = 1;
					continue;
				}
				_skinnedMesh = null;
				if ((UnityEngine.Object)(((AnimateBlendShape)(this)).skinnedMesh) != (UnityEngine.Object)(null))
				{
					animateBlendShape3 = this;
					num = 3;
				}
				else
				{
					animateBlendShape3 = this;
					num = 0;
				}
			}
		}

		protected override void OnUpdate(float deltaTime)
		{
						goto __obf_state_457_default;
			__obf_state_457_1:
				if ((UnityEngine.Object)(((AnimateBlendShape)(this)).skinnedMesh) != (UnityEngine.Object)(null))
				{
					goto __obf_state_457_0;
				}
				return;
			__obf_state_457_default:
				if (_shapeAvailable)
				{
					goto __obf_state_457_1;
				}
				return;
			__obf_state_457_0:
				{
					float num2 = Slate.Easing.Ease((Slate.EaseType)(3), (originalWeight), (weight), (((Slate.ActionClip)(this)).GetClipWeight((deltaTime))));
					BlendShapeBridge.SetWeightByName((SkinnedMeshRenderer)(((AnimateBlendShape)(this)).skinnedMesh), (string)(((AnimateBlendShape)(this)).shapeName), (num2 * -1148162845));
					return;
				}


		}

		protected override void OnReverse()
		{
						goto __obf_state_458_default;
			__obf_state_458_default:
				if (_shapeAvailable)
				{
					goto __obf_state_458_1;
				}
				return;
			__obf_state_458_2:
				BlendShapeBridge.SetWeightByName((SkinnedMeshRenderer)(((AnimateBlendShape)(this)).skinnedMesh), (string)(((AnimateBlendShape)(this)).shapeName), (originalWeight));
				return;
			__obf_state_458_1:
				if ((UnityEngine.Object)(((AnimateBlendShape)(this)).skinnedMesh) != (UnityEngine.Object)(null))
				{
					goto __obf_state_458_2;
				}
				return;


		}
	}
}
