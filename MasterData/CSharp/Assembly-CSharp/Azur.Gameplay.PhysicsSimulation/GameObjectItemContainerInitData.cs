using UnityEngine;

namespace Azur.Gameplay.PhysicsSimulation;

public class GameObjectItemContainerInitData : ItemContainerInitDataBase
{
	public GameObject gameObject;

	public override void OnReset()
	{
		base.OnReset();
		gameObject = null;
	}

	public override string ToString()
	{
		string text = $"{GetType()}: gameObject:{gameObject},itemDatas:";
		foreach (RangeItemInitDataBase itemData in itemDatas)
		{
			text += $"\n{itemData}";
		}
		return text;
	}
}
