using System.Collections.Generic;
using CSnap.Core;
using CustomGamePlay.MessageService;
using Entitas;

namespace CustomGamePlay;

public class GameModeBaseResetWeaponDataSystem_V2 : GameModeBaseWeaponSystem, IInitializeSystem, ISystem, ITearDownSystem
{
	protected IMatcher m_ServerPawnMatcher = CommonMatcher.RoleMatcher;

	protected IMatcher m_ClientPawnMatcher = CommonMatcher.LocalRoleMatcher;

	protected override void OnCreate()
	{
		IMatcher matcher = Matcher.AllOfTags(31);
		monitors += GetContext<Game>().GetGroup(matcher).OnAdded(Process);
	}

	public void Initialize()
	{
		GetWorld().GetService<IMessageSystem>("MessageService").AddListenerCB<LevelState>(3001u, OnEnterLevelState);
	}

	private void OnEnterLevelState(LevelState _newState)
	{
		if (LevelState.Inited == _newState)
		{
			RealProcess(null, _forceSet: true);
		}
	}

	public void TearDown()
	{
		GetWorld().GetService<IMessageSystem>("MessageService").RemoveListenerCB<LevelState>(3001u, OnEnterLevelState);
	}

	private void RealProcess(List<Entity> _entities, bool _forceSet)
	{
		World world = GetWorld();
		Entity[] entities = m_Context.GetEntities(world.IsRunningDedicatedServer() ? m_ServerPawnMatcher : m_ClientPawnMatcher);
		foreach (Entity entity in entities)
		{
			if (!_forceSet)
			{
				if (!entity.HasTag(31))
				{
					continue;
				}
				entity.RemoveTag(31);
			}
			CleanupPawnAllDirtyWeapons(entity);
			HandleKeepWeapons(entity, ref m_keepWeaponInfos, ref m_weaponEntityIdCaches);
		}
	}

	protected override void Process(List<Entity> entities)
	{
		RealProcess(entities, _forceSet: false);
	}

	protected override void HandleKeepWeapons(Entity pawnEntity, ref List<uint> keepWeaponInfos, ref List<uint> weaponEntityIdCaches)
	{
		World world = GetWorld();
		keepWeaponInfos.Clear();
		weaponEntityIdCaches.Clear();
		weaponEntityIdCaches.AddRange(WeaponOperationUtil.GetWeaponEntityIdsFromComponent(pawnEntity));
		for (int i = 0; i < weaponEntityIdCaches.Count; i++)
		{
			uint num = weaponEntityIdCaches[i];
			uint weaponId = world.GetEntity(num).GetComponent<WeaponTagComponent, Game>().WeaponId;
			keepWeaponInfos.Add(num);
			m_keepedWeaponIDs.Add(weaponId);
		}
		ResetKeepWeaponsClipAmount(world, pawnEntity, keepWeaponInfos);
		ResetKeepWeaponsState(world, pawnEntity, keepWeaponInfos);
	}
}
