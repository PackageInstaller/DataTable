using System;
using System.Collections.Generic;
using CSnap.Core;
using CustomGamePlay.Math;
using Entitas;

namespace CustomGamePlay;

public class AIDispatchSystem : ExecuteSystemBase<Game>, IInitializeSystem, ISystem, IDispatchSystem, ITearDownSystem
{
	public AIDispatchSingletonComponent Data;

	private Func<GlobalCombatParam> m_GlobalCombatParamLoader;

	public AIDispatchSystem(Func<GlobalCombatParam> globalCombatParamLoader)
		: base((IMatcher)null)
	{
		m_Matcher = Matcher<Game>.AllOf<AIDispatchComponent>();
		m_GlobalCombatParamLoader = globalCombatParamLoader;
	}

	public void Initialize()
	{
		Data = AIDispatchUtility.GetData(GetWorld());
		Data.GlobalCombatParam = m_GlobalCombatParamLoader();
		Data.LastDispatchTime = GetWorld().CommandFrameTime;
		Data.DispatchMarshal = CommonObjectPool.Instance().GetOneObject<DispatchMarshal>();
		Data.DispatchMarshal.InitMarshal(GetWorld(), Data);
		Data.DispatchRoles = CollectionPool<List<IDispatchRole>, IDispatchRole>.Get();
		Data.WaypointList = CollectionPool<List<FWaypoint>, FWaypoint>.Get();
		Data.FilteredDispatchRoles = CollectionPool<List<IDispatchRole>, IDispatchRole>.Get();
		DispatchRole(m_Context.GetGroup(m_Matcher).GetEntities());
	}

	public void TearDown()
	{
		Data?.TearDown();
	}

	public override void Execute()
	{
		base.Execute();
		if (Data.LastDispatchTime + Data.DispatchInterval <= GetWorld().CommandFrameTime)
		{
			Data.LastDispatchTime = GetWorld().CommandFrameTime;
			DispatchRole(m_Context.GetGroup(m_Matcher).GetEntities());
		}
		if (Data.WaypointList == null || Data.WaypointList.Count <= 0)
		{
			return;
		}
		foreach (FWaypoint waypoint in Data.WaypointList)
		{
			waypoint.Update();
		}
	}

	protected override void Execute(Entity entity)
	{
		AIDispatchComponent component = entity.GetComponent<AIDispatchComponent>();
		if (!PawnUtil.IsAlive(entity) && component.HasInitialized)
		{
			component.DispatchRole?.ReleaseRole();
		}
		else if (!component.HasInitialized)
		{
			component.DispatchRole.InitRole(GetWorld(), component);
			component.SetInitialized(entity);
		}
	}

	public bool FindWaypointWithBox(MathBounds bounds, EWaypointType waypointType, out List<FWaypointDataHandle> results)
	{
		results = new List<FWaypointDataHandle>();
		return results.Count > 0;
	}

	private void DispatchRole(Entity[] entities)
	{
		Data.DispatchRoles.Clear();
		for (int i = 0; i < entities.Length; i++)
		{
			AIDispatchComponent component = entities[i].GetComponent<AIDispatchComponent>();
			Data.DispatchRoles.Add(component.DispatchRole);
		}
		Data.DispatchMarshal.DispatchRoleAndFireAuth(FilterDispatchRole(Data.DispatchRoles));
	}

	private List<IDispatchRole> FilterDispatchRole(List<IDispatchRole> dispatchRoles)
	{
		Data.FilteredDispatchRoles.Clear();
		foreach (IDispatchRole dispatchRole in dispatchRoles)
		{
			Data.FilteredDispatchRoles.Add(dispatchRole);
		}
		return Data.FilteredDispatchRoles;
	}

	public bool RequestFire(IDispatchRole dispatchRole)
	{
		if ((dispatchRole.AssignedBattleRole & EAIBattleRole.FireAuth) == 0)
		{
			return false;
		}
		if ((dispatchRole.CompleteBattleRole & EAIBattleRole.NoConsumeFireNum) != 0)
		{
			return true;
		}
		if (Data.CurrentFireNum >= Data.MaxFireNum)
		{
			return false;
		}
		dispatchRole.AddRole(EAIBattleRole.Firing);
		AIDispatchSingletonComponent data = Data;
		int currentFireNum = data.CurrentFireNum + 1;
		data.CurrentFireNum = currentFireNum;
		return true;
	}

	public void RemoveFire(IDispatchRole dispatchRole)
	{
		if ((dispatchRole.CompleteBattleRole & EAIBattleRole.NoConsumeFireNum) == 0)
		{
			dispatchRole.RemoveRole(EAIBattleRole.Firing);
			AIDispatchSingletonComponent data = Data;
			int currentFireNum = data.CurrentFireNum - 1;
			data.CurrentFireNum = currentFireNum;
		}
	}
}
