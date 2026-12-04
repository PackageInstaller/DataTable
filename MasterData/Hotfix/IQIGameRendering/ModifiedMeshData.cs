using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class ModifiedMeshData : ScriptableObject
{
	public List<Vector3> normals;

	public List<Color> colors;

	public int NormalCount => normals?.Count ?? 0;

	public int ColorCount => colors?.Count ?? 0;

	public void SaveColors(IEnumerable<Color> colors)
	{
		this.colors = colors.ToList();
	}

	public void SaveNormals(IEnumerable<Vector3> normals)
	{
		this.normals = normals.ToList();
	}

	public Color Normal2Color(int index)
	{
		if (index >= NormalCount)
		{
			return default;
		}
		return new Color(normals.get_Item(index).x, normals.get_Item(index).y, normals.get_Item(index).z);
	}

	public float ColorAlpha(int index)
	{
		if (index >= ColorCount)
		{
			return 1f;
		}
		return colors.get_Item(index).a;
	}
}
