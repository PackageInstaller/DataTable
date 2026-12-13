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

	public void SetNormalizedPosX(float _1)
	{
		if (!(transform.parent == null))
		{
			_1 = Mathf.Clamp01(_1);
			SetLayerPosX(m_bgLayer, _1);
			SetLayerPosX(m_centerLayer, _1);
			SetLayerPosX(m_frontLayer, _1);
		}
	}

	public Transform GetAttachParent(int _1)
	{
		if (m_waypointsRoot != null)
		{
			Transform transform = m_waypointsRoot.Find(_1.ToString());
			if (transform != null)
			{
				return transform;
			}
		}
		Debug.LogWarningFormat("[TianDiZhanJi]TianDiZhanJiStorySceneUIController GetAttachParent failed. SceneName={0}, waypoint={1}", sceneName, _1);
		return null;
	}

	public bool GetPosition(int _1, out Vector2 _1)
	{
		_1 = Vector3.zero;
		Transform attachParent = GetAttachParent(_1);
		if (attachParent != null)
		{
			_1 = TransformToLayerPos(attachParent.localPosition);
			return true;
		}
		return false;
	}

	public bool GetPath(int _1, int _1, int _1, List<Vector2> _1)
	{
		if (_1 == null)
		{
			return false;
		}
		_1.Clear();
		if (m_waypointsRoot == null)
		{
			return false;
		}
		Transform transform = m_waypointsRoot.Find(_1.ToString());
		if (transform == null)
		{
			return false;
		}
		Transform transform2 = m_waypointsRoot.Find(_1.ToString());
		if (transform2 == null)
		{
			return false;
		}
		int siblingIndex = transform.GetSiblingIndex();
		int siblingIndex2 = transform2.GetSiblingIndex();
		int num = ((siblingIndex2 >= siblingIndex) ? 1 : (-1));
		if (siblingIndex == siblingIndex2)
		{
			_1.Add(TransformToLayerPos(transform.localPosition));
			return true;
		}
		switch (_1)
		{
		case 0:
		{
			for (int k = siblingIndex; k != siblingIndex2 && k >= 0 && k < m_waypointsRoot.childCount; k += num)
			{
				_1.Add(TransformToLayerPos(m_waypointsRoot.GetChild(k).localPosition));
			}
			_1.Add(TransformToLayerPos(m_waypointsRoot.GetChild(siblingIndex2).localPosition));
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
				_1.Add(TransformToLayerPos(m_waypointsRoot.GetChild(j).localPosition));
			}
			_1.Add(TransformToLayerPos(m_waypointsRoot.GetChild(siblingIndex2).localPosition));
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
				_1.Add(TransformToLayerPos(m_waypointsRoot.GetChild(i).localPosition));
			}
			_1.Add(TransformToLayerPos(m_waypointsRoot.GetChild(siblingIndex2).localPosition));
			break;
		}
		}
		return true;
	}

	public void DrawPath(List<Vector2> _1)
	{
	}

	private void InitLayer(RectTransform _1)
	{
		if (!(_1 == null))
		{
			Vector2 anchorMin = (_1.anchorMax = new Vector2(0f, 0.5f));
			_1.anchorMin = anchorMin;
			_1.pivot = new Vector2(0f, 0.5f);
		}
	}

	private void SetLayerPosX(RectTransform _1, float _1)
	{
		if (!(_1 == null))
		{
			float width = _1.rect.width;
			if (width <= viewportWidth)
			{
				float x = 0f - transform.parent.localPosition.x;
				_1.anchoredPosition = new Vector3(x, _1.anchoredPosition.y, 0f);
			}
			else
			{
				float x2 = (width - viewportWidth) * _1 * -1f - transform.parent.localPosition.x;
				_1.anchoredPosition = new Vector3(x2, _1.anchoredPosition.y, 0f);
			}
		}
	}

	private Vector3 TransformToLayerPos(Vector3 _1)
	{
		return m_centerLayer.InverseTransformPoint(m_waypointsRoot.TransformPoint(_1));
	}
}
