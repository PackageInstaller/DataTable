using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Azur.Gameplay.WorldScreenHud;

public class AlertScreenHudEntity : ScreenHudEntityBase
{
	private const float HUD_DEFAULT_DELTA_Y = 1.65f;

	private const string HUD_DEFAULT_BIND_NODE_NAME = "TopHud";

	private const float EXTRA_DELTA_Y = 0.6f;

	public EntityHandle entityHandle { get; private set; }

	public override bool isVisible { get; } = true;

	protected override void OnInit(EntityHandle entityHandle)
	{
		this.entityHandle = entityHandle;
		if (this.entityHandle == null)
		{
			return;
		}
		AliveEntity entity = entityHandle.GetEntity<AliveEntity>();
		int unitId = IdUtility.GetUnitId(entity.data);
		TDUnit value = ((unitId > 0) ? TDBaseTable<TDUnitTable, TDUnit, int>.GetData(unitId) : default(TDUnit));
		if (this.entityHandle != null && value != null)
		{
			trackOffset = new Vector4(value.GetBloodBarPos().get_Item(0), (value.GetBloodBarPos().get_Item(1) > 0f) ? value.GetBloodBarPos().get_Item(1) : 1.65f, value.GetBloodBarPos().get_Item(2), (value.GetBloodBarPos().Count > 3) ? value.GetBloodBarPos().get_Item(3) : 0f);
			trackTarget = entity.model.GetTransform(value.bloodBarNode);
		}
		if (!trackTarget && entity != null)
		{
			trackOffset = Vector4.zero;
			trackTarget = entity.model.GetTransform("TopHud");
		}
		if (!trackTarget)
		{
			if (trackOffset == Vector4.zero)
			{
				trackOffset = new Vector4(0f, 1.65f, 0f, 0f);
			}
			if (entity is WorldEntity worldEntity)
			{
				TDWorldSpawner data = TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(worldEntity.worldData.spawnerId);
				if (data != null && data.objHeight != 0f)
				{
					trackOffset = new Vector4(0f, data.objHeight, 0f, 0f);
				}
			}
			trackTarget = entity.transform.GetRawTransform();
		}
		trackOffset = new Vector4(trackOffset.x, trackOffset.y + 0.6f, trackOffset.z, trackOffset.w);
	}

	public override Vector3 GetTrackPosition()
	{
		AliveEntity entity = entityHandle.GetEntity<AliveEntity>();
		Vector3 vector = (trackTarget ? trackTarget.position : entity.transform.position);
		Quaternion quaternion = Quaternion.identity;
		if (entity.transform != null)
		{
			quaternion = entity.transform.rotation;
		}
		Vector3 zero = Vector3.zero;
		zero.y = trackOffset.y;
		Vector4 vector2 = trackOffset;
		vector2.y = 0f;
		return vector + zero + quaternion * vector2;
	}

	protected override void OnRefresh()
	{
	}

	protected override void OnHudEntityReset()
	{
		entityHandle = null;
	}
}
