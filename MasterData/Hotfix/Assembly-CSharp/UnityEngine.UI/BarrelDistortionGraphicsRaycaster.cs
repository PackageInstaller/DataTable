using System;
using System.Collections.Generic;
using UnityEngine.EventSystems;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.Serialization;

namespace UnityEngine.UI;

[AddComponentMenu("Event/Barrel Distortion Graphic Raycaster")]
[RequireComponent(typeof(Canvas))]
public class BarrelDistortionGraphicsRaycaster : BaseRaycaster
{
	public enum IPHOMFEMLKP
	{
		None,
		TwoD,
		ThreeD,
		All
	}

	protected const int OADPJCCKFIO = -1;

	[SerializeField]
	[FormerlySerializedAs("ignoreReversedGraphics")]
	private bool m_IgnoreReversedGraphics = true;

	[SerializeField]
	[FormerlySerializedAs("blockingObjects")]
	private IPHOMFEMLKP m_BlockingObjects;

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

	public IPHOMFEMLKP FNPKABPMJPA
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

	protected BarrelDistortionGraphicsRaycaster()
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
		if (JAOOCHFJHGJ == null)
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
		float num2 = Screen.width;
		float num3 = Screen.height;
		Vector2 uv;
		if (camera == null)
		{
			if (num > 0 && num < Display.displays.Length)
			{
				num2 = Display.displays[num].systemWidth;
				num3 = Display.displays[num].systemHeight;
			}
			uv = new Vector2(vector.x / num2, vector.y / num3);
		}
		else
		{
			num2 = camera.pixelWidth;
			num3 = camera.pixelHeight;
			uv = camera.ScreenToViewportPoint(vector);
		}
		BarrelDistortion component = VolumeManager.instance.stack.GetComponent<BarrelDistortion>();
		if (component != null && component.IsActive())
		{
			uv = component.Distort(uv);
			vector = new Vector3(uv.x * num2, uv.y * num3, vector.z);
		}
		if (uv.x < 0f || uv.x > 1f || uv.y < 0f || uv.y > 1f)
		{
			return;
		}
		float num4 = float.MaxValue;
		Ray ray = default;
		if (camera != null)
		{
			ray = camera.ScreenPointToRay(vector);
		}
		if (JAOOCHFJHGJ.renderMode != RenderMode.ScreenSpaceOverlay && FNPKABPMJPA != IPHOMFEMLKP.None && camera != null)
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
					Vector3 vector2 = camera.transform.rotation * Vector3.forward * camera.nearClipPlane;
					flag = Vector3.Dot(gameObject.transform.position - camera.transform.position - vector2, gameObject.transform.forward) >= 0f;
				}
			}
			if (!flag)
			{
				continue;
			}
			float num5 = 0f;
			Transform transform = gameObject.transform;
			Vector3 forward = transform.forward;
			if (camera == null || JAOOCHFJHGJ.renderMode == RenderMode.ScreenSpaceOverlay)
			{
				num5 = 0f;
			}
			else
			{
				num5 = Vector3.Dot(forward, transform.position - ray.origin) / Vector3.Dot(forward, ray.direction);
				if (num5 < 0f)
				{
					continue;
				}
			}
			if (!(num5 >= num4))
			{
				RaycastResult item = new RaycastResult
				{
					gameObject = gameObject,
					module = this,
					distance = num5,
					screenPosition = vector,
					displayIndex = num,
					index = EJDIMHLCPCH.Count,
					depth = CGKELNNGHPM.get_Item(i).depth,
					sortingLayer = JAOOCHFJHGJ.sortingLayerID,
					sortingOrder = JAOOCHFJHGJ.sortingOrder,
					worldPosition = ray.origin + ray.direction * num5,
					worldNormal = -forward
				};
				EJDIMHLCPCH.Add(item);
			}
		}
	}
}
