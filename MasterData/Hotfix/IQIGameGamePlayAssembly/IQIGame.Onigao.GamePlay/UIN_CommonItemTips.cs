using System.Collections.Generic;
using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_CommonItemTips : UIBaseNode
{
	protected class UIB_UIN_CommonItemTips
	{
		public ExImage bgQuality { get; protected set; }

		public ExImage nameBg { get; protected set; }

		public ExText nameText { get; protected set; }

		public ExText typeText { get; protected set; }

		public ExText numText { get; protected set; }

		public GameObject useEffectRoot { get; protected set; }

		public ExText effectDes { get; protected set; }

		public GameObject sourceRoot { get; protected set; }

		public GameObject sourceMould { get; protected set; }

		public ExText desText { get; protected set; }

		public ExButton buttonUse { get; protected set; }

		public GameObject buttons { get; protected set; }

		public ExButton button_Info { get; protected set; }

		public ExButton button_Up { get; protected set; }

		public GameObject tipsBg { get; protected set; }

		public ExImage imageIcon { get; protected set; }

		public ExImage imageIconBg { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExImage>("bgQuality", out var value);
			bgQuality = value;
			__binding.TryGetVariableValue<ExImage>("nameBg", out var value2);
			nameBg = value2;
			__binding.TryGetVariableValue<ExText>("nameText", out var value3);
			nameText = value3;
			__binding.TryGetVariableValue<ExText>("typeText", out var value4);
			typeText = value4;
			__binding.TryGetVariableValue<ExText>("numText", out var value5);
			numText = value5;
			__binding.TryGetVariableValue<GameObject>("useEffectRoot", out var value6);
			useEffectRoot = value6;
			__binding.TryGetVariableValue<ExText>("effectDes", out var value7);
			effectDes = value7;
			__binding.TryGetVariableValue<GameObject>("sourceRoot", out var value8);
			sourceRoot = value8;
			__binding.TryGetVariableValue<GameObject>("sourceMould", out var value9);
			sourceMould = value9;
			__binding.TryGetVariableValue<ExText>("desText", out var value10);
			desText = value10;
			__binding.TryGetVariableValue<ExButton>("buttonUse", out var value11);
			buttonUse = value11;
			__binding.TryGetVariableValue<GameObject>("buttons", out var value12);
			buttons = value12;
			__binding.TryGetVariableValue<ExButton>("button_Info", out var value13);
			button_Info = value13;
			__binding.TryGetVariableValue<ExButton>("button_Up", out var value14);
			button_Up = value14;
			__binding.TryGetVariableValue<GameObject>("tipsBg", out var value15);
			tipsBg = value15;
			__binding.TryGetVariableValue<ExImage>("imageIcon", out var value16);
			imageIcon = value16;
			__binding.TryGetVariableValue<ExImage>("imageIconBg", out var value17);
			imageIconBg = value17;
		}
	}

	private ListScrollAdapter<UIN_SourceFrom> srcFroms;

	private ItemData itemData;

	private List<int> _JumpIds = new List<int>();

	protected UIB_UIN_CommonItemTips ui { get; set; }

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_CommonItemTips();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		srcFroms = InitListScroll<UIN_SourceFrom>(ui.sourceMould, OnSoureChanged);
		ui.buttonUse.onClick.AddListener(OnClickUse);
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
	}

	protected override void OnDispose()
	{
	}

	public void Show(int cid)
	{
		CfgItem cfgData = TableCenter.item.Get(cid);
		Refresh(cfgData, isShowButtons: false, isShowBg: true);
		Show();
	}

	public void Show(ItemData itemData)
	{
		CfgItem cfgData = itemData?.cfgData;
		this.itemData = itemData;
		Refresh(cfgData, isShowButtons: true, isShowBg: false);
		Show();
	}

	private void Refresh(CfgItem cfgData, bool isShowButtons, bool isShowBg)
	{
		SetImageSprite(ui.bgQuality, APICommonItem.GetItemTipQualityBgPath(cfgData.Quality));
		ui.nameText.text = cfgData.Name;
		ui.desText.text = cfgData.Describe;
		int num = Singleton<ItemModule>.Instance.GetNum(cfgData.Id);
		ui.numText.text = num.ToString();
		ui.typeText.text = cfgData.TypeDesc;
		if (!string.IsNullOrEmpty(cfgData.IconBig))
		{
			SetImageSprite(ui.imageIconBg, cfgData.IconBig_fullPath);
			ui.imageIcon.SetActive(isActive: false);
			ui.imageIconBg.SetActive(isActive: true);
		}
		else
		{
			SetImageSprite(ui.imageIcon, cfgData.Icon_fullPath);
			ui.imageIcon.SetActive(isActive: true);
			ui.imageIconBg.SetActive(isActive: false);
		}
		bool isCanUse = cfgData.BatchUseLimit > 0 && cfgData.ItemEffectID > 0;
		ShowUseEffect(cfgData.EffectTxt);
		ShowUseEffectBtn(isCanUse);
		ShowSource();
		ui.button_Info.SetActive(isActive: false);
		ui.button_Up.SetActive(isActive: false);
		ui.buttons.SetActive(isShowButtons);
		ui.tipsBg.SetActive(isShowBg);
	}

	private void ShowUseEffect(string effectDes)
	{
		ui.useEffectRoot.SetActive(value: false);
		if (!string.IsNullOrEmpty(effectDes))
		{
			ui.useEffectRoot.SetActive(value: true);
			ui.effectDes.text = effectDes;
		}
	}

	private void ShowUseEffectBtn(bool isCanUse)
	{
		ui.buttonUse.SetActive(isCanUse);
	}

	private void ShowSource()
	{
		CfgItem cfgItem = itemData?.cfgData;
		if (cfgItem != null)
		{
			_JumpIds.Clear();
			_JumpIds.AddRange(cfgItem.JumpId);
			SortJumpIdsByFunctionOpenStatus();
		}
		ui.sourceRoot.SetActive(_JumpIds.Count > 0);
		srcFroms.RefillCells(_JumpIds.Count);
	}

	private void SortJumpIdsByFunctionOpenStatus()
	{
		if (_JumpIds.Count > 0)
		{
			_JumpIds.Sort((int x, int y) =>
			{
				bool flag = Singleton<FunctionModule>.Instance.CheckIsOpen(TableCenter.jump.Get(x).FunctionOpen);
				bool flag2 = Singleton<FunctionModule>.Instance.CheckIsOpen(TableCenter.jump.Get(y).FunctionOpen);
				return (flag != flag2) ? flag2.CompareTo(flag) : x.CompareTo(y);
			});
		}
	}

	private void OnSoureChanged(UIN_SourceFrom itemObj, int index)
	{
		int jumpCid = _JumpIds.get_Item(index);
		itemObj.Show(jumpCid);
	}

	private void OnClickUse()
	{
		if (itemData == null)
		{
			return;
		}
		CfgSystemEffect cfgSystemEffect = TableCenter.systemEffect.Get(itemData.cfgData.ItemEffectID);
		if (cfgSystemEffect != null)
		{
			if (IsSelfChoose((EffectType)cfgSystemEffect.Type))
			{
				ShowItemSelfChoose();
			}
			else
			{
				ShowItemUse();
			}
		}
	}

	private bool IsSelfChoose(EffectType effectType)
	{
		return effectType switch
		{
			EffectType.GitChooseItem => true, 
			EffectType.GitChooseEquip => true, 
			EffectType.GitChooseHero => true, 
			_ => false, 
		};
	}

	private void ShowItemSelfChoose()
	{
		OpenUI<UIChooseGift>(UD_ChooseGift.Create(itemData));
	}

	private void ShowItemUse()
	{
		UD_ItemUse uData = UD_ItemUse.NewFromPool().Sync(APICommon.GetItemUseTipTitle(), itemData.id, itemData.cid);
		OpenUI<UIItemUse>(uData);
	}
}
