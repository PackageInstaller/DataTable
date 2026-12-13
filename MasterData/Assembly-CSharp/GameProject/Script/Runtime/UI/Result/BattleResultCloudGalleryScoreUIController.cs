using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Protocol;
using BlackJack.ProjectU.UI;
using UnityEngine.UI;

namespace GameProject.Script.Runtime.UI.Result;

public class BattleResultCloudGalleryScoreUIController : BattleResultProcessUIController
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateCtrl;

	[AutoBind("./FinalTitleText/FinalScoreText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_baseScoreText;

	[AutoBind("./FinalTitleText/FinalScoreText (1)", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_extraScoreText;

	protected override void OnStartProcess()
	{
		End();
	}

	public void UpdateView(BattleResultDataCollection _1)
	{
		CloudGalleryBattleFinishAck cloudGalleryBattleFinishAck = _1.m_cloudGalleryBattleFinishAck;
		int basicScore = ConfigDataLoader.Instance.GetConfigDataCloudGalleryDifficultyInfo(cloudGalleryBattleFinishAck.DifficultyId).BasicScore;
		int num = cloudGalleryBattleFinishAck.ScoreRewardCount - basicScore;
		m_baseScoreText.text = basicScore.ToString();
		if (num == 0)
		{
			m_extraScoreText.SetActiveSafely(_1: false);
			return;
		}
		m_extraScoreText.SetActiveSafely(_1: true);
		m_extraScoreText.text = "+" + num;
	}

	public void PlayShow()
	{
		m_mainStateCtrl.SetToUIStateExtra("Show");
	}
}
