using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public class XiyouDataContainerBase : IXiyouDataContainerBase
{
	private XiyouDataSectionBase _0024uSb;

	public virtual void _0024SfD(XiyouDataSectionBase _1)
	{
		_0024uSb = _1;
	}

	public XiyouGameInfo _0024ClE()
	{
		return _0024uSb.GameInfo;
	}

	public XiyouGlobalInfo _0024dlE(int _1)
	{
		if (_0024uSb.GameConfId2GlobalInfo.TryGetValue(_1, out var value))
		{
			return value;
		}
		_0024uSb.GameConfId2GlobalInfo.set_Item(_1, new XiyouGlobalInfo());
		return _0024uSb.GameConfId2GlobalInfo.get_Item(_1);
	}

	public void _0024DlE(int _1, int _1)
	{
		XiyouGlobalInfo xiyouGlobalInfo = _0024Iuc(_1);
		if (_1 > xiyouGlobalInfo.HighestPassedLevel)
		{
			xiyouGlobalInfo.HighestPassedLevel = _1;
			_0024uSb._0024uGd();
		}
	}

	public void _0024elE(int _1, int _1)
	{
		XiyouGlobalInfo xiyouGlobalInfo = _0024Iuc(_1);
		if (!xiyouGlobalInfo.UnlockedInitMonsterRefinerIds.Contains(_1))
		{
			xiyouGlobalInfo.UnlockedInitMonsterRefinerIds.Add(_1);
			_0024uSb._0024uGd();
		}
	}

	public void _0024ElE(int _1, int _1)
	{
		XiyouGlobalInfo xiyouGlobalInfo = _0024Iuc(_1);
		if (!xiyouGlobalInfo.UnlockedInitRelicIds.Contains(_1))
		{
			xiyouGlobalInfo.UnlockedInitRelicIds.Add(_1);
			_0024uSb._0024uGd();
		}
	}

	public void _0024flE(int _1, int _1)
	{
		XiyouGlobalInfo xiyouGlobalInfo = _0024Iuc(_1);
		if (!xiyouGlobalInfo.UnlockedCanByCardPackIds.Contains(_1))
		{
			xiyouGlobalInfo.UnlockedCanByCardPackIds.Add(_1);
			_0024uSb._0024uGd();
		}
	}

	public void _0024FlE(XiyouGameInfo _1)
	{
		_0024uSb.GameInfo = _1;
		_0024uSb._0024uGd();
	}

	public void _0024glE(int _1)
	{
		XiyouGameInfo gameInfo = _0024uSb.GameInfo;
		if (gameInfo != null)
		{
			gameInfo.MapInfo.WayPointGroupConfIdList.Add(new List<int> { _1 });
			gameInfo.MapInfo.LinkInfoList.Add(new List<int> { 0 });
			_0024uSb._0024uGd();
		}
	}

	public void _0024GlE(XiyouWayPointInfo _1)
	{
		XiyouGameInfo gameInfo = _0024uSb.GameInfo;
		if (gameInfo != null)
		{
			gameInfo.CurWayPoint = _1;
			gameInfo.SelectedWayPointIdxList.Add(_1.Index);
			_0024uSb._0024uGd();
		}
	}

	public void _0024hlE()
	{
		XiyouGameInfo gameInfo = _0024uSb.GameInfo;
		if (gameInfo != null && gameInfo.CurWayPoint != null)
		{
			if (gameInfo.CurWayPoint.EventInfo != null && gameInfo.CurWayPoint.EventInfo.EventId != 0)
			{
				gameInfo.CompleteEventIds.Add(gameInfo.CurWayPoint.EventInfo.EventId);
			}
			gameInfo.CompletedWayPointIdList.Add(gameInfo.CurWayPoint.ConfId);
			gameInfo.CurWayPoint = null;
			gameInfo.Level++;
			if (gameInfo.Level >= gameInfo.MapInfo.WayPointGroupConfIdList.Count)
			{
				gameInfo.IsFinish = true;
			}
			_0024uSb._0024uGd();
		}
	}

	public void _0024HlE(XiyouEventInfo _1)
	{
		XiyouGameInfo gameInfo = _0024uSb.GameInfo;
		if (gameInfo != null && gameInfo.CurWayPoint != null)
		{
			if (gameInfo.CurWayPoint.EventInfo != null)
			{
				gameInfo.CompleteEventIds.Add(gameInfo.CurWayPoint.EventInfo.EventId);
			}
			gameInfo.CurWayPoint.EventInfo = _1;
			_0024uSb._0024uGd();
		}
	}

	public bool _0024ilE()
	{
		if (_0024uSb.GameInfo == null)
		{
			return false;
		}
		return _0024uSb.GameInfo.GameRecordSaved;
	}

	public void _0024IlE()
	{
		if (_0024uSb.GameInfo != null)
		{
			_0024uSb.GameInfo.GameRecordSaved = true;
			_0024uSb._0024uGd();
		}
	}

	public void _0024jlE(XiyouOpenedCardPackInfo _1)
	{
		if (_0024uSb.GameInfo != null)
		{
			_0024uSb.GameInfo.CardShopInfo.OpenedPackInfo = _1;
			_0024uSb._0024uGd();
		}
	}

	public int _0024JlE()
	{
		if (_0024uSb.GameInfo == null)
		{
			return 0;
		}
		return _0024uSb.GameInfo.CardShopInfo.PackCoinCount;
	}

	public void _0024klE(int _1)
	{
		if (_0024uSb.GameInfo != null)
		{
			_0024uSb.GameInfo.CardShopInfo.PackCoinCount += _1;
			if (_0024uSb.GameInfo.CardShopInfo.PackCoinCount < 0)
			{
				_0024uSb.GameInfo.CardShopInfo.PackCoinCount = 0;
			}
			_0024uSb._0024uGd();
		}
	}

	public void _0024KlE(int _1, int _1)
	{
		if (_0024uSb.GameInfo != null)
		{
			Dictionary<int, int> packId2Count = _0024uSb.GameInfo.CardShopInfo.PackId2Count;
			if (packId2Count.ContainsKey(_1))
			{
				packId2Count.set_Item(_1, Math.Max(0, packId2Count.get_Item(_1) + _1));
			}
			else if (_1 > 0)
			{
				packId2Count.set_Item(_1, _1);
			}
			_0024uSb._0024uGd();
		}
	}

	public void _0024llE(int _1)
	{
		if (_0024uSb.GameInfo == null)
		{
			return;
		}
		ConfigDataSouShenCardInfo configDataSouShenCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenCardInfo(_1);
		if (configDataSouShenCardInfo != null)
		{
			int num = 0;
			if (configDataSouShenCardInfo.CardType == SouShenCardType.SouShenCardType_Character)
			{
				num = ConfigDataLoader.Instance.GetConfigDataXiyouCardInfo(_1)?.CharacterCardSkillInfoId ?? 0;
			}
			_0024uSb.GameInfo.CardGroupInfo._0024pLb(_1, num);
			_0024uSb._0024uGd();
		}
	}

	public void _0024LlE(int _1)
	{
		if (_0024uSb.GameInfo == null)
		{
			return;
		}
		ConfigDataSouShenCardInfo configDataSouShenCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenCardInfo(_1);
		if (configDataSouShenCardInfo != null)
		{
			SouShenCardGroupInfo cardGroupInfo = _0024uSb.GameInfo.CardGroupInfo;
			if (configDataSouShenCardInfo.CardType == SouShenCardType.SouShenCardType_Character)
			{
				cardGroupInfo._0024lLb(_1);
			}
			else if (configDataSouShenCardInfo.CardType == SouShenCardType.SouShenCardType_Monster)
			{
				cardGroupInfo._0024mLb(_1);
			}
			else if (configDataSouShenCardInfo.CardType == SouShenCardType.SouShenCardType_Spell)
			{
				cardGroupInfo._0024nLb(_1);
			}
			_0024uSb._0024uGd();
		}
	}

	public void _0024mlE()
	{
		if (_0024uSb.GameInfo != null)
		{
			_0024uSb.GameInfo.CardShopInfo.CustomizeCardTimes++;
			_0024uSb._0024uGd();
		}
	}

	public void _0024MlE(int _1)
	{
		if (_1 != 0 && _0024uSb.GameInfo != null)
		{
			_0024uSb.GameInfo.Gold += _1;
			if (_0024uSb.GameInfo.Gold < 0)
			{
				_0024uSb.GameInfo.Gold = 0;
			}
			_0024uSb._0024uGd();
		}
	}

	public void _0024nlE(int _1)
	{
		if (_0024uSb.GameInfo != null && _0024uSb.GameInfo.CurWayPoint != null && _0024uSb.GameInfo.CurWayPoint.EventInfo is XiyouShopEventInfo xiyouShopEventInfo)
		{
			XiyouShopEventInfo.ShopItem shopItem = xiyouShopEventInfo.ShopItems.Find((XiyouShopEventInfo.ShopItem shopItem2) => shopItem2.Id == _1);
			if (shopItem != null)
			{
				shopItem.BuyTimes++;
				_0024uSb._0024uGd();
			}
		}
	}

	public void _0024NlE(List<XiyouGetRewardReqParam> _1)
	{
		if (_0024uSb.GameInfo == null || _0024uSb.GameInfo.CurWayPoint == null || !(_0024uSb.GameInfo.CurWayPoint.EventInfo is XiyouRewardEventInfo xiyouRewardEventInfo))
		{
			return;
		}
		foreach (XiyouGetRewardReqParam item in _1)
		{
			xiyouRewardEventInfo.RewardItems.get_Item(item.Index).IsSelect = true;
		}
		_0024uSb._0024uGd();
	}

	public void _0024olE(int _1)
	{
		if (_0024uSb.GameInfo != null && _0024uSb.GameInfo.CurWayPoint != null && _0024uSb.GameInfo.CurWayPoint.EventInfo is XiyouBattleEventInfo xiyouBattleEventInfo)
		{
			xiyouBattleEventInfo.State = XiyouBattleEventInfo.EventState.BattleFinish;
			if (_1 <= 0)
			{
				_1 = 1;
			}
			_0024uSb.GameInfo.MosterRefinerCurHp = _1;
			_0024uSb._0024uGd();
		}
	}

	public void _0024OlE(int _1)
	{
		if (_0024uSb.GameInfo != null)
		{
			if (_1 <= 0)
			{
				_1 = 1;
			}
			_0024uSb.GameInfo.MosterRefinerCurHp = _1;
			_0024uSb._0024uGd();
		}
	}

	public void _0024plE(int _1)
	{
		if (_0024uSb.GameInfo != null)
		{
			_0024uSb.GameInfo.MosterRefinerHpMax = _1;
			_0024uSb._0024uGd();
		}
	}

	public void _0024PlE()
	{
		if (_0024uSb.GameInfo != null && _0024uSb.GameInfo.CurWayPoint != null)
		{
			_0024uSb.GameInfo.CurWayPoint.IsLevelPostEventComplete = true;
			_0024uSb._0024uGd();
		}
	}

	public void _0024qlE(int _1)
	{
		if (_0024uSb.GameInfo != null && _0024uSb.GameInfo.CardGroupInfo != null)
		{
			_0024uSb.GameInfo.CardGroupInfo.ReplaceMonsterRefinerId = _1;
			_0024uSb._0024uGd();
		}
	}

	public void _0024QlE(XiyouRelicInfo _1)
	{
		XiyouRelicInfo xiyouRelicInfo = _0024Huc(_1.m_insId, _1.m_id);
		if (xiyouRelicInfo != _1)
		{
			xiyouRelicInfo._0024Qnb(_1);
		}
		_0024uSb._0024uGd();
	}

	public void _0024rlE(XiyouRelicInfo _1)
	{
		XiyouGameInfo xiyouGameInfo = _0024ClE();
		if (xiyouGameInfo != null)
		{
			xiyouGameInfo.RelicInfos.Add(_1);
			_0024uSb._0024uGd();
		}
	}

	public void _0024RlE(ulong _1)
	{
		XiyouGameInfo xiyouGameInfo = _0024ClE();
		if (xiyouGameInfo != null)
		{
			int num = xiyouGameInfo.RelicInfos.FindIndex((XiyouRelicInfo xiyouRelicInfo) => xiyouRelicInfo.m_insId == _1);
			if (num >= 0)
			{
				xiyouGameInfo.RelicInfos.RemoveAt(num);
				_0024uSb._0024uGd();
			}
		}
	}

	public void _0024slE(int _1)
	{
		if (!_0024uSb.FacultyIds.Contains(_1))
		{
			_0024uSb.FacultyIds.Add(_1);
			_0024uSb._0024uGd();
		}
	}

	public List<int> _0024SlE()
	{
		return _0024uSb.FacultyIds;
	}

	public void _0024tlE()
	{
		_0024uSb.FacultyIds.Clear();
		foreach (KeyValuePair<int, XiyouGlobalInfo> item in _0024uSb.GameConfId2GlobalInfo)
		{
			item.Value.UnlockedCanByCardPackIds.Clear();
			item.Value.UnlockedInitRelicIds.Clear();
			item.Value.UnlockedInitMonsterRefinerIds.Clear();
		}
		_0024uSb._0024uGd();
	}

	private XiyouRelicInfo _0024Huc(ulong _1, int _1)
	{
		XiyouGameInfo xiyouGameInfo = _0024ClE();
		if (xiyouGameInfo != null)
		{
			foreach (XiyouRelicInfo relicInfo in xiyouGameInfo.RelicInfos)
			{
				if (relicInfo.m_insId == _1 && _1 != 0L)
				{
					return relicInfo;
				}
				if (relicInfo.m_id == _1 && _1 == 0L)
				{
					return relicInfo;
				}
			}
		}
		return null;
	}

	public IEnumerable<XiyouGameRecordInfo> _0024TlE()
	{
		return _0024uSb.GameRecordInfos.Values;
	}

	public XiyouGameRecordInfo _0024ulE(int _1)
	{
		if (!_0024uSb.GameRecordInfos.TryGetValue(_1, out var value))
		{
			return null;
		}
		return value;
	}

	public void _0024UlE(XiyouGameRecordInfo _1)
	{
		if (_1 != null && _1.CardGroupInfo != null)
		{
			int key = (_1.RecordId = _0024iuc());
			_0024uSb.GameRecordInfos.set_Item(key, _1);
			_0024uSb._0024uGd();
		}
	}

	private int _0024iuc()
	{
		int num = 0;
		foreach (XiyouGameRecordInfo item in _0024TlE())
		{
			if (item.RecordId > num)
			{
				num = item.RecordId;
			}
		}
		return num + 1;
	}

	public void _0024vlE(XiyouGameRecordInfo _1)
	{
		if (_1 != null && _1.CardGroupInfo != null && _0024ulE(_1.RecordId) != null)
		{
			_0024uSb.GameRecordInfos.set_Item(_1.RecordId, _1);
			_0024uSb._0024uGd();
		}
	}

	public void _0024VlE(int _1)
	{
		if (_0024uSb.GameRecordInfos.Remove(_1))
		{
			_0024uSb._0024uGd();
		}
	}

	public void _0024wlE()
	{
		_0024uSb.GameRecordInfos.Clear();
		_0024uSb._0024uGd();
	}

	public XiyouBossInfo _0024WlE()
	{
		return _0024uSb.BossInfo;
	}

	public void _0024xlE(DateTime _1)
	{
		if (_0024uSb.BossInfo != null && !_0024uSb.BossInfo._0024Pnb())
		{
			_0024uSb.BossInfo.UnlockTime = _1;
			_0024uSb._0024uGd();
		}
	}

	public void _0024XlE(int _1, int _1)
	{
		if (_0024uSb.BossInfo != null)
		{
			XiyouBossBattleInfo xiyouBossBattleInfo = _0024uSb.BossInfo._0024qnb(_1);
			if (xiyouBossBattleInfo != null && xiyouBossBattleInfo.DamageMax < _1)
			{
				xiyouBossBattleInfo.DamageMax = _1;
				_0024uSb._0024uGd();
			}
		}
	}

	public void _0024ylE(DateTime _1)
	{
		if (_0024uSb.BossInfo != null)
		{
			_0024uSb.BossInfo.UnlockTime = _1;
			_0024uSb._0024uGd();
		}
	}

	public void _0024YlE(int _1, List<int> _1, List<int> _1)
	{
		if (_0024uSb.GameInfo == null || _0024uSb.GameInfo.CardGroupInfo == null)
		{
			return;
		}
		SouShenCardGroupInfo cardGroupInfo = _0024uSb.GameInfo.CardGroupInfo;
		if (cardGroupInfo._0024kLb(_1) == null)
		{
			SouShenCardGroupCharacterInfo souShenCardGroupCharacterInfo = cardGroupInfo._0024KLb(_1);
			if (_1 != null)
			{
				souShenCardGroupCharacterInfo.ActiveSkillIds.AddRange(_1);
			}
			if (_1 != null)
			{
				souShenCardGroupCharacterInfo.PassiveSkillIds.AddRange(_1);
			}
			_0024uSb._0024uGd();
		}
	}

	public void _0024zlE()
	{
		XiyouGameInfo gameInfo = _0024uSb.GameInfo;
		if (gameInfo != null)
		{
			gameInfo.Level = _0024uSb.GameInfo.MapInfo.WayPointGroupConfIdList.Count - 1;
			gameInfo.SelectedWayPointIdxList.Add(0);
			gameInfo.CurWayPoint = null;
			_0024uSb._0024uGd();
		}
	}

	public void _0024ZlE(int _1)
	{
		XiyouGameInfo gameInfo = _0024uSb.GameInfo;
		if (gameInfo != null && gameInfo.CurWayPoint != null && gameInfo.CurWayPoint.EventInfo is XiyouBattleEventInfo xiyouBattleEventInfo)
		{
			xiyouBattleEventInfo.ExtraInfoId = _1;
			_0024uSb._0024uGd();
		}
	}

	protected XiyouGlobalInfo _0024Iuc(int _1)
	{
		if (!_0024uSb.GameConfId2GlobalInfo.TryGetValue(_1, out var value))
		{
			value = new XiyouGlobalInfo();
			_0024uSb.GameConfId2GlobalInfo.Add(_1, value);
			_0024uSb._0024uGd();
		}
		return value;
	}
}
