using System;
using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_EquipSkinItem : UIBaseNode
{
	protected class UIB_UIN_EquipSkinItem
	{
		public ExImage imageIcon { get; protected set; }

		public ExImage imageBg { get; protected set; }

		public ExText textName { get; protected set; }

		public GameObject select { get; protected set; }

		public ExButton exBtnSelf { get; protected set; }

		public GameObject lockTip { get; protected set; }

		public RectTransform item { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExImage>("imageIcon", out var value);
			imageIcon = value;
			__binding.TryGetVariableValue<ExImage>("imageBg", out var value2);
			imageBg = value2;
			__binding.TryGetVariableValue<ExText>("textName", out var value3);
			textName = value3;
			__binding.TryGetVariableValue<GameObject>("select", out var value4);
			select = value4;
			__binding.TryGetVariableValue<ExButton>("exBtnSelf", out var value5);
			exBtnSelf = value5;
			__binding.TryGetVariableValue<GameObject>("lockTip", out var value6);
			lockTip = value6;
			__binding.TryGetVariableValue<RectTransform>("item", out var value7);
			item = value7;
		}
	}

	private int dataIndex = -1;

	private CfgEquipSkin data;

	private Action<int, UIN_EquipSkinItem> callOnClick;

	private bool _isSelected;

	private Vector3 _itemTargetLocalPos = Vector3.zero;

	protected UIB_UIN_EquipSkinItem ui { get; set; }

	public int skinCid => data?.Id ?? 0;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_EquipSkinItem();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		ui.exBtnSelf.onClick.AddListener(OnClickSelf);
		isUpdate = true;
	}

	protected override void OnShow()
	{
		ui.item.localPosition = Vector3.zero;
	}

	protected override void OnHide()
	{
	}

	private void OnClickSelf()
	{
		callOnClick?.Invoke(dataIndex, this);
	}

	protected override void OnDispose()
	{
		dataIndex = -1;
		data = null;
	}

	protected override void OnUpdate(float dt, float unscaledDt)
	{
		base.OnUpdate(dt, unscaledDt);
		if (ui.item.localPosition != _itemTargetLocalPos)
		{
			ui.item.localPosition = Vector3.Lerp(ui.item.localPosition, _itemTargetLocalPos, 0.1f);
		}
	}

	public void SetClickCall(Action<int, UIN_EquipSkinItem> call)
	{
		callOnClick = call;
	}

	public void Show(EquipSkinItem item, int index)
	{
		Show();
		CfgEquipSkin cfgEquipSkin = (data = TableCenter.equipSkin.Get(item.skinID));
		dataIndex = index;
		SetImageSprite(ui.imageIcon, cfgEquipSkin.SkinShow_fullPath);
		SetUnLocked(item.isUnlocked);
		SetSelectedByPos(item.isWear);
		SetSelectedByBorder(item.isWear);
	}

	public void SetSelectedByPos(bool isSelected)
	{
		_isSelected = isSelected;
		_itemTargetLocalPos = new Vector3(0f, _isSelected ? 50 : 0, 0f);
	}

	public void SetSelectedByBorder(bool isSelected)
	{
		ui.select.SetActive(isSelected);
	}

	private void SetUnLocked(bool isUnlocked)
	{
		ui.lockTip.SetActive(!isUnlocked);
	}
}
