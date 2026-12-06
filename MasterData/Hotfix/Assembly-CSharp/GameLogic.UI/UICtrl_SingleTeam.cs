using Framework.Helper;
using Framework.Signal;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.UI;

public class UICtrl_SingleTeam : MonoBehaviour
{
	public UIComponent_teammate[] arrComponent_mate = new UIComponent_teammate[TeamSystem.TEAM_COUNT_MAX];

	public void RefreshTeamMate(int seat, CompTeammateData data, bool adapted)
	{
		if (seat > 0 && seat <= arrComponent_mate.Length)
		{
			arrComponent_mate[seat - 1].RefreshData(data, adapted);
		}
	}

	public void RefreshAdapted()
	{
		for (int i = 0; i < arrComponent_mate.Length; i++)
		{
			arrComponent_mate[i].RefreshAdapt();
		}
	}

	public void SwipeTeam(ESwipeDir dir)
	{
		Singleton<SignalManager>.Get().Find<Signal_UI__SwipeTeam>()?.Invoke(dir);
	}

	public void ClickTeammate()
	{
		bool flag = false;
		for (int i = 0; i < arrComponent_mate.Length; i++)
		{
			if (!arrComponent_mate[i].IsLocked)
			{
				flag = true;
				break;
			}
		}
		if (flag)
		{
			Singleton<SignalManager>.Get().Find<Signal_UI__AdjustTeam>()?.Invoke(direct: false);
		}
		else
		{
			CommonUI.ShowFloatText(Localization.Get("UI_Team_CantAdjust"));
		}
	}

	public void GotoGrowup(int index)
	{
		if (!Singleton<TutorialManager>.Get().IsAnyShowing() && index < arrComponent_mate.Length && index >= 0)
		{
			Buddy buddy = arrComponent_mate[index].Buddy;
			if (buddy != null)
			{
				Singleton<SignalManager>.Get().Find<Signal_Flush_Team_ClickBuddyLongPress>()?.Invoke(buddy.ID);
			}
		}
	}
}
