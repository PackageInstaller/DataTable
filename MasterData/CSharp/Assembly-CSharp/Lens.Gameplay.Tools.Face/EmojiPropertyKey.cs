using System;

namespace Lens.Gameplay.Tools.Face;

public readonly struct EmojiPropertyKey(EmojiPart part, EmojiProperty property) : IEquatable<EmojiPropertyKey>
{
	public readonly EmojiPart Part = part;

	public readonly EmojiProperty Property = property;

	public bool Equals(EmojiPropertyKey other)
	{
		if (Part == other.Part)
		{
			return Property == other.Property;
		}
		return false;
	}

	public override bool Equals(object obj)
	{
		if (obj is EmojiPropertyKey other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return ((int)Part << 8) | (int)Property;
	}
}
