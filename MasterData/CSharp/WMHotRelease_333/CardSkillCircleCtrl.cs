using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class CardSkillCircleCtrl : HotBehaviour
{
	public GameObject CircleCenter;

	private List<GameObject> _itemList;

	private int _index;

	private float _angle = 30f;

	private float _radius = 100f;

	private WMCallBackInt _callback;

	public void Init(List<GameObject> itemList, int index, float angle, float radius, WMCallBackInt callback)
	{
		_itemList = itemList;
		_index = index;
		_angle = angle;
		_radius = radius;
		_callback = callback;
		RefreshPos(_index);
	}

	private void RefreshPos(int index)
	{
		int num = 1;
		_index = index;
		_itemList.get_Item(_index).transform.localPosition = new Vector3(_radius, 0f, 0f);
		for (int num2 = _index - num; num2 >= 0; num2--)
		{
			float f = _angle * (float)num * ((float)Math.PI / 180f);
			_itemList.get_Item(num2).transform.localPosition = new Vector3(_radius * Mathf.Cos(f), _radius * Mathf.Sin(f), 0f);
			_itemList.get_Item(num2).transform.localScale = new Vector3(1f - 0.1f * (float)num, 1f - 0.1f * (float)num, 0f);
			num++;
		}
		num = 1;
		for (int i = _index + num; i < _itemList.Count; i++)
		{
			float f2 = (0f - _angle) * (float)num * ((float)Math.PI / 180f);
			_itemList.get_Item(i).transform.localPosition = new Vector3(_radius * Mathf.Cos(f2), _radius * Mathf.Sin(f2), 0f);
			_itemList.get_Item(i).transform.localScale = new Vector3(1f - 0.1f * (float)num, 1f - 0.1f * (float)num, 0f);
			num++;
		}
		if (_callback != null)
		{
			_callback(_index);
		}
	}

	private void OnBeginDrag(PointerEventData eventData)
	{
	}

	private void OnDrag(PointerEventData eventData)
	{
		float num = float.PositiveInfinity;
		for (int i = 0; i < _itemList.Count; i++)
		{
			_itemList.get_Item(i).transform.RotateAround(CircleCenter.transform.position, Vector3.forward, 0.1f * eventData.delta.y);
			_itemList.get_Item(i).transform.localRotation = Quaternion.Euler(Vector3.zero);
			float num2 = Vector3.Magnitude(_itemList.get_Item(i).transform.localPosition - new Vector3(_radius, 0f, 0f));
			if (num > num2)
			{
				num = num2;
				_index = i;
			}
		}
		int num3 = 1;
		_itemList.get_Item(_index).transform.localScale = new Vector3(1f, 1f, 0f);
		for (int num4 = _index - num3; num4 >= 0; num4--)
		{
			_itemList.get_Item(num4).transform.localScale = new Vector3(1f - 0.1f * (float)num3, 1f - 0.1f * (float)num3, 0f);
			num3++;
		}
		num3 = 1;
		for (int j = _index + num3; j < _itemList.Count; j++)
		{
			_itemList.get_Item(j).transform.localScale = new Vector3(1f - 0.1f * (float)num3, 1f - 0.1f * (float)num3, 0f);
			num3++;
		}
	}

	private void OnEndDrag(PointerEventData eventData)
	{
		RefreshPos(_index);
	}
}
