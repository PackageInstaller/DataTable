using System;
using System.Text;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BotGameMainEntry4PrepareStageUIController : UIControllerBase
{
	public Action ActionOnBackBtnClick;

	public Action ActionOnJoinMatchBtnClick;

	public Action ActionOnJoinBettingBtnClick;

	public Action ActionOnBossPreviewBtnClick;

	public Action ActionOnRewardPreviewBtnClick;

	public Action ActionOnStageEnd;

	private int m_switchState;

	private StringBuilder m_strBuilder = new StringBuilder();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainState;

	[AutoBind("./BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backBtn;

	[AutoBind("./RewardButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_rewardBtn;

	[AutoBind("./RewardButton/LockTag", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_betHint;

	[AutoBind("./CanZhanButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_joinMatchBtn;

	[AutoBind("./XiaZhuButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_joinBettingBtn;

	[AutoBind("./XiaZhuButton/LockTag", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_leftTimeHint;

	[AutoBind("./XiaZhuButton/LockTag/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_leftTimeTxt;

	[AutoBind("./CanZhanButton/LockTag", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_battleStartTip;

	[AutoBind("./BossInfo", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_bossInfoBtn;

	[AutoBind("./BossInfo/NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_bossName;

	[AutoBind("./BossInfo/Sign", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_bossProperty;

	[AutoBind("./PanelTitle/Bg1/TitleText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_timeText;

	[AutoBind("./PanelTitle/ExplainButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_explainBtn;

	[AutoBind("./SpecialRewardButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_specialRewardBtn;

	[AutoBind("./LogGroup", AutoBindAttribute.InitState.Inactive, true)]
	public GameObject m_gameModeTagObj;

	[AutoBind("./LogGroup/ExplainButton", AutoBindAttribute.InitState.NotInit, true)]
	public ButtonEx m_oldWorldInfoBtn;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_backBtn.AddClickListener(() =>
		{
			ActionOnBackBtnClick?.Invoke();
		});
		m_joinMatchBtn.AddClickListener(() =>
		{
			ActionOnJoinMatchBtnClick?.Invoke();
		});
		m_joinBettingBtn.AddClickListener(() =>
		{
			ActionOnJoinBettingBtnClick?.Invoke();
		});
		m_rewardBtn.AddClickListener(() =>
		{
			ActionOnRewardPreviewBtnClick?.Invoke();
		});
		m_bossInfoBtn.AddClickListener(() =>
		{
			ActionOnBossPreviewBtnClick?.Invoke();
		});
		m_explainBtn.AddClickListener(OnExplainBtnClick);
	}

	public void ShowUI(int p1)
	{
		ConfigDataBotGameEntryInfo configDataBotGameEntryInfo = ConfigDataLoader.Instance.GetConfigDataBotGameEntryInfo(p1);
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(configDataBotGameEntryInfo.BossId);
		m_bossName.SetTextSafely(configDataCharacterInfo.Name);
		ConfigDataActorSignInfo configDataActorSignInfo = ConfigDataLoader.Instance.GetConfigDataActorSignInfo((int)configDataCharacterInfo.ActorSign);
		m_bossProperty.SetSpriteSafely(AssetUtility.GetSprite(configDataActorSignInfo?.NormalSignIconPath));
		DateTime dateTime = GameStaticVar.gamePlayer._0024WlD()._0024ZFb();
		DateTime currServerTime = GameStaticVar.playerContext.GetCurrServerTime();
		m_battleStartTip.SetActiveSafely(dateTime < currServerTime.AddDays(3.0) && dateTime > currServerTime);
		m_mainState.SetToUIStateExtra("Show");
		m_betHint.SetActiveSafely(BotGameUtility.GetMyBotUserInfos().Count <= 0);
		RefreshGameModeTag(p1);
	}

	public void CloseUI(Action p1 = null)
	{
		m_mainState.SetToUIStateExtra("Close", p2: false, p3: true, (bool flag) =>
		{
			if (flag)
			{
				p1?.Invoke();
			}
		});
	}

	public void UpdateTime()
	{
		DateTime dateTime = GameStaticVar.gamePlayer._0024WlD()._0024ZFb();
		DateTime currServerTime = GameStaticVar.playerContext.GetCurrServerTime();
		if (dateTime > currServerTime)
		{
			m_strBuilder.Clear();
			m_timeText.SetTextSafely(UIUtility.TimeSpanToString(dateTime - currServerTime, p2: false, m_strBuilder));
			m_leftTimeHint.SetActiveSafely(p2: true);
			m_strBuilder.Clear();
			m_strBuilder.Append(StringTableId.StringTableId_Common_Remain.GetString());
			m_strBuilder.Remove(m_strBuilder.Length - 1, 1);
			UIUtility.TimeSpanToString6(dateTime - currServerTime, "", m_strBuilder);
			m_leftTimeTxt.SetTextSafely(m_strBuilder.ToString());
			m_switchState = -1;
		}
		else
		{
			m_timeText.SetTextSafely(ConfigDataUtils._0024thb(StringTableId.StringTableId_GuildBattleStageEndTip));
			m_leftTimeHint.SetActiveSafely(p2: false);
			if (m_switchState < 0)
			{
				m_switchState++;
				ActionOnStageEnd?.Invoke();
			}
		}
	}

	private void OnExplainBtnClick()
	{
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_BotGame_PrepareStage);
	}

	private void RefreshGameModeTag(int p1)
	{
		bool p2 = BotGameUtility.IsOldWorldMode(p1);
		m_gameModeTagObj.SetActiveSafely(p2);
	}
}
