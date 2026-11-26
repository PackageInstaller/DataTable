using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Gameplay.Managers.DungeonEntrust;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class ModuleRewardUp : UIModule
{
	private const string RECT_SELF = "rect_self";

	private bool m_showByMaterialTag;

	private bool m_showByMaterialType;

	private bool m_showByMainStoryGroup;

	private bool m_showByEntrustType;

	private int m_mainStoryGroupId;

	private int m_materialType;

	private int m_materialTag;

	private EDungeonEntrustEntranceType m_entrustType = EDungeonEntrustEntranceType.MainEntrust;

	private RectTransform m_rectTransform;

	private EGameEvent m_gameEvent;

	public override void Created()
	{
		m_rectTransform = bind.GetComponent<RectTransform>("rect_self");
		m_materialType = 0;
		m_materialTag = 0;
		m_mainStoryGroupId = 0;
		m_entrustType = EDungeonEntrustEntranceType.MainEntrust;
		m_gameEvent = EGameEvent.None;
		Init();
		EventAdapter<GameActDispatchSetEvents>.instance.RegisterEvent(GameActDispatchSetEvents.DoubleDropUpdate, OnDoubleDropDataUpdate);
	}

	private void OnDoubleDropDataUpdate(GameActDispatchSetEvents id, VarList list)
	{
		Init();
	}

	public override void OnClose()
	{
		EventAdapter<GameActDispatchSetEvents>.instance.UnregisterEvent(GameActDispatchSetEvents.DoubleDropUpdate, OnDoubleDropDataUpdate);
		base.OnClose();
	}

	private void Init()
	{
		CheckMaterialTag();
		CheckMaterialType();
		CheckMainStoryGroup();
		RefreshVisible();
	}

	public void SetMaterialTag(EGameEvent gameEvent, int tag)
	{
		m_gameEvent = gameEvent;
		m_materialTag = tag;
		CheckMaterialTag();
		RefreshVisible();
	}

	private void CheckMaterialTag()
	{
		if (m_materialTag > 0)
		{
			Dictionary<int, List<int>> dungeonMaterialTypeInfo = AzurWorld.DungeonEntrustManager.GetDungeonMaterialTypeInfo(m_materialTag);
			m_showByMaterialTag = TDGameEventsDoubleDropTable.GetDoubleDropStateByMaterialEntrustInfo((int)m_gameEvent, dungeonMaterialTypeInfo);
		}
	}

	public void SetMaterialType(EGameEvent gameEvent, int type)
	{
		m_gameEvent = gameEvent;
		m_materialType = type;
		CheckMaterialType();
		RefreshVisible();
	}

	private void CheckMaterialType()
	{
		if (m_materialType > 0)
		{
			m_showByMaterialType = TDGameEventsDoubleDropTable.GetDoubleDropStateByMaterialType((int)m_gameEvent, m_materialType);
		}
	}

	public void SetMainStoryGroup(EGameEvent gameEvent, int group)
	{
		m_gameEvent = gameEvent;
		m_mainStoryGroupId = group;
		CheckMainStoryGroup();
		RefreshVisible();
	}

	private void CheckMainStoryGroup()
	{
		if (m_mainStoryGroupId > 0)
		{
			m_showByMainStoryGroup = TDGameEventsDoubleDropTable.GetDoubleDropStateByMainStoryGroup((int)m_gameEvent, m_mainStoryGroupId);
		}
	}

	public void SetDungeonEntrust(EGameEvent gameEvent, EDungeonEntrustEntranceType type)
	{
		m_gameEvent = gameEvent;
		if (type == EDungeonEntrustEntranceType.MainEntrust || type == EDungeonEntrustEntranceType.DailyEntrust)
		{
			m_entrustType = type;
		}
		CheckDungeonEntrust();
		RefreshVisible();
	}

	private void CheckDungeonEntrust()
	{
		switch (m_entrustType)
		{
		case EDungeonEntrustEntranceType.MainEntrust:
			m_showByEntrustType = TDGameEventsDoubleDropTable.GetMainStoryDoubleDropState((int)m_gameEvent);
			break;
		case EDungeonEntrustEntranceType.DailyEntrust:
			m_showByEntrustType = TDGameEventsDoubleDropTable.GetDailyEntrustDoubleDropState((int)m_gameEvent);
			break;
		}
	}

	public void RefreshVisible()
	{
		if (StoreManager.GetStore<GameActDispatchSetStore>().CheckDoubleDropLockState())
		{
			m_rectTransform.gameObject.SetActive(value: false);
		}
		else if (m_showByMaterialTag || m_showByMaterialType || m_showByMainStoryGroup || m_showByEntrustType)
		{
			m_rectTransform.gameObject.SetActive(value: true);
		}
		else
		{
			m_rectTransform.gameObject.SetActive(value: false);
		}
	}
}
