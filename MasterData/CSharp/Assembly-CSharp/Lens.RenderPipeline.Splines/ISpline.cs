using System.Collections.Generic;
using UnityEngine;

namespace Lens.RenderPipeline.Splines;

public interface ISpline
{
	Vector3 GetPoint(Spline data, float f);

	Vector3 GetTanIn(Spline data, float f);

	Vector3 GetTanout(Spline data, float f);

	List<BakeNode> Bake(List<Node> nodes, int divCount, bool close);
}
