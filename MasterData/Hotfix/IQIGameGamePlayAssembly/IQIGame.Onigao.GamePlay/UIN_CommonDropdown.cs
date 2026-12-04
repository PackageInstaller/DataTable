using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GameAOT;
using UnityEngine;
using UnityEngine.UI;

namespace IQIGame.Onigao.GamePlay;

public class UIN_CommonDropdown : UIBaseNode
{
	protected class UIB_UIN_CommonDropdown
	{
		public ExButton btnDefaultClose { get; protected set; }

		public ExToggle toggleMain { get; protected set; }

		public GameObject toggleItem { get; protected set; }

		public ToggleGroup dropdownContent { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExButton>("btnDefaultClose", out var value);
			btnDefaultClose = value;
			__binding.TryGetVariableValue<ExToggle>("toggleMain", out var value2);
			toggleMain = value2;
			__binding.TryGetVariableValue<GameObject>("toggleItem", out var value3);
			toggleItem = value3;
			__binding.TryGetVariableValue<ToggleGroup>("dropdownContent", out var value4);
			dropdownContent = value4;
		}
	}

	private bool _isRadio;

	private bool _firstIsAll;

	private float _originalDropdownViewY;

	private UIItemPool<UIN_DropdownItem> _optionPool;

	private List<int> _choices = new List<int>();

	private bool _muteValueChanged;

	protected UIB_UIN_CommonDropdown ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	public IReadOnlyList<int> choices => _choices;

	public event Action<IReadOnlyList<int>> onValueChanged;

	public event Action<int> onRadioValueChanged;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_CommonDropdown();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		_optionPool = InitPool<UIN_DropdownItem>(ui.toggleItem);
		_originalDropdownViewY = ui.dropdownContent.transform.localPosition.y;
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
	}

	protected override void AddUGUIListener()
	{
		ui.btnDefaultClose.AddClickEvent(OnClickBtnDefaultClose);
		ui.toggleMain.onValueChanged.AddListener(OnToggleMainValueChanged);
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
	}

	public void SetValues(List<string> options, bool isRadio, bool firstIsAll = false, int defaultIndex = 0)
	{
		_isRadio = isRadio;
		_firstIsAll = firstIsAll;
		ui.dropdownContent.enabled = isRadio;
		ui.dropdownContent.allowSwitchOff = !isRadio;
		int num = options?.Count ?? 0;
		defaultIndex = Math.Max(0, Math.Min(defaultIndex, num - 1));
		ui.toggleMain.UniformlySetAllTexts((num > 0) ? options.get_Item(defaultIndex) : string.Empty);
		_optionPool.HideAll();
		if (options != null)
		{
			for (int i = 0; i < options.Count; i++)
			{
				string optionText = options.get_Item(i);
				UIN_DropdownItem one = _optionPool.GetOne();
				one.SetData(optionText, i);
				one.SetIsOnNoNotify(isOn: false);
				one.onValueChanged += OnItemToggleValueChanged;
			}
		}
		_choices.Clear();
		_muteValueChanged = true;
		if (num > 0)
		{
			_optionPool.listItems.get_Item(defaultIndex).isOn = true;
		}
		_muteValueChanged = false;
		ui.toggleMain.SetIsOnWithoutNotify(value: false);
		SetViewVisible(value: false);
	}

	private void OnItemToggleValueChanged(bool isOn, int index)
	{
		if (_isRadio && !isOn)
		{
			return;
		}
		if (!_isRadio && _firstIsAll)
		{
			if (index == 0)
			{
				for (int i = 1; i < _optionPool.listItems.Count; i++)
				{
					_optionPool.listItems.get_Item(i).SetIsOnNoNotify(isOn);
				}
			}
			else
			{
				bool isOnNoNotify = true;
				for (int j = 1; j < _optionPool.listItems.Count; j++)
				{
					if (!_optionPool.listItems.get_Item(j).isOn)
					{
						isOnNoNotify = false;
						break;
					}
				}
				_optionPool.listItems.get_Item(0).SetIsOnNoNotify(isOnNoNotify);
			}
		}
		_choices.Clear();
		if (_isRadio)
		{
			for (int k = 0; k < _optionPool.listItems.Count; k++)
			{
				UIN_DropdownItem uIN_DropdownItem = _optionPool.listItems.get_Item(k);
				if (uIN_DropdownItem.isOn)
				{
					ui.toggleMain.UniformlySetAllTexts(uIN_DropdownItem.text);
					_choices.Add(k);
					break;
				}
			}
		}
		else
		{
			List<string> list = ListPool<string>.Get();
			bool flag = false;
			for (int l = 0; l < _optionPool.listItems.Count; l++)
			{
				UIN_DropdownItem uIN_DropdownItem2 = _optionPool.listItems.get_Item(l);
				if (uIN_DropdownItem2.isOn)
				{
					if (l == 0)
					{
						flag = true;
					}
					list.Add(uIN_DropdownItem2.text);
					_choices.Add(l);
				}
			}
			string text = null;
			if (list.Count != 0)
			{
				text = ((!flag || !_firstIsAll) ? string.Join(',', list) : list.get_Item(0));
			}
			else
			{
				text = APICommon.GetDropdownEmptyText();
			}
			ui.toggleMain.UniformlySetAllTexts(text);
			ListPool<string>.Put(list);
		}
		if (_isRadio & isOn)
		{
			ui.toggleMain.isOn = false;
		}
		if (!_muteValueChanged)
		{
			onValueChanged?.Invoke(_choices);
			if (_isRadio)
			{
				onRadioValueChanged?.Invoke((_choices.Count > 0) ? _choices.get_Item(0) : (-1));
			}
		}
	}

	private void OnClickBtnDefaultClose()
	{
		ui.toggleMain.isOn = false;
	}

	private void SetViewVisible(bool value)
	{
		ui.btnDefaultClose.gameObject.SetActive(value);
		Vector3 localPosition = ui.dropdownContent.transform.localPosition;
		localPosition.y = (value ? _originalDropdownViewY : 10000f);
		ui.dropdownContent.transform.localPosition = localPosition;
	}

	private void OnToggleMainValueChanged(bool isOn)
	{
		SetViewVisible(isOn);
	}
}
