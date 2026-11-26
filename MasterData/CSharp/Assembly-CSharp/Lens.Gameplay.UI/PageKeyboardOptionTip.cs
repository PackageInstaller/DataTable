using System.Collections.Generic;
using Azur.Gameplay;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using Lens.Gameplay.Setting;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Lens.Gameplay.UI;

[CSPage("PageKeyboardOptionTip")]
public class PageKeyboardOptionTip : Page
{
	private const string SET_LIST = "setList";

	private LListBinderModuleWrap<CellKeyboardOptionSwitch> m_setList;

	private const string MODULE_COMMON_TIP_MEDIUM = "moduleCommonTipMedium";

	private RectTransform m_moduleCommonTipMedium;

	private ModuleCommonTipBase m_moduleCommonTipBase;

	private KeyboardOptionTipParams param;

	private List<(SettingType, string, string, bool)> listData = new List<(SettingType, string, string, bool)>();

	private bool isConfirm;

	public override void BindComponent()
	{
		base.BindComponent();
		m_moduleCommonTipMedium = bind.GetComponent<RectTransform>("moduleCommonTipMedium");
		m_setList = new LListBinderModuleWrap<CellKeyboardOptionSwitch>("setList", bind, this);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_setList.Dispose();
	}

	public override void Created()
	{
		m_moduleCommonTipBase = AddModule<ModuleCommonTipBase, GameObject>(this, m_moduleCommonTipMedium.gameObject);
		param = options as KeyboardOptionTipParams;
		m_setList.SetOnAddAction((GameObject obj, int index, bool ani, CellKeyboardOptionSwitch cell) =>
		{
			cell.SetData(listData.get_Item(index));
		});
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		InitCommonTipModule();
		SetListData();
	}

	public override void OnClose()
	{
		base.OnClose();
		if (param != null)
		{
			if (isConfirm)
			{
				param.onConfirmClose?.Invoke();
			}
			else
			{
				param.onCancelClose?.Invoke();
			}
		}
	}

	private void SetListData()
	{
		listData.Clear();
		string text = "";
		string text2 = "";
		foreach (SettingType item in param.from)
		{
			if (SettingKeyMap.TryGet(item, out var info))
			{
				string action = info.Action;
				int index = info.Index;
				InputAction action2 = InputManager.GetAction(action);
				action2.IsVector2();
				text = InputManager.GetKeyDesc(action2, index);
			}
		}
		foreach (SettingType item2 in param.to)
		{
			if (SettingKeyMap.TryGet(item2, out var info2))
			{
				string action3 = info2.Action;
				int index2 = info2.Index;
				InputAction action4 = InputManager.GetAction(action3);
				action4.IsVector2();
				text2 = InputManager.GetKeyDesc(action4, index2);
			}
		}
		foreach (SettingType item3 in param.from)
		{
			if (TDOptionDataTable.isActive(TDBaseTable<TDOptionDataTable, TDOptionData, int>.GetData((int)item3)) != 0)
			{
				listData.Add((item3, text, text2, true));
			}
		}
		foreach (SettingType item4 in param.to)
		{
			if (TDOptionDataTable.isActive(TDBaseTable<TDOptionDataTable, TDOptionData, int>.GetData((int)item4)) != 0)
			{
				listData.Add((item4, text2, text, false));
			}
		}
		m_setList.Count = listData.Count;
	}

	public void InitCommonTipModule()
	{
		ModuleCommonTipBase.ModuleCommonTipBaseParams moduleCommonTipBaseParams = new ModuleCommonTipBase.ModuleCommonTipBaseParams();
		moduleCommonTipBaseParams.txtTitle = TDWordsTable.GetValue("notice_option_modify");
		moduleCommonTipBaseParams.txtCancel = null;
		moduleCommonTipBaseParams.txtConfirm = null;
		moduleCommonTipBaseParams.hideConfirm = false;
		moduleCommonTipBaseParams.hideCancel = false;
		m_moduleCommonTipBase.SetInitModule(moduleCommonTipBaseParams);
		m_moduleCommonTipBase.SetGeneralCallBack(OnClickCancel, OnClickConfirm, OnClickCancel, OnClickCancel);
	}

	private void OnClickCancel()
	{
		isConfirm = false;
		UIManager.Close<PageKeyboardOptionTip>();
	}

	private void OnClickConfirm()
	{
		isConfirm = true;
		ConfirmChangeKey();
		foreach (SettingType item in param.from)
		{
			GameSettingManager.RefreshUI(item);
		}
		foreach (SettingType item2 in param.to)
		{
			GameSettingManager.RefreshUI(item2);
		}
		UIManager.Close<PageKeyboardOptionTip>();
	}

	private void ConfirmChangeKey()
	{
		List<(string, int)> list = new List<(string, int)>();
		List<(string, int)> list2 = new List<(string, int)>();
		string text = "";
		string text2 = "";
		foreach (SettingType item in param.from)
		{
			if (SettingKeyMap.TryGet(item, out var info))
			{
				string action = info.Action;
				int index = info.Index;
				InputAction action2 = InputManager.GetAction(action);
				list.Add((action, index));
				string effectivePath = action2.bindings.get_Item(index).effectivePath;
				if (string.IsNullOrEmpty(text))
				{
					text = effectivePath;
				}
				if (text != effectivePath)
				{
					MJLog.LogError("fromPath != path {0} {1}", text, effectivePath, ELogModule.Lua);
				}
			}
		}
		foreach (SettingType item2 in param.to)
		{
			if (SettingKeyMap.TryGet(item2, out var info2))
			{
				string action3 = info2.Action;
				int index2 = info2.Index;
				InputAction action4 = InputManager.GetAction(action3);
				list2.Add((action3, index2));
				string effectivePath2 = action4.bindings.get_Item(index2).effectivePath;
				if (string.IsNullOrEmpty(text2))
				{
					text2 = effectivePath2;
				}
				if (text2 != effectivePath2)
				{
					MJLog.LogError("toPath != path {0} {1}", text2, effectivePath2, ELogModule.Lua);
				}
			}
		}
		foreach (var (actionName, bindingIndex) in list)
		{
			SettingKeyMap.ApplyKeyboardBindingOverride(actionName, bindingIndex, text2);
		}
		foreach (var (actionName2, bindingIndex2) in list2)
		{
			SettingKeyMap.ApplyKeyboardBindingOverride(actionName2, bindingIndex2, text);
		}
	}
}
