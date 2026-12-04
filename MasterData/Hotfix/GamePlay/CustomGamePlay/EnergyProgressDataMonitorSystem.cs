using System.Collections.Generic;
using CSnap.Core;
using Entitas;

namespace CustomGamePlay;

public class EnergyProgressDataMonitorSystem : ExecuteSystemBase<Game>
{
	public static Dictionary<uint, List<FEnergyProgressMonitorInfo>> EnergyMonitorInfo = new Dictionary<uint, List<FEnergyProgressMonitorInfo>>();

	public EnergyProgressDataMonitorSystem(IMatcher matcher)
		: base(matcher)
	{
	}

	public EnergyProgressDataMonitorSystem()
		: base((IMatcher)null)
	{
	}

	public override void Execute()
	{
		GetWorld();
		IMatcher matcher = Matcher.AllOf(ComponentIndex<Game, EnergyProgressComponent>.value);
		Entity[] entities = m_Context.GetEntities(matcher);
		ClearEnergyMonitorInfo();
		foreach (Entity entity in entities)
		{
			EnergyProgressComponent component = entity.GetComponent<EnergyProgressComponent, Game>();
			EnergyMonitorInfo.TryAdd(entity.ID, CollectionPool<List<FEnergyProgressMonitorInfo>, FEnergyProgressMonitorInfo>.Get());
			for (int j = 0; j < component.EnergyProgressInstanceList.Count; j++)
			{
				EnergyProgressBase energyProgressBase = component.EnergyProgressInstanceList[j];
				FEnergyProgressMonitorInfo item = new FEnergyProgressMonitorInfo
				{
					EnergyProgressType = energyProgressBase.EnergyProgressType,
					CasterEntityId = energyProgressBase.Caster,
					TriggerValue = energyProgressBase.GetFinalTriggerValue(),
					CurrentValue = energyProgressBase.CurrentValue.Value,
					MinValue = energyProgressBase.MinValue,
					CurrentTriggerCount = energyProgressBase.CurrentTriggerCount,
					MaxTriggerCount = energyProgressBase.MaxTriggerNum,
					CurrentPercent = energyProgressBase.Percent
				};
				EnergyMonitorInfo[entity.ID].Add(item);
			}
		}
	}

	private void ClearEnergyMonitorInfo()
	{
		foreach (KeyValuePair<uint, List<FEnergyProgressMonitorInfo>> item in EnergyMonitorInfo)
		{
			CollectionPool<List<FEnergyProgressMonitorInfo>, FEnergyProgressMonitorInfo>.Release(item.Value);
		}
		EnergyMonitorInfo.Clear();
	}
}
