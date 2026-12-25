using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Other;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class SBVBeastSelectInFormationUI : UIControllerBase
{
	public int m_selectedPlanIndex;

	public GameObjectPool m_planItemPool;

	public GameObject m_planObjPrefab;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_planItemPool = gameObject.AddComponent<GameObjectPool>();
		m_planItemPool.Init(m_planObjPrefab);
	}

	public void RefreshUI()
	{
	}

	public void OnSelectPlan(int p1)
	{
		m_selectedPlanIndex = p1;
		RefreshUI();
	}

	private void RefreshPlanScrollView()
	{
		m_planItemPool.ReleaseAll();
	}
}
