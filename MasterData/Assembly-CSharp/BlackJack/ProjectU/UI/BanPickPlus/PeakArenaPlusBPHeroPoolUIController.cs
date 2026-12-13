using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI.BanPickPlus;

public class PeakArenaPlusBPHeroPoolUIController : UIControllerBase
{
	public Action<PeakArenaHeroUIData> ActionOnHeroClick;

	public Action<PeakArenaHeroUIData, Vector3> ActionOnHeroLongClick;

	private GameObjectPool<PeakArenaPlusBPHeroUIController> m_heroCtrlPool = new GameObjectPool<PeakArenaPlusBPHeroUIController>();

	[AutoBind("./ScrollView/Viewport/Layout", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_heroContentRoot;

	[AutoBind("./ScrollView/Viewport/Layout/HeroArenaUIPrefab", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_heroProto;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_heroCtrlPool.Setup(m_heroProto, m_heroContentRoot);
	}

	public void UpdateUI(List<PeakArenaHeroUIData> _1, bool _1)
	{
		RefreshHeroes(_1, _1);
		RefreshBottom();
	}

	public void UpdateHeroState(PeakArenaHeroUIData _1)
	{
		m_heroCtrlPool.GetList().Find((PeakArenaPlusBPHeroUIController peakArenaPlusBPHeroUIController) => peakArenaPlusBPHeroUIController.gameObject.activeSelf && peakArenaPlusBPHeroUIController.HeroUIData.heroData.heroId == _1.heroData.heroId).UpdateHeroState(_1);
	}

	public void RefreshHeroes(List<PeakArenaHeroUIData> _1, bool _1)
	{
		m_heroCtrlPool.Deactive();
		foreach (PeakArenaHeroUIData item in _1)
		{
			PeakArenaPlusBPHeroUIController peakArenaPlusBPHeroUIController = m_heroCtrlPool.Allocate();
			peakArenaPlusBPHeroUIController.UpdateHeroInfo(item, _1);
			peakArenaPlusBPHeroUIController.ActionOnHeroClick = (PeakArenaHeroUIData obj) =>
			{
				if (ActionOnHeroClick != null)
				{
					ActionOnHeroClick(obj);
				}
			};
			peakArenaPlusBPHeroUIController.ActionOnHeroLongClicked = (PeakArenaHeroUIData arg, Vector3 arg2) =>
			{
				if (ActionOnHeroLongClick != null)
				{
					ActionOnHeroLongClick(arg, arg2);
				}
			};
		}
	}

	private void RefreshJobFilters()
	{
	}

	private void RefreshPropertyFilters()
	{
	}

	private void RefreshBottom()
	{
	}
}
