using System;
using GameLogic.Helper;
using UnityEngine;

public class DEffect_ButtonGroup : MonoBehaviour
{
	public GameObject[] selects;

	public GameObject[] unselects;

	private int _index;

	private void Awake()
	{
		_index = 0;
		Init();
	}

	public void SwitchTo(int index, Action finish = null)
	{
		if (index < 0 || index >= selects.Length)
		{
			return;
		}
		if (_index == index)
		{
			if (index < selects.Length)
			{
				GLMisc.SetActive(selects[index], in_enable: true);
				GLMisc.SetActive(unselects[index], in_enable: false);
			}
			finish?.Invoke();
			return;
		}
		if (index < selects.Length)
		{
			selects[index].transform.localPosition = new Vector3(0f, -300f, 0f);
			GLMisc.SetActive(selects[index], in_enable: true);
			GLMisc.SetActive(unselects[index], in_enable: false);
		}
		TweenTransform component = selects[index].GetComponent<TweenTransform>();
		GLMisc.SetActive(selects[_index], in_enable: false);
		GLMisc.SetActive(unselects[_index], in_enable: true);
		component.ResetToBeginning();
		component.PlayForward();
		_index = index;
	}

	private void Init()
	{
		for (int i = 0; i < selects.Length; i++)
		{
			GLMisc.SetActive(selects[i], i == _index);
			GLMisc.SetActive(unselects[i], i != _index);
		}
	}
}
