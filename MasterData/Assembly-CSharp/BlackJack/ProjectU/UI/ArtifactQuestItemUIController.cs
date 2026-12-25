using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class ArtifactQuestItemUIController : UIControllerBase
{
	[AutoBind("./RewardButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_rewardButton;

	[AutoBind("./Image", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_image;

	[AutoBind("./IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_iconImage;

	[AutoBind("./Text1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_descText;

	[AutoBind("./ConfirmButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_confirmButton;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelState;

	[AutoBind("./Square/Item", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_item;

	[AutoBind("./Square/Item2", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_item2;

	public ConfigDataCharacterAchievementInfo AchievementInfoConf { get; private set; }

	public LBStaticActorProcessingAchievement ActorProcessingAchievement { get; private set; }

	public bool IsFirst { get; private set; }

	public event Action<LBStaticActorProcessingAchievement> EventOnItemClick;

	public event Action<LBStaticActorProcessingAchievement> EventOnReward;

	public void ShowItem(ConfigDataCharacterAchievementInfo p1, LBStaticActorProcessingAchievement p2, bool p3)
	{
		AchievementInfoConf = p1;
		ActorProcessingAchievement = p2;
		IsFirst = p3;
		ShowInternalItem();
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_confirmButton.onClick.AddListener(OnGotoCb);
		m_rewardButton.onClick.AddListener(OnRewardCb);
	}

	private void ShowInternalItem()
	{
		m_descText.text = ConfigDataUtils._0024Shb(AchievementInfoConf.AchieveDescStrKey);
		m_confirmButton.SetActiveSafely(p2: false);
		m_rewardButton.SetActiveSafely(p2: false);
		bool p = false;
		bool p2;
		if (ActorProcessingAchievement == null)
		{
			m_panelState.SetToUIStateExtra("Gray", p2: true);
			p2 = false;
		}
		else
		{
			m_panelState.SetToUIStateExtra("Normal", p2: true);
			CharacterAchievementCompleteType completeType = ActorProcessingAchievement._0024ELd().CompleteType;
			bool p3 = true;
			if (ActorProcessingAchievement._0024GLd())
			{
				p3 = false;
			}
			else if (ActorProcessingAchievement._0024ELd().GoToFunction == GameFunctionType.GameFunctionType_None && completeType != CharacterAchievementCompleteType.CharacterAchievementCompleteType_DivineWeaponBattlerComplete && completeType != CharacterAchievementCompleteType.CharacterAchievementCompleteType_DivineWeaponDialogComplete)
			{
				p3 = false;
			}
			m_confirmButton.SetActiveSafely(p3);
			bool p4 = ActorProcessingAchievement._0024ELd().DropReward != 0 && ActorProcessingAchievement._0024GLd() && !ActorProcessingAchievement._0024hLd();
			m_rewardButton.SetActiveSafely(p4);
			p2 = true;
			p = ActorProcessingAchievement._0024GLd();
		}
		m_item.SetActiveSafely(!IsFirst);
		m_item2.SetActiveSafely(IsFirst);
		CommonUIStateController p5 = (IsFirst ? m_item2 : m_item);
		SetItemState(p5, p2, p);
	}

	private void SetItemState(CommonUIStateController p1, bool p2, bool p3)
	{
		if (!p2)
		{
			p1.SetToUIStateExtra("Gray");
		}
		else
		{
			p1.SetToUIStateExtra(p3 ? "Normal" : "Light");
		}
	}

	private void OnGotoCb()
	{
		if (EventOnItemClick != null)
		{
			EventOnItemClick(ActorProcessingAchievement);
		}
	}

	private void OnRewardCb()
	{
		if (EventOnReward != null)
		{
			EventOnReward(ActorProcessingAchievement);
		}
	}
}
