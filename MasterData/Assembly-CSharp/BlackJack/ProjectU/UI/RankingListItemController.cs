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

	public void ShowPlayerInfo(RankingListInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.RankingListType != RankingListType.RankingListType_GuildBattlePower)
		{
			RankingListPlayerInfo playerInfo = RankingListUIUtil.GetPlayerInfo(_1, ItemIndex);
			if (playerInfo != null && playerInfo.UserSummary != null)
			{
				ShowPlayerInfoImp(playerInfo.UserSummary, _1.RankingListType, playerInfo.Score, playerInfo.UserSummary.Name);
			}
		}
		else
		{
			GuildSimpleInfo guildInfo = RankingListUIUtil.GetGuildInfo(_1, ItemIndex);
			if (guildInfo != null && guildInfo.Chairman != null)
			{
				ShowPlayerInfoImp(guildInfo.Chairman, _1.RankingListType, guildInfo.Fight, guildInfo.GuildName);
			}
		}
	}

	public void ShowPlayerInfo(UserSummary _1, int _1, string _1)
	{
		ShowPlayerInfoImp(_1, RankingListType.RankingListType_None, _1, _1);
	}

	public virtual void ShowSelfInfo(RankingListType _1, RankingListInfo _1)
	{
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
		string text2 = "Self";
		if (_1 != null && _1.RankingListType == RankingListType.RankingListType_RiftAchievement)
		{
			text2 = "shizhijiSelf";
		}
		if (_1 != null && _1.RankingListType == RankingListType.RankingListType_RiftStar)
		{
			text2 = "shizhixiSelfStar";
		}
		TextState.SetToUIStateExtra(text2);
		Text resultTextSelf = ResultTextSelf;
		string text3 = (ReputationTextSelf.text = ((!flag) ? RankingListUIUtil.GetSelfScore(_1, m_curRankCharId).ToString() : _1.Score.ToString()));
		resultTextSelf.text = text3;
	}

	public virtual void ShowSelfInfo(RankingListType _1, int _1, int _1)
	{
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
		string text2 = "Self";
		if (_1 == RankingListType.RankingListType_RiftAchievement)
		{
			text2 = "shizhijiSelf";
		}
		if (_1 == RankingListType.RankingListType_RiftStar)
		{
			text2 = "shizhixiSelfStar";
		}
		TextState.SetToUIStateExtra(text2);
		Text resultTextSelf = ResultTextSelf;
		string text3 = (ReputationTextSelf.text = ((!flag) ? RankingListUIUtil.GetSelfScore(_1, m_curRankCharId).ToString() : _1.ToString()));
		resultTextSelf.text = text3;
	}

	protected virtual void ShowPlayerInfoImp(UserSummary _1, RankingListType _1, int _1, string _1)
	{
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
		string empty = string.Empty;
		string text2;
		switch (_1)
		{
		case RankingListType.RankingListType_RiftAchievement:
			text2 = "shizhiji";
			break;
		case RankingListType.RankingListType_RiftStar:
			text2 = "shizhixiStar";
			break;
		case RankingListType.RankingListType_ChampionChar:
		{
			text2 = "CombatEffectiveness";
			ConfigDataCharacterInfo configDataCharacterInfo2 = ConfigDataHelper.ConfigDataLoader.GetConfigDataCharacterInfo(_1.ChampionCharId);
			empty = ConfigDataUtils._0024KGb(StringTableId.StringTableId_FalseData);
			StrongCharNameText.text = ((configDataCharacterInfo2 != null) ? ConfigDataUtils._0024kGb(configDataCharacterInfo2.NameStrKey) : empty);
			break;
		}
		case RankingListType.RankingListType_SingleChar:
		{
			text2 = "CombatEffectiveness";
			ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataHelper.ConfigDataLoader.GetConfigDataCharacterInfo(m_curRankCharId);
			empty = ConfigDataUtils._0024KGb(StringTableId.StringTableId_FalseData);
			StrongCharNameText.text = ((configDataCharacterInfo != null) ? ConfigDataUtils._0024kGb(configDataCharacterInfo.NameStrKey) : empty);
			break;
		}
		default:
			text2 = "Normal";
			break;
		}
		TextState.SetToUIStateExtra(text2);
		Text resultText = ResultText;
		string text3 = (ReputationText.text = _1.ToString());
		resultText.text = text3;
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
