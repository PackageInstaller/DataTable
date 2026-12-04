using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GameAOT;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIEquipTip : UIBaseWindow
{
	protected class UIB_UIEquipTip
	{
		public ExButton btnClose { get; protected set; }

		public GameObject main { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExButton>("btnClose", out var value);
			btnClose = value;
			__binding.TryGetVariableValue<GameObject>("main", out var value2);
			main = value2;
		}
	}

	private static UICreateConfig _createConfig = new UICreateConfig
	{
		prefabName = "UIEquipTip",
		layer = EUILayer.Pop
	};

	private UIN_CommonEquipTips _mainContent;

	private HeroData _heroData;

	public override IUICreateConfig createConfig => _createConfig;

	protected UIB_UIEquipTip ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIEquipTip();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		_mainContent = InitChildNode<UIN_CommonEquipTips>(ui.main);
	}

	protected override void OnShow(UIBaseData data)
	{
		UD_EquipTip uD_EquipTip = data as UD_EquipTip;
		_heroData = uD_EquipTip.heroData;
		ItemEquipmentData wearEquipItem = _heroData.GetWearEquipItem(1);
		_mainContent.ShowEquipWear(uD_EquipTip.equip, uD_EquipTip.heroData, showDetailInsteadOfStrengthen: true, wearEquipItem, OnClickEquipPanelBtn);
	}

	protected override void OnHide()
	{
	}

	protected override UIBaseData OnGetLeaveData()
	{
		return null;
	}

	protected override void AddUGUIListener()
	{
		ui.btnClose.AddClickEvent(OnClickBtnClose);
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
	}

	private void OnClickBtnClose()
	{
		Close();
	}

	private void OnClickEquipPanelBtn(UIN_CommonEquipTips.EquipTipBtnType btnType, ItemEquipmentData equipItem)
	{
		switch (btnType)
		{
		case UIN_CommonEquipTips.EquipTipBtnType.Detail:
			OpenUIEquipInfo(UIEquipInfoTabType.Details, equipItem);
			Close();
			break;
		case UIN_CommonEquipTips.EquipTipBtnType.Strengthen:
			OpenUIEquipInfo(UIEquipInfoTabType.UpLv, equipItem);
			Close();
			break;
		case UIN_CommonEquipTips.EquipTipBtnType.TakeOff:
			Singleton<HeroModule>.Instance.SendWearEquip(_heroData.cid, 0L, 1).Forget();
			Close();
			break;
		default:
			LogGame.LogError($"不支持操作：{btnType}");
			break;
		}
	}

	private void OpenUIEquipInfo(UIEquipInfoTabType tabType, ItemEquipmentData itemData)
	{
		UD_EquipInfo uD_EquipInfo = UD_EquipInfo.NewFromPool();
		uD_EquipInfo.Sync(tabType, itemData, null);
		OpenUI<UIEquipInfo>(uD_EquipInfo);
	}
}
