using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class CardPoolInfo
{
	public List<int> SelectFrontXRareCardItemsInfoIds = new List<int>();

	[CompilerGenerated]
	private int _0024MoA;

	[CompilerGenerated]
	private int _0024noA;

	[CompilerGenerated]
	private int _0024NoA;

	[CompilerGenerated]
	private int _0024ooA;

	[CompilerGenerated]
	private bool _0024OoA;

	[CompilerGenerated]
	private int _0024poA;

	[CompilerGenerated]
	private DateTime _0024PoA;

	public Dictionary<int, int> ExchangeId2Times = new Dictionary<int, int>();

	public List<SelectCardExchangeInfo> NewExchangeTimes = new List<SelectCardExchangeInfo>();

	public List<int> CustomCardIds = new List<int>();

	public int CustomResetTimes;

	[CompilerGenerated]
	private ConfigDataCardPoolInfo _0024qoA;

	public int LastSelectRareCardItemsInfoId
	{
		[CompilerGenerated]
		get
		{
			return _0024MoA;
		}
		[CompilerGenerated]
		set
		{
			_0024MoA = value;
		}
	}

	public int Id
	{
		[CompilerGenerated]
		get
		{
			return _0024noA;
		}
		[CompilerGenerated]
		set
		{
			_0024noA = value;
		}
	}

	public int SingleSelectedTimes
	{
		[CompilerGenerated]
		get
		{
			return _0024NoA;
		}
		[CompilerGenerated]
		set
		{
			_0024NoA = value;
		}
	}

	public int TenSelectedTimes
	{
		[CompilerGenerated]
		get
		{
			return _0024ooA;
		}
		[CompilerGenerated]
		set
		{
			_0024ooA = value;
		}
	}

	public bool IsSummonRareCharacter
	{
		[CompilerGenerated]
		get
		{
			return _0024OoA;
		}
		[CompilerGenerated]
		set
		{
			_0024OoA = value;
		}
	}

	public int NoExchangeSelectTimesInCurOpen
	{
		[CompilerGenerated]
		get
		{
			return _0024poA;
		}
		[CompilerGenerated]
		set
		{
			_0024poA = value;
		}
	}

	public DateTime LastSelectTime
	{
		[CompilerGenerated]
		get
		{
			return _0024PoA;
		}
		[CompilerGenerated]
		set
		{
			_0024PoA = value;
		}
	}

	public ConfigDataCardPoolInfo Config
	{
		[CompilerGenerated]
		get
		{
			return _0024qoA;
		}
		[CompilerGenerated]
		set
		{
			_0024qoA = value;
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

	public int _0024lKb()
	{
		return TenSelectedTimes * 10 + SingleSelectedTimes;
	}

	public bool _0024LKb()
	{
		if (!Config.IsCustom)
		{
			return Config.CustomActiveSourcePoolConfig != null;
		}
		return true;
	}

	public IReadOnlyList<int> _0024mKb()
	{
		return Config.CustomCandidateCardIds;
	}

	public int _0024MKb()
	{
		return Config.CustomCount;
	}

	public IEnumerable<int> _0024nKb()
	{
		return CustomCardIds;
	}

	public bool _0024NKb()
	{
		if (CustomCardIds.Count == 0 || Config.CustomSelectCountForActivePool == 0)
		{
			return false;
		}
		return CustomCardIds.Count == Config.CustomSelectCountForActivePool;
	}

	public int _0024oKb(int _1)
	{
		return 0;
	}

	public void _0024OKb(IEnumerable<int> _1)
	{
		CustomCardIds.Clear();
		CustomCardIds.AddRange(_1);
		CustomCardIds.Sort();
	}

	public void _0024pKb()
	{
		CustomResetTimes++;
		CustomCardIds.Clear();
		SelectFrontXRareCardItemsInfoIds.Clear();
		LastSelectRareCardItemsInfoId = 0;
	}

	public int _0024PKb()
	{
		return CustomResetTimes;
	}

	public int _0024qKb()
	{
		return Config.CustomResetTimes;
	}

	public ConfigDataCardPoolGroupInfo _0024QKb(int _1)
	{
		return Config.GroupInfos.get_Item(_1);
	}

	public void _0024rKb(CardPoolInfo _1, ConfigDataCardPoolGroupInfo _1, Dictionary<int, int> _1)
	{
		if (_1 == null)
		{
			return;
		}
		_1.Clear();
		foreach (KeyValuePair<int, ConfigDataCardItemsInfo> cardItemInfo in _1.CardItemInfos)
		{
			_1.Add(cardItemInfo.Value.ID, _0024RKb(cardItemInfo.Value));
		}
		if (!_1._0024LKb() || _1.Config.PoolType != CardPoolType.CardPoolType_CustomActive || _1.Config.PoolUpType != CardPoolUpType.CardPoolUpType_Single || !_1.IsRare)
		{
			return;
		}
		foreach (int customCardId in _1.CustomCardIds)
		{
			if (!_1.ContainsKey(customCardId))
			{
				int value = _0024oKb(customCardId);
				_1.Add(customCardId, value);
			}
		}
	}

	private int _0024RKb(ConfigDataCardItemsInfo _1)
	{
		return 0;
	}

	public List<int> _0024sKb(ConfigDataCardPoolGroupInfo _1)
	{
		if (!_1.IsRare)
		{
			return new List<int>();
		}
		return _1.ChoicenessItemIds;
	}

	public List<int> _0024SKb(ConfigDataCardPoolGroupInfo _1)
	{
		if (!_1.IsRare)
		{
			return new List<int>();
		}
		if (_0024LKb() && Config.PoolUpType != CardPoolUpType.CardPoolUpType_GuaranteeSP)
		{
			return CustomCardIds;
		}
		return _1.UpCardItemIds;
	}

	public bool _0024tKb(int _1)
	{
		if (_0024LKb())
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

	public List<int> _0024TKb(ConfigDataCardPoolGroupInfo _1)
	{
		if (!_1.IsRare)
		{
			return new List<int>();
		}
		if (_0024LKb() && Config.PoolType != CardPoolType.CardPoolType_CustomActive)
		{
			return CustomCardIds;
		}
		return _1.FiveTimesSelect;
	}

	public List<int> _0024uKb(CardPoolInfo _1, ConfigDataCardPoolGroupInfo _1)
	{
		if (!_1.IsRare)
		{
			return new List<int>();
		}
		if (_1._0024LKb())
		{
			return CustomCardIds;
		}
		return _1.GuaranteeSPItemIds;
	}
}
