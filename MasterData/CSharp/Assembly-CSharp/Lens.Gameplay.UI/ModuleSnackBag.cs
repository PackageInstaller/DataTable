using System;
using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Protocal.Cs;
using UnityEngine;
using UnityEngine.Events;
using XLua;

namespace Lens.Gameplay.UI;

public class ModuleSnackBag : UIModule
{
	private const string GO_SELECT_NUM_MODULE = "go_selectNumModule";

	private const string LOCAL_POSITION_SELECT_NUM = "localPosition_selectNum";

	private const string GO_MASK = "go_mask";

	private const string LIST_PET_SLOT = "list_PetSlot";

	private const string LIST_HERO_SLOT = "list_HeroSlot";

	private const string ALPHA_HERO_LIST = "alpha_heroList";

	private const string ALPHA_PET_LIST = "alpha_petList";

	private const string FILL_HERO_SATIETY = "fill_heroSatiety";

	private const string COLOR_HERO_FILL = "color_heroFill";

	private const string FILL_PET_SATIETY = "fill_petSatiety";

	private const string COLOR_PET_FILL = "color_petFill";

	private const string ON_CLICK_MASK = "onClick_mask";

	private const string ON_CLICK_SHOW_CONFIG_PAGE = "onClick_showConfigPage";

	private GameObjectBinderWrapBool m_goSelectNumModule;

	private RectTransformBinderWrapVector3 m_localPositionSelectNum;

	private GameObjectBinderWrapBool m_goMask;

	private LListBinderModuleWrap<CellSnackBagSlot1> m_listPetSlot;

	private LListBinderModuleWrap<CellSnackBagSlot> m_listHeroSlot;

	private CanvasGroupBinderWrapFloat m_alphaHeroList;

	private CanvasGroupBinderWrapFloat m_alphaPetList;

	private LImageBinderWrapFloat m_fillHeroSatiety;

	private LImageBinderWrapColor m_colorHeroFill;

	private LImageBinderWrapFloat m_fillPetSatiety;

	private LImageBinderWrapColor m_colorPetFill;

	private LButtonBinderWrap<UnityAction> m_onClickMask;

	private LButtonBinderWrap<UnityAction> m_onClickShowConfigPage;

	private const string SELECT_NUM = "selectNum";

	private const string SELECT_NUM_MOBILE = "selectNumMobile";

	private const string ANI_SELECT_NUM = "ani_selectNum";

	private const string RECT_BOARD = "rect_board";

	private const string IMG_BG = "img_bg";

	private RectTransform m_selectNum;

	private RectTransform m_selectNumMobile;

	private Animation m_aniSelectNum;

	private RectTransform m_rectBoard;

	private LImage m_imgBg;

	private ModuleSelectNum moduleSelectNum;

	private ModuleSelectNum moduleSelectNumMobile;

	private TableComponent<CellSnackBagSlot> m_heroSlotComp;

	private TableComponent<CellSnackBagSlot1> m_petSlotComp;

	private int m_bagType;

	private int m_dragInId;

	private int m_dragInNum;

	private int m_dragInSlotId;

	private CellSnackBagSlot m_dragInHeroSlotCell;

	private CellSnackBagSlot1 m_dragInPetSlotCell;

	private bool m_isSelecting;

	private int? m_needShowStopDragFXId;

	private int? m_needShowStopDragFXId2;

	private List<CellSnackBagSlotParams> m_petSlotParamsList;

	private List<CellSnackBagSlotParams> m_heroSlotParamsList;

	private const int SlotCount = 4;

	private static readonly Vector2[] slotPositions;

	private static readonly string[] snackBagBg;

	public override void BindComponent()
	{
		base.BindComponent();
		m_selectNum = bind.GetComponent<RectTransform>("selectNum");
		m_selectNumMobile = bind.GetComponent<RectTransform>("selectNumMobile");
		m_aniSelectNum = bind.GetComponent<Animation>("ani_selectNum");
		m_rectBoard = bind.GetComponent<RectTransform>("rect_board");
		m_imgBg = bind.GetComponent<LImage>("img_bg");
		m_goSelectNumModule = new GameObjectBinderWrapBool("go_selectNumModule", bind);
		m_localPositionSelectNum = new RectTransformBinderWrapVector3("localPosition_selectNum", bind);
		m_goMask = new GameObjectBinderWrapBool("go_mask", bind);
		m_listPetSlot = new LListBinderModuleWrap<CellSnackBagSlot1>("list_PetSlot", bind, this);
		m_listHeroSlot = new LListBinderModuleWrap<CellSnackBagSlot>("list_HeroSlot", bind, this);
		m_alphaHeroList = new CanvasGroupBinderWrapFloat("alpha_heroList", bind);
		m_alphaPetList = new CanvasGroupBinderWrapFloat("alpha_petList", bind);
		m_fillHeroSatiety = new LImageBinderWrapFloat("fill_heroSatiety", bind);
		m_colorHeroFill = new LImageBinderWrapColor("color_heroFill", bind);
		m_fillPetSatiety = new LImageBinderWrapFloat("fill_petSatiety", bind);
		m_colorPetFill = new LImageBinderWrapColor("color_petFill", bind);
		m_onClickMask = new LButtonBinderWrap<UnityAction>("onClick_mask", bind);
		m_onClickShowConfigPage = new LButtonBinderWrap<UnityAction>("onClick_showConfigPage", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_listPetSlot.Dispose();
		m_listHeroSlot.Dispose();
	}

	private static float GetNumSelectModulePosY()
	{
		if (!AppConfigManager.IsPcPlatformForUI)
		{
			return 58f;
		}
		return 61f;
	}

	static ModuleSnackBag()
	{
		slotPositions = new Vector2[4]
		{
			new Vector2(-227.5f, -13f),
			new Vector2(-76.9f, -5f),
			new Vector2(72.6f, 3f),
			new Vector2(215.5f, 6f)
		};
		snackBagBg = new string[2] { "UI/Texture/Satiety/tex_satiety_bg_01.png", "UI/Texture/Satiety/tex_bag_bg_base02.png" };
		if (slotPositions.Length != 4)
		{
			Debug.LogError($"[ModuleSnackBag] slotPositions数组长度({slotPositions.Length})与SlotCount({4})不匹配！");
		}
	}

	public override void Created()
	{
		if (AppConfigManager.IsPcPlatformForUI)
		{
			m_selectNumMobile.gameObject.SetActive(value: false);
			moduleSelectNum = AddModule<ModuleSelectNum, GameObject>(this, m_selectNum.gameObject);
		}
		else
		{
			m_selectNum.gameObject.SetActive(value: false);
			moduleSelectNumMobile = AddModule<ModuleSelectNum, GameObject>(this, m_selectNumMobile.gameObject);
		}
		m_onClickMask.Add = OnClick_Mask;
		m_onClickShowConfigPage.Add = OnClick_ShowConfigPage;
		m_petSlotComp = AddComponent<TableComponent<CellSnackBagSlot1>>();
		m_heroSlotComp = AddComponent<TableComponent<CellSnackBagSlot>>();
		m_listPetSlot.SetOnAddAction(OnList_AddPetSlot);
		m_listHeroSlot.SetOnAddAction(OnList_AddHeroSlot);
		EventAdapter<EBagEvent>.instance.RegisterEvent(EBagEvent.BagChange, onEvent_refreshMountSnackBag);
		EventAdapter<EBagEvent>.instance.RegisterEvent(EBagEvent.refreshSnackBag, onEvent_refreshMountSnackBag);
	}

	public override void Destroy()
	{
		EventAdapter<EBagEvent>.instance.UnregisterEvent(EBagEvent.BagChange, onEvent_refreshMountSnackBag);
		EventAdapter<EBagEvent>.instance.UnregisterEvent(EBagEvent.refreshSnackBag, onEvent_refreshMountSnackBag);
		base.Destroy();
	}

	private void OnList_AddPetSlot(GameObject go, int index, bool isAnim, CellSnackBagSlot1 cell)
	{
		if (m_petSlotParamsList != null && index < m_petSlotParamsList.Count)
		{
			cell.initCell(m_petSlotParamsList.get_Item(index));
		}
	}

	private void OnList_AddHeroSlot(GameObject go, int index, bool isAnim, CellSnackBagSlot cell)
	{
		if (m_heroSlotParamsList != null && index < m_heroSlotParamsList.Count)
		{
			cell.initCell(m_heroSlotParamsList.get_Item(index));
		}
	}

	public void refreshView()
	{
		if (m_imgBg != null)
		{
			string path = (AppConfigManager.IsPcPlatformForUI ? snackBagBg[0] : snackBagBg[1]);
			m_imgBg.LoadSprite(path, isAtlas: false);
			m_imgBg.SetNativeSize();
		}
		initHeroSlotList(m_listHeroSlot);
		initPetSlotList(m_listPetSlot);
		initSatietyProcess("hero", 1);
		initSatietyProcess("pet", 5);
		m_isSelecting = false;
	}

	public void initHeroSlotList(LListBinderModuleWrap<CellSnackBagSlot> list)
	{
		List<CellSnackBagSlotParams> list2 = new List<CellSnackBagSlotParams>();
		int bagType = 2;
		for (int i = 0; i < 4; i++)
		{
			Vector2 slotPosition = new Vector2(slotPositions[i].x, slotPositions[i].y);
			CellSnackBagSlotParams cellSnackBagSlotParams = new CellSnackBagSlotParams();
			cellSnackBagSlotParams.slotId = i;
			cellSnackBagSlotParams.roleType = 1;
			cellSnackBagSlotParams.slotPosition = slotPosition;
			cellSnackBagSlotParams.bagType = bagType;
			list2.Add(cellSnackBagSlotParams);
		}
		m_heroSlotParamsList = list2;
		list.Count = list2.Count;
	}

	public void initPetSlotList(LListBinderModuleWrap<CellSnackBagSlot1> list)
	{
		List<CellSnackBagSlotParams> list2 = new List<CellSnackBagSlotParams>();
		int bagType = 1;
		for (int i = 0; i < 4; i++)
		{
			int num = 4 - i - 1;
			Vector2 slotPosition = new Vector2(slotPositions[num].x * -1f, slotPositions[num].y);
			CellSnackBagSlotParams cellSnackBagSlotParams = new CellSnackBagSlotParams();
			cellSnackBagSlotParams.slotId = i;
			cellSnackBagSlotParams.roleType = 5;
			cellSnackBagSlotParams.slotPosition = slotPosition;
			cellSnackBagSlotParams.bagType = bagType;
			list2.Add(cellSnackBagSlotParams);
		}
		m_petSlotParamsList = list2;
		list.Count = list2.Count;
	}

	public void initSelectNumModule()
	{
		int dragInNum = m_dragInNum;
		Action<int> valueChangeCallback = (int num) =>
		{
			m_dragInNum = num;
			if (m_bagType == 2 && m_dragInHeroSlotCell != null)
			{
				m_dragInHeroSlotCell.refreshCell(m_dragInId, m_dragInNum);
			}
			else if ((m_bagType == 1) & (m_dragInPetSlotCell != null))
			{
				m_dragInPetSlotCell.refreshCell(m_dragInId, m_dragInNum);
			}
		};
		Action conFirmCallBack = () =>
		{
			OnClick_ConfirmDragIn();
		};
		if (AppConfigManager.IsPcPlatformForUI)
		{
			if (moduleSelectNum != null)
			{
				moduleSelectNum.initModule(valueChangeCallback, conFirmCallBack, dragInNum, 1, m_dragInNum);
			}
		}
		else if (moduleSelectNumMobile != null)
		{
			moduleSelectNumMobile.initModule(valueChangeCallback, conFirmCallBack, dragInNum, 1, m_dragInNum);
		}
	}

	public void initSatietyProcess(string typeName, int roleType)
	{
		string text = "";
		float value = 0f;
		switch (roleType)
		{
		case 1:
		{
			LuaTable table2 = LuaShitManager.GetTable("L_StarHealingStore");
			if (table2 != null)
			{
				LuaTable luaTable = table2.DoFunc<LuaTable>("getCharge");
				if (luaTable != null)
				{
					int num = luaTable.Get<int>("cur_value");
					int num2 = table2.DoFunc<int>("getMaxCharge");
					value = ((num2 > 0) ? ((float)num / (float)num2) : 0f);
					int key2 = table2.DoFunc<int>("getSatietyStatus");
					text = DataConst.SatietyColor.get_Item(key2);
				}
			}
			break;
		}
		case 5:
		{
			ulong equipMountId = AzurWorld.mountMgr.GetEquipMountId();
			LuaTable table = LuaShitManager.GetTable("L_SatietyStore");
			value = table.DoFunc<ulong, float>("getPetSatietyPercent", equipMountId);
			int key = table.DoFunc<ulong, int>("getPetSatietyStatus", equipMountId);
			text = DataConst.SatietyColor.get_Item(key);
			break;
		}
		}
		_ = $"fill_{typeName}Satiety";
		if (typeName == "hero")
		{
			m_fillHeroSatiety.Value = value;
		}
		else if (typeName == "pet")
		{
			m_fillPetSatiety.Value = value;
		}
		if (!string.IsNullOrEmpty(text) && ColorUtility.TryParseHtmlString(text, out var color))
		{
			_ = $"color_{typeName}Fill";
			if (typeName == "hero")
			{
				m_colorHeroFill.Value = color;
			}
			else if (typeName == "pet")
			{
				m_colorPetFill.Value = color;
			}
		}
	}

	public Tuple<int, int> checkRaycastGo(GameObject go)
	{
		for (int i = 0; i < m_listPetSlot.Count; i++)
		{
			CellSnackBagSlot1 cellByIndex = m_petSlotComp.GetCellByIndex(i);
			if (cellByIndex != null && cellByIndex.gameObject == go)
			{
				int slotId = cellByIndex.m_slotId;
				int roleType = cellByIndex.m_roleType;
				return new Tuple<int, int>(slotId, roleType);
			}
		}
		for (int j = 0; j < m_listHeroSlot.Count; j++)
		{
			CellSnackBagSlot cellByIndex2 = m_heroSlotComp.GetCellByIndex(j);
			if (cellByIndex2 != null && cellByIndex2.gameObject == go)
			{
				int slotId2 = cellByIndex2.m_slotId;
				int roleType2 = cellByIndex2.m_roleType;
				return new Tuple<int, int>(slotId2, roleType2);
			}
		}
		return null;
	}

	public void dragInFromBag(int itemId, int itemNum, int toSlotId)
	{
		m_dragInId = itemId;
		m_dragInNum = itemNum;
		m_dragInSlotId = toSlotId;
		if (m_bagType == 2)
		{
			for (int i = 0; i < m_listHeroSlot.Count; i++)
			{
				CellSnackBagSlot cellByIndex = m_heroSlotComp.GetCellByIndex(i);
				if (cellByIndex != null && cellByIndex.m_slotId == m_dragInSlotId)
				{
					m_dragInHeroSlotCell = cellByIndex;
					m_dragInHeroSlotCell.refreshCell(m_dragInId, m_dragInNum);
					m_dragInHeroSlotCell.setSelect(select: true);
					m_isSelecting = true;
					m_goSelectNumModule.Value = m_isSelecting;
					if (m_rectBoard != null && m_dragInHeroSlotCell.uiBinding != null)
					{
						Vector3 position = m_dragInHeroSlotCell.uiBinding.gameObject.transform.position;
						Vector3 vector = m_rectBoard.transform.InverseTransformPoint(position);
						m_localPositionSelectNum.Value = new Vector3(vector.x, GetNumSelectModulePosY(), 0f);
					}
					initSelectNumModule();
					break;
				}
			}
		}
		else
		{
			for (int j = 0; j < m_listPetSlot.Count; j++)
			{
				CellSnackBagSlot1 cellByIndex2 = m_petSlotComp.GetCellByIndex(j);
				if (cellByIndex2 != null && cellByIndex2.m_slotId == m_dragInSlotId)
				{
					m_dragInPetSlotCell = cellByIndex2;
					m_dragInPetSlotCell.refreshCell(m_dragInId, m_dragInNum);
					m_dragInPetSlotCell.setSelect(select: true);
					m_isSelecting = true;
					m_goSelectNumModule.Value = m_isSelecting;
					if (m_rectBoard != null && m_dragInPetSlotCell.uiBinding != null)
					{
						Vector3 position2 = m_dragInPetSlotCell.uiBinding.gameObject.transform.position;
						Vector3 vector2 = m_rectBoard.transform.InverseTransformPoint(position2);
						m_localPositionSelectNum.Value = new Vector3(vector2.x, GetNumSelectModulePosY(), 0f);
					}
					initSelectNumModule();
					break;
				}
			}
		}
		m_goMask.Value = true;
		recordNeedShowStopDragFXId(toSlotId);
	}

	public void setParentDragging(bool dragging)
	{
		for (int i = 0; i < m_listPetSlot.Count; i++)
		{
			m_petSlotComp.GetCellByIndex(i)?.setParentDragging(dragging);
		}
	}

	public void dragInFromBagWithoutSelectNum(int itemId, int itemNum, int toSlotId, int fromBag = -1)
	{
		CSOperateSnackBag cSOperateSnackBag = ProtoFactory.Get<CSOperateSnackBag>();
		cSOperateSnackBag.sourceBag = (uint)((fromBag == -1) ? m_bagType : fromBag);
		cSOperateSnackBag.operateType = 1u;
		cSOperateSnackBag.sourceSlot = (uint)toSlotId;
		cSOperateSnackBag.itemId = (uint)itemId;
		cSOperateSnackBag.itemNum = (uint)itemNum;
		AzurWorld.BagMgr.req_CSProtoOperateSnackBag(cSOperateSnackBag);
		recordNeedShowStopDragFXId(toSlotId);
	}

	public void dragInFromSelf(int fromSlotId, int toSlotId, int fromBag = -1)
	{
		CSOperateSnackBag cSOperateSnackBag = ProtoFactory.Get<CSOperateSnackBag>();
		cSOperateSnackBag.sourceBag = (uint)((fromBag == -1) ? m_bagType : fromBag);
		cSOperateSnackBag.targetBag = (uint)m_bagType;
		cSOperateSnackBag.operateType = 2u;
		cSOperateSnackBag.sourceSlot = (uint)fromSlotId;
		cSOperateSnackBag.targetSlot = (uint)toSlotId;
		AzurWorld.BagMgr.req_CSProtoOperateSnackBag(cSOperateSnackBag);
		SnackSlot snackBagSlot = AzurWorld.BagMgr.getSnackBagSlot(m_bagType, toSlotId);
		if (snackBagSlot != null && snackBagSlot.itemNum != 0)
		{
			m_needShowStopDragFXId2 = fromSlotId;
		}
		recordNeedShowStopDragFXId(toSlotId);
	}

	public void dragOut(int fromSlotId)
	{
		CSOperateSnackBag cSOperateSnackBag = ProtoFactory.Get<CSOperateSnackBag>();
		cSOperateSnackBag.sourceBag = (uint)m_bagType;
		cSOperateSnackBag.operateType = 0u;
		cSOperateSnackBag.sourceSlot = (uint)fromSlotId;
		AzurWorld.BagMgr.req_CSProtoOperateSnackBag(cSOperateSnackBag);
	}

	public bool checkIsSelectingNum()
	{
		return m_isSelecting;
	}

	public void resetEdit()
	{
		initHeroSlotList(m_listHeroSlot);
		initPetSlotList(m_listPetSlot);
		m_goMask.Value = false;
		if (m_isSelecting)
		{
			if (m_aniSelectNum != null)
			{
				m_aniSelectNum.Stop();
				m_aniSelectNum.Play("anim_bag_numSelect_hide");
			}
			LuaTable table = LuaShitManager.GetTable("L_TimerManager");
			if (table != null)
			{
				table.DoAction<object, string, Action, float>("newOrResetTimer", this, "hideNumSelectModule", () =>
				{
					m_goSelectNumModule.Value = false;
				}, 0.7f);
			}
		}
		m_isSelecting = false;
	}

	public void onEvent_refreshMountSnackBag(EBagEvent events, VarList varList)
	{
		resetEdit();
		playCancelDragFX();
	}

	public void playFX(string name, int slotId)
	{
		for (int i = 0; i < m_listPetSlot.Count; i++)
		{
			CellSnackBagSlot1 cellByIndex = m_petSlotComp.GetCellByIndex(i);
			if (cellByIndex != null && cellByIndex.m_slotId == slotId)
			{
				cellByIndex.playFX(name);
				return;
			}
		}
		for (int j = 0; j < m_listHeroSlot.Count; j++)
		{
			CellSnackBagSlot cellByIndex2 = m_heroSlotComp.GetCellByIndex(j);
			if (cellByIndex2 != null && cellByIndex2.m_slotId == slotId)
			{
				cellByIndex2.playFX(name);
				break;
			}
		}
	}

	public void playCancelDragFX()
	{
		if (m_needShowStopDragFXId.HasValue)
		{
			playFX("anim_cellicon_stopDrag", m_needShowStopDragFXId.Value);
			m_needShowStopDragFXId = null;
		}
		if (m_needShowStopDragFXId2.HasValue)
		{
			playFX("anim_cellicon_stopDrag", m_needShowStopDragFXId2.Value);
			m_needShowStopDragFXId2 = null;
		}
	}

	public void recordNeedShowStopDragFXId(int id)
	{
		m_needShowStopDragFXId = id;
	}

	private bool IsEmpty(object obj)
	{
		if (obj == null)
		{
			return true;
		}
		if (obj is string value)
		{
			return string.IsNullOrEmpty(value);
		}
		if (obj is int num)
		{
			return num == 0;
		}
		if (obj is float num2)
		{
			return num2 == 0f;
		}
		return false;
	}

	public void setBagType(int bagType)
	{
		m_bagType = bagType;
	}

	public void OnClick_ConfirmDragIn()
	{
		CSOperateSnackBag cSOperateSnackBag = ProtoFactory.Get<CSOperateSnackBag>();
		cSOperateSnackBag.sourceBag = (uint)m_bagType;
		cSOperateSnackBag.operateType = 1u;
		cSOperateSnackBag.sourceSlot = (uint)m_dragInSlotId;
		cSOperateSnackBag.itemId = (uint)m_dragInId;
		cSOperateSnackBag.itemNum = (uint)m_dragInNum;
		AzurWorld.BagMgr.req_CSProtoOperateSnackBag(cSOperateSnackBag);
		m_goSelectNumModule.Value = false;
	}

	public void OnClick_Mask()
	{
		resetEdit();
		EventAdapter<EBagEvent>.instance.DispatchEvent(EBagEvent.CancelDrag, new VarList().AddInt(m_dragInId));
	}

	public void OnClick_ShowConfigPage()
	{
		UIManager.Open("pageSnackBagConfigTip");
	}
}
