using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

namespace Lens.Gameplay.Managers.Avatar;

[Serializable]
public class AvatarMaterialPropertyBlock : ISerializationCallbackReceiver
{
	public bool alwaysUpdate;

	public static string[] PropertyTypeStrings = new string[0];

	public static List<Type> availableTypes = new List<Type>();

	public List<PropertyHolder> serializedProperties;

	public List<AvatarProperty> shaderProperties = new List<AvatarProperty>();

	public static void CheckInitialize()
	{
		if (PropertyTypeStrings.Length == 0)
		{
			availableTypes = GetPropertyTypes();
			PropertyTypeStrings = new string[availableTypes.Count];
			for (int i = 0; i < availableTypes.Count; i++)
			{
				PropertyTypeStrings[i] = availableTypes.get_Item(i).ToString();
			}
		}
	}

	public AvatarMaterialPropertyBlock()
	{
		CheckInitialize();
	}

	public static List<Type> GetPropertyTypes()
	{
		List<Type> list = new List<Type>();
		Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies();
		for (int i = 0; i < assemblies.Length; i++)
		{
			Type[] types = assemblies[i].GetTypes();
			foreach (Type type in types)
			{
				if (typeof(AvatarProperty).IsAssignableFrom(type) && !type.IsInterface && !type.IsAbstract)
				{
					list.Add(type);
				}
			}
		}
		return list;
	}

	public void Validate()
	{
		if (shaderProperties == null)
		{
			shaderProperties = new List<AvatarProperty>();
		}
	}

	public void AddProperty(AvatarProperty property)
	{
		if (shaderProperties == null)
		{
			shaderProperties = new List<AvatarProperty>();
		}
		shaderProperties.Add(property);
	}

	public AvatarProperty AddProperty(Type propertyType, string propertyName)
	{
		AvatarProperty avatarProperty = Activator.CreateInstance(propertyType) as AvatarProperty;
		avatarProperty.name = propertyName;
		AddProperty(avatarProperty);
		return avatarProperty;
	}

	public AvatarProperty AddProperty<t>(string propertyName)
	{
		AvatarProperty avatarProperty = Activator.CreateInstance<t>() as AvatarProperty;
		avatarProperty.name = propertyName;
		AddProperty(avatarProperty);
		return avatarProperty;
	}

	public void OnBeforeSerialize()
	{
		if (shaderProperties == null)
		{
			return;
		}
		serializedProperties = new List<PropertyHolder>();
		foreach (AvatarProperty shaderProperty in shaderProperties)
		{
			if (shaderProperty != null)
			{
				serializedProperties.Add(new PropertyHolder(shaderProperty));
			}
		}
	}

	public void OnAfterDeserialize()
	{
		if (serializedProperties == null)
		{
			return;
		}
		shaderProperties = new List<AvatarProperty>();
		foreach (PropertyHolder serializedProperty in serializedProperties)
		{
			AddProperty(serializedProperty.property);
		}
	}
}
