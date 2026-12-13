using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufRankUpBuf2OtherBufWhenAttachBuf : ActorBufRankUpBuf2OtherBuf, IActorBufTriggerableWhenAttachBuf
{
	public ActorBufRankUpBuf2OtherBufWhenAttachBuf(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	public void _0024xFC(ActorBufBase _1)
	{
		List<BufCategory> list = new List<BufCategory>();
		ConfigDataBufCategorySetInfo configDataBufCategorySetInfo = ConfigDataLoader.Instance.GetConfigDataBufCategorySetInfo(_0024XFC());
		if (configDataBufCategorySetInfo != null)
		{
			list = configDataBufCategorySetInfo.Categories;
		}
		if (_1._0024Dl(list))
		{
			_0024WFC();
		}
	}

	public int _0024XFC()
	{
		return m_confInfo.FuncParams.get_Item(5);
	}
}
