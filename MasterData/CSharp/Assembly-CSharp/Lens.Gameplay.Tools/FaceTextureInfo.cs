using System;
using UnityEngine;

namespace Lens.Gameplay.Tools;

[Serializable]
public struct FaceTextureInfo : IEquatable<FaceTextureInfo>, IComparable<FaceTextureInfo>
{
	public string body;

	public string character;

	public string part;

	public int index;

	public Vector4 st;

	private string m_path;

	public string Path
	{
		get
		{
			if (string.IsNullOrEmpty(m_path))
			{
				m_path = $"Assets/ResourcesAssets/Character/Expression/Human/{body}/{character}/{part}/tex_{index}.tga";
				if (body.ToLower() == "common")
				{
					m_path = $"Assets/ResourcesAssets/Character/Expression/Human/{body}/{part}/tex_{index}.tga";
				}
			}
			return m_path;
		}
	}

	public bool IsValid()
	{
		if (string.IsNullOrEmpty(body))
		{
			return false;
		}
		if (string.IsNullOrEmpty(character))
		{
			return false;
		}
		if (string.IsNullOrEmpty(part))
		{
			return false;
		}
		if (index < 0)
		{
			return false;
		}
		return true;
	}

	public bool Equals(FaceTextureInfo other)
	{
		if (body == other.body && character == other.character && part == other.part)
		{
			return index == other.index;
		}
		return false;
	}

	public override string ToString()
	{
		return $"body{body}, character:{character}, part:{part}, index:{index}, st:{st}, path:{Path};";
	}

	public override int GetHashCode()
	{
		return (((17 * 31 + (body?.GetHashCode() ?? 0)) * 31 + (character?.GetHashCode() ?? 0)) * 31 + (part?.GetHashCode() ?? 0)) * 31 + index.GetHashCode();
	}

	public int CompareTo(FaceTextureInfo other)
	{
		int num = body.CompareTo(other.body);
		if (num == 0)
		{
			num = character.CompareTo(other.character);
			if (num == 0)
			{
				num = part.CompareTo(other.part);
				if (num == 0)
				{
					num = index.CompareTo(other.index);
				}
			}
		}
		return num;
	}
}
