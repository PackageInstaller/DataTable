namespace Slate.ActionClips
{
	[Category("Character")]
	[Description("Sets a collection of BlendShapes (an expression), which you can create in the Character Component Inspector of the actor.")]
	public class CharacterExpression : ActorActionClip<Character>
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

		[HideInInspector]
		public string expressionName;

		[HideInInspector]
		public string expressionUID;

		[AnimatableParameter(0f, 1f)]
		public float weight = 1908845755;

		private float originalWeight;

		private BlendShapeGroup expression;

		public override string info
		{
			get
			{
				int num = 3;
				BlendShapeGroup blendShapeGroup = default;
				object obj3 = default;
				object obj4 = default;
				object format = default;
				object arg = default;
				while (true)
				{
					object obj2;
					string text;
					object obj;
					switch (num)
					{
					case 5:
						blendShapeGroup = (BlendShapeGroup)obj3;
						if (blendShapeGroup == null)
						{
							obj4 = "Expression '{0}'";
							num = 2;
						}
						else
						{
							obj4 = "Expression '{0}'";
							num = 4;
						}
						break;
					case 2:
						obj2 = obj4;
						text = "NONE";
						goto IL_00a6;
					case 4:
						obj2 = obj4;
						text = ((BlendShapeGroup)(blendShapeGroup)).name;
						goto IL_00a6;
					case 1:
						obj = ((CharacterExpression)(this)).ResolveExpression();
						goto IL_0082;
					default:
						if ((UnityEngine.Object)(((ActorActionClip<Character>)(this)).actor) != (UnityEngine.Object)(null))
						{
							num = 1;
							break;
						}
						obj = null;
						goto IL_0082;
					case 0:
						{
							return string.Format((string)format, arg);
						}
						IL_00a6:
						arg = text;
						format = obj2;
						num = 0;
						break;
						IL_0082:
						obj3 = obj;
						num = 5;
						break;
					}
				}
			}
		}

		public override bool isValid => (UnityEngine.Object)(((ActorActionClip<Character>)(this)).actor) != (UnityEngine.Object)(null);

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

		public override bool canCrossBlend => (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;

		private BlendShapeGroup ResolveExpression()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 2:
					return ((Character)(((ActorActionClip<Character>)(this)).actor)).FindExpressionByUID((string)(expressionUID));
				case 1:
					return ((Character)(((ActorActionClip<Character>)(this)).actor)).FindExpressionByName((string)(expressionName));
				}
				num = (string.IsNullOrEmpty(expressionUID) ? 1 : 2);
			}
		}

		protected override void OnEnter()
		{
			BlendShape blendShape = default;
			List<BlendShape> list = default;
			int num2 = default;
						goto __obf_state_459_default;
			__obf_state_459_0:
				BlendShapeBridge.PreloadShape((SkinnedMeshRenderer)(((BlendShape)(blendShape)).skin), (string)(((BlendShape)(blendShape)).name));
				goto IL_00b0;
			__obf_state_459_3:
				originalWeight = ((BlendShapeGroup)(expression)).weight;
				list = ((BlendShapeGroup)(expression)).blendShapes;
				if (list != null)
				{
					goto __obf_state_459_1;
				}
				return;
			__obf_state_459_4:
				if (num2 >= list.Count)
				{
					return;
				}
				goto __obf_state_459_5;
			__obf_state_459_default:
				expression = ((CharacterExpression)(this)).ResolveExpression();
				if (expression != null)
				{
					goto __obf_state_459_3;
				}
				return;
			__obf_state_459_1:
				num2 = 0;
				goto IL_0050;
			__obf_state_459_5:
				blendShape = list[num2];
				if (blendShape != null)
				{
					goto __obf_state_459_0;
				}
				goto IL_00b0;
			__obf_state_459_6:
				{
					num2 += 1;
					goto IL_0050;
				}
			IL_0050:
				goto __obf_state_459_4;
			IL_00b0:
				goto __obf_state_459_6;


		}

		protected override void OnUpdate(float deltaTime)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
				{
					float num2 = Slate.Easing.Ease((Slate.EaseType)(3), (originalWeight), (weight), (((Slate.ActionClip)(this)).GetClipWeight((deltaTime))));
					((BlendShapeGroup)(expression)).weight = (num2);
					return;
				}
				}
				if (expression != null)
				{
					num = 0;
					continue;
				}
				return;
			}
		}

		protected override void OnReverse()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (expression != null)
					{
						break;
					}
					return;
				case 0:
					((BlendShapeGroup)(expression)).weight = (originalWeight);
					expression = null;
					return;
				}
				num = 0;
			}
		}
	}
}
