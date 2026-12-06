using System;
using System.Collections.Generic;
using GameLogic.Helper;
using UnityEngine;

public class DEffect_ToggleGroup : MonoBehaviour
{
	public List<Transform> _toggleList;

	private int _index;

	private void Awake()
	{
		_index = 0;
		Init();
	}

	public void SwitchTo(int index, Action finish = null)
	{
		if (index >= 0 && index < _toggleList.Count)
		{
			_index = index;
			SetToggleSelect();
			finish?.Invoke();
		}
	}

	private void Init()
	{
		SetToggleSelect();
	}

	private void SetToggleSelect()
	{
		for (int i = 0; i < _toggleList.Count; i++)
		{
			GLMisc.SetActive(_toggleList.get_Item(i), "Select", _index == i);
			GLMisc.SetActive(_toggleList.get_Item(i), "UnSelect", _index != i);
		}
	}
}
