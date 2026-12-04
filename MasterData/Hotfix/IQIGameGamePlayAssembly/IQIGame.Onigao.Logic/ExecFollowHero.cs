using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GamePlay;

namespace IQIGame.Onigao.Logic;

public class ExecFollowHero : BaseServiceExecution
{
	public override void Execute(LevelRegion region, LevelPlayer player)
	{
		ExecParamFollowHero execParamFollowHero = _config as ExecParamFollowHero;
		if (!execParamFollowHero.tagOrMcid.TryGetValue(triggerEntity, out var actualValue))
		{
			LogicLog.LogError("无法获取到tagOrMcid.");
			return;
		}
		bool isFollow = execParamFollowHero.isFollow;
		bool isSetRotation = execParamFollowHero.isSetRotation;
		int stopRotationY = execParamFollowHero.stopRotationY;
		bool flag = execParamFollowHero.pos != Vector3Int.zero;
		int x = execParamFollowHero.pos.x;
		int y = execParamFollowHero.pos.y;
		int z = execParamFollowHero.pos.z;
		LevelEntity levelEntity = ((actualValue != 0) ? triggerEntity.region.GetEntityByTagOrMcid(actualValue) : triggerEntity);
		if (levelEntity == null)
		{
			LogicLog.LogError($"没有找到Entity。tagOrMcid:{actualValue}");
			return;
		}
		if (isFollow)
		{
			if (levelEntity.CanFollowHero(player))
			{
				if (player.entityFollowingMe == levelEntity)
				{
					LogicLog.Log("实体已经在跟随该玩家。");
					return;
				}
				player.level.CheckSaveInstantly();
				levelEntity.FollowHero(player);
			}
			return;
		}
		StopEntityFollowAnyPlayer(region, levelEntity);
		if (flag)
		{
			if (!isSetRotation)
			{
				levelEntity.StartNavigation(new Vector3Logic(x, y, z));
			}
			else
			{
				levelEntity.StartNavigation(new Vector3Logic(x, y, z), levelEntity.moveSpeed, stopRotationY);
			}
		}
		else if (isSetRotation)
		{
			levelEntity.SetRotationY(stopRotationY, syncToClient: true);
		}
	}

	private void StopEntityFollowAnyPlayer(LevelRegion region, LevelEntity entity)
	{
		foreach (LevelPlayer player in region.level.players)
		{
			if (entity == player.entityFollowingMe)
			{
				entity.StopFollow(player);
				break;
			}
		}
	}
}
