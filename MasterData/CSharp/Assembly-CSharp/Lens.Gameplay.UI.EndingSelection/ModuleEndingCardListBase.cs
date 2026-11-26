using System;
using System.Collections.Generic;
using System.Linq;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Cysharp.Text;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Lens.Gameplay.UI.EndingSelection;

public class ModuleEndingCardListBase : UIModule
{
	private readonly List<CellEndingCardBase> m_cachedEndingCards = new List<CellEndingCardBase>(5);

	private CellEndingCardBase m_selectedEndingCard;

	private Action<CellEndingCardBase> _onSelectionChange;

	public event Action<CellEndingCardBase> OnSelectedChange
	{
		add
		{
			_onSelectionChange = (Action<CellEndingCardBase>)Delegate.Combine(_onSelectionChange, value);
		}
		remove
		{
			_onSelectionChange = (Action<CellEndingCardBase>)Delegate.Remove(_onSelectionChange, value);
		}
	}

	public override void BindComponent()
	{
		base.BindComponent();
	}

	protected void InitializeCards<T>() where T : CellEndingCardBase
	{
		Transform transform = bind.uiBinding.transform;
		if ((bool)transform)
		{
			TDGameEventsCulEndTable instance = TDBaseTable<TDGameEventsCulEndTable, TDGameEventsCulEnd, int>.GetInstance();
			int num = 0;
			int activityId = AzurWorld.scenarioManager.RuntimeData.ActivityID;
			{
				foreach (KeyValuePair<int, TDGameEventsCulEnd> item in instance.Where((KeyValuePair<int, TDGameEventsCulEnd> o) => o.Value.systemId == activityId))
				{
					if (num >= transform.childCount)
					{
						break;
					}
					if (item.Value.systemId == AzurWorld.scenarioManager.RuntimeData.ActivityID)
					{
						T val = UIEntityRegistry.CreateAndAddEntity<T, GameObject>(transform.GetChild(num).gameObject, this);
						int endingId = item.Value.endingId;
						val.InitializeData(endingId, OnItemClick);
						m_cachedEndingCards.Add(val);
						num++;
					}
				}
				return;
			}
		}
		MJLog.LogError(" ModuleEndingCardList bind error");
	}

	public override void Created()
	{
	}

	public void SetDefaultSelected()
	{
		CellEndingCardBase clickedEndingCard = m_cachedEndingCards.get_Item(0);
		CellEndingCardBase cellEndingCardBase = null;
		CellEndingCardBase cellEndingCardBase2 = null;
		int startId = AzurWorld.scenarioManager.RuntimeData.StartId;
		List<int> value;
		using (AzurCollectionPool<List<int>, int>.Get(out value))
		{
			foreach (CellEndingCardBase cachedEndingCard in m_cachedEndingCards)
			{
				if (cachedEndingCard.IsLock)
				{
					continue;
				}
				if (!cachedEndingCard.IsFinished)
				{
					value.Add(cachedEndingCard.EndingID);
					if (cellEndingCardBase == null || cachedEndingCard.EndingID == startId)
					{
						cellEndingCardBase = cachedEndingCard;
					}
				}
				if (cellEndingCardBase2 == null && cachedEndingCard.EndingID == startId)
				{
					cellEndingCardBase2 = cachedEndingCard;
				}
			}
			if (cellEndingCardBase != null)
			{
				clickedEndingCard = cellEndingCardBase;
				string text = TDWordsTable.Get("ui_namelist");
				string text2 = TDWordsTable.Get("ui_cul_newend");
				Utf16ValueStringBuilder utf16ValueStringBuilder = ZString.CreateStringBuilder();
				foreach (int item in value)
				{
					foreach (var (_, tDGameEventsCulStarting2) in TDBaseTable<TDGameEventsCulStartingTable, TDGameEventsCulStarting, int>.GetInstance())
					{
						if (tDGameEventsCulStarting2.startingId == item)
						{
							if (!string.IsNullOrEmpty(text))
							{
								utf16ValueStringBuilder.Append(ZString.Format(text, tDGameEventsCulStarting2.startingName.ToString()));
								break;
							}
							utf16ValueStringBuilder.Append(tDGameEventsCulStarting2.startingName.ToString());
							utf16ValueStringBuilder.Append(", ");
							break;
						}
					}
				}
				string data = (string.IsNullOrEmpty(text2) ? utf16ValueStringBuilder.ToString() : ZString.Format(text2, utf16ValueStringBuilder.ToString()));
				AzurWorld.FlymsgManager.ShowNormalMsg(data);
			}
			else if (cellEndingCardBase2 != null)
			{
				clickedEndingCard = cellEndingCardBase2;
			}
			OnItemClick(clickedEndingCard);
		}
	}

	private void OnItemClick(CellEndingCardBase clickedEndingCard)
	{
		if (m_selectedEndingCard != clickedEndingCard)
		{
			if (m_selectedEndingCard != null)
			{
				m_selectedEndingCard.Selected(b: false);
				m_selectedEndingCard = null;
			}
			m_selectedEndingCard = clickedEndingCard;
			m_selectedEndingCard?.Selected(b: true);
			_onSelectionChange?.Invoke(m_selectedEndingCard);
		}
	}

	public override void OnClose()
	{
		foreach (CellEndingCardBase cachedEndingCard in m_cachedEndingCards)
		{
			if (cachedEndingCard != null)
			{
				PrefabManager.Instance.RecycleByLoader(cachedEndingCard.bind.uiBinding.gameObject);
				UIEntityRegistry.ReleaseAndRemoveEntity(cachedEndingCard);
			}
		}
	}
}
