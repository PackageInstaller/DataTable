using System;
using System.Collections.Generic;
using CfgTable;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_EquipSkin : UIBaseNode
{
	protected class UIB_UIN_EquipSkin
	{
		public ExText nameEquipSkin { get; protected set; }

		public ExText textDes { get; protected set; }

		public GameObject attributeModule { get; protected set; }

		public ExButton btnEquipWear { get; protected set; }

		public ExButton btnClose { get; protected set; }

		public ExButton btnEquipTakeOff { get; protected set; }

		public GameObject skinEffect { get; protected set; }

		public ExText skillEffectText { get; protected set; }

		public GameObject attr { get; protected set; }

		public GameObject skinStory { get; protected set; }

		public GameObject equipSkinStory { get; protected set; }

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
			__binding.TryGetVariableValue<GameObject>("skinEffect", out var value7);
			skinEffect = value7;
			__binding.TryGetVariableValue<ExText>("skillEffectText", out var value8);
			skillEffectText = value8;
			__binding.TryGetVariableValue<GameObject>("attr", out var value9);
			attr = value9;
			__binding.TryGetVariableValue<GameObject>("skinStory", out var value10);
			skinStory = value10;
			__binding.TryGetVariableValue<GameObject>("equipSkinStory", out var value11);
			equipSkinStory = value11;
		}
	}

	private UD_EquipSkin _udSkin;

	private ListScrollAdapter<UIN_CommonIconDesc> attrs;

	private ListScrollAdapter<UIN_EquipStory> _storyPool;

	private Action _onCloseClicked;

	private bool isHas;

	private bool isWear;

	protected UIB_UIN_EquipSkin ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_EquipSkin();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		attrs = InitListScroll<UIN_CommonIconDesc>(ui.attributeModule, OnAttributeChanged);
		_storyPool = InitListScroll<UIN_EquipStory>(ui.equipSkinStory, OnStoryChanged);
	}

	protected override void OnShow()
	{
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

	public void RegisterCloseBtn(Action onCloseClicked)
	{
		_onCloseClicked = onCloseClicked;
	}

	public void Refresh(UD_EquipSkin udSkin)
	{
		_udSkin = udSkin;
		View();
	}

	private void OnClickClose()
	{
		_onCloseClicked?.Invoke();
	}

	private void OnClickWear()
	{
		SendWearEquipSkin(_udSkin.equipSkinCid, 0L).Forget();
	}

	private void OnClickTakeOff()
	{
		SendWearEquipSkin(0, _udSkin.equipItem.id).Forget();
	}

	private async UniTaskVoid SendWearEquipSkin(int skinCid, long equipId)
	{
		if ((await EquipmentModule.NetCore.CS_wearSkin(skinCid, equipId)).IsSuccess)
		{
			RefreshData();
			ViewBtn();
			MsgDispatcher.Broadcast(MsgEventType.EquipSkinChanged, skinCid, equipId);
		}
	}

	private void RefreshData()
	{
		ItemEquipmentData equipItem = _udSkin.equipItem;
		int equipSkinCid = _udSkin.equipSkinCid;
		isHas = Singleton<EquipmentModule>.Instance.IsHasEquipSkin(equipSkinCid);
		isWear = equipItem.skinCid == equipSkinCid;
	}

	private void View()
	{
		RefreshData();
		ViewBtn();
		ViewSkin();
		ViewAttribute();
		ViewSkill();
		ViewStory();
	}

	private void ViewSkin()
	{
		CfgEquipSkin cfgEquipSkin = _udSkin.cfgEquipSkin;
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
		CfgEquipSkin cfgEquipSkin = _udSkin.cfgEquipSkin;
		int num = Math.Min(cfgEquipSkin.AttTypes.Count, cfgEquipSkin.AttValues.Count);
		attrs.RefillCells(num);
		ui.attr.SetActive(num > 0);
	}

	private void ViewSkill()
	{
		string text = string.Empty;
		IReadOnlyList<int> skinSkill = _udSkin.cfgEquipSkin.SkinSkill;
		int num = 0;
		int skillLv = 1;
		if (skinSkill != null && skinSkill.Count > 1)
		{
			num = skinSkill.get_Item(0);
			skillLv = skinSkill.get_Item(1);
		}
		if (num > 0)
		{
			CfgSkillLevel cfg = TableCenter.skillLevel.GetCfg(num, skillLv);
			if (cfg != null)
			{
				text = cfg.EffectText;
			}
		}
		bool flag = !string.IsNullOrEmpty(text);
		ui.skinEffect.SetActive(flag);
		if (flag)
		{
			ui.skillEffectText.text = text;
		}
	}

	private void ViewStory()
	{
		CfgEquipSkin cfgEquipSkin = _udSkin.cfgEquipSkin;
		_storyPool.RefillCells(cfgEquipSkin.Story.Count);
	}

	private void OnAttributeChanged(UIN_CommonIconDesc item, int index)
	{
		CfgEquipSkin cfgEquipSkin = _udSkin.cfgEquipSkin;
		int key = cfgEquipSkin.AttTypes.get_Item(index);
		int num = cfgEquipSkin.AttValues.get_Item(index);
		CfgAttribute cfgAttribute = TableCenter.attribute.Get(key);
		int state = (isHas ? 1 : 0);
		string strAttributeValue = APIAttributeUIUtils.GetStrAttributeValue(cfgAttribute.ShowType, num);
		string equipSkinAddAttributeDesc = APIUIEquip.GetEquipSkinAddAttributeDesc(cfgAttribute, strAttributeValue);
		item.Show(state, equipSkinAddAttributeDesc);
	}

	private void OnStoryChanged(UIN_EquipStory item, int index)
	{
		int num = index + 1;
		bool flag = _udSkin.equipItem.star < num;
		string text = "";
		text = (flag ? APIUIEquip.GetUnlockDescNeedStar(num) : _udSkin.cfgEquipSkin.Story.get_Item(index));
		item.Show(flag, index, text, num);
	}
}
