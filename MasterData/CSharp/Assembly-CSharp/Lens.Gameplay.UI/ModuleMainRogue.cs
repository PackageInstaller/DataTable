using System.Collections.Generic;
using System.Text;
using AK.Wwise;
using Azur.Gameplay.Core;
using Azur.Gameplay.Log;
using Azur.Gameplay.Rogue;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Lens.Gameplay.UI;

public class ModuleMainRogue : UIModule
{
	public class CellProcess : UIModule
	{
		private const string NODE_PRE = "nodePre";

		private const string NODE_CUR = "nodeCur";

		private const string NODE_PST = "nodePst";

		private const string LINE_ON = "lineOn";

		private const string LINE_OFF = "lineOff";

		private const string LINE = "line";

		private const string IMG_NODE_PRE = "imgNodePre";

		public void SetType(int type, bool isLast)
		{
			bind.GetComponent<RectTransform>("nodePre").gameObject.SetActive(type > 0);
			bind.GetComponent<RectTransform>("nodeCur").gameObject.SetActive(type == 0);
			bind.GetComponent<RectTransform>("nodePst").gameObject.SetActive(type < 0);
			bind.GetComponent<RectTransform>("line").gameObject.SetActive(!isLast);
			if (!isLast)
			{
				bind.GetComponent<RectTransform>("lineOn").gameObject.SetActive(type > 0);
				bind.GetComponent<RectTransform>("lineOff").gameObject.SetActive(type <= 0);
			}
			TDRogueRoomsubtype data = TDBaseTable<TDRogueRoomsubtypeTable, TDRogueRoomsubtype, int>.GetData(type);
			if (data != null)
			{
				LImage component = bind.GetComponent<LImage>("imgNodePre");
				component.LoadSprite(data.roadsubicon[0]);
				component.SetNativeSize();
			}
		}

		public override void Created()
		{
		}
	}

	private const string ON_CLICK_DRAGON = "onClick_dragon";

	private const string LIST_PROCESS = "list_process";

	private const string ON_CLICK_MAP = "onClick_map";

	private const string RECT_PROCESS = "rect_process";

	private const string LIST_DRAGONS = "list_dragons";

	private const string ON_CLICK_EXIT = "onClick_exit";

	private const string TXT_LEVEL = "txt_level";

	private const string TXT_LEVEL_MOBILE = "txt_level_mobile";

	private const string GO_LEVEL_MOBILE = "go_level_mobile";

	private const string GO_LEVEL = "go_level";

	private const string GO_EXIT = "go_exit";

	private const string GO_KEY = "go_key";

	private LButtonBinderWrap<UnityAction> m_onClickDragon;

	private LButtonBinderWrap<UnityAction> m_onClickMap;

	private LButtonBinderWrap<UnityAction> m_onClickExit;

	private LTextMeshProUGUIBinderWrap<string> m_txtLevel;

	private LTextMeshProUGUIBinderWrap<string> m_txtLevelMobile;

	private GameObjectBinderWrapBool m_go_level_mobile;

	private GameObjectBinderWrapBool m_go_level;

	private GameObjectBinderWrapBool m_go_key;

	private GameObjectBinderWrapBool m_go_exit;

	private const string HORIZONTAL_PADDING = "horizontal_padding";

	private HorizontalLayoutGroup m_listHorizontalLayoutGroup;

	private TableComponent<CellProcess> tableProcessCell;

	private TableComponent<CellRogueCommonTxtImg> tableDragonCell;

	private uint curLevelId;

	private List<int> processStateList = new List<int>();

	private readonly (int value, string symbol)[] romanMap = new (int, string)[5]
	{
		(10, "Ⅹ"),
		(9, "Ⅸ"),
		(5, "Ⅴ"),
		(4, "Ⅳ"),
		(1, "Ⅰ")
	};

	public override void BindComponent()
	{
		base.BindComponent();
		m_onClickDragon = new LButtonBinderWrap<UnityAction>("onClick_dragon", bind);
		m_onClickMap = new LButtonBinderWrap<UnityAction>("onClick_map", bind);
		m_onClickExit = new LButtonBinderWrap<UnityAction>("onClick_exit", bind);
		m_txtLevel = new LTextMeshProUGUIBinderWrap<string>("txt_level", bind);
		m_txtLevelMobile = new LTextMeshProUGUIBinderWrap<string>("txt_level_mobile", bind);
		m_go_level_mobile = new GameObjectBinderWrapBool("go_level_mobile", bind);
		m_go_level = new GameObjectBinderWrapBool("go_level", bind);
		m_go_exit = new GameObjectBinderWrapBool("go_exit", bind);
		m_go_key = new GameObjectBinderWrapBool("go_key", bind);
	}

	public override void Created()
	{
		if (AzurWorld.rogueMgr.rogueRuntimeData == null)
		{
			MJLog.LogError("rogueRuntime is null !!!");
			return;
		}
		if (AppConfigManager.IsPcPlatformForUI)
		{
			m_go_level_mobile.Value = false;
			m_go_level.Value = true;
			m_go_key.Value = true;
			m_go_exit.Value = true;
		}
		else
		{
			m_go_level_mobile.Value = true;
			m_go_level.Value = false;
			m_go_key.Value = false;
			m_go_exit.Value = false;
		}
		CaculateDeepth();
		RefreshMultiPlatformConfig();
		tableProcessCell = AddComponent<TableComponent<CellProcess>>();
		tableDragonCell = AddComponent<TableComponent<CellRogueCommonTxtImg>>();
		LList lList = bind.Get<LList>("list_process");
		lList.onAddHandler = OnProcessList_AddCell;
		lList.totalCount = processStateList.Count;
		lList.ReloadData();
		LayoutRebuilder.ForceRebuildLayoutImmediate(lList.gameObject.transform as RectTransform);
		LayoutRebuilder.ForceRebuildLayoutImmediate(bind.Get<RectTransform>("rect_process"));
		LList lList2 = bind.Get<LList>("list_dragons");
		lList2.onAddHandler = OnDragonList_AddCell;
		lList2.totalCount = AzurWorld.rogueMgr.rogueRuntimeData.dragonHolder.dragonList.Count;
		lList2.ReloadData();
		m_onClickDragon.Add = OnClickDragon;
		m_onClickMap.Add = OnClickMap;
		m_onClickExit.Add = OnClickExit;
		AzurWorld.rogueMgr.RegisterEvent(ERogueEvent.RefreshCarpsInfo, RefreshArtifactCount);
		AzurWorld.rogueMgr.RegisterEvent(ERogueEvent.RefreshDragonsInfo, RefreshArtifactCount);
		m_txtLevel.Value = ToRoman((int)AzurWorld.rogueMgr.rogueRuntimeData.curRoomGuid >> 16);
		m_txtLevelMobile.Value = ToRoman((int)AzurWorld.rogueMgr.rogueRuntimeData.curRoomGuid >> 16);
	}

	public override void Destroy()
	{
		AzurWorld.rogueMgr.UnregisterEvent(ERogueEvent.RefreshCarpsInfo, RefreshArtifactCount);
		AzurWorld.rogueMgr.UnregisterEvent(ERogueEvent.RefreshDragonsInfo, RefreshArtifactCount);
		base.Destroy();
	}

	private string ToRoman(int number)
	{
		if (number <= 0 || number > 40)
		{
			return number.ToString();
		}
		StringBuilder stringBuilder = new StringBuilder();
		(int, string)[] array = romanMap;
		for (int i = 0; i < array.Length; i++)
		{
			var (num, value) = array[i];
			while (number >= num)
			{
				stringBuilder.Append(value);
				number -= num;
			}
		}
		return stringBuilder.ToString();
	}

	private void OnProcessList_AddCell(GameObject go, int index, bool isAnim)
	{
		tableProcessCell.Spawn(go, index).SetType(processStateList.get_Item(index), index == processStateList.Count - 1);
	}

	private void OnDragonList_AddCell(GameObject go, int index, bool isAnim)
	{
		List<int> dragonList = AzurWorld.rogueMgr.rogueRuntimeData.dragonHolder.dragonList;
		if (index < 0 || index >= dragonList.Count)
		{
			return;
		}
		CellRogueCommonTxtImg cellRogueCommonTxtImg = tableDragonCell.Spawn(go, index);
		TDRogueDragon data = TDBaseTable<TDRogueDragonTable, TDRogueDragon, int>.GetData(dragonList.get_Item(index));
		if (data != null)
		{
			int index2 = 0;
			if (AzurWorld.rogueMgr.rogueRuntimeData.dragonHolder.dragonLevelDic.ContainsKey(data.id))
			{
				index2 = AzurWorld.rogueMgr.rogueRuntimeData.dragonHolder.dragonLevelDic.get_Item(data.id).m_NowLevel - 1;
			}
			string icon = data.GetIcon(index2);
			cellRogueCommonTxtImg.SetImage(icon);
		}
	}

	private void OnClickExit()
	{
		UIManager.Open<PageRogueInsideLeaveMidway>();
	}

	private void OnClickMap()
	{
		UIManager.Open<PageRogueMap>();
	}

	private void OnClickDragon()
	{
		AudioManager.Play("Play_SFX_System_UI_Roguelike_Halidom_Click");
		UIManager.Open<PageRogueInsideCheckDragon>();
	}

	private void RefreshArtifactCount(ERogueEvent id, VarList arg)
	{
		LList lList = bind.Get<LList>("list_dragons");
		lList.totalCount = AzurWorld.rogueMgr.rogueRuntimeData.dragonHolder.dragonList.Count;
		lList.ReloadData();
	}

	private void RefreshMultiPlatformConfig()
	{
		if (!AppConfigManager.IsPcPlatformForUI)
		{
			m_listHorizontalLayoutGroup = bind.GetComponent<HorizontalLayoutGroup>("listHorizontalLayoutGroup");
			m_listHorizontalLayoutGroup.padding = new RectOffset(12, 15, 0, 0);
		}
	}

	private void CaculateDeepth()
	{
		processStateList.Clear();
		bool flag = false;
		RogueRunTimeData rogueRuntimeData = AzurWorld.rogueMgr.rogueRuntimeData;
		curLevelId = rogueRuntimeData.GetCurRogueRoom()?.levelId ?? 0;
		RogueRoom value = rogueRuntimeData.roomMapData.get_Item(rogueRuntimeData.beginRoomGuid);
		while (value != null)
		{
			if (value.levelId == curLevelId)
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
			int num = 0;
			foreach (uint item in nextNodeList)
			{
				if (rogueRuntimeData.roomMapData.TryGetValue(item, out var value2) && value2.state == ERogueRoomStatus.Completed)
				{
					num++;
				}
			}
			foreach (uint item2 in nextNodeList)
			{
				if (rogueRuntimeData.roomMapData.TryGetValue(item2, out value) && value.state == ERogueRoomStatus.Completed && (num == 1 || value.roomType != ERogueNodeType.Shop))
				{
					break;
				}
			}
		}
	}

	private void OnMainTabInput(bool isPress)
	{
		UIManager.Open<PageRogueMap>();
	}
}
