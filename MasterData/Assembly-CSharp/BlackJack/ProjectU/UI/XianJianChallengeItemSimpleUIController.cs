using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class XianJianChallengeItemSimpleUIController : XianJianChallengeItemUIController
{
	[AutoBind("./BossImage", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_bgShowImage;

	[AutoBind("./BGImage", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_bGImage;

	[AutoBind("./InfoGroup/PropertyImage", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_natureImg;

	[AutoBind("./InfoGroup/NameText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_nameText;

	[AutoBind("./InfoGroup/ScoreText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_scroreText;

	[AutoBind("./DescGroup/DescText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_text;

	[AutoBind("./BattleButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_battleButton;

	protected override void OnBindFiledsCompleted()
	{
		m_battleButton.onClick.AddListener(OnLevelSelectCb);
	}

	protected override void ShowInternal()
	{
		m_bgShowImage.sprite = AssetUtility.GetSprite(m_challengeInfoConf.BgImageStr);
		ConfigDataActorSignInfo configDataActorSignInfo = ConfigDataLoader.Instance.GetConfigDataActorSignInfo((int)m_challengeInfoConf.ActorSignId);
		m_natureImg.sprite = AssetUtility.GetSprite(configDataActorSignInfo.NormalSignIconPath);
		m_nameText.text = ConfigDataUtils._0024kGb(m_challengeInfoConf.NameStrKey);
		m_scroreText.text = ChallengeNodeInfo.NodeScore.ToString();
		m_bGImage.sprite = AssetUtility.GetSprite(m_challengeInfoConf.BgSignImageStr);
		m_text.SetTextSafely(m_challengeInfoConf.Info);
	}
}
