using System.Collections.Generic;
using Azur.Gameplay.UI;
using Gameplay.Utility;
using Lens.Framework.UI;
using Lens.Framework.Utility;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class CellScienceTreeGroup : UIModule
{
	public class CellScienceTreeGroupData
	{
		public int gridX;

		public PageHomeScienceMain.TechTreeGroup group;
	}

	private const string LEVEL_ACTIVE = "levelActive";

	private const string LEVEL_BG = "levelBg";

	private const string BG_BOTTOM = "bgBottom";

	private const string BOTTOM_ACTIVE = "bottomActive";

	private const string END_IMG_ACTIVE = "endImgActive";

	private GameObjectBinderWrapBool m_levelActive;

	private LImageBinderWrap<string> m_levelBg;

	private LImageBinderWrap<string> m_bgBottom;

	private GameObjectBinderWrapBool m_bottomActive;

	private GameObjectBinderWrapBool m_endImgActive;

	private const string LINES_ROOT = "linesRoot";

	private const string ITEMS_ROOT = "itemsRoot";

	private const string LEVEL = "level";

	private const string LEVEL_MAT_REPLACER = "levelMatReplacer";

	private const string LEVEL_DESC = "levelDesc";

	private const string TXT_BOTTOM = "txt_bottom";

	private RectTransform m_linesRoot;

	private RectTransform m_itemsRoot;

	private LTextMeshProUGUI m_level;

	private LImageMaterialReplacer m_levelMatReplacer;

	private LTextMeshProUGUI m_levelDesc;

	private LTextMeshProUGUI m_txtBottom;

	private static readonly string[] LevelTypeColor = new string[3] { "#b98f7b", "#9ea37d", "#88a5b7" };

	private static readonly string[] LevelTypeOutLineColor = new string[3] { "#e3d1cc", "#e1e0c7", "#ccd9e3" };

	private static readonly string[] bottomTextColor = new string[3] { "#c19589", "#a4a780", "#8ea5bc" };

	private static readonly string[] LevelTypeBG = new string[3] { "Assets/Arts/UI/Page/HomeScience/tex_home_technology02_bg_07.png", "Assets/Arts/UI/Page/HomeScience/tex_home_technology02_bg_06.png", "Assets/Arts/UI/Page/HomeScience/tex_home_technology02_bg_08.png" };

	private static readonly string[] LevelTypeBottom = new string[3] { "Assets/Arts/UI/Page/HomeScience/tex_home_technology02_bg_04.png", "Assets/Arts/UI/Page/HomeScience/tex_home_technology02_bg_03.png", "Assets/Arts/UI/Page/HomeScience/tex_home_technology02_bg_05.png" };

	public PageHomeScienceMain page;

	private List<CellScienceTreeItemData> m_itemDataList;

	private List<CellScienceTreeLineData> m_lineDataList;

	private Dictionary<int, CellScienceTreeLine> m_lines = new Dictionary<int, CellScienceTreeLine>();

	private Dictionary<int, CellScienceTreeItemBase> m_items = new Dictionary<int, CellScienceTreeItemBase>();

	private readonly List<CellScienceTreeLine> m_createdLines = new List<CellScienceTreeLine>();

	private readonly List<CellScienceTreeItemBase> m_createdItems = new List<CellScienceTreeItemBase>();

	private bool cellCreated;

	private int m_gridX;

	protected CellScienceTreeItemData topCellData;

	public CellScienceTreeGroupData data { get; private set; }

	public override void BindComponent()
	{
		base.BindComponent();
		m_linesRoot = bind.GetComponent<RectTransform>("linesRoot");
		m_itemsRoot = bind.GetComponent<RectTransform>("itemsRoot");
		m_level = bind.GetComponent<LTextMeshProUGUI>("level");
		m_levelMatReplacer = bind.GetComponent<LImageMaterialReplacer>("levelMatReplacer");
		m_levelDesc = bind.GetComponent<LTextMeshProUGUI>("levelDesc");
		m_txtBottom = bind.GetComponent<LTextMeshProUGUI>("txt_bottom");
		m_levelActive = new GameObjectBinderWrapBool("levelActive", bind);
		m_levelBg = new LImageBinderWrap<string>("levelBg", bind);
		m_bgBottom = new LImageBinderWrap<string>("bgBottom", bind);
		m_bottomActive = new GameObjectBinderWrapBool("bottomActive", bind);
		m_endImgActive = new GameObjectBinderWrapBool("endImgActive", bind);
	}

	public override void Created()
	{
		page = parent as PageHomeScienceMain;
	}

	public void Refresh(CellScienceTreeGroupData data, bool forceRebuildCell = false)
	{
		if (forceRebuildCell && data != null && data == this.data && cellCreated)
		{
			forceRebuildCell = false;
		}
		if (forceRebuildCell)
		{
			Clear();
		}
		this.data = data;
		m_gridX = data?.gridX ?? 0;
		InitCell();
		Refresh();
	}

	private void InitCell()
	{
		if (!page.itemDataByGridX.TryGetValue(m_gridX, out var value))
		{
			return;
		}
		m_itemDataList = value;
		if (!page.lineDataByGridX.TryGetValue(m_gridX, out var value2))
		{
			return;
		}
		m_lineDataList = value2;
		if (cellCreated)
		{
			return;
		}
		ClearResidualChildren();
		topCellData = null;
		cellCreated = true;
		foreach (CellScienceTreeItemData itemData in m_itemDataList)
		{
			CellScienceTreeItemBase cellScienceTreeItemBase;
			switch (itemData.type)
			{
			case PageHomeScienceMain.TechTreeNodeType.Tire1Left:
			case PageHomeScienceMain.TechTreeNodeType.Tire1Right:
				cellScienceTreeItemBase = page.node1Pool.Get();
				break;
			case PageHomeScienceMain.TechTreeNodeType.Tire2:
				cellScienceTreeItemBase = page.node2Pool.Get();
				break;
			case PageHomeScienceMain.TechTreeNodeType.Tire3Buff:
				cellScienceTreeItemBase = page.node3bPool.Get();
				break;
			case PageHomeScienceMain.TechTreeNodeType.Tire3Product:
				cellScienceTreeItemBase = page.node3pPool.Get();
				topCellData = itemData;
				break;
			default:
				cellScienceTreeItemBase = null;
				break;
			}
			if (cellScienceTreeItemBase != null)
			{
				cellScienceTreeItemBase.techTreeId = itemData.techTreeId;
				m_createdItems.Add(cellScienceTreeItemBase);
				m_items.set_Item(cellScienceTreeItemBase.techTreeId, cellScienceTreeItemBase);
				RectTransform obj = cellScienceTreeItemBase.gameObject.transform as RectTransform;
				obj.SetParent(m_itemsRoot, worldPositionStays: false);
				obj.localPosition = Vector3.zero;
				obj.anchoredPosition = itemData.anchoredPosition;
				obj.localScale = Vector3.one;
				obj.localEulerAngles = Vector3.zero;
			}
		}
		foreach (CellScienceTreeLineData lineData in m_lineDataList)
		{
			if (lineData.lineId % 100 != 0)
			{
				CellScienceTreeLine cellScienceTreeLine = page.linePool.Get();
				RectTransform obj2 = cellScienceTreeLine.gameObject.transform as RectTransform;
				obj2.SetParent(m_linesRoot, worldPositionStays: false);
				cellScienceTreeLine.lineId = lineData.lineId;
				obj2.localPosition = Vector3.zero;
				obj2.anchoredPosition = lineData.anchoredPosition;
				obj2.localEulerAngles = ((lineData.type == 1) ? Vector3.zero : new Vector3(0f, 0f, -90f));
				obj2.localScale = Vector3.one;
				cellScienceTreeLine.SetLength(lineData.length);
				m_createdLines.Add(cellScienceTreeLine);
				m_lines.set_Item(cellScienceTreeLine.lineId, cellScienceTreeLine);
			}
		}
	}

	private void Refresh()
	{
		if (m_itemDataList != null)
		{
			foreach (CellScienceTreeItemData itemData in m_itemDataList)
			{
				if (m_items.TryGetValue(itemData.techTreeId, out var value))
				{
					value.SetTopData(topCellData);
					value.Refresh(itemData);
				}
			}
		}
		if (m_lineDataList != null)
		{
			foreach (CellScienceTreeLineData lineData in m_lineDataList)
			{
				if (m_lines.TryGetValue(lineData.lineId, out var value2))
				{
					value2.Refresh(lineData);
				}
			}
		}
		m_endImgActive.Value = data.group.isEnd;
		RefreshLevel();
	}

	private void RefreshLevel()
	{
		bool flag = data.group.items.Count > 0 && (data.group.items.get_Item(0).nodeType == PageHomeScienceMain.TechTreeNodeType.Tire1Left || data.group.items.get_Item(0).nodeType == PageHomeScienceMain.TechTreeNodeType.Tire1Right);
		m_levelActive.Value = !flag && !data.group.isEnd;
		m_bottomActive.Value = !flag && !data.group.isEnd;
		int currentTechType = page.CurrentTechType;
		if (data.group.level > 0)
		{
			_ = page.PlayerLevel;
			_ = data.group.level;
			m_level.text = data.group.level.ToString();
			Color color = LuaUtility.ParseHtmlStringColor(LevelTypeColor.GetValueOrDefault(currentTechType - 1));
			m_level.color = color;
			m_levelDesc.color = color;
			m_level.outlineColor = LuaUtility.ParseHtmlStringColor(LevelTypeOutLineColor.GetValueOrDefault(currentTechType - 1));
		}
		else
		{
			m_level.text = "";
		}
		m_levelBg.Value = LevelTypeBG.GetValueOrDefault(currentTechType - 1);
		m_bgBottom.Value = LevelTypeBottom.GetValueOrDefault(currentTechType - 1);
		m_txtBottom.color = LuaUtility.ParseHtmlStringColor(bottomTextColor.GetValueOrDefault(currentTechType - 1));
	}

	public void Clear()
	{
		data = null;
		m_itemDataList = null;
		m_lineDataList = null;
		m_gridX = 0;
		cellCreated = false;
		foreach (CellScienceTreeItemBase createdItem in m_createdItems)
		{
			ReleaseItem(createdItem);
		}
		m_createdItems.Clear();
		m_items.Clear();
		foreach (CellScienceTreeLine createdLine in m_createdLines)
		{
			page.linePool.Release(createdLine.gameObject);
		}
		m_createdLines.Clear();
		m_lines.Clear();
		ClearResidualChildren();
	}

	private void ReleaseItem(CellScienceTreeItemBase cellItem)
	{
		if (cellItem is CellScienceTreeItem1)
		{
			page.node1Pool.Release(cellItem.gameObject);
		}
		else if (cellItem is CellScienceTreeItem2)
		{
			page.node2Pool.Release(cellItem.gameObject);
		}
		else if (cellItem is CellScienceTreeItem3Buff)
		{
			page.node3bPool.Release(cellItem.gameObject);
		}
		else if (cellItem is CellScienceTreeItem3Product)
		{
			page.node3pPool.Release(cellItem.gameObject);
		}
	}

	private void ClearResidualChildren()
	{
		ClearResidualItemChildren();
		ClearResidualLineChildren();
	}

	private void ClearResidualItemChildren()
	{
		for (int num = m_itemsRoot.childCount - 1; num >= 0; num--)
		{
			GameObject gameObject = m_itemsRoot.GetChild(num).gameObject;
			if (!page.node1Pool.TryRelease(gameObject) && !page.node2Pool.TryRelease(gameObject) && !page.node3bPool.TryRelease(gameObject) && !page.node3pPool.TryRelease(gameObject))
			{
				gameObject.transform.SetParent(null, worldPositionStays: false);
				Object.Destroy(gameObject);
			}
		}
	}

	private void ClearResidualLineChildren()
	{
		for (int num = m_linesRoot.childCount - 1; num >= 0; num--)
		{
			GameObject gameObject = m_linesRoot.GetChild(num).gameObject;
			if (!page.linePool.TryRelease(gameObject))
			{
				gameObject.transform.SetParent(null, worldPositionStays: false);
				Object.Destroy(gameObject);
			}
		}
	}

	public bool TryGetItem(int techTreeId, out CellScienceTreeItemBase item)
	{
		return m_items.TryGetValue(techTreeId, out item);
	}

	public override void OnClose()
	{
		base.OnClose();
		Clear();
	}

	public void SelectByParent(int techTreeId, int lastTechTreeId)
	{
		if (m_items.TryGetValue(techTreeId, out var value))
		{
			value.OnSelect(techTreeId);
		}
		if (m_items.TryGetValue(lastTechTreeId, out var value2))
		{
			value2.OnSelect(techTreeId);
		}
	}
}
