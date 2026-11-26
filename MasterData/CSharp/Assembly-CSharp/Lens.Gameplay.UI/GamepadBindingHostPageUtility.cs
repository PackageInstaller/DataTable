using System;
using System.Collections.Generic;
using Azur.Gameplay;
using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public static class GamepadBindingHostPageUtility
{
	public static string ResolveHostPageName(bool useSpecifiedHostPage, string specifiedHostPageName, string defaultPageName)
	{
		if (useSpecifiedHostPage && !string.IsNullOrEmpty(specifiedHostPageName))
		{
			return specifiedHostPageName;
		}
		return defaultPageName;
	}

	public static string GetLifecyclePageName(string ownerPageName, string runtimePageName)
	{
		if (string.IsNullOrEmpty(ownerPageName))
		{
			return runtimePageName;
		}
		return ownerPageName;
	}

	public static string TryGetHostPageName(Page page)
	{
		if (page == null)
		{
			return null;
		}
		UIInputActionBinding inputActionBinding = page.inputActionBinding;
		if (inputActionBinding != null && !string.IsNullOrEmpty(inputActionBinding.runtimePageName) && !inputActionBinding.runtimePageName.Equals(page.name, StringComparison.OrdinalIgnoreCase))
		{
			return inputActionBinding.runtimePageName;
		}
		UINavigationBinding navigationBinding = page.navigationBinding;
		if (navigationBinding != null && !string.IsNullOrEmpty(navigationBinding.runtimePageName) && !navigationBinding.runtimePageName.Equals(page.name, StringComparison.OrdinalIgnoreCase))
		{
			return navigationBinding.runtimePageName;
		}
		return null;
	}

	public static bool ShouldRestoreInputWhenOtherPageHides(string lifecyclePageName, string hidingPageName)
	{
		UIGroupBase uIGroupBase = UIManager.GetGroup(EUIGroup.Stack);
		if (uIGroupBase == null || string.IsNullOrEmpty(lifecyclePageName))
		{
			return false;
		}
		List<Page> allPages = uIGroupBase.GetAllPages();
		for (int num = allPages.Count - 1; num >= 0; num--)
		{
			Page page = allPages.get_Item(num);
			if (page == null)
			{
				return false;
			}
			if (!string.Equals(page.name, hidingPageName, StringComparison.OrdinalIgnoreCase))
			{
				if (lifecyclePageName.Equals(page.name, StringComparison.OrdinalIgnoreCase) || LifecycleMatchesPageHost(lifecyclePageName, page))
				{
					return true;
				}
				if (!UIManager.gamepadConfigMap.IsIgnorePage(page.name))
				{
					return false;
				}
			}
		}
		return false;
	}

	private static bool LifecycleMatchesPageHost(string lifecyclePageName, Page page)
	{
		if (page == null)
		{
			return false;
		}
		string value = TryGetHostPageName(page);
		if (!string.IsNullOrEmpty(value))
		{
			return lifecyclePageName.Equals(value, StringComparison.OrdinalIgnoreCase);
		}
		return false;
	}
}
