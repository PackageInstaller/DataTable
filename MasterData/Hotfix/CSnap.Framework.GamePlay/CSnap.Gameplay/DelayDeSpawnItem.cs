using System;
using UnityEngine;

namespace CSnap.Gameplay;

public class DelayDeSpawnItem
{
	public float T;

	public float t;

	public GameObject obj;

	public Action WhenDeSpawn;

	public void Reset()
	{
		T = 0f;
		t = 0f;
		obj = null;
		WhenDeSpawn = null;
	}
}
