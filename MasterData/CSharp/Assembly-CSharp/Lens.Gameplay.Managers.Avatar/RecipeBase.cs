using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

namespace Lens.Gameplay.Managers.Avatar;

public abstract class RecipeBase : ScriptableObject
{
	protected AvatarData.Recipe Recipe;

	protected bool cached;

	public string label;

	[Tooltip("This will be skipped when generating Addressable Groups. This can result in duplicate assets.")]
	public bool resourcesOnly;

	[NonSerialized]
	private static Type[] recipeFormats;

	public string AssignedLabel
	{
		get
		{
			if (string.IsNullOrEmpty(label))
			{
				return name;
			}
			return label;
		}
	}

	public abstract void Load(AvatarData.Recipe recipe, ContextBase context);

	public abstract void Save(AvatarData.Recipe recipe, ContextBase context);

	public abstract string GetInfo();

	public abstract byte[] GetBytes();

	public abstract void SetBytes(byte[] data);

	public override string ToString()
	{
		return GetInfo();
	}

	public virtual int GetTypeNameHash()
	{
		return AvatarUtils.StringToHash(GetType().Name);
	}

	public AvatarData.Recipe GetCachedRecipe(ContextBase context)
	{
		if (!cached || Recipe == null)
		{
			Recipe = new AvatarData.Recipe();
			Load(Recipe, context);
			cached = true;
		}
		return Recipe;
	}

	public static Type[] GetRecipeFormats()
	{
		if (recipeFormats == null)
		{
			List<Type> list = new List<Type>(20);
			Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies();
			for (int i = 0; i < assemblies.Length; i++)
			{
				Type[] types = assemblies[i].GetTypes();
				foreach (Type type in types)
				{
					if (type.IsSubclassOf(typeof(RecipeBase)) && !type.IsAbstract)
					{
						list.Add(type);
					}
				}
			}
			recipeFormats = list.ToArray();
		}
		return recipeFormats;
	}

	public static Type FindRecipeFormat(int typeNameHash)
	{
		Type[] array = GetRecipeFormats();
		foreach (Type type in array)
		{
			if (AvatarUtils.StringToHash(type.Name) == typeNameHash)
			{
				return type;
			}
		}
		return null;
	}
}
