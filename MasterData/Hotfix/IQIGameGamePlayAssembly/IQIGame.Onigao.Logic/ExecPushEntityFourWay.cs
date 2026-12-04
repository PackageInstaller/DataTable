using IQIGame.Onigao.Game;
using IQIGame.Onigao.GamePlay;

namespace IQIGame.Onigao.Logic;

public class ExecPushEntityFourWay : BaseServiceExecution
{
	public override void Execute(LevelRegion region, LevelPlayer player)
	{
		ExecParamPushEntityFourWay execParamPushEntityFourWay = _config as ExecParamPushEntityFourWay;
		if (!execParamPushEntityFourWay.tagOrMcid.TryGetValue(triggerEntity, out var actualValue))
		{
			LogicLog.LogError("无法获取到tagOrMcid.");
			return;
		}
		int maxDistance = execParamPushEntityFourWay.maxDistance;
		LevelEntity levelEntity = ((actualValue == 0) ? triggerEntity : region.GetEntityByTagOrMcid(actualValue));
		if (levelEntity == null)
		{
			LogicLog.LogError($"region={region.CfgRegionInstance.Id}, 根据tagOrMcid: {actualValue} 找不到实体。");
			return;
		}
		ObstacleInfo obstacle = levelEntity.entityConfig.obstacle;
		if (obstacle == null || obstacle.invalid || !obstacle.isCapsule)
		{
			LogicLog.LogError($"region={region.CfgRegionInstance.Id}, 仅胶囊阻挡实体可推动。Error service: {serviceCid}, entity: [tagOrMcid={actualValue}, mcid={levelEntity.entityConfig?.id}]");
		}
		else if (levelEntity.isOccupied)
		{
			LogicLog.LogError("目标实体正被占用");
		}
		else if (triggerEntity.isOccupied)
		{
			LogicLog.LogError("当前实体正被占用");
		}
		else
		{
			Vector2Logic vector2Logic = new Vector2Logic(levelEntity.position.x, levelEntity.position.z);
			Vector3Logic vector3Logic = levelEntity.position - player.entity.position;
			Vector2Logic heroToEntity = new Vector2Logic(vector3Logic.x, vector3Logic.z);
			Vector2Logic dirPosX = new Vector2Logic(1f, 0f);
			Vector2Logic pushDir = GetPushDir(dirPosX, heroToEntity);
			Vector2Logic vector2Logic2 = vector2Logic + pushDir * maxDistance * 50f;
			levelEntity.OccupiedBy(EntityOccupationStatus.BeingPush, vector2Logic2, player.entity);
			region.NotifyPushEntity(player, levelEntity, maxDistance);
		}
	}

	private Vector2Logic GetPushDir(Vector2Logic dirPosX, Vector2Logic heroToEntity)
	{
		Vector2Logic vector2Logic = new Vector2Logic(dirPosX.y, 0f - dirPosX.x);
		Vector2Logic vector2Logic2 = new Vector2Logic(0f - dirPosX.x, 0f - dirPosX.y);
		Vector2Logic vector2Logic3 = new Vector2Logic(0f - dirPosX.y, dirPosX.x);
		float num = Vector2Logic.Dot(heroToEntity, dirPosX);
		Vector2Logic result = dirPosX;
		float num2 = Vector2Logic.Dot(heroToEntity, vector2Logic);
		if (num2 > num)
		{
			num = num2;
			result = vector2Logic;
		}
		num2 = Vector2Logic.Dot(heroToEntity, vector2Logic2);
		if (num2 > num)
		{
			num = num2;
			result = vector2Logic2;
		}
		num2 = Vector2Logic.Dot(heroToEntity, vector2Logic3);
		if (num2 > num)
		{
			result = vector2Logic3;
		}
		return result;
	}
}
