using System;
using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using GameLogic.Data;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using HttpProto;
using UnityEngine;

namespace GameLogic.UI;

public class UICtrl_SuitUpgradeEchoEntry : MonoBehaviour
{
	public GameObject uiObj_unlocked;

	public GameObject uiObj_preview;

	public GameObject uiObj_closed;

	public UIEventTrigger uiEvent_lock;

	public GameObject uiObj_lockOn;

	public GameObject uiObj_lockOff;

	public UILabel uiLabel_attrCurrent;

	public GameObject uiObj_arrow;

	public UILabel uiLabel_attrPreview;

	public UIEventTrigger uiEvent_costItem;

	public UI2DSprite uiSprite_costItem;

	public UILabel uiLabel_cost;

	public UIEventTrigger uiEvent_unlock;

	public UILabel uiLabel_unlock;

	public GameObject uiObj_rerollEffect;

	public GameObject uiObj_rerollEffectHigh;

	public UI2DSprite uiSprite_icon;

	public UI2DSprite uiSprite_iconPreview;

	private int _index = -1;

	private bool _isVisible;

	private bool _isUnlocked;

	private bool _isLocked;

	private ProtoData_SuitEntry _current;

	private ProtoData_SuitEntry _preview;

	private Action<int> _actionUnlock;

	private Action _actionLockChanged;

	private Func<bool> _funcIsRequesting;

	public void SetUnlockAction(Action<int> actionUnlock)
	{
		_actionUnlock = actionUnlock;
	}

	public void SetLockChangedAction(Action actionLockChanged)
	{
		_actionLockChanged = actionLockChanged;
	}

	public void SetRequestStateFunc(Func<bool> funcIsRequesting)
	{
		_funcIsRequesting = funcIsRequesting;
	}

	public void Refresh(int index, bool isVisible, bool isUnlocked, ProtoData_SuitEntry current, ProtoData_SuitEntry preview, bool keepLockState = false)
	{
		_index = index;
		_isVisible = isVisible;
		_isUnlocked = isVisible & isUnlocked;
		_current = (_isUnlocked ? current : null);
		_preview = (_isUnlocked ? preview : null);
		if (!keepLockState)
		{
			_isLocked = false;
		}
		GLMisc.SetActive(gameObject, _isVisible);
		if (_isVisible)
		{
			GLMisc.SetActive(uiObj_unlocked, _isUnlocked);
			GLMisc.SetActive(uiObj_closed, !_isUnlocked);
			if (_isUnlocked)
			{
				RefreshUnlocked();
			}
			else
			{
				RefreshClosed();
			}
			GLMisc.SetActive(uiObj_rerollEffect, in_enable: false);
			GLMisc.SetActive(uiObj_rerollEffectHigh, in_enable: false);
		}
	}

	public bool GetIsLocked()
	{
		if (_isVisible && _isUnlocked)
		{
			return _isLocked;
		}
		return false;
	}

	public void PlayRerollEffect()
	{
		if (_preview != null)
		{
			GameData_EquipEntry equipSuitEntryData = DataMisc.GetEquipSuitEntryData(_preview.id);
			if (equipSuitEntryData != null && equipSuitEntryData.attr_rare == 3)
			{
				GLMisc.SetActive(uiObj_rerollEffectHigh, in_enable: true);
			}
			else
			{
				GLMisc.SetActive(uiObj_rerollEffect, in_enable: true);
			}
		}
	}

	public bool HasPreview()
	{
		if (_isVisible && _isUnlocked)
		{
			return _preview != null;
		}
		return false;
	}

	public bool GetHasPreview()
	{
		return _preview != null;
	}

	public void CB_Lock()
	{
		if (_isVisible && _isUnlocked && (_funcIsRequesting == null || !_funcIsRequesting()))
		{
			_isLocked = !_isLocked;
			RefreshLockState();
			_actionLockChanged?.Invoke();
		}
	}

	public void CB_Unlock()
	{
		if (_isVisible && !_isUnlocked && (_funcIsRequesting == null || !_funcIsRequesting()))
		{
			_actionUnlock?.Invoke(_index);
		}
	}

	private void RefreshUnlocked()
	{
		bool flag = _preview != null;
		GLMisc.SetActive(uiObj_preview, flag);
		if (_current != null)
		{
			SetEntryContent(uiLabel_attrCurrent, uiSprite_icon, _current);
		}
		else
		{
			if (uiLabel_attrCurrent != null)
			{
				uiLabel_attrCurrent.text = string.Empty;
			}
			GLMisc.SetActive(uiSprite_icon, in_enable: false);
		}
		if (flag)
		{
			SetEntryContent(uiLabel_attrPreview, uiSprite_iconPreview, _preview);
		}
		else
		{
			if (uiLabel_attrPreview != null)
			{
				uiLabel_attrPreview.text = string.Empty;
			}
			GLMisc.SetActive(uiSprite_iconPreview, in_enable: false);
		}
		GLMisc.SetActive(uiObj_arrow, flag);
		RefreshLockState();
	}

	private void RefreshClosed()
	{
		_isLocked = false;
		RefreshLockState();
		if (uiLabel_attrCurrent != null)
		{
			uiLabel_attrCurrent.text = string.Empty;
		}
		if (uiLabel_attrPreview != null)
		{
			uiLabel_attrPreview.text = string.Empty;
		}
		GLMisc.SetActive(uiSprite_icon, in_enable: false);
		GLMisc.SetActive(uiSprite_iconPreview, in_enable: false);
		GLMisc.SetActive(uiObj_preview, in_enable: false);
		GLMisc.SetActive(uiObj_arrow, in_enable: false);
		RefreshCostItem();
	}

	private void RefreshLockState()
	{
		bool flag = _isVisible && _isUnlocked;
		if (uiEvent_lock != null)
		{
			GLMisc.SetActive(uiEvent_lock.gameObject, flag);
		}
		GLMisc.SetActive(uiObj_lockOn, flag && _isLocked);
		GLMisc.SetActive(uiObj_lockOff, flag && !_isLocked);
	}

	public void CB_CostItem()
	{
		List<VecInt2> list = GLMisc.ParseConsumItemList(GlobalConfig.GetStr(GlobalConfigKey.GLOBAL_CONFIG_SUIT_ENTRY_ECHO_ADD_COST));
		CommonUI.ShowItemTips((list.Count > 0) ? list.get_Item(0).x : 0);
	}

	private void SetEntryContent(UILabel label, UI2DSprite iconSprite, ProtoData_SuitEntry entry)
	{
		if (label == null)
		{
			return;
		}
		if (entry == null)
		{
			label.text = string.Empty;
			GLMisc.SetActive(iconSprite, in_enable: false);
			return;
		}
		GameData_EquipEntry equipSuitEntryData = DataMisc.GetEquipSuitEntryData(entry.id);
		bool flag = false;
		if (equipSuitEntryData != null && equipSuitEntryData.attrType == 59)
		{
			string[] array = equipSuitEntryData.value.Split(';');
			if (array.Length >= 1 && int.TryParse(array[0], out var result))
			{
				GameData_Skill data = Singleton<DataHub>.Get().GetData<GameData_Skill>(result);
				string text;
				if (data == null)
				{
					text = string.Empty;
				}
				else
				{
					text = ((!string.IsNullOrEmpty(data.descEffect)) ? data.descEffect : data.desc);
				}
				label.text = text;
				if (data != null && !string.IsNullOrEmpty(data.icon))
				{
					Sprite sprite = LoadEntryIcon(data.icon);
					if (sprite != null && iconSprite != null)
					{
						iconSprite.sprite2D = sprite;
						GLMisc.SetActive(iconSprite, in_enable: true);
						PositionIconNextToLabel(label, iconSprite);
						flag = true;
					}
				}
			}
			else
			{
				label.text = string.Empty;
			}
		}
		else if (equipSuitEntryData != null)
		{
			label.text = GLMisc.GetAttributeTitle(equipSuitEntryData.attrType) + GLMisc.GetAttributeValueText(equipSuitEntryData.attrType, entry.value);
		}
		else
		{
			label.text = GLMisc.GetAttributeTitle(entry.id) + GLMisc.GetAttributeValueText(entry.id, entry.value);
		}
		if (!string.IsNullOrEmpty(label.text) && equipSuitEntryData != null)
		{
			if (equipSuitEntryData.attr_rare == 3)
			{
				label.text = "[ff526f]" + label.text + "[-]";
			}
			else if (equipSuitEntryData.attr_rare == 2)
			{
				label.text = "[ffbf35]" + label.text + "[-]";
			}
		}
		if (!flag)
		{
			GLMisc.SetActive(iconSprite, in_enable: false);
		}
	}

	private Sprite LoadEntryIcon(string iconField)
	{
		if (string.IsNullOrEmpty(iconField))
		{
			return null;
		}
		if (iconField.StartsWith("char_"))
		{
			if (int.TryParse(iconField.Substring(5), out var result))
			{
				GameData_Character data = Singleton<DataHub>.Get().GetData<GameData_Character>(result);
				if (data != null)
				{
					return MonoSingleton<UIAtlasMgr>.Get().CombatPortrait.GetSprite(data.icon);
				}
			}
			return null;
		}
		return MonoSingleton<UIAtlasMgr>.Get().Skill.GetSprite(iconField);
	}

	private void PositionIconNextToLabel(UILabel label, UI2DSprite iconSprite)
	{
		if (!(label == null) && !(iconSprite == null))
		{
			float x = label.transform.localPosition.x - (float)label.width * 0.5f - 34f;
			Vector3 localPosition = iconSprite.transform.localPosition;
			localPosition.x = x;
			iconSprite.transform.localPosition = localPosition;
		}
	}

	private void RefreshCostItem()
	{
		List<VecInt2> list = GLMisc.ParseConsumItemList(GlobalConfig.GetStr(GlobalConfigKey.GLOBAL_CONFIG_SUIT_ENTRY_ECHO_ADD_COST));
		if (list.Count > 0)
		{
			int x = list.get_Item(0).x;
			int y = list.get_Item(0).y;
			if (uiSprite_costItem != null)
			{
				GameData_Item data = Singleton<DataHub>.Get().GetData<GameData_Item>(x);
				uiSprite_costItem.sprite2D = data?.Icon;
			}
			if (uiLabel_cost != null)
			{
				int itemNumber = Singleton<PlayerManager>.Get().Master.PackageSubSystem.GetItemNumber(x);
				uiLabel_cost.text = ((itemNumber >= y) ? (itemNumber + "/" + y) : (CommonColor.WRed(itemNumber) + "/" + y));
			}
		}
	}
}
