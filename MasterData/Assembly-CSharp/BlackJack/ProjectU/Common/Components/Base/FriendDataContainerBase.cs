using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public class FriendDataContainerBase : IFriendDataContainerBase
{
	private FriendDataSectionBase _0024iSb;

	public virtual void _0024GAE(FriendDataSectionBase p1)
	{
		_0024iSb = p1;
	}

	public uint _0024HaE()
	{
		return _0024iSb.m_likes;
	}

	public uint _0024iaE(uint p1)
	{
		if ((uint)(-1 - (int)_0024iSb.m_likes) < p1)
		{
			_0024iSb.m_likes = uint.MaxValue;
		}
		else
		{
			_0024iSb.m_likes += p1;
		}
		_0024iSb._0024wHd();
		return _0024iSb.m_likes;
	}

	public List<string> _0024IaE()
	{
		return _0024iSb.m_likedUsers;
	}

	public void _0024jaE()
	{
		_0024iSb.m_likedUsers.Clear();
		_0024iSb._0024wHd();
	}

	public void _0024JaE(string p1)
	{
		_0024iSb.m_likedUsers.Add(p1);
		_0024iSb._0024wHd();
	}

	public void _0024kaE(string p1)
	{
		_0024iSb.m_businessCardInfoSet.Desc = p1;
		_0024iSb._0024wHd();
	}

	public BusinessCardInfoSet _0024KaE()
	{
		return _0024iSb.m_businessCardInfoSet;
	}

	public void _0024laE(Dictionary<BusinessCardDisPlayCharacterSite, int> p1)
	{
		_0024iSb.m_businessCardInfoSet.DisplayCharacterIdDic = p1;
		_0024iSb._0024wHd();
	}

	public HashSet<string> _0024LaE()
	{
		return _0024iSb.m_todayGiveRepUsers;
	}

	public void _0024maE()
	{
		_0024iSb.m_todayGiveRepUsers.Clear();
		_0024iSb.m_todayGainRepCount = 0;
		_0024iSb._0024wHd();
	}

	public void _0024MaE(string p1)
	{
		_0024iSb.m_todayGiveRepUsers.Add(p1);
		_0024iSb._0024wHd();
	}

	public void _0024naE(List<string> p1)
	{
		foreach (string item in p1)
		{
			_0024iSb.m_todayGiveRepUsers.Add(item);
		}
		_0024iSb._0024wHd();
	}

	public void _0024naE(List<UserSummary> p1)
	{
		foreach (UserSummary item in p1)
		{
			_0024iSb.m_todayGiveRepUsers.Add(item.UserId);
		}
		_0024iSb._0024wHd();
	}

	public void _0024NaE(int p1)
	{
		_0024iSb.m_todayGainRepCount += p1;
		_0024iSb._0024wHd();
	}

	public int _0024oaE()
	{
		return _0024iSb.m_todayGainRepCount;
	}

	public HashSet<string> _0024OaE()
	{
		return _0024iSb.m_canRecvRepUsers;
	}

	public void _0024paE(string p1)
	{
		_0024iSb.m_canRecvRepUsers.Add(p1);
		_0024iSb._0024wHd();
	}

	public void _0024PaE(string p1)
	{
		if (_0024iSb.m_canRecvRepUsers.Remove(p1))
		{
			_0024iSb._0024wHd();
		}
	}

	public void _0024qaE(List<string> p1)
	{
		_0024iSb.m_canRecvRepUsers.ExceptWith(p1);
		_0024iSb._0024wHd();
	}

	public void _0024QaE(IEnumerable<string> p1)
	{
		int count = _0024iSb.m_canRecvRepUsers.Count;
		_0024iSb.m_canRecvRepUsers.IntersectWith(p1);
		if (_0024iSb.m_canRecvRepUsers.Count < count)
		{
			_0024iSb._0024wHd();
		}
	}

	public void _0024raE()
	{
		_0024iSb.m_todayReceiveRepCount = 0;
		_0024iSb._0024wHd();
	}

	public void _0024RaE(int p1)
	{
		_0024iSb.m_todayReceiveRepCount += p1;
		_0024iSb._0024wHd();
	}

	public int _0024saE()
	{
		return _0024iSb.m_todayReceiveRepCount;
	}

	public void _0024SaE(int p1, int p2)
	{
		int value = 0;
		_0024iSb.m_wordsAuspiciousInfo.m_wordId2CountDic.TryGetValue(p1, out value);
		value += p2;
		if (value > 0)
		{
			_0024iSb.m_wordsAuspiciousInfo.m_wordId2CountDic.set_Item(p1, value);
		}
		else
		{
			_0024iSb.m_wordsAuspiciousInfo.m_wordId2CountDic.Remove(p1);
		}
		_0024iSb._0024wHd();
	}

	public Dictionary<int, int> _0024taE()
	{
		return _0024iSb.m_wordsAuspiciousInfo.m_wordId2CountDic;
	}

	public int _0024TaE(int p1)
	{
		int value = 0;
		_0024iSb.m_wordsAuspiciousInfo.m_wordId2CountDic.TryGetValue(p1, out value);
		return value;
	}

	public void _0024uaE(CoupletsScrollType p1, int p2)
	{
		if (_0024iSb.m_wordsAuspiciousInfo.m_processingCoupletsInfo != null)
		{
			List<int> list = _0024iSb.m_wordsAuspiciousInfo.m_processingCoupletsInfo.m_scrollType2FillWordIndexsDic.get_Item(p1);
			if (!list.Contains(p2))
			{
				list.Add(p2);
				_0024iSb._0024wHd();
			}
		}
	}

	public IEnumerable<int> _0024UaE(CoupletsScrollType p1)
	{
		if (_0024iSb.m_wordsAuspiciousInfo.m_processingCoupletsInfo == null)
		{
			return new List<int>();
		}
		return _0024iSb.m_wordsAuspiciousInfo.m_processingCoupletsInfo.m_scrollType2FillWordIndexsDic.get_Item(p1);
	}

	public void _0024vaE(CoupletsInfo p1)
	{
		_0024iSb.m_wordsAuspiciousInfo.m_processingCoupletsInfo = p1;
		_0024iSb._0024wHd();
	}

	public void _0024VaE()
	{
		if (_0024iSb.m_wordsAuspiciousInfo.m_processingCoupletsInfo != null)
		{
			_0024iSb.m_wordsAuspiciousInfo.m_processingCoupletsInfo.m_isReceiveReward = true;
			_0024iSb._0024wHd();
		}
	}

	public CoupletsInfo _0024waE()
	{
		return _0024iSb.m_wordsAuspiciousInfo.m_processingCoupletsInfo;
	}

	public void _0024WaE(int p1)
	{
		if (!_0024iSb.m_wordsAuspiciousInfo.m_completedCoupletsList.Contains(p1))
		{
			_0024iSb.m_wordsAuspiciousInfo.m_completedCoupletsList.Add(p1);
			_0024iSb._0024wHd();
		}
	}

	public List<int> _0024xaE()
	{
		return _0024iSb.m_wordsAuspiciousInfo.m_completedCoupletsList;
	}

	public void _0024XaE(string p1)
	{
		if (!_0024iSb.m_wordsAuspiciousInfo.m_friend4PlayerGiveWordList.Contains(p1))
		{
			_0024iSb.m_wordsAuspiciousInfo.m_friend4PlayerGiveWordList.Add(p1);
			_0024iSb._0024wHd();
		}
	}

	public void _0024yaE()
	{
		_0024iSb.m_wordsAuspiciousInfo.m_friend4PlayerGiveWordList.Clear();
		_0024iSb._0024wHd();
	}

	public List<string> _0024YaE()
	{
		return _0024iSb.m_wordsAuspiciousInfo.m_friend4PlayerGiveWordList;
	}

	public int _0024zaE()
	{
		return _0024iSb.m_wordsAuspiciousInfo.m_activityId;
	}

	public void _0024ZaE(int p1)
	{
		_0024iSb.m_wordsAuspiciousInfo.m_activityId = p1;
		_0024iSb._0024wHd();
	}

	public void _0024aAE(int p1)
	{
		_0024iSb.m_wordsAuspiciousInfo.m_wordConfirmCount = p1;
		_0024iSb._0024wHd();
	}

	public int _0024AAE()
	{
		return _0024iSb.m_wordsAuspiciousInfo.m_wordConfirmCount;
	}

	public List<int> _0024bAE()
	{
		return _0024iSb.m_wordsAuspiciousInfo.m_receiveWordFromSystemList;
	}

	public void _0024BAE(List<int> p1)
	{
		if (p1 != null && p1.Count > 0)
		{
			_0024iSb.m_wordsAuspiciousInfo.m_receiveWordFromSystemList.Clear();
			_0024iSb.m_wordsAuspiciousInfo.m_receiveWordFromSystemList.AddRange(p1);
			_0024iSb._0024wHd();
		}
	}

	public void _0024cAE()
	{
		_0024iSb.m_wordsAuspiciousInfo.m_receiveWordFromSystemList.Clear();
		_0024iSb._0024wHd();
	}

	public void _0024CAE()
	{
		_0024iSb.m_wordsAuspiciousInfo = new WordsAuspiciousInfo();
		_0024iSb._0024wHd();
	}

	public List<int> _0024dAE()
	{
		return _0024iSb.m_friendAidCharIds;
	}

	public void _0024DAE(List<int> p1)
	{
		_0024iSb.m_friendAidCharIds.Clear();
		_0024iSb.m_friendAidCharIds.AddRange(p1);
		_0024iSb._0024wHd();
	}

	public void _0024eAE()
	{
		_0024iSb.m_friendAidDailyReputation = 0;
		_0024iSb.m_friendAidDailyUseRecordList.Clear();
		_0024iSb._0024wHd();
	}

	public void _0024EAE(int p1)
	{
		_0024iSb.m_friendAidDailyReputation += p1;
		_0024iSb._0024wHd();
	}

	public int _0024fAE()
	{
		return _0024iSb.m_friendAidDailyReputation;
	}

	public FriendAidUseRecord _0024FAE(string p1)
	{
		return _0024iSb.m_friendAidDailyUseRecordList.Find((FriendAidUseRecord friendAidUseRecord) => friendAidUseRecord.UserId == p1);
	}

	public void _0024gAE(string p1, int p2)
	{
		FriendAidUseRecord friendAidUseRecord = _0024iSb.m_friendAidDailyUseRecordList.Find((FriendAidUseRecord friendAidUseRecord2) => friendAidUseRecord2.UserId == p1);
		if (friendAidUseRecord == null)
		{
			friendAidUseRecord = new FriendAidUseRecord
			{
				UserId = p1
			};
			_0024iSb.m_friendAidDailyUseRecordList.Add(friendAidUseRecord);
		}
		int value = 0;
		if (friendAidUseRecord.CharUseInfo.TryGetValue(p2, out value))
		{
			friendAidUseRecord.CharUseInfo.set_Item(p2, value + 1);
		}
		else
		{
			friendAidUseRecord.CharUseInfo.Add(p2, 1);
		}
		_0024iSb._0024wHd();
	}
}
