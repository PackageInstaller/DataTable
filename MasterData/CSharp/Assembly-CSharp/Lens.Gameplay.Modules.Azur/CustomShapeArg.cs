using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur;

public struct CustomShapeArg
{
	public WorldAreaUnitTypeDefine shapeType;

	public Vector3 center;

	public float height;

	public List<Vector3> vertices;
}
