using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class PlayCardPeakAreaUIController : UIControllerBase
{
	public BusinessCard m_businessCard;

	public bool m_isMyself;

	[AutoBind("./InfoGroup/SessionIcon", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_sessionIcon;

	[AutoBind("./InfoGroup/SessionIcon/SessionNumberText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_sessionNumberText;

	[AutoBind("./TopGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_topGroup;

	[AutoBind("./TopGroup/TitleImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_rankImage;

	[AutoBind("./TopGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_rankText;

	[AutoBind("./InfoGroup/LeftGroup/GradeIconDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_gradeIconDummy;

	[AutoBind("./InfoGroup/LeftGroup/TextNum", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_scoreText;

	[AutoBind("./InfoGroup/RightGroup/Text (1)", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_winNumText;

	public void UpdateView(BusinessCard p1)
	{
		m_businessCard = p1;
		m_isMyself = m_businessCard.Summary.UserId.Equals(GameStaticVar.gamePlayer._0024qkD());
		ShowInternal();
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}

	private void ShowInternal()
	{
		int selectedPeakArenaIndex = m_businessCard.CardInfo.SelectedPeakArenaIndex;
		if (m_businessCard.CardInfo.PeakArenaInfos.Count == 0 || selectedPeakArenaIndex < 0 || m_businessCard.CardInfo.PeakArenaInfos.get_Item(selectedPeakArenaIndex) == null)
		{
			Debug.LogError("in PlayCardPeakAreaUIController, areaInfo is null ~~");
			return;
		}
		PeakArenaInfo peakArenaInfo = m_businessCard.CardInfo.PeakArenaInfos.get_Item(selectedPeakArenaIndex);
		ConfigDataPeakArenaSeasonInfo configDataPeakArenaSeasonInfo = ConfigDataLoader.Instance.GetConfigDataPeakArenaSeasonInfo(peakArenaInfo.SeasonId);
		m_sessionNumberText.text = ((configDataPeakArenaSeasonInfo != null) ? configDataPeakArenaSeasonInfo.PlayOffSeasonNum.ToString() : peakArenaInfo.SeasonId.ToString());
		m_scoreText.text = peakArenaInfo.Score.ToString();
		m_winNumText.text = peakArenaInfo.Wins.ToString();
		m_scoreText.SetActiveSafely(peakArenaInfo.Grade >= 16);
		PeakArenaUtils.AttachGradeIcon(peakArenaInfo.Grade, m_gradeIconDummy.transform, p3: true);
		int playOffRank = peakArenaInfo.PlayOffRank;
		if (playOffRank == 0)
		{
			m_topGroup.SetToUIStateExtra("None");
		}
		else if (playOffRank <= 3)
		{
			m_topGroup.SetToUIStateExtra("Champion");
			UIUtility.SetRankImage(playOffRank, m_rankImage, m_rankText);
		}
		else
		{
			m_topGroup.SetToUIStateExtra("Rank");
			m_rankText.text = string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_PeakArenaKOGrade), playOffRank);
		}
	}
}
