using System;
using Lens.Gameplay.Utility;
using UnityEngine;

namespace Lens.Gameplay.Managers;

public class PerformanceChecker
{
	public Action<bool> onComplete;

	public void DoCheck()
	{
		RuntimePlatform platform = Application.platform;
		BaseChecker baseChecker = ((platform != RuntimePlatform.WindowsPlayer && platform != RuntimePlatform.WindowsEditor) ? new BaseChecker() : new PCPerformanceChecker());
		if (baseChecker.Check())
		{
			CheckSucceed();
		}
		else
		{
			CommonUtil.OpenSimpleTip(CheckFailed, BuiltInLangStringUtility.Get("performance_check_fail"), CheckFailed);
		}
	}

	protected void CheckSucceed()
	{
		onComplete?.Invoke(obj: true);
	}

	protected void CheckFailed()
	{
		onComplete?.Invoke(obj: false);
	}
}
