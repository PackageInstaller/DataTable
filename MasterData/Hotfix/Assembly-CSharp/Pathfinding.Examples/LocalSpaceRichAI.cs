using UnityEngine;

namespace Pathfinding.Examples;

[HelpURL("http://arongranberg.com/astar/docs/class_pathfinding_1_1_examples_1_1_local_space_rich_a_i.php")]
public class LocalSpaceRichAI : RichAI
{
	public LocalSpaceGraph graph;

	private void RefreshTransform()
	{
		graph.Refresh();
		richPath.transform = graph.transformation;
		movementPlane = graph.transformation;
	}

	protected override void Start()
	{
		RefreshTransform();
		base.Start();
	}

	public override void UpdatePath()
	{
		RefreshTransform();
		CancelCurrentPathRequest();
		waitingForPathCalc = true;
		lastRepath = Time.time;
		seeker.StartPath(graph.transformation.InverseTransform(tr.position), graph.transformation.InverseTransform(target.position));
	}

	protected override void Update()
	{
		RefreshTransform();
		base.Update();
	}
}
