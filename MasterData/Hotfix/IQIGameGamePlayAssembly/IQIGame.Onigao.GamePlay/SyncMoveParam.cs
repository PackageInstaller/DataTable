using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using NetProtocol.Enum;

namespace IQIGame.Onigao.GamePlay;

public class SyncMoveParam : IReusableClass
{
	public LevelMoveReason reason;

	public int entityId;

	public LevelEntityType entityType;

	public Vector3Logic curPos;

	public Vector3Logic pathPoint1;

	public Vector3Logic? pathPoint2;

	public float speedRatio;

	public EntityMoveDirType dirType;

	public uint MaxStore => 20u;

	public void Update(LevelMoveReason reason, int entityId, LevelEntityType entityType, float x, float y, float z, List<float> targetPosList, float speedRatio, byte dirType)
	{
		this.reason = reason;
		this.entityId = entityId;
		this.entityType = entityType;
		curPos = new Vector3Logic(x, y, z);
		pathPoint1 = new Vector3Logic(targetPosList.get_Item(0), targetPosList.get_Item(1), targetPosList.get_Item(2));
		if (targetPosList.Count == 6)
		{
			pathPoint2 = new Vector3Logic(targetPosList.get_Item(3), targetPosList.get_Item(4), targetPosList.get_Item(5));
		}
		this.speedRatio = speedRatio;
		this.dirType = (EntityMoveDirType)dirType;
	}

	public void OnReset()
	{
		reason = (LevelMoveReason)0;
		entityId = 0;
		entityType = (LevelEntityType)0;
		curPos = default;
		pathPoint1 = default;
		pathPoint2 = null;
		speedRatio = 0f;
		dirType = EntityMoveDirType.None;
	}

	public string DebugInfo()
	{
		return $"reason: {reason}, entityId: {entityId}, entityType: {entityType}, curPos: {curPos}, pathPoint1: {pathPoint1}, pathPoint2: {pathPoint2}, speedRatio: {speedRatio}, dirType: {dirType}";
	}
}
