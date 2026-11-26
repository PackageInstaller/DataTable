using System;
using System.Collections.Generic;
using Lens.Framework;

namespace Azur.Gameplay.PhysicsSimulation;

public abstract class ItemContainerInitDataBase : IClass
{
	public Action<RangeDetectorBase> onDetectorEnter;

	public Action<RangeDetectorBase> onDetectorExit;

	public Action<RangeDetectorBase> onDetectorStay;

	public List<RangeItemInitDataBase> itemDatas = new List<RangeItemInitDataBase>();

	public uint objIndex { get; set; }

	public int version { get; set; }

	public virtual void OnReset()
	{
		onDetectorEnter = null;
		onDetectorExit = null;
		onDetectorStay = null;
		itemDatas.Clear();
	}

	public override string ToString()
	{
		string text = $"{GetType()}: itemDatas:";
		foreach (RangeItemInitDataBase itemData in itemDatas)
		{
			text += $"\n{itemData}";
		}
		return text;
	}
}
