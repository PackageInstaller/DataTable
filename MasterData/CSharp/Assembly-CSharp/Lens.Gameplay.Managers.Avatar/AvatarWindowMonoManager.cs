using System;
using System.Collections.Generic;
using Lens.Framework.Extension;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Tools.MagicaCloth;
using UnityEngine;

namespace Lens.Gameplay.Managers.Avatar;

[Serializable]
public class AvatarWindowMonoManager : MonoBehaviour
{
	public enum EditorType
	{
		None,
		MagicaCloth,
		StaticModel,
		Weapon
	}

	public enum CameraType
	{
		None,
		CloseUp,
		HalfBody,
		WholeBody,
		Expression
	}

	[SerializeField]
	private static AvatarWindowMonoManager m_instance;

	[SerializeField]
	private Transform m_AvatarRoot;

	[SerializeField]
	private Camera m_Camera;

	public Vector3 m_HeadPos;

	public Vector3 m_HipPos;

	public static Transform trans;

	[SerializeField]
	private EditorType m_EditorType;

	[SerializeField]
	private CameraType m_CameraType;

	private static Vector3 bodyWholeBodyCameraPos;

	private static Vector3 bodyWholeBodyCameraRot;

	private static bool m_isHuman;

	[SerializeField]
	private GameObject m_GlobalContext;

	[SerializeField]
	private bool m_IsAutoGenerate;

	[SerializeField]
	private Transform m_magicaClothRoot;

	[SerializeField]
	private List<string> m_wardrobeTypes = new List<string>();

	[SerializeField]
	private List<WardrobeRootMono> m_wardrobeRootMonos = new List<WardrobeRootMono>();

	public static bool isInstanced => m_instance != null;

	public static AvatarWindowMonoManager instance
	{
		get
		{
			if (!isInstanced)
			{
				GameObject gameObject = GameObject.Find("[AvatarWindowMonoManager]");
				if (gameObject == null)
				{
					gameObject = new GameObject("[AvatarWindowMonoManager]");
				}
				m_instance = gameObject.GetOrAddComponent<AvatarWindowMonoManager>();
			}
			return m_instance;
		}
	}

	public static Transform avatarRoot
	{
		get
		{
			if (instance.m_AvatarRoot == null)
			{
				instance.m_AvatarRoot = GameObject.Find("[AvatarRoot]")?.transform;
			}
			if (instance.m_AvatarRoot == null)
			{
				instance.m_AvatarRoot = new GameObject("[AvatarRoot]").transform;
				instance.m_AvatarRoot.position = new Vector3(180f, 0.755f, 110f);
				instance.m_AvatarRoot.rotation = Quaternion.Euler(0f, -60f, 0f);
			}
			return instance.m_AvatarRoot;
		}
	}

	public static Camera camera
	{
		get
		{
			instance.m_Camera = GameObject.FindGameObjectWithTag("MainCamera")?.GetComponent<Camera>();
			return instance.m_Camera;
		}
	}

	public static EditorType editorType
	{
		get
		{
			return instance.m_EditorType;
		}
		set
		{
			instance.m_EditorType = value;
		}
	}

	public static CameraType cameraType
	{
		get
		{
			return instance.m_CameraType;
		}
		set
		{
			instance.m_CameraType = value;
			UpdateCameraPos();
		}
	}

	public static bool isExpression
	{
		get
		{
			return cameraType == CameraType.Expression;
		}
		set
		{
			if (value)
			{
				cameraType = CameraType.Expression;
			}
			else
			{
				cameraType = CameraType.None;
			}
			UpdateCameraPos();
		}
	}

	public static string editorTypeStr
	{
		get
		{
			if (!isInstanced)
			{
				return "Error";
			}
			if (instance.m_EditorType == EditorType.StaticModel)
			{
				return "静态模型";
			}
			return instance.m_EditorType.ToString();
		}
	}

	public static GameObject globalContext
	{
		get
		{
			return instance.m_GlobalContext;
		}
		set
		{
			instance.m_GlobalContext = value;
		}
	}

	public static bool isAutoGenerate
	{
		get
		{
			return instance.m_IsAutoGenerate;
		}
		set
		{
			instance.m_IsAutoGenerate = value;
		}
	}

	public static Transform magicaClothRoot
	{
		get
		{
			if (instance.m_magicaClothRoot == null)
			{
				instance.m_magicaClothRoot = GameObject.Find("[MagicaClothRoot]")?.transform;
			}
			if (instance.m_magicaClothRoot == null)
			{
				instance.m_magicaClothRoot = new GameObject("[MagicaClothRoot]").transform;
				instance.m_magicaClothRoot.position = new Vector3(-10f, 2.4f, 22f);
				instance.m_magicaClothRoot.rotation = Quaternion.Euler(0f, 0f, 0f);
			}
			return instance.m_magicaClothRoot;
		}
	}

	public virtual void Dispose()
	{
		m_instance = null;
		if (gameObject != null)
		{
			ExternalManager.Destroy(gameObject);
		}
	}

	protected virtual void OnDestroy()
	{
		m_instance = null;
	}

	public static void ClearAvatarRoot()
	{
		if (!isInstanced || !(m_instance.m_AvatarRoot != null))
		{
			return;
		}
		for (int num = m_instance.m_AvatarRoot.childCount - 1; num >= 0; num--)
		{
			if (Application.isPlaying)
			{
				ExternalManager.Destroy(m_instance.m_AvatarRoot.GetChild(num).gameObject);
			}
			else
			{
				UnityEngine.Object.DestroyImmediate(m_instance.m_AvatarRoot.GetChild(num).gameObject);
			}
		}
	}

	public static void SetCameraOffset(Vector3 headPos, Vector3 hipsPos)
	{
		instance.m_HeadPos = headPos;
		instance.m_HipPos = hipsPos;
		UpdateCameraPos();
	}

	public static void SetWholeBodyCameraData(Vector3 wholeBodyCameraPos, Vector3 wholeBodyCameraRot)
	{
		bodyWholeBodyCameraPos = wholeBodyCameraPos;
		bodyWholeBodyCameraRot = wholeBodyCameraRot;
	}

	public static void SetIsHuman(bool isHuman)
	{
		m_isHuman = isHuman;
	}

	public static void UpdateCameraPos()
	{
		if (!(camera != null))
		{
			return;
		}
		CameraType cameraType = AvatarWindowMonoManager.cameraType;
		if (!m_isHuman)
		{
			cameraType = CameraType.None;
		}
		switch (cameraType)
		{
		case CameraType.CloseUp:
		{
			camera.transform.rotation = Quaternion.LookRotation(-avatarRoot.forward);
			Vector3 position = avatarRoot.InverseTransformPoint(instance.m_HeadPos);
			position += new Vector3(0f, 0.04f, 2.5f);
			Vector3 position2 = avatarRoot.TransformPoint(position);
			camera.transform.position = position2;
			camera.fieldOfView = 10f;
			return;
		}
		case CameraType.HalfBody:
		{
			camera.transform.rotation = Quaternion.LookRotation(-avatarRoot.forward);
			Vector3 position3 = avatarRoot.InverseTransformPoint(instance.m_HeadPos);
			position3 += new Vector3(0f, 0.04f, 3.8f);
			Vector3 position4 = avatarRoot.TransformPoint(position3);
			camera.transform.position = position4;
			camera.fieldOfView = 15f;
			return;
		}
		case CameraType.WholeBody:
			camera.fieldOfView = 30f;
			camera.transform.rotation = Quaternion.LookRotation(-avatarRoot.forward) * Quaternion.Euler(bodyWholeBodyCameraRot.x, bodyWholeBodyCameraRot.y, bodyWholeBodyCameraRot.z);
			camera.transform.position = avatarRoot.TransformPoint(bodyWholeBodyCameraPos);
			return;
		case CameraType.Expression:
			camera.transform.position = instance.m_HeadPos + new Vector3(0f, 0f, 2f);
			camera.transform.eulerAngles = new Vector3(0f, 180f, 0f);
			camera.fieldOfView = 15f;
			return;
		}
		Bounds rootBounds = GetRootBounds(avatarRoot);
		camera.fieldOfView = 60f;
		camera.nearClipPlane = 0.01f;
		float num = rootBounds.extents.magnitude;
		if ((double)num < (double)Mathf.Epsilon)
		{
			num = 10f;
		}
		float perspectiveCameraDistance = GetPerspectiveCameraDistance(num, camera.fieldOfView);
		camera.transform.rotation = Quaternion.LookRotation(-avatarRoot.forward) * Quaternion.Euler(6f, 0f, 0f);
		camera.transform.position = rootBounds.center + new Vector3(0f, 0.3f, 0f) + Quaternion.LookRotation(-avatarRoot.forward) * Quaternion.Euler(6f, 0f, 0f) * new Vector3(0f, 0f, 0f - perspectiveCameraDistance);
	}

	private static float GetPerspectiveCameraDistance(float objectSize, float fov)
	{
		return objectSize / Mathf.Sin((float)((double)fov * 0.5 * (Math.PI / 180.0)));
	}

	public static void DisposeInstance()
	{
		if (!(m_instance != null))
		{
			return;
		}
		if (m_instance.m_AvatarRoot != null)
		{
			if (Application.isPlaying)
			{
				ExternalManager.Destroy(m_instance.m_AvatarRoot.gameObject);
			}
			else
			{
				UnityEngine.Object.DestroyImmediate(m_instance.m_AvatarRoot.gameObject);
			}
		}
		if (m_instance.m_IsAutoGenerate && m_instance.m_GlobalContext != null)
		{
			if (Application.isPlaying)
			{
				ExternalManager.Destroy(m_instance.m_GlobalContext);
			}
			else
			{
				UnityEngine.Object.DestroyImmediate(m_instance.m_GlobalContext);
			}
		}
		if (m_instance.m_magicaClothRoot != null)
		{
			if (Application.isPlaying)
			{
				ExternalManager.Destroy(m_instance.m_magicaClothRoot.gameObject);
			}
			else
			{
				UnityEngine.Object.DestroyImmediate(m_instance.m_magicaClothRoot.gameObject);
			}
		}
		m_instance.Dispose();
	}

	public static WardrobeRootMono GetOrCreateWardrobeRootMono(string wardrobeName)
	{
		Transform transform = magicaClothRoot.Find(wardrobeName);
		if (transform.IsNull())
		{
			transform = new GameObject(wardrobeName).transform;
			transform.gameObject.AddComponent<WardrobeRootMono>();
			transform.SetParent(magicaClothRoot);
			transform.localPosition = Vector3.zero;
			transform.localEulerAngles = Vector3.zero;
		}
		return transform.GetComponent<WardrobeRootMono>();
	}

	public static Transform GetWardrobeRootTran(string wardrobeName)
	{
		return GetWardrobeRootMono(wardrobeName).transform;
	}

	public static WardrobeRootMono GetWardrobeRootMono(string wardrobeType)
	{
		int num = instance.m_wardrobeTypes.FindIndex((string p) => p == wardrobeType);
		if (num < 0)
		{
			instance.m_wardrobeTypes.Add(wardrobeType);
			WardrobeRootMono orCreateWardrobeRootMono = GetOrCreateWardrobeRootMono(wardrobeType);
			instance.m_wardrobeRootMonos.Add(orCreateWardrobeRootMono);
			num = instance.m_wardrobeRootMonos.Count - 1;
		}
		return instance.m_wardrobeRootMonos.get_Item(num);
	}

	public static void ClearWardrobeRoot(string wardrobeName)
	{
		ClearWardrobeRoot(GetWardrobeRootMono(wardrobeName));
	}

	public static void ClearWardrobeAll()
	{
		for (int i = 0; i < instance.m_wardrobeRootMonos.Count; i++)
		{
			ClearWardrobeRoot(instance.m_wardrobeRootMonos.get_Item(i));
		}
	}

	public static void ClearWardrobeRoot(WardrobeRootMono wardrobeRoot)
	{
		wardrobeRoot.ClearWardrobe();
	}

	public static WardrobeRootMono[] GetWardrobeMonoList()
	{
		List<WardrobeRootMono> list = new List<WardrobeRootMono>();
		for (int i = 0; i < instance.m_wardrobeRootMonos.Count; i++)
		{
			if (!string.IsNullOrEmpty(instance.m_wardrobeRootMonos.get_Item(i).partName))
			{
				list.Add(instance.m_wardrobeRootMonos.get_Item(i));
			}
		}
		return list.ToArray();
	}

	public static void PlayAniAll(AnimationClip[] clips, AnimationClip offsetClip, Action action)
	{
		for (int i = 0; i < instance.m_wardrobeRootMonos.Count; i++)
		{
			instance.m_wardrobeRootMonos.get_Item(i).PlayClip(clips, offsetClip, action);
		}
	}

	public static void StopAniWardrobeAll()
	{
		for (int i = 0; i < instance.m_wardrobeRootMonos.Count; i++)
		{
			instance.m_wardrobeRootMonos.get_Item(i).StopAllAni();
		}
	}

	public static Bounds GetRootBounds(Transform root)
	{
		Bounds result = default;
		bool flag = true;
		SkinnedMeshRenderer[] componentsInChildren = root.GetComponentsInChildren<SkinnedMeshRenderer>();
		if (componentsInChildren.Length != 0)
		{
			flag = false;
			result = componentsInChildren[0].bounds;
			for (int i = 1; i < componentsInChildren.Length; i++)
			{
				result.Encapsulate(componentsInChildren[i].bounds);
			}
		}
		MeshRenderer[] componentsInChildren2 = root.GetComponentsInChildren<MeshRenderer>();
		if (flag && componentsInChildren2.Length != 0)
		{
			result = componentsInChildren2[0].bounds;
			for (int j = 1; j < componentsInChildren2.Length; j++)
			{
				result.Encapsulate(componentsInChildren2[j].bounds);
			}
		}
		return result;
	}

	public static ColliderComponent GetRootCollider(string wardrobeType, int hash)
	{
		if (GetWardrobeRootMono(wardrobeType).colliders.ContainsKey(hash))
		{
			return GetWardrobeRootMono(wardrobeType).colliders[hash];
		}
		return null;
	}
}
