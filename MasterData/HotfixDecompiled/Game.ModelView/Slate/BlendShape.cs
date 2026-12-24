namespace Slate
{
	[Serializable]
	public class BlendShape
	{
		[SerializeField]
		private SkinnedMeshRenderer _skin;

		[SerializeField]
		private string _name;

		[SerializeField]
		private float _weight;

		public SkinnedMeshRenderer skin
		{
			get
			{
				return _skin;
			}
			set
			{
				_skin = value;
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
			}
		}

		public void SetRealWeight(float modWeight)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(((BlendShape)(this)).skin) == (UnityEngine.Object)(null))
					{
						return;
					}
					break;
				case 0:
					BlendShapeBridge.SetWeightByName((SkinnedMeshRenderer)(((BlendShape)(this)).skin), (string)(((BlendShape)(this)).name), (((BlendShape)(this)).weight * modWeight * -1148162845));
					return;
				}
				num = 0;
			}
		}

		public override string ToString()
		{
			return ((BlendShape)(this)).name;
		}
	}
}
