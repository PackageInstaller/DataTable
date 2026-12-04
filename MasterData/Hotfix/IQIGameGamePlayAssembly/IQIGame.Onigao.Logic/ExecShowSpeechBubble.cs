using System;
using System.Collections.Generic;
using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GamePlay;

namespace IQIGame.Onigao.Logic;

public class ExecShowSpeechBubble : BaseServiceExecution
{
	[ClassPoolCheckIgnore]
	private List<int> lifeTimes = new List<int>();

	public override void OnReset()
	{
		base.OnReset();
		lifeTimes.Clear();
	}

	public override void Execute(LevelRegion region, LevelPlayer player)
	{
		ExecParamShowSpeechBubble execParamShowSpeechBubble = _config as ExecParamShowSpeechBubble;
		if (!execParamShowSpeechBubble.tag.TryGetValue(triggerEntity, out var actualValue))
		{
			LogicLog.LogError("无法获取到tagOrMcid.");
			return;
		}
		int groupID = execParamShowSpeechBubble.groupID;
		List<LevelEntity> list = ListPool<LevelEntity>.Get();
		if (actualValue != -1)
		{
			if (actualValue == 0)
			{
				list.Add(triggerEntity);
			}
			else
			{
				region.GetEntitiesByTagOrMcid(actualValue, list);
			}
			if (list.Count == 0)
			{
				LogicLog.LogError($"region={region.CfgRegionInstance.Id}, 根据TagOrMcid[{actualValue}]找不到任何实体。");
				ListPool<LevelEntity>.Put(list);
				return;
			}
		}
		CfgEntityBubbleGroup cfgEntityBubbleGroup = TableCenter.entityBubbleGroup.Get(groupID);
		List<int> list2 = new List<int>();
		lifeTimes.Clear();
		for (int i = 0; i < cfgEntityBubbleGroup.BubbleList.Count; i++)
		{
			int num = cfgEntityBubbleGroup.BubbleList.get_Item(i);
			CfgEntityBubble cfgEntityBubble = TableCenter.entityBubble.Get(num);
			if (ConditionLevelLogicUtil.Check(cfgEntityBubble.DisplayCondition, region, player, triggerEntity).Item1)
			{
				list2.Add(num);
				int num2 = CalcTotalTime(cfgEntityBubble);
				if (num2 == -1)
				{
					ListPool<LevelEntity>.Put(list);
					return;
				}
				lifeTimes.Add(num2);
			}
		}
		if (list2.Count == 0)
		{
			LogicLog.LogError($"根据BubbleGroupId[{groupID}]找不到任何满足条件的气泡。");
			ListPool<LevelEntity>.Put(list);
			return;
		}
		int num3 = lifeTimes.get_Item(0);
		for (int j = 1; j < lifeTimes.Count; j++)
		{
			if (lifeTimes.get_Item(j) != num3)
			{
				LogicLog.Log($"没有保证每一条随机气泡序列的总时长一致。EntityBubbleGroup.Id：{groupID}。");
				ListPool<LevelEntity>.Put(list);
				return;
			}
		}
		bool flag = false;
		bool flag2 = false;
		num3 += 500;
		if (list.Count > 0 && cfgEntityBubbleGroup.IsItFaceTo)
		{
			int num4 = Math.Max(0.2f.SecToMillisec(), cfgEntityBubbleGroup.FaceBackDuration);
			num3 += num4;
		}
		int delayFrame = LgLevelConvertUtil.MillisecToFrame(num3);
		if (cfgEntityBubbleGroup.EndService.Count > 0 || cfgEntityBubbleGroup.IsItImmovable || (list.Count > 0 && (cfgEntityBubbleGroup.IsItFaceTo || cfgEntityBubbleGroup.IsItNPCImmovable)))
		{
			region.level.CheckSaveInstantly();
			if (cfgEntityBubbleGroup.IsItImmovable)
			{
				player?.entity.OccupiedBy(EntityOccupationStatus.SpeechBubble, groupID, null, cfgEntityBubbleGroup.IsItImmovable);
				flag = true;
			}
			else if (cfgEntityBubbleGroup.EndService.Count > 0)
			{
				LogicLog.LogImportantWarning("气泡存在服务但没锁玩家操作，注意检查");
			}
			if (cfgEntityBubbleGroup.EndService.Count > 0 || (list.Count > 0 && (cfgEntityBubbleGroup.IsItFaceTo || cfgEntityBubbleGroup.IsItNPCImmovable)))
			{
				foreach (LevelEntity item in list)
				{
					item?.OccupiedBy(EntityOccupationStatus.SpeechBubble, groupID, player?.entity, cfgEntityBubbleGroup.IsItFaceTo || cfgEntityBubbleGroup.IsItNPCImmovable);
				}
				flag2 = true;
			}
			for (int k = 0; k < cfgEntityBubbleGroup.EndService.Count; k++)
			{
				region.level.delayServiceMgr.AddBackendService(player, triggerEntity, cfgEntityBubbleGroup.EndService.get_Item(k), DelayServiceCondition.Realtime, delayFrame);
			}
		}
		if (flag | flag2)
		{
			LevelReleaseOccupationDelayAction levelReleaseOccupationDelayAction = ClassPool.Get<LevelReleaseOccupationDelayAction>();
			levelReleaseOccupationDelayAction.Initialize(flag ? player : null, flag2 ? list : null, delayFrame, EntityOccupationStatus.SpeechBubble);
			region.level.delayActionMgr.AddDelayAction(levelReleaseOccupationDelayAction);
		}
		region.NotifyShowSpeechBubble(player, list, groupID, list2);
		ListPool<LevelEntity>.Put(list);
	}

	private int CalcTotalTime(CfgEntityBubble cfgEntityBubble)
	{
		int num = cfgEntityBubble.BubbleLifeTime;
		CfgEntityBubble cfgEntityBubble2 = cfgEntityBubble;
		int num2 = 0;
		while (cfgEntityBubble2.JumpId > 0)
		{
			cfgEntityBubble2 = TableCenter.entityBubble.Get(cfgEntityBubble2.JumpId);
			num += cfgEntityBubble2.BubbleLifeTime;
			num2++;
			if (num2 > 10000)
			{
				LogicLog.LogFatal($"气泡执行出错：气泡跳转序列数量过多，检查是否死循环。EntityBubble.Id：{cfgEntityBubble.Id}");
				return -1;
			}
		}
		return num;
	}
}
