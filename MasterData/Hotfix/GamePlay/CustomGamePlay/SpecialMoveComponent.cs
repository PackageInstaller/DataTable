using CSnap.Core;

namespace CustomGamePlay;

[Game]
[Replication(EReplicationComponentType.InputRequest, EReplicationCondition.AlwaysRep, true)]
[ComponentId(4)]
public class SpecialMoveComponent : BaseComponent, IMergeComponent
{
	public int SpecialMoveMaskValue;

	public VersionList<bool> IsJumpList = new VersionList<bool>();

	public VersionList<bool> IsAutoRunList = new VersionList<bool>();

	[DontSerialize]
	public bool AutoVault;

	[DontSerialize]
	public int VaultTargetInstanceID;

	[DontSerialize]
	public float DetectedVaultTargetTime;

	public const int kBitIsGallop = 1;

	public const int kBitIsAutoRunning = 2;

	public const int kBitIsLAutoDash = 8;

	public const int kBitIsRAutoDash = 16;

	public const int kBitIsEnterStageAbility = 32;

	public const int kBitIsIsCanStartDoubleJump = 64;

	public const int ALL_BITS = 32;

	public const int EMOTES_BITS = 6;

	public const int EMOTES_END_BITS = 26;

	public const int TRIGGER_BITS = 1;

	public const int TRIGGER_END_BITS = 25;

	private const int EMOTESMASK = -67108864;

	private const int TRIGGERMASK = 33554432;

	public bool IsAutoRun
	{
		get
		{
			foreach (bool isAutoRun in IsAutoRunList)
			{
				if (isAutoRun)
				{
					return true;
				}
			}
			return false;
		}
		set
		{
			if (!IsAutoRunList.Contains(value))
			{
				IsAutoRunList.Add(value);
			}
		}
	}

	public bool IsJump
	{
		get
		{
			foreach (bool isJump in IsJumpList)
			{
				if (isJump)
				{
					return true;
				}
			}
			return false;
		}
		set
		{
			if (!IsJumpList.Contains(value))
			{
				IsJumpList.Add(value);
			}
		}
	}

	public int EmotesIndex
	{
		get
		{
			return (SpecialMoveMaskValue & -67108864) >> 26;
		}
		set
		{
			SpecialMoveMaskValue &= 67108863;
			SpecialMoveMaskValue |= (value << 26) & -67108864;
		}
	}

	public int EmotesTriggered
	{
		get
		{
			return (SpecialMoveMaskValue & 0x2000000) >> 25;
		}
		set
		{
			SpecialMoveMaskValue &= -33554433;
			SpecialMoveMaskValue |= (value << 25) & 0x2000000;
		}
	}

	public bool IsGallop
	{
		get
		{
			return Bitwise.GetBit(SpecialMoveMaskValue, 1);
		}
		set
		{
			SpecialMoveMaskValue = Bitwise.SetBit(SpecialMoveMaskValue, 1, value);
		}
	}

	public bool IsAutoRunning
	{
		get
		{
			return Bitwise.GetBit(SpecialMoveMaskValue, 2);
		}
		set
		{
			SpecialMoveMaskValue = Bitwise.SetBit(SpecialMoveMaskValue, 2, value);
		}
	}

	public bool IsLAutoDash
	{
		get
		{
			return Bitwise.GetBit(SpecialMoveMaskValue, 8);
		}
		set
		{
			SpecialMoveMaskValue = Bitwise.SetBit(SpecialMoveMaskValue, 8, value);
		}
	}

	public bool IsRAutoDash
	{
		get
		{
			return Bitwise.GetBit(SpecialMoveMaskValue, 16);
		}
		set
		{
			SpecialMoveMaskValue = Bitwise.SetBit(SpecialMoveMaskValue, 16, value);
		}
	}

	public bool IsEnterStageAbility
	{
		get
		{
			return Bitwise.GetBit(SpecialMoveMaskValue, 32);
		}
		set
		{
			SpecialMoveMaskValue = Bitwise.SetBit(SpecialMoveMaskValue, 32, value);
		}
	}

	public bool IsCanStartDoubleJump
	{
		get
		{
			return Bitwise.GetBit(SpecialMoveMaskValue, 64);
		}
		set
		{
			SpecialMoveMaskValue = Bitwise.SetBit(SpecialMoveMaskValue, 64, value);
		}
	}

	public override void OnReset()
	{
		IsJumpList.Clear();
		IsAutoRunList.Clear();
		SpecialMoveMaskValue = 0;
		DetectedVaultTargetTime = 0f;
		VaultTargetInstanceID = 0;
	}

	public void MergeComponent(BaseComponent sourceComp)
	{
		if (sourceComp is SpecialMoveComponent specialMoveComponent)
		{
			SpecialMoveMaskValue = specialMoveComponent.SpecialMoveMaskValue;
			IsJumpList.AddRange(specialMoveComponent.IsJumpList);
			IsAutoRunList.AddRange(specialMoveComponent.IsAutoRunList);
		}
	}

	public void CleanComponent()
	{
		IsJumpList.Clear();
		IsAutoRunList.Clear();
	}
}
