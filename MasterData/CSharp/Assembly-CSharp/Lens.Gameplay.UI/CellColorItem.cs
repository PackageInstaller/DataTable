using System.Collections.Generic;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class CellColorItem : UIModule
{
	protected const string GO_SELECT = "go_select";

	protected const string ON_CLICK_BTN = "onClick_btn";

	protected const string TXT_NUM = "txt_num";

	protected const string EMPTY_OBJ = "empty_obj";

	protected const string ANIM_OBJ = "anim_obj";

	protected GameObjectBinderWrapBool m_goSelect;

	protected LButtonBinderWrap<UnityAction> m_onClickBtn;

	protected LTextMeshProUGUIBinderWrap<string> m_txtNum;

	protected GameObjectBinderWrapBool m_emptyObj;

	protected GameObjectBinderWrapBool m_animObj;

	protected const string LIST_COLORS_THREE = "list_colorsThree";

	protected const string LIST_COLORS_FOUR = "list_colorsFour";

	protected const string STOCK_IMAGE = "stock_image";

	protected RectTransform m_listColorsThree;

	protected RectTransform m_listColorsFour;

	protected LImage m_stockImage;

	public int index;

	private bool m_isCustomPreset;

	private bool m_isStocking;

	public bool IsCustomPreset => m_isCustomPreset;

	public bool IsStocking => m_isStocking;

	public override void BindComponent()
	{
		base.BindComponent();
		m_listColorsThree = bind.GetComponent<RectTransform>("list_colorsThree");
		m_listColorsFour = bind.GetComponent<RectTransform>("list_colorsFour");
		m_goSelect = new GameObjectBinderWrapBool("go_select", bind);
		m_onClickBtn = new LButtonBinderWrap<UnityAction>("onClick_btn", bind);
		m_txtNum = new LTextMeshProUGUIBinderWrap<string>("txt_num", bind);
		m_stockImage = bind.GetComponent<LImage>("stock_image");
		if (bind.HasBinder("empty_obj"))
		{
			m_emptyObj = new GameObjectBinderWrapBool("empty_obj", bind);
		}
		if (bind.HasBinder("anim_obj"))
		{
			m_animObj = new GameObjectBinderWrapBool("anim_obj", bind);
		}
	}

	public override void Created()
	{
		m_onClickBtn.Add = OnClicked;
	}

	private void OnClicked()
	{
		if (parent is PageCustomClothes pageCustomClothes)
		{
			if (m_isCustomPreset)
			{
				pageCustomClothes.OnClickCustomColorItem(index);
			}
			else if (m_isStocking)
			{
				pageCustomClothes.OnClickStockItem(index);
			}
			else
			{
				pageCustomClothes.OnClickColorItem(index);
			}
		}
		else if (parent is PageClothesPresetSave pageClothesPresetSave)
		{
			pageClothesPresetSave.OnClickPresetCell(index);
		}
	}

	public void SetData(int colorId, int id, bool isCustomPreset = false)
	{
		index = id;
		m_isCustomPreset = isCustomPreset;
		m_txtNum.Value = id.ToString();
		TDColorFormula data = TDBaseTable<TDColorFormulaTable, TDColorFormula, int>.GetData(colorId);
		List<Color> list = new List<Color>();
		AddColor(list, data.color1);
		AddColor(list, data.color2);
		AddColor(list, data.color3);
		AddColor(list, data.color4);
		RectTransform rectTransform = null;
		if (list.Count == 3)
		{
			m_listColorsThree.gameObject.SetActive(value: true);
			m_listColorsFour.gameObject.SetActive(value: false);
			rectTransform = m_listColorsThree;
		}
		else if (list.Count == 4)
		{
			m_listColorsThree.gameObject.SetActive(value: false);
			m_listColorsFour.gameObject.SetActive(value: true);
			rectTransform = m_listColorsFour;
		}
		else
		{
			m_listColorsThree.gameObject.SetActive(value: false);
			m_listColorsFour.gameObject.SetActive(value: false);
			MJLog.LogError("配色方案配置错误", colorId);
		}
		m_stockImage?.gameObject.SetActive(value: false);
		if (!(rectTransform != null))
		{
			return;
		}
		for (int i = 0; i < list.Count; i++)
		{
			Transform child = rectTransform.GetChild(i + 1);
			if (child != null)
			{
				LImage component = child.GetComponent<LImage>();
				if (component != null)
				{
					component.color = list.get_Item(i);
				}
			}
		}
	}

	public void SetDataByColors(List<string> hexColors, int id, bool isCustomPreset = false)
	{
		index = id;
		m_isCustomPreset = isCustomPreset;
		m_isStocking = false;
		m_txtNum.Value = id.ToString();
		List<Color> list = new List<Color>();
		foreach (string hexColor in hexColors)
		{
			if (ColorUtility.TryParseHtmlString(hexColor, out var color))
			{
				list.Add(color);
			}
		}
		RectTransform rectTransform = null;
		if (bind.HasBinder("empty_obj"))
		{
			m_emptyObj.Value = false;
		}
		if (bind.HasBinder("anim_obj"))
		{
			m_animObj.Value = true;
		}
		if (list.Count == 3)
		{
			m_listColorsThree.gameObject.SetActive(value: true);
			m_listColorsFour.gameObject.SetActive(value: false);
			rectTransform = m_listColorsThree;
		}
		else if (list.Count == 4)
		{
			m_listColorsThree.gameObject.SetActive(value: false);
			m_listColorsFour.gameObject.SetActive(value: true);
			rectTransform = m_listColorsFour;
		}
		else
		{
			m_listColorsThree.gameObject.SetActive(value: false);
			m_listColorsFour.gameObject.SetActive(value: false);
			if (bind.HasBinder("empty_obj"))
			{
				m_emptyObj.Value = true;
			}
			if (bind.HasBinder("anim_obj"))
			{
				m_animObj.Value = false;
			}
		}
		m_stockImage?.gameObject.SetActive(value: false);
		if (!(rectTransform != null))
		{
			return;
		}
		for (int i = 0; i < list.Count; i++)
		{
			Transform child = rectTransform.GetChild(i + 1);
			if (child != null)
			{
				LImage component = child.GetComponent<LImage>();
				if (component != null)
				{
					component.color = list.get_Item(i);
				}
			}
		}
	}

	public void SetStockingColor(int idx, int stockId)
	{
		m_isStocking = true;
		m_isCustomPreset = false;
		TDClothingStocking data = TDBaseTable<TDClothingStockingTable, TDClothingStocking, int>.GetData(stockId);
		if (!string.IsNullOrEmpty(data.color))
		{
			ColorUtility.TryParseHtmlString(data.color, out var color);
			m_stockImage.color = color;
		}
		index = idx;
		m_stockImage?.gameObject.SetActive(value: true);
		m_listColorsThree.gameObject.SetActive(value: false);
		m_listColorsFour.gameObject.SetActive(value: false);
	}

	public void SetSelected(bool isSelected)
	{
		m_goSelect.Value = isSelected;
	}

	public void SetEmpty(int presetKey)
	{
		index = presetKey;
		m_isCustomPreset = true;
		m_listColorsThree.gameObject.SetActive(value: false);
		m_listColorsFour.gameObject.SetActive(value: false);
		m_stockImage?.gameObject.SetActive(value: false);
		m_goSelect.Value = false;
		if (bind.HasBinder("empty_obj"))
		{
			m_emptyObj.Value = true;
		}
		if (bind.HasBinder("anim_obj"))
		{
			m_animObj.Value = false;
		}
		m_txtNum.Value = presetKey.ToString();
	}

	private void AddColor(List<Color> colors, string colorStr)
	{
		if (!string.IsNullOrEmpty(colorStr) && ColorUtility.TryParseHtmlString(colorStr, out var color))
		{
			colors.Add(color);
		}
	}
}
