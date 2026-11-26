using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Serialization.FullSerializer;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework.Internal;

public struct GraphLoadData
{
	public GraphSource source;

	public string json;

	public List<Object> references;

	public Component agent;

	public IBlackboard parentBlackboard;

	public bool preInitializeSubGraphs;

	public int configId;

	public string jsonKey;

	public fsData templateFsData;
}
