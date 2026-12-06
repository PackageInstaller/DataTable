using System;
using UnityEngine;

namespace GameLogic.UI;

[Serializable]
public sealed class StateBoxCollider : UIStateController.IState
{
	[SerializeField]
	private BoxCollider _collider;

	public Vector3 localPosition = Vector3.zero;

	public Vector3 center = Vector3.zero;

	public Vector3 size = Vector3.zero;

	public BoxCollider collider
	{
		get
		{
			return _collider;
		}
		set
		{
			if (value != _collider)
			{
				_collider = value;
				CopyComToData();
			}
		}
	}

	public override Component CopyComToData()
	{
		if ((bool)collider)
		{
			localPosition = collider.transform.localPosition;
			center = collider.center;
			size = collider.size;
		}
		return collider;
	}

	public override Component CopyDataToCom()
	{
		if ((bool)collider)
		{
			collider.gameObject.SetActive(enable);
			if (enable)
			{
				collider.transform.localPosition = localPosition;
				collider.center = center;
				collider.size = size;
			}
		}
		return collider;
	}

	public override Component DefauleHide()
	{
		if (collider != null)
		{
			collider.gameObject.SetActive(value: false);
		}
		return collider;
	}

	public override Component GetComponent()
	{
		return collider;
	}
}
