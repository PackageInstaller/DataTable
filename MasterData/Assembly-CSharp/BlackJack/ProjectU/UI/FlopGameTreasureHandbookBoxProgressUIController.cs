using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class FlopGameTreasureHandbookBoxProgressUIController : UIControllerBase
{
	public Action<FlopGameTreasureHandbookTabData, int> EventOnSlotClick;

	private FlopGameTreasureHandbookTabData m_tabData;

	private List<FlopGameTreasureHandbookProgressSlotUIController> m_slotCtrls = new List<FlopGameTreasureHandbookProgressSlotUIController>(3);

	[AutoBind("./ProgessBar", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_progressBarImg;

	[AutoBind("./ProgessBar/Slot1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_slot1;

	[AutoBind("./ProgessBar/Slot2", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_slot2;

	[AutoBind("./ProgessBar/Slot3", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_slot3;

	public FlopGameTreasureHandbookTabData tabData => m_tabData;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_slotCtrls.Clear();
		m_slotCtrls.Add(InitSlot(m_slot1));
		m_slotCtrls.Add(InitSlot(m_slot2));
		m_slotCtrls.Add(InitSlot(m_slot3));
	}

	public override void Clear()
	{
		base.Clear();
		EventOnSlotClick = null;
		m_tabData = null;
		for (int i = 0; i < m_slotCtrls.Count; i++)
		{
			m_slotCtrls.get_Item(i).Clear();
		}
		m_slotCtrls.Clear();
	}

	public void Refresh(FlopGameTreasureHandbookTabData _1)
	{
		m_tabData = _1;
		RefreshProgress();
		RefreshSlots();
	}

	private void RefreshProgress()
	{
		m_progressBarImg.fillAmount = Mathf.Clamp01(GetCurrentProgress());
	}

	private void RefreshSlots()
	{
		if (m_slotCtrls.Count <= 0)
		{
			return;
		}
		float num = m_progressBarImg.rectTransform.rect.width / (float)m_slotCtrls.Count;
		for (int i = 0; i < m_slotCtrls.Count; i++)
		{
			FlopGameTreasureHandbookProgressSlotUIController flopGameTreasureHandbookProgressSlotUIController = m_slotCtrls.get_Item(i);
			(flopGameTreasureHandbookProgressSlotUIController.transform as RectTransform).SetAnchoredPositionX(num * (float)(i + 1));
			FlopGameTreasureHandbookTabData.ProgressSlotData slotData = GetSlotData(i);
			if (slotData != null)
			{
				flopGameTreasureHandbookProgressSlotUIController.Refresh(i, slotData);
			}
			else
			{
				flopGameTreasureHandbookProgressSlotUIController.SetActiveSafely(_1: false);
			}
		}
	}

	private FlopGameTreasureHandbookProgressSlotUIController InitSlot(GameObject _1)
	{
		FlopGameTreasureHandbookProgressSlotUIController flopGameTreasureHandbookProgressSlotUIController = GameObjectUtility.AddControllerToGameObject<FlopGameTreasureHandbookProgressSlotUIController>(_1);
		flopGameTreasureHandbookProgressSlotUIController.EventOnSlotClick = (Action<int>)Delegate.Combine(flopGameTreasureHandbookProgressSlotUIController.EventOnSlotClick, new Action<int>(OnEventSlotClick));
		RectTransform obj = _1.transform as RectTransform;
		obj.anchorMin = new Vector2(0f, 0.5f);
		obj.anchorMax = new Vector2(0f, 0.5f);
		return flopGameTreasureHandbookProgressSlotUIController;
	}

	private FlopGameTreasureHandbookTabData.ProgressSlotData GetSlotData(int _1)
	{
		if (m_tabData != null)
		{
			return m_tabData.GetSlotData(_1);
		}
		return null;
	}

	private float GetCurrentProgress()
	{
		if (m_tabData != null)
		{
			return m_tabData.GetProgressPercent(FlopGameUtils.GetHandbookChapterProgress(m_tabData.id));
		}
		return 0f;
	}

	private void OnEventSlotClick(int _1)
	{
		if (EventOnSlotClick != null)
		{
			EventOnSlotClick(m_tabData, _1);
		}
	}
}
