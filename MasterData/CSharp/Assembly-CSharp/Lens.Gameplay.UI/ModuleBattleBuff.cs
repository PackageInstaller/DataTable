using System;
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

public class ModuleBattleBuff : UIModule
{
	public struct BuffData
	{
		public BaseElement element;

		public bool isNew;

		public int addNum;

		public int displayPriority;
	}

	public enum HPType
	{
		ModuleOneHP = 1,
		ModuleTwoHP,
		ModuleThreeHP
	}

	protected class Const
	{
		public static string scrollBuff = "scrollBuff";

		public static string buffShortShow = "buffShortShow";

		public static string buffShow = "buffShow";

		public static string debuffShow = "debuffShow";
	}

	private TableComponent<CellBuffElement> _buffList;

	private LList _lListBuff;

	private TimerComponent _timer;

	private int _stackLimit;

	private int _buffLimit;

	private bool _subBuff;

	private EntityHandle _aliveEntityHandle;

	private int _entityId;

	private List<BuffData> _buffDataList = new List<BuffData>();

	private HashSet<ulong> _shownElementIds = new HashSet<ulong>();

	private int m_monitorId;

	private int m_entityId;

	public EntityHandle AliveEntityHandle => _aliveEntityHandle;

	public override void Created()
	{
		_timer = AddComponent<TimerComponent>();
		_buffList = AddComponent<TableComponent<CellBuffElement>>();
		_lListBuff = bind.Get<LList>(Const.scrollBuff);
		_lListBuff.onAddHandler = OnList_AddCellBuff;
		_lListBuff.onDeleteHandler = OnList_DeleteCellBuff;
		_buffDataList.Clear();
	}

	private void OnList_AddCellBuff(GameObject go, int index, bool isAnim)
	{
		CellBuffElement cellBuffElement = _buffList.Spawn(go, index);
		BuffData buffData = _buffDataList.get_Item(index);
		cellBuffElement.SetCellBuffElement(buffData.element, buffData.addNum, buffData.isNew);
	}

	private void OnList_DeleteCellBuff(GameObject go, int index, bool isAnim)
	{
		_buffList.Despawn(index);
	}

	public override void OnOpen()
	{
		_timer.AddTimer("RefreshTimer", SetTime, 0.1f);
		RegisterListeners();
	}

	private void SetTime(float deltaTime)
	{
		if (EntityManager.GetEntity(_entityId) == null)
		{
			if (_aliveEntityHandle?.GetEntity<AliveEntity>() != null)
			{
				_aliveEntityHandle = null;
				_lListBuff.totalCount = 0;
				_lListBuff.ReloadData();
			}
		}
		else
		{
			if (_buffDataList.Count == 0)
			{
				return;
			}
			int num = 0;
			List<BaseElement> existElements = (_aliveEntityHandle.entity as AliveEntity).data.elementProperty.existElements;
			int count = existElements.Count;
			for (int i = 0; i < count; i++)
			{
				if (CheckBuffIsShow(existElements.get_Item(i)) && existElements.get_Item(i).elementType != EElementType.StackElement)
				{
					num++;
				}
			}
			if (num < _buffDataList.Count)
			{
				BuffRefresh(0uL);
			}
			foreach (CellBuffElement value in _buffList.GetCells().Values)
			{
				value.RefreshLocalBuff();
			}
		}
	}

	public void InitBuff(EntityHandle entityHandle, int stackLimit, int buffLimit, bool subBuff)
	{
		_stackLimit = stackLimit;
		_buffLimit = buffLimit;
		_subBuff = subBuff;
		_lListBuff.totalCount = 0;
		_lListBuff.ReloadData();
		_buffDataList.Clear();
		RemoveListener();
		if (entityHandle != null)
		{
			_aliveEntityHandle = entityHandle;
			_entityId = _aliveEntityHandle.entity.data.entityId;
			BuffRefresh(0uL);
			AddListener();
		}
	}

	public void SetHPType(int listCount)
	{
		if (listCount == 3)
		{
			bind.SetBool(Const.buffShortShow, val: true);
			bind.SetBool(Const.buffShow, val: false);
			bind.SetBool(Const.debuffShow, val: false);
		}
	}

	private void AddListener()
	{
		if (_aliveEntityHandle != null && _aliveEntityHandle.entity != null)
		{
			RemoveListener();
			m_entityId = _aliveEntityHandle.entity.data.entityId;
			m_monitorId = ElementMonitorManager.RegisterCheck(m_entityId, OnElementCheck, OnAddElement, OnRemoveElement);
		}
	}

	private void RemoveListener()
	{
		if (m_monitorId != 0)
		{
			ElementMonitorManager.UnRegisterCheck(m_entityId, m_monitorId);
		}
		m_monitorId = 0;
		m_entityId = 0;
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
		BuffRefresh(element.uniqueId);
	}

	private void OnRemoveElement(ElementSnapshot element)
	{
		BuffRefresh(0uL);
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

	private void BuffRefresh(ulong addedElementUniqueId = 0uL)
	{
		if (_aliveEntityHandle == null || _aliveEntityHandle.entity == null || EntityManager.ControllingHeroEntity?.GetEntity<HeroEntity>() == null)
		{
			return;
		}
		Span<int> span = stackalloc int[_buffDataList.Count];
		Span<ulong> span2 = stackalloc ulong[_buffDataList.Count];
		for (int i = 0; i < _buffDataList.Count; i++)
		{
			BaseElement element = _buffDataList.get_Item(i).element;
			if (element != null && !element.free)
			{
				span.get_Item(i) = element.elementConfigId;
				span2.get_Item(i) = element.uniqueId;
			}
		}
		_buffDataList.Clear();
		bind.SetBool(Const.buffShow, val: false);
		bind.SetBool(Const.debuffShow, val: false);
		List<BaseElement> existElements = (_aliveEntityHandle.entity as AliveEntity).data.elementProperty.existElements;
		for (int j = 0; j < existElements.Count; j++)
		{
			BaseElement baseElement = existElements.get_Item(j);
			if (CheckBuffIsShow(baseElement))
			{
				BuffData item = new BuffData
				{
					element = baseElement,
					isNew = false,
					displayPriority = GetDisplayPriority(baseElement)
				};
				_buffDataList.Add(item);
				ShowDebuffOrBuff(baseElement.elementConfigId);
			}
		}
		_buffDataList.Sort((BuffData a, BuffData b) =>
		{
			int displayPriority = a.displayPriority;
			int displayPriority2 = b.displayPriority;
			return (displayPriority2 != displayPriority) ? displayPriority2.CompareTo(displayPriority) : b.element.beginLocalTime.CompareTo(a.element.beginLocalTime);
		});
		if (span.Length == _buffDataList.Count)
		{
			bool flag = true;
			for (int num = 0; num < span.Length; num++)
			{
				BaseElement element2 = _buffDataList.get_Item(num).element;
				if (span.get_Item(num) != element2.elementConfigId || span2.get_Item(num) != element2.uniqueId)
				{
					flag = false;
					break;
				}
			}
			if (flag)
			{
				return;
			}
		}
		int count = _buffDataList.Count;
		if (count > 0 && count >= _buffLimit && _buffLimit > 0)
		{
			for (int num2 = count - 1; num2 >= _buffLimit - 1; num2--)
			{
				if (num2 == _buffLimit - 1)
				{
					BuffData value = _buffDataList.get_Item(num2);
					value.addNum = count - _buffLimit + 1;
					_buffDataList.set_Item(num2, value);
				}
				else
				{
					_buffDataList.RemoveAt(num2);
				}
			}
		}
		for (int num3 = 0; num3 < _buffDataList.Count; num3++)
		{
			BuffData value2 = _buffDataList.get_Item(num3);
			if (addedElementUniqueId != 0L && value2.element.uniqueId == addedElementUniqueId && _shownElementIds.Add(addedElementUniqueId))
			{
				value2.isNew = true;
				_buffDataList.set_Item(num3, value2);
			}
		}
		_lListBuff.totalCount = _buffDataList.Count;
		_lListBuff.ReloadData();
	}

	private void ShowDebuffOrBuff(int elementConfigId)
	{
		TDBuffInfo data = TDBaseTable<TDBuffInfoTable, TDBuffInfo, int>.GetData(elementConfigId);
		if (!(data == null))
		{
			if (data.type == 1)
			{
				bind.SetBool(Const.buffShow, val: true);
			}
			else if (data.type == 2)
			{
				bind.SetBool(Const.debuffShow, val: true);
			}
		}
	}

	private static int GetDisplayPriority(BaseElement element)
	{
		return TDBaseTable<TDBuffInfoTable, TDBuffInfo, int>.GetData(element.elementConfigId).displaypriority;
	}

	private void OnMainControlSet(EPlayerEvent id, VarList args)
	{
		BuffRefresh(0uL);
	}

	private void RegisterListeners()
	{
		AzurWorld.playerMgr.RegisterEvent(EPlayerEvent.ESetMainControl, OnMainControlSet);
	}

	private void RemoveListeners()
	{
		AzurWorld.playerMgr.UnregisterEvent(EPlayerEvent.ESetMainControl, OnMainControlSet);
	}

	public override void OnHide()
	{
	}

	public override void OnClose()
	{
		RemoveListener();
		RemoveListeners();
		_timer.RemoveTimer("RefreshTimer");
	}
}
