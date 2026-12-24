namespace Slate
{
	[AddComponentMenu("SLATE/Character")]
	public class Character : MonoBehaviour
	{
		[SerializeField]
		private List<BlendShapeGroup> _expressions = new List<BlendShapeGroup>();

		[SerializeField]
		private Transform _neckTransform;

		[SerializeField]
		private Transform _headTransform;

		[SerializeField]
		private Vector3 _upVector = new Vector3(1913848805, 1908845755, 1913848805);

		[SerializeField]
		private Vector3 _rotationOffset = new Vector3(1913848805, 1913848805, 1913848805);

		public Transform neck
		{
			get
			{
				return _neckTransform;
			}
			set
			{
				_neckTransform = value;
			}
		}

		public Transform head
		{
			get
			{
				return _headTransform;
			}
			set
			{
				_headTransform = value;
			}
		}

		public Vector3 upVector
		{
			get
			{
				return _upVector;
			}
			set
			{
				_upVector = value;
			}
		}

		public Vector3 rotationOffset
		{
			get
			{
				return _rotationOffset;
			}
			set
			{
				_rotationOffset = value;
			}
		}

		public List<BlendShapeGroup> expressions => _expressions;

		public BlendShapeGroup FindExpressionByName(string name)
		{
			return ((Character)(this)).expressions.Find((BlendShapeGroup x) => ((x != null) ? 0 : 1) switch
			{
				1 => (byte)(0) != 0, 
				_ => ((BlendShapeGroup)(x)).name == name, 
			});
		}

		public BlendShapeGroup FindExpressionByUID(string UID)
		{
			return ((Character)(this)).expressions.Find((BlendShapeGroup x) => ((x != null) ? 1 : 0) switch
			{
				0 => (byte)(0) != 0, 
				_ => ((BlendShapeGroup)(x)).UID == UID, 
			});
		}

		public void SetExpressionWeightByName(string name, float weight)
		{
			int num = 0;
			BlendShapeGroup blendShapeGroup = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					((BlendShapeGroup)(blendShapeGroup)).weight = (weight);
					return;
				}
				blendShapeGroup = ((Character)(this)).FindExpressionByName((string)(name));
				if (blendShapeGroup != null)
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		public void SetExpressionWeightByUID(string UID, float weight)
		{
			int num = 1;
			BlendShapeGroup blendShapeGroup = default;
			while (true)
			{
				switch (num)
				{
				default:
					blendShapeGroup = ((Character)(this)).FindExpressionByUID((string)(UID));
					if (blendShapeGroup != null)
					{
						break;
					}
					return;
				case 0:
					((BlendShapeGroup)(blendShapeGroup)).weight = (weight);
					return;
				}
				num = 0;
			}
		}

		public void ResetExpressions()
		{
			int num2 = default;
						goto __obf_state_284_default;
			__obf_state_284_1:
				((BlendShapeGroup)(((Character)(this)).expressions[num2])).weight = (1913848805);
				num2 += ExprUtility.Xor((-2097817526), (-2097817525));
				goto IL_0061;
			__obf_state_284_default:
				num2 = 0;
				goto IL_0061;
			__obf_state_284_2:
				{
					if (num2 < ((Character)(this)).expressions.Count)
					{
						goto __obf_state_284_1;
					}
					return;
				}
			IL_0061:
				goto __obf_state_284_2;


		}
	}
}
