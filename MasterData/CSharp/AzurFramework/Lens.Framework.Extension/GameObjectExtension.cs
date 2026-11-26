using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Rendering.Azur;
using UnityEngine.SceneManagement;

namespace Lens.Framework.Extension;

public static class GameObjectExtension
{
	private static List<Component> m_ComponentCache = new List<Component>();

	private static List<GameObject> _gameObjects = new List<GameObject>(32);

	public static T GetComponentOrAdd<T>(this GameObject obj) where T : Component
	{
		T val = obj.GetComponent<T>();
		if (val == null)
		{
			val = obj.AddComponent<T>();
		}
		return val;
	}

	public static void RemoveComponentIfExists<T>(this GameObject obj) where T : Component
	{
		T component = obj.GetComponent<T>();
		if (component != null)
		{
			UnityEngine.Object.Destroy(component);
		}
	}

	public static void SetLayerRecursive(this GameObject o, int layer)
	{
		SetLayerInternal(o.transform, layer);
	}

	public static Component GetComponentNoAlloc(this GameObject @this, Type componentType)
	{
		@this.GetComponents(componentType, m_ComponentCache);
		Component result = ((m_ComponentCache.Count > 0) ? m_ComponentCache.get_Item(0) : null);
		m_ComponentCache.Clear();
		return result;
	}

	public static T GetComponentNoAlloc<T>(this GameObject @this) where T : Component
	{
		@this.GetComponents(typeof(T), m_ComponentCache);
		Component obj = ((m_ComponentCache.Count > 0) ? m_ComponentCache.get_Item(0) : null);
		m_ComponentCache.Clear();
		return obj as T;
	}

	public static Component PickComponent(this GameObject go, Type type, bool isCreate = true)
	{
		go.TryGetComponent(type, out var component);
		if (!component & isCreate)
		{
			return go.AddComponent(type);
		}
		return component;
	}

	public static void ActiveTrans(this Transform trans, bool isActive)
	{
		trans.gameObject.ActiveTrans(isActive);
	}

	public static void ActiveTrans(this GameObject go, bool isActive)
	{
		if (go != null && go.activeSelf != isActive)
		{
			go.SetActive(isActive);
		}
	}

	public static void SetLayerWithChildren(this GameObject go, int layer)
	{
		Transform[] componentsInChildren = go.GetComponentsInChildren<Transform>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].gameObject.layer = layer;
		}
	}

	public static T GetOrAddComponent<T>(this GameObject gameObject) where T : Component
	{
		if (!gameObject.TryGetComponent<T>(out var component))
		{
			return gameObject.AddComponent<T>();
		}
		return component;
	}

	public static T GetOrAddComponent<T>(this Transform trans) where T : Component
	{
		return trans.gameObject.GetOrAddComponent<T>();
	}

	public static T GetOrAddComponentInChildren<T>(this Transform trans, bool includeInactive = true) where T : Component
	{
		return trans.gameObject.GetOrAddComponentInChildren<T>(includeInactive);
	}

	public static T GetOrAddComponentInChildren<T>(this GameObject gameObject, bool includeInactive = true) where T : Component
	{
		T val = gameObject.GetComponentInChildren<T>(includeInactive);
		if (val == null)
		{
			val = gameObject.AddComponent<T>();
		}
		return val;
	}

	public static T TryGetComponent<T>(this GameObject gameObject) where T : Component
	{
		if (!gameObject.TryGetComponent<T>(out var component))
		{
			return null;
		}
		return component;
	}

	public static Component TryGetComponent(this GameObject gameObject, Type type)
	{
		if (!gameObject.TryGetComponent(type, out var component))
		{
			return null;
		}
		return component;
	}

	public static void FindObjectsOfTypeNoAlloc<T>(this GameObject obj, ref List<T> list, bool includeInactive = false) where T : Component
	{
		list.Clear();
		SceneManager.GetActiveScene().GetRootGameObjects(_gameObjects);
		foreach (GameObject gameObject in _gameObjects)
		{
			gameObject.GetComponentsInChildren(includeInactive, list);
		}
		UniversalRenderPipeline.rootNode.GetComponentsInChildren(includeInactive, list);
		_gameObjects.Clear();
	}

	public static string CalculateTransformPath(this Transform root, Transform child)
	{
		List<string> list = new List<string>();
		Transform transform = child;
		while (transform != root && transform != null)
		{
			list.Add(transform.name);
			transform = transform.parent;
		}
		list.Reverse();
		return string.Join("/", list.ToArray());
	}

	public static void ResetLocalCoords(this Transform transform, bool includeScale = true)
	{
		transform.localPosition = Vector3.zero;
		transform.localRotation = Quaternion.identity;
		if (includeScale)
		{
			transform.localScale = Vector3.one;
		}
	}

	public static Transform FindInChildren(this Transform root, string name, bool includeHidden)
	{
		if (root == null || string.IsNullOrEmpty(name))
		{
			return root;
		}
		return root.GetComponentsInChildren<Transform>(includeHidden).FirstOrDefault((Transform t) => t.name.ToUpper() == name.ToUpper());
	}

	public static Transform ForceFind(this Transform trans, string name)
	{
		Transform transform = trans.Find(name);
		if (!transform)
		{
			transform = trans.AddChild(name);
		}
		return transform;
	}

	public static Transform AddChild(this Transform trans, string name)
	{
		Transform transform = new GameObject(name).transform;
		transform.Reset(trans);
		return transform;
	}

	public static void Reset(this Transform trans, Transform parent = null, bool isResetScale = false)
	{
		if ((bool)parent)
		{
			trans.SetParent(parent);
		}
		trans.localPosition = Vector3.zero;
		trans.localEulerAngles = Vector3.zero;
		if (isResetScale)
		{
			trans.localScale = Vector3.one;
		}
	}

	public static bool Raycast(this Transform trans, Ray ray, out float enter)
	{
		return new Plane(trans.up, trans.position).Raycast(ray, out enter);
	}

	public static void GetPosition(this Transform trans, out float x, out float y, out float z)
	{
		Vector3 position = trans.position;
		x = position.x;
		y = position.y;
		z = position.z;
	}

	public static void SetPosition(this Transform trans, float x, float y, float z)
	{
		Vector3 position = new Vector3(x, y, z);
		trans.position = position;
	}

	public static void GetLocalPosition(this Transform trans, out float x, out float y, out float z)
	{
		Vector3 localPosition = trans.localPosition;
		x = localPosition.x;
		y = localPosition.y;
		z = localPosition.z;
	}

	public static void SetLocalPosition(this Transform trans, float x, float y, float z)
	{
		Vector3 localPosition = new Vector3(x, y, z);
		trans.localPosition = localPosition;
	}

	public static void SetEulerAngles(this Transform trans, float x, float y, float z)
	{
		trans.eulerAngles = new Vector3(x, y, z);
	}

	public static void GetEulerAngles(this Transform trans, out float x, out float y, out float z)
	{
		Vector3 eulerAngles = trans.eulerAngles;
		x = eulerAngles.x;
		y = eulerAngles.y;
		z = eulerAngles.z;
	}

	public static void SetLocalEulerAngles(this Transform trans, float x, float y, float z)
	{
		trans.localEulerAngles = new Vector3(x, y, z);
	}

	public static void SetLocalEulerAngles(this Transform trans, Vector3 euler)
	{
		trans.localEulerAngles = euler;
	}

	public static void GetLocalEulerAngles(this Transform trans, out float x, out float y, out float z)
	{
		Vector3 eulerAngles = trans.localRotation.eulerAngles;
		x = eulerAngles.x;
		y = eulerAngles.y;
		z = eulerAngles.z;
	}

	public static void SetScale(this Transform trans, float x, float y, float z)
	{
		trans.localScale = new Vector3(x, y, z);
	}

	public static void GetScale(this Transform trans, out float x, out float y, out float z)
	{
		Vector3 localScale = trans.localScale;
		x = localScale.x;
		y = localScale.y;
		z = localScale.z;
	}

	public static float Distance(this Transform trans, Transform target)
	{
		return Vector3.Distance(trans.position, target.position);
	}

	public static void GetAnchoredPosition(this RectTransform rectTrans, out float x, out float y)
	{
		Vector2 anchoredPosition = rectTrans.anchoredPosition;
		x = anchoredPosition.x;
		y = anchoredPosition.y;
	}

	public static void SetAnchoredPosition(this RectTransform trans, float x, float y)
	{
		trans.anchoredPosition = new Vector2(x, y);
	}

	public static void SetAnchoredPosition3D(this RectTransform trans, float x, float y, float z)
	{
		trans.anchoredPosition3D = new Vector3(x, y, z);
	}

	public static void GetUISize(this RectTransform rect, out float sizeX, out float sizeY)
	{
		Vector2 sizeDelta = rect.sizeDelta;
		sizeX = sizeDelta.x;
		sizeY = sizeDelta.y;
	}

	public static void SetUISize(this RectTransform rect, float sizeX, float sizeY)
	{
		rect.sizeDelta = new Vector2(sizeX, sizeY);
	}

	public static void SetPivot(this RectTransform rect, float x, float y)
	{
		rect.pivot = new Vector2(x, y);
	}

	public static int GetChildIndex(this Transform child)
	{
		Transform parent = child.parent;
		if ((bool)parent)
		{
			for (int i = 0; i < parent.childCount; i++)
			{
				if (parent.GetChild(i) == child)
				{
					return i;
				}
			}
		}
		return -1;
	}

	private static void SetLayerInternal(Transform t, int layer)
	{
		t.gameObject.layer = layer;
		for (int i = 0; i < t.childCount; i++)
		{
			SetLayerInternal(t.GetChild(i), layer);
		}
	}

	public static void TrySetActive(this GameObject go, bool isActive)
	{
		if (!(go == null) && go.activeSelf != isActive)
		{
			go.SetActive(isActive);
		}
	}

	public static void GetTransformPoint(this Transform trans, float x1, float y1, float z1, out float x, out float y, out float z)
	{
		Vector3 vector = trans.TransformPoint(x1, y1, z1);
		x = vector.x;
		y = vector.y;
		z = vector.z;
	}

	public static void GetTransformPoint(this Transform trans, Transform target, out float x, out float y, out float z)
	{
		Vector3 vector = trans.TransformPoint(target.position);
		x = vector.x;
		y = vector.y;
		z = vector.z;
	}

	public static void GetForward(this Transform trans, out float x, out float y, out float z)
	{
		Vector3 forward = trans.forward;
		x = forward.x;
		y = forward.y;
		z = forward.z;
	}

	public static void GetRight(this Transform trans, out float x, out float y, out float z)
	{
		Vector3 right = trans.right;
		x = right.x;
		y = right.y;
		z = right.z;
	}

	public static void GetUp(this Transform trans, out float x, out float y, out float z)
	{
		Vector3 up = trans.up;
		x = up.x;
		y = up.y;
		z = up.z;
	}

	public static void SetForward(this Transform trans, float x, float y, float z)
	{
		trans.forward = new Vector3(x, y, z);
	}

	public static void SetRight(this Transform trans, float x, float y, float z)
	{
		trans.right = new Vector3(x, y, z);
	}

	public static void SetUp(this Transform trans, float x, float y, float z)
	{
		trans.up = new Vector3(x, y, z);
	}

	public static Vector3 GetMeshSize(this Transform trans, out Vector3 center)
	{
		Vector3 localScale = trans.localScale;
		trans.localScale = Vector3.one;
		Vector3 one = Vector3.one;
		MeshFilter[] componentsInChildren = trans.GetComponentsInChildren<MeshFilter>();
		SkinnedMeshRenderer[] componentsInChildren2 = trans.GetComponentsInChildren<SkinnedMeshRenderer>();
		Vector2 verX = Vector3.zero;
		Vector2 verZ = Vector3.zero;
		Vector2 verY = Vector3.zero;
		bool isFirst = true;
		MeshFilter[] array = componentsInChildren;
		foreach (MeshFilter meshFilter in array)
		{
			filter(meshFilter.transform, meshFilter.sharedMesh.bounds);
		}
		SkinnedMeshRenderer[] array2 = componentsInChildren2;
		foreach (SkinnedMeshRenderer skinnedMeshRenderer in array2)
		{
			filter(skinnedMeshRenderer.transform, skinnedMeshRenderer.sharedMesh.bounds);
		}
		one.x = verX.y - verX.x;
		one.y = verY.y - verY.x;
		one.z = verZ.y - verZ.x;
		center = Vector3.zero;
		center.x = (verX.x + verX.y) * 0.5f;
		center.y = (verY.x + verY.y) * 0.5f;
		center.z = (verZ.x + verZ.y) * 0.5f;
		center -= trans.position;
		trans.localScale = localScale;
		return one;
		void filter(Transform meshTrans, Bounds bound)
		{
			Vector3 localScale2 = meshTrans.localScale;
			Bounds bounds = new Bounds
			{
				center = new Vector3(bound.center.x * localScale2.x, bound.center.y * localScale2.y, bound.center.z * localScale2.z) + meshTrans.position,
				size = new Vector3(bound.size.x * localScale2.x, bound.size.y * localScale2.y, bound.size.z * localScale2.z)
			};
			Vector3 vector = bounds.size * 0.5f;
			float num = bounds.center.x - vector.x;
			float num2 = bounds.center.x + vector.x;
			float num3 = bounds.center.z - vector.z;
			float num4 = bounds.center.z + vector.z;
			float num5 = bounds.center.y - vector.y;
			float num6 = bounds.center.y + vector.y;
			if (isFirst)
			{
				isFirst = false;
				verX = new Vector2(num, num2);
				verZ = new Vector2(num3, num4);
				verY = new Vector2(num5, num6);
			}
			else
			{
				if (verX.x > num)
				{
					verX.x = num;
				}
				if (verX.y < num2)
				{
					verX.y = num2;
				}
				if (verZ.x > num3)
				{
					verZ.x = num3;
				}
				if (verZ.y < num4)
				{
					verZ.y = num4;
				}
				if (verY.x > num5)
				{
					verY.x = num5;
				}
				if (verY.y < num6)
				{
					verY.y = num6;
				}
			}
		}
	}

	public static void LookAtInHorizontal(this Transform trans, Transform target)
	{
		Quaternion identity = Quaternion.identity;
		identity.SetLookRotation(target.forward, target.up);
		trans.rotation = identity;
	}

	public static bool RaycastForLua(this Transform trans, Vector3 dir, out RaycastHit hitInfo, float maxDistance, int layerMask)
	{
		if (Physics.Raycast(new Vector3(trans.position.x, trans.position.y + 0.5f, trans.position.z), dir, out hitInfo, maxDistance, layerMask))
		{
			return true;
		}
		return false;
	}
}
