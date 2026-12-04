using System.Collections.Generic;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GamePlay;

namespace IQIGame.Onigao.Logic;

public class ExecLinearMoveBySpecifiedDir : BaseServiceExecution
{
	public override void Execute(LevelRegion region, LevelPlayer player)
	{
		ExecParamLinearMoveBySpecifiedDir execParamLinearMoveBySpecifiedDir = _config as ExecParamLinearMoveBySpecifiedDir;
		if (!execParamLinearMoveBySpecifiedDir.tagOrMcid.TryGetValue(triggerEntity, out var actualValue))
		{
			LogicLog.LogError("无法获取到tagOrMcid.");
			return;
		}
		int moveDis = execParamLinearMoveBySpecifiedDir.moveDis;
		float x = execParamLinearMoveBySpecifiedDir.dir.x;
		float z = execParamLinearMoveBySpecifiedDir.dir.z;
		List<LevelEntity> list = ListPool<LevelEntity>.Get();
		if (actualValue == 0)
		{
			list.Add(triggerEntity);
		}
		else if (actualValue > 0)
		{
			region.GetEntitiesByTagOrMcid(actualValue, list);
		}
		if (list.Count == 0)
		{
			LogicLog.LogError($"找不到指定的实体，rag or id：{actualValue}");
			ListPool<LevelEntity>.Put(list);
			return;
		}
		region.level.CheckSaveInstantly();
		foreach (LevelEntity item in list)
		{
			if (item.GetComponent<LgEntityLinearMove>() == null)
			{
				Vector3Logic stopPoint = item.position + new Vector3Logic(x, 0f, z).normalized * moveDis;
				item.AddComponent<LgEntityLinearMove>()?.MoveTo(stopPoint, 400, EntityMoveDirType.KeepRotation);
			}
		}
		ListPool<LevelEntity>.Put(list);
	}
}
