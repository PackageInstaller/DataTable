using Azur.Core.MMap;
using Azur.Gameplay.Core;
using Azur.Gameplay.Table;
using Azur.Gameplay.World.Proxy;
using Lens.Gameplay.Modules.Azur;

namespace Lens.Gameplay.Modules.BigWorld;

[MinStoreCount(200)]
public class RemoteBoardCastBehavior : SkillBehaviorBase
{
	private EntityHandle m_entity;

	private ConfigBoardCastBehaviorData m_data;

	public override string behaviorName { get; set; } = "RemoteBoardCastBehavior";

	public override void Initialize(EntityHandle entity, ConfigObject data)
	{
		base.Initialize(entity, data);
		m_entity = entity;
		m_data = data.ReadAs<ConfigBoardCastBehaviorData>();
	}

	public override void Start()
	{
		base.Start();
		if (m_data.eventType == EBoardCastEventType.TriggerSystemFlyMsg)
		{
			OnBoardCastEventNoTarget();
		}
		else if (m_data.eventType == EBoardCastEventType.TriggerDungeonMsg)
		{
			OnSetDungeonBlackValue();
		}
	}

	private void OnSetDungeonBlackValue()
	{
		ProxyManager proxyCenter = AzurWorld.proxyCenter;
		BoardCastBehaviorData.SetBehaviorTreeInfo.EValueType valueType = m_data.setBehaviorTreeInfo.valueType;
		string blackBoardName = m_data.setBehaviorTreeInfo.blackBoardName;
		switch (valueType)
		{
		case BoardCastBehaviorData.SetBehaviorTreeInfo.EValueType.Float:
			proxyCenter.UpdateDungeonBlackboardValue(VarList.Get() < blackBoardName < m_data.setBehaviorTreeInfo.floatValue);
			break;
		case BoardCastBehaviorData.SetBehaviorTreeInfo.EValueType.Int:
			proxyCenter.UpdateDungeonBlackboardValue(VarList.Get() < blackBoardName < m_data.setBehaviorTreeInfo.intValue);
			break;
		case BoardCastBehaviorData.SetBehaviorTreeInfo.EValueType.Bool:
			proxyCenter.UpdateDungeonBlackboardValue(VarList.Get() < blackBoardName < m_data.setBehaviorTreeInfo.boolValue);
			break;
		}
	}

	private void OnBoardCastEventNoTarget()
	{
		if (m_data.eventType == EBoardCastEventType.TriggerSystemFlyMsg)
		{
			AzurWorld.FlymsgManager.EnqueueBattle(TDWordsTable.Get(m_data.stringValue), m_data.value);
		}
	}

	public override void OnReset()
	{
		base.OnReset();
		m_entity = null;
		m_data = default;
	}
}
