using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Azur.Gameplay.WorldPlayable;

public class HeroTransformArchiveContributor : ArchiveContributorBase<HeroTransformArchiveInfo>
{
	protected override void OnApplyArchive(HeroTransformArchiveInfo info)
	{
		if (info == null)
		{
			return;
		}
		Transform transform = playableUnit?.node?.RootTrans;
		if (transform == null)
		{
			return;
		}
		EntityHandle controllingEntity = EntityManager.ControllingEntity;
		if (controllingEntity != null)
		{
			AliveEntity entity = controllingEntity.GetEntity<AliveEntity>();
			if (entity != null)
			{
				Vector3 pos = transform.TransformPoint(info.position);
				entity.SafeSetPosition(pos);
				entity.SetRotation(info.rotation);
			}
		}
	}

	protected override bool OnRecordArchive(HeroTransformArchiveInfo info)
	{
		Transform transform = playableUnit?.node?.RootTrans;
		if (transform == null)
		{
			return false;
		}
		EntityHandle controllingEntity = EntityManager.ControllingEntity;
		if (controllingEntity != null)
		{
			AliveData data = controllingEntity.GetData<AliveData>();
			if (data != null && data.transform != null)
			{
				info.position = transform.InverseTransformPoint(data.transform.position);
				info.rotation = data.transform.rotation;
				return true;
			}
		}
		return false;
	}
}
