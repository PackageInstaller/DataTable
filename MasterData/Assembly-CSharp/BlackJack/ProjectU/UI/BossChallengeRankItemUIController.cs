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

	public override void ShowSelfInfo(RankingListType _1, RankingListInfo _1)
	{
		m_userInfo = GameStaticVar.gamePlayer._0024OSD();
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return;
		}
		ShowCGTween();
		UIUtility.SetPlayerHead(RankingListUIUtil.GetBottomSummaryInfo(_1), CharImage, RarityImage, FrameImage, _1: false);
		LevelText.text = projectUPlayerContext.GamePlayer._0024VdD().ToString();
		NameTextState.SetToUIStateExtra("Self");
		NameTextSelf.text = RankingListUIUtil.GetBottomName(_1);
		RankingListUIUtil.SetBottomNameplate(_1, m_nameTagDummy);
		SwitchState.SetToUIStateExtra("Self");
		bool flag = RankingListUIUtil.IsMeInRank(_1);
		string text = ((!flag) ? "selfnothing" : "NumSelf");
		if (flag)
		{
			if (_1.CurrRank == 1)
			{
				text = "one";
			}
			if (_1.CurrRank == 2)
			{
				text = "two";
			}
			if (_1.CurrRank == 3)
			{
				text = "three";
			}
		}
		NumState.SetToUIStateExtra(text);
		NumSelfText.text = ((!flag) ? string.Empty : _1.CurrRank.ToString());
		int num = (flag ? SwitchScoreToDifficulty(_1.Score) : 0);
		int num2 = (flag ? SwitchScoreToRoundCount(_1.Score) : 0);
		m_difficultyText.text = GetDifficultyStr(_1, num, flag);
		m_roundText.text = string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_MoziEndTurn), flag ? num2.ToString() : "-");
	}

	public override void ShowSelfInfo(RankingListType _1, int _1, int _1)
	{
		m_userInfo = GameStaticVar.gamePlayer._0024OSD();
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return;
		}
		ShowCGTween();
		UIUtility.SetPlayerHead(RankingListUIUtil.GetBottomSummaryInfo(_1), CharImage, RarityImage, FrameImage, _1: false);
		LevelText.text = projectUPlayerContext.GamePlayer._0024VdD().ToString();
		NameTextState.SetToUIStateExtra("Self");
		NameTextSelf.text = RankingListUIUtil.GetBottomName(_1);
		RankingListUIUtil.SetBottomNameplate(_1, m_nameTagDummy);
		SwitchState.SetToUIStateExtra("Self");
		bool flag = _1 > 0;
		string text = ((!flag) ? "selfnothing" : "NumSelf");
		if (flag)
		{
			if (_1 == 1)
			{
				text = "one";
			}
			if (_1 == 2)
			{
				text = "two";
			}
			if (_1 == 3)
			{
				text = "three";
			}
		}
		NumState.SetToUIStateExtra(text);
		NumSelfText.text = ((!flag) ? string.Empty : _1.ToString());
		int num = (flag ? SwitchScoreToDifficulty(_1) : 0);
		int num2 = (flag ? SwitchScoreToRoundCount(_1) : 0);
		m_difficultyText.text = GetDifficultyStr(_1, num, flag);
		m_roundText.text = string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_MoziEndTurn), flag ? num2.ToString() : "-");
	}

	protected override void ShowPlayerInfoImp(UserSummary _1, RankingListType _1, int _1, string _1)
	{
		m_userInfo = _1;
		ShowCGTween();
		SwitchState.SetToUIStateExtra((ItemIndex % 2 == 0) ? "White" : "Empty");
		string text;
		if (ItemIndex != 0)
		{
			if (ItemIndex == 1)
			{
				text = "two";
			}
			else
			{
				text = ((ItemIndex == 2) ? "three" : "Num");
			}
		}
		else
		{
			text = "one";
		}
		NumState.SetToUIStateExtra(text);
		NumText.text = (ItemIndex + 1).ToString();
		UIUtility.SetPlayerHead(_1, CharImage, RarityImage, FrameImage, _1: false);
		LevelText.text = _1.Level.ToString();
		NameTextState.SetToUIStateExtra("Normal");
		NameText.text = _1;
		UIUtility.SetPlayerNameplate(m_nameTagDummy, _1.EquipTitleId);
		int num = SwitchScoreToDifficulty(_1);
		int num2 = SwitchScoreToRoundCount(_1);
		m_difficultyText.text = GetDifficultyStr(_1, num);
		m_roundText.text = string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_MoziEndTurn), num2.ToString());
	}

	private void OnSquadDetailButtonClick()
	{
		if (EventOnSquadDetailButtonClick != null)
		{
			EventOnSquadDetailButtonClick(m_userInfo);
		}
	}

	private int SwitchScoreToDifficulty(int _1)
	{
		if (m_scoreInfo == null || m_scoreInfo.Score != _1)
		{
			m_scoreInfo = BossChallengeExResultScoreInfo._0024Ifb(_1);
		}
		return m_scoreInfo.Difficulty;
	}

	private int SwitchScoreToRoundCount(int _1)
	{
		if (m_scoreInfo == null || m_scoreInfo.Score != _1)
		{
			m_scoreInfo = BossChallengeExResultScoreInfo._0024Ifb(_1);
		}
		return m_scoreInfo.RoundCount;
	}

	private string GetDifficultyStr(RankingListType _1, int _1, bool _1 = true)
	{
		if (_1 == RankingListType.RankingListType_BossChallengeExTotalScore)
		{
			return string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_XuanYuanSwordDifficulty), _1 ? _1.ToString() : "-");
		}
		return string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_FaBaoRankTip1), _1);
	}
}
