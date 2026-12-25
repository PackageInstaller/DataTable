using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class DesitnyUIAchievementItemCtrl : UIControllerBase
{
	public CommonItemIconUIController m_ItemIcon1;

	public CommonItemIconUIController m_ItemIcon2;

	public ILBStaticActorProcessingAchievement m_data;

	public int m_iIdx;

	public Action PickReward;

	public Action EventUseTickFinish;

	public Action EventOnTickItemTip;

	public Action<ConfigDataCharacterAchievementInfo> OnGoto;

	private ConfigDataCharacterAchievementInfo m_FootPrintAchievementInfo;

	[AutoBind(".", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_commonUIState;

	[AutoBind("./GetButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_pickButton;

	[AutoBind("./TitleText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_title;

	[AutoBind("./Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_description;

	[AutoBind("./AchProgressValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_progress;

	[AutoBind("./ItemDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemRoot;

	[AutoBind("./ItemDummy1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemRoot2;

	[AutoBind("./SettlementGroup/SettlementButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_skipBtn;

	[AutoBind("./SettlementGroup/SettlementButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_skipBtnCtrl;

	[AutoBind("./SettlementGroup/Coupon", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_skipTicketItemBtn;

	[AutoBind("./SettlementGroup/Coupon/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_skipTicketItemNum;

	[AutoBind("./SettlementGroup/Coupon/Text1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_progress2;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		GameObject asset = AssetUtility.GetAsset<GameObject>(ConstDefine.m_bagItemResPath);
		GameObject gameObject = GameObjectInstanteUtil.Instantiate(asset);
		PrefabControllerCreater.CreateAllControllers(gameObject);
		gameObject.transform.SetParent(m_itemRoot.transform, worldPositionStays: false);
		m_ItemIcon1 = GameObjectUtility.AddControllerToGameObject<CommonItemIconUIController>(gameObject);
		m_ItemIcon1.RegisterDefaultItemClick();
		GameObject gameObject2 = GameObjectInstanteUtil.Instantiate(asset);
		PrefabControllerCreater.CreateAllControllers(gameObject2);
		gameObject2.transform.SetParent(m_itemRoot2.transform, worldPositionStays: false);
		m_ItemIcon2 = GameObjectUtility.AddControllerToGameObject<CommonItemIconUIController>(gameObject2);
		m_ItemIcon2.RegisterDefaultItemClick();
		SetButtonClickListener("m_pickButton", OnClickPickButton);
		SetButtonClickListener("m_gotoButton", OnClickGotoButton);
		if (null != m_skipBtn)
		{
			m_skipBtn.onClick.AddListener(() =>
			{
				if (EventUseTickFinish != null)
				{
					EventUseTickFinish();
				}
			});
		}
		if (!(null != m_skipTicketItemBtn))
		{
			return;
		}
		m_skipTicketItemBtn.onClick.AddListener(() =>
		{
			if (EventOnTickItemTip != null)
			{
				EventOnTickItemTip();
			}
		});
	}

	public void ShowData(int p1, ILBStaticActorProcessingAchievement p2)
	{
		if (p2 != null)
		{
			m_title.text = ConfigDataUtils._0024Shb(p2._0024ELd().NameStrKey);
			p2._0024FLd();
		}
		if (p2._0024hLd())
		{
			m_commonUIState.SetToUIStateExtra("Get");
		}
		else if (p2._0024GLd())
		{
			m_commonUIState.SetToUIStateExtra("Complete");
		}
		else if (p2._0024ELd().SkipTicketNum > 0)
		{
			m_commonUIState.SetToUIStateExtra("Settlement");
			int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_StarArchTicketId);
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(configDataConfigableConstInt);
			int p3 = GameStaticVar.gamePlayer._0024Sud(configDataItemInfo.ID, configDataItemInfo.ItemType);
			bool flag = GameStaticVar.gamePlayer._0024RND(p1, p2._0024eLd(), out var _);
			UIUtility.SetNumberTextColor(m_skipTicketItemNum, p3, p2._0024ELd().SkipTicketNum);
			m_progress2.text = $"{p2._0024fLd()}/{p2._0024FLd()}";
			m_skipBtn.interactable = flag;
			m_skipBtnCtrl.SetToUIStateExtra(flag ? "Normal" : "Grey");
		}
		else
		{
			m_commonUIState.SetToUIStateExtra("Normal");
			m_progress.text = $"{p2._0024fLd()}/{p2._0024FLd()}";
		}
		m_data = p2;
		m_description.gameObject.SetActive(value: true);
		string arg = "";
		string arg2 = "";
		switch (p2._0024ELd().CompleteType)
		{
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_Fight:
			arg = p2._0024ELd().P1.ToString();
			break;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_Level:
			arg = p2._0024ELd().P1.ToString();
			break;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_InnerPower:
			arg = ConfigDataUtils._0024thb((StringTableId)(114 + p2._0024ELd().P1 - 1));
			break;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_WeaponEnhance:
			arg = p2._0024ELd().P1.ToString();
			break;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_EquipEnhance:
			arg = p2._0024ELd().P1.ToString();
			break;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_Star:
			arg = p2._0024ELd().P1.ToString();
			break;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_Enchantment:
			arg = p2._0024ELd().P1.ToString();
			break;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_DelegateMission:
		{
			ConfigDataDelegateMissionInfo configDataDelegateMissionInfo = ConfigDataLoader.Instance.GetConfigDataDelegateMissionInfo(p2._0024ELd().P1);
			arg = ((configDataDelegateMissionInfo != null) ? ConfigDataUtils._0024Shb(configDataDelegateMissionInfo.NameStrKey) : p2._0024ELd().P1.ToString());
			break;
		}
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_Rift:
		{
			ConfigDataRiftSectionInfo configDataRiftSectionInfo = ConfigDataLoader.Instance.GetConfigDataRiftSectionInfo(p2._0024ELd().P1);
			arg = ((configDataRiftSectionInfo != null) ? ConfigDataUtils._0024Shb(configDataRiftSectionInfo.NameStrKey) : p2._0024ELd().P1.ToString());
			break;
		}
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_RiftWithCharId:
		{
			ConfigDataRiftSectionInfo configDataRiftSectionInfo2 = ConfigDataLoader.Instance.GetConfigDataRiftSectionInfo(p2._0024ELd().P1);
			arg = ((configDataRiftSectionInfo2 != null) ? ConfigDataUtils._0024Shb(configDataRiftSectionInfo2.NameStrKey) : p2._0024ELd().P1.ToString());
			ConfigDataCharacterInfo configDataCharacterInfo2 = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(p2._0024ELd().P2);
			arg2 = ((configDataCharacterInfo2 != null) ? ConfigDataUtils._0024Shb(configDataCharacterInfo2.NameStrKey) : p2._0024ELd().P2.ToString());
			break;
		}
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccRiftWin:
			arg = p2._0024ELd().P1.ToString();
			break;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccMysteryWin:
			arg = p2._0024ELd().P1.ToString();
			break;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccArenaWin:
			arg = p2._0024ELd().P1.ToString();
			break;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccWayPointEventFortuitous:
			arg = p2._0024ELd().P1.ToString();
			break;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccDelegateMission:
			arg = p2._0024ELd().P1.ToString();
			break;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_WayPointEvent:
		{
			ConfigDataWayPointEventInfo configDataWayPointEventInfo2 = ConfigDataLoader.Instance.GetConfigDataWayPointEventInfo(p2._0024ELd().P1);
			arg = ((configDataWayPointEventInfo2 != null) ? ConfigDataUtils._0024Shb(configDataWayPointEventInfo2.NameStrKey) : p2._0024ELd().P1.ToString());
			break;
		}
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_WayPointEventWithCharId:
		{
			ConfigDataWayPointEventInfo configDataWayPointEventInfo = ConfigDataLoader.Instance.GetConfigDataWayPointEventInfo(p2._0024ELd().P1);
			arg = ((configDataWayPointEventInfo != null) ? ConfigDataUtils._0024Shb(configDataWayPointEventInfo.NameStrKey) : p2._0024ELd().P1.ToString());
			ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(p2._0024ELd().P2);
			arg2 = ((configDataCharacterInfo != null) ? ConfigDataUtils._0024Shb(configDataCharacterInfo.NameStrKey) : p2._0024ELd().P2.ToString());
			break;
		}
		}
		try
		{
			string text = ConfigDataUtils._0024Shb(p2._0024ELd().AchieveDescStrKey);
			if (string.IsNullOrEmpty(text))
			{
				text = p2._0024ELd().AchieveDescStrKey;
			}
			m_description.text = string.Format(text, arg, arg2);
		}
		catch
		{
			string text2 = ConfigDataUtils._0024thb(StringTableId.StringTableId_FalseDescription);
			m_description.text = text2;
		}
		m_ItemIcon1.SetNoItemInfo();
		m_ItemIcon2.SetNoItemInfo();
		CommonLogicUtil.ConvertDropIdToBagItemBase(p2._0024ELd().DropReward, out var p5);
		if (p5.Count > 0)
		{
			m_ItemIcon1.SetItemInfo(p5.get_Item(0), p5.get_Item(0).m_count > 0);
			if (p5.Count > 1)
			{
				m_ItemIcon2.SetItemInfo(p5.get_Item(1), p5.get_Item(1).m_count > 0);
			}
		}
		m_FootPrintAchievementInfo = p2._0024ELd();
	}

	private void OnClickPickButton(UIControllerBase p1)
	{
		Debug.Log("OnClickPickButton");
		if (PickReward != null)
		{
			PickReward();
		}
	}

	private void OnClickGotoButton(UIControllerBase p1)
	{
		if (OnGoto != null)
		{
			OnGoto(m_FootPrintAchievementInfo);
		}
	}
}
