using System;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_MergeMateriaPet : UIBaseNode
{
	protected class UIB_UIN_MergeMateriaPet
	{
		public ExRawImage image_Icon { get; protected set; }

		public ExText petName { get; protected set; }

		public ExText petLevel { get; protected set; }

		public GameObject attrToggle { get; protected set; }

		public GameObject info { get; protected set; }

		public GameObject empty { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExRawImage>("image_Icon", out var value);
			image_Icon = value;
			__binding.TryGetVariableValue<ExText>("petName", out var value2);
			petName = value2;
			__binding.TryGetVariableValue<ExText>("petLevel", out var value3);
			petLevel = value3;
			__binding.TryGetVariableValue<GameObject>("attrToggle", out var value4);
			attrToggle = value4;
			__binding.TryGetVariableValue<GameObject>("info", out var value5);
			info = value5;
			__binding.TryGetVariableValue<GameObject>("empty", out var value6);
			empty = value6;
		}
	}

	private Pet _pet;

	private Action<int> _onSelect;

	private ListScrollAdapter<UIN_PetMergeMaterialToggle> _attrToggle;

	private int _currentIndex;

	protected UIB_UIN_MergeMateriaPet ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_MergeMateriaPet();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		_attrToggle = InitListScroll<UIN_PetMergeMaterialToggle>(ui.attrToggle, OnToggleChange);
		_attrToggle.InitSelector(UnitSelectType.ByExToggle, OnToggleSelected);
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
		_pet = null;
		_currentIndex = 0;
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

	public void Show(Pet pet, Action<int> onSelect)
	{
		ShowEmpty(empty: false);
		_pet = pet;
		_onSelect = onSelect;
		_currentIndex = 0;
		ShowView();
	}

	public void ShowEmpty(bool empty)
	{
		ui.empty.SetActive(empty);
		ui.info.SetActive(!empty);
	}

	public void RefreshSelectedAttr(int index)
	{
		if (_pet == null)
		{
			return;
		}
		int singleSelectedIndex = _attrToggle.singleSelectedIndex;
		if (singleSelectedIndex == index)
		{
			_currentIndex = index;
			return;
		}
		if (singleSelectedIndex >= 0)
		{
			_attrToggle.SetSelected(singleSelectedIndex, isOn: false, needNotify: false);
		}
		_currentIndex = index;
		_attrToggle.SetSelected(index, isOn: true, needNotify: false);
	}

	private void ShowView()
	{
		ui.petName.text = _pet.GetName();
		ui.petLevel.text = "Lv." + _pet.level;
		SetRawImageTexture(ui.image_Icon, _pet.cfgData.PetBodyImage_fullPath);
		_attrToggle.RefillCells(_pet.randomAttr.Count, _currentIndex);
	}

	private void OnToggleChange(UIN_PetMergeMaterialToggle toggle, int index)
	{
		toggle.Show(_pet.randomAttr.get_Item(index), index);
	}

	private void OnToggleSelected(int index, UIN_PetMergeMaterialToggle toggle, bool isOn)
	{
		if (isOn)
		{
			SetCurrentIndex(index);
		}
	}

	private void SetCurrentIndex(int index)
	{
		_currentIndex = index;
		_onSelect?.Invoke(_currentIndex);
	}
}
