using System;
using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.WorldGraph;

public interface IAzurGraph : IClass
{
	void ReleaseGraph();

	bool GetGraph(out Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework.Graph graph);

	void LoadGraphAsync(Action<Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework.Graph> callback);

	void SetId(int id);
}
