using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class PeakArenaRankingListItemUIController : UIControllerBase
{
	[AutoBind("./CharImage/CharImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_playerIconImage;

	[AutoBind("./CharImage/RarityImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_playerRarityImage;

	[AutoBind("./CharImage/HeadFrameDummy", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_playerHeadFrameTransform;

	[AutoBind("./CharImage/LevelImage/LevelText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_playerLevelText;

	[AutoBind("./NumState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_numState;

	[AutoBind("./NumState/Num", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtNum;

	[AutoBind("./NumState/NumSelf", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtNumSelf;

	[AutoBind("./NameTextState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_nameState;

	[AutoBind("./RankItemState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_rankState;

	[AutoBind("./RankItemState/IconDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goRankRoot;

	[AutoBind("./RankItemState/StarGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goStarRoot;

	[AutoBind("./RankItemState/PeakValue/RankValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtRankingScore;

	[AutoBind("./NameTextState/NameTextSelf", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_playerNameTextSelf;

	[AutoBind("./NameTextState/NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_playerNameText;

	[AutoBind("./NameTagDummy", AutoBindAttribute.InitState.NotInit, false)]
	public RectTransform m_nameTagDummy;

	[AutoBind("./SwitchState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelState;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}

	public int MaxIdx()
	{
		return 999;
	}

	public void SetPlayer(PeakArenaRankListUserSummary p1, int p2, bool p3 = false)
	{
		Text playerNameText = m_playerNameText;
		string text = (m_playerNameTextSelf.text = p1.UserSummary.Name);
		playerNameText.text = text;
		UIUtility.SetPlayerNameplate(m_nameTagDummy, p1.UserSummary.EquipTitleId);
		UIUtility.SetPlayerHeadIcon(p1.UserSummary, m_playerIconImage, m_playerRarityImage, m_playerHeadFrameTransform);
		m_playerLevelText.text = p1.UserSummary.Level.ToString();
		if (p3)
		{
			m_panelState.SetToUIStateExtra("Self");
		}
		else
		{
			m_panelState.SetToUIStateExtra((p2 % 2 == 0) ? "White" : "Empty");
		}
		SetRanking(p1.Grade, p1.Star, p1.Score);
		if (p2 < 0)
		{
			if (!p3)
			{
				m_numState.SetToUIStateExtra("Num");
				m_txtNum.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_NotInRank);
			}
			else
			{
				m_numState.SetToUIStateExtra("selfnothing");
			}
			return;
		}
		switch (p2)
		{
		case 0:
			m_numState.SetToUIStateExtra("one");
			return;
		case 1:
			m_numState.SetToUIStateExtra("two");
			return;
		case 2:
			if (p2 == 2)
			{
				m_numState.SetToUIStateExtra("three");
			}
			return;
		}
		if (p2 < 0)
		{
			return;
		}
		if (!p3)
		{
			m_numState.SetToUIStateExtra("Num");
			m_txtNum.text = (p2 + 1).ToString();
			return;
		}
		m_numState.SetToUIStateExtra("NumSelf");
		if (p2 >= MaxIdx())
		{
			m_txtNumSelf.text = $"{MaxIdx()}+";
		}
		else
		{
			m_txtNumSelf.text = (p2 + 1).ToString();
		}
	}

	private void SetRanking(int p1, int p2, int p3)
	{
		ConfigDataPeakArenaDanInfo configDataPeakArenaDanInfo = ConfigDataLoader.Instance.GetConfigDataPeakArenaDanInfo(p1);
		if (configDataPeakArenaDanInfo != null)
		{
			PeakArenaUtils.AttachGradeIcon(p1, m_goRankRoot.transform, p3: true);
			m_txtRankingScore.text = p3.ToString();
			ShowStar(p2, configDataPeakArenaDanInfo.BaselineStar);
			if (configDataPeakArenaDanInfo.DanGroup >= PeakArenaUITask.TopDanRank)
			{
				m_rankState.SetToUIStateExtra("Peak");
			}
			else
			{
				m_rankState.SetToUIStateExtra("Normal");
			}
		}
	}

	public void ShowStar(int p1, int p2)
	{
		if (m_goStarRoot == null)
		{
			return;
		}
		for (int i = 0; i < m_goStarRoot.transform.childCount; i++)
		{
			Transform child = m_goStarRoot.transform.GetChild(i);
			if (i >= p2)
			{
				child.SetActiveSafely(p2: false);
				continue;
			}
			child.SetActiveSafely(p2: true);
			Transform child2 = child.GetChild(1);
			if (!(child2 == null))
			{
				child2.SetActiveSafely(p1 > i);
			}
		}
	}
}
