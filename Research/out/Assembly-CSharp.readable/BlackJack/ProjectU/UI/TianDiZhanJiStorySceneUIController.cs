using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class TianDiZhanJiStorySceneUIController : UIControllerBase
{
	public string sceneName;

	public float viewportWidth;

	private static List<Vector2> m_drawPath;

	[AutoBind("./BackSightSeeing", AutoBindAttribute.InitState.NotInit, false)]
	public RectTransform m_bgLayer;

	[AutoBind("./CenterSightSeeing", AutoBindAttribute.InitState.NotInit, false)]
	public RectTransform m_centerLayer;

	[AutoBind("./FrontSightSeeing", AutoBindAttribute.InitState.NotInit, false)]
	public RectTransform m_frontLayer;

	[AutoBind("./CenterSightSeeing/Waypoints", AutoBindAttribute.InitState.NotInit, false)]
	public RectTransform m_waypointsRoot;

	public float sceneWidth { get; private set; }

	public float sceneHeight { get; private set; }

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		sceneWidth = (transform as RectTransform).rect.width;
		sceneHeight = (transform as RectTransform).rect.height;
		InitLayer(m_bgLayer);
		InitLayer(m_centerLayer);
		InitLayer(m_frontLayer);
	}

	public override void Clear()
	{
		base.Clear();
		m_drawPath = null;
	}

	public void SetNormalizedPosX(float p1)
	{
		if (!(transform.parent == null))
		{
			p1 = Mathf.Clamp01(p1);
			SetLayerPosX(m_bgLayer, p1);
			SetLayerPosX(m_centerLayer, p1);
			SetLayerPosX(m_frontLayer, p1);
		}
	}

	public Transform GetAttachParent(int p1)
	{
		if (m_waypointsRoot != null)
		{
			Transform transform = m_waypointsRoot.Find(p1.ToString());
			if (transform != null)
			{
				return transform;
			}
		}
		Debug.LogWarningFormat("[TianDiZhanJi]TianDiZhanJiStorySceneUIController GetAttachParent failed. SceneName={0}, waypoint={1}", sceneName, p1);
		return null;
	}

	public bool GetPosition(int p1, out Vector2 p2)
	{
		p2 = Vector3.zero;
		Transform attachParent = GetAttachParent(p1);
		if (attachParent != null)
		{
			p2 = TransformToLayerPos(attachParent.localPosition);
			return true;
		}
		return false;
	}

	public bool GetPath(int p1, int p2, int p3, List<Vector2> p4)
	{
		if (p4 == null)
		{
			return false;
		}
		p4.Clear();
		if (m_waypointsRoot == null)
		{
			return false;
		}
		Transform transform = m_waypointsRoot.Find(p1.ToString());
		if (transform == null)
		{
			return false;
		}
		Transform transform2 = m_waypointsRoot.Find(p2.ToString());
		if (transform2 == null)
		{
			return false;
		}
		int siblingIndex = transform.GetSiblingIndex();
		int siblingIndex2 = transform2.GetSiblingIndex();
		int num = ((siblingIndex2 >= siblingIndex) ? 1 : (-1));
		if (siblingIndex == siblingIndex2)
		{
			p4.Add(TransformToLayerPos(transform.localPosition));
			return true;
		}
		switch (p3)
		{
		case 0:
		{
			for (int k = siblingIndex; k != siblingIndex2 && k >= 0 && k < m_waypointsRoot.childCount; k += num)
			{
				p4.Add(TransformToLayerPos(m_waypointsRoot.GetChild(k).localPosition));
			}
			p4.Add(TransformToLayerPos(m_waypointsRoot.GetChild(siblingIndex2).localPosition));
			break;
		}
		case 1:
		{
			int num4 = siblingIndex2;
			int num5 = siblingIndex2 - num;
			while (num5 != siblingIndex && num5 >= 0 && num5 < m_waypointsRoot.childCount)
			{
				if (m_waypointsRoot.GetChild(num5).name.StartsWith("stand"))
				{
					num4 = num5;
					break;
				}
				num5 -= num;
			}
			siblingIndex2 = num4;
			for (int j = siblingIndex; j != siblingIndex2 && j >= 0 && j < m_waypointsRoot.childCount; j += num)
			{
				p4.Add(TransformToLayerPos(m_waypointsRoot.GetChild(j).localPosition));
			}
			p4.Add(TransformToLayerPos(m_waypointsRoot.GetChild(siblingIndex2).localPosition));
			break;
		}
		case 2:
		{
			int num2 = siblingIndex2;
			int num3 = siblingIndex2 - num;
			while (num3 != siblingIndex && num3 >= 0 && num3 < m_waypointsRoot.childCount)
			{
				if (m_waypointsRoot.GetChild(num3).name.StartsWith("stand"))
				{
					num2 = num3;
					break;
				}
				num3 -= num;
			}
			siblingIndex = num2;
			for (int i = siblingIndex; i != siblingIndex2 && i >= 0 && i < m_waypointsRoot.childCount; i += num)
			{
				p4.Add(TransformToLayerPos(m_waypointsRoot.GetChild(i).localPosition));
			}
			p4.Add(TransformToLayerPos(m_waypointsRoot.GetChild(siblingIndex2).localPosition));
			break;
		}
		}
		return true;
	}

	public void DrawPath(List<Vector2> p1)
	{
	}

	private void InitLayer(RectTransform p1)
	{
		if (!(p1 == null))
		{
			Vector2 anchorMin = (p1.anchorMax = new Vector2(0f, 0.5f));
			p1.anchorMin = anchorMin;
			p1.pivot = new Vector2(0f, 0.5f);
		}
	}

	private void SetLayerPosX(RectTransform p1, float p2)
	{
		if (!(p1 == null))
		{
			float width = p1.rect.width;
			if (width <= viewportWidth)
			{
				float x = 0f - transform.parent.localPosition.x;
				p1.anchoredPosition = new Vector3(x, p1.anchoredPosition.y, 0f);
			}
			else
			{
				float x2 = (width - viewportWidth) * p2 * -1f - transform.parent.localPosition.x;
				p1.anchoredPosition = new Vector3(x2, p1.anchoredPosition.y, 0f);
			}
		}
	}

	private Vector3 TransformToLayerPos(Vector3 p1)
	{
		return m_centerLayer.InverseTransformPoint(m_waypointsRoot.TransformPoint(p1));
	}
}
