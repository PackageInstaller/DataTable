using System;
using UnityEngine;

namespace Lens.Framework.Utility;

[Serializable]
public struct AnimationClipsWrap : IEquatable<AnimationClipsWrap>
{
	public AnimationClip[] clips;

	public bool Equals(AnimationClipsWrap other)
	{
		AnimationClip[] array = clips ?? Array.Empty<AnimationClip>();
		AnimationClip[] array2 = other.clips ?? Array.Empty<AnimationClip>();
		if (array.Length != array2.Length)
		{
			return false;
		}
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i] != array2[i])
			{
				return false;
			}
		}
		return true;
	}

	public override bool Equals(object obj)
	{
		if (obj is AnimationClipsWrap other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		HashCode hashCode = default;
		AnimationClip[] array = clips ?? Array.Empty<AnimationClip>();
		foreach (AnimationClip value in array)
		{
			hashCode.Add(value);
		}
		return hashCode.ToHashCode();
	}

	public override string ToString()
	{
		AnimationClip[] array = clips ?? Array.Empty<AnimationClip>();
		if (array.Length == 0)
		{
			return "[]";
		}
		return $"Count:{array.Length} | " + string.Join(", ", Array.ConvertAll(array, (AnimationClip clip) => (!(clip != null)) ? "null" : clip.name));
	}

	public static bool operator ==(AnimationClipsWrap left, AnimationClipsWrap right)
	{
		return left.Equals(right);
	}

	public static bool operator !=(AnimationClipsWrap left, AnimationClipsWrap right)
	{
		return !left.Equals(right);
	}
}
