using System;
using System.Collections.Generic;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace Lens.Gameplay.UI;

public class CellBottomGamepadCut : UIModule
{
	protected const string TXT_TIP = "txt_tip";

	protected const string TXT_TIP_LONG = "txt_tipLong";

	protected const string GO_TXT_TIP = "go_txt_tip";

	protected const string GO_TXT_TIP_LONG = "go_txt_tipLong";

	protected LTextMeshProUGUIBinderWrap<string> m_txtTip;

	protected LTextMeshProUGUIBinderWrap<string> m_txtTipLong;

	protected GameObjectBinderWrapBool m_goTxtTip;

	protected GameObjectBinderWrapBool m_goTxtTipLong;

	protected const string KEY_LIST_RECT = "keyListRect";

	protected const string LAYOUT = "layout";

	protected const string KEY_LIST = "keyList";

	protected RectTransform m_keyListRect;

	protected HorizontalLayoutGroup m_layout;

	protected LList m_keyList;

	private CellBottomGamepadCutParam m_param;

	private List<SingleShortcutParams> m_singleShortcutParamsList;

	private TableComponent<CellShortcutKey> m_cellShortcutKey;

	public Action onContentChanged;

	public override void BindComponent()
	{
		base.BindComponent();
		m_keyListRect = bind.GetComponent<RectTransform>("keyListRect");
		m_layout = bind.GetComponent<HorizontalLayoutGroup>("layout");
		m_keyList = bind.GetComponent<LList>("keyList");
		m_txtTip = new LTextMeshProUGUIBinderWrap<string>("txt_tip", bind);
		m_txtTipLong = new LTextMeshProUGUIBinderWrap<string>("txt_tipLong", bind);
		m_goTxtTip = new GameObjectBinderWrapBool("go_txt_tip", bind);
		m_goTxtTipLong = new GameObjectBinderWrapBool("go_txt_tipLong", bind);
	}

	public override void Created()
	{
		m_keyList.onAddHandler = OnAddShortcut;
		m_cellShortcutKey = AddComponent<TableComponent<CellShortcutKey>>();
	}

	public override void OnOpen()
	{
		ExternalManager.AddEvent(EExternalEventType.ControlSchemeChange, OnControlSchemeChange);
	}

	public override void OnClose()
	{
		m_singleShortcutParamsList?.Clear();
		ExternalManager.RemoveEvent(EExternalEventType.ControlSchemeChange, OnControlSchemeChange);
	}

	public void Init(CellBottomGamepadCutParam cellParam)
	{
		List<string> list = cellParam?.inputActionNames;
		if (list == null || list.Count <= 0)
		{
			return;
		}
		m_param = cellParam;
		if (m_singleShortcutParamsList == null)
		{
			m_singleShortcutParamsList = new List<SingleShortcutParams>();
		}
		else
		{
			m_singleShortcutParamsList.Clear();
		}
		for (int i = 0; i < m_param.inputActionNames.Count * 2; i++)
		{
			SingleShortcutParams singleShortcutParams = new SingleShortcutParams();
			if (i % 2 == 0)
			{
				singleShortcutParams.guideViewType = EShortcutGuideType.txtTip;
				singleShortcutParams.keyDesc = ((i == 0) ? "/" : m_param.separators.get_Item(i / 2 - 1));
			}
			else
			{
				singleShortcutParams.guideViewType = EShortcutGuideType.keyBg;
			}
			m_singleShortcutParamsList.Add(singleShortcutParams);
		}
		TDWords data = TDWordsTable.GetData(m_param.textKey);
		m_singleShortcutParamsList.get_Item(0).keyDesc = ((!(data != null)) ? m_param.textKey : data.words?.value);
		OnControlSchemeChange(null);
	}

	public void SetLayoutChildAlignment(TextAnchor alignment)
	{
		if (m_layout != null)
		{
			m_layout.childAlignment = alignment;
		}
	}

	public void SetKeyListLast(bool last)
	{
		if (!(m_keyListRect == null))
		{
			if (last)
			{
				m_keyListRect.SetAsLastSibling();
			}
			else
			{
				m_keyListRect.SetAsFirstSibling();
			}
		}
	}

	private void OnControlSchemeChange(BaseEventArgs args)
	{
		List<string> list = m_param?.inputActionNames;
		if (list == null || list.Count <= 0 || !InputManager.IsEnableGamePad)
		{
			return;
		}
		if (m_param.inputActionNames.Count * 2 - 1 == m_singleShortcutParamsList.Count)
		{
			TDWords data = TDWordsTable.GetData(m_param.textKey);
			m_singleShortcutParamsList.Insert(0, new SingleShortcutParams
			{
				keyDesc = ((!(data != null)) ? m_param.textKey : data.words?.value)
			});
		}
		int num = 1;
		foreach (string inputActionName in m_param.inputActionNames)
		{
			if (num >= m_singleShortcutParamsList.Count)
			{
				break;
			}
			InputAction action = InputManager.GetAction(inputActionName);
			if (action != null)
			{
				ReadOnlySpan<char> span = InputManager.GetActionName(action);
				int num2 = span.IndexOf('|');
				if (num2 < 0)
				{
					num2 = span.Length;
				}
				m_singleShortcutParamsList.get_Item(num).keyDesc = span.Slice(0, num2).ToString();
				if (InputManager.DoesGamepadInputBindingIsHold(action))
				{
					m_singleShortcutParamsList.get_Item(num).guideViewType = EShortcutGuideType.keyLong;
				}
			}
			else
			{
				m_singleShortcutParamsList.get_Item(num).keyDesc = inputActionName;
			}
			m_singleShortcutParamsList.get_Item(num).keyCode = inputActionName;
			num += 2;
		}
		RefreshGamepad();
	}

	private void RefreshGamepad()
	{
		if (m_singleShortcutParamsList.Count > 0)
		{
			RefreshShow();
		}
	}

	private void RefreshShow()
	{
		bool num = m_singleShortcutParamsList.Count > 1 && (m_singleShortcutParamsList.get_Item(1).guideViewType == EShortcutGuideType.keyLong || m_singleShortcutParamsList.get_Item(1).guideViewType == EShortcutGuideType.keyDouble);
		string keyDesc = m_singleShortcutParamsList.get_Item(0).keyDesc;
		if (num)
		{
			m_goTxtTip.Value = false;
			m_goTxtTipLong.Value = true;
			m_txtTipLong.Value = keyDesc;
		}
		else
		{
			m_goTxtTip.Value = true;
			m_goTxtTipLong.Value = false;
			m_txtTip.Value = keyDesc;
		}
		m_singleShortcutParamsList.RemoveAt(0);
		int count = m_singleShortcutParamsList.Count;
		m_keyList.totalCount = count;
		m_keyList.ReloadData();
		onContentChanged?.Invoke();
	}

	private void OnAddShortcut(GameObject go, int index, bool _)
	{
		m_cellShortcutKey.Spawn(go, index).Refresh(m_singleShortcutParamsList.get_Item(index));
	}
}
