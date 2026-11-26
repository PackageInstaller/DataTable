using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Lens.Gameplay.Managers;

public static class CharacterShaderUtility
{
	private const string CharacterPrefix = "Lens Render Pipeline/Character/";

	private const string CharacterWeaponPrefix = "Lens Render Pipeline/Character/Weapon";

	private const string CharacterLodWeaponPrefix = "Lens Render Pipeline/Character/LOD/Weapon";

	private const string CharacterExpressionName = "Lens Render Pipeline/Character/Expression";

	private const string TransparentToken = "Transparent";

	private static readonly Dictionary<int, CharacterShaderFlags> s_shaderFlags = new Dictionary<int, CharacterShaderFlags>(64);

	public static CharacterShaderFlags GetFlags(Material material)
	{
		if (!material)
		{
			return CharacterShaderFlags.None;
		}
		return GetFlags(material.shader);
	}

	public static CharacterShaderFlags GetFlags(Shader shader)
	{
		if (!shader)
		{
			return CharacterShaderFlags.None;
		}
		int instanceID = shader.GetInstanceID();
		if (s_shaderFlags.TryGetValue(instanceID, out var value))
		{
			return value;
		}
		value = ParseFlags(shader.name);
		s_shaderFlags.Add(instanceID, value);
		return value;
	}

	public static bool IsCharacterMaterialShader(Material material)
	{
		return IsCharacterMaterialShader(GetFlags(material));
	}

	public static bool IsCharacterMaterialShader(Shader shader)
	{
		return IsCharacterMaterialShader(GetFlags(shader));
	}

	public static bool IsCharacterMaterialShader(CharacterShaderFlags flags)
	{
		return HasFlag(flags, CharacterShaderFlags.Character);
	}

	public static bool IsCharacterWeaponShader(Material material)
	{
		return IsCharacterWeaponShader(GetFlags(material));
	}

	public static bool IsCharacterWeaponShader(Shader shader)
	{
		return IsCharacterWeaponShader(GetFlags(shader));
	}

	public static bool IsCharacterWeaponShader(CharacterShaderFlags flags)
	{
		return HasFlag(flags, CharacterShaderFlags.Weapon);
	}

	public static bool IsCharacterNonWeaponShader(Material material)
	{
		return IsCharacterNonWeaponShader(GetFlags(material));
	}

	public static bool IsCharacterNonWeaponShader(Shader shader)
	{
		return IsCharacterNonWeaponShader(GetFlags(shader));
	}

	public static bool IsCharacterNonWeaponShader(CharacterShaderFlags flags)
	{
		if (IsCharacterMaterialShader(flags))
		{
			return !IsCharacterWeaponShader(flags);
		}
		return false;
	}

	public static bool IsCharacterTransparentShader(Material material)
	{
		return IsCharacterTransparentShader(GetFlags(material));
	}

	public static bool IsCharacterTransparentShader(Shader shader)
	{
		return IsCharacterTransparentShader(GetFlags(shader));
	}

	public static bool IsCharacterTransparentShader(CharacterShaderFlags flags)
	{
		return HasFlag(flags, CharacterShaderFlags.Transparent);
	}

	public static bool IsCharacterExpressionShader(Material material)
	{
		return IsCharacterExpressionShader(GetFlags(material));
	}

	public static bool IsCharacterExpressionShader(Shader shader)
	{
		return IsCharacterExpressionShader(GetFlags(shader));
	}

	public static bool IsCharacterExpressionShader(CharacterShaderFlags flags)
	{
		return HasFlag(flags, CharacterShaderFlags.Expression);
	}

	public static bool IsCharacterOpaqueNonWeaponShader(Material material)
	{
		return IsCharacterOpaqueNonWeaponShader(GetFlags(material));
	}

	public static bool IsCharacterOpaqueNonWeaponShader(Shader shader)
	{
		return IsCharacterOpaqueNonWeaponShader(GetFlags(shader));
	}

	public static bool IsCharacterOpaqueNonWeaponShader(CharacterShaderFlags flags)
	{
		if (IsCharacterMaterialShader(flags))
		{
			return (flags & (CharacterShaderFlags.Weapon | CharacterShaderFlags.Transparent | CharacterShaderFlags.Expression)) == 0;
		}
		return false;
	}

	private static CharacterShaderFlags ParseFlags(string shaderName)
	{
		if (string.IsNullOrEmpty(shaderName) || !shaderName.StartsWith("Lens Render Pipeline/Character/", StringComparison.Ordinal))
		{
			return CharacterShaderFlags.None;
		}
		CharacterShaderFlags characterShaderFlags = CharacterShaderFlags.Character;
		if (shaderName.StartsWith("Lens Render Pipeline/Character/Weapon", StringComparison.Ordinal) || shaderName.StartsWith("Lens Render Pipeline/Character/LOD/Weapon", StringComparison.Ordinal))
		{
			characterShaderFlags |= CharacterShaderFlags.Weapon;
		}
		if (shaderName.IndexOf("Transparent", StringComparison.Ordinal) >= 0)
		{
			characterShaderFlags |= CharacterShaderFlags.Transparent;
		}
		if (shaderName == "Lens Render Pipeline/Character/Expression")
		{
			characterShaderFlags |= CharacterShaderFlags.Expression;
		}
		return characterShaderFlags;
	}

	[MethodImpl((MethodImplOptions)256)]
	private static bool HasFlag(CharacterShaderFlags flags, CharacterShaderFlags flag)
	{
		return (flags & flag) != 0;
	}
}
