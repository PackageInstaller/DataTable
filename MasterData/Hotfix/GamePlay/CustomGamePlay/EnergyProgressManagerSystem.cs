using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using CSnap.Core;
using Entitas;

namespace CustomGamePlay;

public class EnergyProgressManagerSystem : ExecuteSystemBase<Game>
{
	public static Dictionary<EnergyProgressType, EnergyProgressBase> EnergyTypeToClass = new Dictionary<EnergyProgressType, EnergyProgressBase>();

	private VersionList<FEnergyProgressNetRepInfo> _repInfos_helper = new VersionList<FEnergyProgressNetRepInfo>();

	public EnergyProgressManagerSystem(IMatcher matcher)
		: base((IMatcher)Matcher.AllOf(ComponentIndex<Game, EnergyProgressComponent>.value))
	{
		InitEnergyProgressData();
	}

	public EnergyProgressManagerSystem()
		: base((IMatcher)null)
	{
		m_Matcher = Matcher.AllOf(ComponentIndex<Game, EnergyProgressComponent>.value);
		InitEnergyProgressData();
	}

	public override void Execute()
	{
		World world = GetWorld();
		if (world.IsRunningClient() && !world.IsStandalone)
		{
			Entity[] entities = m_Context.GetEntities(m_Matcher);
			foreach (Entity entity in entities)
			{
				EnergyProgressComponent component = entity.GetComponent<EnergyProgressComponent, Game>();
				for (int j = 0; j < component.EnergyProgressInstanceList.Count; j++)
				{
					EnergyProgressBase energyProgressBase = component.EnergyProgressInstanceList[j];
					if (energyProgressBase.NetSync != EnergyProgressNetSyncType.DownSnap)
					{
						energyProgressBase.OnExecute(world);
					}
				}
				CopyNetData_Client(world, entity);
			}
			return;
		}
		Entity[] entities2 = m_Context.GetEntities(m_Matcher);
		foreach (Entity entity2 in entities2)
		{
			EnergyProgressComponent component2 = entity2.GetComponent<EnergyProgressComponent, Game>();
			for (int l = 0; l < component2.EnergyProgressInstanceList.Count; l++)
			{
				EnergyProgressBase energyProgressBase2 = component2.EnergyProgressInstanceList[l];
				if (energyProgressBase2.NetSync != EnergyProgressNetSyncType.UpwardSnap || energyProgressBase2.GetForceDownSnap())
				{
					energyProgressBase2.OnExecute(world);
				}
			}
			CopyNetData_Server(world, entity2);
		}
	}

	protected void InitEnergyProgressData()
	{
		RegisterAllEnergyProgressTypes();
	}

	protected void RegisterAllEnergyProgressTypes()
	{
		if (EnergyTypeToClass.Count > 0)
		{
			return;
		}
		Type archetypeProcessorType = typeof(EnergyProgressBase);
		foreach (Type item in from p in AppDomain.CurrentDomain.GetAssemblies().SelectMany((Assembly s) => s.GetTypes())
			where p.IsClass && p.IsPublic && !p.IsAbstract && archetypeProcessorType.IsAssignableFrom(p)
			select p)
		{
			EnergyProgressBase value = (EnergyProgressBase)GameConfigManager.TryDelayWrapLoader(item);
			if (item.GetCustomAttribute(typeof(EnergyProgressTypeAttribute)) is EnergyProgressTypeAttribute { ProgressTypeEnum: var progressTypeEnum })
			{
				EnergyTypeToClass[progressTypeEnum] = value;
			}
		}
	}

	private bool ShouldCopyNetData_Client(World world, Entity entity)
	{
		return entity.GetComponent<EnergyProgressNetAutonomousInfoComponent, Game>() != null;
	}

	private bool ShouldCopyNetData_Server(World world, Entity entity)
	{
		EnergyProgressNetRepInfoComponent component = entity.GetComponent<EnergyProgressNetRepInfoComponent, Game>();
		EnergyProgressNetInitRepInfoComponent component2 = entity.GetComponent<EnergyProgressNetInitRepInfoComponent, Game>();
		if (component != null)
		{
			return component2 != null;
		}
		return false;
	}

	private void CopyNetData_Client(World world, Entity entity)
	{
		if (!ShouldCopyNetData_Client(world, entity))
		{
			return;
		}
		EnergyProgressComponent component = entity.GetComponent<EnergyProgressComponent, Game>();
		EnergyProgressNetAutonomousInfoComponent component2 = entity.GetComponent<EnergyProgressNetAutonomousInfoComponent, Game>();
		EnergyProgressNetInitRepInfoComponent component3 = entity.GetComponent<EnergyProgressNetInitRepInfoComponent, Game>();
		if ((world.IsRunningClient() || world.IsStandalone) && component2.Version == 0)
		{
			component2.NetRepInfos = component3.NetRepInfos;
			component2.Version++;
		}
		VersionList<FEnergyProgressNetRepInfo> netRepInfos = component2.NetRepInfos;
		_repInfos_helper.Clear();
		bool flag = false;
		for (int i = 0; i < component.EnergyProgressInstanceList.Count; i++)
		{
			EnergyProgressBase energyProgressBase = component.EnergyProgressInstanceList[i];
			if (energyProgressBase.UpwardSnap)
			{
				FEnergyProgressNetRepInfo fEnergyProgressNetRepInfo = new FEnergyProgressNetRepInfo
				{
					ProgressType = energyProgressBase.EnergyProgressType,
					CurrentValue = energyProgressBase.CurrentValue.Value,
					MaxValue = energyProgressBase.GetFinalTriggerValue(),
					MinValue = energyProgressBase.MinValue,
					TriggerValue = energyProgressBase.GetFinalTriggerValue(),
					DataID = energyProgressBase.DataId,
					ProgressStateType = energyProgressBase.ProgressStateType,
					ForceDownSnapNetSync = energyProgressBase.GetForceDownSnap()
				};
				if (CheckNeedRep_Client(entity, component2, fEnergyProgressNetRepInfo))
				{
					flag = true;
					_repInfos_helper.Add(fEnergyProgressNetRepInfo);
				}
			}
		}
		if (flag)
		{
			netRepInfos.Clear();
			netRepInfos.AddRange(_repInfos_helper);
			component2.LastNetRepInfos.Clear();
			component2.LastNetRepInfos.AddRange(netRepInfos);
		}
		component3.NetRepInfos = netRepInfos;
	}

	private void CopyNetData_Server(World world, Entity entity)
	{
		if (!ShouldCopyNetData_Server(world, entity))
		{
			return;
		}
		EnergyProgressComponent component = entity.GetComponent<EnergyProgressComponent, Game>();
		EnergyProgressNetRepInfoComponent component2 = entity.GetComponent<EnergyProgressNetRepInfoComponent, Game>();
		EnergyProgressNetInitRepInfoComponent component3 = entity.GetComponent<EnergyProgressNetInitRepInfoComponent, Game>();
		if ((world.IsRunningClient() || world.IsStandalone) && component2.Version == 0)
		{
			component2.NetRepInfos = component3.NetRepInfos;
			component2.Version++;
		}
		VersionList<FEnergyProgressNetRepInfo> netRepInfos = component2.NetRepInfos;
		_repInfos_helper.Clear();
		bool flag = false;
		for (int i = 0; i < component.EnergyProgressInstanceList.Count; i++)
		{
			EnergyProgressBase energyProgressBase = component.EnergyProgressInstanceList[i];
			FEnergyProgressNetRepInfo fEnergyProgressNetRepInfo = new FEnergyProgressNetRepInfo
			{
				ProgressType = energyProgressBase.EnergyProgressType,
				CurrentValue = energyProgressBase.CurrentValue.Value,
				MaxValue = energyProgressBase.CurrentValue.MaxFloat,
				MinValue = energyProgressBase.MinValue,
				TriggerValue = energyProgressBase.GetFinalTriggerValue(),
				DataID = energyProgressBase.DataId,
				ProgressStateType = energyProgressBase.ProgressStateType,
				ForceDownSnapNetSync = energyProgressBase.GetForceDownSnap()
			};
			if (CheckNeedRep_Server(entity, component2, fEnergyProgressNetRepInfo))
			{
				flag = true;
				_repInfos_helper.Add(fEnergyProgressNetRepInfo);
			}
			if (energyProgressBase.SyncChangeValue != 0f || energyProgressBase.SyncChangeValue2 != 0f || energyProgressBase.SyncChangeValue3 != 0f)
			{
				BattleEnergyProgressNotifyKeyMsg oneObject = CommonObjectPool.Instance().GetOneObject<BattleEnergyProgressNotifyKeyMsg>();
				oneObject.FEnergyProgressNetRepInfo = new FEnergyProgressInfo
				{
					targetId = entity.ID,
					SyncChangeVal = energyProgressBase.SyncChangeValue,
					SyncChangeVal2 = energyProgressBase.SyncChangeValue2,
					SyncChangeVal3 = energyProgressBase.SyncChangeValue3,
					ProgressType = energyProgressBase.EnergyProgressType
				};
				BattleKeyInfoUtils.AddBattleKeyInfoNotify(world, oneObject);
				energyProgressBase.SyncChangeValue = 0f;
				energyProgressBase.SyncChangeValue2 = 0f;
				energyProgressBase.SyncChangeValue3 = 0f;
			}
		}
		if (flag)
		{
			netRepInfos.Clear();
			netRepInfos.AddRange(_repInfos_helper);
			component2.LastNetRepInfos.Clear();
			component2.LastNetRepInfos.AddRange(netRepInfos);
		}
		component3.NetRepInfos = netRepInfos;
	}

	private bool CheckNeedRep_Client(Entity entity, EnergyProgressNetAutonomousInfoComponent repInfoComponent, FEnergyProgressNetRepInfo repInfo)
	{
		for (int i = 0; i < repInfoComponent.LastNetRepInfos.Count; i++)
		{
			if (repInfoComponent.LastNetRepInfos.get_Item(i).ProgressType == repInfo.ProgressType)
			{
				return !repInfoComponent.LastNetRepInfos.get_Item(i).IsValueEqual(ref repInfo);
			}
		}
		return true;
	}

	private bool CheckNeedRep_Server(Entity entity, EnergyProgressNetRepInfoComponent repInfoComponent, FEnergyProgressNetRepInfo repInfo)
	{
		if (repInfo.ForceDownSnapNetSync)
		{
			return true;
		}
		for (int i = 0; i < repInfoComponent.LastNetRepInfos.Count; i++)
		{
			if (repInfoComponent.LastNetRepInfos.get_Item(i).ProgressType == repInfo.ProgressType)
			{
				return !repInfoComponent.LastNetRepInfos.get_Item(i).IsValueEqual(ref repInfo);
			}
		}
		return true;
	}
}
