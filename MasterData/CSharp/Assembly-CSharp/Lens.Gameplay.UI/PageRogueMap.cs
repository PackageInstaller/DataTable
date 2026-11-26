using System.Collections.Generic;
using System.Linq;
using AK.Wwise;
using Azur.Gameplay;
using Azur.Gameplay.FunctionModuleForbid;
using Azur.Gameplay.Log;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Rogue;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.Util;
using UnityEngine;

namespace Lens.Gameplay.UI;

[CSPage("pageRogueMap")]
public class PageRogueMap : Page, IUpdateSystem, ICheckable
{
	public struct MapRoadLinkRelationShip(uint fromGuid, uint toGuid, int roadType)
	{
		public uint toPlatGuid = toGuid;

		public uint fromPlatGuid = fromGuid;

		public int roadType = roadType;
	}

	public class CellMapRoad : UIModule
	{
		public enum EMapRoadState
		{
			Unreachable,
			Reachable
		}

		private RectTransform leftright;

		private RectTransform updown;

		private RectTransform upright;

		private RectTransform downright;

		private RectTransform leftup;

		private RectTransform leftdown;

		private RectTransform leftrightdown;

		private RectTransform leftupdown;

		private RectTransform leftrightup;

		private RectTransform updownright;

		private RectTransform every;

		private RectTransform leftrightDisable;

		private RectTransform updownDisable;

		private RectTransform uprightDisable;

		private RectTransform downrightDisable;

		private RectTransform leftupDisable;

		private RectTransform leftdownDisable;

		private RectTransform leftrightdownDisable;

		private RectTransform leftupdownDisable;

		private RectTransform leftrightupDisable;

		private RectTransform updownrightDisable;

		private RectTransform everyDisable;

		private const int MASK_LEFT_RIGHT = 3;

		private const int MASK_UP_DOWN = 12;

		private const int MASK_LEFT_UP = 5;

		private const int MASK_LEFT_DOWN = 9;

		private const int MASK_UP_RIGHT = 6;

		private const int MASK_DOWN_RIGHT = 10;

		private const int MASK_LEFT_RIGHT_UP = 7;

		private const int MASK_LEFT_RIGHT_DOWN = 11;

		private const int MASK_LEFT_UP_DOWN = 13;

		private const int MASK_UP_DOWN_RIGHT = 14;

		private const int MASK_EVERY = 15;

		public override void Created()
		{
			leftright = bind.GetComponent<RectTransform>("leftright");
			updown = bind.GetComponent<RectTransform>("updown");
			upright = bind.GetComponent<RectTransform>("upright");
			downright = bind.GetComponent<RectTransform>("downright");
			leftup = bind.GetComponent<RectTransform>("leftup");
			leftdown = bind.GetComponent<RectTransform>("leftdown");
			leftrightdown = bind.GetComponent<RectTransform>("leftrightdown");
			leftupdown = bind.GetComponent<RectTransform>("leftupdown");
			leftrightup = bind.GetComponent<RectTransform>("leftrightup");
			updownright = bind.GetComponent<RectTransform>("updownright");
			every = bind.GetComponent<RectTransform>("every");
			leftrightDisable = bind.GetComponent<RectTransform>("leftRightDisable");
			updownDisable = bind.GetComponent<RectTransform>("updownDisable");
			uprightDisable = bind.GetComponent<RectTransform>("uprightDisable");
			downrightDisable = bind.GetComponent<RectTransform>("downrightDisable");
			leftupDisable = bind.GetComponent<RectTransform>("leftupDisable");
			leftdownDisable = bind.GetComponent<RectTransform>("leftdownDisable");
			leftrightdownDisable = bind.GetComponent<RectTransform>("leftrightdownDisable");
			leftupdownDisable = bind.GetComponent<RectTransform>("leftupdownDisable");
			leftrightupDisable = bind.GetComponent<RectTransform>("leftrightupDisable");
			updownrightDisable = bind.GetComponent<RectTransform>("updownrightDisable");
			everyDisable = bind.GetComponent<RectTransform>("everyDisable");
		}

		public void SetType(int state, EMapRoadState roadState)
		{
			GameObject gameObjectByType = GetGameObjectByType(state, roadState);
			if ((bool)gameObjectByType)
			{
				gameObjectByType.gameObject.SetActive(value: true);
			}
		}

		private GameObject GetGameObjectByType(int state, EMapRoadState roadState)
		{
			switch (state)
			{
			case 15:
				if (roadState != EMapRoadState.Reachable)
				{
					return everyDisable.gameObject;
				}
				return every.gameObject;
			case 14:
				if (roadState != EMapRoadState.Reachable)
				{
					return updownrightDisable.gameObject;
				}
				return updownright.gameObject;
			case 13:
				if (roadState != EMapRoadState.Reachable)
				{
					return leftupdownDisable.gameObject;
				}
				return leftupdown.gameObject;
			case 11:
				if (roadState != EMapRoadState.Reachable)
				{
					return leftrightdownDisable.gameObject;
				}
				return leftrightdown.gameObject;
			case 7:
				if (roadState != EMapRoadState.Reachable)
				{
					return leftrightupDisable.gameObject;
				}
				return leftrightup.gameObject;
			case 10:
				if (roadState != EMapRoadState.Reachable)
				{
					return downrightDisable.gameObject;
				}
				return downright.gameObject;
			case 6:
				if (roadState != EMapRoadState.Reachable)
				{
					return uprightDisable.gameObject;
				}
				return upright.gameObject;
			case 9:
				if (roadState != EMapRoadState.Reachable)
				{
					return leftdownDisable.gameObject;
				}
				return leftdown.gameObject;
			case 5:
				if (roadState != EMapRoadState.Reachable)
				{
					return leftupDisable.gameObject;
				}
				return leftup.gameObject;
			case 12:
				if (roadState != EMapRoadState.Reachable)
				{
					return updownDisable.gameObject;
				}
				return updown.gameObject;
			case 3:
				if (roadState != EMapRoadState.Reachable)
				{
					return leftrightDisable.gameObject;
				}
				return leftright.gameObject;
			default:
				return null;
			}
		}
	}

	public class CellMapTitle : UIModule
	{
		private LImage m_Elite;

		private LImage m_Boss;

		public override void Created()
		{
			m_Elite = bind.GetComponent<LImage>("img_Elite");
			m_Boss = bind.GetComponent<LImage>("img_Boss");
			m_Elite.gameObject.SetActive(value: false);
			m_Boss.gameObject.SetActive(value: false);
		}

		public void SetActive(int id)
		{
			if (id == 4)
			{
				m_Elite.SetActive(_active: true);
				m_Boss.SetActive(_active: false);
			}
			else
			{
				m_Elite.SetActive(_active: false);
				m_Boss.SetActive(_active: true);
			}
		}

		public void SetState(CellMapRoad.EMapRoadState state)
		{
			switch (state)
			{
			case CellMapRoad.EMapRoadState.Reachable:
				m_Elite.color = Color.white;
				m_Boss.color = Color.white;
				break;
			case CellMapRoad.EMapRoadState.Unreachable:
				m_Elite.color = unreachableColor;
				m_Boss.color = unreachableColor;
				break;
			}
		}
	}

	private const string RectTransform_Bottom_Ground = "RectTransform_Bottom_Ground";

	private const string List_Back_Node = "List_Back_Node";

	private const string List_Plat_Node = "List_Plat_Node";

	private const string List_Road_Node = "List_Road_Node";

	private const string List_Title_Node = "List_Title_Node";

	private const string List_Process = "List_Process";

	private const string List_PixelAnim_Hero = "List_PixelAnim_Hero";

	private const string List_PixelAnim_Pet = "List_PixelAnim_Pet";

	private const string Txt_Level = "Txt_Level";

	private const string RectTransform_Content = "RectTransform_Content";

	private const string OnClick_Close = "OnClick_Close";

	private const string ACTIVE_CHALLENGEAGAIN = "active_ChallengeAgain";

	private const string BTN_CHALLENGEAGAIN = "btn_ChallengeAgain";

	private const string BTN_END = "btn_End";

	private const string BTN_LEAVE = "btn_Level";

	private RectTransform goBottomRoad;

	private LList listBackNode;

	private LList listPlatNode;

	private LList listRoadNode;

	private LList listTitleNode;

	private LList listProcess;

	private LList listPixelAnim_Hero;

	private LList listPixelAnim_Pet;

	private RectTransform content;

	private TableComponent<CellMapRoad> tableMapRoad;

	private TableComponent<CellMapTitle> tableMapTitle;

	private TableComponent<ModulePixelImg> tablePixelAnim;

	private TableComponent<ModuleMainRogue.CellProcess> tableCellProcess;

	private TableComponent<CellRogueInsidePlotNode> m_tableMapPlotNode;

	private List<int> processStateList = new List<int>();

	private const int MAPSIZE_OFFSET_X = 3;

	private const int MAPSIZE_OFFSET_Y_HALF = 3;

	private const float NODE_WIDTH = 157.4f;

	private const float NODE_HEIGHT = 78.7f;

	private const int MASK_NODE_LEFT = 1;

	private const int MASK_NODE_RIGHT = 2;

	private const int MASK_NODE_UP = 4;

	private const int MASK_NODE_DOWN = 8;

	private const int MASK_NODE_PLAT = 16;

	public static readonly Color unreachableColor = new Color(0.6f, 0.6f, 0.6f);

	private int row;

	private int col;

	private int[][] nodePath;

	private List<Vector2Int> roadList;

	private Dictionary<int, List<MapRoadLinkRelationShip>> m_roadIndexToPlatDict;

	private List<Vector2Int> platList;

	private List<int> titleIdLst;

	private List<Vector2Int> titleList;

	private List<Vector2> platPosList;

	private List<string> platIconList;

	private List<string> pixelAnimHero;

	private List<string> pixelAnimPet;

	private List<uint> m_platIdList;

	private List<uint> m_titleToPlatIdList;

	private Vector2 offset;

	private Vector2Int m_curRoomPos;

	private Dictionary<uint, bool> m_roomReachableDict;

	private const string PIXEL_HERO_IDLE = "UI/Icon/Pixel/HeroPixelIcon/tex_icon_hero_{0}_Idle_4.png";

	private const string PIXEL_HERO_WALK = "UI/Icon/Pixel/HeroPixelIcon/tex_icon_hero_{0}_Walk_6.png";

	private TimerComponent m_timer;

	public override void Created()
	{
		goBottomRoad = bind.Get<RectTransform>("RectTransform_Bottom_Ground");
		content = bind.Get<RectTransform>("RectTransform_Content");
		listBackNode = bind.Get<LList>("List_Back_Node");
		listPlatNode = bind.Get<LList>("List_Plat_Node");
		listRoadNode = bind.Get<LList>("List_Road_Node");
		listTitleNode = bind.Get<LList>("List_Title_Node");
		listProcess = bind.Get<LList>("List_Process");
		listPixelAnim_Hero = bind.Get<LList>("List_PixelAnim_Hero");
		listPixelAnim_Pet = bind.Get<LList>("List_PixelAnim_Pet");
		tableMapRoad = AddComponent<TableComponent<CellMapRoad>>();
		tableMapTitle = AddComponent<TableComponent<CellMapTitle>>();
		tablePixelAnim = AddComponent<TableComponent<ModulePixelImg>>();
		tableCellProcess = AddComponent<TableComponent<ModuleMainRogue.CellProcess>>();
		m_tableMapPlotNode = AddComponent<TableComponent<CellRogueInsidePlotNode>>();
		m_timer = AddComponent<TimerComponent>();
	}

	public bool Check(UIOptions options)
	{
		if (AzurWorld.IntegrateMgr.SystemUnlockModule.CheckAndTip(1401))
		{
			return !AzurWorld.FunctionModuleForbidMgr.CheckIsFunctionModuleForbid(EForbidModuleType.Rogue, isRefuseReq: true);
		}
		return false;
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		if (AzurWorld.rogueMgr.rogueRuntimeData.GetCurRogueRoom().roomType != ERogueNodeType.Battle && AzurWorld.rogueMgr.rogueRuntimeData.GetCurRogueRoom().roomType != ERogueNodeType.Random)
		{
			bind.SetBool("active_ChallengeAgain", val: false);
		}
		AudioManager.Play("Play_SFX_System_UI_Roguelike_RouteSelection_Enter");
		listBackNode.onAddHandler = OnAddBackNode;
		listRoadNode.onAddHandler = OnAddRoadNode;
		listTitleNode.onAddHandler = OnAddTitleNode;
		listPlatNode.onAddHandler = OnAddPlatNode;
		listPixelAnim_Hero.onAddHandler = OnAddPixelAnim_Hero;
		listPixelAnim_Pet.onAddHandler = OnAddPixelAnim_Pet;
		bind.SetAction("OnClick_Close", () =>
		{
			UIManager.Close<PageRogueMap>();
		});
		bind.SetAction("btn_ChallengeAgain", OnBtnChallengeAgain);
		bind.SetAction("btn_End", OnBtnGameEnd);
		bind.SetAction("btn_Level", OnBtnLevel);
		CaculateDeepth();
		GenerateMap();
		DrawMap();
		pixelAnimHero = new List<string>();
		uint curFormationType = AzurWorld.formationMgr.GetCurFormationType();
		List<ulong> formationPosData = AzurWorld.formationMgr.GetFormationPosData(curFormationType);
		if (formationPosData != null)
		{
			Dictionary<ulong, HeroData> hero = AzurWorld.heroMgr.GetHero();
			for (int num = 0; num < formationPosData.Count; num++)
			{
				if (hero.ContainsKey(formationPosData.get_Item(num)))
				{
					int configId = hero.get_Item(formationPosData.get_Item(num)).configId;
					pixelAnimHero.Add($"UI/Icon/Pixel/HeroPixelIcon/tex_icon_hero_{configId}_Walk_6.png");
				}
			}
		}
		else
		{
			MJLog.LogError("获取 Rouge 编队失败");
			ulong defaultHeroGuid = AzurWorld.heroMgr.GetDefaultHeroGuid();
			int configId2 = AzurWorld.heroMgr.GetHero().get_Item(defaultHeroGuid).configId;
			pixelAnimHero.Add($"UI/Icon/Pixel/HeroPixelIcon/tex_icon_hero_{configId2}_Walk_6.png");
		}
		listPixelAnim_Hero.totalCount = pixelAnimHero.Count;
		listPixelAnim_Hero.ReloadData();
		pixelAnimPet = new List<string>();
		for (int num2 = 0; num2 < formationPosData.Count; num2++)
		{
			if (formationPosData.get_Item(num2) != 0)
			{
				ulong petByFormationPosIndex = AzurWorld.formationMgr.GetPetByFormationPosIndex(curFormationType, AzurWorld.formationMgr.GetUsingTeamIndex(curFormationType), num2);
				PetData petData = StoreManager.GetStore<PetStore>()?.GetPet(petByFormationPosIndex);
				if (petData != null)
				{
					TDPet data = TDBaseTable<TDPetTable, TDPet, int>.GetData(petData.configId);
					List<string> list = pixelAnimPet;
					string text = data.petPixelIcon[0];
					list.Add(text.Substring(0, text.Length - 5) + "8.png");
				}
			}
		}
		listPixelAnim_Pet.totalCount = pixelAnimPet.Count;
		listPixelAnim_Pet.ReloadData();
		bind.SetString("Txt_Level", ToRoman((int)AzurWorld.rogueMgr.rogueRuntimeData.curRoomGuid >> 16));
		listProcess.onAddHandler = OnProcessList_AddCell;
		listProcess.totalCount = processStateList.Count;
		listProcess.ReloadData();
	}

	public void OnUpdate(float time)
	{
		if (goBottomRoad != null)
		{
			goBottomRoad.Rotate(new Vector3(0f, 0f, time * 2f));
		}
	}

	public override void OnClose()
	{
		listPixelAnim_Hero.totalCount = 0;
		listPixelAnim_Hero.ReloadData(isReload: true);
		listPixelAnim_Pet.totalCount = 0;
		listPixelAnim_Pet.ReloadData(isReload: true);
		base.OnClose();
	}

	private string ToRoman(int number)
	{
		return number switch
		{
			1 => "Ⅰ", 
			2 => "Ⅱ", 
			3 => "Ⅲ", 
			4 => "Ⅳ", 
			5 => "Ⅴ", 
			_ => number.ToString(), 
		};
	}

	private void OnProcessList_AddCell(GameObject go, int index, bool isAnim)
	{
		tableCellProcess.Spawn(go, index).SetType(processStateList.get_Item(index), index == processStateList.Count - 1);
	}

	private void CaculateDeepth()
	{
		processStateList.Clear();
		bool flag = false;
		RogueRunTimeData rogueRuntimeData = AzurWorld.rogueMgr.rogueRuntimeData;
		uint num = rogueRuntimeData.GetCurRogueRoom()?.levelId ?? 0;
		RogueRoom value = rogueRuntimeData.roomMapData.get_Item(rogueRuntimeData.beginRoomGuid);
		while (value != null)
		{
			if (value.levelId == num)
			{
				if (value.roomGuid == rogueRuntimeData.curRoomGuid)
				{
					processStateList.Add(0);
					flag = true;
				}
				else if (!flag && value.state == ERogueRoomStatus.Completed)
				{
					processStateList.Add(RogueUtil.GetRoomTypeConfigData(value.roomGuid).id);
				}
				else
				{
					processStateList.Add(-1);
				}
			}
			List<uint> nextNodeList = value.nextNodeList;
			value = null;
			if (!flag)
			{
				for (int i = 0; i < nextNodeList.Count; i++)
				{
					if (nextNodeList.get_Item(i) == rogueRuntimeData.curRoomGuid)
					{
						value = rogueRuntimeData.GetCurRogueRoom();
					}
				}
			}
			if (value != null)
			{
				continue;
			}
			int num2 = 0;
			foreach (uint item in nextNodeList)
			{
				if (rogueRuntimeData.roomMapData.TryGetValue(item, out var value2) && value2.state == ERogueRoomStatus.Completed)
				{
					num2++;
				}
			}
			foreach (uint item2 in nextNodeList)
			{
				if (rogueRuntimeData.roomMapData.TryGetValue(item2, out value) && value.state == ERogueRoomStatus.Completed && (num2 == 1 || value.roomType != ERogueNodeType.Shop))
				{
					break;
				}
			}
		}
	}

	private void OnAddBackNode(GameObject go, int index, bool _)
	{
		int x = index / col;
		int y = index % col;
		Vector2Int indexPos = new Vector2Int(x, y);
		(go.transform as RectTransform).anchoredPosition = ConvertCell2Pos(indexPos);
	}

	private void OnAddRoadNode(GameObject go, int index, bool _)
	{
		RogueRunTimeData rogueRuntimeDatum = AzurWorld.rogueMgr.rogueRuntimeData;
		Vector2Int indexPos = roadList.get_Item(index);
		CellMapRoad cellMapRoad = tableMapRoad.Spawn(go, index);
		int state = nodePath[indexPos.x][indexPos.y];
		CellMapRoad.EMapRoadState eMapRoadState = CellMapRoad.EMapRoadState.Unreachable;
		if (m_roadIndexToPlatDict.TryGetValue(index, out var value))
		{
			bool value3 = default;
			foreach (MapRoadLinkRelationShip item in value)
			{
				uint toPlatGuid = item.toPlatGuid;
				uint fromPlatGuid = item.fromPlatGuid;
				if ((m_roomReachableDict.TryGetValue(toPlatGuid, out var value2) && m_roomReachableDict.TryGetValue(fromPlatGuid, out value3)) & value2 & value3)
				{
					eMapRoadState = CellMapRoad.EMapRoadState.Reachable;
					cellMapRoad.SetType(state, eMapRoadState);
				}
			}
		}
		if (eMapRoadState == CellMapRoad.EMapRoadState.Unreachable)
		{
			cellMapRoad.SetType(state, CellMapRoad.EMapRoadState.Unreachable);
		}
		(go.transform as RectTransform).anchoredPosition = ConvertCell2Pos(indexPos);
	}

	private void OnAddTitleNode(GameObject go, int index, bool _)
	{
		Vector2Int indexPos = titleList.get_Item(index);
		CellMapTitle cellMapTitle = tableMapTitle.Spawn(go, index);
		cellMapTitle.SetActive(titleIdLst.get_Item(index));
		if (m_roomReachableDict.TryGetValue(m_titleToPlatIdList.get_Item(index), out var value))
		{
			cellMapTitle.SetState(value ? CellMapRoad.EMapRoadState.Reachable : CellMapRoad.EMapRoadState.Unreachable);
		}
		(go.transform as RectTransform).anchoredPosition = ConvertCell2Pos(indexPos);
	}

	private void OnAddPlatNode(GameObject go, int index, bool _)
	{
		CellRogueInsidePlotNode cellRogueInsidePlotNode = m_tableMapPlotNode.Spawn(go, index);
		if (string.IsNullOrEmpty(platIconList.get_Item(index)))
		{
			cellRogueInsidePlotNode.SetImgIconVisible(visible: false);
		}
		else
		{
			cellRogueInsidePlotNode.SetImgIconVisible(visible: true);
			cellRogueInsidePlotNode.SetPixelAndFlip(platIconList.get_Item(index));
		}
		(go.transform as RectTransform).anchoredPosition = ConvertCell2Pos(platList.get_Item(index));
		cellRogueInsidePlotNode.SetImgIconPosition(platList.get_Item(index));
		if (m_roomReachableDict.TryGetValue(m_platIdList.get_Item(index), out var value))
		{
			cellRogueInsidePlotNode.SetPlatStatus(value ? CellMapRoad.EMapRoadState.Reachable : CellMapRoad.EMapRoadState.Unreachable);
		}
	}

	private void OnAddPixelAnim_Hero(GameObject go, int index, bool _)
	{
		string endImg = pixelAnimHero.get_Item(index);
		ModulePixelImg modulePixelImg = tablePixelAnim.Spawn(go, -index);
		modulePixelImg.SetEndImg(endImg);
		modulePixelImg.Play();
		modulePixelImg.m_img_icon.flipHorizontal = false;
	}

	private void OnAddPixelAnim_Pet(GameObject go, int index, bool _)
	{
		string endImg = pixelAnimPet.get_Item(index);
		ModulePixelImg modulePixelImg = tablePixelAnim.Spawn(go, -index);
		modulePixelImg.SetEndImg(endImg);
		modulePixelImg.Play();
		modulePixelImg.m_img_icon.flipHorizontal = true;
	}

	private Vector2 ConvertCell2Pos(Vector2Int indexPos)
	{
		indexPos.x = row - indexPos.x - 1;
		return offset - new Vector2((float)(indexPos.x - indexPos.y) * 157.4f, (float)(indexPos.y + indexPos.x) * 78.7f);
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

	private void AddRoadIndexDataToPlatDict(int key, uint fromPlatGuid, uint toPlatGuid, int type)
	{
		if (m_roadIndexToPlatDict.ContainsKey(key))
		{
			m_roadIndexToPlatDict.get_Item(key).Add(new MapRoadLinkRelationShip(fromPlatGuid, toPlatGuid, type));
			return;
		}
		m_roadIndexToPlatDict.Add(key, new List<MapRoadLinkRelationShip>
		{
			new MapRoadLinkRelationShip(fromPlatGuid, toPlatGuid, type)
		});
	}

	private void AddRoad(int x, int y, int value, uint fromPlatGuid, uint toPlatGuid)
	{
		if (nodePath[x][y] == 0)
		{
			roadList.Add(new Vector2Int(x, y));
			AddRoadIndexDataToPlatDict(roadList.Count - 1, fromPlatGuid, toPlatGuid, value);
		}
		else
		{
			for (int i = 0; i < roadList.Count; i++)
			{
				Vector2Int vector2Int = roadList.get_Item(i);
				if (vector2Int.x == x && vector2Int.y == y)
				{
					AddRoadIndexDataToPlatDict(i, fromPlatGuid, toPlatGuid, value);
				}
			}
		}
		if (nodePath[x][y] != 16)
		{
			nodePath[x][y] |= value;
		}
	}

	private void AddRowRoads(int startX, int endX, int y, uint fromPlatGuid, uint toPlatGuid)
	{
		for (int i = startX + 1; i < endX; i++)
		{
			AddRoad(i, y, 3, fromPlatGuid, toPlatGuid);
		}
	}

	private void AddColRoads(int startY, int endY, int x, uint fromPlatGuid, uint toPlatGuid)
	{
		if (startY < endY)
		{
			for (int i = startY + 1; i < endY; i++)
			{
				AddRoad(x, i, 12, fromPlatGuid, toPlatGuid);
			}
			return;
		}
		for (int num = startY - 1; num > endY; num--)
		{
			AddRoad(x, num, 12, fromPlatGuid, toPlatGuid);
		}
	}

	private bool CheckFirstYEnable(int startY, int endY, int x)
	{
		if (startY < endY)
		{
			for (int i = startY + 1; i <= endY; i++)
			{
				if (nodePath[x][i] != 0)
				{
					return false;
				}
			}
		}
		else
		{
			for (int num = startY - 1; num >= endY; num--)
			{
				if (nodePath[x][num] != 0)
				{
					return false;
				}
			}
		}
		return true;
	}

	private bool CheckFirstXEnable(int startY, int endY, int endX)
	{
		if (startY < endY)
		{
			if (startY + 1 == endY)
			{
				return false;
			}
			for (int i = startY + 1; i < endY; i++)
			{
				if (nodePath[endX][i] == 16)
				{
					return true;
				}
			}
		}
		else
		{
			if (startY - 1 == endY)
			{
				return false;
			}
			for (int num = startY - 1; num > endY; num--)
			{
				if (nodePath[endX][num] == 16)
				{
					return true;
				}
			}
		}
		return false;
	}

	private void ConnectPlat(Vector2Int start, Vector2Int end, uint fromGuid, uint toGuid)
	{
		if (start.y == end.y)
		{
			AddRowRoads(start.x, end.x, start.y, fromGuid, toGuid);
			return;
		}
		if (CheckFirstYEnable(start.y, end.y, start.x))
		{
			AddColRoads(start.y, end.y, start.x, fromGuid, toGuid);
			AddRoad(start.x, end.y, 2 | ((start.y < end.y) ? 4 : 8), fromGuid, toGuid);
			AddRowRoads(start.x, end.x, end.y, fromGuid, toGuid);
			return;
		}
		if (CheckFirstXEnable(start.y, end.y, end.x))
		{
			AddRowRoads(start.x, end.x - 1, start.y, fromGuid, toGuid);
			AddRoad(end.x - 1, start.y, 1 | ((start.y > end.y) ? 4 : 8), fromGuid, toGuid);
			AddColRoads(start.y, end.y, end.x - 1, fromGuid, toGuid);
			AddRoad(end.x - 1, end.y, 2 | ((start.y < end.y) ? 4 : 8), fromGuid, toGuid);
			return;
		}
		if (nodePath[end.x][start.y] == 0 || nodePath[end.x][start.y] != 16)
		{
			AddRowRoads(start.x, end.x, start.y, fromGuid, toGuid);
			AddRoad(end.x, start.y, 1 | ((start.y > end.y) ? 4 : 8), fromGuid, toGuid);
			AddColRoads(start.y, end.y, end.x, fromGuid, toGuid);
			return;
		}
		int num = end.y - start.y;
		int num2 = start.x + 1;
		int num3 = start.y + num / 2;
		AddRowRoads(start.x, num2, start.y, fromGuid, toGuid);
		AddRoad(num2, start.y, 1 | ((start.y > end.y) ? 4 : 8), fromGuid, toGuid);
		AddColRoads(start.y, num3, num2, fromGuid, toGuid);
		AddRoad(num2, num3, 2 | ((start.y < end.y) ? 4 : 8), fromGuid, toGuid);
		AddRowRoads(num2, end.x, num3, fromGuid, toGuid);
		AddRoad(end.x, num3, 1 | ((start.y > end.y) ? 4 : 8), fromGuid, toGuid);
		AddColRoads(num3, end.y, end.x, fromGuid, toGuid);
	}

	private void GenerateMap()
	{
		RogueRunTimeData rogueRuntimeData = AzurWorld.rogueMgr.rogueRuntimeData;
		if (rogueRuntimeData == null)
		{
			return;
		}
		RogueRoom roomByID = GetRoomByID(rogueRuntimeData.beginRoomGuid);
		RogueRoom roomByID2 = GetRoomByID(rogueRuntimeData.curRoomGuid);
		uint levelId = roomByID2.levelId;
		if (roomByID == null || roomByID2 == null)
		{
			return;
		}
		LinkedList<uint> linkedList = new LinkedList<uint>();
		Dictionary<uint, Vector2Int> dictionary = new Dictionary<uint, Vector2Int>();
		List<uint> list = new List<uint>();
		linkedList.AddLast(rogueRuntimeData.beginRoomGuid);
		int num = 0;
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
			for (int num5 = roomByID3.nextNodeList.Count - 1; num5 >= 0; num5--)
			{
				if (!linkedList.Contains(roomByID3.nextNodeList.get_Item(num5)))
				{
					linkedList.AddLast(roomByID3.nextNodeList.get_Item(num5));
				}
			}
			if (roomByID3.levelId != levelId)
			{
				continue;
			}
			int num6 = -(num3 - 1) * 3 / 2 + (num4 - 1) * 3;
			dictionary.Add(value, new Vector2Int(num, num6));
			num2 = Mathf.Min(num2, num6);
			if (--num4 != 0)
			{
				continue;
			}
			list.Clear();
			foreach (uint item in linkedList)
			{
				list.Add(item);
			}
			linkedList.Clear();
			list.Sort((uint roomIdA, uint roomIdB) =>
			{
				RogueRoom roomByID4 = GetRoomByID(roomIdA);
				RogueRoom roomByID5 = GetRoomByID(roomIdB);
				bool flag = roomByID4 != null;
				bool flag2 = roomByID5 != null;
				if (!flag && !flag2)
				{
					return 0;
				}
				if (!flag)
				{
					return -1;
				}
				return (!flag2) ? 1 : roomByID5.nodeSort.CompareTo(roomByID4.nodeSort);
			});
			foreach (uint item2 in list)
			{
				if (!linkedList.Contains(item2))
				{
					linkedList.AddLast(item2);
				}
			}
			num3 = linkedList.Count;
			num4 = num3;
			num += 3;
		}
		row = num - 3 + 1;
		col = -num2 * 2 + 1;
		roadList = new List<Vector2Int>();
		m_roadIndexToPlatDict = new Dictionary<int, List<MapRoadLinkRelationShip>>();
		platList = new List<Vector2Int>();
		titleIdLst = new List<int>();
		titleList = new List<Vector2Int>();
		platPosList = new List<Vector2>();
		platIconList = new List<string>();
		m_platIdList = new List<uint>();
		m_titleToPlatIdList = new List<uint>();
		nodePath = new int[row][];
		for (int num7 = 0; num7 < nodePath.Length; num7++)
		{
			nodePath[num7] = new int[col];
		}
		foreach (uint item3 in dictionary.Keys.ToList())
		{
			Vector2Int vector2Int = new Vector2Int(dictionary.get_Item(item3).x, dictionary.get_Item(item3).y - num2);
			dictionary.set_Item(item3, vector2Int);
			nodePath[vector2Int.x][vector2Int.y] = 16;
			platList.Add(vector2Int);
			m_platIdList.Add(item3);
			if (item3 == rogueRuntimeData.curRoomGuid)
			{
				Formation formation = AzurWorld.formationMgr.GetFormation(AzurWorld.formationMgr.GetCurFormationType());
				ulong num8 = 0uL;
				num8 = formation?.mainControl ?? AzurWorld.heroMgr.GetDefaultHeroGuid();
				int configId = AzurWorld.heroMgr.GetHero().get_Item(num8).configId;
				platIconList.Add($"UI/Icon/Pixel/HeroPixelIcon/tex_icon_hero_{configId}_Idle_4.png");
				m_curRoomPos = vector2Int;
			}
			else
			{
				if (RogueUtil.GetRoomTypeConfigData(item3).id == 4 || RogueUtil.GetRoomTypeConfigData(item3).id == 5)
				{
					titleIdLst.Add(RogueUtil.GetRoomTypeConfigData(item3).id);
					titleList.Add(vector2Int);
					m_titleToPlatIdList.Add(item3);
				}
				platIconList.Add(RogueUtil.GetRoomTypeConfigData(item3).pixelIcon[0] ?? string.Empty);
			}
			if (RogueUtil.GetRoomTypeConfigData(item3).pixelIconDev != null && RogueUtil.GetRoomTypeConfigData(item3).pixelIconDev.Count > 0 && item3 != rogueRuntimeData.curRoomGuid)
			{
				List<float> pixelIconDev = RogueUtil.GetRoomTypeConfigData(item3).pixelIconDev;
				platPosList.Add(new Vector2(pixelIconDev.get_Item(0), pixelIconDev.get_Item(1)));
			}
			else
			{
				platPosList.Add(Vector2Int.zero);
			}
		}
		foreach (KeyValuePair<uint, Vector2Int> item4 in dictionary)
		{
			RogueRoom rogueRoom = AzurWorld.rogueMgr.rogueRuntimeData.roomMapData.get_Item(item4.Key);
			if (rogueRoom.levelId != levelId)
			{
				continue;
			}
			Vector2Int value2 = item4.Value;
			for (int num9 = 0; num9 < rogueRoom.nextNodeList.Count; num9++)
			{
				if (dictionary.TryGetValue(rogueRoom.nextNodeList.get_Item(num9), out var value3))
				{
					ConnectPlat(value2, value3, rogueRoom.roomGuid, rogueRoom.nextNodeList.get_Item(num9));
				}
			}
		}
		CalculateRoomReachability(rogueRuntimeData, dictionary, levelId);
	}

	private void CalculateRoomReachability(RogueRunTimeData rogueRuntime, Dictionary<uint, Vector2Int> nodesMap, uint currentLevelId)
	{
		m_roomReachableDict = new Dictionary<uint, bool>();
		foreach (uint key2 in nodesMap.Keys)
		{
			m_roomReachableDict.set_Item(key2, false);
		}
		foreach (KeyValuePair<uint, RogueRoom> roomMapDatum in rogueRuntime.roomMapData)
		{
			if (nodesMap.ContainsKey(roomMapDatum.Key) && roomMapDatum.Value.state == ERogueRoomStatus.Completed)
			{
				m_roomReachableDict.set_Item(roomMapDatum.Key, true);
			}
		}
		if (nodesMap.ContainsKey(rogueRuntime.curRoomGuid))
		{
			m_roomReachableDict.set_Item(rogueRuntime.curRoomGuid, true);
		}
		HashSet<uint> hashSet = new HashSet<uint>();
		Queue<uint> val = new Queue<uint>();
		val.Enqueue(rogueRuntime.curRoomGuid);
		hashSet.Add(rogueRuntime.curRoomGuid);
		while (val.Count > 0)
		{
			uint key = val.Dequeue();
			if (!rogueRuntime.roomMapData.TryGetValue(key, out var value))
			{
				continue;
			}
			foreach (uint nextNode in value.nextNodeList)
			{
				if (nodesMap.ContainsKey(nextNode) && !hashSet.Contains(nextNode))
				{
					hashSet.Add(nextNode);
					m_roomReachableDict.set_Item(nextNode, true);
					val.Enqueue(nextNode);
				}
			}
		}
	}

	private void DrawMap()
	{
		offset.x = (float)Mathf.Abs(row - col) * 157.4f / 2f;
		offset.y = (float)Mathf.Max(row, col) * 78.7f / 2f;
		content.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, (float)(row + col + 1) * 157.4f);
		content.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, (float)(Mathf.Max(row, col) * 2 + 1) * 78.7f);
		Vector2 vector = ConvertCell2Pos(m_curRoomPos);
		content.anchoredPosition = new Vector2(0f - vector.x, 0f - vector.y);
		listBackNode.totalCount = row * col;
		listBackNode.ReloadData();
		m_timer.AddTimerOnce("OnBackNodeAddEnd", (float deltaTime) =>
		{
			listRoadNode.totalCount = roadList.Count;
			listRoadNode.ReloadData();
			listPlatNode.totalCount = platList.Count;
			listPlatNode.ReloadData();
			listTitleNode.totalCount = titleList.Count;
			listTitleNode.ReloadData();
		}, 0.165f);
	}

	private void OnBtnChallengeAgain()
	{
		PageCommonTipParams pageCommonTipParams = ClassManager.Get<PageCommonTipParams>();
		pageCommonTipParams.txtContent = TDWordsTable.GetValue("ui_rogue_restart_desc");
		pageCommonTipParams.customTips = TDWordsTable.GetValue("ui_rogue_restart_title");
		pageCommonTipParams.confirmCallback = () =>
		{
			AzurWorld.rogueMgr.netReq.ReqRogueChallengeAgain((int errorCode, object msgData) =>
			{
				UIManager.Close(name);
			});
		};
		GameUtil.ShowCommonTip(pageCommonTipParams);
	}

	private void OnBtnGameEnd()
	{
		PageCommonTipParams pageCommonTipParams = ClassManager.Get<PageCommonTipParams>();
		pageCommonTipParams.txtContent = TDWordsTable.GetValue("ui_rogue_exit_desc");
		pageCommonTipParams.customTips = TDWordsTable.GetValue("ui_rogue_exit_title");
		pageCommonTipParams.confirmCallback = () =>
		{
			AzurWorld.rogueMgr.netReq.ReqRogueQuit((int errorCode, object msgData) =>
			{
				UIManager.Close(name);
			});
		};
		GameUtil.ShowCommonTip(pageCommonTipParams);
	}

	private void OnBtnLevel()
	{
		AzurWorld.rogueMgr.netReq.ReqRogueDungeonPause((int errorCode, object msgData) =>
		{
			UIManager.Close(name);
		});
	}
}
