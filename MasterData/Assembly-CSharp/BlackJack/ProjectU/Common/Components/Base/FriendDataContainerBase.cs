using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public class FriendDataContainerBase : IFriendDataContainerBase
{
	private FriendDataSectionBase _0024ppb;

	public virtual void _0024XSe(FriendDataSectionBase _1)
	{
		_0024ppb = _1;
	}

	public uint _0024Yse()
	{
		return _0024ppb.m_likes;
	}

	public uint _0024zse(uint _1)
	{
		if ((uint)(-1 - (int)_0024ppb.m_likes) < _1)
		{
			_0024ppb.m_likes = uint.MaxValue;
		}
		else
		{
			_0024ppb.m_likes += _1;
		}
		_0024ppb._0024scd();
		return _0024ppb.m_likes;
	}

	public List<string> _0024Zse()
	{
		return _0024ppb.m_likedUsers;
	}

	public void _0024aSe()
	{
		_0024ppb.m_likedUsers.Clear();
		_0024ppb._0024scd();
	}

	public void _0024ASe(string _1)
	{
		_0024ppb.m_likedUsers.Add(_1);
		_0024ppb._0024scd();
	}

	public void _0024bSe(string _1)
	{
		_0024ppb.m_businessCardInfoSet.Desc = _1;
		_0024ppb._0024scd();
	}

	public BusinessCardInfoSet _0024BSe()
	{
		return _0024ppb.m_businessCardInfoSet;
	}

	public void _0024cSe(Dictionary<BusinessCardDisPlayCharacterSite, int> _1)
	{
		_0024ppb.m_businessCardInfoSet.DisplayCharacterIdDic = _1;
		_0024ppb._0024scd();
	}

	public HashSet<string> _0024CSe()
	{
		return _0024ppb.m_todayGiveRepUsers;
	}

	public void _0024dSe()
	{
		_0024ppb.m_todayGiveRepUsers.Clear();
		_0024ppb.m_todayGainRepCount = 0;
		_0024ppb._0024scd();
	}

	public void _0024DSe(string _1)
	{
		_0024ppb.m_todayGiveRepUsers.Add(_1);
		_0024ppb._0024scd();
	}

	public void _0024eSe(List<string> _1)
	{
		foreach (string item in _1)
		{
			_0024ppb.m_todayGiveRepUsers.Add(item);
		}
		_0024ppb._0024scd();
	}

	public void _0024eSe(List<UserSummary> _1)
	{
		foreach (UserSummary item in _1)
		{
			_0024ppb.m_todayGiveRepUsers.Add(item.UserId);
		}
		_0024ppb._0024scd();
	}

	public void _0024ESe(int _1)
	{
		_0024ppb.m_todayGainRepCount += _1;
		_0024ppb._0024scd();
	}

	public int _0024fSe()
	{
		return _0024ppb.m_todayGainRepCount;
	}

	public HashSet<string> _0024FSe()
	{
		return _0024ppb.m_canRecvRepUsers;
	}

	public void _0024gSe(string _1)
	{
		_0024ppb.m_canRecvRepUsers.Add(_1);
		_0024ppb._0024scd();
	}

	public void _0024GSe(string _1)
	{
		if (_0024ppb.m_canRecvRepUsers.Remove(_1))
		{
			_0024ppb._0024scd();
		}
	}

	public void _0024hSe(List<string> _1)
	{
		_0024ppb.m_canRecvRepUsers.ExceptWith(_1);
		_0024ppb._0024scd();
	}

	public void _0024HSe(IEnumerable<string> _1)
	{
		int count = _0024ppb.m_canRecvRepUsers.Count;
		_0024ppb.m_canRecvRepUsers.IntersectWith(_1);
		if (_0024ppb.m_canRecvRepUsers.Count < count)
		{
			_0024ppb._0024scd();
		}
	}

	public void _0024iSe()
	{
		_0024ppb.m_todayReceiveRepCount = 0;
		_0024ppb._0024scd();
	}

	public void _0024ISe(int _1)
	{
		_0024ppb.m_todayReceiveRepCount += _1;
		_0024ppb._0024scd();
	}

	public int _0024jSe()
	{
		return _0024ppb.m_todayReceiveRepCount;
	}

	public void _0024JSe(int _1, int _1)
	{
		int value = 0;
		_0024ppb.m_wordsAuspiciousInfo.m_wordId2CountDic.TryGetValue(_1, out value);
		value += _1;
		if (value > 0)
		{
			_0024ppb.m_wordsAuspiciousInfo.m_wordId2CountDic.set_Item(_1, value);
		}
		else
		{
			_0024ppb.m_wordsAuspiciousInfo.m_wordId2CountDic.Remove(_1);
		}
		_0024ppb._0024scd();
	}

	public Dictionary<int, int> _0024kSe()
	{
		return _0024ppb.m_wordsAuspiciousInfo.m_wordId2CountDic;
	}

	public int _0024KSe(int _1)
	{
		int value = 0;
		_0024ppb.m_wordsAuspiciousInfo.m_wordId2CountDic.TryGetValue(_1, out value);
		return value;
	}

	public void _0024lSe(CoupletsScrollType _1, int _1)
	{
		if (_0024ppb.m_wordsAuspiciousInfo.m_processingCoupletsInfo != null)
		{
			List<int> list = _0024ppb.m_wordsAuspiciousInfo.m_processingCoupletsInfo.m_scrollType2FillWordIndexsDic.get_Item(_1);
			if (!list.Contains(_1))
			{
				list.Add(_1);
				_0024ppb._0024scd();
			}
		}
	}

	public IEnumerable<int> _0024LSe(CoupletsScrollType _1)
	{
		if (_0024ppb.m_wordsAuspiciousInfo.m_processingCoupletsInfo == null)
		{
			return new List<int>();
		}
		return _0024ppb.m_wordsAuspiciousInfo.m_processingCoupletsInfo.m_scrollType2FillWordIndexsDic.get_Item(_1);
	}

	public void _0024mSe(CoupletsInfo _1)
	{
		_0024ppb.m_wordsAuspiciousInfo.m_processingCoupletsInfo = _1;
		_0024ppb._0024scd();
	}

	public void _0024MSe()
	{
		if (_0024ppb.m_wordsAuspiciousInfo.m_processingCoupletsInfo != null)
		{
			_0024ppb.m_wordsAuspiciousInfo.m_processingCoupletsInfo.m_isReceiveReward = true;
			_0024ppb._0024scd();
		}
	}

	public CoupletsInfo _0024nSe()
	{
		return _0024ppb.m_wordsAuspiciousInfo.m_processingCoupletsInfo;
	}

	public void _0024NSe(int _1)
	{
		if (!_0024ppb.m_wordsAuspiciousInfo.m_completedCoupletsList.Contains(_1))
		{
			_0024ppb.m_wordsAuspiciousInfo.m_completedCoupletsList.Add(_1);
			_0024ppb._0024scd();
		}
	}

	public List<int> _0024oSe()
	{
		return _0024ppb.m_wordsAuspiciousInfo.m_completedCoupletsList;
	}

	public void _0024OSe(string _1)
	{
		if (!_0024ppb.m_wordsAuspiciousInfo.m_friend4PlayerGiveWordList.Contains(_1))
		{
			_0024ppb.m_wordsAuspiciousInfo.m_friend4PlayerGiveWordList.Add(_1);
			_0024ppb._0024scd();
		}
	}

	public void _0024pSe()
	{
		_0024ppb.m_wordsAuspiciousInfo.m_friend4PlayerGiveWordList.Clear();
		_0024ppb._0024scd();
	}

	public List<string> _0024PSe()
	{
		return _0024ppb.m_wordsAuspiciousInfo.m_friend4PlayerGiveWordList;
	}

	public int _0024qSe()
	{
		return _0024ppb.m_wordsAuspiciousInfo.m_activityId;
	}

	public void _0024QSe(int _1)
	{
		_0024ppb.m_wordsAuspiciousInfo.m_activityId = _1;
		_0024ppb._0024scd();
	}

	public void _0024rSe(int _1)
	{
		_0024ppb.m_wordsAuspiciousInfo.m_wordConfirmCount = _1;
		_0024ppb._0024scd();
	}

	public int _0024RSe()
	{
		return _0024ppb.m_wordsAuspiciousInfo.m_wordConfirmCount;
	}

	public List<int> _0024sSe()
	{
		return _0024ppb.m_wordsAuspiciousInfo.m_receiveWordFromSystemList;
	}

	public void _0024SSe(List<int> _1)
	{
		if (_1 != null && _1.Count > 0)
		{
			_0024ppb.m_wordsAuspiciousInfo.m_receiveWordFromSystemList.Clear();
			_0024ppb.m_wordsAuspiciousInfo.m_receiveWordFromSystemList.AddRange(_1);
			_0024ppb._0024scd();
		}
	}

	public void _0024tSe()
	{
		_0024ppb.m_wordsAuspiciousInfo.m_receiveWordFromSystemList.Clear();
		_0024ppb._0024scd();
	}

	public void _0024TSe()
	{
		_0024ppb.m_wordsAuspiciousInfo = new WordsAuspiciousInfo();
		_0024ppb._0024scd();
	}

	public List<int> _0024uSe()
	{
		return _0024ppb.m_friendAidCharIds;
	}

	public void _0024USe(List<int> _1)
	{
		_0024ppb.m_friendAidCharIds.Clear();
		_0024ppb.m_friendAidCharIds.AddRange(_1);
		_0024ppb._0024scd();
	}

	public void _0024vSe()
	{
		_0024ppb.m_friendAidDailyReputation = 0;
		_0024ppb.m_friendAidDailyUseRecordList.Clear();
		_0024ppb._0024scd();
	}

	public void _0024VSe(int _1)
	{
		_0024ppb.m_friendAidDailyReputation += _1;
		_0024ppb._0024scd();
	}

	public int _0024wSe()
	{
		return _0024ppb.m_friendAidDailyReputation;
	}

	public FriendAidUseRecord _0024WSe(string _1)
	{
		return _0024ppb.m_friendAidDailyUseRecordList.Find((FriendAidUseRecord friendAidUseRecord) => friendAidUseRecord.UserId == _1);
	}

	public void _0024xSe(string _1, int _1)
	{
		FriendAidUseRecord friendAidUseRecord = _0024ppb.m_friendAidDailyUseRecordList.Find((FriendAidUseRecord friendAidUseRecord2) => friendAidUseRecord2.UserId == _1);
		if (friendAidUseRecord == null)
		{
			friendAidUseRecord = new FriendAidUseRecord
			{
				UserId = _1
			};
			_0024ppb.m_friendAidDailyUseRecordList.Add(friendAidUseRecord);
		}
		int value = 0;
		if (friendAidUseRecord.CharUseInfo.TryGetValue(_1, out value))
		{
			friendAidUseRecord.CharUseInfo.set_Item(_1, value + 1);
		}
		else
		{
			friendAidUseRecord.CharUseInfo.Add(_1, 1);
		}
		_0024ppb._0024scd();
	}
}
