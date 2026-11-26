using System;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur;

[Serializable]
public class PuzzleStateSubPlayerActive : PuzzleStateSubPlayerBase
{
	public GameObject activeObject;

	public override void Start()
	{
		base.Start();
		activeObject.SetActive(value: true);
	}

	public override void Stop()
	{
		base.Stop();
		activeObject.SetActive(value: false);
	}
}
