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

	public void ShowItem(ConfigDataCharacterAchievementInfo _1, LBStaticActorProcessingAchievement _1, bool _1)
	{
		AchievementInfoConf = _1;
		ActorProcessingAchievement = _1;
		IsFirst = _1;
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
		m_descText.text = ConfigDataUtils._0024kGb(AchievementInfoConf.AchieveDescStrKey);
		m_confirmButton.SetActiveSafely(_1: false);
		m_rewardButton.SetActiveSafely(_1: false);
		bool flag = false;
		bool flag2;
		if (ActorProcessingAchievement == null)
		{
			m_panelState.SetToUIStateExtra("Gray", true);
			flag2 = false;
		}
		else
		{
			m_panelState.SetToUIStateExtra("Normal", true);
			CharacterAchievementCompleteType completeType = ActorProcessingAchievement._0024agd().CompleteType;
			bool flag3 = true;
			if (ActorProcessingAchievement._0024cgd())
			{
				flag3 = false;
			}
			else if (ActorProcessingAchievement._0024agd().GoToFunction == GameFunctionType.GameFunctionType_None && completeType != CharacterAchievementCompleteType.CharacterAchievementCompleteType_DivineWeaponBattlerComplete && completeType != CharacterAchievementCompleteType.CharacterAchievementCompleteType_DivineWeaponDialogComplete)
			{
				flag3 = false;
			}
			m_confirmButton.SetActiveSafely(flag3);
			bool flag4 = ActorProcessingAchievement._0024agd().DropReward != 0 && ActorProcessingAchievement._0024cgd() && !ActorProcessingAchievement._0024Cgd();
			m_rewardButton.SetActiveSafely(flag4);
			flag2 = true;
			flag = ActorProcessingAchievement._0024cgd();
		}
		m_item.SetActiveSafely(!IsFirst);
		m_item2.SetActiveSafely(IsFirst);
		CommonUIStateController commonUIStateController = (IsFirst ? m_item2 : m_item);
		SetItemState(commonUIStateController, flag2, flag);
	}

	private void SetItemState(CommonUIStateController _1, bool _1, bool _1)
	{
		if (!_1)
		{
			_1.SetToUIStateExtra("Gray");
		}
		else
		{
			_1.SetToUIStateExtra(_1 ? "Normal" : "Light");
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
