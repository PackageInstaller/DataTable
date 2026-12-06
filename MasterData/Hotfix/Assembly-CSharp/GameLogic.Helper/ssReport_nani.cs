using System;
using UnityEngine;

namespace GameLogic.Helper;

[Serializable]
public class ssReport_nani
{
	public string name = "";

	public int dungeonId;

	public bool auto;

	public int lineRead;

	public int lineTotal;

	private float _beginTime;

	public float TimeUse => Time.realtimeSinceStartup - _beginTime;

	public void Reset()
	{
		name = "";
		dungeonId = 0;
		auto = false;
		lineRead = 0;
		lineTotal = 0;
		_beginTime = Time.realtimeSinceStartup;
	}
}
