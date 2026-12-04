using CSnap.UIFramework;
using UnityEngine;

namespace CSnap.Client;

public class AnyInputGetPanelController : APanelController
{
	protected override void OnOpen()
	{
		AddUpdate();
	}

	protected override void OnClose()
	{
		RemoveUpdate();
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
	}

	protected override void OnUpdate()
	{
		base.OnUpdate();
		if (Input.touchCount > 0)
		{
			DoAction();
		}
	}

	protected virtual void DoAction()
	{
	}
}
