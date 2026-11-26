using System;
using System.Collections.Generic;
using Azur.Gameplay.Graph.Blueprint.RotateRing;
using Azur.Gameplay.Log;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.WorldPlayable.RotateRing;

public class RotateRingModule : IUpdatablePlayableModule, IPlayableModule, IClass
{
	private PlayableUnit _playableUnit;

	private Dictionary<int, int> m_Ctrls;

	private Dictionary<int, RotateRingItem> m_RingItems;

	public uint objIndex { get; set; }

	public int version { get; set; }

	PlayableUnit IPlayableModule.playableUnit
	{
		get
		{
			return _playableUnit;
		}
		set
		{
			_playableUnit = value;
		}
	}

	public bool isUnique { get; }

	public void OnReset()
	{
		_playableUnit = null;
		m_Ctrls = null;
		ClearRings();
	}

	private void ClearRings()
	{
		if (m_RingItems == null || m_RingItems.Count == 0)
		{
			return;
		}
		foreach (RotateRingItem value in m_RingItems.Values)
		{
			ClassManager.Free(value);
		}
		m_RingItems.Clear();
		m_RingItems = null;
	}

	public void OnCreate()
	{
	}

	public void OnPlayableStart()
	{
	}

	public void OnPlayableStop()
	{
	}

	public void RegisterOnStartEvent(Action<IPlayableModule> cb)
	{
	}

	public void UnregisterOnStartEvent(Action<IPlayableModule> cb)
	{
	}

	public void RegisterOnStopEvent(Action<IPlayableModule, bool> cb)
	{
	}

	public void UnregisterOnStopEvent(Action<IPlayableModule, bool> cb)
	{
	}

	public void OnUpdate(float deltaTime)
	{
	}

	public void OnWorldUpdate(float deltaTime)
	{
	}

	public void OnRenderUpdate(float deltaTime)
	{
	}

	public void InitArgs(List<RingConvertArg> args, List<int> ctrlArgs)
	{
		InitRings(args);
		InitCtrls(ctrlArgs);
	}

	private void InitRings(List<RingConvertArg> args)
	{
		m_RingItems = new Dictionary<int, RotateRingItem>();
		foreach (RingConvertArg arg in args)
		{
			RotateRingItem rotateRingItem = ClassManager.Get<RotateRingItem>();
			rotateRingItem.Init(arg);
			m_RingItems.Add(rotateRingItem.Id, rotateRingItem);
		}
	}

	private void InitCtrls(List<int> ctrlArgs)
	{
		m_Ctrls = new Dictionary<int, int>();
		int count = ctrlArgs.Count;
		if (count % 2 != 0)
		{
			MJLog.LogError("旋转石环机关：控制参数数量错误，必须成对出现：{0}", count, ELogModule.Playable);
			return;
		}
		for (int i = 0; i < count; i += 2)
		{
			m_Ctrls.Add(ctrlArgs.get_Item(i), ctrlArgs.get_Item(i + 1));
		}
	}

	public RotateRingItem GetRingByCtrl(int ctrlId)
	{
		if (!m_Ctrls.TryGetValue(ctrlId, out var value))
		{
			return null;
		}
		m_RingItems.TryGetValue(value, out var value2);
		return value2;
	}

	public RotateRingItem GetRingItem(int ringId)
	{
		m_RingItems.TryGetValue(ringId, out var value);
		return value;
	}

	public bool AllCorrect()
	{
		foreach (RotateRingItem value in m_RingItems.Values)
		{
			if (value.GetCorrectIndex() < 0)
			{
				return false;
			}
		}
		return true;
	}
}
