using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class CardPoolInfo
{
	public List<int> SelectFrontXRareCardItemsInfoIds = new List<int>();

	[CompilerGenerated]
	private int _0024xOA;

	[CompilerGenerated]
	private int _0024XOA;

	[CompilerGenerated]
	private int _0024yOA;

	[CompilerGenerated]
	private int _0024YOA;

	[CompilerGenerated]
	private bool _0024zOA;

	[CompilerGenerated]
	private int _0024ZOA;

	[CompilerGenerated]
	private DateTime _0024apA;

	public Dictionary<int, int> ExchangeId2Times = new Dictionary<int, int>();

	public List<SelectCardExchangeInfo> NewExchangeTimes = new List<SelectCardExchangeInfo>();

	public List<int> CustomCardIds = new List<int>();

	public int CustomResetTimes;

	[CompilerGenerated]
	private ConfigDataCardPoolInfo _0024ApA;

	public int LastSelectRareCardItemsInfoId
	{
		[CompilerGenerated]
		get
		{
			return _0024xOA;
		}
		[CompilerGenerated]
		set
		{
			_0024xOA = value;
		}
	}

	public int Id
	{
		[CompilerGenerated]
		get
		{
			return _0024XOA;
		}
		[CompilerGenerated]
		set
		{
			_0024XOA = value;
		}
	}

	public int SingleSelectedTimes
	{
		[CompilerGenerated]
		get
		{
			return _0024yOA;
		}
		[CompilerGenerated]
		set
		{
			_0024yOA = value;
		}
	}

	public int TenSelectedTimes
	{
		[CompilerGenerated]
		get
		{
			return _0024YOA;
		}
		[CompilerGenerated]
		set
		{
			_0024YOA = value;
		}
	}

	public bool IsSummonRareCharacter
	{
		[CompilerGenerated]
		get
		{
			return _0024zOA;
		}
		[CompilerGenerated]
		set
		{
			_0024zOA = value;
		}
	}

	public int NoExchangeSelectTimesInCurOpen
	{
		[CompilerGenerated]
		get
		{
			return _0024ZOA;
		}
		[CompilerGenerated]
		set
		{
			_0024ZOA = value;
		}
	}

	public DateTime LastSelectTime
	{
		[CompilerGenerated]
		get
		{
			return _0024apA;
		}
		[CompilerGenerated]
		set
		{
			_0024apA = value;
		}
	}

	public ConfigDataCardPoolInfo Config
	{
		[CompilerGenerated]
		get
		{
			return _0024ApA;
		}
		[CompilerGenerated]
		set
		{
			_0024ApA = value;
		}
	}

	public CardPoolInfo(int _1)
	{
		Id = _1;
		SingleSelectedTimes = 0;
		TenSelectedTimes = 0;
		IsSummonRareCharacter = false;
		Config = ConfigDataLoader.Instance.GetConfigDataCardPoolInfo(_1);
	}

	public int _0024OKb()
	{
		return TenSelectedTimes * 10 + SingleSelectedTimes;
	}

	public bool _0024pKb()
	{
		if (!Config.IsCustom)
		{
			return Config.CustomActiveSourcePoolConfig != null;
		}
		return true;
	}

	public IReadOnlyList<int> _0024PKb()
	{
		return Config.CustomCandidateCardIds;
	}

	public int _0024qKb()
	{
		return Config.CustomCount;
	}

	public IEnumerable<int> _0024QKb()
	{
		return CustomCardIds;
	}

	public bool _0024rKb()
	{
		if (CustomCardIds.Count == 0 || Config.CustomSelectCountForActivePool == 0)
		{
			return false;
		}
		return CustomCardIds.Count == Config.CustomSelectCountForActivePool;
	}

	public int _0024RKb(int _1)
	{
		return 0;
	}

	public void _0024sKb(IEnumerable<int> _1)
	{
		CustomCardIds.Clear();
		CustomCardIds.AddRange(_1);
		CustomCardIds.Sort();
	}

	public void _0024SKb()
	{
		CustomResetTimes++;
		CustomCardIds.Clear();
		SelectFrontXRareCardItemsInfoIds.Clear();
		LastSelectRareCardItemsInfoId = 0;
	}

	public int _0024tKb()
	{
		return CustomResetTimes;
	}

	public int _0024TKb()
	{
		return Config.CustomResetTimes;
	}

	public ConfigDataCardPoolGroupInfo _0024uKb(int _1)
	{
		return Config.GroupInfos.get_Item(_1);
	}

	public void _0024UKb(CardPoolInfo _1, ConfigDataCardPoolGroupInfo _1, Dictionary<int, int> _1)
	{
		if (_1 == null)
		{
			return;
		}
		_1.Clear();
		foreach (KeyValuePair<int, ConfigDataCardItemsInfo> cardItemInfo in _1.CardItemInfos)
		{
			_1.Add(cardItemInfo.Value.ID, _0024vKb(cardItemInfo.Value));
		}
		if (!_1._0024pKb() || _1.Config.PoolType != CardPoolType.CardPoolType_CustomActive || _1.Config.PoolUpType != CardPoolUpType.CardPoolUpType_Single || !_1.IsRare)
		{
			return;
		}
		foreach (int customCardId in _1.CustomCardIds)
		{
			if (!_1.ContainsKey(customCardId))
			{
				int value = _0024RKb(customCardId);
				_1.Add(customCardId, value);
			}
		}
	}

	private int _0024vKb(ConfigDataCardItemsInfo _1)
	{
		return 0;
	}

	public List<int> _0024VKb(ConfigDataCardPoolGroupInfo _1)
	{
		if (!_1.IsRare)
		{
			return new List<int>();
		}
		return _1.ChoicenessItemIds;
	}

	public List<int> _0024wKb(ConfigDataCardPoolGroupInfo _1)
	{
		if (!_1.IsRare)
		{
			return new List<int>();
		}
		if (_0024pKb() && Config.PoolUpType != CardPoolUpType.CardPoolUpType_GuaranteeSP)
		{
			return CustomCardIds;
		}
		return _1.UpCardItemIds;
	}

	public bool _0024WKb(int _1)
	{
		if (_0024pKb())
		{
			return CustomCardIds.Contains(_1);
		}
		foreach (KeyValuePair<int, ConfigDataCardPoolGroupInfo> groupInfo in Config.GroupInfos)
		{
			ConfigDataCardPoolGroupInfo value = groupInfo.Value;
			if (value != null && value.IsRare && value.UpCardItemIds.Contains(_1))
			{
				return true;
			}
		}
		return false;
	}

	public List<int> _0024xKb(ConfigDataCardPoolGroupInfo _1)
	{
		if (!_1.IsRare)
		{
			return new List<int>();
		}
		if (_0024pKb() && Config.PoolType != CardPoolType.CardPoolType_CustomActive)
		{
			return CustomCardIds;
		}
		return _1.FiveTimesSelect;
	}

	public List<int> _0024XKb(CardPoolInfo _1, ConfigDataCardPoolGroupInfo _1)
	{
		if (!_1.IsRare)
		{
			return new List<int>();
		}
		if (_1._0024pKb())
		{
			return CustomCardIds;
		}
		return _1.GuaranteeSPItemIds;
	}
}
