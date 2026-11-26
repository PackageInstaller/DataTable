using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class ModuleBattleBuff_Boss : UIModule
{
	private const string SCROLL_BUFF = "scrollBuff";

	private const string BUFF_SHORT_SHOW = "buffShortShow";

	private const string BUFF_SHOW = "buffShow";

	private const string DEBUFF_SHOW = "debuffShow";

	private LToggleBinderWrapBool m_buffShortShow;

	private GameObjectBinderWrapBool m_buffShow;

	private GameObjectBinderWrapBool m_debuffShow;

	private const string LIST_SCROLL_BUFF = "list_scrollBuff";

	private LList m_listScrollBuff;

	private TableComponent<CellBuffElement> m_buffList;

	private TimerComponent m_timer;

	private EntityHandle m_aliveEntityHandle;

	private Dictionary<int, bool> m_buffMaps = new Dictionary<int, bool>();

	private List<ModuleBattleBuff.BuffData> m_buffDataList = new List<ModuleBattleBuff.BuffData>();

	private int m_entityId;

	private int m_buffLimit;

	private bool m_isElementRefresh = true;

	private int m_monitorId;

	private int m_monitorEntityId;

	public EntityHandle AliveEntityHandle => m_aliveEntityHandle;

	public override void BindComponent()
	{
		base.BindComponent();
		m_listScrollBuff = bind.GetComponent<LList>("list_scrollBuff");
		m_buffShortShow = new LToggleBinderWrapBool("buffShortShow", bind);
		m_buffShow = new GameObjectBinderWrapBool("buffShow", bind);
		m_debuffShow = new GameObjectBinderWrapBool("debuffShow", bind);
	}

	public override void Created()
	{
		m_timer = AddComponent<TimerComponent>();
		m_buffList = AddComponent<TableComponent<CellBuffElement>>();
		m_listScrollBuff.onAddHandler = OnList_AddCellBuff;
		m_listScrollBuff.onDeleteHandler = OnList_DeleteCellBuff;
		m_buffDataList.Clear();
		m_buffMaps.Clear();
		OnOpen();
	}

	private void OnList_AddCellBuff(GameObject go, int index, bool isAnim)
	{
		CellBuffElement cellBuffElement = m_buffList.Spawn(go, index);
		ModuleBattleBuff.BuffData buffData = m_buffDataList.get_Item(index);
		cellBuffElement.SetCellBuffElement(buffData.element, buffData.addNum, buffData.isNew);
	}

	private void OnList_DeleteCellBuff(GameObject go, int index, bool isAnim)
	{
		m_buffList.Despawn(index);
	}

	public override void OnOpen()
	{
		ResetTimer();
		RemoveListeners();
		m_timer.AddTimer("RefreshTimer", SetTime, 0.1f);
		RegisterListeners();
	}

	private void SetTime(float deltaTime)
	{
		if (EntityManager.GetEntity(m_entityId) == null)
		{
			if (m_aliveEntityHandle?.GetEntity<AliveEntity>() != null)
			{
				m_aliveEntityHandle = null;
				m_listScrollBuff.totalCount = 0;
				m_listScrollBuff.ReloadData();
			}
		}
		else
		{
			if (m_buffDataList.Count == 0)
			{
				return;
			}
			int num = 0;
			List<BaseElement> existElements = (m_aliveEntityHandle.entity as AliveEntity).data.elementProperty.existElements;
			int count = existElements.Count;
			for (int i = 0; i < count; i++)
			{
				if (CheckBuffIsShow(existElements.get_Item(i)))
				{
					num++;
				}
			}
			if (num < m_buffDataList.Count)
			{
				BuffRefresh();
			}
			foreach (CellBuffElement value in m_buffList.GetCells().Values)
			{
				value.RefreshLocalBuff();
			}
		}
	}

	public void InitBuff(EntityHandle entityHandle, int stackLimit, int buffLimit, bool subBuff)
	{
		m_buffLimit = buffLimit;
		m_listScrollBuff.totalCount = 0;
		m_listScrollBuff.ReloadData();
		m_buffDataList.Clear();
		RemoveListener();
		if (entityHandle != null)
		{
			m_aliveEntityHandle = entityHandle;
			m_entityId = m_aliveEntityHandle.entity.data.entityId;
			AddListener();
			BuffRefresh();
		}
	}

	public void SetHPType(int listCount)
	{
		if (listCount == 3)
		{
			m_buffShortShow.Value = true;
			m_buffShow.Value = false;
			m_debuffShow.Value = false;
		}
	}

	private void AddListener()
	{
		if (m_aliveEntityHandle != null && m_aliveEntityHandle.entity != null)
		{
			RemoveListener();
			m_monitorEntityId = m_aliveEntityHandle.entity.data.entityId;
			m_monitorId = ElementMonitorManager.RegisterCheck(m_monitorEntityId, OnElementCheck, OnAddElement, OnRemoveElement, callOnce: true);
		}
	}

	private void RemoveListener()
	{
		if (m_monitorId != 0)
		{
			ElementMonitorManager.UnRegisterCheck(m_monitorEntityId, m_monitorId);
		}
		m_monitorId = 0;
		m_monitorEntityId = 0;
	}

	private bool OnElementCheck(ElementSnapshot element)
	{
		if (!TDBaseTable<TDBuffInfoTable, TDBuffInfo, int>.GetInstance().IsContainKey(element.elementId))
		{
			return false;
		}
		if (TDBaseTable<TDBuffInfoTable, TDBuffInfo, int>.GetData(element.elementId) == null)
		{
			return false;
		}
		return true;
	}

	private void OnAddElement(ElementSnapshot element)
	{
		BuffRefresh();
	}

	private void OnRemoveElement(ElementSnapshot element)
	{
		BuffRefresh();
	}

	private bool CheckBuffIsShow(BaseElement element)
	{
		if (element == null || element.config == null)
		{
			return false;
		}
		if (!TDBaseTable<TDBuffInfoTable, TDBuffInfo, int>.GetInstance().IsContainKey(element.elementConfigId))
		{
			return false;
		}
		if (TDBaseTable<TDBuffInfoTable, TDBuffInfo, int>.GetData(element.elementConfigId) == null)
		{
			return false;
		}
		return true;
	}

	private void BuffRefresh()
	{
		if (m_aliveEntityHandle == null || m_aliveEntityHandle.entity == null || EntityManager.ControllingHeroEntity?.GetEntity<HeroEntity>() == null || !m_isElementRefresh)
		{
			return;
		}
		m_isElementRefresh = false;
		Dictionary<int, bool> buffMaps = m_buffMaps;
		m_buffMaps = new Dictionary<int, bool>();
		m_buffDataList.Clear();
		m_buffShow.Value = false;
		m_debuffShow.Value = false;
		List<BaseElement> existElements = (m_aliveEntityHandle.entity as AliveEntity).data.elementProperty.existElements;
		for (int i = 0; i < existElements.Count; i++)
		{
			BaseElement baseElement = existElements.get_Item(i);
			if (CheckBuffIsShow(baseElement))
			{
				ModuleBattleBuff.BuffData item = new ModuleBattleBuff.BuffData
				{
					element = baseElement,
					isNew = !buffMaps.ContainsKey(baseElement.elementConfigId)
				};
				if (!m_buffMaps.ContainsKey(baseElement.elementConfigId))
				{
					m_buffMaps.Add(baseElement.elementConfigId, value: true);
				}
				m_buffDataList.Add(item);
				ShowDebuffOrBuff(baseElement.elementConfigId);
			}
		}
		m_buffDataList.Sort((ModuleBattleBuff.BuffData a, ModuleBattleBuff.BuffData b) =>
		{
			int displayPriority = GetDisplayPriority(a.element);
			int displayPriority2 = GetDisplayPriority(b.element);
			return (displayPriority2 != displayPriority) ? displayPriority2.CompareTo(displayPriority) : b.element.beginLocalTime.CompareTo(a.element.beginLocalTime);
		});
		int count = m_buffDataList.Count;
		if (count > 0 && count >= m_buffLimit && m_buffLimit > 0)
		{
			for (int num = count - 1; num >= m_buffLimit - 1; num--)
			{
				if (num == m_buffLimit - 1)
				{
					ModuleBattleBuff.BuffData value = m_buffDataList.get_Item(num);
					value.addNum = count - m_buffLimit + 1;
					m_buffDataList.set_Item(num, value);
				}
				else
				{
					m_buffDataList.RemoveAt(num);
				}
			}
		}
		if (m_listScrollBuff != null)
		{
			m_listScrollBuff.totalCount = m_buffDataList.Count;
			m_listScrollBuff.ReloadData();
		}
		m_isElementRefresh = true;
	}

	private void ShowDebuffOrBuff(int elementConfigId)
	{
		TDBuffInfo data = TDBaseTable<TDBuffInfoTable, TDBuffInfo, int>.GetData(elementConfigId);
		if (!(data == null))
		{
			if (data.type == 1)
			{
				m_buffShow.Value = true;
			}
			else if (data.type == 2)
			{
				m_debuffShow.Value = true;
			}
		}
	}

	private int GetDisplayPriority(BaseElement element)
	{
		return TDBaseTable<TDBuffInfoTable, TDBuffInfo, int>.GetData(element.elementConfigId).displaypriority;
	}

	private void OnMainControlSet(EPlayerEvent id, VarList args)
	{
		BuffRefresh();
	}

	private void ResetTimer()
	{
		if (m_timer.FindTimer("RefreshTimer"))
		{
			m_timer.RemoveTimer("RefreshTimer");
		}
	}

	private void RegisterListeners()
	{
		AzurWorld.playerMgr.RegisterEvent(EPlayerEvent.ESetMainControl, OnMainControlSet);
	}

	private void RemoveListeners()
	{
		AzurWorld.playerMgr.UnregisterEvent(EPlayerEvent.ESetMainControl, OnMainControlSet);
	}

	public override void OnClose()
	{
		base.OnClose();
		RemoveListener();
		RemoveListeners();
		ResetTimer();
	}
}
