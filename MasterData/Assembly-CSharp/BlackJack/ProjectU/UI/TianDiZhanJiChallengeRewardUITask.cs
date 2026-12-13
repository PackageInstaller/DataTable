using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.UI;

public class TianDiZhanJiChallengeRewardUITask : ScoreRewardUITask
{
	public TianDiZhanJiChallengeRewardUITask(string _1)
		: base(_1)
	{
	}

	public static ScoreRewardUITask StartUITask()
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(TianDiZhanJiChallengeRewardUITask).Name);
		if (!(UIManager.Instance.StartUITask(uIIntentCustom, true) is TianDiZhanJiChallengeRewardUITask result))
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
			m_infos = from keyValuePair in ConfigDataLoader.Instance.GetAllConfigDataTianDiZhanJiScoreRewardInfo()
				where keyValuePair.Value.EntryId == entryConf.ID
				select new ScoreRewardItemData
				{
					m_dropGroupId = keyValuePair.Value.Reward,
					m_score = keyValuePair.Value.Score
				};
		}
	}
}
