using System;
using UnityEngine;

namespace GameLogic.UI;

[Serializable]
public sealed class StateTransform : UIStateController.IState
{
	[SerializeField]
	private Transform _rectTransform;

	public Vector3 position = Vector3.zero;

	public Vector3 rotation = Vector3.zero;

	public Vector3 scale = Vector3.zero;

	public Transform transform
	{
		get
		{
			return _rectTransform;
		}
		set
		{
			if (value != _rectTransform)
			{
				_rectTransform = value;
				CopyComToData();
			}
		}
	}

	public override Component CopyComToData()
	{
		if ((bool)transform)
		{
			position = transform.position;
			rotation = transform.localRotation.eulerAngles;
			scale = transform.localScale;
		}
		return transform;
	}

	public override Component CopyDataToCom()
	{
		if ((bool)transform)
		{
			transform.gameObject.SetActive(enable);
			if (enable)
			{
				transform.position = position;
				transform.localRotation = Quaternion.Euler(rotation);
				transform.localScale = scale;
			}
		}
		return transform;
	}

	public override Component DefauleHide()
	{
		if (transform != null)
		{
			transform.gameObject.SetActive(value: false);
		}
		return transform;
	}

	public override Component GetComponent()
	{
		return transform;
	}
}
