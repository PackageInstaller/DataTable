using CustomGamePlay;
using UnityEngine;

namespace CSnap.Core;

public static class GlobalCombatParamLoader
{
	public static GlobalCombatParam DefaultLoader()
	{
		return Resources.Load<GlobalCombatParam>("AI/Dispatch/DefaultGlobalCombatParam");
	}
}
