using System.Collections.Generic;
using UnityEngine;

namespace Azur.Gameplay.WorldPlayable.FillingCube;

public class FillingCubeSubObjectControl : MonoBehaviour
{
	[SerializeField]
	private GameObject voxelTemplate;

	[SerializeField]
	private Transform contentParent;

	[SerializeField]
	private float gapDistance = 0.9f;

	private void Start()
	{
		if (contentParent != null)
		{
			for (int num = contentParent.childCount - 1; num >= 1; num--)
			{
				contentParent.GetChild(num).gameObject.SetActive(value: false);
			}
		}
	}

	public void InitVoxels(List<Vector3Int> indicies, Vector3Int pivot)
	{
		Transform parent = ((contentParent != null) ? contentParent : transform);
		int num = 1;
		for (int i = 0; i < indicies.Count; i++)
		{
			if (!(indicies.get_Item(i) == pivot))
			{
				Vector3 vector = new Vector3(indicies.get_Item(i).x - pivot.x, indicies.get_Item(i).y - pivot.y, indicies.get_Item(i).z - pivot.z);
				GameObject gameObject;
				if (num < contentParent.childCount)
				{
					gameObject = contentParent.GetChild(num).gameObject;
					num++;
				}
				else
				{
					gameObject = Object.Instantiate(voxelTemplate, parent);
				}
				gameObject.transform.localPosition = gapDistance * vector;
				gameObject.SetActive(value: true);
			}
		}
	}

	[ContextMenu("TestInit")]
	public void TestInit()
	{
		List<Vector3Int> indicies = new List<Vector3Int>
		{
			new Vector3Int(0, 0, 0),
			new Vector3Int(1, 0, 0),
			new Vector3Int(2, 0, 0),
			new Vector3Int(2, 1, 0)
		};
		Vector3Int pivot = new Vector3Int(1, 0, 0);
		InitVoxels(indicies, pivot);
	}
}
