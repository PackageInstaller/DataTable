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

	public void ShowData(int _1, ILBStaticActorProcessingAchievement _1)
	{
		if (_1 != null)
		{
			m_title.text = ConfigDataUtils._0024MGb(_1._0024CKd().NameStrKey);
			_1._0024DKd();
		}
		if (_1._0024fKd())
		{
			m_commonUIState.SetToUIStateExtra("Get");
		}
		else if (_1._0024EKd())
		{
			m_commonUIState.SetToUIStateExtra("Complete");
		}
		else if (_1._0024CKd().SkipTicketNum > 0)
		{
			m_commonUIState.SetToUIStateExtra("Settlement");
			int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_StarArchTicketId);
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(configDataConfigableConstInt);
			int num = GameStaticVar.gamePlayer._0024Qtd(configDataItemInfo.ID, configDataItemInfo.ItemType);
			bool flag = GameStaticVar.gamePlayer._0024PMD(_1, _1._0024cKd(), out var _);
			UIUtility.SetNumberTextColor(m_skipTicketItemNum, num, _1._0024CKd().SkipTicketNum);
			m_progress2.text = $"{_1._0024dKd()}/{_1._0024DKd()}";
			m_skipBtn.interactable = flag;
			m_skipBtnCtrl.SetToUIStateExtra(flag ? "Normal" : "Grey");
		}
		else
		{
			m_commonUIState.SetToUIStateExtra("Normal");
			m_progress.text = $"{_1._0024dKd()}/{_1._0024DKd()}";
		}
		m_data = _1;
		m_description.gameObject.SetActive(value: true);
		string arg = "";
		string arg2 = "";
		switch (_1._0024CKd().CompleteType)
		{
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_Fight:
			arg = _1._0024CKd().P1.ToString();
			break;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_Level:
			arg = _1._0024CKd().P1.ToString();
			break;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_InnerPower:
			arg = ConfigDataUtils._0024nGb((StringTableId)(114 + _1._0024CKd().P1 - 1));
			break;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_WeaponEnhance:
			arg = _1._0024CKd().P1.ToString();
			break;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_EquipEnhance:
			arg = _1._0024CKd().P1.ToString();
			break;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_Star:
			arg = _1._0024CKd().P1.ToString();
			break;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_Enchantment:
			arg = _1._0024CKd().P1.ToString();
			break;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_DelegateMission:
		{
			ConfigDataDelegateMissionInfo configDataDelegateMissionInfo = ConfigDataLoader.Instance.GetConfigDataDelegateMissionInfo(_1._0024CKd().P1);
			arg = ((configDataDelegateMissionInfo != null) ? ConfigDataUtils._0024MGb(configDataDelegateMissionInfo.NameStrKey) : _1._0024CKd().P1.ToString());
			break;
		}
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_Rift:
		{
			ConfigDataRiftSectionInfo configDataRiftSectionInfo = ConfigDataLoader.Instance.GetConfigDataRiftSectionInfo(_1._0024CKd().P1);
			arg = ((configDataRiftSectionInfo != null) ? ConfigDataUtils._0024MGb(configDataRiftSectionInfo.NameStrKey) : _1._0024CKd().P1.ToString());
			break;
		}
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_RiftWithCharId:
		{
			ConfigDataRiftSectionInfo configDataRiftSectionInfo2 = ConfigDataLoader.Instance.GetConfigDataRiftSectionInfo(_1._0024CKd().P1);
			arg = ((configDataRiftSectionInfo2 != null) ? ConfigDataUtils._0024MGb(configDataRiftSectionInfo2.NameStrKey) : _1._0024CKd().P1.ToString());
			ConfigDataCharacterInfo configDataCharacterInfo2 = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(_1._0024CKd().P2);
			arg2 = ((configDataCharacterInfo2 != null) ? ConfigDataUtils._0024MGb(configDataCharacterInfo2.NameStrKey) : _1._0024CKd().P2.ToString());
			break;
		}
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccRiftWin:
			arg = _1._0024CKd().P1.ToString();
			break;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccMysteryWin:
			arg = _1._0024CKd().P1.ToString();
			break;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccArenaWin:
			arg = _1._0024CKd().P1.ToString();
			break;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccWayPointEventFortuitous:
			arg = _1._0024CKd().P1.ToString();
			break;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_AccDelegateMission:
			arg = _1._0024CKd().P1.ToString();
			break;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_WayPointEvent:
		{
			ConfigDataWayPointEventInfo configDataWayPointEventInfo2 = ConfigDataLoader.Instance.GetConfigDataWayPointEventInfo(_1._0024CKd().P1);
			arg = ((configDataWayPointEventInfo2 != null) ? ConfigDataUtils._0024MGb(configDataWayPointEventInfo2.NameStrKey) : _1._0024CKd().P1.ToString());
			break;
		}
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_WayPointEventWithCharId:
		{
			ConfigDataWayPointEventInfo configDataWayPointEventInfo = ConfigDataLoader.Instance.GetConfigDataWayPointEventInfo(_1._0024CKd().P1);
			arg = ((configDataWayPointEventInfo != null) ? ConfigDataUtils._0024MGb(configDataWayPointEventInfo.NameStrKey) : _1._0024CKd().P1.ToString());
			ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(_1._0024CKd().P2);
			arg2 = ((configDataCharacterInfo != null) ? ConfigDataUtils._0024MGb(configDataCharacterInfo.NameStrKey) : _1._0024CKd().P2.ToString());
			break;
		}
		}
		try
		{
			string text = ConfigDataUtils._0024MGb(_1._0024CKd().AchieveDescStrKey);
			if (string.IsNullOrEmpty(text))
			{
				text = _1._0024CKd().AchieveDescStrKey;
			}
			m_description.text = string.Format(text, arg, arg2);
		}
		catch
		{
			string text2 = ConfigDataUtils._0024nGb(StringTableId.StringTableId_FalseDescription);
			m_description.text = text2;
		}
		m_ItemIcon1.SetNoItemInfo();
		m_ItemIcon2.SetNoItemInfo();
		CommonLogicUtil.ConvertDropIdToBagItemBase(_1._0024CKd().DropReward, out var _3);
		if (_3.Count > 0)
		{
			m_ItemIcon1.SetItemInfo(_3.get_Item(0), _3.get_Item(0).m_count > 0);
			if (_3.Count > 1)
			{
				m_ItemIcon2.SetItemInfo(_3.get_Item(1), _3.get_Item(1).m_count > 0);
			}
		}
		m_FootPrintAchievementInfo = _1._0024CKd();
	}

	private void OnClickPickButton(UIControllerBase _1)
	{
		Debug.Log("OnClickPickButton");
		if (PickReward != null)
		{
			PickReward();
		}
	}

	private void OnClickGotoButton(UIControllerBase _1)
	{
		if (OnGoto != null)
		{
			OnGoto(m_FootPrintAchievementInfo);
		}
	}
}
