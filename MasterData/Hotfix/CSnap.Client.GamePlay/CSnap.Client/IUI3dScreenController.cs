using System;
using UnityEngine;

namespace CSnap.Client;

public interface IUI3dScreenController
{
	new e3dUIScreenId GetType();

	uint GetTypeId();

	void Open(uint entityId, bool immediatley = false);

	void Close(Action<GameObject> closeCallback, bool immediatley = false);

	void Show(bool immediatley = false);

	void Hide(Action<GameObject> hideCallback, bool immediatley = false);

	void SetEnabled(bool isEnable);
}
