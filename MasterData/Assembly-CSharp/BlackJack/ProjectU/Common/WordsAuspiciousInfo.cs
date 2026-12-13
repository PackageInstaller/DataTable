using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public class WordsAuspiciousInfo
{
	public int m_activityId;

	public Dictionary<int, int> m_wordId2CountDic = new Dictionary<int, int>();

	public CoupletsInfo m_processingCoupletsInfo;

	public List<int> m_completedCoupletsList = new List<int>();

	public List<string> m_friend4PlayerGiveWordList = new List<string>();

	public List<int> m_receiveWordFromSystemList = new List<int>();

	public int m_wordConfirmCount;
}
