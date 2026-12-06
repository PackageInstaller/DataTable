using System;
using Framework.Helper;
using Framework.Signal;
using GameLogic;
using UnityEngine;
using UnityEngine.UI;

public class GotBubblePosi : MonoBehaviour
{
	private static readonly string _CLONE = "(Clone)";

	private string charName;

	private void Awake()
	{
		string text = transform.parent.parent.parent.name;
		if (text.IndexOf(_CLONE, StringComparison.Ordinal) > -1)
		{
			charName = text.Replace(_CLONE, "");
		}
		Singleton<SignalManager>.Get().Subscribe<Signal_Scenario__getBubblePosi>(CallBack_GetPosi);
		Singleton<SignalManager>.Get().Subscribe<Signal_Scenario__setBubblePosi>(Callback_SetPosi);
		HiddenColor();
	}

	private void OnDestroy()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Scenario__getBubblePosi>(CallBack_GetPosi);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Scenario__setBubblePosi>(Callback_SetPosi);
	}

	private void CallBack_GetPosi(string inname, Action<Vector3> outPosi)
	{
		if (!(inname != charName))
		{
			Vector3 position = transform.position;
			outPosi(position);
		}
	}

	private void Callback_SetPosi(string inname, Vector2 posi)
	{
		if (!(inname != charName))
		{
			transform.localPosition = posi;
		}
	}

	private void HiddenColor()
	{
		GetComponent<RawImage>().enabled = false;
	}
}
