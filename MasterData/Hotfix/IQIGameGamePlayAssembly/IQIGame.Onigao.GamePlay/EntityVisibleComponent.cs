using System.Collections.Generic;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class EntityVisibleComponent : TReusableEvtComponent
{
	private GameObject _rootGameObject;

	private List<(Transform transform, Vector3 localPosition)> _nodePositions;

	public override uint MaxStore => 100u;

	public void Initialize(GameObject rootGameObject)
	{
		_rootGameObject = rootGameObject;
	}

	public void SetVisible(bool visible)
	{
		if (visible)
		{
			MoveBack();
		}
		else
		{
			MoveAway();
		}
	}

	private void MoveAway()
	{
		if (_rootGameObject == null)
		{
			return;
		}
		if (_nodePositions == null)
		{
			_nodePositions = new List<(Transform, Vector3)>();
		}
		foreach (Transform item in _rootGameObject.transform)
		{
			if (!IsRecorded(item))
			{
				_nodePositions.Add((item, item.localPosition));
				item.localPosition += GameGlobalConst.FarEnoughPosition;
			}
		}
	}

	private bool IsRecorded(Transform target)
	{
		for (int i = 0; i < _nodePositions.Count; i++)
		{
			if (_nodePositions.get_Item(i).Item1 == target)
			{
				return true;
			}
		}
		return false;
	}

	private void MoveBack()
	{
		if (_nodePositions == null)
		{
			return;
		}
		for (int i = 0; i < _nodePositions.Count; i++)
		{
			(Transform, Vector3) tuple = _nodePositions.get_Item(i);
			if (tuple.Item1 != null)
			{
				tuple.Item1.localPosition = tuple.Item2;
			}
		}
		_nodePositions.Clear();
	}

	public void Reset()
	{
		MoveBack();
		_rootGameObject = null;
	}

	protected override void OnDispose()
	{
		Reset();
		base.OnDispose();
	}

	public override void OnPoolReset()
	{
		Reset();
		_nodePositions = null;
	}
}
