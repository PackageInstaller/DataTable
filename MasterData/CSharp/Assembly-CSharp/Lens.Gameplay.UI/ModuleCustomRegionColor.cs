using System;
using System.Collections.Generic;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.Extension;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.World.Tools;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class ModuleCustomRegionColor : UIModule
{
	private const string CUSTOM_COLOR_TITLE = "custom_color_title";

	private const string CUSTOM_COLOR_QUICK = "custom_color_quick";

	private const string CUSTOM_COLOR_ANIM = "custom_color_anim";

	private const string MODULE_CUSTOM_COLOR = "module_custom_color";

	private const string SAVE_BTN = "save_btn";

	private const string CANCEL_BTN = "cancel_btn";

	private const string EYE_TOGGLE = "eye_toggle";

	private const string SYNC_TOGGLE = "sync_toggle";

	private const string EYE_TOGGLE_RECT = "eye_toggle_rect";

	private const string SYNC_TOGGLE_RECT = "sync_toggle_rect";

	private LList m_quickColorList;

	private Animation m_customColorAnim;

	private LToggle m_eyeToggle;

	private LToggle m_syncToggle;

	private RectTransform m_eyeToggleRect;

	private RectTransform m_syncToggleRect;

	private LListBinderModuleWrap<CellCustomTitle> m_regionTitleList;

	private UIBindingBinderWrap<ModuleCustomColor> m_customColorWrap;

	private LButtonBinderWrap<UnityAction> m_saveBtn;

	private LButtonBinderWrap<UnityAction> m_cancelBtn;

	private List<string> m_mapRegion2ColorTitle = new List<string>();

	private List<string> m_curMapRegion2ColorStr = new List<string>();

	private List<CellCustomTitle> m_customTitleList = new List<CellCustomTitle>(5);

	private int curSelectedId;

	private Action<int, string> m_onColorChanged;

	private Action m_onSaveCallback;

	private Action m_onCancelCallback;

	private List<string> m_mapRightEyeRegion2ColorStr = new List<string>();

	private int curRightEyeRegion = -1;

	private bool m_isEye;

	private bool m_isSync;

	private bool m_isRightEye;

	private Action<bool> m_onSyncEyeToggle;

	private Action<bool> m_onRightEyeToggle;

	private List<string> recommandColorList;

	public override void BindComponent()
	{
		base.BindComponent();
		m_quickColorList = bind.GetComponent<LList>("custom_color_quick");
		m_customColorAnim = bind.GetComponent<Animation>("custom_color_anim");
		m_eyeToggle = bind.GetComponent<LToggle>("eye_toggle");
		m_eyeToggle.onValueChanged.AddListener(OnEyeToggle);
		m_syncToggle = bind.GetComponent<LToggle>("sync_toggle");
		m_syncToggle.onValueChanged.AddListener(OnSyncToggle);
		m_eyeToggleRect = bind.GetComponent<RectTransform>("eye_toggle_rect");
		m_syncToggleRect = bind.GetComponent<RectTransform>("sync_toggle_rect");
		m_regionTitleList = new LListBinderModuleWrap<CellCustomTitle>("custom_color_title", bind, this);
		m_customColorWrap = new UIBindingBinderWrap<ModuleCustomColor>("module_custom_color", bind, this);
		m_saveBtn = new LButtonBinderWrap<UnityAction>("save_btn", bind);
		m_cancelBtn = new LButtonBinderWrap<UnityAction>("cancel_btn", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_regionTitleList.Dispose();
	}

	public override void Created()
	{
		m_quickColorList.onAddHandler = OnAddQuickColor;
		m_saveBtn.Add = OnClickSaveBtn;
		m_cancelBtn.Add = OnClickCancelBtn;
		m_customColorWrap.Value.scriptObject.DoAction<Action<string>>("SetOnColorChange", OnCustomColorChanged);
		m_customColorWrap.Value.scriptObject.DoAction("onColorCircleChange", 220, 250);
	}

	public override void OnShow()
	{
		base.OnShow();
		if (m_customColorAnim != null)
		{
			if (AppConfigManager.IsMobilePlatformForUI)
			{
				m_customColorAnim.Play("anim_mod_custom_panel_ex_photo");
			}
			else
			{
				m_customColorAnim.Play("anim_mod_custom_panel_ex");
			}
		}
	}

	public void SetColorSettings(ModuleCustomRegionColorOptions options)
	{
		m_curMapRegion2ColorStr = options.mapRegion2ColorStr;
		m_mapRegion2ColorTitle = options.mapRegion2TitleStr;
		m_onColorChanged = options.OnColorChanged;
		m_onSaveCallback = options.SaveCallback;
		m_onCancelCallback = options.CancelCallback;
		curSelectedId = ((options.curRegion != -1) ? options.curRegion : 0);
		m_isEye = options.isEye;
		m_isSync = options.isSync;
		m_isRightEye = options.isRightEye;
		m_onSyncEyeToggle = options.OnSyncEyeToggle;
		m_onRightEyeToggle = options.OnRightEyeToggle;
		m_mapRightEyeRegion2ColorStr = options.mapRightEyeRegion2ColorStr;
		curRightEyeRegion = (options.isRightEye ? options.curRegion : 0);
		m_regionTitleList.SetOnAddAction(OnAddCellCustomTitle);
		RefreshEyeView();
		GenerateColorTitle();
		for (int i = 0; i < m_customTitleList.Count; i++)
		{
			m_customTitleList.get_Item(i).SetIsSelected(i == curSelectedId);
		}
		GenerateQuickColorList();
		UpdateColorPalette(m_isRightEye ? m_mapRightEyeRegion2ColorStr.get_Item(curSelectedId) : m_curMapRegion2ColorStr.get_Item(curSelectedId));
	}

	private void RefreshEyeView()
	{
		m_eyeToggleRect.gameObject.SetActive(m_isEye);
		m_eyeToggle.isOn = !m_isRightEye;
		m_syncToggleRect.gameObject.SetActive(m_isEye);
		m_syncToggle.isOn = m_isSync;
	}

	private void GenerateColorTitle()
	{
		m_customTitleList.Clear();
		int count = m_curMapRegion2ColorStr.Count;
		if (m_isRightEye)
		{
			count = m_mapRightEyeRegion2ColorStr.Count;
		}
		m_regionTitleList.Count = count;
	}

	public void OnAddCellCustomTitle(GameObject go, int index, bool isNew, CellCustomTitle cell)
	{
		List<string> list = (m_isRightEye ? m_mapRightEyeRegion2ColorStr : m_curMapRegion2ColorStr);
		if (list.Count <= index)
		{
			return;
		}
		string text = list.get_Item(index);
		if (text.StartsWith("#"))
		{
			text = text.Substring(1);
		}
		if (m_customTitleList.Count <= index)
		{
			m_customTitleList.Add(cell);
		}
		else
		{
			m_customTitleList.set_Item(index, cell);
		}
		cell.SetTitle(index, text, m_mapRegion2ColorTitle.get_Item(index), (int id) =>
		{
			curSelectedId = id;
			foreach (CellCustomTitle customTitle in m_customTitleList)
			{
				if (customTitle.ColorId == curSelectedId)
				{
					customTitle.SetIsSelected(isSelected: true);
				}
				else
				{
					customTitle.SetIsSelected(isSelected: false);
				}
			}
			UpdateColorPalette(m_isRightEye ? m_mapRightEyeRegion2ColorStr.get_Item(curSelectedId) : m_curMapRegion2ColorStr.get_Item(curSelectedId));
		});
	}

	private void OnCustomColorChanged(string colorStr)
	{
		m_onColorChanged?.Invoke(curSelectedId, colorStr);
		List<string> list = (m_isRightEye ? m_mapRightEyeRegion2ColorStr : m_curMapRegion2ColorStr);
		list.set_Item(curSelectedId, colorStr);
		if (m_isSync)
		{
			(m_isRightEye ? m_curMapRegion2ColorStr : m_mapRightEyeRegion2ColorStr).set_Item(curSelectedId, colorStr);
		}
		if (m_customTitleList.Count > curSelectedId)
		{
			m_customTitleList.get_Item(curSelectedId).SetColor(list.get_Item(curSelectedId));
		}
	}

	private void GenerateQuickColorList()
	{
		if (recommandColorList == null)
		{
			recommandColorList = new List<string>();
			foreach (KeyValuePair<int, TDWardrobeRecommendColors> item in TDBaseTable<TDWardrobeRecommendColorsTable, TDWardrobeRecommendColors, int>.GetInstance())
			{
				recommandColorList.Add(item.Value.color);
			}
		}
		m_quickColorList.totalCount = recommandColorList.Count;
		m_quickColorList.ReloadData();
	}

	private void OnAddQuickColor(GameObject go, int index, bool isAnim)
	{
		string text = recommandColorList.get_Item(index);
		if (text != "")
		{
			if (!text.StartsWith("#"))
			{
				text = "#" + text;
			}
			ColorUtility.TryParseHtmlString(text, out var color);
			Transform transform = go.transform.FindInChildren("square", includeHidden: true);
			if (transform != null)
			{
				transform.gameObject.TryGetComponent<LImage>().color = color;
			}
		}
		LButton lButton = go.TryGetComponent<LButton>();
		lButton.onClick.RemoveAllListeners();
		lButton.onClick.AddListener(() =>
		{
			UpdateColorPalette(recommandColorList.get_Item(index));
		});
	}

	private void UpdateColorPalette(string color)
	{
		if (color.StartsWith("#"))
		{
			color = color.Substring(1);
		}
		m_customColorWrap.Value.scriptObject.DoAction("setColorByStr", color);
	}

	private void OnClickCancelBtn()
	{
		m_onCancelCallback?.Invoke();
	}

	private void OnClickSaveBtn()
	{
		m_onSaveCallback?.Invoke();
	}

	private void OnSyncToggle(bool isOn)
	{
		m_isSync = isOn;
		m_onSyncEyeToggle(m_isSync);
		if (m_isSync)
		{
			if (m_isRightEye)
			{
				m_curMapRegion2ColorStr = m_mapRightEyeRegion2ColorStr.Clone();
			}
			else
			{
				m_mapRightEyeRegion2ColorStr = m_curMapRegion2ColorStr.Clone();
			}
		}
	}

	private void OnEyeToggle(bool isOn)
	{
		m_isRightEye = !isOn;
		curSelectedId = 0;
		GenerateColorTitle();
		m_onRightEyeToggle(m_isRightEye);
	}
}
