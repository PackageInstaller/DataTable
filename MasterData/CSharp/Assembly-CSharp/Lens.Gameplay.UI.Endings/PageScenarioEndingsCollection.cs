using System.Collections.Generic;
using System.Linq;
using Azur.Gameplay;
using Azur.Gameplay.UI;
using Lens.Framework.Utility;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Scenario;
using Lens.Gameplay.UI.Scenario;
using Lens.Gameplay.Utility;
using UnityEngine;

namespace Lens.Gameplay.UI.Endings;

[CSPage("pageScenarioEndingsCollection")]
public class PageScenarioEndingsCollection : Page, IEscSystem, IUISystem
{
	protected const string LIST_ENDINGS = "list_endings";

	protected const string RECT_RIGHT_BG = "rect_rightBg";

	protected LListBinderModuleWrap<CellEndingEntry> m_listEndings;

	protected RectTransformBinderWrapVector2 m_rectRightBg;

	protected const string LAYOUT = "layout";

	private List<EndBookSave> _endingData = new List<EndBookSave>();

	private TimerComponent m_timer;

	private const float CELL_IN_START_DELAY = 0.1f;

	private const float CELL_IN_INTERVAL = 0.06f;

	private const float CELL_UNLOCK_START_DELAY = 2f;

	private const float CELL_UNLOCK_INTERVAL = 2f;

	private const string LOCAL_UNLOCK_FX_KEY_PREFIX = "Scenario_EndingCollection_UnlockFX_Played_";

	private int _activityId => AzurWorld.scenarioManager.RuntimeData.ActivityID;

	public override void BindComponent()
	{
		base.BindComponent();
		m_listEndings = new LListBinderModuleWrap<CellEndingEntry>("list_endings", bind, this);
		m_rectRightBg = new RectTransformBinderWrapVector2("rect_rightBg", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_listEndings.Dispose();
	}

	public override void Created()
	{
		m_timer = AddComponent<TimerComponent>();
		m_listEndings.SetOnAddAction(OnEndingsGridViewAddItem);
		GlobalData globalData = AzurWorld.scenarioManager.GlobalData;
		_endingData = globalData.GetEndBookDic(globalData.CurSelectionID).Values.ToList();
		_endingData.Sort((EndBookSave a, EndBookSave b) => (a.Id >= b.Id) ? 1 : (-1));
		m_listEndings.Count = _endingData.Count;
		if (ResolutionUtility.CheckSuperWidthScreen())
		{
			m_rectRightBg.Value = new Vector2(95f, 675f);
		}
	}

	public override void OnShow()
	{
		base.OnShow();
		StartPlayFX();
	}

	public override void OnHide()
	{
		StopPlayFX();
		StopCellFX();
		base.OnHide();
	}

	private void OnEndingsGridViewAddItem(GameObject go, int index, bool isAnim, CellEndingEntry entry)
	{
		if (index >= 0 && index < _endingData.Count)
		{
			EndBookSave inData = _endingData.get_Item(index);
			entry.InitializeData(inData, index, OnTryShowEndingDetail);
		}
	}

	protected virtual void OnTryShowEndingDetail(int endingIndex)
	{
		PageScenarioSettlementEndingOption pageScenarioSettlementEndingOption = new PageScenarioSettlementEndingOption();
		pageScenarioSettlementEndingOption.Type = PageScenarioSettlementEndingOption.EndInfoType.EndBook;
		pageScenarioSettlementEndingOption.EndBookId = endingIndex;
		UIManager.Open("PageScenarioSettlementEndInfo", pageScenarioSettlementEndingOption);
	}

	public void OnEsc()
	{
		UIManager.Close(name);
	}

	private void StartPlayFX()
	{
		StopPlayFX();
		PrepareCellsBeforeFX();
		AddCellInTimers();
		AddCellUnlockTimers();
	}

	private void StopPlayFX()
	{
		if (m_timer != null)
		{
			m_timer.ClearTimer();
		}
	}

	private void PrepareCellsBeforeFX()
	{
		for (int i = 0; i < _endingData.Count; i++)
		{
			if (GetCell(i, out var cell))
			{
				cell.PrepareFX();
				cell.SetShowOrHide(show: false);
				if (NeedPlayUnlockFX(_endingData.get_Item(i)))
				{
					cell.PrepareUnlockAnimState();
					cell.SetUnlock(islock: true);
				}
				else
				{
					cell.ShowFinalState();
				}
			}
		}
	}

	private void StopCellFX()
	{
		for (int i = 0; i < _endingData.Count; i++)
		{
			if (GetCell(i, out var cell))
			{
				cell.StopFX();
			}
		}
	}

	private void AddCellInTimers()
	{
		for (int i = 0; i < _endingData.Count; i++)
		{
			int index = i;
			float interval = 0.1f + 0.06f * (float)index;
			m_timer.AddTimerOnce((float d) =>
			{
				if (IsFXValid())
				{
					PlayCellIn(index);
				}
			}, interval);
		}
	}

	private void PlayCellIn(int index)
	{
		if (index >= 0 && index < _endingData.Count && GetCell(index, out var cell))
		{
			if (NeedPlayUnlockFX(_endingData.get_Item(index)))
			{
				cell.PrepareUnlockAnimState();
			}
			cell.SetShowOrHide(show: true);
			cell.PlayInAnim();
		}
	}

	private void AddCellUnlockTimers()
	{
		List<int> needPlayUnlockFXIndexes = GetNeedPlayUnlockFXIndexes();
		for (int i = 0; i < needPlayUnlockFXIndexes.Count; i++)
		{
			int num = i;
			int index = needPlayUnlockFXIndexes.get_Item(i);
			float interval = 2f + 2f * (float)num;
			m_timer.AddTimerOnce((float d) =>
			{
				if (IsFXValid())
				{
					PlayCellUnlockByIndex(index);
				}
			}, interval);
		}
	}

	private void PlayCellUnlockByIndex(int index)
	{
		if (index >= 0 && index < _endingData.Count)
		{
			EndBookSave endBookSave = _endingData.get_Item(index);
			if (NeedPlayUnlockFX(endBookSave) && GetCell(index, out var cell))
			{
				PlayCellUnlock(cell);
				MarkUnlockFXPlayed(endBookSave.Id);
			}
		}
	}

	private bool IsFXValid()
	{
		if (gameObject != null)
		{
			return m_listEndings.Count > 0;
		}
		return false;
	}

	private bool GetCell(int index, out CellEndingEntry cell)
	{
		return m_listEndings.ModuleTable.TryGetCell(index, out cell);
	}

	private void PlayCellUnlock(CellEndingEntry cell)
	{
		cell?.ShowUnlockAndPlayAnim();
	}

	private List<int> GetNeedPlayUnlockFXIndexes()
	{
		List<int> list = new List<int>();
		for (int i = 0; i < _endingData.Count; i++)
		{
			if (NeedPlayUnlockFX(_endingData.get_Item(i)))
			{
				list.Add(i);
			}
		}
		return list;
	}

	private bool NeedPlayUnlockFX(EndBookSave data)
	{
		if (data == null)
		{
			return false;
		}
		if (data.GetIsLock())
		{
			return false;
		}
		return !HasPlayedUnlockFX(data.Id);
	}

	private bool HasPlayedUnlockFX(int endingId)
	{
		return PlayerPrefsUtility.GetInt(GetUnlockFXLocalKey(endingId)) == 1;
	}

	private void MarkUnlockFXPlayed(int endingId)
	{
		PlayerPrefsUtility.SetInt(GetUnlockFXLocalKey(endingId), 1);
		PlayerPrefsUtility.Save();
	}

	private string GetUnlockFXLocalKey(int endingId)
	{
		uint myPlayerId = AzurWorld.playerMgr.myPlayerId;
		return string.Format("{0}{1}_{2}_{3}", "Scenario_EndingCollection_UnlockFX_Played_", endingId, _activityId, myPlayerId);
	}
}
