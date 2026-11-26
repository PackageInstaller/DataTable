using System;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Azur.Gameplay.WorldGraph;

public interface IAzurSubBehaviourTree
{
	Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework.Graph InstanceGraph(IGraphAssignable assignable, Component agent);

	bool TryInstanceGraphAsync(IGraphAssignable assignable, Component agent, Action callback);
}
