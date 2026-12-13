using System.Collections.Generic;
using BlackJack.ConfigData;
using Google.Protobuf.Collections;

namespace BlackJack.ProjectU.Common;

public class ActorBufPreventDisperseBufProcessWithBufLevel : ActorBufBase
{
	public ActorBufPreventDisperseBufProcessWithBufLevel(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	public int _0024Xq()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	public bool _0024Mt()
	{
		if (m_confInfo.FuncParams.Count > 1)
		{
			return m_confInfo.FuncParams.get_Item(1) == 1;
		}
		return false;
	}

	public bool _0024yq(IEnumerable<BufCategory> _1)
	{
		if (!_0024zkC() || (!_0024Mt() && _0024xK() <= 0))
		{
			return false;
		}
		RepeatedField<BufCategory> categories = ConfigDataLoader.Instance.GetConfigDataBufCategorySetInfo(_0024Xq()).Categories;
		foreach (BufCategory item in _1)
		{
			if (categories.ContainsForBufCategory(item))
			{
				return true;
			}
		}
		return false;
	}
}
