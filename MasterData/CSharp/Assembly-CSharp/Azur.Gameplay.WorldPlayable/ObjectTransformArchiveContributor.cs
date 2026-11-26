using Azur.Gameplay.Log;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Azur.Gameplay.WorldPlayable;

public class ObjectTransformArchiveContributor : ArchiveContributorBase<ObjectTransformArchiveInfo>
{
	protected override void OnApplyArchive(ObjectTransformArchiveInfo info)
	{
		if (info == null)
		{
			return;
		}
		Transform transform = playableUnit?.node?.RootTrans;
		if (transform == null)
		{
			MJLog.LogError("应用玩法存档失败,目前玩法根对象未创建,存档类型:{0},玩法id:{1},存档id:{2}", info.infoType, playableId, archiveId, ELogModule.Playable);
			return;
		}
		Vector3 vector = transform.TransformPoint(info.position);
		if (playableUnit.useNewPlayableFramework)
		{
			if (!playableUnit.TryGetPlayableObject(info.objectId, out var target) || !(target is PlayableObjectSpawner { belongUnit: not null } playableObjectSpawner))
			{
				return;
			}
			EnemyGroupInstanceComponent component = playableObjectSpawner.belongUnit.GetComponent<EnemyGroupInstanceComponent>();
			if (component != null)
			{
				EnemyGroupUnit enemyGroup = component.enemyGroup;
				if (enemyGroup == null || enemyGroup.MaxEnemyCount != 1)
				{
					return;
				}
				EnemyUnit enemyUnitByEnemyIndex = enemyGroup.GetEnemyUnitByEnemyIndex(0);
				if (enemyUnitByEnemyIndex?.Entity != null && enemyUnitByEnemyIndex.Entity.IsValid())
				{
					AliveEntity entity = enemyUnitByEnemyIndex.Entity.GetEntity<AliveEntity>();
					if (entity != null)
					{
						entity.SafeSetPosition(vector);
						entity.SetRotation(info.rotation);
					}
				}
				return;
			}
			WorldUnitInstanceComponent component2 = playableObjectSpawner.belongUnit.GetComponent<WorldUnitInstanceComponent>();
			if (component2 != null)
			{
				WorldEntity entity2 = component2.entity;
				if (entity2 != null && entity2.IsValid())
				{
					entity2.SetPosition(vector);
					entity2.SetRotation(info.rotation);
				}
				GameObject gameObject = component2.worldInstance?.gameObject;
				if ((bool)gameObject)
				{
					gameObject.transform.position = vector;
					gameObject.transform.rotation = info.rotation;
				}
			}
			return;
		}
		PlayableObject playableObject = playableUnit.FindPlayableObject(info.objectId);
		if (playableObject == null)
		{
			return;
		}
		if (playableObject.enemyGroup != null)
		{
			EnemyGroupUnit enemyGroup2 = playableObject.enemyGroup;
			if (enemyGroup2 != null && enemyGroup2.MaxEnemyCount == 1)
			{
				EnemyUnit enemyUnitByEnemyIndex2 = enemyGroup2.GetEnemyUnitByEnemyIndex(0);
				if (enemyUnitByEnemyIndex2?.Entity != null && enemyUnitByEnemyIndex2.Entity.IsValid())
				{
					AliveEntity entity3 = enemyUnitByEnemyIndex2.Entity.GetEntity<AliveEntity>();
					if (entity3 != null)
					{
						entity3.SafeSetPosition(vector);
						entity3.SetRotation(info.rotation);
					}
				}
			}
		}
		WorldEntity entity4 = playableObject.entity;
		if (entity4 != null && entity4.IsValid())
		{
			entity4.SetPosition(vector);
			entity4.SetRotation(info.rotation);
		}
	}

	protected override bool OnRecordArchive(ObjectTransformArchiveInfo info)
	{
		if (info == null)
		{
			return false;
		}
		Transform transform = playableUnit?.node?.RootTrans;
		if (transform == null)
		{
			MJLog.LogError("记录玩法存档失败,目前玩法根对象未创建,存档类型:{0},玩法id:{1},存档id:{2}", info.infoType, playableId, archiveId, ELogModule.Playable);
			return false;
		}
		if (playableUnit.useNewPlayableFramework)
		{
			if (!playableUnit.TryGetPlayableObject(info.objectId, out var target))
			{
				return false;
			}
			if (target is PlayableObjectSpawner playableObjectSpawner)
			{
				if (playableObjectSpawner.belongUnit == null)
				{
					return false;
				}
				EnemyGroupInstanceComponent component = playableObjectSpawner.belongUnit.GetComponent<EnemyGroupInstanceComponent>();
				if (component != null)
				{
					EnemyGroupUnit enemyGroup = component.enemyGroup;
					if (enemyGroup != null && enemyGroup.MaxEnemyCount == 1)
					{
						EnemyUnit enemyUnitByEnemyIndex = enemyGroup.GetEnemyUnitByEnemyIndex(0);
						if (enemyUnitByEnemyIndex?.Entity != null && enemyUnitByEnemyIndex.Entity.IsValid())
						{
							AliveData data = enemyUnitByEnemyIndex.Entity.GetData<AliveData>();
							if (data != null)
							{
								info.position = transform.InverseTransformPoint(data.GetPosition());
								info.rotation = data.GetRotation();
								return true;
							}
						}
					}
					return false;
				}
				WorldUnitInstanceComponent component2 = playableObjectSpawner.belongUnit.GetComponent<WorldUnitInstanceComponent>();
				if (component2 != null)
				{
					AliveData aliveData = component2.entity?.data;
					if (aliveData != null)
					{
						info.position = transform.InverseTransformPoint(aliveData.GetPosition());
						info.rotation = aliveData.GetRotation();
						return true;
					}
					GameObject gameObject = component2.worldInstance?.gameObject;
					if ((bool)gameObject)
					{
						info.position = transform.InverseTransformPoint(gameObject.transform.position);
						info.rotation = gameObject.transform.rotation;
						return true;
					}
				}
			}
		}
		else
		{
			PlayableObject playableObject = playableUnit.FindPlayableObject(info.objectId);
			if (playableObject == null)
			{
				return false;
			}
			if (playableObject.enemyGroup != null)
			{
				EnemyGroupUnit enemyGroup2 = playableObject.enemyGroup;
				if (enemyGroup2 != null && enemyGroup2.MaxEnemyCount == 1)
				{
					EnemyUnit enemyUnitByEnemyIndex2 = enemyGroup2.GetEnemyUnitByEnemyIndex(0);
					if (enemyUnitByEnemyIndex2?.Entity != null && enemyUnitByEnemyIndex2.Entity.IsValid())
					{
						AliveData data2 = enemyUnitByEnemyIndex2.Entity.GetData<AliveData>();
						if (data2 != null)
						{
							info.position = transform.InverseTransformPoint(data2.GetPosition());
							info.rotation = data2.GetRotation();
							return true;
						}
					}
				}
			}
			WorldEntity entity = playableObject.entity;
			if (entity != null)
			{
				AliveData data3 = entity.data;
				if (data3 != null)
				{
					info.position = data3.GetPosition();
					info.rotation = data3.GetRotation();
					return true;
				}
			}
		}
		return false;
	}
}
