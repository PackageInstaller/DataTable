using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public class FriendDataContainerBase : IFriendDataContainerBase
{
	private FriendDataSectionBase _0024Lsb;

	public virtual void _0024Rze(FriendDataSectionBase _1)
	{
		_0024Lsb = _1;
	}

	public uint _0024SYe()
	{
		return _0024Lsb.m_likes;
	}

	public uint _0024tYe(uint _1)
	{
		if ((uint)(-1 - (int)_0024Lsb.m_likes) < _1)
		{
			_0024Lsb.m_likes = uint.MaxValue;
		}
		else
		{
			_0024Lsb.m_likes += _1;
		}
		_0024Lsb._0024uGd();
		return _0024Lsb.m_likes;
	}

	public List<string> _0024TYe()
	{
		return _0024Lsb.m_likedUsers;
	}

	public void _0024uYe()
	{
		_0024Lsb.m_likedUsers.Clear();
		_0024Lsb._0024uGd();
	}

	public void _0024UYe(string _1)
	{
		_0024Lsb.m_likedUsers.Add(_1);
		_0024Lsb._0024uGd();
	}

	public void _0024vYe(string _1)
	{
		_0024Lsb.m_businessCardInfoSet.Desc = _1;
		_0024Lsb._0024uGd();
	}

	public BusinessCardInfoSet _0024VYe()
	{
		return _0024Lsb.m_businessCardInfoSet;
	}

	public void _0024wYe(Dictionary<BusinessCardDisPlayCharacterSite, int> _1)
	{
		_0024Lsb.m_businessCardInfoSet.DisplayCharacterIdDic = _1;
		_0024Lsb._0024uGd();
	}

	public HashSet<string> _0024WYe()
	{
		return _0024Lsb.m_todayGiveRepUsers;
	}

	public void _0024xYe()
	{
		_0024Lsb.m_todayGiveRepUsers.Clear();
		_0024Lsb.m_todayGainRepCount = 0;
		_0024Lsb._0024uGd();
	}

	public void _0024XYe(string _1)
	{
		_0024Lsb.m_todayGiveRepUsers.Add(_1);
		_0024Lsb._0024uGd();
	}

	public void _0024yYe(List<string> _1)
	{
		foreach (string item in _1)
		{
			_0024Lsb.m_todayGiveRepUsers.Add(item);
		}
		_0024Lsb._0024uGd();
	}

	public void _0024yYe(List<UserSummary> _1)
	{
		foreach (UserSummary item in _1)
		{
			_0024Lsb.m_todayGiveRepUsers.Add(item.UserId);
		}
		_0024Lsb._0024uGd();
	}

	public void _0024YYe(int _1)
	{
		_0024Lsb.m_todayGainRepCount += _1;
		_0024Lsb._0024uGd();
	}

	public int _0024zYe()
	{
		return _0024Lsb.m_todayGainRepCount;
	}

	public HashSet<string> _0024ZYe()
	{
		return _0024Lsb.m_canRecvRepUsers;
	}

	public void _0024aze(string _1)
	{
		_0024Lsb.m_canRecvRepUsers.Add(_1);
		_0024Lsb._0024uGd();
	}

	public void _0024Aze(string _1)
	{
		if (_0024Lsb.m_canRecvRepUsers.Remove(_1))
		{
			_0024Lsb._0024uGd();
		}
	}

	public void _0024bze(List<string> _1)
	{
		_0024Lsb.m_canRecvRepUsers.ExceptWith(_1);
		_0024Lsb._0024uGd();
	}

	public void _0024Bze(IEnumerable<string> _1)
	{
		int count = _0024Lsb.m_canRecvRepUsers.Count;
		_0024Lsb.m_canRecvRepUsers.IntersectWith(_1);
		if (_0024Lsb.m_canRecvRepUsers.Count < count)
		{
			_0024Lsb._0024uGd();
		}
	}

	public void _0024cze()
	{
		_0024Lsb.m_todayReceiveRepCount = 0;
		_0024Lsb._0024uGd();
	}

	public void _0024Cze(int _1)
	{
		_0024Lsb.m_todayReceiveRepCount += _1;
		_0024Lsb._0024uGd();
	}

	public int _0024dze()
	{
		return _0024Lsb.m_todayReceiveRepCount;
	}

	public void _0024Dze(int _1, int _1)
	{
		int value = 0;
		_0024Lsb.m_wordsAuspiciousInfo.m_wordId2CountDic.TryGetValue(_1, out value);
		value += _1;
		if (value > 0)
		{
			_0024Lsb.m_wordsAuspiciousInfo.m_wordId2CountDic.set_Item(_1, value);
		}
		else
		{
			_0024Lsb.m_wordsAuspiciousInfo.m_wordId2CountDic.Remove(_1);
		}
		_0024Lsb._0024uGd();
	}

	public Dictionary<int, int> _0024eze()
	{
		return _0024Lsb.m_wordsAuspiciousInfo.m_wordId2CountDic;
	}

	public int _0024Eze(int _1)
	{
		int value = 0;
		_0024Lsb.m_wordsAuspiciousInfo.m_wordId2CountDic.TryGetValue(_1, out value);
		return value;
	}

	public void _0024fze(CoupletsScrollType _1, int _1)
	{
		if (_0024Lsb.m_wordsAuspiciousInfo.m_processingCoupletsInfo != null)
		{
			List<int> list = _0024Lsb.m_wordsAuspiciousInfo.m_processingCoupletsInfo.m_scrollType2FillWordIndexsDic.get_Item(_1);
			if (!list.Contains(_1))
			{
				list.Add(_1);
				_0024Lsb._0024uGd();
			}
		}
	}

	public IEnumerable<int> _0024Fze(CoupletsScrollType _1)
	{
		if (_0024Lsb.m_wordsAuspiciousInfo.m_processingCoupletsInfo == null)
		{
			return new List<int>();
		}
		return _0024Lsb.m_wordsAuspiciousInfo.m_processingCoupletsInfo.m_scrollType2FillWordIndexsDic.get_Item(_1);
	}

	public void _0024gze(CoupletsInfo _1)
	{
		_0024Lsb.m_wordsAuspiciousInfo.m_processingCoupletsInfo = _1;
		_0024Lsb._0024uGd();
	}

	public void _0024Gze()
	{
		if (_0024Lsb.m_wordsAuspiciousInfo.m_processingCoupletsInfo != null)
		{
			_0024Lsb.m_wordsAuspiciousInfo.m_processingCoupletsInfo.m_isReceiveReward = true;
			_0024Lsb._0024uGd();
		}
	}

	public CoupletsInfo _0024hze()
	{
		return _0024Lsb.m_wordsAuspiciousInfo.m_processingCoupletsInfo;
	}

	public void _0024Hze(int _1)
	{
		if (!_0024Lsb.m_wordsAuspiciousInfo.m_completedCoupletsList.Contains(_1))
		{
			_0024Lsb.m_wordsAuspiciousInfo.m_completedCoupletsList.Add(_1);
			_0024Lsb._0024uGd();
		}
	}

	public List<int> _0024ize()
	{
		return _0024Lsb.m_wordsAuspiciousInfo.m_completedCoupletsList;
	}

	public void _0024Ize(string _1)
	{
		if (!_0024Lsb.m_wordsAuspiciousInfo.m_friend4PlayerGiveWordList.Contains(_1))
		{
			_0024Lsb.m_wordsAuspiciousInfo.m_friend4PlayerGiveWordList.Add(_1);
			_0024Lsb._0024uGd();
		}
	}

	public void _0024jze()
	{
		_0024Lsb.m_wordsAuspiciousInfo.m_friend4PlayerGiveWordList.Clear();
		_0024Lsb._0024uGd();
	}

	public List<string> _0024Jze()
	{
		return _0024Lsb.m_wordsAuspiciousInfo.m_friend4PlayerGiveWordList;
	}

	public int _0024kze()
	{
		return _0024Lsb.m_wordsAuspiciousInfo.m_activityId;
	}

	public void _0024Kze(int _1)
	{
		_0024Lsb.m_wordsAuspiciousInfo.m_activityId = _1;
		_0024Lsb._0024uGd();
	}

	public void _0024lze(int _1)
	{
		_0024Lsb.m_wordsAuspiciousInfo.m_wordConfirmCount = _1;
		_0024Lsb._0024uGd();
	}

	public int _0024Lze()
	{
		return _0024Lsb.m_wordsAuspiciousInfo.m_wordConfirmCount;
	}

	public List<int> _0024mze()
	{
		return _0024Lsb.m_wordsAuspiciousInfo.m_receiveWordFromSystemList;
	}

	public void _0024Mze(List<int> _1)
	{
		if (_1 != null && _1.Count > 0)
		{
			_0024Lsb.m_wordsAuspiciousInfo.m_receiveWordFromSystemList.Clear();
			_0024Lsb.m_wordsAuspiciousInfo.m_receiveWordFromSystemList.AddRange(_1);
			_0024Lsb._0024uGd();
		}
	}

	public void _0024nze()
	{
		_0024Lsb.m_wordsAuspiciousInfo.m_receiveWordFromSystemList.Clear();
		_0024Lsb._0024uGd();
	}

	public void _0024Nze()
	{
		_0024Lsb.m_wordsAuspiciousInfo = new WordsAuspiciousInfo();
		_0024Lsb._0024uGd();
	}

	public List<int> _0024oze()
	{
		return _0024Lsb.m_friendAidCharIds;
	}

	public void _0024Oze(List<int> _1)
	{
		_0024Lsb.m_friendAidCharIds.Clear();
		_0024Lsb.m_friendAidCharIds.AddRange(_1);
		_0024Lsb._0024uGd();
	}

	public void _0024pze()
	{
		_0024Lsb.m_friendAidDailyReputation = 0;
		_0024Lsb.m_friendAidDailyUseRecordList.Clear();
		_0024Lsb._0024uGd();
	}

	public void _0024Pze(int _1)
	{
		_0024Lsb.m_friendAidDailyReputation += _1;
		_0024Lsb._0024uGd();
	}

	public int _0024qze()
	{
		return _0024Lsb.m_friendAidDailyReputation;
	}

	public FriendAidUseRecord _0024Qze(string _1)
	{
		return _0024Lsb.m_friendAidDailyUseRecordList.Find((FriendAidUseRecord friendAidUseRecord) => friendAidUseRecord.UserId == _1);
	}

	public void _0024rze(string _1, int _1)
	{
		FriendAidUseRecord friendAidUseRecord = _0024Lsb.m_friendAidDailyUseRecordList.Find((FriendAidUseRecord friendAidUseRecord2) => friendAidUseRecord2.UserId == _1);
		if (friendAidUseRecord == null)
		{
			friendAidUseRecord = new FriendAidUseRecord
			{
				UserId = _1
			};
			_0024Lsb.m_friendAidDailyUseRecordList.Add(friendAidUseRecord);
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
		_0024Lsb._0024uGd();
	}
}
