namespace UnityEngine.AddressableAssets
{
	[Serializable]
	public class AssetLabelReference : IKeyEvaluator
	{
		[SerializeField]
		[FormerlySerializedAs("m_labelString")]
		private string m_LabelString;

		public string labelString
		{
			get
			{
				return m_LabelString;
			}
			set
			{
				m_LabelString = value;
			}
		}

		public object RuntimeKey
		{
			get
			{
				if (labelString == null)
				{
					labelString = string.Empty;
				}
				return labelString;
			}
		}

		public bool RuntimeKeyIsValid()
		{
			return !string.IsNullOrEmpty(RuntimeKey.ToString());
		}

		public override int GetHashCode()
		{
			return labelString.GetHashCode();
		}
	}
}
