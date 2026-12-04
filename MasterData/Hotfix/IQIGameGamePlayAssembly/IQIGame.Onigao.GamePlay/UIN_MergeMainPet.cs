using System;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_MergeMainPet : UIBaseNode
{
	protected class UIB_UIN_MergeMainPet
	{
		public ExRawImage petIcon { get; protected set; }

		public ExText petName { get; protected set; }

		public ExText petLevel { get; protected set; }

		public GameObject attrItem { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExRawImage>("petIcon", out var value);
			petIcon = value;
			__binding.TryGetVariableValue<ExText>("petName", out var value2);
			petName = value2;
			__binding.TryGetVariableValue<ExText>("petLevel", out var value3);
			petLevel = value3;
			__binding.TryGetVariableValue<GameObject>("attrItem", out var value4);
			attrItem = value4;
		}
	}

	private Pet _pet;

	private Action<int> _onSelect;

	private ListScrollAdapter<UIN_PetMergeMainToggle> _attrAdapter;

	private int _newAttrIndex = -1;

	protected UIB_UIN_MergeMainPet ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_MergeMainPet();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		_attrAdapter = InitListScroll<UIN_PetMergeMainToggle>(ui.attrItem, OnAttrItemChange);
		_attrAdapter.InitSelector(OnAttrSelected);
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
		_pet = null;
		_onSelect = null;
	}

	protected override void AddUGUIListener()
	{
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
	}

	public void Show(Pet pet)
	{
		Show(pet, _onSelect);
	}

	public void Show(Pet pet, Action<int> onSelect)
	{
		_pet = pet;
		_onSelect = onSelect;
		_newAttrIndex = -1;
		ShowView();
	}

	public void RefreshNewAttr(int newAttrIndex)
	{
		_newAttrIndex = newAttrIndex;
		if (newAttrIndex < 0)
		{
			_attrAdapter.RefillCells(_pet.randomAttr.Count, -1);
			return;
		}
		int singleSelectedIndex = _attrAdapter.singleSelectedIndex;
		if (singleSelectedIndex != newAttrIndex)
		{
			if (singleSelectedIndex >= 0)
			{
				_attrAdapter.SetSelected(singleSelectedIndex, isOn: false, needNotify: false);
			}
			_attrAdapter.SetSelected(newAttrIndex, isOn: true, needNotify: false);
		}
	}

	private void ShowView()
	{
		ui.petName.text = _pet.GetName();
		ui.petLevel.text = "Lv." + _pet.level;
		SetRawImageTexture(ui.petIcon, _pet.cfgData.PetBodyImage_fullPath);
		_attrAdapter.RefillCells(_pet.randomAttr.Count, _newAttrIndex);
	}

	private void OnAttrItemChange(UIN_PetMergeMainToggle cell, int index)
	{
		cell.Show(_pet.randomAttr.get_Item(index), index);
	}

	private void OnAttrSelected(int index, UIN_PetMergeMainToggle cell, bool isOn)
	{
		if (isOn)
		{
			_newAttrIndex = index;
			_onSelect?.Invoke(index);
		}
	}
}
