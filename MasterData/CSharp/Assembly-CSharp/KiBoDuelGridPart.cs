using System;
using System.Collections.Generic;
using Lens.Framework;
using UnityEngine;

[Serializable]
public class KiBoDuelGridPart
{
	public GameObject prefab;

	public bool rotate;

	public Vector2 size;

	[Range(0f, 1f)]
	public float scaleFactor = 1f;

	[SerializeField]
	[HideInInspector]
	public List<GameObject> instances;

	[SerializeField]
	[HideInInspector]
	public bool isLength;

	public void Init(Transform parent, bool inIsLength)
	{
		if (!(prefab == null))
		{
			isLength = inIsLength;
			instances.Clear();
			for (int i = 0; i < 2; i++)
			{
				GameObject result = AzurAssets.Instantiate(prefab, isAsync: false, parent).Result;
				result.transform.localRotation = Quaternion.Euler(0f, rotate ? 90 : 0, 0f);
				instances.Add(result);
			}
		}
	}

	public void UpdateSize(float x, float y, Vector2 cornerSize, bool[] enabled)
	{
		if (prefab == null)
		{
			return;
		}
		if (size.x == 0f)
		{
			size.x = 10f;
		}
		if (size.y == 0f)
		{
			size.y = 2f;
		}
		float b;
		float b2;
		if (isLength)
		{
			b = (x - cornerSize.x) / size.x;
			b2 = cornerSize.y / size.y;
		}
		else
		{
			b = (y - cornerSize.y) / size.x;
			b2 = cornerSize.x / size.y;
		}
		b = Mathf.Lerp(1f, b, scaleFactor);
		b2 = Mathf.Lerp(1f, b2, scaleFactor);
		foreach (GameObject instance in instances)
		{
			instance.transform.localRotation = Quaternion.Euler(0f, (!rotate) ? 90 : 0, 0f);
		}
		if (isLength)
		{
			for (int i = 0; i < 2; i++)
			{
				if (enabled[i])
				{
					instances.get_Item(i).SetActive(value: true);
					Transform transform = instances.get_Item(i).transform;
					transform.localPosition = new Vector3(0f, 0f, (float)((i == 0) ? 1 : (-1)) * (y / 2f));
					transform.localScale = new Vector3(rotate ? b : b2, 1f, rotate ? b2 : b);
				}
				else
				{
					instances.get_Item(i).SetActive(value: false);
				}
			}
			return;
		}
		for (int j = 0; j < 2; j++)
		{
			if (enabled[j])
			{
				instances.get_Item(j).SetActive(value: true);
				Transform transform2 = instances.get_Item(j).transform;
				transform2.localPosition = new Vector3((float)((j == 0) ? 1 : (-1)) * (x / 2f), 0f, 0f);
				transform2.localScale = new Vector3(rotate ? b2 : b, 1f, rotate ? b : b2);
			}
			else
			{
				instances.get_Item(j).SetActive(value: false);
			}
		}
	}
}
