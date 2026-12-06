using System.Collections.Generic;
using UnityEngine;

internal class HotBehaviourUpdater
{
	private static List<HotBehaviour> updateHotBehaviours = new List<HotBehaviour>();

	private static List<HotBehaviour> lateUpdateHotBehaviours = new List<HotBehaviour>();

	private static List<HotBehaviour> fixedUpdateHotBehaviours = new List<HotBehaviour>();

	private static HotBehaviour[] _arrUpdates = null;

	private static HotBehaviour[] _arrLateUpdates = null;

	private static HotBehaviour[] _arrFixedUpdates = null;

	public static void PrintHotUpdateDetails()
	{
		Debug.LogError("---------------------正在update的热更脚本 BEGIN---------------------");
		for (int i = 0; i < _arrUpdates.Length; i++)
		{
			Debug.LogError(_arrUpdates[i].hotRef.hotBehaviourName, _arrUpdates[i].gameObject);
		}
		for (int j = 0; j < _arrLateUpdates.Length; j++)
		{
			Debug.LogError(_arrLateUpdates[j].hotRef.hotBehaviourName, _arrLateUpdates[j].gameObject);
		}
		for (int k = 0; k < _arrFixedUpdates.Length; k++)
		{
			Debug.LogError(_arrFixedUpdates[k].hotRef.hotBehaviourName, _arrFixedUpdates[k].gameObject);
		}
		Debug.LogError("---------------------正在update的热更脚本 END---------------------");
	}

	public static void ChangeList(HotUpdateType updateType, bool addOrRemove, HotBehaviour hot)
	{
		switch (updateType)
		{
		case HotUpdateType.Update:
			if (addOrRemove)
			{
				updateHotBehaviours.Add(hot);
			}
			else
			{
				hot.__canUpdate = false;
				updateHotBehaviours.Remove(hot);
			}
			_arrUpdates = null;
			break;
		case HotUpdateType.LateUpdate:
			if (addOrRemove)
			{
				lateUpdateHotBehaviours.Add(hot);
			}
			else
			{
				hot.__canLateUpdate = false;
				lateUpdateHotBehaviours.Remove(hot);
			}
			_arrLateUpdates = null;
			break;
		case HotUpdateType.FixedUpdate:
			if (addOrRemove)
			{
				fixedUpdateHotBehaviours.Add(hot);
			}
			else
			{
				hot.__canFixedUpdate = false;
				fixedUpdateHotBehaviours.Remove(hot);
			}
			_arrFixedUpdates = null;
			break;
		}
	}

	public static void HotUpdate()
	{
		if (_arrUpdates == null)
		{
			_arrUpdates = updateHotBehaviours.ToArray();
		}
		HotBehaviour[] arrUpdates = _arrUpdates;
		int num = arrUpdates.Length;
		if (num > 0)
		{
			for (int i = 0; i < num; i++)
			{
				HotBehaviour hotBehaviour = arrUpdates[i];
				if (hotBehaviour.__canUpdate)
				{
					hotBehaviour.Update();
				}
				else
				{
					hotBehaviour.__canUpdate = true;
				}
			}
		}
		HotLateUpdate();
	}

	private static void HotLateUpdate()
	{
		if (_arrLateUpdates == null)
		{
			_arrLateUpdates = lateUpdateHotBehaviours.ToArray();
		}
		HotBehaviour[] arrLateUpdates = _arrLateUpdates;
		int num = arrLateUpdates.Length;
		if (num <= 0)
		{
			return;
		}
		for (int i = 0; i < num; i++)
		{
			HotBehaviour hotBehaviour = arrLateUpdates[i];
			if (hotBehaviour.__canLateUpdate)
			{
				hotBehaviour.LateUpdate();
			}
			else
			{
				hotBehaviour.__canLateUpdate = true;
			}
		}
	}

	public static void HotFixedUpdate()
	{
		if (_arrFixedUpdates == null)
		{
			_arrFixedUpdates = fixedUpdateHotBehaviours.ToArray();
		}
		HotBehaviour[] arrFixedUpdates = _arrFixedUpdates;
		int num = arrFixedUpdates.Length;
		if (num <= 0)
		{
			return;
		}
		for (int i = 0; i < num; i++)
		{
			HotBehaviour hotBehaviour = arrFixedUpdates[i];
			if (hotBehaviour.__canFixedUpdate)
			{
				hotBehaviour.FixedUpdate();
			}
			else
			{
				hotBehaviour.__canFixedUpdate = true;
			}
		}
	}
}
