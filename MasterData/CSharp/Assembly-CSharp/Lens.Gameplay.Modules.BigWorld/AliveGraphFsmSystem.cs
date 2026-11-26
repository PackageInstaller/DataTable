using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Gameplay.Utility;
using Lens.Framework;
using Lens.Framework.Extension;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.StateMachines;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class AliveGraphFsmSystem : IClass, ISystem, IUpdate, ITransmit, IDeading
{
	private EntityHandle m_entity;

	private AliveData m_data;

	private GameObject m_gameObject;

	private List<FSMOwner> m_fsmOwners = new List<FSMOwner>();

	private bool isInitActive;

	private bool m_isPause;

	private Dictionary<long, GraphStoreData> pathDic = new Dictionary<long, GraphStoreData>();

	private List<long> pathMarkList = new List<long>();

	public string className { get; set; } = "AliveGraphFsmSystem";

	public bool isUpdateFrameAble { get; } = true;

	public bool staticBeforeUpdateCondition => false;

	public bool staticLateUpdateCondition => false;

	public uint objIndex { get; set; }

	public int version { get; set; }

	async UniTask ISystem.Initialize(EntityHandle entity)
	{
		m_entity = entity;
		m_data = m_entity.GetEntity<AliveEntity>().data;
		m_gameObject = m_entity.GetEntity<AliveEntity>().transform.gameObject;
		LoadFSM();
	}

	public void OnBeforeUpdate()
	{
	}

	void IUpdate.OnUpdateDeltaTime(float deltaTime)
	{
		if (m_isPause)
		{
			return;
		}
		using (new ProfilerScopeName("AliveFsmSystem::OnUpdate"))
		{
			for (int i = 0; i < m_fsmOwners.Count; i++)
			{
				if (m_fsmOwners.get_Item(i).isRunning)
				{
					m_fsmOwners.get_Item(i).UpdateBehaviour(deltaTime);
				}
			}
		}
	}

	void IUpdate.OnLateUpdate()
	{
	}

	void ITransmit.OnTransmit(ETransmitType type, ITransmitArgs args)
	{
		switch (type)
		{
		case ETransmitType.SetAliveFsmInitActive:
			isInitActive = true;
			{
				foreach (FSMOwner fsmOwner in m_fsmOwners)
				{
					fsmOwner.StartGraph();
				}
				break;
			}
		case ETransmitType.StartAliveFsm:
			m_entity.entity.Invoke((float d) =>
			{
				foreach (FSMOwner fsmOwner2 in m_fsmOwners)
				{
					fsmOwner2.RestartBehaviour();
					fsmOwner2.StartGraph();
				}
			}, 0f);
			break;
		case ETransmitType.ShutdownAliveFsm:
		{
			foreach (FSMOwner fsmOwner3 in m_fsmOwners)
			{
				fsmOwner3.StopBehaviour();
				fsmOwner3.StopGraph();
			}
			break;
		}
		case ETransmitType.Pause:
			m_isPause = true;
			break;
		case ETransmitType.Resume:
			m_isPause = false;
			break;
		}
	}

	void IClass.OnReset()
	{
		foreach (long pathMark in pathMarkList)
		{
			GraphManager.UnmarkReference(pathMark, m_entity.entity.data.entityId);
		}
		pathMarkList.Clear();
		foreach (FSMOwner fsmOwner in m_fsmOwners)
		{
			fsmOwner.StopBehaviour();
			fsmOwner.StopGraph();
			ExternalManager.Destroy(fsmOwner);
		}
		m_fsmOwners.Clear();
		m_entity.GetEntity<AliveEntity>().fsm = null;
		m_isPause = false;
		isInitActive = false;
	}

	private void LoadFSM()
	{
		m_entity.GetEntity<AliveEntity>().fsm = null;
		IGetFsmPath getFsmPath = m_data as IGetFsmPath;
		string path = getFsmPath.GetFsmPath();
		int hashCode = path.GetHashCode();
		pathMarkList.Add(hashCode);
		GraphManager.StoreOne(m_entity, hashCode, path, () =>
		{
			FSM graph = GraphManager.Get(path) as FSM;
			GraphOwner graphOwner = AttachGraph(graph);
			m_entity.GetEntity<AliveEntity>().fsm = graphOwner as FSMOwner;
			graphOwner.entityHandle = m_entity;
		}, ExternalManager.ELoadMode.Sync);
	}

	public GraphOwner AttachGraph(Graph graph)
	{
		if (graph is FSM)
		{
			FSMOwner orAddComponent = m_gameObject.GetOrAddComponent<FSMOwner>();
			orAddComponent.updateMode = Graph.UpdateMode.Manual;
			orAddComponent.graph = graph;
			orAddComponent.entityHandle = m_entity;
			orAddComponent.firstActivation = GraphOwner.FirstActivation.Async;
			orAddComponent.disableAction = GraphOwner.DisableAction.PauseBehaviour;
			orAddComponent.Initialize();
			if (isInitActive)
			{
				orAddComponent.StartGraph();
			}
			m_fsmOwners.Add(orAddComponent);
			return orAddComponent;
		}
		return null;
	}

	public void OnDeading()
	{
	}
}
