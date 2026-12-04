using System.Collections.Generic;
using CSnap.Core;
using Entitas;

namespace CustomGamePlay;

public class NavigationMapUpdateSystems : ExecuteSystemBase<Game>
{
	private List<ImpactInfo> _cacheImpactInfoList = new List<ImpactInfo>();

	protected override uint ExecuteFrameInterval => 10u;

	public NavigationMapUpdateSystems()
		: base((IMatcher)Matcher.AllOf(ComponentIndex<Game, BlipComponent>.value))
	{
	}

	protected override bool ExecuteRollback()
	{
		return false;
	}

	public override void Execute()
	{
		Process(GetWorld(), m_Context.GetEntities(m_Matcher));
	}

	public void Process(World world, Entity[] allEntities)
	{
		CalcPlayerScoutUtil.ClearCachedBlipRayData();
		foreach (Entity entity in allEntities)
		{
			ClearAllBlipPropertScouterComponent(entity);
		}
		for (int j = 0; j < allEntities.Length; j++)
		{
			for (int k = j + 1; k < allEntities.Length; k++)
			{
				CalcBlipScouterState(world, allEntities[j], allEntities[k]);
			}
		}
	}

	private void ClearAllBlipPropertScouterComponent(Entity entity)
	{
		BlipPropertScouterComponent component = entity.GetComponent<BlipPropertScouterComponent, Game>();
		if (component != null)
		{
			component.SpottedFlag = 0;
			component.SpottedGroupID = 0;
			entity.ModifyComponent<BlipPropertScouterComponent, Game>(1);
		}
	}

	private void CalcBlipScouterState(World world, Entity ktEntity, Entity kctEntity)
	{
		if (ktEntity == null || kctEntity == null)
		{
			return;
		}
		BlipComponent component = ktEntity.GetComponent<BlipComponent, Game>();
		BlipComponent component2 = kctEntity.GetComponent<BlipComponent, Game>();
		BlipPropertScouterComponent component3 = ktEntity.GetComponent<BlipPropertScouterComponent, Game>();
		BlipPropertScouterComponent component4 = kctEntity.GetComponent<BlipPropertScouterComponent, Game>();
		ktEntity = GetTargetEntity(world, ktEntity, component);
		kctEntity = GetTargetEntity(world, kctEntity, component2);
		if (ktEntity == null || kctEntity == null)
		{
			return;
		}
		uint teamGroupId = GetTeamGroupId(world, ktEntity, component);
		uint teamGroupId2 = GetTeamGroupId(world, kctEntity, component2);
		if (teamGroupId != teamGroupId2)
		{
			if (component4.SpottedFlag != 1)
			{
				UpdateBlipScouterState(world, ktEntity, component3, (int)teamGroupId, kctEntity, component4, (int)teamGroupId2);
			}
			if (component3.SpottedFlag != 1)
			{
				UpdateBlipScouterState(world, kctEntity, component4, (int)teamGroupId2, ktEntity, component3, (int)teamGroupId);
			}
		}
	}

	private uint GetTeamGroupId(World world, Entity entity, BlipComponent typeCom)
	{
		if (typeCom.blipype == BlipType.Player)
		{
			return entity.GetComponent<RoleAvatarInfoComponent, Game>().GroupId;
		}
		if (typeCom.blipype == BlipType.Monster)
		{
			return entity.GetComponent<AINetDataComponent, Game>().TeamGroupID;
		}
		return 0u;
	}

	private Entity GetTargetEntity(World world, Entity entity, BlipComponent typeCom)
	{
		if (typeCom.blipype != BlipType.Player)
		{
			return entity;
		}
		return GetRoleEntity(world, entity);
	}

	private Entity GetRoleEntity(World world, Entity playerEntity)
	{
		PlayerCurrentRoleComponent component = playerEntity.GetComponent<PlayerCurrentRoleComponent, Game>();
		return world.GetEntity(component.CurrentRoleEntityId);
	}

	private void UpdateBlipScouterState(World world, Entity sourceEntity, BlipPropertScouterComponent sourceBlipCom, int sourceGroupId, Entity targetEntity, BlipPropertScouterComponent targetBlipCom, int targetGroupId)
	{
		_cacheImpactInfoList.Clear();
		if (CalcPlayerScoutUtil.CalcBlipView(world, sourceEntity, targetEntity, _cacheImpactInfoList, BlipType.Player, useCache: true))
		{
			targetBlipCom.SpottedFlag = 1;
			targetBlipCom.DiscoveredBy(sourceGroupId);
			targetEntity.ModifyComponent<BlipPropertScouterComponent, Game>(1);
		}
	}
}
