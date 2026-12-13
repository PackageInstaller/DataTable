using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public class XiyouDataContainerBase : IXiyouDataContainerBase
{
	private XiyouDataSectionBase _0024XPb;

	public virtual void _0024uaD(XiyouDataSectionBase _1)
	{
		_0024XPb = _1;
	}

	public XiyouGameInfo _0024mDE()
	{
		return _0024XPb.GameInfo;
	}

	public XiyouGlobalInfo _0024MDE(int _1)
	{
		if (_0024XPb.GameConfId2GlobalInfo.TryGetValue(_1, out var value))
		{
			return value;
		}
		_0024XPb.GameConfId2GlobalInfo.set_Item(_1, new XiyouGlobalInfo());
		return _0024XPb.GameConfId2GlobalInfo.get_Item(_1);
	}

	public void _0024nDE(int _1, int _1)
	{
		XiyouGlobalInfo xiyouGlobalInfo = _0024NPc(_1);
		if (_1 > xiyouGlobalInfo.HighestPassedLevel)
		{
			xiyouGlobalInfo.HighestPassedLevel = _1;
			_0024XPb._0024scd();
		}
	}

	public void _0024NDE(int _1, int _1)
	{
		XiyouGlobalInfo xiyouGlobalInfo = _0024NPc(_1);
		if (!xiyouGlobalInfo.UnlockedInitMonsterRefinerIds.Contains(_1))
		{
			xiyouGlobalInfo.UnlockedInitMonsterRefinerIds.Add(_1);
			_0024XPb._0024scd();
		}
	}

	public void _0024oDE(int _1, int _1)
	{
		XiyouGlobalInfo xiyouGlobalInfo = _0024NPc(_1);
		if (!xiyouGlobalInfo.UnlockedInitRelicIds.Contains(_1))
		{
			xiyouGlobalInfo.UnlockedInitRelicIds.Add(_1);
			_0024XPb._0024scd();
		}
	}

	public void _0024ODE(int _1, int _1)
	{
		XiyouGlobalInfo xiyouGlobalInfo = _0024NPc(_1);
		if (!xiyouGlobalInfo.UnlockedCanByCardPackIds.Contains(_1))
		{
			xiyouGlobalInfo.UnlockedCanByCardPackIds.Add(_1);
			_0024XPb._0024scd();
		}
	}

	public void _0024pDE(XiyouGameInfo _1)
	{
		_0024XPb.GameInfo = _1;
		_0024XPb._0024scd();
	}

	public void _0024PDE(int _1)
	{
		XiyouGameInfo gameInfo = _0024XPb.GameInfo;
		if (gameInfo != null)
		{
			gameInfo.MapInfo.WayPointGroupConfIdList.Add(new List<int> { _1 });
			gameInfo.MapInfo.LinkInfoList.Add(new List<int> { 0 });
			_0024XPb._0024scd();
		}
	}

	public void _0024qDE(XiyouWayPointInfo _1)
	{
		XiyouGameInfo gameInfo = _0024XPb.GameInfo;
		if (gameInfo != null)
		{
			gameInfo.CurWayPoint = _1;
			gameInfo.SelectedWayPointIdxList.Add(_1.Index);
			_0024XPb._0024scd();
		}
	}

	public void _0024QDE()
	{
		XiyouGameInfo gameInfo = _0024XPb.GameInfo;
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
			_0024XPb._0024scd();
		}
	}

	public void _0024rDE(XiyouEventInfo _1)
	{
		XiyouGameInfo gameInfo = _0024XPb.GameInfo;
		if (gameInfo != null && gameInfo.CurWayPoint != null)
		{
			if (gameInfo.CurWayPoint.EventInfo != null)
			{
				gameInfo.CompleteEventIds.Add(gameInfo.CurWayPoint.EventInfo.EventId);
			}
			gameInfo.CurWayPoint.EventInfo = _1;
			_0024XPb._0024scd();
		}
	}

	public bool _0024RDE()
	{
		if (_0024XPb.GameInfo == null)
		{
			return false;
		}
		return _0024XPb.GameInfo.GameRecordSaved;
	}

	public void _0024sDE()
	{
		if (_0024XPb.GameInfo != null)
		{
			_0024XPb.GameInfo.GameRecordSaved = true;
			_0024XPb._0024scd();
		}
	}

	public void _0024SDE(XiyouOpenedCardPackInfo _1)
	{
		if (_0024XPb.GameInfo != null)
		{
			_0024XPb.GameInfo.CardShopInfo.OpenedPackInfo = _1;
			_0024XPb._0024scd();
		}
	}

	public int _0024tDE()
	{
		if (_0024XPb.GameInfo == null)
		{
			return 0;
		}
		return _0024XPb.GameInfo.CardShopInfo.PackCoinCount;
	}

	public void _0024TDE(int _1)
	{
		if (_0024XPb.GameInfo != null)
		{
			_0024XPb.GameInfo.CardShopInfo.PackCoinCount += _1;
			if (_0024XPb.GameInfo.CardShopInfo.PackCoinCount < 0)
			{
				_0024XPb.GameInfo.CardShopInfo.PackCoinCount = 0;
			}
			_0024XPb._0024scd();
		}
	}

	public void _0024uDE(int _1, int _1)
	{
		if (_0024XPb.GameInfo != null)
		{
			Dictionary<int, int> packId2Count = _0024XPb.GameInfo.CardShopInfo.PackId2Count;
			if (packId2Count.ContainsKey(_1))
			{
				packId2Count.set_Item(_1, Math.Max(0, packId2Count.get_Item(_1) + _1));
			}
			else if (_1 > 0)
			{
				packId2Count.set_Item(_1, _1);
			}
			_0024XPb._0024scd();
		}
	}

	public void _0024UDE(int _1)
	{
		if (_0024XPb.GameInfo == null)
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
			_0024XPb.GameInfo.CardGroupInfo._0024LLb(_1, num);
			_0024XPb._0024scd();
		}
	}

	public void _0024vDE(int _1)
	{
		if (_0024XPb.GameInfo == null)
		{
			return;
		}
		ConfigDataSouShenCardInfo configDataSouShenCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenCardInfo(_1);
		if (configDataSouShenCardInfo != null)
		{
			SouShenCardGroupInfo cardGroupInfo = _0024XPb.GameInfo.CardGroupInfo;
			if (configDataSouShenCardInfo.CardType == SouShenCardType.SouShenCardType_Character)
			{
				cardGroupInfo._0024HLb(_1);
			}
			else if (configDataSouShenCardInfo.CardType == SouShenCardType.SouShenCardType_Monster)
			{
				cardGroupInfo._0024ILb(_1);
			}
			else if (configDataSouShenCardInfo.CardType == SouShenCardType.SouShenCardType_Spell)
			{
				cardGroupInfo._0024JLb(_1);
			}
			_0024XPb._0024scd();
		}
	}

	public void _0024VDE()
	{
		if (_0024XPb.GameInfo != null)
		{
			_0024XPb.GameInfo.CardShopInfo.CustomizeCardTimes++;
			_0024XPb._0024scd();
		}
	}

	public void _0024wDE(int _1)
	{
		if (_1 != 0 && _0024XPb.GameInfo != null)
		{
			_0024XPb.GameInfo.Gold += _1;
			if (_0024XPb.GameInfo.Gold < 0)
			{
				_0024XPb.GameInfo.Gold = 0;
			}
			_0024XPb._0024scd();
		}
	}

	public void _0024WDE(int _1)
	{
		if (_0024XPb.GameInfo != null && _0024XPb.GameInfo.CurWayPoint != null && _0024XPb.GameInfo.CurWayPoint.EventInfo is XiyouShopEventInfo xiyouShopEventInfo)
		{
			XiyouShopEventInfo.ShopItem shopItem = xiyouShopEventInfo.ShopItems.Find((XiyouShopEventInfo.ShopItem shopItem2) => shopItem2.Id == _1);
			if (shopItem != null)
			{
				shopItem.BuyTimes++;
				_0024XPb._0024scd();
			}
		}
	}

	public void _0024xDE(List<XiyouGetRewardReqParam> _1)
	{
		if (_0024XPb.GameInfo == null || _0024XPb.GameInfo.CurWayPoint == null || !(_0024XPb.GameInfo.CurWayPoint.EventInfo is XiyouRewardEventInfo xiyouRewardEventInfo))
		{
			return;
		}
		foreach (XiyouGetRewardReqParam item in _1)
		{
			xiyouRewardEventInfo.RewardItems.get_Item(item.Index).IsSelect = true;
		}
		_0024XPb._0024scd();
	}

	public void _0024XDE(int _1)
	{
		if (_0024XPb.GameInfo != null && _0024XPb.GameInfo.CurWayPoint != null && _0024XPb.GameInfo.CurWayPoint.EventInfo is XiyouBattleEventInfo xiyouBattleEventInfo)
		{
			xiyouBattleEventInfo.State = XiyouBattleEventInfo.EventState.BattleFinish;
			if (_1 <= 0)
			{
				_1 = 1;
			}
			_0024XPb.GameInfo.MosterRefinerCurHp = _1;
			_0024XPb._0024scd();
		}
	}

	public void _0024yDE(int _1)
	{
		if (_0024XPb.GameInfo != null)
		{
			if (_1 <= 0)
			{
				_1 = 1;
			}
			_0024XPb.GameInfo.MosterRefinerCurHp = _1;
			_0024XPb._0024scd();
		}
	}

	public void _0024YDE(int _1)
	{
		if (_0024XPb.GameInfo != null)
		{
			_0024XPb.GameInfo.MosterRefinerHpMax = _1;
			_0024XPb._0024scd();
		}
	}

	public void _0024zDE()
	{
		if (_0024XPb.GameInfo != null && _0024XPb.GameInfo.CurWayPoint != null)
		{
			_0024XPb.GameInfo.CurWayPoint.IsLevelPostEventComplete = true;
			_0024XPb._0024scd();
		}
	}

	public void _0024ZDE(int _1)
	{
		if (_0024XPb.GameInfo != null && _0024XPb.GameInfo.CardGroupInfo != null)
		{
			_0024XPb.GameInfo.CardGroupInfo.ReplaceMonsterRefinerId = _1;
			_0024XPb._0024scd();
		}
	}

	public void _0024aeE(XiyouRelicInfo _1)
	{
		XiyouRelicInfo xiyouRelicInfo = _0024MPc(_1.m_insId, _1.m_id);
		if (xiyouRelicInfo != _1)
		{
			xiyouRelicInfo._0024nnb(_1);
		}
		_0024XPb._0024scd();
	}

	public void _0024AeE(XiyouRelicInfo _1)
	{
		XiyouGameInfo xiyouGameInfo = _0024mDE();
		if (xiyouGameInfo != null)
		{
			xiyouGameInfo.RelicInfos.Add(_1);
			_0024XPb._0024scd();
		}
	}

	public void _0024beE(ulong _1)
	{
		XiyouGameInfo xiyouGameInfo = _0024mDE();
		if (xiyouGameInfo != null)
		{
			int num = xiyouGameInfo.RelicInfos.FindIndex((XiyouRelicInfo xiyouRelicInfo) => xiyouRelicInfo.m_insId == _1);
			if (num >= 0)
			{
				xiyouGameInfo.RelicInfos.RemoveAt(num);
				_0024XPb._0024scd();
			}
		}
	}

	public void _0024BeE(int _1)
	{
		if (!_0024XPb.FacultyIds.Contains(_1))
		{
			_0024XPb.FacultyIds.Add(_1);
			_0024XPb._0024scd();
		}
	}

	public List<int> _0024ceE()
	{
		return _0024XPb.FacultyIds;
	}

	public void _0024CeE()
	{
		_0024XPb.FacultyIds.Clear();
		foreach (KeyValuePair<int, XiyouGlobalInfo> item in _0024XPb.GameConfId2GlobalInfo)
		{
			item.Value.UnlockedCanByCardPackIds.Clear();
			item.Value.UnlockedInitRelicIds.Clear();
			item.Value.UnlockedInitMonsterRefinerIds.Clear();
		}
		_0024XPb._0024scd();
	}

	private XiyouRelicInfo _0024MPc(ulong _1, int _1)
	{
		XiyouGameInfo xiyouGameInfo = _0024mDE();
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

	public IEnumerable<XiyouGameRecordInfo> _0024deE()
	{
		return _0024XPb.GameRecordInfos.Values;
	}

	public XiyouGameRecordInfo _0024DeE(int _1)
	{
		if (!_0024XPb.GameRecordInfos.TryGetValue(_1, out var value))
		{
			return null;
		}
		return value;
	}

	public void _0024eeE(XiyouGameRecordInfo _1)
	{
		if (_1 != null && _1.CardGroupInfo != null)
		{
			int key = (_1.RecordId = _0024nPc());
			_0024XPb.GameRecordInfos.set_Item(key, _1);
			_0024XPb._0024scd();
		}
	}

	private int _0024nPc()
	{
		int num = 0;
		foreach (XiyouGameRecordInfo item in _0024deE())
		{
			if (item.RecordId > num)
			{
				num = item.RecordId;
			}
		}
		return num + 1;
	}

	public void _0024EeE(XiyouGameRecordInfo _1)
	{
		if (_1 != null && _1.CardGroupInfo != null && _0024DeE(_1.RecordId) != null)
		{
			_0024XPb.GameRecordInfos.set_Item(_1.RecordId, _1);
			_0024XPb._0024scd();
		}
	}

	public void _0024feE(int _1)
	{
		if (_0024XPb.GameRecordInfos.Remove(_1))
		{
			_0024XPb._0024scd();
		}
	}

	public void _0024FeE()
	{
		_0024XPb.GameRecordInfos.Clear();
		_0024XPb._0024scd();
	}

	public XiyouBossInfo _0024geE()
	{
		return _0024XPb.BossInfo;
	}

	public void _0024GeE(DateTime _1)
	{
		if (_0024XPb.BossInfo != null && !_0024XPb.BossInfo._0024mnb())
		{
			_0024XPb.BossInfo.UnlockTime = _1;
			_0024XPb._0024scd();
		}
	}

	public void _0024heE(int _1, int _1)
	{
		if (_0024XPb.BossInfo != null)
		{
			XiyouBossBattleInfo xiyouBossBattleInfo = _0024XPb.BossInfo._0024Mnb(_1);
			if (xiyouBossBattleInfo != null && xiyouBossBattleInfo.DamageMax < _1)
			{
				xiyouBossBattleInfo.DamageMax = _1;
				_0024XPb._0024scd();
			}
		}
	}

	public void _0024HeE(DateTime _1)
	{
		if (_0024XPb.BossInfo != null)
		{
			_0024XPb.BossInfo.UnlockTime = _1;
			_0024XPb._0024scd();
		}
	}

	public void _0024ieE(int _1, List<int> _1, List<int> _1)
	{
		if (_0024XPb.GameInfo == null || _0024XPb.GameInfo.CardGroupInfo == null)
		{
			return;
		}
		SouShenCardGroupInfo cardGroupInfo = _0024XPb.GameInfo.CardGroupInfo;
		if (cardGroupInfo._0024GLb(_1) == null)
		{
			SouShenCardGroupCharacterInfo souShenCardGroupCharacterInfo = cardGroupInfo._0024hLb(_1);
			if (_1 != null)
			{
				souShenCardGroupCharacterInfo.ActiveSkillIds.AddRange(_1);
			}
			if (_1 != null)
			{
				souShenCardGroupCharacterInfo.PassiveSkillIds.AddRange(_1);
			}
			_0024XPb._0024scd();
		}
	}

	public void _0024IeE()
	{
		XiyouGameInfo gameInfo = _0024XPb.GameInfo;
		if (gameInfo != null)
		{
			gameInfo.Level = _0024XPb.GameInfo.MapInfo.WayPointGroupConfIdList.Count - 1;
			gameInfo.SelectedWayPointIdxList.Add(0);
			gameInfo.CurWayPoint = null;
			_0024XPb._0024scd();
		}
	}

	public void _0024jeE(int _1)
	{
		XiyouGameInfo gameInfo = _0024XPb.GameInfo;
		if (gameInfo != null && gameInfo.CurWayPoint != null && gameInfo.CurWayPoint.EventInfo is XiyouBattleEventInfo xiyouBattleEventInfo)
		{
			xiyouBattleEventInfo.ExtraInfoId = _1;
			_0024XPb._0024scd();
		}
	}

	protected XiyouGlobalInfo _0024NPc(int _1)
	{
		if (!_0024XPb.GameConfId2GlobalInfo.TryGetValue(_1, out var value))
		{
			value = new XiyouGlobalInfo();
			_0024XPb.GameConfId2GlobalInfo.Add(_1, value);
			_0024XPb._0024scd();
		}
		return value;
	}
}
