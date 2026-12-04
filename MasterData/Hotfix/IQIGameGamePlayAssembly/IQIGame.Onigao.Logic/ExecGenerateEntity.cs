using System;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.GamePlay;
using NetProtocol.Enum;

namespace IQIGame.Onigao.Logic;

public class ExecGenerateEntity : BaseServiceExecution
{
	public override void Execute(LevelRegion region, LevelPlayer player)
	{
		ExecParamGenerateEntity execParamGenerateEntity = _config as ExecParamGenerateEntity;
		int num = execParamGenerateEntity.configID;
		if (num == 0 && triggerEntity != null)
		{
			num = triggerEntity.entityConfig.id;
		}
		if (num == 0)
		{
			LogicLog.LogError("参数非法，实体配置id为0。");
			return;
		}
		if (!region.gameplayConfig.entityMap.TryGetValue(num, out var value))
		{
			LogicLog.LogError($"地区配置里找不到mcid：{num}。");
			return;
		}
		LevelEntityCtorData data = new LevelEntityCtorData(value);
		data.isActive = true;
		if (execParamGenerateEntity.interactType >= 0)
		{
			data.interactType = (byte)execParamGenerateEntity.interactType;
		}
		data.initDirEuler = new Vector3Int(0, execParamGenerateEntity.rotationY, 0);
		Vector3Int vector3Int;
		if (execParamGenerateEntity.bornNearPlayer)
		{
			Vector3Int pos = execParamGenerateEntity.pos;
			if (!IsVectorStandardized4Distance(pos, out var nonZeroComponent))
			{
				nonZeroComponent = (int)Math.Sqrt(pos.sqrMagnitude);
			}
			if (nonZeroComponent == 0)
			{
				LogicLog.LogError($"距离错误，不能生成到英雄位置。pos：{execParamGenerateEntity.pos}");
				nonZeroComponent = 100;
			}
			vector3Int = player.entity.position + player.entity.dir * nonZeroComponent;
			if (region.terrain.FindNearestPoint(vector3Int, out var realEndPos, 50))
			{
				vector3Int = realEndPos;
			}
			else
			{
				vector3Int = player.entity.position;
				LogicLog.LogError($"生成实体错误，玩家前方{nonZeroComponent.CentimetreToMetre()}米远找不到网格");
			}
		}
		else
		{
			vector3Int = execParamGenerateEntity.pos;
		}
		data.position = vector3Int;
		ushort[] array = new ushort[execParamGenerateEntity.tags.Count];
		int num2 = 0;
		for (int i = 0; i < execParamGenerateEntity.tags.Count; i++)
		{
			array[num2] = execParamGenerateEntity.tags.get_Item(i);
			num2++;
		}
		data.tags = array;
		data.isNonpersistent = true;
		LevelEntity levelEntity = region.CreateEntity(region.level.AllocateId(), data, isDynamic: true);
		if (levelEntity != null)
		{
			region.UpdateEntity(player, levelEntity, LevelEntityShowHideAction.PlayBornOnAdd, stopMoveAndSyncPos: true);
		}
	}

	private bool IsVectorStandardized4Distance(Vector3Int v3, out int nonZeroComponent)
	{
		if (v3.x == 0 && v3.y == 0)
		{
			nonZeroComponent = v3.z;
			return true;
		}
		if (v3.y == 0 && v3.z == 0)
		{
			nonZeroComponent = v3.x;
			return true;
		}
		if (v3.x == 0 && v3.z == 0)
		{
			nonZeroComponent = v3.y;
			return true;
		}
		nonZeroComponent = 0;
		return false;
	}
}
