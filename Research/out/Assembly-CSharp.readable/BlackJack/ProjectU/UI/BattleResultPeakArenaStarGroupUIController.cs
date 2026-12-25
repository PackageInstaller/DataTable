using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class BattleResultPeakArenaStarGroupUIController : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_root;

	public Action actionOnLevelUpEnd;

	public Action actionOnLevelDownEnd;

	private List<BattleResultPeakArenaStarUIController> m_starList = new List<BattleResultPeakArenaStarUIController>();

	private int m_curStarCount;

	private int m_slotCount;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		for (int i = 0; i < m_root.transform.childCount; i++)
		{
			BattleResultPeakArenaStarUIController battleResultPeakArenaStarUIController = GameObjectUtility.AddControllerToGameObject<BattleResultPeakArenaStarUIController>(m_root.transform.GetChild(i).gameObject);
			battleResultPeakArenaStarUIController.Init(i, OnStarLevelUpEnd, OnStarLevelDownEnd);
			m_starList.Add(battleResultPeakArenaStarUIController);
		}
	}

	public void Ready(int p1, int p2)
	{
		m_curStarCount = p1;
		m_slotCount = p2;
		ShowStar(p1, p2);
	}

	public void LevelUp()
	{
		if (m_curStarCount >= m_slotCount)
		{
			NotifyLevelUpEnd();
		}
		else
		{
			m_starList.get_Item(m_curStarCount).PlayLevelUp();
		}
	}

	public void LevelDown()
	{
		if (m_curStarCount <= 0)
		{
			NotifyLevelDownEnd();
		}
		else
		{
			m_starList.get_Item(m_curStarCount - 1).PlayLevelDown();
		}
	}

	private void ShowStar(int p1, int p2)
	{
		for (int i = 0; i < m_starList.Count; i++)
		{
			m_starList.get_Item(i).SetShowState(i < p2, i < p1);
		}
	}

	private void OnStarLevelUpEnd()
	{
		NotifyLevelUpEnd();
	}

	private void OnStarLevelDownEnd()
	{
		NotifyLevelDownEnd();
	}

	private void NotifyLevelUpEnd()
	{
		if (actionOnLevelUpEnd != null)
		{
			actionOnLevelUpEnd();
		}
	}

	private void NotifyLevelDownEnd()
	{
		if (actionOnLevelDownEnd != null)
		{
			actionOnLevelDownEnd();
		}
	}
}
