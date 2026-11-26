using System;
using UnityEngine;

namespace Assets.Scripts.Gameplay.UI;

public class TimeDelay : MonoBehaviour
{
	public float DelayTime = 2f;

	public float DelayAnimTime = 1f;

	private const string CloseName = "OnClose";

	private const string AnimName = "OnAnim";

	public Action Call;

	public Action AnimCall;

	public void Clear()
	{
		CancelInvoke("OnClose");
		CancelInvoke("OnAnim");
	}

	private void OnDisable()
	{
		Clear();
	}

	private void OnEnable()
	{
		Invoke("OnAnim", DelayAnimTime);
		Invoke("OnClose", DelayTime);
	}

	private void OnAnim()
	{
		if (AnimCall != null)
		{
			AnimCall();
		}
	}

	private void OnClose()
	{
		gameObject.SetActive(value: false);
		if (Call != null)
		{
			Call();
		}
	}
}
