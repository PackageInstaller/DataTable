using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Tools;

public class TransformHelper : MonoBehaviour
{
	public void ResetTransform()
	{
		Dictionary<Transform, Matrix4x4> dictionary = new Dictionary<Transform, Matrix4x4>();
		for (int i = 0; i < transform.childCount; i++)
		{
			Transform child = transform.GetChild(i);
			dictionary.Add(child, child.localToWorldMatrix);
		}
		transform.localPosition = Vector3.zero;
		transform.localRotation = Quaternion.identity;
		transform.localScale = Vector3.one;
		for (int j = 0; j < transform.childCount; j++)
		{
			Transform child2 = transform.GetChild(j);
			Matrix4x4 matrix4x = dictionary.get_Item(child2);
			child2.localScale = Vector3.one;
			child2.rotation = matrix4x.rotation;
			child2.localPosition = new Vector3(matrix4x.m03, matrix4x.m13, matrix4x.m23);
		}
	}
}
