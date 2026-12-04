using System;
using CfgTable;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIEquipSkin : UIBaseWindow
{
	protected class UIB_UIEquipSkin
	{
		public ExText nameEquipSkin { get; protected set; }

		public ExText textDes { get; protected set; }

		public GameObject attributeModule { get; protected set; }

		public ExButton btnEquipWear { get; protected set; }

		public ExButton btnClose { get; protected set; }

		public ExButton btnEquipTakeOff { get; protected set; }

		public GameObject equipBody { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExText>("nameEquipSkin", out var value);
			nameEquipSkin = value;
			__binding.TryGetVariableValue<ExText>("textDes", out var value2);
			textDes = value2;
			__binding.TryGetVariableValue<GameObject>("attributeModule", out var value3);
			attributeModule = value3;
			__binding.TryGetVariableValue<ExButton>("btnEquipWear", out var value4);
			btnEquipWear = value4;
			__binding.TryGetVariableValue<ExButton>("btnClose", out var value5);
			btnClose = value5;
			__binding.TryGetVariableValue<ExButton>("btnEquipTakeOff", out var value6);
			btnEquipTakeOff = value6;
			__binding.TryGetVariableValue<GameObject>("equipBody", out var value7);
			equipBody = value7;
		}
	}

	private static UICreateConfig _createConfig = new UICreateConfig
	{
		prefabName = "UIEquipSkin",
		layer = EUILayer.Middle
	};

	private UIN_EquipBody equip;

	private ListScrollAdapter<UIN_CommonIconDesc> attrs;

	private bool isHas;

	private bool isWear;

	public override IUICreateConfig createConfig => _createConfig;

	private UD_EquipSkin udSkin => _data as UD_EquipSkin;

	protected UIB_UIEquipSkin ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIEquipSkin();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		equip = InitChildNode<UIN_EquipBody>(ui.equipBody);
		attrs = InitListScroll<UIN_CommonIconDesc>(ui.attributeModule, OnAttributeChanged);
	}

	protected override void OnShow(UIBaseData data)
	{
		View();
	}

	protected override void OnHide()
	{
	}

	protected override void AddUGUIListener()
	{
		ui.btnClose.onClick.AddListener(OnClickClose);
		ui.btnEquipWear.onClick.AddListener(OnClickWear);
		ui.btnEquipTakeOff.onClick.AddListener(OnClickTakeOff);
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
		attrs = null;
	}

	private void OnClickClose()
	{
		Close();
	}

	private void OnClickWear()
	{
		SendWearEquipSkin(udSkin.equipSkinCid, 0L).Forget();
	}

	private void OnClickTakeOff()
	{
		SendWearEquipSkin(0, udSkin.equipItem.id).Forget();
	}

	private async UniTaskVoid SendWearEquipSkin(int skinCid, long equipId)
	{
		if ((await EquipmentModule.NetCore.CS_wearSkin(skinCid, equipId)).IsSuccess)
		{
			RefreshData();
			ViewBtn();
			ViewEquip();
			MsgDispatcher.Broadcast(MsgEventType.EquipSkinChanged, skinCid, equipId);
		}
	}

	private void RefreshData()
	{
		ItemEquipmentData equipItem = udSkin.equipItem;
		int equipSkinCid = udSkin.equipSkinCid;
		isHas = Singleton<EquipmentModule>.Instance.IsHasEquipSkin(equipSkinCid);
		isWear = equipItem.skinCid == equipSkinCid;
	}

	private void View()
	{
		RefreshData();
		ViewBtn();
		ViewEquip();
		ViewSkin();
		ViewAttribute();
	}

	private void ViewEquip()
	{
		ItemEquipmentData equipItem = udSkin.equipItem;
		equip.Refresh(equipItem);
	}

	private void ViewSkin()
	{
		CfgEquipSkin cfgEquipSkin = udSkin.cfgEquipSkin;
		ui.nameEquipSkin.text = cfgEquipSkin.Name;
		ui.textDes.text = cfgEquipSkin.Describe;
	}

	private void ViewBtn()
	{
		ui.btnEquipWear.SetActive(isHas && !isWear);
		ui.btnEquipTakeOff.SetActive(isHas && isWear);
	}

	private void ViewAttribute()
	{
		CfgEquipSkin cfgEquipSkin = udSkin.cfgEquipSkin;
		int totalCount = Math.Min(cfgEquipSkin.AttTypes.Count, cfgEquipSkin.AttValues.Count);
		attrs.RefillCells(totalCount);
	}

	private void OnAttributeChanged(UIN_CommonIconDesc item, int index)
	{
		CfgEquipSkin cfgEquipSkin = udSkin.cfgEquipSkin;
		int key = cfgEquipSkin.AttTypes.get_Item(index);
		int num = cfgEquipSkin.AttValues.get_Item(index);
		CfgAttribute cfgAttribute = TableCenter.attribute.Get(key);
		int state = (isHas ? 1 : 0);
		string strAttributeValue = APIAttributeUIUtils.GetStrAttributeValue(cfgAttribute.ShowType, num);
		string equipSkinAddAttributeDesc = APIUIEquip.GetEquipSkinAddAttributeDesc(cfgAttribute, strAttributeValue);
		item.Show(state, equipSkinAddAttributeDesc);
	}
}
