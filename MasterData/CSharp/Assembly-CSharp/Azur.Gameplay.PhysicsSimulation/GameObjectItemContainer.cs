using Lens.Framework.Core;
using Lens.Framework.Extension;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Azur.Gameplay.PhysicsSimulation;

public class GameObjectItemContainer : RangeItemContainerBase
{
	public override bool isValid => gameObject;

	public override Transform transform => gameObject.transform;

	public GameObject gameObject { get; private set; }

	public override string typeName => "GameObjectItemContainer";

	public override string ToString()
	{
		string text = $"{typeName}: sid:{sid}-gameObject:{gameObject}-items:";
		if (m_Items != null && m_Items.Count > 0)
		{
			foreach (IRangeItem item in m_Items)
			{
				text += $"\n{item}";
			}
		}
		else
		{
			text += "NONE";
		}
		return text;
	}

	public override void OnReset()
	{
		if (gameObject != null)
		{
			gameObject.RemoveComponentIfExists<RangeItemEventDispatcher>();
		}
		gameObject = null;
		base.OnReset();
	}

	protected override bool OnInit(ItemContainerInitDataBase data)
	{
		if (!(data is GameObjectItemContainerInitData { gameObject: not null } gameObjectItemContainerInitData))
		{
			return false;
		}
		gameObject = gameObjectItemContainerInitData.gameObject;
		RangeItemEventDispatcher orAddComponent = gameObject.GetOrAddComponent<RangeItemEventDispatcher>();
		orAddComponent.onEnable = OnGameObjectEnable;
		orAddComponent.onDisable = OnGameObjectDisable;
		orAddComponent.onDestroy = OnGameObjectDestroy;
		return true;
	}

	private void OnGameObjectEnable()
	{
		TriggerCallback component = gameObject.GetComponent<TriggerCallback>();
		if (!(component != null) || component.enabled)
		{
			SetActive(active: true);
		}
	}

	private void OnGameObjectDisable()
	{
		SetActive(active: false);
	}

	private void OnGameObjectDestroy()
	{
		Singleton<PhysicsSimulationManager>.Instance.UnregisterRangeItemContainer(sid);
	}
}
