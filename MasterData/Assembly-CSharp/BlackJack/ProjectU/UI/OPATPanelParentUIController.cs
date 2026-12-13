using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class OPATPanelParentUIController : MonoBehaviour
{
	private Dictionary<OperationalActivityType, OPATPanelConfig> m_panelConfig;

	public event Action<ILBOperationalActivityBase, ActivityParam> EventPanelItemClickCb;

	private void Awake()
	{
		AddConfigInfo(OperationalActivityType.OperationalActivityType_Survey, typeof(OPATPanelQuestionUIController));
		AddConfigInfo(OperationalActivityType.OperationalActivityType_AccumulateDaysLogin, typeof(OPATPanelSevenDayUIController));
		AddConfigInfo(OperationalActivityType.OperationalActivityType_PlayerLevelUp, typeof(OPATPanelLiLianUIController));
		AddConfigInfo(OperationalActivityType.OperationalActivityType_RechargeRebates, typeof(OPATPanelRechageRebateUIController));
		AddConfigInfo(OperationalActivityType.OperationalActivityType_WeChatOfficialAccountsFollow, typeof(OPATPanelWatchUIController));
		AddConfigInfo(OperationalActivityType.OperationalActivityType_FateTurntableActivity, typeof(OPATPanelTurnTableUIController));
		AddConfigInfo(OperationalActivityType.OperationalActivityType_AppointmenteActivity, typeof(OPATPanelAppointUIController));
		AddConfigInfo(OperationalActivityType.OperationalActivityType_FirstRechargeGift, typeof(OPATPanelFirstRechargeUIController));
		AddConfigInfo(OperationalActivityType.OperationalActivityType_MonthCardBuy, typeof(OPATPanelMonthCardUIController));
		AddConfigInfo(OperationalActivityType.OperationalActivityType_RechargeAnnoncement, typeof(OPATPanelRechargeAnnounceUIController));
		AddConfigInfo(OperationalActivityType.OperationalActivityType_RechargeBenefit, typeof(OPATPanelRechargeBenefitUIController));
		AddConfigInfo(OperationalActivityType.OperationalActivityType_WindowJump, typeof(OPATPanelActivityJumpUIController));
		AddConfigInfo(OperationalActivityType.OperationalActivityType_UnrealSea, typeof(OPATPanelActivityJumpUIController));
		AddConfigInfo(OperationalActivityType.OperationalActivityType_StrangeMaze, typeof(OPATPanelActivityJumpUIController));
		AddConfigInfo(OperationalActivityType.OperationalActivityType_MotseTheroy, typeof(OPATPanelActivityJumpUIController));
		AddConfigInfo(OperationalActivityType.OperationalActivityType_OldRegion, typeof(OPATPanelActivityJumpUIController));
		AddConfigInfo(OperationalActivityType.OperationalActivityType_AlipayActivity, typeof(OPATPanelAlipayUIController));
		AddConfigInfo(OperationalActivityType.OperationalActivityType_DivineWeapon, typeof(OPATPanelDivineWeaponUIController));
		AddConfigInfo(OperationalActivityType.OperationalActivityType_WeekFund, typeof(OPATPanelWeekFundUIController));
		AddConfigInfo(OperationalActivityType.OperationalActivityType_RechargeSign, typeof(OPATPanelRechargeSignUIController));
		AddConfigInfo(OperationalActivityType.OperationalActivityType_LinearGift, typeof(OPATPanelLinearGiftUIController));
		AddConfigInfo(OperationalActivityType.OperationalActivityType_GuildConvene, typeof(OPATGuildCallUIController));
		AddConfigInfo(OperationalActivityType.OperationalActivityType_Anniversary, typeof(OPATPanelAnniversryFreeUIController));
		AddConfigInfo(OperationalActivityType.OperationalActivityType_CustomGift, typeof(OPTAPanelCusGiftUIController));
		AddConfigInfo(OperationalActivityType.OperationalActivityType_ArcaneSkill, typeof(OPATPanelArcaneSkillUIController));
		AddConfigInfo(OperationalActivityType.OperationalActivityType_FestivalLimit, typeof(OPATFestivalLimitedUIController));
		AddConfigInfo(OperationalActivityType.OperationalActivityType_LimitTimeDiscount, typeof(OPATDiscountPurchaseUIController));
		AddConfigInfo(OperationalActivityType.OperationalActivityType_FaBaoShow, typeof(OPATFaBaoShowUIController));
		AddConfigInfo(OperationalActivityType.OperationalActivityType_SelectCard, typeof(OPATPanelPreviewLevelUIController));
		AddConfigInfo(OperationalActivityType.OperationalActivityType_ShenLinJinDanZengLi, typeof(OPATPanelJinDanZengliUIController));
		AddConfigInfo(OperationalActivityType.OperationalActivityType_AccumulateSelectCard, typeof(OPATPanelAccumulateSelectCardUIController));
		AddConfigInfo(OperationalActivityType.OperationalActivityType_XiyouStory, typeof(OPATPanelXiYouCollectionUIController));
		AddConfigInfo(OperationalActivityType.OperationalActivityType_CollectionPanelShow, typeof(OPATPanelXiYouCollectionUIController));
		AddConfigInfo(OperationalActivityType.OperationalActivityType_FengShenStory, typeof(OPATPanelActivityJumpUIController));
		AddConfigInfo(OperationalActivityType.OperationalActivityType_CliqueChallengeSMatchOPATShow, typeof(OPATJianghuRankRaceUIController));
		AddConfigInfo(OperationalActivityType.OperationalActivityType_AccumulateDaysLoginV2, typeof(OPATPanelSevenDayUIController_V2));
		AddConfigInfo(OperationalActivityType.OperationalActivityType_RiftChallenge, typeof(OPATPanelRiftChallengeUIController));
		AddConfigInfo(OperationalActivityType.OperationalActivityType_RiftNewChapter, typeof(OPATPanelRiftChallengeUIController));
		AddConfigInfo(OperationalActivityType.OperationalActivityType_GDTribulationChallenge, typeof(OPATPanelGDChallengeUIController));
		AddConfigInfo(OperationalActivityType.OperationalActivityType_Vote, typeof(OPATPanelVoteUIController));
		AddConfigInfo(OperationalActivityType.OperationalActivityType_SwordCompetitionNewChapter, typeof(OPATYiJianLuNewChapterUIController));
		AddConfigInfo(OperationalActivityType.OperationalActivityType_CharacterSkinReClaim, typeof(OPATCharacterSkinReClaimUIController));
		AddConfigInfo(OperationalActivityType.OperationalActivityType_ReinforceSkill, typeof(OPATPanelReinfroceSkillUICtrl));
	}

	private void AddConfigInfo(OperationalActivityType _1, Type _1)
	{
		if (m_panelConfig == null)
		{
			m_panelConfig = new Dictionary<OperationalActivityType, OPATPanelConfig>();
		}
		m_panelConfig.set_Item(_1, new OPATPanelConfig
		{
			m_panelType = _1
		});
	}

	public void OpenInfo(ILBOperationalActivityBase _1)
	{
		if (_1 == null)
		{
			return;
		}
		OPATPanelBaseUIController activityPanel = GetActivityPanel(_1);
		if (null != activityPanel)
		{
			activityPanel.OpenInfo(_1);
		}
		for (int i = 0; i < transform.childCount; i++)
		{
			Transform child = transform.GetChild(i);
			OPATPanelBaseUIController oPATPanelBaseUIController = ((null != child) ? child.GetComponent<OPATPanelBaseUIController>() : null);
			if (null != oPATPanelBaseUIController && activityPanel != oPATPanelBaseUIController)
			{
				oPATPanelBaseUIController.CloseInfo();
			}
		}
	}

	public void UpdateInfo(ILBOperationalActivityBase _1)
	{
		OPATPanelBaseUIController activityPanel = GetActivityPanel(_1, _1: false);
		if (null != activityPanel)
		{
			activityPanel.UpdateInfo(_1);
		}
	}

	public void CloseInfo(ILBOperationalActivityBase _1)
	{
		OPATPanelBaseUIController activityPanel = GetActivityPanel(_1, _1: false);
		if (null != activityPanel)
		{
			activityPanel.CloseInfo();
		}
	}

	public void CloseAll()
	{
		for (int i = 0; i < transform.childCount; i++)
		{
			Transform child = transform.GetChild(i);
			OPATPanelBaseUIController oPATPanelBaseUIController = ((null != child) ? child.GetComponent<OPATPanelBaseUIController>() : null);
			if (null != oPATPanelBaseUIController)
			{
				oPATPanelBaseUIController.CloseInfo();
			}
		}
	}

	private OPATPanelBaseUIController GetActivityPanel(ILBOperationalActivityBase _1, bool _1 = true)
	{
		if (_1 == null)
		{
			return null;
		}
		OperationalActivityType activityClientControllerType = OperateActivityUIUtil.GetActivityClientControllerType(_1);
		bool flag = m_panelConfig.TryGetValue(activityClientControllerType, out var value);
		if (!flag)
		{
			activityClientControllerType = OperationalActivityType.OperationalActivityType_WindowJump;
			flag = m_panelConfig.TryGetValue(activityClientControllerType, out value);
		}
		for (int i = 0; i < transform.childCount; i++)
		{
			Transform child = transform.GetChild(i);
			OPATPanelBaseUIController oPATPanelBaseUIController = ((null != child) ? child.GetComponent<OPATPanelBaseUIController>() : null);
			if (null != oPATPanelBaseUIController && oPATPanelBaseUIController.ActivityInstanceId == _1._0024PIe())
			{
				return oPATPanelBaseUIController;
			}
		}
		string advertisingImage = _1._0024QIe().AdvertisingImage;
		if (((_1 && _1 != null) & flag) && !string.IsNullOrEmpty(advertisingImage))
		{
			GameObject asset = AssetUtility.GetAsset<GameObject>(advertisingImage);
			GameObject gameObject = ((asset != null) ? GameObjectInstanteUtil.Instantiate(asset, transform) : null);
			OPATPanelBaseUIController oPATPanelBaseUIController2 = ((gameObject != null) ? (gameObject.AddComponent(value.GetPanelType(_1)) as OPATPanelBaseUIController) : null);
			if (null != oPATPanelBaseUIController2)
			{
				oPATPanelBaseUIController2.m_onPanelItemClickCb = OnPanelItemClick;
			}
			return oPATPanelBaseUIController2;
		}
		return null;
	}

	private void OnPanelItemClick(ILBOperationalActivityBase _1, ActivityParam _1)
	{
		if (EventPanelItemClickCb != null)
		{
			EventPanelItemClickCb(_1, _1);
		}
	}
}
