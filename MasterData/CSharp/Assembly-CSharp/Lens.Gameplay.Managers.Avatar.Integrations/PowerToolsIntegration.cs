using System;
using System.Reflection;
using UnityEngine;

namespace Lens.Gameplay.Managers.Avatar.Integrations;

public static class PowerToolsIntegration
{
	private static Type powerPackPersistance;

	private static Type umaEditorAvatarType;

	private static Type GetPowerPackPersistanceType()
	{
		if (powerPackPersistance == null)
		{
			Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies();
			for (int i = 0; i < assemblies.Length; i++)
			{
				powerPackPersistance = assemblies[i].GetType("PowerTools.PowerPackPersistance");
				if (powerPackPersistance != null)
				{
					break;
				}
			}
		}
		return powerPackPersistance;
	}

	private static Type GetUMAEditorAvatarType()
	{
		if (umaEditorAvatarType == null)
		{
			Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies();
			for (int i = 0; i < assemblies.Length; i++)
			{
				umaEditorAvatarType = assemblies[i].GetType("PowerTools.UMAEditorAvatar");
				if (umaEditorAvatarType != null)
				{
					break;
				}
			}
		}
		return umaEditorAvatarType;
	}

	private static UnityEngine.Object GetPowerPackPersistanceInstance()
	{
		return GetPowerPackPersistanceType().GetMethod("GetInstance", BindingFlags.Static | BindingFlags.Public).Invoke(null, null) as UnityEngine.Object;
	}

	private static void ReleasePowerPackPersistanceInstance(UnityEngine.Object instance)
	{
		powerPackPersistance.GetMethod("Release").Invoke(instance, null);
	}

	public static bool HasPowerTools()
	{
		return GetPowerPackPersistanceType() != null;
	}

	public static GameObject GetPreview(RecipeBase recipeBase)
	{
		return GameObject.Find("PowerTools_" + recipeBase.name);
	}

	public static bool HasPreview(RecipeBase recipeBase)
	{
		return GetPreview(recipeBase) != null;
	}

	public static void Show(RecipeBase recipeBase)
	{
		DynamicAvatar dynamicAvatar = new GameObject("PowerTools_" + recipeBase.name)
		{
			hideFlags = (HideFlags.HideInHierarchy | HideFlags.HideInInspector)
		}.AddComponent<DynamicAvatar>();
		dynamicAvatar.recipe = recipeBase;
		MethodInfo method = GetPowerPackPersistanceType().GetMethod("ShowAvatar", new Type[1] { typeof(AvatarBase) });
		UnityEngine.Object powerPackPersistanceInstance = GetPowerPackPersistanceInstance();
		method.Invoke(powerPackPersistanceInstance, new object[1] { dynamicAvatar });
		ReleasePowerPackPersistanceInstance(powerPackPersistanceInstance);
		SetAvatarDestroyParent(dynamicAvatar, destroyParent: true);
	}

	private static void SetAvatarDestroyParent(DynamicAvatar avatar, bool destroyParent)
	{
		Type uMAEditorAvatarType = GetUMAEditorAvatarType();
		Component componentInChildren = avatar.GetComponentInChildren(uMAEditorAvatarType);
		uMAEditorAvatarType.GetField("destroyParent").SetValue(componentInChildren, destroyParent);
	}

	public static void Hide(RecipeBase recipeBase)
	{
		DynamicAvatar component = GetPreview(recipeBase).GetComponent<DynamicAvatar>();
		MethodInfo method = GetPowerPackPersistanceType().GetMethod("HideAvatar", new Type[1] { typeof(AvatarBase) });
		UnityEngine.Object powerPackPersistanceInstance = GetPowerPackPersistanceInstance();
		method.Invoke(powerPackPersistanceInstance, new object[1] { component });
		ReleasePowerPackPersistanceInstance(powerPackPersistanceInstance);
	}

	public static void Refresh(RecipeBase recipeBase)
	{
		DynamicAvatar component = GetPreview(recipeBase).GetComponent<DynamicAvatar>();
		Type powerPackPersistanceType = GetPowerPackPersistanceType();
		SetAvatarDestroyParent(component, destroyParent: false);
		MethodInfo method = powerPackPersistanceType.GetMethod("HideAvatar", new Type[1] { typeof(AvatarBase) });
		UnityEngine.Object powerPackPersistanceInstance = GetPowerPackPersistanceInstance();
		method.Invoke(powerPackPersistanceInstance, new object[1] { component });
		powerPackPersistanceType.GetMethod("ShowAvatar", new Type[1] { typeof(AvatarBase) }).Invoke(powerPackPersistanceInstance, new object[1] { component });
		SetAvatarDestroyParent(component, destroyParent: true);
		ReleasePowerPackPersistanceInstance(powerPackPersistanceInstance);
	}

	public static void HideAll()
	{
		Type powerPackPersistanceType = GetPowerPackPersistanceType();
		UnityEngine.Object powerPackPersistanceInstance = GetPowerPackPersistanceInstance();
		powerPackPersistanceType.GetMethod("HideAll").Invoke(powerPackPersistanceInstance, null);
		ReleasePowerPackPersistanceInstance(powerPackPersistanceInstance);
	}
}
