using System;
using System.Collections.Generic;
using Azur.Gameplay;
using Azur.Gameplay.Core;
using Azur.Gameplay.UI;
using Lens.Framework;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.ScreenGuide;
using UnityEngine;

namespace Lens.Gameplay.UI;

[CSPage("pagePetCatchScreenGuide")]
public class PagePetCatchScreenGuide : Page
{
	protected const string PET_CATCH_POINT_LIST = "petCatchPointList";

	protected const string GUIDE_POINT_VIEW_PORT = "guidePointViewPort";

	protected LList m_petCatchPointList;

	protected RectTransform m_guidePointViewPort;

	private readonly List<ScreenGuidePetCatchItem> m_logicItems = new List<ScreenGuidePetCatchItem>();

	private readonly List<int> m_uiEntityIds = new List<int>();

	private readonly Dictionary<int, PetCatchGuidePointItem> m_entityCellMap = new Dictionary<int, PetCatchGuidePointItem>();

	private readonly Dictionary<int, GameObject> m_entityGoDic = new Dictionary<int, GameObject>();

	public override void BindComponent()
	{
		base.BindComponent();
		m_petCatchPointList = bind.GetComponent<LList>("petCatchPointList");
		m_guidePointViewPort = bind.GetComponent<RectTransform>("guidePointViewPort");
	}

	public override void Created()
	{
	}

	public override void OnOpen()
	{
	}

	public override void OnClose()
	{
		AzurWorld.ScreenGuideMgr.UnregisterEvent(EScreenGuideEvent.ModuleUpdate, OnGuideItemsUpdate);
		ClearAllItems();
	}

	public override void OnShow()
	{
		AzurWorld.ScreenGuideMgr.RegisterEvent(EScreenGuideEvent.ModuleUpdate, OnGuideItemsUpdate);
		UpdateSource.AddLateUpdateEventHandler(UpdateTrace, "PetCatchUpdateTrace");
		base.OnShow();
	}

	public override void OnHide()
	{
		AzurWorld.ScreenGuideMgr.UnregisterEvent(EScreenGuideEvent.ModuleUpdate, OnGuideItemsUpdate);
		UpdateSource.RemoveUpdateEventHandler(UpdateTrace);
		ClearAllItems();
	}

	private void UpdateTrace()
	{
		foreach (ScreenGuidePetCatchItem logicItem in m_logicItems)
		{
			if (logicItem.TryGetGuidePos(out var guidePos) && m_entityCellMap.TryGetValue(logicItem.EntityId, out var value))
			{
				value?.RefreshChallengeTarget(m_guidePointViewPort, guidePos);
			}
		}
	}

	private void OnGuideItemsUpdate(EScreenGuideEvent id, VarList args)
	{
		if (id != EScreenGuideEvent.ModuleUpdate)
		{
			return;
		}
		AzurWorld.ScreenGuideMgr.GetGuideItems(EScreenGuideLogicType.PetCatchTarget, m_logicItems);
		Span<int> span = stackalloc int[m_logicItems.Count];
		Span<int> span2 = stackalloc int[m_logicItems.Count];
		int num = 0;
		foreach (ScreenGuidePetCatchItem logicItem in m_logicItems)
		{
			int entityId = logicItem.EntityId;
			if (entityId <= 0)
			{
				continue;
			}
			bool flag = false;
			for (int num2 = m_uiEntityIds.Count - 1; num2 >= 0; num2--)
			{
				if (m_uiEntityIds.get_Item(num2) == entityId)
				{
					flag = true;
					m_uiEntityIds.RemoveAt(num2);
					span2.get_Item(num++) = entityId;
					break;
				}
			}
			if (!flag)
			{
				span.get_Item(num++) = entityId;
			}
		}
		foreach (int uiEntityId in m_uiEntityIds)
		{
			OnListItemDelete(uiEntityId);
		}
		m_uiEntityIds.Clear();
		Span<int> span3 = span;
		for (int i = 0; i < span3.Length; i++)
		{
			int num3 = span3.get_Item(i);
			if (num3 > 0)
			{
				m_uiEntityIds.Add(num3);
				OnListItemAdd(num3);
			}
		}
		span3 = span2;
		for (int i = 0; i < span3.Length; i++)
		{
			int num4 = span3.get_Item(i);
			if (num4 > 0)
			{
				m_uiEntityIds.Add(num4);
			}
		}
	}

	private void ClearAllItems()
	{
		foreach (PetCatchGuidePointItem value in m_entityCellMap.Values)
		{
			if (value != null)
			{
				UIEntityRegistry.RunBevSystem(value, EUIStatus.Hide);
				UIEntityRegistry.RunBevSystem(value, EUIStatus.Closed);
				UIEntityRegistry.ReleaseAndRemoveEntity(value);
			}
		}
		foreach (GameObject value2 in m_entityGoDic.Values)
		{
			UnityEngine.Object.Destroy(value2);
		}
		m_logicItems.Clear();
		m_entityCellMap.Clear();
		m_entityGoDic.Clear();
	}

	private void OnListItemAdd(int entityId)
	{
		GameObject prefab = m_petCatchPointList.prefab;
		if (!prefab)
		{
			return;
		}
		GameObject gameObject = UnityEngine.Object.Instantiate(prefab, m_petCatchPointList.transform);
		m_entityGoDic.set_Item(entityId, gameObject);
		PetCatchGuidePointItem petCatchGuidePointItem = UIEntityRegistry.CreateAndAddEntity<PetCatchGuidePointItem, GameObject>(gameObject, this);
		m_entityCellMap.set_Item(entityId, petCatchGuidePointItem);
		if (status != EUIStatus.None && status != EUIStatus.PreOpen && status != EUIStatus.Opened)
		{
			if (status == EUIStatus.Showed)
			{
				UIEntityRegistry.RunBevSystem(petCatchGuidePointItem, EUIStatus.Opened);
			}
			else
			{
				UIEntityRegistry.RunBevSystem(petCatchGuidePointItem, EUIStatus.Opened);
				UIEntityRegistry.RunBevSystem(petCatchGuidePointItem, EUIStatus.Showed);
			}
		}
		foreach (ScreenGuidePetCatchItem logicItem in m_logicItems)
		{
			if (logicItem.EntityId == entityId)
			{
				petCatchGuidePointItem.InitInfo(logicItem.info);
				break;
			}
		}
	}

	private void OnListItemDelete(int entityId)
	{
		if (m_entityCellMap.Remove(entityId, out var value))
		{
			UIEntityRegistry.RunBevSystem(value, EUIStatus.Hide);
			UIEntityRegistry.RunBevSystem(value, EUIStatus.Closed);
			UIEntityRegistry.ReleaseAndRemoveEntity(value);
		}
		m_entityGoDic.Remove(entityId, out var value2);
		UnityEngine.Object.Destroy(value2);
	}
}
