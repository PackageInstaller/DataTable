using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework.Internal;

namespace Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

public interface IGraphAssignable : IGraphElement
{
	Graph subGraph { get; set; }

	Graph currentInstance { get; set; }

	Dictionary<Graph, Graph> instances { get; set; }

	BBParameter subGraphParameter { get; }

	List<BBMappingParameter> variablesMap { get; set; }
}
public interface IGraphAssignable<T> : IGraphAssignable, IGraphElement where T : Graph
{
	new T subGraph { get; set; }

	new T currentInstance { get; set; }
}
