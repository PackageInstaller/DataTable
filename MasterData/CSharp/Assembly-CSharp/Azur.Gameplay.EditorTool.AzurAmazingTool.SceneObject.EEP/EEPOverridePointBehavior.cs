using UnityEngine;

namespace Azur.Gameplay.EditorTool.AzurAmazingTool.SceneObject.EEP;

public class EEPOverridePointBehavior : MonoBehaviour
{
	private const string CubeObjectName = "EEPOverridePointCube";

	public void SetCubeVisible(bool isVisible)
	{
		Transform transform = base.transform.Find("EEPOverridePointCube");
		if (!isVisible)
		{
			if (transform != null)
			{
				Object.DestroyImmediate(transform.gameObject);
			}
		}
		else if (!(transform != null))
		{
			GameObject gameObject = GameObject.CreatePrimitive(PrimitiveType.Cube);
			gameObject.name = "EEPOverridePointCube";
			gameObject.hideFlags = HideFlags.HideAndDontSave;
			gameObject.transform.SetParent(base.transform, worldPositionStays: false);
			gameObject.transform.localRotation = Quaternion.identity;
			float num = 3f;
			gameObject.transform.localScale = Vector3.one * num;
			gameObject.transform.localPosition = Vector3.up * (num * 0.5f);
			Collider component = gameObject.GetComponent<Collider>();
			if (component != null)
			{
				Object.DestroyImmediate(component);
			}
			MeshRenderer component2 = gameObject.GetComponent<MeshRenderer>();
			if (component2 != null)
			{
				MaterialPropertyBlock materialPropertyBlock = new MaterialPropertyBlock();
				Color value = new Color(1f, 206f / 255f, 250f / 255f);
				materialPropertyBlock.SetColor("_Color", value);
				materialPropertyBlock.SetColor("_BaseColor", value);
				component2.SetPropertyBlock(materialPropertyBlock);
			}
		}
	}
}
