using System.Collections.Generic;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GamePlay;

namespace IQIGame.Onigao.Logic;

public class ExecChangeEntityAudio : BaseServiceExecution
{
	public override void Execute(LevelRegion region, LevelPlayer player)
	{
		ExecParamChangeEntityAudio execParamChangeEntityAudio = _config as ExecParamChangeEntityAudio;
		if (!execParamChangeEntityAudio.tagOrMcid.TryGetValue(triggerEntity, out var actualValue))
		{
			LogicLog.LogError($"无法获取到tagOrMcid. config.tagOrMcid: {execParamChangeEntityAudio.tagOrMcid}");
			return;
		}
		List<LevelEntity> list = ListPool<LevelEntity>.Get();
		if (actualValue == 0)
		{
			list.Add(triggerEntity);
		}
		else
		{
			region.GetEntitiesByTagOrMcid(actualValue, list);
		}
		bool flag = false;
		if (execParamChangeEntityAudio.loopAudioCid != 0)
		{
			foreach (LevelEntity item in list)
			{
				EntityPropAudio orAddDynProperty = item.GetOrAddDynProperty<EntityPropAudio>(EntityDynamicPropertyType.Audio);
				if (orAddDynProperty.loopAudioCid != execParamChangeEntityAudio.loopAudioCid)
				{
					flag = true;
				}
				orAddDynProperty.loopAudioCid = execParamChangeEntityAudio.loopAudioCid;
			}
		}
		if (flag || execParamChangeEntityAudio.shortLivedAudioCid != 0)
		{
			region.NotifyChangeEntityAudio(player, list, execParamChangeEntityAudio.loopAudioCid, execParamChangeEntityAudio.shortLivedAudioCid);
		}
		ListPool<LevelEntity>.Put(list);
	}
}
