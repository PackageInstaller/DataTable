using System.Collections.Generic;
using AK.Wwise;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Table;
using Azur.Gameplay.World.WorldInteract;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI;
using UnityEngine;
using XLua;

namespace Azur.Gameplay.UI.Interact;

[CSPage("interactive")]
public sealed class PageInteractive : Page
{
	private const string MODULE_INTERACT = "module_interact";

	private UIBindingBinderWrap<ModuleCommonInteract> m_moduleInteract;

	private int m_iSelectedIndex = -1;

	private readonly List<WorldInteractData> m_InteractDataShowList = new List<WorldInteractData>();

	private readonly List<InteractItemData> m_InteractItemDataList = new List<InteractItemData>();

	private readonly List<WorldInteractData> m_TmpSrcDataList = new List<WorldInteractData>();

	private readonly List<InteractItemData> m_TmpSrcItemList = new List<InteractItemData>();

	private readonly PageInteractiveCellData m_CellData = new PageInteractiveCellData();

	private int m_PlayerSelectedSid = -1;

	private static readonly HashSet<InteractType> dividingList = new HashSet<InteractType> { InteractType.InteractAstraxiom };

	private int SelectedIndex
	{
		get
		{
			return m_iSelectedIndex;
		}
		set
		{
			m_iSelectedIndex = Mathf.Clamp(value, -1, InteractDataShowCount - 1);
		}
	}

	private int InteractDataShowCount => m_InteractDataShowList.Count;

	public override void BindComponent()
	{
		base.BindComponent();
		m_moduleInteract = new UIBindingBinderWrap<ModuleCommonInteract>("module_interact", bind, this);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_moduleInteract.Dispose();
	}

	public override void Created()
	{
	}

	public override void OnPreOpen()
	{
	}

	public override void OnOpen()
	{
		m_moduleInteract.Value.SetHoverCb(OnHoverCb);
		base.OnOpen();
		m_PlayerSelectedSid = -1;
		Data_OnChanged(null);
	}

	public override void OnClose()
	{
		m_PlayerSelectedSid = -1;
		Data_OnChanged(null);
		base.OnClose();
	}

	public override void OnHide()
	{
		base.OnHide();
	}

	public void SetWorldInteractUI(List<WorldInteractData> dataList)
	{
		if (AzurWorld.Instance.inGame)
		{
			int playerSelectedSid = m_PlayerSelectedSid;
			Data_OnChanged(dataList);
			int index = RefreshInteractList(playerSelectedSid);
			SelectCell(index);
		}
	}

	public void ClearWorldInteractUI()
	{
		if (AzurWorld.Instance.inGame)
		{
			m_PlayerSelectedSid = -1;
			Data_OnChanged(null);
			int index = RefreshInteractList(-1);
			SelectCell(index);
		}
	}

	private WorldInteractData Data_GetFromShowList(int index)
	{
		if (index >= 0 && index < m_InteractDataShowList.Count)
		{
			return m_InteractDataShowList.get_Item(index);
		}
		return null;
	}

	private void Data_OnChanged(List<WorldInteractData> dataList)
	{
		foreach (InteractItemData interactItemData in m_InteractItemDataList)
		{
			ClassManager.Free(interactItemData);
		}
		m_InteractItemDataList.Clear();
		m_InteractDataShowList.Clear();
		m_TmpSrcDataList.Clear();
		m_TmpSrcItemList.Clear();
		if (dataList == null)
		{
			return;
		}
		for (int i = 0; i < dataList.Count; i++)
		{
			WorldInteractData worldInteractData = dataList.get_Item(i);
			if (WorldAdapter.CheckCanShowBtn(worldInteractData.ConfigId, out var showLock))
			{
				m_InteractDataShowList.Add(worldInteractData);
				m_InteractItemDataList.Add(CreateData(worldInteractData, showLock));
			}
		}
	}

	private bool IsAffectedByCD(WorldInteractData data)
	{
		if (data != null)
		{
			return data.Config.interactCD > 0;
		}
		return true;
	}

	private InteractItemData CreateData(WorldInteractData data, bool showLock)
	{
		InteractItemData interactItemData = ClassManager.Get<InteractItemData>();
		interactItemData.interactType = (int)data.InteractType;
		interactItemData.icon = data.BtnIcon;
		interactItemData.txt_content = data.buttonShowText;
		interactItemData.bLock = showLock;
		interactItemData.noReddot = !data.showReddot;
		interactItemData.bPress = data.press;
		if (showLock)
		{
			interactItemData.lockSystemId = GetSystemUnlockId(data.Config);
		}
		return interactItemData;
	}

	private static int GetSystemUnlockId(TDWorldInteract tdWorldInteractData)
	{
		if (tdWorldInteractData != null)
		{
			int count = tdWorldInteractData.interactCond.Count;
			for (int i = 0; i < count; i++)
			{
				List<int> list = tdWorldInteractData.interactCond.get_Item(i);
				if (list != null && list.Count >= 2 && list.get_Item(0) == 12042)
				{
					return list.get_Item(1);
				}
			}
		}
		return 0;
	}

	private bool InvokeClick(WorldInteractData data)
	{
		if (data == null)
		{
			return false;
		}
		string interactSE = data.Config.interactSE;
		if (!string.IsNullOrEmpty(interactSE))
		{
			EntityHandle playerMainControl = AzurWorld.playerMgr.myPlayerData.GetPlayerMainControl();
			if (playerMainControl != null)
			{
				GameObject gameObject = playerMainControl.entity.transform.gameObject;
				if ((bool)gameObject)
				{
					AudioManager.Play(interactSE, gameObject);
				}
			}
		}
		TDWorldInteract value = data.Config;
		if (value != null)
		{
			int count = value.interactCond.Count;
			for (int i = 0; i < count; i++)
			{
				List<int> list = value.interactCond.get_Item(i);
				if (list == null || list.Count < 2)
				{
					continue;
				}
				int num = list.get_Item(0);
				int num2 = list.get_Item(1);
				if (num == 12042)
				{
					if (!AzurWorld.IntegrateMgr.SystemUnlockModule.CheckAndTip(num2))
					{
						return false;
					}
					continue;
				}
				LuaTable luaTable = LuaManager.GetLuaEnv().NewTable();
				for (int j = 0; j < list.Count; j++)
				{
					luaTable.Set(j + 1, list.get_Item(j));
				}
				if (!LuaShitManager.ConditionManager.DoFunc<LuaTable, bool>("singleIsComplete", luaTable))
				{
					WorldAdapter.ShowFlyMsg(WorldAdapter.GetConditionTipDesc($"{num}#{num2}", isGroup: false));
					return false;
				}
			}
		}
		m_CellData?.SetInteractiveCD(data.Config.interactCD);
		return AzurWorld.InteractMgr.TryTriggerButtonClick(data.sId);
	}

	private void SelectCell(int index)
	{
		if (isShowed)
		{
			WorldInteractData worldInteractData = Data_GetFromShowList(index);
			SelectedIndex = index;
			if (worldInteractData != null)
			{
				AzurWorld.InteractMgr.TryNotifyButtonSelected(worldInteractData.sId);
				VarList varList = VarList.Get();
				varList.AddInt(worldInteractData.sId);
				EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.OnSelectInteractBtn, varList);
			}
			else
			{
				VarList varList2 = VarList.Get();
				varList2.AddInt(-1);
				EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.OnSelectInteractBtn, varList2);
			}
		}
	}

	private int RefreshInteractList(int selectedSid)
	{
		List<InteractItemData> interactItemDataList = GetInteractItemDataList();
		int num = 0;
		bool flag = selectedSid < 0;
		for (int i = 0; i < m_InteractDataShowList.Count; i++)
		{
			WorldInteractData worldInteractData = m_InteractDataShowList.get_Item(i);
			if (worldInteractData != null && worldInteractData.sId == selectedSid)
			{
				num = i;
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			m_PlayerSelectedSid = -1;
		}
		if (!AppConfigManager.IsMobilePlatformForUI)
		{
			CameraManager.uiCanScaleView = interactItemDataList == null || interactItemDataList.Count <= 0;
		}
		m_moduleInteract.Value.setData(1, num, interactItemDataList, OnClickCb);
		return num;
	}

	private List<InteractItemData> GetInteractItemDataList()
	{
		for (int i = 0; i < m_InteractItemDataList.Count; i++)
		{
			m_InteractItemDataList.get_Item(i).showDividingLineAfter = false;
		}
		if (m_InteractItemDataList.Count <= 1)
		{
			return m_InteractItemDataList;
		}
		int num = SortByDividingGroup();
		if (num > 0 && num < m_InteractItemDataList.Count)
		{
			m_InteractItemDataList.get_Item(num - 1).showDividingLineAfter = true;
		}
		return m_InteractItemDataList;
	}

	private int SortByDividingGroup()
	{
		m_TmpSrcDataList.Clear();
		m_TmpSrcItemList.Clear();
		for (int i = 0; i < m_InteractItemDataList.Count; i++)
		{
			if (IsNeedDividing(m_InteractItemDataList.get_Item(i).interactType))
			{
				m_TmpSrcDataList.Add(m_InteractDataShowList.get_Item(i));
				m_TmpSrcItemList.Add(m_InteractItemDataList.get_Item(i));
			}
		}
		int count = m_TmpSrcItemList.Count;
		if (count == 0 || count == m_InteractItemDataList.Count)
		{
			return count;
		}
		for (int j = 0; j < m_InteractItemDataList.Count; j++)
		{
			if (!IsNeedDividing(m_InteractItemDataList.get_Item(j).interactType))
			{
				m_TmpSrcDataList.Add(m_InteractDataShowList.get_Item(j));
				m_TmpSrcItemList.Add(m_InteractItemDataList.get_Item(j));
			}
		}
		m_InteractDataShowList.Clear();
		m_InteractDataShowList.AddRange(m_TmpSrcDataList);
		m_InteractItemDataList.Clear();
		m_InteractItemDataList.AddRange(m_TmpSrcItemList);
		return count;
	}

	private bool IsNeedDividing(int interactType)
	{
		return dividingList.Contains((InteractType)interactType);
	}

	public void OnHoverCb(int index)
	{
		if (SelectedIndex != index)
		{
			WorldInteractData worldInteractData = Data_GetFromShowList(index);
			if (worldInteractData != null)
			{
				m_PlayerSelectedSid = worldInteractData.sId;
				SelectCell(index);
			}
		}
	}

	private void OnClickCb(int index)
	{
		bool flag = SelectedIndex != index;
		SelectedIndex = index;
		WorldInteractData worldInteractData = Data_GetFromShowList(index);
		if (worldInteractData != null)
		{
			if (flag)
			{
				m_PlayerSelectedSid = worldInteractData.sId;
			}
			if (!IsAffectedByCD(worldInteractData) || !m_CellData.IsInInteractiveCD())
			{
				AzurWorld.InteractMgr.TryTrackInteraction(worldInteractData.sId);
				InvokeClick(worldInteractData);
			}
		}
	}
}
