using System.Collections.Generic;
using CSnap.Core;
using CustomGamePlay;
using ParadoxNotion.Design;
using cfg.common;

namespace CSnap.Client.Flows;

[Name("引导修改单位属性", 0)]
[Category("客户端/引导操作")]
public class Flow_Guide_Action_ModifyEntityAttrValue : Flow_Guide_Action_UIBase
{
	[Header("所属名")]
	public FlowModifyAttrEnum TypeEnum;

	[Header("属性id")]
	public EPropertyEnum Attr;

	[Header("属性值")]
	public float Value;

	[Header("经过时间")]
	public float TotalTime;

	public override string name => "修改单位属性 \n目前仅支持怪物和玩家本体";

	public override void Invoke()
	{
		World world = MonoSingleton<UIViewManager>.Instance.GetWorld();
		if (TypeEnum == FlowModifyAttrEnum.Player)
		{
			Signals.Get<FlowModifyAttrSignal>().Dispatch(new StandaloneModifyAttrData
			{
				EntityId = world.GetSingletonComponent<FastToolComponent>().LocalRoleEntityId,
				Attr = Attr,
				TargetValue = Value,
				TotalTime = TotalTime
			});
		}
		else
		{
			if (TypeEnum != FlowModifyAttrEnum.Monster)
			{
				return;
			}
			List<uint> monsterEntityIdByEventName = MonsterUtility.GetMonsterEntityIdByEventName(world, TargetEventName);
			if (monsterEntityIdByEventName == null)
			{
				LogError("[Flow_Guide_Action_ModifyEntityAttrValue] monsterDict is null. check LevelModule or create monster. EventName:" + TargetEventName);
				return;
			}
			Log("[Flow_Guide_Action_ModifyEntityAttrValue] 触发了. EventName:" + TargetEventName);
			List<StandaloneModifyAttrData> list = new List<StandaloneModifyAttrData>();
			foreach (uint item in monsterEntityIdByEventName)
			{
				list.Add(new StandaloneModifyAttrData
				{
					EntityId = item,
					Attr = Attr,
					TargetValue = Value,
					TotalTime = TotalTime
				});
			}
			Signals.Get<FlowModifyAttrByListSignal>().Dispatch(list);
		}
	}
}
