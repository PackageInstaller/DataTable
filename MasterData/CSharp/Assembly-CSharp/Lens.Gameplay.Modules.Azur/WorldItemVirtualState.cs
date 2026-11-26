using System;
using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur;

[Serializable]
public class WorldItemVirtualState
{
	public string stateName;

	[SerializeField]
	private int m_StateUniqueIndex = -1;

	public List<WorldItemVirtualStateSimpleAction> preActions = new List<WorldItemVirtualStateSimpleAction>();

	public List<WorldItemVirtualStatePerformance> performances = new List<WorldItemVirtualStatePerformance>();

	public List<WorldItemVirtualStateSimpleAction> postActions = new List<WorldItemVirtualStateSimpleAction>();

	public int StateUniqueIndex => m_StateUniqueIndex;

	public bool ShowPrePostActions => WorldItemVirtualStatesController.ShowPrePostActions;

	public bool CheckNeedPreTick()
	{
		for (int i = 0; i < performances.Count; i++)
		{
			WorldItemVirtualStatePerformance worldItemVirtualStatePerformance = performances.get_Item(i);
			if (worldItemVirtualStatePerformance != null && !(worldItemVirtualStatePerformance.behaviour == null) && worldItemVirtualStatePerformance.behaviour.NeedPreTick)
			{
				return true;
			}
		}
		return false;
	}
}
