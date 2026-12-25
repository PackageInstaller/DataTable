using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BossChallengeRankItemUIController : RankingListItemController
{
	private UserSummary m_userInfo;

	private BossChallengeExResultScoreInfo m_scoreInfo;

	[AutoBind("./Item/RankItemGroup/LevelValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_difficultyText;

	[AutoBind("./Item/RankItemGroup/RankValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_roundText;

	[AutoBind("./Item/DetailButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_squadDetailButton;

	public event Action<UserSummary> EventOnSquadDetailButtonClick;

	public void Init()
	{
		m_squadDetailButton.OnClick.AddListener(OnSquadDetailButtonClick);
	}

	public override void ShowSelfInfo(RankingListType p1, RankingListInfo p2)
	{
		m_userInfo = GameStaticVar.gamePlayer._0024izD();
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return;
		}
		ShowCGTween();
		UIUtility.SetPlayerHead(RankingListUIUtil.GetBottomSummaryInfo(p1), CharImage, RarityImage, FrameImage, p5: false);
		LevelText.text = projectUPlayerContext.GamePlayer._0024wjD().ToString();
		NameTextState.SetToUIStateExtra("Self");
		NameTextSelf.text = RankingListUIUtil.GetBottomName(p1);
		RankingListUIUtil.SetBottomNameplate(p1, m_nameTagDummy);
		SwitchState.SetToUIStateExtra("Self");
		bool flag = RankingListUIUtil.IsMeInRank(p2);
		string p3 = ((!flag) ? "selfnothing" : "NumSelf");
		if (flag)
		{
			if (p2.CurrRank == 1)
			{
				p3 = "one";
			}
			if (p2.CurrRank == 2)
			{
				p3 = "two";
			}
			if (p2.CurrRank == 3)
			{
				p3 = "three";
			}
		}
		NumState.SetToUIStateExtra(p3);
		NumSelfText.text = ((!flag) ? string.Empty : p2.CurrRank.ToString());
		int p4 = (flag ? SwitchScoreToDifficulty(p2.Score) : 0);
		int num = (flag ? SwitchScoreToRoundCount(p2.Score) : 0);
		m_difficultyText.text = GetDifficultyStr(p1, p4, flag);
		m_roundText.text = string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_MoziEndTurn), flag ? num.ToString() : "-");
	}

	public override void ShowSelfInfo(RankingListType p1, int p2, int p3)
	{
		m_userInfo = GameStaticVar.gamePlayer._0024izD();
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return;
		}
		ShowCGTween();
		UIUtility.SetPlayerHead(RankingListUIUtil.GetBottomSummaryInfo(p1), CharImage, RarityImage, FrameImage, p5: false);
		LevelText.text = projectUPlayerContext.GamePlayer._0024wjD().ToString();
		NameTextState.SetToUIStateExtra("Self");
		NameTextSelf.text = RankingListUIUtil.GetBottomName(p1);
		RankingListUIUtil.SetBottomNameplate(p1, m_nameTagDummy);
		SwitchState.SetToUIStateExtra("Self");
		bool flag = p2 > 0;
		string p4 = ((!flag) ? "selfnothing" : "NumSelf");
		if (flag)
		{
			if (p2 == 1)
			{
				p4 = "one";
			}
			if (p2 == 2)
			{
				p4 = "two";
			}
			if (p2 == 3)
			{
				p4 = "three";
			}
		}
		NumState.SetToUIStateExtra(p4);
		NumSelfText.text = ((!flag) ? string.Empty : p2.ToString());
		int p5 = (flag ? SwitchScoreToDifficulty(p3) : 0);
		int num = (flag ? SwitchScoreToRoundCount(p3) : 0);
		m_difficultyText.text = GetDifficultyStr(p1, p5, flag);
		m_roundText.text = string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_MoziEndTurn), flag ? num.ToString() : "-");
	}

	protected override void ShowPlayerInfoImp(UserSummary p1, RankingListType p2, int p3, string p4)
	{
		m_userInfo = p1;
		ShowCGTween();
		SwitchState.SetToUIStateExtra((ItemIndex % 2 == 0) ? "White" : "Empty");
		string p5;
		if (ItemIndex != 0)
		{
			if (ItemIndex == 1)
			{
				p5 = "two";
			}
			else
			{
				p5 = ((ItemIndex == 2) ? "three" : "Num");
			}
		}
		else
		{
			p5 = "one";
		}
		NumState.SetToUIStateExtra(p5);
		NumText.text = (ItemIndex + 1).ToString();
		UIUtility.SetPlayerHead(p1, CharImage, RarityImage, FrameImage, p5: false);
		LevelText.text = p1.Level.ToString();
		NameTextState.SetToUIStateExtra("Normal");
		NameText.text = p4;
		UIUtility.SetPlayerNameplate(m_nameTagDummy, p1.EquipTitleId);
		int p6 = SwitchScoreToDifficulty(p3);
		int num = SwitchScoreToRoundCount(p3);
		m_difficultyText.text = GetDifficultyStr(p2, p6);
		m_roundText.text = string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_MoziEndTurn), num.ToString());
	}

	private void OnSquadDetailButtonClick()
	{
		if (EventOnSquadDetailButtonClick != null)
		{
			EventOnSquadDetailButtonClick(m_userInfo);
		}
	}

	private int SwitchScoreToDifficulty(int p1)
	{
		if (m_scoreInfo == null || m_scoreInfo.Score != p1)
		{
			m_scoreInfo = BossChallengeExResultScoreInfo._0024qFb(p1);
		}
		return m_scoreInfo.Difficulty;
	}

	private int SwitchScoreToRoundCount(int p1)
	{
		if (m_scoreInfo == null || m_scoreInfo.Score != p1)
		{
			m_scoreInfo = BossChallengeExResultScoreInfo._0024qFb(p1);
		}
		return m_scoreInfo.RoundCount;
	}

	private string GetDifficultyStr(RankingListType p1, int p2, bool p3 = true)
	{
		if (p1 == RankingListType.RankingListType_BossChallengeExTotalScore)
		{
			return string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_XuanYuanSwordDifficulty), p3 ? p2.ToString() : "-");
		}
		return string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_FaBaoRankTip1), p2);
	}
}
