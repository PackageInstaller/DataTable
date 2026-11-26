using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.WorldScreenHud;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Azur.Gameplay.UI;

[CSPage("pageScreenHud")]
public class PageScreenHud : Page, IUpdateSystem
{
	private class Const
	{
		public const string LIST_ALERT = "list_alert";

		public const string RECT_HUD_VIEW = "rect_hud_view";
	}

	public const string NAME = "pageScreenHud";

	private TableComponent<CellScreenHudAlert> m_AlertCellTable;

	private LList m_AlertLList;

	private Queue<AlertScreenHudEntity> m_ToShowAlertHudQueue;

	private HashSet<int> m_ShowedAlertHudUId;

	private RectTransform m_HudViewRect;

	public override void Created()
	{
		AzurWorld.screenHudMgr.RegisterEvent(EWorldScreenHudEvent.HudEntityShow, OnHudEntityShow);
		AzurWorld.screenHudMgr.RegisterEvent(EWorldScreenHudEvent.HudEntityHide, OnHudEntityHide);
		m_AlertCellTable = AddComponent<TableComponent<CellScreenHudAlert>>();
		m_ShowedAlertHudUId = AzurCollectionPool<HashSet<int>, int>.Get();
		m_ToShowAlertHudQueue = new Queue<AlertScreenHudEntity>();
		m_ShowedAlertHudUId.Clear();
	}

	public void OnUpdate(float time)
	{
		if (m_AlertCellTable == null)
		{
			return;
		}
		foreach (KeyValuePair<GameObject, CellScreenHudAlert> cell in m_AlertCellTable.GetCells())
		{
			cell.Value.Refresh();
		}
	}

	public override void Destroy()
	{
		AzurWorld.screenHudMgr.UnregisterEvent(EWorldScreenHudEvent.HudEntityShow, OnHudEntityShow);
		AzurWorld.screenHudMgr.UnregisterEvent(EWorldScreenHudEvent.HudEntityHide, OnHudEntityHide);
		m_ShowedAlertHudUId.Clear();
		AzurCollectionPool<HashSet<int>, int>.Release(m_ShowedAlertHudUId);
		m_ShowedAlertHudUId = null;
		m_ToShowAlertHudQueue.Clear();
		m_ToShowAlertHudQueue = null;
		base.Destroy();
	}

	public override void OnPreOpen()
	{
		m_AlertLList = bind.Get<LList>("list_alert");
		m_AlertLList.onAddHandler = OnAlertListAddObj;
		m_AlertLList.onDeleteHandler = OnAlertListRemoveObj;
		m_HudViewRect = bind.GetComponent<RectTransform>("rect_hud_view");
	}

	public override void OnClose()
	{
		m_AlertLList.onAddHandler = null;
		m_AlertLList.onDeleteHandler = null;
		m_AlertLList = null;
		m_HudViewRect = null;
		OnCloseCallback();
	}

	private void OnAlertListAddObj(GameObject go, int index, bool isAnim)
	{
		CellScreenHudAlert cellScreenHudAlert = m_AlertCellTable.Spawn(go, index);
		int item = cellScreenHudAlert.hudEntity?.uId ?? 0;
		if (!m_ShowedAlertHudUId.Contains(item))
		{
			AlertScreenHudEntity alertScreenHudEntity = m_ToShowAlertHudQueue.Dequeue();
			cellScreenHudAlert.SetHudEntity(alertScreenHudEntity, m_HudViewRect);
			m_ShowedAlertHudUId.Add(alertScreenHudEntity.uId);
		}
	}

	private void OnAlertListRemoveObj(GameObject go, int index, bool isAnim)
	{
		if (m_AlertCellTable.TryGetCell(index, out var cell))
		{
			cell.SetHudEntity(null, null);
		}
		m_AlertCellTable.Despawn(index);
	}

	private void OnHudEntityShow(EWorldScreenHudEvent id, VarList args)
	{
		if (id == EWorldScreenHudEvent.HudEntityShow)
		{
			int num = args.GetInt(0);
			if (num > 0 && AzurWorld.screenHudMgr.TryGetHudEntity(num, out var hudEntity) && hudEntity is AlertScreenHudEntity alertScreenHudEntity && !m_ShowedAlertHudUId.Contains(alertScreenHudEntity.uId))
			{
				m_ToShowAlertHudQueue.Enqueue(alertScreenHudEntity);
				m_AlertLList.totalCount++;
				m_AlertLList.ReloadData();
			}
		}
	}

	private void OnHudEntityHide(EWorldScreenHudEvent id, VarList args)
	{
		if (id == EWorldScreenHudEvent.HudEntityHide)
		{
			int num = args.GetInt(0);
			if (num > 0 && args.GetInt(1) == 1 && m_ShowedAlertHudUId.Remove(num))
			{
				m_AlertLList.totalCount--;
				m_AlertLList.ReloadData();
			}
		}
	}
}
