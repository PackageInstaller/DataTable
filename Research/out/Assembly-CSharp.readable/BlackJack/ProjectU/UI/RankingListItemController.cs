using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class RankingListItemController : ScrollItemBaseUIController
{
	public int m_curRankCharId;

	public Action<UIControllerBase> EventOnPlayerStrongCharClick;

	[AutoBind("./Item/SwitchState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController SwitchState;

	[AutoBind("./Item/NumState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController NumState;

	[AutoBind("./Item/NumState/Num", AutoBindAttribute.InitState.NotInit, false)]
	public Text NumText;

	[AutoBind("./Item/NumState/NumSelf", AutoBindAttribute.InitState.NotInit, false)]
	public Text NumSelfText;

	[AutoBind("./Item/CharImage/CharImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image CharImage;

	[AutoBind("./Item/CharImage/RarityImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image RarityImage;

	[AutoBind("./Item/CharImage/HeadFrameDummy", AutoBindAttribute.InitState.NotInit, false)]
	public Transform FrameImage;

	[AutoBind("./Item/CharImage/LevelImage/LevelText", AutoBindAttribute.InitState.NotInit, false)]
	public Text LevelText;

	[AutoBind("./Item/NameTextState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController NameTextState;

	[AutoBind("./Item/NameTextState/NameTextSelf", AutoBindAttribute.InitState.NotInit, false)]
	public Text NameTextSelf;

	[AutoBind("./Item/NameTextState/NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text NameText;

	[AutoBind("./Item/TextState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController TextState;

	[AutoBind("./Item/TextState/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text ResultText;

	[AutoBind("./Item/TextState/TextSelf", AutoBindAttribute.InitState.NotInit, false)]
	public Text ResultTextSelf;

	[AutoBind("./Item/TextState/ReputationValueTextSelf", AutoBindAttribute.InitState.NotInit, false)]
	public Text ReputationTextSelf;

	[AutoBind("./Item/TextState/ReputationValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text ReputationText;

	[AutoBind("./Item/TextState/NameImage/Text", AutoBindAttribute.InitState.NotInit, true)]
	public Text StrongCharNameText;

	[AutoBind("./Item/TextState/MagnifierButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx StrongCharBtn;

	[AutoBind("./Item/TextState/TextMagnifier", AutoBindAttribute.InitState.NotInit, true)]
	public Text MagnifierText;

	[AutoBind("./Item/NameTagDummy", AutoBindAttribute.InitState.NotInit, false)]
	public RectTransform m_nameTagDummy;

	private void Start()
	{
		StrongCharBtn.onClick.AddListener(OnStrongCharBtnClick);
	}

	protected void OnStrongCharBtnClick()
	{
		if (EventOnPlayerStrongCharClick != null)
		{
			EventOnPlayerStrongCharClick(this);
		}
	}

	public void ShowPlayerInfo(RankingListInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.RankingListType != RankingListType.RankingListType_GuildBattlePower)
		{
			RankingListPlayerInfo playerInfo = RankingListUIUtil.GetPlayerInfo(p1, ItemIndex);
			if (playerInfo != null && playerInfo.UserSummary != null)
			{
				ShowPlayerInfoImp(playerInfo.UserSummary, p1.RankingListType, playerInfo.Score, playerInfo.UserSummary.Name);
			}
		}
		else
		{
			GuildSimpleInfo guildInfo = RankingListUIUtil.GetGuildInfo(p1, ItemIndex);
			if (guildInfo != null && guildInfo.Chairman != null)
			{
				ShowPlayerInfoImp(guildInfo.Chairman, p1.RankingListType, guildInfo.Fight, guildInfo.GuildName);
			}
		}
	}

	public void ShowPlayerInfo(UserSummary p1, int p2, string p3)
	{
		ShowPlayerInfoImp(p1, RankingListType.RankingListType_None, p2, p3);
	}

	public virtual void ShowSelfInfo(RankingListType p1, RankingListInfo p2)
	{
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
		string p4 = "Self";
		if (p2 != null && p2.RankingListType == RankingListType.RankingListType_RiftAchievement)
		{
			p4 = "shizhijiSelf";
		}
		if (p2 != null && p2.RankingListType == RankingListType.RankingListType_RiftStar)
		{
			p4 = "shizhixiSelfStar";
		}
		TextState.SetToUIStateExtra(p4);
		Text resultTextSelf = ResultTextSelf;
		string text = (ReputationTextSelf.text = ((!flag) ? RankingListUIUtil.GetSelfScore(p1, m_curRankCharId).ToString() : p2.Score.ToString()));
		resultTextSelf.text = text;
	}

	public virtual void ShowSelfInfo(RankingListType p1, int p2, int p3)
	{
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
		string p5 = "Self";
		if (p1 == RankingListType.RankingListType_RiftAchievement)
		{
			p5 = "shizhijiSelf";
		}
		if (p1 == RankingListType.RankingListType_RiftStar)
		{
			p5 = "shizhixiSelfStar";
		}
		TextState.SetToUIStateExtra(p5);
		Text resultTextSelf = ResultTextSelf;
		string text = (ReputationTextSelf.text = ((!flag) ? RankingListUIUtil.GetSelfScore(p1, m_curRankCharId).ToString() : p3.ToString()));
		resultTextSelf.text = text;
	}

	protected virtual void ShowPlayerInfoImp(UserSummary p1, RankingListType p2, int p3, string p4)
	{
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
		string empty = string.Empty;
		string p6;
		switch (p2)
		{
		case RankingListType.RankingListType_RiftAchievement:
			p6 = "shizhiji";
			break;
		case RankingListType.RankingListType_RiftStar:
			p6 = "shizhixiStar";
			break;
		case RankingListType.RankingListType_ChampionChar:
		{
			p6 = "CombatEffectiveness";
			ConfigDataCharacterInfo configDataCharacterInfo2 = ConfigDataHelper.ConfigDataLoader.GetConfigDataCharacterInfo(p1.ChampionCharId);
			empty = ConfigDataUtils._0024thb(StringTableId.StringTableId_FalseData);
			StrongCharNameText.text = ((configDataCharacterInfo2 != null) ? ConfigDataUtils._0024Shb(configDataCharacterInfo2.NameStrKey) : empty);
			break;
		}
		case RankingListType.RankingListType_SingleChar:
		{
			p6 = "CombatEffectiveness";
			ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataHelper.ConfigDataLoader.GetConfigDataCharacterInfo(m_curRankCharId);
			empty = ConfigDataUtils._0024thb(StringTableId.StringTableId_FalseData);
			StrongCharNameText.text = ((configDataCharacterInfo != null) ? ConfigDataUtils._0024Shb(configDataCharacterInfo.NameStrKey) : empty);
			break;
		}
		default:
			p6 = "Normal";
			break;
		}
		TextState.SetToUIStateExtra(p6);
		Text resultText = ResultText;
		string text = (ReputationText.text = p3.ToString());
		resultText.text = text;
		MagnifierText.SetTextSafely(ResultText.text);
	}

	protected void ShowCGTween()
	{
		TweenMain[] components = transform.GetComponents<TweenMain>();
		if (components != null && components.Length >= 1)
		{
			TweenMain[] array = components;
			foreach (TweenMain obj in array)
			{
				obj.ResetToBeginning();
				obj.Play();
			}
		}
	}
}
