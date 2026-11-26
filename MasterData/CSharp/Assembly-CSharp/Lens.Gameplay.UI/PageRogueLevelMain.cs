using System;
using System.Collections.Generic;
using Azur.Gameplay;
using Azur.Gameplay.Core;
using Azur.Gameplay.Rogue;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework;
using Lens.Framework.Extension;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;
using UnityEngine.UI;

namespace Lens.Gameplay.UI;

[CSPage("pageRogueLevelMain")]
public class PageRogueLevelMain : Page
{
	public class CellLevel : UIModule
	{
		private const string IMG_NEXT = "imgNext";

		private const string BG = "bg";

		private const string IMG_ICON = "imgIcon";

		private const string TXT_NAME = "txtName";

		private const string TXT_DESC = "txtDesc";

		public RectTransform m_imgNext;

		public LImage m_bg;

		public LImage m_imgIcon;

		public LTextMeshProUGUI m_txtName;

		public LTextMeshProUGUI m_txtDesc;

		public bool isNext
		{
			set
			{
				m_imgNext.gameObject.SetActive(value);
			}
		}

		public float alpha
		{
			set
			{
				CanvasGroup component = gameObject.GetComponent<CanvasGroup>();
				if (component != null)
				{
					component.alpha = value;
				}
			}
		}

		public override void Created()
		{
			m_imgNext = bind.GetComponent<RectTransform>("imgNext");
			m_bg = bind.GetComponent<LImage>("bg");
			m_imgIcon = bind.GetComponent<LImage>("imgIcon");
			m_txtName = bind.GetComponent<LTextMeshProUGUI>("txtName");
			m_txtDesc = bind.GetComponent<LTextMeshProUGUI>("txtDesc");
			m_imgNext.gameObject.SetActive(value: false);
		}
	}

	public class CellDragon : UIModule
	{
		private const string CELL_DRAGON = "cellDragon";

		private const string IMG = "img";

		private const string TXT_NAME = "txtName";

		public CanvasGroup m_cellDragon;

		public LImage m_img;

		public LTextMeshProUGUI m_txtName;

		public override void Created()
		{
			m_cellDragon = bind.GetComponent<CanvasGroup>("cellDragon");
			m_img = bind.GetComponent<LImage>("img");
			m_txtName = bind.GetComponent<LTextMeshProUGUI>("txtName");
		}

		public void SetDragonID(int id)
		{
			TDRogueDragon data = TDBaseTable<TDRogueDragonTable, TDRogueDragon, int>.GetData(id);
			if (data != null)
			{
				m_img.LoadSprite(data.littleicon[0]);
				m_txtName.text = data.name.value;
			}
		}
	}

	[RequireComponent(typeof(RectTransform))]
	[RequireComponent(typeof(CanvasRenderer))]
	public class UGUILineRenderer : Graphic
	{
		[Serializable]
		public struct LineSegment
		{
			public int id;

			public Vector2 start;

			public Vector2 end;

			public Color color;

			public float width;
		}

		private List<LineSegment> lines = new List<LineSegment>();

		private Vector2[] tempVerts = new Vector2[4];

		public void ChangeColorByID(int id, Color newColor)
		{
			int num = lines.Count;
			for (int i = 0; i < num; i++)
			{
				if (lines.get_Item(i).id == id)
				{
					LineSegment item = lines.get_Item(i);
					item.color = newColor;
					lines.RemoveAt(i);
					lines.Add(item);
					i--;
					num--;
				}
			}
			SetVerticesDirty();
		}

		public void ClearLines()
		{
			lines.Clear();
			SetVerticesDirty();
		}

		public void AddLine(Vector2 startLocal, Vector2 endLocal, Color color, float width = 7f, int id = 0)
		{
			lines.Add(new LineSegment
			{
				id = id,
				start = startLocal,
				end = endLocal,
				color = color,
				width = width
			});
			SetVerticesDirty();
		}

		public void AddLines(IEnumerable<LineSegment> newLines)
		{
			lines.AddRange(newLines);
			SetVerticesDirty();
		}

		protected override void OnPopulateMesh(VertexHelper vh)
		{
			vh.Clear();
			foreach (LineSegment line in lines)
			{
				GenerateLineMesh(line, vh);
			}
		}

		private void GenerateLineMesh(LineSegment line, VertexHelper vh)
		{
			Vector2 vector = line.end - line.start;
			if (!(vector == Vector2.zero))
			{
				Vector2 normalized = new Vector2(0f - vector.y, vector.x).normalized;
				float num = line.width * 0.5f;
				tempVerts[0] = line.start + normalized * num;
				tempVerts[1] = line.start - normalized * num;
				tempVerts[2] = line.end - normalized * num;
				tempVerts[3] = line.end + normalized * num;
				Color32 color = line.color;
				vh.AddVert(tempVerts[0], color, Vector2.zero);
				vh.AddVert(tempVerts[1], color, Vector2.zero);
				vh.AddVert(tempVerts[2], color, Vector2.zero);
				vh.AddVert(tempVerts[3], color, Vector2.zero);
				int num2 = vh.currentVertCount - 4;
				vh.AddTriangle(num2, num2 + 1, num2 + 2);
				vh.AddTriangle(num2, num2 + 2, num2 + 3);
			}
		}
	}

	private ModuleCommonTop m_moduleCommonTop;

	private LTabGroup m_tabGroupLevel;

	private LList m_listHero;

	private LList m_listAritfact;

	private LImage m_imgIcon;

	private LTextMeshProUGUI m_txtName;

	private LTextMeshProUGUI m_txtDesc;

	private LTextMeshProUGUI m_txtArtifactNum;

	private LButton m_btnConfirm;

	private LButton m_btnEmpty;

	private LButton m_btnRoleUp;

	private LButton m_btnArtifact;

	private RectTransform m_cellLevel;

	private RectTransform m_contentLevelInfo;

	private TableComponent<CellLevel> tableLevels;

	private TableComponent<CellDragon> tableDragons;

	private TableComponent<CellRogueHeroItem> tableHeros;

	private Dictionary<uint, int> roomIDDeepth;

	public uint selectID;

	public int maxDeepth;

	private Color _lineNoLight => new Color(140f / 255f, 140f / 255f, 140f / 255f, 0.7f);

	private uint curRoomGuid => AzurWorld.rogueMgr.rogueRuntimeData?.curRoomGuid ?? 0;

	public override void Created()
	{
		m_moduleCommonTop = AddModule<ModuleCommonTop, GameObject>(this, bind.GetComponent<UIBinding>("moduleCommonTop").gameObject);
		m_tabGroupLevel = bind.GetComponent<LTabGroup>("tabGroupLevel");
		m_listHero = bind.GetComponent<LList>("listHero");
		m_listAritfact = bind.GetComponent<LList>("listAritfact");
		m_contentLevelInfo = bind.GetComponent<RectTransform>("contentLevelInfo");
		m_imgIcon = bind.GetComponent<LImage>("imgIcon");
		m_txtName = bind.GetComponent<LTextMeshProUGUI>("txtName");
		m_txtDesc = bind.GetComponent<LTextMeshProUGUI>("txtDesc");
		m_btnConfirm = bind.GetComponent<LButton>("btnConfirm");
		m_cellLevel = bind.GetComponent<RectTransform>("cellLevel");
		m_btnEmpty = bind.GetComponent<LButton>("btnEmpty");
		m_btnRoleUp = bind.GetComponent<LButton>("btnRoleUp");
		m_btnArtifact = bind.GetComponent<LButton>("btnArtifact");
		m_txtArtifactNum = bind.GetComponent<LTextMeshProUGUI>("txtArtifactNum");
		tableLevels = AddComponent<TableComponent<CellLevel>>();
		tableDragons = AddComponent<TableComponent<CellDragon>>();
		tableHeros = AddComponent<TableComponent<CellRogueHeroItem>>();
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		m_contentLevelInfo.gameObject.SetActive(value: false);
		m_moduleCommonTop.SetClosePageName(name);
		m_moduleCommonTop.ShowAnimation();
		m_btnArtifact.onClick.AddListener(OnClickArtifact);
		m_btnRoleUp.onClick.AddListener(RefreshMap);
		m_btnEmpty.onClick.AddListener(OnClickEmpty);
		m_btnConfirm.onClick.AddListener(OnClickConfirm);
		m_tabGroupLevel.onSelectTabId.AddListener(OnSelectLevelItem);
		LList listAritfact = m_listAritfact;
		listAritfact.onAddHandler = (Action<GameObject, int, bool>)Delegate.Combine(listAritfact.onAddHandler, new Action<GameObject, int, bool>(OnAddArtifact));
		LList listHero = m_listHero;
		listHero.onAddHandler = (Action<GameObject, int, bool>)Delegate.Combine(listHero.onAddHandler, new Action<GameObject, int, bool>(OnAddHeroItem));
		m_listHero.totalCount = 3;
		m_listHero.ReloadData();
		AzurWorld.rogueMgr.RegisterEvent(ERogueEvent.RefreshGraphInfo, RefreshMap);
		GenerateMap();
		RefreshMap();
		RefreshArtifact();
	}

	public override void OnClose()
	{
		base.OnClose();
		m_btnArtifact.onClick.RemoveListener(OnClickArtifact);
		m_btnRoleUp.onClick.RemoveListener(RefreshMap);
		m_btnEmpty.onClick.RemoveListener(OnClickEmpty);
		m_btnConfirm.onClick.RemoveListener(OnClickConfirm);
		m_tabGroupLevel.onSelectTabId.RemoveListener(OnSelectLevelItem);
		LList listAritfact = m_listAritfact;
		listAritfact.onAddHandler = (Action<GameObject, int, bool>)Delegate.Remove(listAritfact.onAddHandler, new Action<GameObject, int, bool>(OnAddArtifact));
		LList listHero = m_listHero;
		listHero.onAddHandler = (Action<GameObject, int, bool>)Delegate.Remove(listHero.onAddHandler, new Action<GameObject, int, bool>(OnAddHeroItem));
		AzurWorld.rogueMgr.UnregisterEvent(ERogueEvent.RefreshGraphInfo, RefreshMap);
		OnCloseCallback();
	}

	private void OnClickEmpty()
	{
		selectID = 0u;
		m_tabGroupLevel.SelectItem(null);
		m_contentLevelInfo.gameObject.SetActive(value: false);
	}

	private void OnClickConfirm()
	{
		AzurWorld.rogueMgr.netReq.ReqEnterRoom(selectID, (int errorCode, object res) =>
		{
			RefreshMap();
		});
	}

	private void OnClickArtifact()
	{
	}

	private void OnSelectLevelItem(int id)
	{
		_ = curRoomGuid;
		bool active = GetRoomByID(curRoomGuid)?.nextNodeList.Contains((uint)id) ?? false;
		m_contentLevelInfo.gameObject.SetActive(value: true);
		CellLevel cellByIndex = tableLevels.GetCellByIndex(id);
		m_txtName.text = cellByIndex.m_txtName.text;
		m_txtDesc.text = cellByIndex.m_txtDesc.text;
		m_imgIcon.sprite = cellByIndex.m_imgIcon.sprite;
		m_btnConfirm.gameObject.SetActive(active);
		selectID = (uint)id;
	}

	private void OnAddArtifact(GameObject go, int index, bool isAnim)
	{
		List<int> dragonList = AzurWorld.rogueMgr.rogueRuntimeData.dragonHolder.dragonList;
		if (index >= 0 && index < dragonList.Count)
		{
			tableDragons.Spawn(go, index).SetDragonID(dragonList.get_Item(index));
		}
	}

	private void OnAddHeroItem(GameObject go, int index, bool isAnim)
	{
		CellRogueHeroItem cellRogueHeroItem = tableHeros.Spawn(go, index);
		cellRogueHeroItem.SetHeroGUID(AzurWorld.formationMgr.GetFormation(3u, 1u).posData.get_Item(index));
		cellRogueHeroItem.SetClickEnable(enable: false);
	}

	private void RefreshMap(ERogueEvent id, VarList arg)
	{
		RefreshMap();
	}

	private void RefreshMap()
	{
		RogueRoom roomByID = GetRoomByID(curRoomGuid);
		if (roomByID == null)
		{
			return;
		}
		UGUILineRenderer orAddComponent = m_tabGroupLevel.gameObject.GetOrAddComponent<UGUILineRenderer>();
		foreach (CellLevel value in tableLevels.GetCells().Values)
		{
			uint num = (uint)tableLevels.IndexOf(value);
			RogueRoom roomByID2 = GetRoomByID(num);
			if (roomByID2 != null)
			{
				bool flag = num == curRoomGuid;
				bool flag2 = (value.isNext = roomByID.nextNodeList.Contains(num));
				value.alpha = ((flag | flag2) ? 1f : 0.7f);
				for (int i = 0; i < roomByID2.nextNodeList.Count; i++)
				{
					orAddComponent.ChangeColorByID((int)GetLineHashCode(num, roomByID2.nextNodeList.get_Item(i)), flag ? Color.white : _lineNoLight);
				}
			}
		}
	}

	private void RefreshArtifact()
	{
		m_txtArtifactNum.text = AzurWorld.rogueMgr.rogueRuntimeData?.carpHolder?.carpList.Count.ToString() ?? "0";
		m_listAritfact.totalCount = (AzurWorld.rogueMgr.rogueRuntimeData?.dragonHolder?.dragonList.Count).GetValueOrDefault();
		m_listAritfact.ReloadData();
	}

	private RogueRoom GetRoomByID(uint id)
	{
		RogueRunTimeData rogueRuntimeData = AzurWorld.rogueMgr.rogueRuntimeData;
		RogueRoom value = default;
		if (rogueRuntimeData != null && rogueRuntimeData.roomMapData?.TryGetValue(id, out value) == true)
		{
			return value;
		}
		return null;
	}

	private uint GetLineHashCode(uint start, uint end)
	{
		return start * 100 + end;
	}

	private void GenerateMap()
	{
		uint num = AzurWorld.rogueMgr.rogueRuntimeData?.beginRoomGuid ?? 0;
		roomIDDeepth = new Dictionary<uint, int>();
		RogueRoom roomByID = GetRoomByID(num);
		RogueRoom roomByID2 = GetRoomByID(curRoomGuid);
		uint levelId = roomByID2.levelId;
		if (roomByID == null || roomByID2 == null)
		{
			return;
		}
		LinkedList<uint> linkedList = new LinkedList<uint>();
		linkedList.AddLast(num);
		Vector3 zero = Vector3.zero;
		int num2 = 0;
		int num3 = 1;
		int num4 = 1;
		while (linkedList.Count > 0)
		{
			uint value = linkedList.First.Value;
			linkedList.RemoveFirst();
			RogueRoom roomByID3 = GetRoomByID(value);
			if (roomByID3 == null)
			{
				continue;
			}
			for (int i = 0; i < roomByID3.nextNodeList.Count; i++)
			{
				if (!linkedList.Contains(roomByID3.nextNodeList.get_Item(i)))
				{
					linkedList.AddLast(roomByID3.nextNodeList.get_Item(i));
				}
			}
			if (roomByID3.levelId == levelId)
			{
				roomIDDeepth.set_Item(value, num2);
				GameObject result = AzurAssets.Instantiate(m_cellLevel.gameObject, isAsync: false, m_tabGroupLevel.transform).Result;
				LTabItem component = result.GetComponent<LTabItem>();
				if (component != null)
				{
					component.id = (int)value;
				}
				tableLevels.Spawn(result, (int)value).m_txtName.text = roomByID3.roomType.ToString() + "_" + roomByID3.roomId;
				switch (num3)
				{
				case 1:
					zero.y = 0f;
					break;
				case 2:
					zero.y = ((num4 == 1) ? (-200f) : 200f);
					break;
				case 3:
					zero.y = 300f * (float)(num4 - 2);
					break;
				}
				result.GetComponent<RectTransform>().localPosition = zero;
				if (--num4 == 0)
				{
					num2++;
					num3 = linkedList.Count;
					num4 = num3;
					zero.x += 800f;
				}
			}
		}
		maxDeepth = num2;
		m_tabGroupLevel.GetComponent<RectTransform>().sizeDelta = new Vector2(zero.x, 900f);
		UGUILineRenderer orAddComponent = m_tabGroupLevel.gameObject.GetOrAddComponent<UGUILineRenderer>();
		orAddComponent.ClearLines();
		foreach (KeyValuePair<GameObject, CellLevel> cell2 in tableLevels.GetCells())
		{
			GameObject key = cell2.Key;
			uint id = (uint)key.GetComponent<LTabItem>().id;
			RectTransform component2 = key.GetComponent<RectTransform>();
			Vector2 startLocal = new Vector2(component2.localPosition.x + component2.sizeDelta.x, component2.localPosition.y);
			RogueRoom roomByID4 = GetRoomByID(id);
			if (roomByID4 == null)
			{
				continue;
			}
			foreach (uint nextNode in roomByID4.nextNodeList)
			{
				if (tableLevels.TryGetCell((int)nextNode, out var cell))
				{
					RectTransform component3 = cell.gameObject.GetComponent<RectTransform>();
					Vector2 endLocal = new Vector2(component3.localPosition.x, component3.localPosition.y);
					orAddComponent.AddLine(startLocal, endLocal, _lineNoLight, 7f, (int)GetLineHashCode(id, nextNode));
				}
			}
		}
	}
}
