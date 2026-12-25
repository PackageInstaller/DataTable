using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Common.PBTransformers;
using BlackJack.ProjectU.Protocol;

namespace BlackJack.ProjectU.Common.Components.Client;

public class FriendDataSection : FriendDataSectionBase, IClientDataSection, IDataSection
{
	public void InitFromPB(object p1)
	{
		ClearInitedData();
		FriendDataSectionNtf friendDataSectionNtf = p1 as FriendDataSectionNtf;
		m_likes = friendDataSectionNtf.Likes;
		foreach (string giveRepUser in friendDataSectionNtf.GiveRepUsers)
		{
			m_todayGiveRepUsers.Add(giveRepUser);
		}
		m_todayGainRepCount = friendDataSectionNtf.TodayGainRepCount;
		foreach (string recvRepUser in friendDataSectionNtf.RecvRepUsers)
		{
			m_canRecvRepUsers.Add(recvRepUser);
		}
		m_todayReceiveRepCount = friendDataSectionNtf.TodayReceiveRepCount;
		m_businessCardInfoSet = PBTransformer._0024yaB(friendDataSectionNtf.SetInfo);
		m_wordsAuspiciousInfo = PBTransformer._0024fAB(friendDataSectionNtf.WordsAuspiciousInfo);
		m_friendAidCharIds.AddRange(friendDataSectionNtf.FriendAidCharIds);
		m_friendAidDailyReputation = friendDataSectionNtf.FriendAidDailyReputation;
		_0024PCb((ushort)friendDataSectionNtf.Version, (ushort)friendDataSectionNtf.Version);
	}
}
