using System;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.GameAOT;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class PuzzlePartsBehaviorController : MonoBehaviour
{
	public PuzzleBehaviorController controller;

	public int cid;

	public ExImage icon;

	public ExButton button;

	private Action<int> _onAction;

	public ExToggle toggle;

	public GameObject lockGameObject;

	public GameObject unlockGameObject;

	private void OnEnable()
	{
		if ((bool)button)
		{
			button.onClick.RemoveAllListeners();
			button.AddClickEvent(OnClick);
		}
		if ((bool)toggle)
		{
			toggle.onValueChanged.RemoveAllListeners();
			toggle.onValueChanged.AddListener(OnToggle);
		}
	}

	public void Register(Action<int> action)
	{
		_onAction = action;
	}

	private void OnClick()
	{
		_onAction?.Invoke(cid);
	}

	private void OnToggle(bool isOn)
	{
		if (isOn)
		{
			_onAction?.Invoke(cid);
		}
	}
}
