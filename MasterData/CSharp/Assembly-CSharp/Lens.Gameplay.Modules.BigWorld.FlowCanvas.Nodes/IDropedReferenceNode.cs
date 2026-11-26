using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.FlowCanvas.Nodes;

public interface IDropedReferenceNode : IGraphElement
{
	void SetTarget(Object target);
}
