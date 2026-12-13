using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public class FriendDataSectionBase : DataSection
{
	public uint m_likes;

	public List<string> m_likedUsers = new List<string>();

	public HashSet<string> m_todayGiveRepUsers = new HashSet<string>();

	public int m_todayGainRepCount;

	public HashSet<string> m_canRecvRepUsers = new HashSet<string>();

	public int m_todayReceiveRepCount;

	public BusinessCardInfoSet m_businessCardInfoSet = new BusinessCardInfoSet();

	public WordsAuspiciousInfo m_wordsAuspiciousInfo = new WordsAuspiciousInfo();

	public List<int> m_friendAidCharIds = new List<int>();

	public int m_friendAidDailyReputation;

	public List<FriendAidUseRecord> m_friendAidDailyUseRecordList = new List<FriendAidUseRecord>();

	public override DataSectionId _0024GkD()
	{
		return DataSectionId.DataSectionId_Friend;
	}

	public override void ClearInitedData()
	{
		base.ClearInitedData();
		m_likedUsers.Clear();
		m_todayGiveRepUsers.Clear();
		m_canRecvRepUsers.Clear();
		m_wordsAuspiciousInfo.m_activityId = 0;
		m_wordsAuspiciousInfo.m_wordConfirmCount = 0;
		m_wordsAuspiciousInfo.m_completedCoupletsList.Clear();
		m_wordsAuspiciousInfo.m_processingCoupletsInfo = null;
		m_wordsAuspiciousInfo.m_wordId2CountDic.Clear();
		m_wordsAuspiciousInfo.m_friend4PlayerGiveWordList.Clear();
		m_wordsAuspiciousInfo.m_receiveWordFromSystemList.Clear();
		m_friendAidCharIds.Clear();
		m_friendAidDailyReputation = 0;
		m_friendAidDailyUseRecordList.Clear();
	}
}
