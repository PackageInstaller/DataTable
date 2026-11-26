using System;
using Lens.Gameplay.Modules.BigWorld.CanvasCore;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.NodeCanvas.BehaviourTrees;

[GraphInfo(packageName = "NodeCanvas", docsURL = "https://nodecanvas.paradoxnotion.com/documentation/", resourcesURL = "https://nodecanvas.paradoxnotion.com/downloads/", forumsURL = "https://nodecanvas.paradoxnotion.com/forums-page/")]
[CreateAssetMenu(menuName = "ParadoxNotion/NodeCanvas/Behaviour Tree Asset")]
public class BehaviourTree : Graph
{
	[Serializable]
	private class DerivedSerializationData
	{
		public bool repeat;

		public float updateInterval;
	}

	[NonSerialized]
	public bool repeat = true;

	[NonSerialized]
	public float updateInterval;

	private float intervalCounter;

	private Status _rootStatus = Status.Resting;

	public int AIId;

	public Status rootStatus
	{
		get
		{
			return _rootStatus;
		}
		private set
		{
			if (_rootStatus != value)
			{
				_rootStatus = value;
				if (onRootStatusChanged != null)
				{
					onRootStatusChanged(this, value);
				}
			}
		}
	}

	public override Type baseNodeType => typeof(BTNode);

	public override bool requiresAgent => true;

	public override bool requiresPrimeNode => true;

	public override bool isTree => true;

	public override bool allowBlackboardOverrides => true;

	public sealed override bool canAcceptVariableDrops => true;

	public override PlanarDirection flowDirection => PlanarDirection.Vertical;

	public static event Action<BehaviourTree, Status> onRootStatusChanged;

	public override object OnDerivedDataSerialization()
	{
		return new DerivedSerializationData
		{
			repeat = repeat,
			updateInterval = updateInterval
		};
	}

	public override void OnDerivedDataDeserialization(object data)
	{
		if (data is DerivedSerializationData)
		{
			repeat = ((DerivedSerializationData)data).repeat;
			updateInterval = ((DerivedSerializationData)data).updateInterval;
		}
	}

	protected override void OnGraphStarted()
	{
		intervalCounter = updateInterval;
		rootStatus = primeNode.status;
	}

	protected override void OnReturnToPool()
	{
		intervalCounter = 0f;
		_rootStatus = Status.Resting;
		repeat = true;
		updateInterval = 0f;
		AIId = 0;
		base.OnReturnToPool();
	}

	protected override void OnGraphUpdate()
	{
		if ((entity?.entity is MonsterEntity || entity?.entity is KiBoEntity || entity?.entity is KiBoBossEntity || entity?.entity is KiBoAIFriendEntity) && !Macro.BATTLE_GLOBAL_AI_ENABLED)
		{
			return;
		}
		if (intervalCounter >= updateInterval)
		{
			intervalCounter = 0f;
			if (Tick(agent, blackboard) != Status.Running && !repeat)
			{
				Stop(rootStatus == Status.Success);
			}
		}
		if (updateInterval > 0f)
		{
			intervalCounter += Time.deltaTime;
		}
	}

	private Status Tick(Component agent, IBlackboard blackboard)
	{
		if (rootStatus != Status.Running)
		{
			primeNode.Reset();
		}
		return rootStatus = primeNode.Execute(agent, blackboard);
	}
}
