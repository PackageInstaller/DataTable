using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class GamePlayerCompCelebrityStory : GamePlayerCompCelebrityStoryBase, IGamePlayerCompCelebrityStory, IGamePlayerCompCelebrityStoryBase, IGamePlayerComp, IGamePlayerCelebrityStoryBase, IGamePlayerCelebrityStory
{
	private ICelebrityStoryDataContainer _0024yAb;

	public static List<CelebrifyStoryOriginPropType> m_propIds = new List<CelebrifyStoryOriginPropType>
	{
		CelebrifyStoryOriginPropType.CelebrifyStoryOriginPropType_TiZi,
		CelebrifyStoryOriginPropType.CelebrifyStoryOriginPropType_GengGu,
		CelebrifyStoryOriginPropType.CelebrifyStoryOriginPropType_HuiShi,
		CelebrifyStoryOriginPropType.CelebrifyStoryOriginPropType_QiYun,
		CelebrifyStoryOriginPropType.CelebrifyStoryOriginPropType_MeiLi
	};

	public GamePlayerCompCelebrityStory(IGamePlayerCompOwner _1)
		: base(_1)
	{
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024yAb = _0024kPB()._0024Pmd() as ICelebrityStoryDataContainer;
		return true;
	}

	public void _0024ePd(int _1, List<int> _1, Dictionary<int, int> _1, CelebrityStoryEventInfo _1)
	{
		if (_1 != null && _1 != null && _1 != null)
		{
			_0024AnB(_1, _1, _1, ref _1, _1: false);
		}
	}

	public void _0024EPd(int _1)
	{
		_0024yAb._0024Roe(_1);
	}

	public void _0024fPd(int _1, CelebrityStoryEventInfo _1)
	{
		_0024enB(_1, ref _1);
	}

	public Dictionary<int, int> _0024FPd(int _1)
	{
		ConfigDataCelebrifyStoryEntryInfo configDataCelebrifyStoryEntryInfo = ConfigDataLoader.Instance.GetConfigDataCelebrifyStoryEntryInfo(_1);
		if (configDataCelebrifyStoryEntryInfo == null)
		{
			return null;
		}
		int num = configDataCelebrifyStoryEntryInfo.InitOrginPoints + _0024LGD(_1);
		Random random = new Random();
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		foreach (CelebrifyStoryOriginPropType propId in m_propIds)
		{
			dictionary.set_Item((int)propId, 0);
		}
		int num2 = 5;
		while (num2-- > 0)
		{
			List<int> list = new List<int>();
			for (int i = 0; i < dictionary.Count - 1; i++)
			{
				list.Add(random.Next(0, num + 1));
			}
			list.Add(0);
			list.Add(num);
			list.Sort();
			int num3 = 0;
			foreach (CelebrifyStoryOriginPropType propId2 in m_propIds)
			{
				dictionary.set_Item((int)propId2, list.get_Item(num3 + 1) - list.get_Item(num3));
				num3++;
			}
			bool flag = true;
			foreach (KeyValuePair<int, int> pk in dictionary)
			{
				int num4 = int.MaxValue;
				OriginPropMaxInfo originPropMaxInfo = configDataCelebrifyStoryEntryInfo.InitOriginPropMax.Find((OriginPropMaxInfo originPropMaxInfo3) => originPropMaxInfo3.Prop == (CelebrifyStoryOriginPropType)pk.Key);
				if (originPropMaxInfo != null)
				{
					num4 = originPropMaxInfo.MaxVal;
				}
				if (pk.Value > num4)
				{
					flag = false;
				}
			}
			if (flag)
			{
				return dictionary;
			}
		}
		while (num > 0)
		{
			Dictionary<int, int> dictionary2 = new Dictionary<int, int>();
			foreach (KeyValuePair<int, int> pk2 in dictionary)
			{
				dictionary2.set_Item(pk2.Key, pk2.Value);
				int num5 = int.MaxValue;
				OriginPropMaxInfo originPropMaxInfo2 = configDataCelebrifyStoryEntryInfo.InitOriginPropMax.Find((OriginPropMaxInfo originPropMaxInfo3) => originPropMaxInfo3.Prop == (CelebrifyStoryOriginPropType)pk2.Key);
				if (originPropMaxInfo2 != null)
				{
					num5 = originPropMaxInfo2.MaxVal;
				}
				int num6 = num5 - pk2.Value;
				if (num6 > 0)
				{
					int num7 = Math.Min(num6, num);
					int num8 = random.Next(0, num7 + 1);
					dictionary2.set_Item(pk2.Key, pk2.Value + num8);
					num -= num8;
					if (num <= 0)
					{
						break;
					}
				}
			}
			dictionary = dictionary2;
		}
		return dictionary;
	}
}
