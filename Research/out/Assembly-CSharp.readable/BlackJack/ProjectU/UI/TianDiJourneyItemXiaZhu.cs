using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class TianDiJourneyItemXiaZhu : TianDiJourneyUIDetailItemBase
{
	[AutoBind("./StateCtrl", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_typeStateCtrl;

	[AutoBind("./IconUp/TextGroup/TextTime", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_timeText;

	[AutoBind("./IconUp/TextGroup/Text1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameText;

	[AutoBind("./Completion/ItemRank/Text (1)", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_rankText;

	[AutoBind("./Completion/ItemScore/Text (1)", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_scoreText;

	[AutoBind("./IconUp/Tag/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_seasonText;

	[AutoBind("./IconUp/ImageIcon", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_image;

	[AutoBind("./IconUp/MagnifyinGlass", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_button;

	[AutoBind("./Completion", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_detailRoot;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_button.OnClick.AddListener(OnBtnClick);
	}

	public override void UpdateView(TianDiJourneyMilestoneItem p1)
	{
		if (p1 is TianDiJourneyMilestoneItem_BotGameSeason tianDiJourneyMilestoneItem_BotGameSeason)
		{
			UpdateTimeText(p1, m_timeText);
			ConfigDataBotGameEntryInfo configDataBotGameEntryInfo = ConfigDataLoader.Instance.GetConfigDataBotGameEntryInfo(tianDiJourneyMilestoneItem_BotGameSeason.KeyId);
			if (configDataBotGameEntryInfo == null)
			{
				Debug.LogError("TianDiJourneyItemXiaZhu entryInfo is null " + tianDiJourneyMilestoneItem_BotGameSeason.KeyId);
				return;
			}
			m_nameText.SetTextSafely(configDataBotGameEntryInfo.Name);
			m_seasonText.SetTextSafely((configDataBotGameEntryInfo.DisplaySeasonId > 0) ? configDataBotGameEntryInfo.DisplaySeasonId : configDataBotGameEntryInfo.ID);
			m_rankText.SetTextSafely(tianDiJourneyMilestoneItem_BotGameSeason.Rank);
			m_scoreText.SetTextSafely(tianDiJourneyMilestoneItem_BotGameSeason.Score);
			m_typeStateCtrl.SetToUIStateExtra((tianDiJourneyMilestoneItem_BotGameSeason.Value == 1) ? "ZhanJi" : "FenJin");
			m_image.sprite = AssetUtility.GetSprite((tianDiJourneyMilestoneItem_BotGameSeason.Value == 1) ? configDataBotGameEntryInfo.TianDiJourneyZhanJiResPath : configDataBotGameEntryInfo.TianDiJourneyFenJinResPath);
			m_detailRoot.SetActiveSafely(p2: true);
		}
	}

	private void OnBtnClick()
	{
		m_detailRoot.SetActiveSafely(!m_detailRoot.activeSelf);
	}
}
