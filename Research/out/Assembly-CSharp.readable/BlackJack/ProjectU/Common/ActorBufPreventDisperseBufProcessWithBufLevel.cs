using System.Collections.Generic;
using BlackJack.ConfigData;
using Google.Protobuf.Collections;

namespace BlackJack.ProjectU.Common;

public class ActorBufPreventDisperseBufProcessWithBufLevel : ActorBufBase
{
	public ActorBufPreventDisperseBufProcessWithBufLevel(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	public int _0024yq()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	public bool _0024Yq()
	{
		if (m_confInfo.FuncParams.Count > 1)
		{
			return m_confInfo.FuncParams.get_Item(1) == 1;
		}
		return false;
	}

	public bool _0024zq(IEnumerable<BufCategory> p1)
	{
		if (!_0024WlC() || (!_0024Yq() && _0024xK() <= 0))
		{
			return false;
		}
		RepeatedField<BufCategory> categories = ConfigDataLoader.Instance.GetConfigDataBufCategorySetInfo(_0024yq()).Categories;
		foreach (BufCategory item in p1)
		{
			if (categories.ContainsForBufCategory(item))
			{
				return true;
			}
		}
		return false;
	}
}
