using System;
using ProximaWebSocketSharp;

namespace Azur.Gameplay.UI;

public struct GamepadPageConfig : IEquatable<GamepadPageConfig>
{
	public string name;

	public bool enableVirtualCursor;

	public static bool operator ==(GamepadPageConfig left, GamepadPageConfig right)
	{
		return left.name == right.name;
	}

	public static bool operator !=(GamepadPageConfig left, GamepadPageConfig right)
	{
		return left.name != right.name;
	}

	public bool Equals(GamepadPageConfig other)
	{
		return this == other;
	}

	public override bool Equals(object obj)
	{
		if (obj is GamepadPageConfig other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return HashCode.Combine(name, enableVirtualCursor);
	}

	public bool IsValid()
	{
		return !name.IsNullOrEmpty();
	}
}
