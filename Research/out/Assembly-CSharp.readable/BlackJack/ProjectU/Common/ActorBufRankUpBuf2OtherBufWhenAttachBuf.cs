using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufRankUpBuf2OtherBufWhenAttachBuf : ActorBufRankUpBuf2OtherBuf, IActorBufTriggerableWhenAttachBuf
{
	public ActorBufRankUpBuf2OtherBufWhenAttachBuf(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	public void _0024rlC(ActorBufBase p1)
	{
		List<BufCategory> p2 = new List<BufCategory>();
		ConfigDataBufCategorySetInfo configDataBufCategorySetInfo = ConfigDataLoader.Instance.GetConfigDataBufCategorySetInfo(_0024RlC());
		if (configDataBufCategorySetInfo != null)
		{
			p2 = configDataBufCategorySetInfo.Categories;
		}
		if (p1._0024Dl(p2))
		{
			_0024QlC();
		}
	}

	public int _0024RlC()
	{
		return m_confInfo.FuncParams.get_Item(5);
	}
}
