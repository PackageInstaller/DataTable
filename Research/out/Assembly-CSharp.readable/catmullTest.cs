using BlackJack.ProjectU.Common;
using UnityEngine;

public class catmullTest : MonoBehaviour
{
	public Transform[] trms;

	private const int segmentCount = 100;

	public Vector3 mvRatio = new Vector3(10f, 15f, 20f);

	private void Start()
	{
	}

	private void Update()
	{
	}

	private void OnDrawGizmos()
	{
		Vector3[] array = null;
		if (trms != null && trms.Length >= 2)
		{
			array = new Vector3[trms.Length];
			int num = 0;
			Transform[] array2 = trms;
			foreach (Transform transform in array2)
			{
				array[num] = transform.position;
				num++;
			}
		}
		if (array != null && array.Length >= 2)
		{
			Gizmos.color = Color.green;
			for (int j = 0; j < 100; j++)
			{
				Vector3 vector = CatmullRom._0024tQb(array, (float)j / 100f);
				Vector3 to = CatmullRom._0024tQb(array, (float)(j + 1) / 100f);
				Gizmos.DrawLine(vector, to);
			}
		}
	}
}
