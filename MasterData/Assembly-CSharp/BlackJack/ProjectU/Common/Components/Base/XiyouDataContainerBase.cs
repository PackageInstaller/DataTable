using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public class XiyouDataContainerBase : IXiyouDataContainerBase
{
	private XiyouDataSectionBase _0024Qtb;

	public virtual void _0024UgD(XiyouDataSectionBase p1)
	{
		_0024Qtb = p1;
	}

	public XiyouGameInfo _0024umE()
	{
		return _0024Qtb.GameInfo;
	}

	public XiyouGlobalInfo _0024UmE(int p1)
	{
		if (_0024Qtb.GameConfId2GlobalInfo.TryGetValue(p1, out var value))
		{
			return value;
		}
		_0024Qtb.GameConfId2GlobalInfo.set_Item(p1, new XiyouGlobalInfo());
		return _0024Qtb.GameConfId2GlobalInfo.get_Item(p1);
	}

	public void _0024vmE(int p1, int p2)
	{
		XiyouGlobalInfo xiyouGlobalInfo = _0024Dvc(p1);
		if (p2 > xiyouGlobalInfo.HighestPassedLevel)
		{
			xiyouGlobalInfo.HighestPassedLevel = p2;
			_0024Qtb._0024wHd();
		}
	}

	public void _0024VmE(int p1, int p2)
	{
		XiyouGlobalInfo xiyouGlobalInfo = _0024Dvc(p1);
		if (!xiyouGlobalInfo.UnlockedInitMonsterRefinerIds.Contains(p2))
		{
			xiyouGlobalInfo.UnlockedInitMonsterRefinerIds.Add(p2);
			_0024Qtb._0024wHd();
		}
	}

	public void _0024wmE(int p1, int p2)
	{
		XiyouGlobalInfo xiyouGlobalInfo = _0024Dvc(p1);
		if (!xiyouGlobalInfo.UnlockedInitRelicIds.Contains(p2))
		{
			xiyouGlobalInfo.UnlockedInitRelicIds.Add(p2);
			_0024Qtb._0024wHd();
		}
	}

	public void _0024WmE(int p1, int p2)
	{
		XiyouGlobalInfo xiyouGlobalInfo = _0024Dvc(p1);
		if (!xiyouGlobalInfo.UnlockedCanByCardPackIds.Contains(p2))
		{
			xiyouGlobalInfo.UnlockedCanByCardPackIds.Add(p2);
			_0024Qtb._0024wHd();
		}
	}

	public void _0024xmE(XiyouGameInfo p1)
	{
		_0024Qtb.GameInfo = p1;
		_0024Qtb._0024wHd();
	}

	public void _0024XmE(int p1)
	{
		XiyouGameInfo gameInfo = _0024Qtb.GameInfo;
		if (gameInfo != null)
		{
			gameInfo.MapInfo.WayPointGroupConfIdList.Add(new List<int> { p1 });
			gameInfo.MapInfo.LinkInfoList.Add(new List<int> { 0 });
			_0024Qtb._0024wHd();
		}
	}

	public void _0024ymE(XiyouWayPointInfo p1)
	{
		XiyouGameInfo gameInfo = _0024Qtb.GameInfo;
		if (gameInfo != null)
		{
			gameInfo.CurWayPoint = p1;
			gameInfo.SelectedWayPointIdxList.Add(p1.Index);
			_0024Qtb._0024wHd();
		}
	}

	public void _0024YmE()
	{
		XiyouGameInfo gameInfo = _0024Qtb.GameInfo;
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
			_0024Qtb._0024wHd();
		}
	}

	public void _0024zmE(XiyouEventInfo p1)
	{
		XiyouGameInfo gameInfo = _0024Qtb.GameInfo;
		if (gameInfo != null && gameInfo.CurWayPoint != null)
		{
			if (gameInfo.CurWayPoint.EventInfo != null)
			{
				gameInfo.CompleteEventIds.Add(gameInfo.CurWayPoint.EventInfo.EventId);
			}
			gameInfo.CurWayPoint.EventInfo = p1;
			_0024Qtb._0024wHd();
		}
	}

	public bool _0024ZmE()
	{
		if (_0024Qtb.GameInfo == null)
		{
			return false;
		}
		return _0024Qtb.GameInfo.GameRecordSaved;
	}

	public void _0024aME()
	{
		if (_0024Qtb.GameInfo != null)
		{
			_0024Qtb.GameInfo.GameRecordSaved = true;
			_0024Qtb._0024wHd();
		}
	}

	public void _0024AME(XiyouOpenedCardPackInfo p1)
	{
		if (_0024Qtb.GameInfo != null)
		{
			_0024Qtb.GameInfo.CardShopInfo.OpenedPackInfo = p1;
			_0024Qtb._0024wHd();
		}
	}

	public int _0024bME()
	{
		if (_0024Qtb.GameInfo == null)
		{
			return 0;
		}
		return _0024Qtb.GameInfo.CardShopInfo.PackCoinCount;
	}

	public void _0024BME(int p1)
	{
		if (_0024Qtb.GameInfo != null)
		{
			_0024Qtb.GameInfo.CardShopInfo.PackCoinCount += p1;
			if (_0024Qtb.GameInfo.CardShopInfo.PackCoinCount < 0)
			{
				_0024Qtb.GameInfo.CardShopInfo.PackCoinCount = 0;
			}
			_0024Qtb._0024wHd();
		}
	}

	public void _0024cME(int p1, int p2)
	{
		if (_0024Qtb.GameInfo != null)
		{
			Dictionary<int, int> packId2Count = _0024Qtb.GameInfo.CardShopInfo.PackId2Count;
			if (packId2Count.ContainsKey(p1))
			{
				packId2Count.set_Item(p1, Math.Max(0, packId2Count.get_Item(p1) + p2));
			}
			else if (p2 > 0)
			{
				packId2Count.set_Item(p1, p2);
			}
			_0024Qtb._0024wHd();
		}
	}

	public void _0024CME(int p1)
	{
		if (_0024Qtb.GameInfo == null)
		{
			return;
		}
		ConfigDataSouShenCardInfo configDataSouShenCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenCardInfo(p1);
		if (configDataSouShenCardInfo != null)
		{
			int p2 = 0;
			if (configDataSouShenCardInfo.CardType == SouShenCardType.SouShenCardType_Character)
			{
				p2 = ConfigDataLoader.Instance.GetConfigDataXiyouCardInfo(p1)?.CharacterCardSkillInfoId ?? 0;
			}
			_0024Qtb.GameInfo.CardGroupInfo._0024vmb(p1, p2);
			_0024Qtb._0024wHd();
		}
	}

	public void _0024dME(int p1)
	{
		if (_0024Qtb.GameInfo == null)
		{
			return;
		}
		ConfigDataSouShenCardInfo configDataSouShenCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenCardInfo(p1);
		if (configDataSouShenCardInfo != null)
		{
			SouShenCardGroupInfo cardGroupInfo = _0024Qtb.GameInfo.CardGroupInfo;
			if (configDataSouShenCardInfo.CardType == SouShenCardType.SouShenCardType_Character)
			{
				cardGroupInfo._0024rmb(p1);
			}
			else if (configDataSouShenCardInfo.CardType == SouShenCardType.SouShenCardType_Monster)
			{
				cardGroupInfo._0024smb(p1);
			}
			else if (configDataSouShenCardInfo.CardType == SouShenCardType.SouShenCardType_Spell)
			{
				cardGroupInfo._0024tmb(p1);
			}
			_0024Qtb._0024wHd();
		}
	}

	public void _0024DME()
	{
		if (_0024Qtb.GameInfo != null)
		{
			_0024Qtb.GameInfo.CardShopInfo.CustomizeCardTimes++;
			_0024Qtb._0024wHd();
		}
	}

	public void _0024eME(int p1)
	{
		if (p1 != 0 && _0024Qtb.GameInfo != null)
		{
			_0024Qtb.GameInfo.Gold += p1;
			if (_0024Qtb.GameInfo.Gold < 0)
			{
				_0024Qtb.GameInfo.Gold = 0;
			}
			_0024Qtb._0024wHd();
		}
	}

	public void _0024EME(int p1)
	{
		if (_0024Qtb.GameInfo != null && _0024Qtb.GameInfo.CurWayPoint != null && _0024Qtb.GameInfo.CurWayPoint.EventInfo is XiyouShopEventInfo xiyouShopEventInfo)
		{
			XiyouShopEventInfo.ShopItem shopItem = xiyouShopEventInfo.ShopItems.Find((XiyouShopEventInfo.ShopItem shopItem2) => shopItem2.Id == p1);
			if (shopItem != null)
			{
				shopItem.BuyTimes++;
				_0024Qtb._0024wHd();
			}
		}
	}

	public void _0024fME(List<XiyouGetRewardReqParam> p1)
	{
		if (_0024Qtb.GameInfo == null || _0024Qtb.GameInfo.CurWayPoint == null || !(_0024Qtb.GameInfo.CurWayPoint.EventInfo is XiyouRewardEventInfo xiyouRewardEventInfo))
		{
			return;
		}
		foreach (XiyouGetRewardReqParam item in p1)
		{
			xiyouRewardEventInfo.RewardItems.get_Item(item.Index).IsSelect = true;
		}
		_0024Qtb._0024wHd();
	}

	public void _0024FME(int p1)
	{
		if (_0024Qtb.GameInfo != null && _0024Qtb.GameInfo.CurWayPoint != null && _0024Qtb.GameInfo.CurWayPoint.EventInfo is XiyouBattleEventInfo xiyouBattleEventInfo)
		{
			xiyouBattleEventInfo.State = XiyouBattleEventInfo.EventState.BattleFinish;
			if (p1 <= 0)
			{
				p1 = 1;
			}
			_0024Qtb.GameInfo.MosterRefinerCurHp = p1;
			_0024Qtb._0024wHd();
		}
	}

	public void _0024gME(int p1)
	{
		if (_0024Qtb.GameInfo != null)
		{
			if (p1 <= 0)
			{
				p1 = 1;
			}
			_0024Qtb.GameInfo.MosterRefinerCurHp = p1;
			_0024Qtb._0024wHd();
		}
	}

	public void _0024GME(int p1)
	{
		if (_0024Qtb.GameInfo != null)
		{
			_0024Qtb.GameInfo.MosterRefinerHpMax = p1;
			_0024Qtb._0024wHd();
		}
	}

	public void _0024hME()
	{
		if (_0024Qtb.GameInfo != null && _0024Qtb.GameInfo.CurWayPoint != null)
		{
			_0024Qtb.GameInfo.CurWayPoint.IsLevelPostEventComplete = true;
			_0024Qtb._0024wHd();
		}
	}

	public void _0024HME(int p1)
	{
		if (_0024Qtb.GameInfo != null && _0024Qtb.GameInfo.CardGroupInfo != null)
		{
			_0024Qtb.GameInfo.CardGroupInfo.ReplaceMonsterRefinerId = p1;
			_0024Qtb._0024wHd();
		}
	}

	public void _0024iME(XiyouRelicInfo p1)
	{
		XiyouRelicInfo xiyouRelicInfo = _0024Cvc(p1.m_insId, p1.m_id);
		if (xiyouRelicInfo != p1)
		{
			xiyouRelicInfo._0024WNb(p1);
		}
		_0024Qtb._0024wHd();
	}

	public void _0024IME(XiyouRelicInfo p1)
	{
		XiyouGameInfo xiyouGameInfo = _0024umE();
		if (xiyouGameInfo != null)
		{
			xiyouGameInfo.RelicInfos.Add(p1);
			_0024Qtb._0024wHd();
		}
	}

	public void _0024jME(ulong p1)
	{
		XiyouGameInfo xiyouGameInfo = _0024umE();
		if (xiyouGameInfo != null)
		{
			int num = xiyouGameInfo.RelicInfos.FindIndex((XiyouRelicInfo xiyouRelicInfo) => xiyouRelicInfo.m_insId == p1);
			if (num >= 0)
			{
				xiyouGameInfo.RelicInfos.RemoveAt(num);
				_0024Qtb._0024wHd();
			}
		}
	}

	public void _0024JME(int p1)
	{
		if (!_0024Qtb.FacultyIds.Contains(p1))
		{
			_0024Qtb.FacultyIds.Add(p1);
			_0024Qtb._0024wHd();
		}
	}

	public List<int> _0024kME()
	{
		return _0024Qtb.FacultyIds;
	}

	public void _0024KME()
	{
		_0024Qtb.FacultyIds.Clear();
		foreach (KeyValuePair<int, XiyouGlobalInfo> item in _0024Qtb.GameConfId2GlobalInfo)
		{
			item.Value.UnlockedCanByCardPackIds.Clear();
			item.Value.UnlockedInitRelicIds.Clear();
			item.Value.UnlockedInitMonsterRefinerIds.Clear();
		}
		_0024Qtb._0024wHd();
	}

	private XiyouRelicInfo _0024Cvc(ulong p1, int p2)
	{
		XiyouGameInfo xiyouGameInfo = _0024umE();
		if (xiyouGameInfo != null)
		{
			foreach (XiyouRelicInfo relicInfo in xiyouGameInfo.RelicInfos)
			{
				if (relicInfo.m_insId == p1 && p1 != 0L)
				{
					return relicInfo;
				}
				if (relicInfo.m_id == p2 && p1 == 0L)
				{
					return relicInfo;
				}
			}
		}
		return null;
	}

	public IEnumerable<XiyouGameRecordInfo> _0024lME()
	{
		return _0024Qtb.GameRecordInfos.Values;
	}

	public XiyouGameRecordInfo _0024LME(int p1)
	{
		if (!_0024Qtb.GameRecordInfos.TryGetValue(p1, out var value))
		{
			return null;
		}
		return value;
	}

	public void _0024mME(XiyouGameRecordInfo p1)
	{
		if (p1 != null && p1.CardGroupInfo != null)
		{
			int key = (p1.RecordId = _0024dvc());
			_0024Qtb.GameRecordInfos.set_Item(key, p1);
			_0024Qtb._0024wHd();
		}
	}

	private int _0024dvc()
	{
		int num = 0;
		foreach (XiyouGameRecordInfo item in _0024lME())
		{
			if (item.RecordId > num)
			{
				num = item.RecordId;
			}
		}
		return num + 1;
	}

	public void _0024MME(XiyouGameRecordInfo p1)
	{
		if (p1 != null && p1.CardGroupInfo != null && _0024LME(p1.RecordId) != null)
		{
			_0024Qtb.GameRecordInfos.set_Item(p1.RecordId, p1);
			_0024Qtb._0024wHd();
		}
	}

	public void _0024nME(int p1)
	{
		if (_0024Qtb.GameRecordInfos.Remove(p1))
		{
			_0024Qtb._0024wHd();
		}
	}

	public void _0024NME()
	{
		_0024Qtb.GameRecordInfos.Clear();
		_0024Qtb._0024wHd();
	}

	public XiyouBossInfo _0024oME()
	{
		return _0024Qtb.BossInfo;
	}

	public void _0024OME(DateTime p1)
	{
		if (_0024Qtb.BossInfo != null && !_0024Qtb.BossInfo._0024VNb())
		{
			_0024Qtb.BossInfo.UnlockTime = p1;
			_0024Qtb._0024wHd();
		}
	}

	public void _0024pME(int p1, int p2)
	{
		if (_0024Qtb.BossInfo != null)
		{
			XiyouBossBattleInfo xiyouBossBattleInfo = _0024Qtb.BossInfo._0024wNb(p1);
			if (xiyouBossBattleInfo != null && xiyouBossBattleInfo.DamageMax < p2)
			{
				xiyouBossBattleInfo.DamageMax = p2;
				_0024Qtb._0024wHd();
			}
		}
	}

	public void _0024PME(DateTime p1)
	{
		if (_0024Qtb.BossInfo != null)
		{
			_0024Qtb.BossInfo.UnlockTime = p1;
			_0024Qtb._0024wHd();
		}
	}

	public void _0024qME(int p1, List<int> p2, List<int> p3)
	{
		if (_0024Qtb.GameInfo == null || _0024Qtb.GameInfo.CardGroupInfo == null)
		{
			return;
		}
		SouShenCardGroupInfo cardGroupInfo = _0024Qtb.GameInfo.CardGroupInfo;
		if (cardGroupInfo._0024qmb(p1) == null)
		{
			SouShenCardGroupCharacterInfo souShenCardGroupCharacterInfo = cardGroupInfo._0024Qmb(p1);
			if (p2 != null)
			{
				souShenCardGroupCharacterInfo.ActiveSkillIds.AddRange(p2);
			}
			if (p3 != null)
			{
				souShenCardGroupCharacterInfo.PassiveSkillIds.AddRange(p3);
			}
			_0024Qtb._0024wHd();
		}
	}

	public void _0024QME()
	{
		XiyouGameInfo gameInfo = _0024Qtb.GameInfo;
		if (gameInfo != null)
		{
			gameInfo.Level = _0024Qtb.GameInfo.MapInfo.WayPointGroupConfIdList.Count - 1;
			gameInfo.SelectedWayPointIdxList.Add(0);
			gameInfo.CurWayPoint = null;
			_0024Qtb._0024wHd();
		}
	}

	public void _0024rME(int p1)
	{
		XiyouGameInfo gameInfo = _0024Qtb.GameInfo;
		if (gameInfo != null && gameInfo.CurWayPoint != null && gameInfo.CurWayPoint.EventInfo is XiyouBattleEventInfo xiyouBattleEventInfo)
		{
			xiyouBattleEventInfo.ExtraInfoId = p1;
			_0024Qtb._0024wHd();
		}
	}

	protected XiyouGlobalInfo _0024Dvc(int p1)
	{
		if (!_0024Qtb.GameConfId2GlobalInfo.TryGetValue(p1, out var value))
		{
			value = new XiyouGlobalInfo();
			_0024Qtb.GameConfId2GlobalInfo.Add(p1, value);
			_0024Qtb._0024wHd();
		}
		return value;
	}
}
