using System;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur;

internal sealed class StaminaChestSpawnContext
{
	public uint boxId;

	public int graphOwnerRid;

	public int updateTimerId;

	public int timeoutTimerId;

	public Action onComplete;

	public bool isInvoked;

	public bool isCancelled;

	public GameObject attachGo;
}
