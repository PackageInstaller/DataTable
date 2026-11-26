using System.Collections.Generic;
using System.Text;
using Lens.Gameplay.Tools;
using Lens.Gameplay.World.Tools;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class KiBoFieldMono : MonoBehaviour
{
	public Transform areaPad;

	[SerializeField]
	public List<Vector3> verticesList = new List<Vector3>();

	public void SetAreaPadScale(Vector3 scale)
	{
		areaPad.localScale = scale;
	}

	public void LoadVertices(WorldPosPathCsv data)
	{
		verticesList.Clear();
		MeshFilter component = areaPad.gameObject.GetComponent<MeshFilter>();
		Vector3[] array = new Vector3[4];
		if (component != null)
		{
			Vector3[] vertices = component.sharedMesh.vertices;
			if (vertices.Length == 4)
			{
				StringBuilder stringBuilder = new StringBuilder();
				for (int i = 0; i < 4; i++)
				{
					array[i] = areaPad.TransformPoint(vertices[i]);
					if (stringBuilder.Length > 0)
					{
						stringBuilder.Append('|');
					}
					Vector3 v = new Vector3(array[i].x - areaPad.position.x, array[i].y - areaPad.position.y, array[i].z - areaPad.position.z);
					stringBuilder.Append(v.ToDot3String('#'));
				}
				data.vertices = stringBuilder.ToString();
			}
			MeshRenderer component2 = areaPad.gameObject.GetComponent<MeshRenderer>();
			if (component2 != null)
			{
				component2.enabled = false;
			}
		}
		verticesList.AddRange(array);
	}
}
