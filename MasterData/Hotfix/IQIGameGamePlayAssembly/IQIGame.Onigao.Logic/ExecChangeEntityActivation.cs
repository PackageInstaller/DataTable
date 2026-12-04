using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GamePlay;
using NetProtocol.Enum;

namespace IQIGame.Onigao.Logic;

public class ExecChangeEntityActivation : BaseServiceExecution
{
	public override uint MaxStore => 280u;

	public override void Execute(LevelRegion region, LevelPlayer player)
	{
		ExecParamChangeEntityActivation execParamChangeEntityActivation = _config as ExecParamChangeEntityActivation;
		List<LevelEntity> list = ListPool<LevelEntity>.Get();
		if (!LgLevelEntityUtil.GetEntitiesByDynCfgKeys(region, triggerEntity, execParamChangeEntityActivation.tagOrMcid, list, includeHide: true))
		{
			ListPool<LevelEntity>.Put(list);
			LogicLog.LogError(string.Format("根据配置未找到任何实体。 Region = {0}, service: {1}, 执行: 改变实体激活状态。triggerEntity is null? {2}, tagOrMcid：{3}", region.CfgRegionInstance.Id, serviceCid, triggerEntity == null, (execParamChangeEntityActivation.tagOrMcid != null && execParamChangeEntityActivation.tagOrMcid.Count > 0) ? string.Join(',', execParamChangeEntityActivation.tagOrMcid) : "空"));
			return;
		}
		if (execParamChangeEntityActivation.pos != Vector3Int.zero && list.Count > 1)
		{
			List<int> values = list.ConvertAll((LevelEntity entity) => entity.entityConfig.id);
			LogicLog.LogError($"不能在激活多个实体时同时改变位置。 Region = {region.CfgRegionInstance.Id}, 触发源实体：{triggerEntity?.entityConfig.id}，尝试修改的实体：{string.Join(',', values)}");
			ListPool<LevelEntity>.Put(list);
			return;
		}
		if (execParamChangeEntityActivation.animActionId != 0)
		{
			LogicLog.LogError($" Level = {region.level.cfgLevel.Id}, service: {serviceCid}, 改变实体激活状态改版后暂不支持animActionId，有需求请找程序商量重新设计代码逻辑。" + "\n（目前实体激活和失活客户端会当做“出生和死亡”处理，和何平对过，策划也只会使用停用和重启的思路来配置，而不是暂停和恢复）");
		}
		bool isActive = execParamChangeEntityActivation.isActive;
		bool isSetRotation = execParamChangeEntityActivation.isSetRotation;
		int rotationY = execParamChangeEntityActivation.rotationY;
		List<LevelEntity> list2 = ListPool<LevelEntity>.Get();
		foreach (LevelEntity item in list)
		{
			bool isAvailable = item.isAvailable;
			item.SetActive(isActive);
			bool flag = item.isAvailable != isAvailable;
			if (isSetRotation)
			{
				item.SetRotationY(rotationY, syncToClient: false);
			}
			if (flag || (item.isAvailable & isSetRotation))
			{
				list2.Add(item);
			}
		}
		if (list2.Count > 0)
		{
			if (isActive)
			{
				region.UpdateEntities(player, list2, LevelEntityShowHideAction.PlayBornOnAdd, stopMoveAndSyncPos: false);
			}
			else
			{
				region.UpdateRemoveEntities(player, list2);
			}
		}
		ListPool<LevelEntity>.Put(list2);
		if (isActive && execParamChangeEntityActivation.pos != Vector3Int.zero)
		{
			if (list.Count > 1)
			{
				LogicLog.LogWarning("显示实体时，指定了实体的位置，但同时操作了多个实体，改变位置将只对第一个实体生效。");
			}
			LevelEntity levelEntity = list.get_Item(0);
			levelEntity.MoveInNavMeshAndSync(execParamChangeEntityActivation.pos, null, levelEntity.buffSpeedRatio, EntityMoveDirType.KeepRotation);
		}
		ListPool<LevelEntity>.Put(list);
	}
}
