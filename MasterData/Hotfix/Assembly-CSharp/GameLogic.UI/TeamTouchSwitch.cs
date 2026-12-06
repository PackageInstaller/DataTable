using System;
using System.Collections.Generic;
using Framework.Helper;
using GameLogic.GameModules.MessageModule;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.UI;

public class TeamTouchSwitch : UserTouchSensor
{
	private static readonly Rect TEAMMATE_CLICK_AREA1 = new Rect(-494f, -381f, 315f, 1068f);

	private static readonly Rect TEAMMATE_CLICK_AREA2 = new Rect(-158f, -381f, 315f, 1068f);

	private static readonly Rect TEAMMATE_CLICK_AREA3 = new Rect(178f, -381f, 315f, 1068f);

	public Transform panel;

	public UICtrl_SingleTeam singleTeam;

	public float duration = 0.2f;

	public Action finish;

	private Camera _main;

	private void Start()
	{
		_main = MonoSingleton<VGMain>.Get().MainCamera;
		RegisterSwipeAction((float x) =>
		{
			if (x > 0f)
			{
				singleTeam.SwipeTeam(ESwipeDir.Right);
			}
			else
			{
				singleTeam.SwipeTeam(ESwipeDir.Left);
			}
			swipping = false;
		}, null);
		RegisterClickAction(() =>
		{
			singleTeam.ClickTeammate();
		});
		RegisterLongPressAction(() =>
		{
			int mouseIndex = GetMouseIndex();
			singleTeam.GotoGrowup(mouseIndex);
		}, once: true);
	}

	public void RefreshTeam(CompTeammateData[] arrCompData, List<int> listWeak)
	{
		for (int i = 0; i < singleTeam.arrComponent_mate.Length; i++)
		{
			bool adapted = false;
			if (i < arrCompData.Length && arrCompData[i].Valid() && listWeak != null)
			{
				for (int j = 0; j < listWeak.Count; j++)
				{
					if (arrCompData[i].buddy.ElementType.ToInt() == listWeak.get_Item(j))
					{
						adapted = true;
						break;
					}
				}
				singleTeam.RefreshTeamMate(i + 1, arrCompData[i], adapted);
			}
			else if (!arrCompData[i].Valid() && arrCompData[i].state == TeammateState.Lock)
			{
				singleTeam.RefreshTeamMate(i + 1, arrCompData[i], adapted);
			}
			else
			{
				singleTeam.RefreshTeamMate(i + 1, CompTeammateData.Default, adapted);
			}
		}
		singleTeam.RefreshAdapted();
	}

	private int GetMouseIndex()
	{
		Vector2 touchPositionInGUI = GLMisc.GetTouchPositionInGUI(_main);
		if (TEAMMATE_CLICK_AREA1.Contains(touchPositionInGUI))
		{
			return 0;
		}
		if (TEAMMATE_CLICK_AREA2.Contains(touchPositionInGUI))
		{
			return 1;
		}
		if (TEAMMATE_CLICK_AREA3.Contains(touchPositionInGUI))
		{
			return 2;
		}
		return -1;
	}
}
