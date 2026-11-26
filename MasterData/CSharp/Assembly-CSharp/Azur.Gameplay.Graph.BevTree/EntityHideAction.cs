using Azur.Gameplay.Task;
using Azur.Gameplay.Units.World;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.Graph.BevTree;

[Name("隐藏Entity", 0)]
[Description("直接隐藏/消融/黑幕隐藏")]
public class EntityHideAction : EntityUpdateBaseAction
{
	[Name("消失方式", 0)]
	public BBParameter<NpcDeletType> hideType = NpcDeletType.DeactivNPC;

	[Name("消失后销毁", 0)]
	public BBParameter<bool> destroy = false;

	[Name("是否显示", 0)]
	public BBParameter<bool> isShow = false;

	protected override bool OnPlay()
	{
		return true;
	}

	protected override EStartStatus OnStart()
	{
		if (entity != null && entity.IsValid())
		{
			switch (hideType.value)
			{
			case NpcDeletType.DeactivNPC:
				if (destroy.value)
				{
					DestroyEntityAndAoiObject();
				}
				else
				{
					AzurWorld.visbleMgr.SetEntityVisible(show: false, entity.GetEntity<AliveEntity>().data.entityId, EEntityHideSource.Common);
				}
				return EStartStatus.Success;
			case NpcDeletType.Dissolve:
			{
				float dissolveTime = ((!isShow.value) ? 2 : 0);
				if (destroy.value)
				{
					WorldHelper.DissolveEntity(entity, destroy: true, dissolveTime, isShow: false, EEntityHideSource.Common, () =>
					{
						DestroyAoiObjectOnComplete();
						OnEndPlay();
					});
				}
				else
				{
					WorldHelper.DissolveEntity(entity, destroy: false, dissolveTime, isShow.value, EEntityHideSource.Common, () =>
					{
						OnEndPlay();
					});
				}
				return EStartStatus.Running;
			}
			case NpcDeletType.BlackMaskDeactive:
				if (destroy.value)
				{
					WorldHelper.BlackMaskDeactiveEntity(entity, destroy: true, 2f, 2f, 2f, EEntityHideSource.Common, () =>
					{
						DestroyAoiObjectOnComplete();
						OnEndPlay();
					});
				}
				else
				{
					WorldHelper.BlackMaskDeactiveEntity(entity, destroy: false, 2f, 2f, 2f, EEntityHideSource.Common, () =>
					{
						OnEndPlay();
					});
				}
				return EStartStatus.Running;
			}
		}
		return EStartStatus.Running;
	}

	private void DestroyEntityAndAoiObject()
	{
		if (!DestroyAoiObject() && entity != null && entity.IsValid())
		{
			EntityManager.RemoveEntityWithEntityId(entity.GetEntity<AliveEntity>().data.entityId);
		}
	}

	private void DestroyAoiObjectOnComplete()
	{
		DestroyAoiObject();
	}

	private bool DestroyAoiObject()
	{
		ulong valueOrDefault = ((entity?.GetEntity<WorldEntity>())?.worldData?.worldUnitId).GetValueOrDefault();
		if (valueOrDefault == 0L)
		{
			return false;
		}
		WorldUnit worldUnit = AzurWorld.worldUnitMgr.GetWorldUnit(valueOrDefault);
		if (worldUnit == null || worldUnit.DefaultAOIContainerId == 0)
		{
			return false;
		}
		worldUnit.DestroyAOIObject();
		return true;
	}
}
