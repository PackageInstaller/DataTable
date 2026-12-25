using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class CardPoolInfo
{
	public List<int> SelectFrontXRareCardItemsInfoIds = new List<int>();

	[CompilerGenerated]
	private int _0024qpA;

	[CompilerGenerated]
	private int _0024QpA;

	[CompilerGenerated]
	private int _0024rpA;

	[CompilerGenerated]
	private int _0024RpA;

	[CompilerGenerated]
	private bool _0024spA;

	[CompilerGenerated]
	private int _0024SpA;

	[CompilerGenerated]
	private DateTime _0024tpA;

	public Dictionary<int, int> ExchangeId2Times = new Dictionary<int, int>();

	public List<SelectCardExchangeInfo> NewExchangeTimes = new List<SelectCardExchangeInfo>();

	public List<int> CustomCardIds = new List<int>();

	public int CustomResetTimes;

	[CompilerGenerated]
	private ConfigDataCardPoolInfo _0024TpA;

	public int LastSelectRareCardItemsInfoId
	{
		[CompilerGenerated]
		get
		{
			return _0024qpA;
		}
		[CompilerGenerated]
		set
		{
			_0024qpA = value;
		}
	}

	public int Id
	{
		[CompilerGenerated]
		get
		{
			return _0024QpA;
		}
		[CompilerGenerated]
		set
		{
			_0024QpA = value;
		}
	}

	public int SingleSelectedTimes
	{
		[CompilerGenerated]
		get
		{
			return _0024rpA;
		}
		[CompilerGenerated]
		set
		{
			_0024rpA = value;
		}
	}

	public int TenSelectedTimes
	{
		[CompilerGenerated]
		get
		{
			return _0024RpA;
		}
		[CompilerGenerated]
		set
		{
			_0024RpA = value;
		}
	}

	public bool IsSummonRareCharacter
	{
		[CompilerGenerated]
		get
		{
			return _0024spA;
		}
		[CompilerGenerated]
		set
		{
			_0024spA = value;
		}
	}

	public int NoExchangeSelectTimesInCurOpen
	{
		[CompilerGenerated]
		get
		{
			return _0024SpA;
		}
		[CompilerGenerated]
		set
		{
			_0024SpA = value;
		}
	}

	public DateTime LastSelectTime
	{
		[CompilerGenerated]
		get
		{
			return _0024tpA;
		}
		[CompilerGenerated]
		set
		{
			_0024tpA = value;
		}
	}

	public ConfigDataCardPoolInfo Config
	{
		[CompilerGenerated]
		get
		{
			return _0024TpA;
		}
		[CompilerGenerated]
		set
		{
			_0024TpA = value;
		}
	}

	public CardPoolInfo(int p1)
	{
		Id = p1;
		SingleSelectedTimes = 0;
		TenSelectedTimes = 0;
		IsSummonRareCharacter = false;
		Config = ConfigDataLoader.Instance.GetConfigDataCardPoolInfo(p1);
	}

	public int _0024Ulb()
	{
		return TenSelectedTimes * 10 + SingleSelectedTimes;
	}

	public bool _0024vlb()
	{
		if (!Config.IsCustom)
		{
			return Config.CustomActiveSourcePoolConfig != null;
		}
		return true;
	}

	public IReadOnlyList<int> _0024Vlb()
	{
		return Config.CustomCandidateCardIds;
	}

	public int _0024wlb()
	{
		return Config.CustomCount;
	}

	public IEnumerable<int> _0024Wlb()
	{
		return CustomCardIds;
	}

	public bool _0024xlb()
	{
		if (CustomCardIds.Count == 0 || Config.CustomSelectCountForActivePool == 0)
		{
			return false;
		}
		return CustomCardIds.Count == Config.CustomSelectCountForActivePool;
	}

	public int _0024Xlb(int p1)
	{
		return 0;
	}

	public void _0024ylb(IEnumerable<int> p1)
	{
		CustomCardIds.Clear();
		CustomCardIds.AddRange(p1);
		CustomCardIds.Sort();
	}

	public void _0024Ylb()
	{
		CustomResetTimes++;
		CustomCardIds.Clear();
		SelectFrontXRareCardItemsInfoIds.Clear();
		LastSelectRareCardItemsInfoId = 0;
	}

	public int _0024zlb()
	{
		return CustomResetTimes;
	}

	public int _0024Zlb()
	{
		return Config.CustomResetTimes;
	}

	public ConfigDataCardPoolGroupInfo _0024aLb(int p1)
	{
		return Config.GroupInfos.get_Item(p1);
	}

	public void _0024ALb(CardPoolInfo p1, ConfigDataCardPoolGroupInfo p2, Dictionary<int, int> p3)
	{
		if (p3 == null)
		{
			return;
		}
		p3.Clear();
		foreach (KeyValuePair<int, ConfigDataCardItemsInfo> cardItemInfo in p2.CardItemInfos)
		{
			p3.Add(cardItemInfo.Value.ID, _0024bLb(cardItemInfo.Value));
		}
		if (!p1._0024vlb() || p1.Config.PoolType != CardPoolType.CardPoolType_CustomActive || p1.Config.PoolUpType != CardPoolUpType.CardPoolUpType_Single || !p2.IsRare)
		{
			return;
		}
		foreach (int customCardId in p1.CustomCardIds)
		{
			if (!p3.ContainsKey(customCardId))
			{
				int value = _0024Xlb(customCardId);
				p3.Add(customCardId, value);
			}
		}
	}

	private int _0024bLb(ConfigDataCardItemsInfo p1)
	{
		return 0;
	}

	public List<int> _0024BLb(ConfigDataCardPoolGroupInfo p1)
	{
		if (!p1.IsRare)
		{
			return new List<int>();
		}
		return p1.ChoicenessItemIds;
	}

	public List<int> _0024cLb(ConfigDataCardPoolGroupInfo p1)
	{
		if (!p1.IsRare)
		{
			return new List<int>();
		}
		if (_0024vlb() && Config.PoolUpType != CardPoolUpType.CardPoolUpType_GuaranteeSP)
		{
			return CustomCardIds;
		}
		return p1.UpCardItemIds;
	}

	public bool _0024CLb(int p1)
	{
		if (_0024vlb())
		{
			return CustomCardIds.Contains(p1);
		}
		foreach (KeyValuePair<int, ConfigDataCardPoolGroupInfo> groupInfo in Config.GroupInfos)
		{
			ConfigDataCardPoolGroupInfo value = groupInfo.Value;
			if (value != null && value.IsRare && value.UpCardItemIds.Contains(p1))
			{
				return true;
			}
		}
		return false;
	}

	public List<int> _0024dLb(ConfigDataCardPoolGroupInfo p1)
	{
		if (!p1.IsRare)
		{
			return new List<int>();
		}
		if (_0024vlb() && Config.PoolType != CardPoolType.CardPoolType_CustomActive)
		{
			return CustomCardIds;
		}
		return p1.FiveTimesSelect;
	}

	public List<int> _0024DLb(CardPoolInfo p1, ConfigDataCardPoolGroupInfo p2)
	{
		if (!p2.IsRare)
		{
			return new List<int>();
		}
		if (p1._0024vlb())
		{
			return CustomCardIds;
		}
		return p2.GuaranteeSPItemIds;
	}
}
