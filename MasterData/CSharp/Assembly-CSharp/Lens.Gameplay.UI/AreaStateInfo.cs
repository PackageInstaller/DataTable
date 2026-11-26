using System;

namespace Lens.Gameplay.UI;

[Serializable]
public class AreaStateInfo : IEquatable<AreaStateInfo>
{
	public string areaName;

	public bool isReplace;

	public int targetIndex = -1;

	public int targetSubIndex = -1;

	public bool requireTargetNavAvailable;

	public bool requireTargetInputAvailable;

	public string runtimeAreaName { get; set; }

	public static bool operator ==(AreaStateInfo left, AreaStateInfo right)
	{
		if ((object)left == right)
		{
			return true;
		}
		if ((object)left == null)
		{
			return false;
		}
		if ((object)right == null)
		{
			return false;
		}
		return (left.areaName == right.areaName) & (left.isReplace == right.isReplace);
	}

	public static bool operator !=(AreaStateInfo left, AreaStateInfo right)
	{
		return !(left == right);
	}

	public bool Equals(AreaStateInfo other)
	{
		return this == other;
	}

	public override bool Equals(object obj)
	{
		return Equals(obj as AreaStateInfo);
	}

	public override int GetHashCode()
	{
		return HashCode.Combine(areaName, isReplace);
	}
}
