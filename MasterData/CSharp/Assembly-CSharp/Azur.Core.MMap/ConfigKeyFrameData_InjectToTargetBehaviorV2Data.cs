using Azur.Core.Collection;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Core.MMap;

public struct ConfigKeyFrameData_InjectToTargetBehaviorV2Data : IAzurConfig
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

	public int bodySize => 80;

	public Hash128Key fingerprint => new Hash128Key(7193928574218621666uL, 8647434107867549458uL);

	public MyVector3 position => AzurConfigReadHelper.Read<MyVector3>(_pointerOffset, 0);

	public MyVector3 size => AzurConfigReadHelper.Read<MyVector3>(_pointerOffset, 24);

	public MyVector3 vecParam => AzurConfigReadHelper.Read<MyVector3>(_pointerOffset, 48);

	public int frame => AzurConfigReadHelper.ReadInt32(_pointerOffset, 72);

	public float angle => AzurConfigReadHelper.ReadSingle(_pointerOffset, 76);

	public static bool operator ==(ConfigKeyFrameData_InjectToTargetBehaviorV2Data a, ConfigKeyFrameData_InjectToTargetBehaviorV2Data b)
	{
		return a._pointerOffset == b._pointerOffset;
	}

	public static bool operator !=(ConfigKeyFrameData_InjectToTargetBehaviorV2Data a, ConfigKeyFrameData_InjectToTargetBehaviorV2Data b)
	{
		return !(a == b);
	}

	public static bool operator ==(ConfigKeyFrameData_InjectToTargetBehaviorV2Data? a, ConfigKeyFrameData_InjectToTargetBehaviorV2Data? b)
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

	public static bool operator !=(ConfigKeyFrameData_InjectToTargetBehaviorV2Data? a, ConfigKeyFrameData_InjectToTargetBehaviorV2Data? b)
	{
		return !(a == b);
	}
}
