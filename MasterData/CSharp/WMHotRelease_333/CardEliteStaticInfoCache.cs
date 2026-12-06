public class CardEliteStaticInfoCache : BaseStaticInfoCacheWithTwoParam<CardEliteStaticInfo>
{
	private static CardEliteStaticInfoCache _inst;

	public static CardEliteStaticInfoCache inst
	{
		get
		{
			if (_inst == null)
			{
				_inst = new CardEliteStaticInfoCache();
				_inst.Init((string cardId, string elite) => new CardEliteStaticInfo(cardId, elite));
			}
			return _inst;
		}
	}
}
