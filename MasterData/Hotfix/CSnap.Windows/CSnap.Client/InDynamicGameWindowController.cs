using CSnap.UIFramework;
using UnityEngine;

namespace CSnap.Client;

public class InDynamicGameWindowController : AWindowController
{
	private MonoInDynamicGameWindowController monoData;

	protected override void OnOpen()
	{
	}

	protected override void OnClose()
	{
		Debug.Log("==================InDynamicGameWindowController===================");
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
	}

	protected override void OnReset()
	{
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoInDynamicGameWindowController>();
		}
	}

	protected override void AddListeners()
	{
	}

	protected override void RemoveListeners()
	{
	}
}
