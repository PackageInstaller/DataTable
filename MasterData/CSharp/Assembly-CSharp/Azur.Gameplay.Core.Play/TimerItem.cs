using System;
using Azur.Gameplay.Log;

namespace Azur.Gameplay.Core.Play;

internal class TimerItem
{
	public int id;

	public float lastTime;

	public float interval;

	public int count = -1;

	public bool bPause;

	public OnTimer elapsed;

	public bool isRemoved;

	public string tag;

	public void Run(float deltaTime)
	{
		try
		{
			if (elapsed != null)
			{
				elapsed(deltaTime);
			}
		}
		catch (Exception ex)
		{
			MJLog.LogError("Timer Error! Timer name : {0} \n {1} \n {2}", tag, ex.Message, ex.StackTrace);
		}
	}

	public void Pause()
	{
		bPause = true;
	}

	public void Resume()
	{
		bPause = false;
	}

	public void Clear()
	{
		id = 0;
		tag = null;
		lastTime = 0f;
		interval = 0f;
		count = -1;
		bPause = false;
		elapsed = null;
		isRemoved = false;
	}
}
