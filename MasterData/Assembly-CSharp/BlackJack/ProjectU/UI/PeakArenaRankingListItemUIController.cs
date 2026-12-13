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

	public void SetPlayer(PeakArenaRankListUserSummary _1, int _1, bool _1 = false)
	{
		Text playerNameText = m_playerNameText;
		string text = (m_playerNameTextSelf.text = _1.UserSummary.Name);
		playerNameText.text = text;
		UIUtility.SetPlayerNameplate(m_nameTagDummy, _1.UserSummary.EquipTitleId);
		UIUtility.SetPlayerHeadIcon(_1.UserSummary, m_playerIconImage, m_playerRarityImage, m_playerHeadFrameTransform);
		m_playerLevelText.text = _1.UserSummary.Level.ToString();
		if (_1)
		{
			m_panelState.SetToUIStateExtra("Self");
		}
		else
		{
			m_panelState.SetToUIStateExtra((_1 % 2 == 0) ? "White" : "Empty");
		}
		SetRanking(_1.Grade, _1.Star, _1.Score);
		if (_1 < 0)
		{
			if (!_1)
			{
				m_numState.SetToUIStateExtra("Num");
				m_txtNum.text = ConfigDataUtils._0024nGb(StringTableId.StringTableId_NotInRank);
			}
			else
			{
				m_numState.SetToUIStateExtra("selfnothing");
			}
			return;
		}
		switch (_1)
		{
		case 0:
			m_numState.SetToUIStateExtra("one");
			return;
		case 1:
			m_numState.SetToUIStateExtra("two");
			return;
		case 2:
			if (_1 == 2)
			{
				m_numState.SetToUIStateExtra("three");
			}
			return;
		}
		if (_1 < 0)
		{
			return;
		}
		if (!_1)
		{
			m_numState.SetToUIStateExtra("Num");
			m_txtNum.text = (_1 + 1).ToString();
			return;
		}
		m_numState.SetToUIStateExtra("NumSelf");
		if (_1 >= MaxIdx())
		{
			m_txtNumSelf.text = $"{MaxIdx()}+";
		}
		else
		{
			m_txtNumSelf.text = (_1 + 1).ToString();
		}
	}

	private void SetRanking(int _1, int _1, int _1)
	{
		ConfigDataPeakArenaDanInfo configDataPeakArenaDanInfo = ConfigDataLoader.Instance.GetConfigDataPeakArenaDanInfo(_1);
		if (configDataPeakArenaDanInfo != null)
		{
			PeakArenaUtils.AttachGradeIcon(_1, m_goRankRoot.transform, _1: true);
			m_txtRankingScore.text = _1.ToString();
			ShowStar(_1, configDataPeakArenaDanInfo.BaselineStar);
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

	public void ShowStar(int _1, int _1)
	{
		if (m_goStarRoot == null)
		{
			return;
		}
		for (int i = 0; i < m_goStarRoot.transform.childCount; i++)
		{
			Transform child = m_goStarRoot.transform.GetChild(i);
			if (i >= _1)
			{
				child.SetActiveSafely(_1: false);
				continue;
			}
			child.SetActiveSafely(_1: true);
			Transform child2 = child.GetChild(1);
			if (!(child2 == null))
			{
				child2.SetActiveSafely(_1 > i);
			}
		}
	}
}
