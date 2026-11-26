using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Managers.WorldScene;

public class RawMeshData
{
	public List<Vector3> positions = new List<Vector3>();

	public List<Vector3> normals = new List<Vector3>();

	public List<Vector4> tangents = new List<Vector4>();

	public List<Color> colors = new List<Color>();

	public List<Vector2> uv1 = new List<Vector2>();

	public List<Vector2> uv2 = new List<Vector2>();

	public List<RawSubmeshData> rawSubmeshDatas = new List<RawSubmeshData>();
}
