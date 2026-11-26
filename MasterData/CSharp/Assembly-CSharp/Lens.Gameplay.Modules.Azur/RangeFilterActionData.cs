using System;
using System.Collections.Generic;
using Azur.Gameplay.WorldAbility.Ecology;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur;

public class RangeFilterActionData : EcologyDataBase
{
	public int configId;

	public Action<List<int>> entityCallback;

	public Action<List<Vector3>> movePosCallback;

	public Action<List<Vector3>> moveRotCallback;

	public Action<List<Vector3>> allMovePosCallback;

	public Action<List<Vector3>> allMoveRotCallback;

	public Action<int, bool> finishCallback;

	public int index;

	public int minCount;

	public int maxCount;

	public float intervalTime;

	public float timeOut;

	protected override void OnRelease()
	{
		configId = 0;
		entityCallback = null;
		movePosCallback = null;
		moveRotCallback = null;
		allMovePosCallback = null;
		allMoveRotCallback = null;
		finishCallback = null;
		intervalTime = 0f;
		timeOut = 0f;
	}

	protected override EcologyActionType OnGetEcologyActionType()
	{
		return EcologyActionType.RangeFilterAction;
	}
}
