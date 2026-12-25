using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class NewBossChallengeRankRewardPreviewItemUIController : UIControllerBase
{
	private int m_id;

	[AutoBind("./RankNumText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_rankLevelText;

	[AutoBind("./HeadframeDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_frameRoot;

	public void UpdateItem(int p1, int p2)
	{
		m_id = p1;
		ConfigDataBossChallengeExRankRewardInfo configDataBossChallengeExRankRewardInfo = ConfigDataLoader.Instance.GetConfigDataBossChallengeExRankRewardInfo(p1);
		ConfigDataMailInfo configDataMailInfo = ConfigDataLoader.Instance.GetConfigDataMailInfo(configDataBossChallengeExRankRewardInfo.MailId);
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(configDataMailInfo.Attachments.get_Item(0).ItemId);
		if (configDataItemInfo.FunType == ItemFunType.ItemFunType_AddFrame)
		{
			UIUtility.SetPlayerHeadFrame(m_frameRoot.transform, configDataItemInfo.FunParams.get_Item(0));
		}
		m_rankLevelText.SetTextSafely($"{configDataBossChallengeExRankRewardInfo.StartRank}-{configDataBossChallengeExRankRewardInfo.EndRank}");
	}
}
