using System.Collections.Generic;
using Azur.Gameplay.UI;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.ActWait;

public static class ActWaitHelper
{
	public static bool GetUIIsOpen(string pageName)
	{
		EUIStatus pageStatus = UIManager.GetPageStatus(pageName);
		if (pageStatus == EUIStatus.Opened || pageStatus == EUIStatus.Showed)
		{
			return true;
		}
		return false;
	}

	public static bool GetUIIsClose(string pageName)
	{
		EUIStatus pageStatus = UIManager.GetPageStatus(pageName);
		if (pageStatus == EUIStatus.Closed || pageStatus == EUIStatus.None)
		{
			return true;
		}
		return false;
	}

	public static bool GetUIIsHased(string pageName)
	{
		if (UIManager.GetPageStatus(pageName) != EUIStatus.None)
		{
			return true;
		}
		return false;
	}

	public static bool CheckPageWaitOpen(string pageName)
	{
		return UIManager.CheckPageInPriorityPageData(pageName);
	}

	public static T InsertOriginData<T>(List<ActWaitGroupData> list, EActWaitCreateOrigin oriType, EActWaitObjectType objType) where T : ActWaitGroupData, new()
	{
		T actWaitGroupData = AzurWorld.actWaitMgr.GetActWaitGroupData<T>();
		actWaitGroupData.Init(oriType, objType);
		list.Add(actWaitGroupData);
		return actWaitGroupData;
	}
}
