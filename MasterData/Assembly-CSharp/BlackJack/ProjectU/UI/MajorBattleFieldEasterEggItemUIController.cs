using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class MajorBattleFieldEasterEggItemUIController : UIControllerBase
{
	private Action m_claimAction;

	[AutoBind("./Item/Tittle/TittleText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_title;

	[AutoBind("./Item/Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_content;

	[AutoBind("./Item", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_itemState;

	[AutoBind("./Item/GrayGroup/TittleText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_lockTitleText;

	[AutoBind("./Item/GrayGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_condition;

	[AutoBind("./Item/Tittle/Button", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_claim;

	[AutoBind("./Item/Tittle/Button", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_claimState;

	[AutoBind("./Item/Tittle/Bubble", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_rewardState;

	[AutoBind("./Item/Tittle/Bubble/Icon", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_rewardIcon;

	[AutoBind("./Item/Tittle/Bubble/Count", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_rewardCount;

	private Action m_watchAction;

	[AutoBind("./TopGroup", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_stageState;

	[AutoBind("./TopGroup/Text_UNLock", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_stageTitle;

	[AutoBind("./TopGroup/Text_Lock", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_stageLock;

	[AutoBind("./TopGroup/Button", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_watch;

	[AutoBind("./TopGroup/Bubble", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_stageReward;

	[AutoBind("./TopGroup/Bubble/Icon", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_stageRewardIcon;

	[AutoBind("./TopGroup/Bubble/Count", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_stageRewardCount;

	public void Refresh(MajorBattleFieldEasterEggUIController.ItemViewData p1)
	{
		m_title.SetTextSafely(p1.Info.Title);
		m_lockTitleText.SetTextSafely(p1.Info.Title);
		m_content.SetTextSafely(p1.Info.Content);
		m_itemState.SetToUIStateExtra(p1.Unlocked ? "Normal" : "Gray");
		m_condition.SetTextSafely(p1.Info.LockContent);
		m_claimState.SetToUIStateExtra((p1.Unlocked && !p1.Claimed) ? "Normal" : "Gray");
		m_claim.interactable = p1.Unlocked && !p1.Claimed;
		m_rewardState.SetToUIStateExtra((p1.Unlocked && !p1.Claimed && p1.AnecdoteReward != null) ? "Normal" : "Empty");
		RefreshReward(m_rewardIcon, m_rewardCount, p1.AnecdoteReward);
		m_claimAction = p1.Claim;
		m_stageState.SetToUIStateExtra(p1.Unlocked ? "UnLock" : "Lock");
		m_stageState.SetActiveSafely(p1.Performance != null);
		m_stageTitle.SetTextSafely((p1.Performance == null) ? string.Empty : p1.Performance.Title);
		m_stageLock.SetTextSafely((p1.Performance == null) ? string.Empty : p1.Performance.UnlockContent);
		m_stageReward.SetActiveSafely(p1.Unlocked && !p1.StageClaimed && p1.PerformanceReward != null);
		RefreshReward(m_stageRewardIcon, m_stageRewardCount, p1.PerformanceReward);
		m_watchAction = p1.Watch;
	}

	private static void RefreshReward(Image p1, Text p2, ItemInfo p3)
	{
		p1.sprite = ((p3 == null) ? null : AssetUtility.GetSprite(UIUtility.GetItemIcon(p3.ItemId, p3.ItemType)));
		p2.SetTextSafely((p3 != null && p3.Count > 0) ? p3.Count.ToString() : string.Empty);
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		SetButtonClickListener("m_claim", (UIControllerBase p1) =>
		{
			m_claimAction?.Invoke();
		});
		SetButtonClickListener("m_watch", (UIControllerBase p1) =>
		{
			m_watchAction?.Invoke();
		});
	}
}
