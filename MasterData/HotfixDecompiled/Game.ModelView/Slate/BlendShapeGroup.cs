namespace Slate
{
	[Serializable]
	public class BlendShapeGroup
	{
		[SerializeField]
		private string _UID;

		[SerializeField]
		private string _name = "(rename me)";

		[SerializeField]
		private float _weight;

		[SerializeField]
		private List<BlendShape> _blendShapes = new List<BlendShape>();

		public string UID
		{
			get
			{
				return _UID;
			}
			private set
			{
				_UID = value;
			}
		}

		public string name
		{
			get
			{
				return _name;
			}
			set
			{
				_name = value;
			}
		}

		public float weight
		{
			get
			{
				return _weight;
			}
			set
			{
				_weight = value;
				((BlendShapeGroup)(this)).SetBlendWeights();
			}
		}

		public List<BlendShape> blendShapes => _blendShapes;

		public BlendShapeGroup()
		{
			((BlendShapeGroup)(this)).UID = (string)(Guid.NewGuid().ToString());
		}

		private void SetBlendWeights()
		{
			int num2 = default;
						goto __obf_state_283_default;
			__obf_state_283_1:
				((BlendShape)(((BlendShapeGroup)(this)).blendShapes[num2])).SetRealWeight((((BlendShapeGroup)(this)).weight));
				num2 += 1;
				goto IL_0073;
			__obf_state_283_2:
				if (num2 >= ((BlendShapeGroup)(this)).blendShapes.Count)
				{
					return;
				}
				goto __obf_state_283_1;
			__obf_state_283_default:
				{
					num2 = 0;
					goto IL_0073;
				}
			IL_0073:
				goto __obf_state_283_2;


		}

		public override string ToString()
		{
			return ((BlendShapeGroup)(this)).name;
		}
	}
}
