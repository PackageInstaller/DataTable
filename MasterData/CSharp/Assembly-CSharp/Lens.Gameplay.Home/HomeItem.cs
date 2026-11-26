using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Home;

[ExecuteInEditMode]
public class HomeItem : MonoBehaviour
{
	public GameObject resGo;

	public HomeConfig.HomePrefabEditorListItem itemData;

	public List<BoxCollider> colliderList = new List<BoxCollider>();

	public void RefreshItemData(HomeConfig.HomePrefabEditorListItem item)
	{
		itemData = item;
		if (!resGo)
		{
			resGo = Object.Instantiate(item.objRes, transform, worldPositionStays: true);
			resGo.transform.localEulerAngles = Vector3.zero;
		}
		transform.localPosition = new Vector3(item.objOffset.x, 0f, item.objOffset.y);
		RefreshCollider();
	}

	private void OnDrawGizmos()
	{
		DrawLayer();
	}

	private void DrawLayer()
	{
		Vector3 localPosition = transform.localPosition;
		itemData.objOffset = new Vector2(localPosition.x, localPosition.z);
		int num = (int)itemData.size.x;
		int num2 = (int)itemData.size.y;
		Vector3 vector = -new Vector3((float)(num / 2) + ((num % 2 == 0) ? 0f : 0.5f), 0f, (float)(num2 / 2) + ((num2 % 2 == 0) ? 0f : 0.5f));
		int num3 = (int)itemData.petAreaSize.x;
		int num4 = (int)itemData.petAreaSize.y;
		int num5 = (int)itemData.petPos.x;
		int num6 = (int)itemData.petPos.y;
		int petRot = itemData.petRot;
		Gizmos.color = Color.cyan;
		for (int i = 0; i < num2; i++)
		{
			for (int j = 0; j < num; j++)
			{
				Gizmos.DrawCube(new Vector3((float)j + 0.5f, 0f, (float)i + 0.5f) + vector, new Vector3(0.98f, 0.01f, 0.98f));
			}
		}
		Gizmos.color = Color.green;
		for (int k = 0; k < num4; k++)
		{
			for (int l = 0; l < num3; l++)
			{
				Gizmos.DrawCube(new Vector3((float)l + 0.5f + (float)num5, 0.02f, (float)k + 0.5f + (float)num6) + vector, new Vector3(0.9f, 0.02f, 0.9f));
			}
		}
		Vector3 vector2 = new Vector3((float)num5 + (float)num3 / 2f, 0f, (float)num6 + (float)num4 / 2f) + vector;
		Gizmos.color = Color.blue;
		Gizmos.DrawSphere(vector2, 0.2f);
		Gizmos.DrawSphere(vector2 + Quaternion.Euler(0f, petRot, 0f) * Vector3.forward * 0.3f, 0.1f);
		Gizmos.color = Color.white;
		Gizmos.DrawCube(transform.localPosition + itemData.objNameOffset, new Vector3(0.5f, 0.064f, 0.002f));
		Gizmos.color = Color.red;
		Gizmos.DrawRay(new Vector3(itemData.skillWorkTarget.x, 0f, itemData.skillWorkTarget.y), Vector3.up * 5f);
		Gizmos.color = Color.yellow;
		Gizmos.DrawRay(new Vector3(itemData.skillWorkTarget.x, 0f, itemData.skillWorkTarget.y) + Vector3.up * 0.25f, Quaternion.Euler(0f, itemData.skillWorkRot, 0f) * Vector3.forward * 3f);
		Gizmos.DrawRay(new Vector3(itemData.skillWorkTarget.x, 0f, itemData.skillWorkTarget.y) + Vector3.up * 0.5f, Quaternion.Euler(0f, itemData.skillWorkRot, 0f) * Vector3.forward * 3f);
		Gizmos.DrawRay(new Vector3(itemData.skillWorkTarget.x, 0f, itemData.skillWorkTarget.y) + Vector3.up * 0.75f, Quaternion.Euler(0f, itemData.skillWorkRot, 0f) * Vector3.forward * 3f);
	}

	public void RefreshCollider()
	{
		if (itemData.colliderList.Count == 0)
		{
			Vector3 meshSize = GetMeshSize(resGo, out var center);
			itemData.colliderList.Add(new HomeConfig.ColliderData
			{
				offset = center,
				size = meshSize
			});
		}
		int num = colliderList.Count - itemData.colliderList.Count;
		if (num > 0)
		{
			for (int num2 = num; num2 > 0; num2--)
			{
				BoxCollider boxCollider = colliderList.get_Item(colliderList.Count - 1);
				colliderList.RemoveAt(colliderList.Count - 1);
				Object.DestroyImmediate(boxCollider.gameObject);
			}
		}
		else if (num < 0)
		{
			for (int i = num; i < 0; i++)
			{
				GameObject gameObject = new GameObject("[home_childCollider]");
				gameObject.transform.SetParent(transform);
				gameObject.transform.localPosition = Vector3.zero;
				BoxCollider item = gameObject.AddComponent<BoxCollider>();
				colliderList.Add(item);
			}
		}
		for (int j = 0; j < itemData.colliderList.Count; j++)
		{
			HomeConfig.ColliderData colliderData = itemData.colliderList.get_Item(j);
			colliderList.get_Item(j).size = colliderData.size;
			colliderList.get_Item(j).center = colliderData.offset;
		}
	}

	[ContextMenu("Refresh")]
	public void AutoAlign()
	{
		AutoAlignCollider();
	}

	public void AutoAlignCollider()
	{
		if (itemData.colliderList.Count == 0)
		{
			Vector3 meshSize = GetMeshSize(resGo, out var center);
			itemData.colliderList.Add(new HomeConfig.ColliderData
			{
				offset = center,
				size = meshSize
			});
		}
		if (colliderList.Count == 1)
		{
			Vector3 meshSize2 = GetMeshSize(resGo, out var center2);
			itemData.colliderList.get_Item(0).offset = center2;
			itemData.colliderList.get_Item(0).size = meshSize2;
			BoxCollider boxCollider = colliderList.get_Item(0);
			boxCollider.center = center2;
			boxCollider.size = meshSize2;
		}
	}

	public Vector3 GetMeshSize(GameObject go, out Vector3 center)
	{
		return HomeItemMeshBoundsUtil.CalculateMeshSize(transform, go, out center);
	}
}
