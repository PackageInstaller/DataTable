using System.Collections.Generic;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using Lens.Gameplay.Managers;
using UnityEngine;
using UnityEngine.UI;
using XLua;

namespace Lens.Gameplay.UI;

public class CellPetEggInfoProbability : UIModule
{
	private const string TXT_PROBABILITY_VALUE = "txtProbabilityValue";

	private const string LIST_ICON_BAG = "listIconBag";

	private const string SIZE_ITEM_ROOT = "sizeItemRoot";

	private const string SIZE_SELF = "sizeSelf";

	private LTextMeshProUGUIBinderWrap<string> m_txtProbabilityValue;

	private LListBinderModuleWrap<CellPetExpItem> m_iconBagItemList;

	private RectTransformBinderWrapVector2 m_rectSizeSelf;

	private RectTransformBinderWrapVector2 m_rectSizeItemRoot;

	private const string LAYOUT_ITEM_ROOT = "layoutItemRoot";

	private GridLayoutGroup m_gridLayoutGroup;

	private readonly List<int> m_petIdList = new List<int>();

	private const int ITEM_TYPE = 5;

	public override void BindComponent()
	{
		base.BindComponent();
		m_txtProbabilityValue = new LTextMeshProUGUIBinderWrap<string>("txtProbabilityValue", bind);
		m_iconBagItemList = new LListBinderModuleWrap<CellPetExpItem>("listIconBag", bind, this);
		m_rectSizeSelf = new RectTransformBinderWrapVector2("sizeSelf", bind);
		m_rectSizeItemRoot = new RectTransformBinderWrapVector2("sizeItemRoot", bind);
		m_gridLayoutGroup = bind.GetComponent<GridLayoutGroup>("layoutItemRoot");
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_iconBagItemList.Dispose();
	}

	public override void Created()
	{
		m_iconBagItemList.SetOnAddAction(OnIconBagItemAdd);
	}

	private void OnIconBagItemAdd(GameObject go, int index, bool isNew, CellPetExpItem cell)
	{
		if (cell != null && index >= 0 && index < m_petIdList.Count)
		{
			int t = m_petIdList.get_Item(index);
			LuaTable t2 = LuaManager.GetLuaEnv().NewTable();
			bool t3 = false;
			cell.scriptObject.DoAction("setSimpleContent", t, t3, t2);
		}
	}

	public void SetData(CellPetEggInfoProbabilityParam param)
	{
		float num = (float)param.probValue / 100f;
		TDEggPooltype data = TDBaseTable<TDEggPooltypeTable, TDEggPooltype, int>.GetData(param.poolId);
		m_petIdList.Clear();
		foreach (List<int> item in data.poolTypeProb)
		{
			m_petIdList.Add(item.get_Item(0));
		}
		m_txtProbabilityValue.Value = $"{num:F2}%";
		m_iconBagItemList.Count = m_petIdList.Count;
	}
}
