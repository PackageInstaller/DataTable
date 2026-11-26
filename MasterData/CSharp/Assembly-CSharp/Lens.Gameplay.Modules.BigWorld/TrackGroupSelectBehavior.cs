using System.Collections.Generic;
using Azur.Core.MMap;
using Lens.Gameplay.Modules.BigWorld.Config;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

[MinStoreCount(20)]
public class TrackGroupSelectBehavior : SkillBehaviorBase
{
	private List<Vector3Int> m_conditions = new List<Vector3Int>(5);

	private List<int> m_functionParam = new List<int>();

	private EntityHandle m_entity;

	private int defaultSelectGroup;

	public override string behaviorName { get; set; } = "TrackGroupSelectBehavior";

	public override void Initialize(EntityHandle entity, ConfigObject data)
	{
		base.Initialize(entity, data);
		m_entity = entity;
		m_functionParam.Clear();
		ConfigTrackGroupSelectBehaviorData configTrackGroupSelectBehaviorData = data.ReadAs<ConfigTrackGroupSelectBehaviorData>();
		foreach (int item in configTrackGroupSelectBehaviorData.functionParam)
		{
			m_functionParam.Add(item);
		}
		m_conditions.Clear();
		for (int i = 0; i < configTrackGroupSelectBehaviorData.conditions.Count; i++)
		{
			m_conditions.Add(configTrackGroupSelectBehaviorData.conditions[i]);
		}
		defaultSelectGroup = configTrackGroupSelectBehaviorData.defaultSelectGroup;
	}

	public override void Start()
	{
		base.Start();
		ElementFormulaData elementFormulaConfig = BattleConfigManager.elementFormulaConfig;
		bool flag = false;
		for (int i = 0; i < m_conditions.Count; i++)
		{
			Vector3Int vector3Int = m_conditions.get_Item(i);
			if (elementFormulaConfig.GetId(vector3Int.x).Calculate(null, m_functionParam, m_entity.GetEntity<AliveEntity>().data, m_entity.GetEntity<AliveEntity>().data, m_entity.GetEntity<AliveEntity>().data) > 0f)
			{
				m_entity.GetEntity<AliveEntity>().data.skillSyncInfo.SetForbiddenSkillGroup(vector3Int.y);
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			m_entity.GetEntity<AliveEntity>().data.skillSyncInfo.SetForbiddenSkillGroup(defaultSelectGroup);
		}
	}

	public override void Update(int frame)
	{
		base.Update(frame);
	}

	public override void LateUpdate(int frame)
	{
		base.LateUpdate(frame);
	}

	public override void End()
	{
		base.End();
	}

	public override void OnReset()
	{
		base.OnReset();
	}
}
