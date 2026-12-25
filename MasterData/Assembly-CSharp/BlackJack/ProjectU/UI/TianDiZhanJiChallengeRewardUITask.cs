using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.UI;

public class TianDiZhanJiChallengeRewardUITask : ScoreRewardUITask
{
	public TianDiZhanJiChallengeRewardUITask(string p1)
		: base(p1)
	{
	}

	public static ScoreRewardUITask StartUITask()
	{
		UIIntentCustom p = new UIIntentCustom(typeof(TianDiZhanJiChallengeRewardUITask).Name);
		if (!(UIManager.Instance.StartUITask(p, p2: true) is TianDiZhanJiChallengeRewardUITask result))
		{
			Debug.LogError("start TianDiZhanJiChallengeRewardUIController error! ");
			return null;
		}
		return result;
	}

	protected override void UpdateDataCache()
	{
		ConfigDataTianDiZhanJiEntryInfo entryConf = TianDiZhanJiUtils.GetEntryConf();
		if (entryConf != null)
		{
			m_maxScore = TianDiZhanJiUtils.GetChallengeHistoryMaxScore();
			m_infos = from p1 in ConfigDataLoader.Instance.GetAllConfigDataTianDiZhanJiScoreRewardInfo()
				where p1.Value.EntryId == entryConf.ID
				select new ScoreRewardItemData
				{
					m_dropGroupId = p1.Value.Reward,
					m_score = p1.Value.Score
				};
		}
	}
}
