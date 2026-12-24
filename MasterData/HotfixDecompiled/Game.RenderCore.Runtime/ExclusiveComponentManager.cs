public class ExclusiveComponentManager<T> where T : IStaticComponentPriority
{
	private T currentActiveComponent;

	private List<T> allComponents = new List<T>();

	public void RegisterComponent(T component)
	{
		if (!allComponents.Contains(component))
		{
			allComponents.Add(component);
			ActivateComponent();
		}
	}

	public void UnregisterComponent(T component)
	{
		allComponents.Remove(component);
		if (currentActiveComponent != null && currentActiveComponent.Equals(component))
		{
			currentActiveComponent = default;
			ActivateComponent();
		}
	}

	public void updateChildList()
	{
		foreach (T item in allComponents.ToList())
		{
			if (item == null || (item != null && !item.activeInHierarchy))
			{
				EnableComBeforeRemove(item);
				allComponents.Remove(item);
			}
		}
	}

	private void EnableComBeforeRemove(T com)
	{
		if (com is GlobalLightingManager globalLightingManager)
		{
			((Behaviour)(globalLightingManager)).enabled = (((byte)(1))) != 0;
		}
		if (com is BattleSceneHelper battleSceneHelper)
		{
			((Behaviour)(battleSceneHelper)).enabled = (((byte)(1))) != 0;
		}
		if (com is PrefabLightmapData prefabLightmapData)
		{
			((Behaviour)(prefabLightmapData)).enabled = (((byte)(1))) != 0;
		}
		if (com is FogManager fogManager)
		{
			((Behaviour)(fogManager)).enabled = (((byte)(1))) != 0;
		}
		if (com is CharMaterialGlobalController charMaterialGlobalController)
		{
			((Behaviour)(charMaterialGlobalController)).enabled = (((byte)(1))) != 0;
		}
	}

	private void ActivateComponent()
	{
		updateChildList();
		T val = currentActiveComponent;
		foreach (T allComponent in allComponents)
		{
			if (val == null)
			{
				val = allComponent;
			}
			else if (allComponent.Priority >= val.Priority)
			{
				val = allComponent;
			}
		}
		foreach (T allComponent2 in allComponents)
		{
			if (allComponent2 != null && allComponent2.InstanceId != val.InstanceId)
			{
				SetComponentActive(allComponent2, allComponent2.InstanceId == val.InstanceId, (byte)(0) != 0);
			}
		}
		SetComponentActive(val, (byte)(1) != 0, (byte)ExprUtility.Multiply((-1691519837), (0)) != 0);
		currentActiveComponent = val;
	}

	public T GetActiveComponent()
	{
		return currentActiveComponent;
	}

	private void SetComponentActive(T component, bool isActive, bool isManagerSet = false)
	{
		if (component is GlobalLightingManager globalLightingManager && (UnityEngine.Object)(globalLightingManager) != (UnityEngine.Object)(null))
		{
			((Behaviour)(globalLightingManager)).enabled = ((isActive ? ((byte)1) : ((byte)0))) != 0;
		}
		if (component is BattleSceneHelper battleSceneHelper && (UnityEngine.Object)(battleSceneHelper) != (UnityEngine.Object)(null))
		{
			((Behaviour)(battleSceneHelper)).enabled = ((isActive ? ((byte)1) : ((byte)0))) != 0;
		}
		if (component is PrefabLightmapData prefabLightmapData && (UnityEngine.Object)(prefabLightmapData) != (UnityEngine.Object)(null))
		{
			((Behaviour)(prefabLightmapData)).enabled = ((isActive ? ((byte)1) : ((byte)0))) != 0;
		}
		if (component is FogManager fogManager && (UnityEngine.Object)(fogManager) != (UnityEngine.Object)(null))
		{
			((Behaviour)(fogManager)).enabled = ((isActive ? ((byte)1) : ((byte)0))) != 0;
		}
		if (component is CharMaterialGlobalController charMaterialGlobalController && (UnityEngine.Object)(charMaterialGlobalController) != (UnityEngine.Object)(null))
		{
			if (isActive)
			{
				((CharMaterialGlobalController)(charMaterialGlobalController)).UpdateShaderValues((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
			}
			else
			{
				((CharMaterialGlobalController)(charMaterialGlobalController)).ResetShaderValues();
			}
			((Behaviour)(charMaterialGlobalController)).enabled = ((isActive ? ((byte)1) : ((byte)0))) != 0;
		}
	}
}
