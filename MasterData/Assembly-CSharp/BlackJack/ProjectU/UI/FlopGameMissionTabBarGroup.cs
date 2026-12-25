using System;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

[Serializable]
public class FlopGameMissionTabBarGroup
{
	public FlopGameMissionTab Tab { get; private set; }

	public FlopGameMissionHighlightTabBar HighlightBar { get; private set; }

	public FlopGameMissionDarkTabBar DarkBar { get; private set; }

	public FlopGameMissionTabBarGroup(FlopGameMissionTab p1, GameObject p2, GameObject p3)
	{
		Tab = p1;
		HighlightBar = GameObjectUtility.AddControllerToGameObject<FlopGameMissionHighlightTabBar>(p2);
		HighlightBar.Initlize("FlopGameMissionHighlightTabBar", p2: true);
		DarkBar = GameObjectUtility.AddControllerToGameObject<FlopGameMissionDarkTabBar>(p3);
		DarkBar.Initlize("FlopGameMissionDarkTabBar", p2: true);
	}

	public void SetHighlightBarClick(Action<FlopGameMissionTabBarGroup> p1)
	{
		if (p1 != null)
		{
			HighlightBar.SetBtnClick((UIControllerBase uIControllerBase) =>
			{
				p1(this);
			});
		}
		else
		{
			HighlightBar.SetBtnClick(null);
		}
	}

	public void SetDarkBarClick(Action<FlopGameMissionTabBarGroup> p1)
	{
		if (p1 != null)
		{
			DarkBar.SetBtnClick((UIControllerBase uIControllerBase) =>
			{
				p1(this);
			});
		}
		else
		{
			DarkBar.SetBtnClick(null);
		}
	}

	public void Select()
	{
		HighlightBar.SetActive(p1: true);
		DarkBar.SetActive(p1: false);
	}

	public void UnSelect()
	{
		DarkBar.SetActive(p1: true);
		HighlightBar.SetActive(p1: false);
	}

	public void SetRedPointActive(bool p1)
	{
		HighlightBar.SetRedPointActive(p1);
		DarkBar.SetRedPointActive(p1);
	}
}
