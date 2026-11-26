using Azur.Core.Collection;
using UnityEngine;

namespace Azur.Core.MMap;

public struct ConfigKeyFrameData_SelfColliderKeyFrameBehaviorData : IAzurConfig
{
	private int _pointerOffset;

	public int pointerOffset
	{
		get
		{
			return _pointerOffset;
		}
		set
		{
			_pointerOffset = value;
		}
	}

	public bool isValidConfig => _pointerOffset > 0;

	public int bodySize => 44;

	public Hash128Key fingerprint => new Hash128Key(9352543609550989850uL, 3713359021753630320uL);

	public Vector3 position => AzurConfigReadHelper.Read<Vector3>(_pointerOffset, 0);

	public Vector3 size => AzurConfigReadHelper.Read<Vector3>(_pointerOffset, 12);

	public Vector3 vecParam => AzurConfigReadHelper.Read<Vector3>(_pointerOffset, 24);

	public int frame => AzurConfigReadHelper.ReadInt32(_pointerOffset, 36);

	public float angle => AzurConfigReadHelper.ReadSingle(_pointerOffset, 40);

	public static bool operator ==(ConfigKeyFrameData_SelfColliderKeyFrameBehaviorData a, ConfigKeyFrameData_SelfColliderKeyFrameBehaviorData b)
	{
		return a._pointerOffset == b._pointerOffset;
	}

	public static bool operator !=(ConfigKeyFrameData_SelfColliderKeyFrameBehaviorData a, ConfigKeyFrameData_SelfColliderKeyFrameBehaviorData b)
	{
		return !(a == b);
	}

	public static bool operator ==(ConfigKeyFrameData_SelfColliderKeyFrameBehaviorData? a, ConfigKeyFrameData_SelfColliderKeyFrameBehaviorData? b)
	{
		if (!a.HasValue)
		{
			if (b.HasValue)
			{
				return b.Value._pointerOffset == 0;
			}
			return true;
		}
		if (!b.HasValue)
		{
			return a.Value._pointerOffset == 0;
		}
		return a.Value._pointerOffset == b.Value._pointerOffset;
	}

	public static bool operator !=(ConfigKeyFrameData_SelfColliderKeyFrameBehaviorData? a, ConfigKeyFrameData_SelfColliderKeyFrameBehaviorData? b)
	{
		return !(a == b);
	}
}
