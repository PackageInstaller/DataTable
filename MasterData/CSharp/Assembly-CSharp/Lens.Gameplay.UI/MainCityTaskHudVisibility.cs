using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.UI;
using Gameplay.Manager.UIManager;

namespace Lens.Gameplay.UI;

public static class MainCityTaskHudVisibility
{
	private static readonly (EMainCityTaskHudGroup group, HashSet<string> reasons)[] s_groupReasons = new (EMainCityTaskHudGroup, HashSet<string>)[4]
	{
		(EMainCityTaskHudGroup.MiniMap, new HashSet<string>()),
		(EMainCityTaskHudGroup.SkillAndOperation, new HashSet<string>()),
		(EMainCityTaskHudGroup.TaskTracking, new HashSet<string>()),
		(EMainCityTaskHudGroup.OtherMainUI, new HashSet<string>())
	};

	private static bool s_pageEventRegistered;

	public static void AcquireHide(EMainCityTaskHudGroup groups, string reason)
	{
		if (groups == EMainCityTaskHudGroup.None || string.IsNullOrEmpty(reason))
		{
			return;
		}
		(EMainCityTaskHudGroup, HashSet<string>)[] array = s_groupReasons;
		for (int i = 0; i < array.Length; i++)
		{
			var (eMainCityTaskHudGroup, hashSet) = array[i];
			if ((groups & eMainCityTaskHudGroup) != 0)
			{
				hashSet.Add(reason);
			}
		}
		EnsurePageEventRegistered();
		RefreshCurrentPage();
	}

	public static void ReleaseHide(EMainCityTaskHudGroup groups, string reason)
	{
		if (groups == EMainCityTaskHudGroup.None || string.IsNullOrEmpty(reason))
		{
			return;
		}
		(EMainCityTaskHudGroup, HashSet<string>)[] array = s_groupReasons;
		for (int i = 0; i < array.Length; i++)
		{
			var (eMainCityTaskHudGroup, hashSet) = array[i];
			if ((groups & eMainCityTaskHudGroup) != 0)
			{
				hashSet.Remove(reason);
			}
		}
		RefreshCurrentPage();
		TryUnregisterPageEvent();
	}

	public static void Refresh(PageMainCity page)
	{
		page?.ApplyTaskHudVisibility(GetHiddenGroups());
	}

	private static void RefreshCurrentPage()
	{
		Refresh(UIManager.GetPage("pageMainCity") as PageMainCity);
	}

	private static void EnsurePageEventRegistered()
	{
		if (!s_pageEventRegistered)
		{
			UIManager.RegisterEvent(EUIStatus.Showed, OnPageShowed);
			s_pageEventRegistered = true;
		}
	}

	private static void TryUnregisterPageEvent()
	{
		if (s_pageEventRegistered && GetHiddenGroups() == EMainCityTaskHudGroup.None)
		{
			UIManager.UnregisterEvent(EUIStatus.Showed, OnPageShowed);
			s_pageEventRegistered = false;
		}
	}

	private static void OnPageShowed(EUIStatus id, VarList args)
	{
		if (args.GetString(0) == UIPageName.pageMainCity)
		{
			RefreshCurrentPage();
		}
	}

	private static EMainCityTaskHudGroup GetHiddenGroups()
	{
		EMainCityTaskHudGroup eMainCityTaskHudGroup = EMainCityTaskHudGroup.None;
		(EMainCityTaskHudGroup, HashSet<string>)[] array = s_groupReasons;
		for (int i = 0; i < array.Length; i++)
		{
			(EMainCityTaskHudGroup, HashSet<string>) tuple = array[i];
			var (eMainCityTaskHudGroup2, _) = tuple;
			if (tuple.Item2.Count > 0)
			{
				eMainCityTaskHudGroup |= eMainCityTaskHudGroup2;
			}
		}
		return eMainCityTaskHudGroup;
	}
}
