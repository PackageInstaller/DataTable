using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Flows;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Azur.Gameplay.World.Proxy;
using Azur.VersionCheck;
using Lens.Gameplay.Modules.Azur;

namespace Lens.Gameplay.UI;

public class ModuleMiniMapUnlock : BaseUIModulesUnlock
{
	private const int MAP_SYSTEM_ID = 30;

	public ModuleMiniMapUnlock()
	{
		m_isCheckOnce = false;
		m_moduleName = "moduleMiniMap";
	}

	public override void Register(bool isRegist)
	{
		base.Register(isRegist);
		if (isRegist)
		{
			GameFlow.flowEvent?.Listen(EGameFlowEvent.CutWorldComplete, OnCutWorldComplete);
			EventAdapter<ESystemUnlockEvent>.instance?.Listen(ESystemUnlockEvent.UpdateSystem, OnSystemUnlockChanged);
		}
		else
		{
			GameFlow.flowEvent?.Cancel(EGameFlowEvent.CutWorldComplete, OnCutWorldComplete);
			EventAdapter<ESystemUnlockEvent>.instance?.Cancel(ESystemUnlockEvent.UpdateSystem, OnSystemUnlockChanged);
		}
	}

	public override bool IsUnlock()
	{
		return IsRadarUnlocked();
	}

	private void OnCutWorldComplete(EGameFlowEvent id, VarList args)
	{
		isUnlocked = IsUnlock();
	}

	private void OnSystemUnlockChanged(ESystemUnlockEvent id, VarList args)
	{
		if (args.GetInt(0) == 30)
		{
			isUnlocked = IsUnlock();
		}
	}

	internal static bool IsRadarUnlocked()
	{
		if (VersionCheckHelper.IsInLineReviewState())
		{
			return true;
		}
		return StoreManager.GetStore<SystemUnlockStore>().GetSystemIsOpen(30);
	}

	internal static bool ShouldHideRadar()
	{
		return !IsRadarUnlocked();
	}

	internal static bool IsPrologueLikeScene()
	{
		if (!MatchCurrentWorldType(EWorldType.Prologue))
		{
			return MatchCurrentWorldType(EWorldType.Interim);
		}
		return true;
	}

	private static bool MatchCurrentWorldType(EWorldType worldType)
	{
		EWorldType num = AzurWorld.proxyCenter?.curWorldType ?? EWorldType.Invalid;
		int num2 = AzurWorld.Instance?.CurWorldId ?? (-1);
		EWorldType eWorldType = ((num2 > 0) ? TDBaseTable<TDWorldCityTable, TDWorldCity, int>.GetData(num2).WorldType : EWorldType.Invalid);
		if (num != worldType)
		{
			return eWorldType == worldType;
		}
		return true;
	}
}
