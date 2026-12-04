using NodeCanvas.Framework;
using UnityEngine;

namespace FlowCanvas.Nodes;

public interface IDropedReferenceNode : IGraphElement
{
	void SetTarget(Object target);
}
