using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GamePlay;

namespace IQIGame.Onigao.Logic;

public class ExecTeleport : BaseServiceExecution
{
	public override void Execute(LevelRegion region, LevelPlayer player)
	{
		ExecParamTeleport execParamTeleport = _config as ExecParamTeleport;
		int num = execParamTeleport.regionCid;
		int portalTagOrMcid = execParamTeleport.portalTagOrMcid;
		bool isSetRotation = execParamTeleport.isSetRotation;
		int rotationY = execParamTeleport.rotationY;
		bool disableEffect = execParamTeleport.disableEffect;
		if (portalTagOrMcid == -1 && execParamTeleport.position == Vector3Int.zero)
		{
			PrintParamInvalidError();
			return;
		}
		if (num == 0)
		{
			num = region.CfgRegionInstance.Id;
		}
		Vector3Logic vector3Logic = execParamTeleport.position;
		LevelEntity levelEntity = null;
		Vector3Logic position;
		Vector3Logic dirUnnormalized;
		if (portalTagOrMcid != -1)
		{
			levelEntity = ((portalTagOrMcid == 0) ? triggerEntity : region.level.GetEntityByTagOrMcid(num, portalTagOrMcid));
			if (levelEntity == null)
			{
				LogicLog.LogError($"传送失败，找不到实体。regionCid: {num}, 实体tagOrMcid：{portalTagOrMcid}");
				return;
			}
			if (vector3Logic == Vector3Logic.zero)
			{
				LgLevelEntityUtil.GetTeleportPos(levelEntity, out position);
			}
			else
			{
				position = levelEntity.position + vector3Logic;
			}
			dirUnnormalized = levelEntity.dirUnnormalized;
		}
		else
		{
			position = vector3Logic;
			dirUnnormalized = player.entity.dirUnnormalized;
		}
		if (isSetRotation)
		{
			dirUnnormalized = Vector3Logic.EulerXyToDirection(new Vector3Logic(0f, rotationY, 0f), requireNormalized: false);
		}
		region.level.InnerEnterRegionAndTeleport(player, num, position, dirUnnormalized, isEnterLevel: false, levelEntity, disableEffect);
		player.TriggerBuffService(ServiceTriggerType.TeleportArrive);
	}
}
