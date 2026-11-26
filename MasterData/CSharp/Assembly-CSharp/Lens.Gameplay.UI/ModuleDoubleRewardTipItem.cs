using System;
using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class ModuleDoubleRewardTipItem : UIModule
{
	private const string TXT_TITLE = "txtTittle";

	private const string TXT_TIMES = "txtTimes";

	private LTextMeshProUGUI m_txtTitle;

	private LTextMeshProUGUI m_txtTimes;

	private GameEventStore m_gameEventStore;

	private bool m_hideSelf;

	private bool m_hideById;

	private bool m_hideByEntrustType;

	private bool m_hideByCustom;

	private bool m_hideByMaterialType;

	private bool m_hideByOtherPanel;

	private Color m_noTimeColor = new Color(239f / 255f, 97f / 255f, 97f / 255f);

	private Color m_hasTimeColor = new Color(1f, 226f / 255f, 171f / 255f);

	public override void Created()
	{
		m_txtTitle = bind.GetComponent<LTextMeshProUGUI>("txtTittle");
		m_txtTimes = bind.GetComponent<LTextMeshProUGUI>("txtTimes");
		m_gameEventStore = StoreManager.GetStore<GameEventStore>();
		EventAdapter<GameActDispatchSetEvents>.instance.RegisterEvent(GameActDispatchSetEvents.DoubleDropUpdate, OnDoubleDropDataUpdate);
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		InitPage();
	}

	public override void OnClose()
	{
		EventAdapter<GameActDispatchSetEvents>.instance.UnregisterEvent(GameActDispatchSetEvents.DoubleDropUpdate, OnDoubleDropDataUpdate);
		m_gameEventStore = null;
		base.OnClose();
	}

	private void OnDoubleDropDataUpdate(GameActDispatchSetEvents id, VarList list)
	{
		RefreshTime();
	}

	public void InitPage(Color hasTime, Color noTime)
	{
		m_hasTimeColor = hasTime;
		m_noTimeColor = noTime;
		InitPage();
	}

	public void InitPage()
	{
		m_txtTitle.text = TDWordsTable.Get("ui_gameevents_double_notice");
		GameActDispatchSetStore store = StoreManager.GetStore<GameActDispatchSetStore>();
		m_hideSelf = store.CheckDoubleDropLockState();
		RefreshTime();
		RefreshVisible();
	}

	private void RefreshTime()
	{
		int count = 2;
		int maxCount = 2;
		GameActDispatchSetStore store = StoreManager.GetStore<GameActDispatchSetStore>();
		int num = 40001;
		if (TDBaseTable<TDGameEventsTable, TDGameEvents, int>.GetData(num) != null && m_gameEventStore != null && m_gameEventStore.TryGetGameEventData(num, out var gameEventData) && gameEventData != null)
		{
			m_hideById = false;
			m_hideByEntrustType = false;
			m_hideByCustom = false;
			m_hideByMaterialType = false;
			m_hideByOtherPanel = false;
			store.GetDoubleDropCountAndMaxCount(num, out count, out maxCount);
			m_txtTimes.text = $"{count}/{maxCount}";
		}
		RefreshColor(count);
	}

	private void RefreshVisible()
	{
		if (m_hideSelf || m_hideById || m_hideByEntrustType || m_hideByCustom || m_hideByMaterialType || m_hideByOtherPanel)
		{
			gameObject.SetActive(value: false);
		}
		else
		{
			gameObject.SetActive(value: true);
		}
	}

	public void SetHideByCustom()
	{
		m_hideByCustom = true;
		RefreshVisible();
	}

	public void SetHideByDungeonEntrustGroup(int groupId)
	{
		m_hideById = true;
		TDGameEventsDoubleDrop data = TDBaseTable<TDGameEventsDoubleDropTable, TDGameEventsDoubleDrop, int>.GetData(40001);
		if (data != null && data.entrustTypeid.IndexOf(groupId) >= 0)
		{
			m_hideById = false;
		}
		RefreshVisible();
	}

	public void SetHideByDungeonId(int dungeonId)
	{
		m_hideByEntrustType = true;
		m_hideById = true;
		TDGameEventsDoubleDrop data = TDBaseTable<TDGameEventsDoubleDropTable, TDGameEventsDoubleDrop, int>.GetData(40001);
		if (data != null)
		{
			TDDungeonEntrust dataByDungeonId = TDDungeonEntrustTable.GetDataByDungeonId(dungeonId);
			if (dataByDungeonId != null)
			{
				m_hideByEntrustType = false;
				if (data.entrustTypeid.IndexOf(dataByDungeonId.groupId) >= 0)
				{
					m_hideById = false;
				}
			}
			else
			{
				TDDungeonMaterial dataByDungeonId2 = TDDungeonMaterialTable.GetDataByDungeonId(dungeonId);
				if (dataByDungeonId2 != null)
				{
					m_hideByEntrustType = false;
					if (data.materialTypeid.IndexOf(dataByDungeonId2.type) >= 0)
					{
						m_hideById = false;
					}
				}
			}
		}
		RefreshVisible();
	}

	public void SetHideByMaterialTag(int materialTag)
	{
		m_hideByMaterialType = true;
		TDGameEventsDoubleDrop data = TDBaseTable<TDGameEventsDoubleDropTable, TDGameEventsDoubleDrop, int>.GetData(40001);
		if (data != null)
		{
			Dictionary<int, List<int>> dungeonMaterialTypeInfo = AzurWorld.DungeonEntrustManager.GetDungeonMaterialTypeInfo(materialTag);
			foreach (int item in data.materialTypeid)
			{
				if (dungeonMaterialTypeInfo.ContainsKey(item))
				{
					m_hideByMaterialType = false;
					break;
				}
			}
		}
		RefreshVisible();
	}

	public void SetHideByMaterialType(int materialType)
	{
		m_hideByMaterialType = true;
		TDGameEventsDoubleDrop data = TDBaseTable<TDGameEventsDoubleDropTable, TDGameEventsDoubleDrop, int>.GetData(40001);
		if (data != null && data.materialTypeid.IndexOf(materialType) >= 0)
		{
			m_hideByMaterialType = false;
		}
		RefreshVisible();
	}

	public void SetHideByOtherPanel(bool hide)
	{
		m_hideByOtherPanel = hide;
		RefreshVisible();
	}

	public void SetCount(int count)
	{
		m_txtTitle.text = TDWordsTable.Get("ui_gameevents_double_box_notice");
		m_txtTimes.text = Math.Max(0, count).ToString();
		RefreshColor(count);
	}

	private void RefreshColor(int count)
	{
		if (count <= 0)
		{
			m_txtTimes.color = m_noTimeColor;
			m_txtTitle.color = m_noTimeColor;
		}
		else
		{
			m_txtTimes.color = m_hasTimeColor;
			m_txtTitle.color = m_hasTimeColor;
		}
	}
}
