using Azur.Core.Collection;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Core.MMap;

public struct ConfigMoveRotateModeBehaviorFrameData : IAzurConfig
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

	public int bodySize => 25;

	public Hash128Key fingerprint => new Hash128Key(9744278198106583516uL, 3503127213451692170uL);

	public MoveRotateModeBehaviorData.ECombineType combineType => (MoveRotateModeBehaviorData.ECombineType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 0);

	public EFsmCharacterVelocityType velocityType => (EFsmCharacterVelocityType)AzurConfigReadHelper.ReadUInt32(_pointerOffset, 4);

	public EFsmCharacterVelocityType kiboBattleVelocityType => (EFsmCharacterVelocityType)AzurConfigReadHelper.ReadUInt32(_pointerOffset, 8);

	public EFsmRotationModeType rotationType => (EFsmRotationModeType)AzurConfigReadHelper.ReadUInt32(_pointerOffset, 12);

	public EFsmRotationModeType kiboBattleRotationType => (EFsmRotationModeType)AzurConfigReadHelper.ReadUInt32(_pointerOffset, 16);

	public int frame => AzurConfigReadHelper.ReadInt32(_pointerOffset, 20);

	public bool kiboBattleOver => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 24);

	public static bool operator ==(ConfigMoveRotateModeBehaviorFrameData a, ConfigMoveRotateModeBehaviorFrameData b)
	{
		return a._pointerOffset == b._pointerOffset;
	}

	public static bool operator !=(ConfigMoveRotateModeBehaviorFrameData a, ConfigMoveRotateModeBehaviorFrameData b)
	{
		return !(a == b);
	}

	public static bool operator ==(ConfigMoveRotateModeBehaviorFrameData? a, ConfigMoveRotateModeBehaviorFrameData? b)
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

	public static bool operator !=(ConfigMoveRotateModeBehaviorFrameData? a, ConfigMoveRotateModeBehaviorFrameData? b)
	{
		return !(a == b);
	}
}
