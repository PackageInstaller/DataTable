using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Core.Extension;
using Lens.Framework.Extension;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Tools;
using UnityEngine;

namespace Azur.Gameplay.UI;

[CSPage("pageDragRepair")]
public class PageDragRepair : Page, IUpdateSystem
{
	public const string Name = "pageDragRepair";

	public const string AssemblePartName = "assemble_part_";

	public const string FakeAssembleName = "fake_assemble_part_";

	public const string UIPrefabPath = "UI/Pages/MiniGame/DragRepair/";

	public const string ModelPrefabPath = "FieldItem/World/";

	private static readonly string[] RaycastLayers = new string[1] { "WorldUnit" };

	private float m_CameraDistance;

	private List<string> m_PartsPrefabs = new List<string>();

	private string m_MainPrefabName;

	private float m_DragRotateSens;

	private float m_MagnetDistance;

	private Transform m_AssembleRoot;

	private EntityHandle m_MainEntity;

	private Transform m_MainPart;

	private bool m_PageInit;

	private Transform m_DraggingObj;

	private int m_DraggingObjIndex;

	private bool m_IsDraggingValid;

	private Dictionary<int, (bool isFixed, Transform transform)> m_FakeParts = new Dictionary<int, (bool, Transform)>();

	private bool m_IsRotatingMainPart;

	private Vector2 m_DragBeginPos;

	private Vector2 m_DragCurPos;

	private static RaycastHit[] m_raycastHits = new RaycastHit[64];

	public override void Created()
	{
		if (!(options is PageDragRepairData pageDragRepairData))
		{
			return;
		}
		m_PartsPrefabs = pageDragRepairData.partNames;
		m_MainPrefabName = pageDragRepairData.mainName;
		m_MainEntity = pageDragRepairData.mainEntity;
		m_CameraDistance = pageDragRepairData.cameraDistance;
		m_DragRotateSens = pageDragRepairData.dragSensitivity;
		m_MagnetDistance = pageDragRepairData.magnetDistance;
		m_AssembleRoot = bind.GetComponent<RectTransform>("assembleRoot");
		m_MainPart = m_MainEntity.entity.transform.gameObject.transform.Find(m_MainPrefabName);
		foreach (string partsPrefab in m_PartsPrefabs)
		{
			char c = partsPrefab.get_Chars(partsPrefab.Length - 1);
			Transform transform = m_MainEntity.entity.transform.gameObject.transform.FindChildRecursive(string.Format("{0}{1}", "fake_assemble_part_", c));
			if (transform != null)
			{
				m_FakeParts.Add(c, (false, transform));
			}
		}
	}

	public override void OnOpen()
	{
		LoadAssembleParts();
		ScreenTouch.On_DragStart -= OnDragBegin;
		ScreenTouch.On_DragStart += OnDragBegin;
		ScreenTouch.On_DragEnd -= OnDragEnd;
		ScreenTouch.On_DragEnd += OnDragEnd;
		ScreenTouch.On_Drag -= OnDragUpdate;
		ScreenTouch.On_Drag += OnDragUpdate;
		m_PageInit = true;
	}

	public void OnUpdate(float time)
	{
		if (m_PageInit)
		{
			UpdateDraggingPart();
		}
	}

	public override void OnClose()
	{
		m_PageInit = false;
		OnCloseCallback();
	}

	private void OnDragUpdate(Gesture gesture)
	{
		m_DragCurPos = Event.current.mousePosition;
		if (m_IsRotatingMainPart)
		{
			float num = (m_DragCurPos.x - m_DragBeginPos.x) * m_DragRotateSens;
			m_MainPart.transform.localRotation = Quaternion.Euler(new Vector3(m_MainPart.transform.localRotation.eulerAngles.x, m_MainPart.transform.localRotation.eulerAngles.y + num, m_MainPart.transform.localRotation.eulerAngles.z));
			return;
		}
		if (m_DraggingObj != null)
		{
			if (Vector3.Distance(CameraManager.mainCamera.WorldToScreenPoint(m_FakeParts.get_Item(m_DraggingObjIndex).Item2.position), Event.current.mousePosition) > m_MagnetDistance)
			{
				m_IsDraggingValid = false;
				return;
			}
			if (!Raycast2Target(m_FakeParts.get_Item(m_DraggingObjIndex).Item2.position))
			{
				m_IsDraggingValid = false;
				return;
			}
			m_IsDraggingValid = true;
		}
		m_IsDraggingValid = false;
	}

	private void OnDragBegin(Gesture gesture)
	{
		GameObject go = gesture.go;
		if (go == null)
		{
			return;
		}
		m_DragBeginPos = Event.current.mousePosition;
		if (go.name.Contains("assemble_part_"))
		{
			string text = go.name;
			int index = int.Parse(text.get_Chars(text.Length - 1).ToString()) - 1;
			string text2 = m_PartsPrefabs.get_Item(index);
			GameObject gameObject = PrefabManager.Instance.Instantiate("FieldItem/World/" + text2 + ".prefab", EAssetOperationModule.UI, m_AssembleRoot);
			if ((bool)gameObject)
			{
				if (m_DraggingObj != null)
				{
					UnityEngine.Object.Destroy(m_DraggingObj.gameObject);
				}
				gameObject.name = text2;
				m_DraggingObj = gameObject.transform;
				string text3 = gameObject.name;
				m_DraggingObjIndex = text3.get_Chars(text3.Length - 1);
			}
		}
		else if (go.name.Contains(m_MainPrefabName))
		{
			m_IsRotatingMainPart = true;
		}
	}

	private void OnDragEnd(Gesture gesture)
	{
		m_DragCurPos = default;
		m_DragBeginPos = default;
		m_IsRotatingMainPart = false;
		if (m_DraggingObj != null)
		{
			UnityEngine.Object.Destroy(m_DraggingObj.gameObject);
			m_DraggingObj = null;
			if (m_IsDraggingValid)
			{
				m_FakeParts.set_Item(m_DraggingObjIndex, (true, m_FakeParts.get_Item(m_DraggingObjIndex).Item2));
			}
		}
	}

	private void LoadAssembleParts()
	{
		for (int i = 0; i < m_PartsPrefabs.Count; i++)
		{
			string text = m_PartsPrefabs.get_Item(i);
			GameObject gameObject = PrefabManager.Instance.Instantiate("FieldItem/World/" + text + ".prefab", EAssetOperationModule.UI, m_AssembleRoot);
			if ((bool)gameObject)
			{
				Transform transform = gameObject.transform;
				transform.name = string.Format("{0}{1}", "assemble_part_", i + 1);
				transform.transform.position = GetWorldPos(0.8f, 0.8f * (1f - 1f / (float)m_PartsPrefabs.Count) * (float)i);
			}
		}
	}

	private Vector3 GetWorldPos(float x, float y, float dis = 0f)
	{
		float num = dis;
		if (num == 0f)
		{
			num = m_CameraDistance;
		}
		Camera mainCamera = CameraManager.mainCamera;
		Transform transform = mainCamera.transform;
		float f = mainCamera.fieldOfView * 0.5f * (MathF.PI / 180f);
		float num2 = mainCamera.aspect;
		float num3 = num * Mathf.Tan(f);
		float num4 = num3 * num2;
		return transform.position + transform.forward * num + transform.right * (num4 * (x - 1f)) + transform.up * (num3 * (y - 1f));
	}

	private void UpdateDraggingPart()
	{
		if (!(m_DraggingObj == null))
		{
			Vector2 mousePosition = Event.current.mousePosition;
			float x = mousePosition.x / (float)Screen.width;
			float y = mousePosition.y / (float)Screen.height;
			Vector3 worldPos = GetWorldPos(x, y);
			m_DraggingObj.position = worldPos;
		}
	}

	private bool Raycast2Target(Vector3 targetObj)
	{
		Camera mainCamera = CameraManager.mainCamera;
		float maxDistance = Vector3.SqrMagnitude(mainCamera.transform.position - targetObj);
		int num = CameraManager.mainCamera.ScreenRaycastAll(m_raycastHits, Event.current.mousePosition, RaycastLayers, maxDistance);
		Transform transform = null;
		for (int i = 0; i < num; i++)
		{
			RaycastHit raycastHit = m_raycastHits[i];
			if ((object)transform == null)
			{
				transform = raycastHit.transform;
			}
			else if (Vector3.Distance(mainCamera.transform.position, raycastHit.transform.position) < Vector3.Distance(mainCamera.transform.position, transform.transform.position))
			{
				transform = raycastHit.transform;
			}
		}
		if (transform != null && transform.transform.position == targetObj)
		{
			return true;
		}
		return false;
	}
}
