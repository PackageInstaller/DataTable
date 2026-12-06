using System;
using System.Collections.Generic;
using UnityEngine.EventSystems;
using UnityEngine.Serialization;

namespace UnityEngine.UI;

[AddComponentMenu("Event/World Position Graphic Raycaster")]
[RequireComponent(typeof(Canvas))]
public class WorldPositionGraphicRaycaster : BaseRaycaster
{
	public enum EPKPOJCPLEH
	{
		None,
		TwoD,
		ThreeD,
		All
	}

	protected const int OADPJCCKFIO = -1;

	public Transform targetScreen;

	public Vector2 screenScale = Vector2.one;

	[SerializeField]
	[FormerlySerializedAs("ignoreReversedGraphics")]
	private bool m_IgnoreReversedGraphics = true;

	[FormerlySerializedAs("blockingObjects")]
	[SerializeField]
	private EPKPOJCPLEH m_BlockingObjects;

	[SerializeField]
	protected LayerMask m_BlockingMask = -1;

	private Canvas GICPCKJGGMF;

	[NonSerialized]
	private List<Graphic> CGKELNNGHPM = new List<Graphic>();

	[NonSerialized]
	private static readonly List<Graphic> GEGHKLOOLNG = new List<Graphic>();

	public override int MLIEADHJIFK
	{
		get
		{
			if (JAOOCHFJHGJ.renderMode == RenderMode.ScreenSpaceOverlay)
			{
				return JAOOCHFJHGJ.sortingOrder;
			}
			return base.sortOrderPriority;
		}
	}

	public override int IJOADOEKLIA
	{
		get
		{
			if (JAOOCHFJHGJ.renderMode == RenderMode.ScreenSpaceOverlay)
			{
				return JAOOCHFJHGJ.rootCanvas.renderOrder;
			}
			return base.renderOrderPriority;
		}
	}

	public bool HMJIEICFDAF
	{
		get
		{
			return m_IgnoreReversedGraphics;
		}
		set
		{
			m_IgnoreReversedGraphics = value;
		}
	}

	public EPKPOJCPLEH FNPKABPMJPA
	{
		get
		{
			return m_BlockingObjects;
		}
		set
		{
			m_BlockingObjects = value;
		}
	}

	private Canvas JAOOCHFJHGJ
	{
		get
		{
			if (GICPCKJGGMF != null)
			{
				return GICPCKJGGMF;
			}
			GICPCKJGGMF = GetComponent<Canvas>();
			return GICPCKJGGMF;
		}
	}

	public override Camera PKONBMECNDM
	{
		get
		{
			if (JAOOCHFJHGJ.renderMode == RenderMode.ScreenSpaceOverlay || (JAOOCHFJHGJ.renderMode == RenderMode.ScreenSpaceCamera && JAOOCHFJHGJ.worldCamera == null))
			{
				return null;
			}
			if (!(JAOOCHFJHGJ.worldCamera != null))
			{
				return Camera.main;
			}
			return JAOOCHFJHGJ.worldCamera;
		}
	}

	protected WorldPositionGraphicRaycaster()
	{
	}

	private static void IMHBIDPMKNF(Canvas JAOOCHFJHGJ, Camera PKONBMECNDM, Vector2 DILIKHBKLAM, IList<Graphic> HBOONOKJIFN, List<Graphic> JNPKKNPHAOK)
	{
		int count = HBOONOKJIFN.Count;
		for (int i = 0; i < count; i++)
		{
			Graphic graphic = HBOONOKJIFN.get_Item(i);
			if (graphic.raycastTarget && !graphic.canvasRenderer.cull && graphic.depth != -1 && RectTransformUtility.RectangleContainsScreenPoint(graphic.rectTransform, DILIKHBKLAM, PKONBMECNDM) && (!(PKONBMECNDM != null) || !(PKONBMECNDM.WorldToScreenPoint(graphic.rectTransform.position).z > PKONBMECNDM.farClipPlane)) && graphic.Raycast(DILIKHBKLAM, PKONBMECNDM))
			{
				GEGHKLOOLNG.Add(graphic);
			}
		}
		GEGHKLOOLNG.Sort(checked((Graphic g1, Graphic g2) =>
		{
			//IL_0003: Unknown result type (might be due to invalid IL or missing references)
			if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = /*Error near IL_0004: Stack underflow*/+ (byte)/*Error near IL_0003: Stack underflow*/;
			/*Error near IL_0004: Invalid branch target*/;
		}));
		count = GEGHKLOOLNG.Count;
		for (int num = 0; num < count; num++)
		{
			JNPKKNPHAOK.Add(GEGHKLOOLNG.get_Item(num));
		}
		GEGHKLOOLNG.Clear();
	}

	public override void Raycast(PointerEventData IKDKPBFGCLO, List<RaycastResult> EJDIMHLCPCH)
	{
		if (JAOOCHFJHGJ == null || targetScreen == null)
		{
			return;
		}
		IList<Graphic> graphicsForCanvas = GraphicRegistry.GetGraphicsForCanvas(JAOOCHFJHGJ);
		if (graphicsForCanvas == null || graphicsForCanvas.Count == 0)
		{
			return;
		}
		Camera camera = eventCamera;
		int num = ((JAOOCHFJHGJ.renderMode != RenderMode.ScreenSpaceOverlay && !(camera == null)) ? camera.targetDisplay : JAOOCHFJHGJ.targetDisplay);
		Vector3 vector = Display.RelativeMouseAt(IKDKPBFGCLO.position);
		if (vector != Vector3.zero)
		{
			if ((int)vector.z != num)
			{
				return;
			}
		}
		else
		{
			vector = IKDKPBFGCLO.position;
		}
		_ = Screen.width;
		_ = Screen.height;
		Camera main = Camera.main;
		Vector3 position = new Vector3(vector.x, vector.y, 1f);
		Vector3 vector2 = targetScreen.InverseTransformPoint(main.ScreenToWorldPoint(position));
		Vector3 vector3 = targetScreen.InverseTransformPoint(main.transform.position);
		Vector3 vector4 = new Vector3(0f, 0f, 0f);
		Vector2 vector5 = screenScale * 0.5f;
		Vector3 vector6 = vector4 - vector3;
		Vector3 normalized = (vector2 - vector3).normalized;
		if (normalized.z == 0f)
		{
			return;
		}
		float num2 = vector6.z / normalized.z;
		if (num2 <= 0f)
		{
			return;
		}
		Vector3 vector7 = new Vector3(num2 * normalized.x, num2 * normalized.y, vector6.z) + vector3 - vector4;
		Vector2 vector8 = (new Vector2(vector7.x / vector5.x, vector7.y / vector5.y) + Vector2.one) * 0.5f;
		if (vector8.x < 0f || vector8.x > 1f || vector8.y < 0f || vector8.y > 1f || camera == null)
		{
			return;
		}
		vector = new Vector3(vector8.x * (float)camera.pixelWidth, vector8.y * (float)camera.pixelHeight, vector.z);
		float num3 = float.MaxValue;
		Ray ray = default;
		ray = camera.ScreenPointToRay(vector);
		if (JAOOCHFJHGJ.renderMode != RenderMode.ScreenSpaceOverlay && FNPKABPMJPA != EPKPOJCPLEH.None && camera != null)
		{
			float z = ray.direction.z;
			if (!Mathf.Approximately(0f, z))
			{
				Mathf.Abs((camera.farClipPlane - camera.nearClipPlane) / z);
			}
		}
		CGKELNNGHPM.Clear();
		IMHBIDPMKNF(JAOOCHFJHGJ, camera, vector, graphicsForCanvas, CGKELNNGHPM);
		int count = CGKELNNGHPM.Count;
		for (int i = 0; i < count; i++)
		{
			GameObject gameObject = CGKELNNGHPM.get_Item(i).gameObject;
			bool flag = true;
			if (HMJIEICFDAF)
			{
				if (camera == null)
				{
					Vector3 rhs = gameObject.transform.rotation * Vector3.forward;
					flag = Vector3.Dot(Vector3.forward, rhs) > 0f;
				}
				else
				{
					Vector3 vector9 = camera.transform.rotation * Vector3.forward * camera.nearClipPlane;
					flag = Vector3.Dot(gameObject.transform.position - camera.transform.position - vector9, gameObject.transform.forward) >= 0f;
				}
			}
			if (!flag)
			{
				continue;
			}
			float num4 = 0f;
			Transform transform = gameObject.transform;
			Vector3 forward = transform.forward;
			if (camera == null || JAOOCHFJHGJ.renderMode == RenderMode.ScreenSpaceOverlay)
			{
				num4 = 0f;
			}
			else
			{
				num4 = Vector3.Dot(forward, transform.position - ray.origin) / Vector3.Dot(forward, ray.direction);
				if (num4 < 0f)
				{
					continue;
				}
			}
			if (!(num4 >= num3))
			{
				RaycastResult item = new RaycastResult
				{
					gameObject = gameObject,
					module = this,
					distance = num4,
					screenPosition = vector,
					displayIndex = num,
					index = EJDIMHLCPCH.Count,
					depth = CGKELNNGHPM.get_Item(i).depth,
					sortingLayer = JAOOCHFJHGJ.sortingLayerID,
					sortingOrder = JAOOCHFJHGJ.sortingOrder,
					worldPosition = ray.origin + ray.direction * num4,
					worldNormal = -forward
				};
				EJDIMHLCPCH.Add(item);
			}
		}
	}
}
