using System;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

[Serializable]
public class FlopGameMissionTabBarGroup
{
	public FlopGameMissionTab Tab { get; private set; }

	public FlopGameMissionHighlightTabBar HighlightBar { get; private set; }

	public FlopGameMissionDarkTabBar DarkBar { get; private set; }

	public FlopGameMissionTabBarGroup(FlopGameMissionTab _1, GameObject _1, GameObject _1)
	{
		Tab = _1;
		HighlightBar = GameObjectUtility.AddControllerToGameObject<FlopGameMissionHighlightTabBar>(_1);
		HighlightBar.Initlize("FlopGameMissionHighlightTabBar", _1: true);
		DarkBar = GameObjectUtility.AddControllerToGameObject<FlopGameMissionDarkTabBar>(_1);
		DarkBar.Initlize("FlopGameMissionDarkTabBar", _1: true);
	}

	public void SetHighlightBarClick(Action<FlopGameMissionTabBarGroup> _1)
	{
		if (_1 != null)
		{
			HighlightBar.SetBtnClick(delegate
			{
				_1(this);
			});
		}
		else
		{
			HighlightBar.SetBtnClick(null);
		}
	}

	public void SetDarkBarClick(Action<FlopGameMissionTabBarGroup> _1)
	{
		if (_1 != null)
		{
			DarkBar.SetBtnClick(delegate
			{
				_1(this);
			});
		}
		else
		{
			DarkBar.SetBtnClick(null);
		}
	}

	public void Select()
	{
		HighlightBar.SetActive(_1: true);
		DarkBar.SetActive(_1: false);
	}

	public void UnSelect()
	{
		DarkBar.SetActive(_1: true);
		HighlightBar.SetActive(_1: false);
	}

	public void SetRedPointActive(bool _1)
	{
		HighlightBar.SetRedPointActive(_1);
		DarkBar.SetRedPointActive(_1);
	}
}
