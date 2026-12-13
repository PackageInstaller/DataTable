using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BotGameMyBonusUIController : UIControllerBase
{
	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_blackBGButton;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_mainStateCtrl;

	[AutoBind("./Detail", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_timeStateCtrl;

	[AutoBind("./Detail/TitleGroup/NumText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_maxDmgText;

	[AutoBind("./Detail/DetailButton", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_detailButton;

	[AutoBind("./Detail/PaiMingGroup/NumState", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_rankState;

	[AutoBind("./Detail/PaiMingGroup/NumState/Num", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_rankNum;

	[AutoBind("./Detail/YuQiGroup/NumText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_bonusText;

	[AutoBind("./Detail/ButtonL", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_leftButton;

	[AutoBind("./Detail/ButtonR", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_rightButton;

	[AutoBind("./Detail/LeftGroup/CharHeadState/CharImage", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_charImg;

	[AutoBind("./Detail/LeftGroup/CharHeadState/RarityImage", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_rarityImage;

	[AutoBind("./Detail/LeftGroup/CharHeadState/HeadFrameDummy", AutoBindAttribute.InitState.NotInit, false)]
	private Transform m_frameImage;

	[AutoBind("./Detail/LeftGroup/LevelImage/LevelText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_charLevelText;

	[AutoBind("./Detail/LeftGroup/NameText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_charNameText;

	[AutoBind("./Detail/LeftGroup/NameTagDunmmy", AutoBindAttribute.InitState.NotInit, false)]
	private Transform m_nameTagDummy;

	[AutoBind("./Detail/LeftGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_bonusNumText;

	[AutoBind("./Detail/GuiZeButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_betRuleBtn;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}

	public UIProcess CreateUIProcess(bool _1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_mainStateCtrl, _1 ? "Show" : "Close");
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, uIPlayingEffectInfo);
	}

	public void UpdateView(BotGameGSEntryInfo _1, BotGamePreviewBotItemInfo _1, UserSummary _1)
	{
		DateTime dateTime = _1._0024ufb();
		if (GameStaticVar.gamePlayer._0024NTd() > dateTime)
		{
			m_timeStateCtrl.SetToUIStateExtra("HuiGu");
		}
		else
		{
			m_timeStateCtrl.SetToUIStateExtra("BiSai");
		}
		m_bonusNumText.SetTextSafely(_1.BeBotPoints);
		m_charNameText.SetTextSafely(_1.Name);
		UIUtility.SetPlayerHead(_1, m_charImg, m_rarityImage, m_frameImage, _1: false);
		UIUtility.SetPlayerNameplate(m_nameTagDummy, _1.EquipTitleId);
		m_charLevelText.SetTextSafely(_1.Level);
		m_maxDmgText.SetTextSafely(SoulAbyssUtility.GetFormatDamageNum(_1.Score));
		UpdateRank(_1.Rank);
		m_bonusText.SetTextSafely(_1.GetBotBonus);
	}

	public void HideLRButton()
	{
		m_leftButton.SetActiveSafely(_1: false);
		m_rightButton.SetActiveSafely(_1: false);
	}

	private void UpdateRank(int _1)
	{
		switch (_1)
		{
		case 1:
			m_rankState.SetToUIStateExtra("one");
			return;
		case 2:
			m_rankState.SetToUIStateExtra("two");
			return;
		case 3:
			m_rankState.SetToUIStateExtra("three");
			return;
		}
		if (_1 <= 0 || _1 == int.MaxValue)
		{
			m_rankState.SetToUIStateExtra("selfnothing");
			return;
		}
		m_rankState.SetToUIStateExtra("Num");
		m_rankNum.SetTextSafely(_1);
	}
}
