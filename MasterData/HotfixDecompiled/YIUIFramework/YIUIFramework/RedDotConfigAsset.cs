namespace YIUIFramework
{
	public class RedDotConfigAsset : SerializedScriptableObject
	{
		[OdinSerialize]
		internal Dictionary<int, RedDotConfigData> m_AllRedDotConfigDic = new Dictionary<int, RedDotConfigData>();

		public IReadOnlyDictionary<int, RedDotConfigData> AllRedDotConfigDic
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2761))
				{
					return WrappersManagerImpl.GetPatch(2761).__Gen_Wrap_546(this);
				}
				return m_AllRedDotConfigDic;
			}
		}

		public RedDotConfigData GetConfigData(int key)
		{
			if (WrappersManagerImpl.IsPatched(2762))
			{
				return WrappersManagerImpl.GetPatch(2762).__Gen_Wrap_547(this, key);
			}
			m_AllRedDotConfigDic.TryGetValue(key, out var value);
			return value;
		}
	}
}
