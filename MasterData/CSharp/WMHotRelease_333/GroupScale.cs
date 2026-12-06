using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

public class GroupScale : HotBehaviour
{
	public float delay;

	public float duration = 1f;

	public DefineNoHot.Ease ease = DefineNoHot.Ease.Linear;

	private List<Transform> _transforms = new List<Transform>();

	private List<Vector3> _originalScale = new List<Vector3>();

	private void Awake()
	{
		for (int i = 0; i < transform.childCount; i++)
		{
			Transform child = transform.GetChild(i);
			_transforms.Add(child);
			_originalScale.Add(child.localScale);
		}
	}

	private void OnEnable()
	{
		for (int i = 0; i < transform.childCount; i++)
		{
			Transform child = transform.GetChild(i);
			child.localScale = new Vector3(_originalScale.get_Item(i).x, 0f, _originalScale.get_Item(i).z);
			Vector3 endValue = _originalScale.get_Item(i);
			child.DOScale(endValue, duration).SetEase((Ease)ease).SetDelay(delay);
		}
	}

	private void OnDisable()
	{
	}
}
