public class SkinInfoCache : BaseStaticInfoCacheWithTwoParam<SkinInfo>
{
	private static SkinInfoCache _inst;

	public static SkinInfoCache inst
	{
		get
		{
			if (_inst == null)
			{
				_inst = new SkinInfoCache();
				_inst.Init((string cardId, string skinId) => new SkinInfo(cardId, skinId));
			}
			return _inst;
		}
	}
}
