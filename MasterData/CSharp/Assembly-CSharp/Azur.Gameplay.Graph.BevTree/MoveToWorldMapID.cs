using System.Collections.Generic;
using Azur.Gameplay.Table;
using Azur.Gameplay.Units.World;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Azur.Gameplay.Graph.BevTree;

[Category("World/Common")]
[Name("移动到worldMapId", 0)]
[Description("使用NewNavMeshAgent进行移动")]
public class MoveToWorldMapID : ActionTask
{
	[Name("目标world_map_id", 0)]
	public BBParameter<int> tarId;

	[Name("交互类型", 0)]
	public BBParameter<int> interactType;

	[Name("默认距离", 0)]
	public BBParameter<float> fallbackInteractRange = 1f;

	public List<InteractRangeByTypeEntry> interactRangeByType = new List<InteractRangeByTypeEntry>();

	private Vector3 m_lastPos;

	private Vector3 targetPos;

	private bool pathing;

	private float navFailed;

	private bool waitingAreaLoad;

	protected override void OnExecute()
	{
		if (!PathFinder.IsAreaLoaded())
		{
			waitingAreaLoad = true;
		}
		else
		{
			StartNav();
		}
	}

	private void StartNav()
	{
		TDWorldmap data = TDWorldmapTable.GetData(tarId.value, AzurWorld.Instance.CurWorldId);
		if (data == null)
		{
			EndAction(success: false);
			return;
		}
		if (TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(data.spawnerId) == null)
		{
			EndAction(success: false);
			return;
		}
		WorldUnit worldMapUnit = AzurWorld.WorldMapMgr.GetWorldMapUnit(tarId.value);
		if (worldMapUnit == null)
		{
			EndAction(success: false);
			return;
		}
		pathing = true;
		navFailed = 0f;
		m_lastPos = entity.entity.transform.position;
		targetPos = worldMapUnit.BornPos;
		AliveData obj = entity.entity.data as AliveData;
		if (obj.characterControlProperty.navmeshAgent.InPathing)
		{
			entity.entity.Transmit(ETransmitType.CastInput, null);
		}
		obj.controlProperty.SetMovementDirectionType(EMovementDirectionType.NavAgent);
		using SetAIDestinationArgs setAIDestinationArgs = ClassManager.Get<SetAIDestinationArgs>();
		setAIDestinationArgs.destination = targetPos;
		setAIDestinationArgs.arriveCallback = OnArrival;
		setAIDestinationArgs.failCallback = OnNavFail;
		setAIDestinationArgs.stuckCallback = OnNavFail;
		entity.entity.Transmit(ETransmitType.SetAIDestination, setAIDestinationArgs);
	}

	private void OnArrival()
	{
		if (navFailed == 0f)
		{
			m_lastPos = Vector3.zero;
			EndAction(success: true);
		}
	}

	private void OnNavFail()
	{
		if (pathing)
		{
			navFailed = TimeManager.globalTime;
			return;
		}
		m_lastPos = Vector3.zero;
		EndAction(success: true);
	}

	protected override void OnUpdate()
	{
		if (navFailed != 0f)
		{
			if (TimeManager.globalTime - navFailed >= 5f)
			{
				entity.GetEntity<AliveEntity>().SafeSetPosition(targetPos);
				navFailed = 0f;
				m_lastPos = Vector3.zero;
				EndAction(success: true);
			}
			return;
		}
		if (waitingAreaLoad)
		{
			if (PathFinder.IsAreaLoaded())
			{
				StartNav();
				waitingAreaLoad = false;
			}
			return;
		}
		AliveData aliveData = entity.entity.data as AliveData;
		if ((!(aliveData?.characterControlProperty.navmeshAgent?.InPathing)) ?? false)
		{
			aliveData.controlProperty.SetMovementDirectionType(EMovementDirectionType.NavAgent);
			using SetAIDestinationArgs setAIDestinationArgs = ClassManager.Get<SetAIDestinationArgs>();
			setAIDestinationArgs.destination = targetPos;
			setAIDestinationArgs.arriveCallback = OnArrival;
			setAIDestinationArgs.failCallback = OnNavFail;
			setAIDestinationArgs.stuckCallback = OnNavFail;
			entity.entity.Transmit(ETransmitType.SetAIDestination, setAIDestinationArgs);
			return;
		}
		if (Vector3.Distance(targetPos, m_lastPos) <= GetInteractRange(interactType.value))
		{
			entity.entity.Transmit(ETransmitType.CastInput, null);
			EndAction(success: true);
		}
		else
		{
			m_lastPos = entity.entity.transform.position;
		}
	}

	private float GetInteractRange(int type)
	{
		if (interactRangeByType != null)
		{
			for (int i = 0; i < interactRangeByType.Count; i++)
			{
				InteractRangeByTypeEntry interactRangeByTypeEntry = interactRangeByType.get_Item(i);
				if (interactRangeByTypeEntry.type == type)
				{
					return interactRangeByTypeEntry.range;
				}
			}
		}
		return fallbackInteractRange.value;
	}

	protected override void OnStop()
	{
		waitingAreaLoad = false;
		pathing = false;
		navFailed = 0f;
		targetPos = Vector3.zero;
		m_lastPos = Vector3.zero;
		entity.entity.Transmit(ETransmitType.CastInput, null);
	}
}
