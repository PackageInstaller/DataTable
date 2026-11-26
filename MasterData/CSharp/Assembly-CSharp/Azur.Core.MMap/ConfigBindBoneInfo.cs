using Azur.Core.Collection;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Core.MMap;

public struct ConfigBindBoneInfo : IAzurConfig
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

	public int bodySize => 13;

	public Hash128Key fingerprint => new Hash128Key(2450060780467381867uL, 5646141025147805109uL);

	public float eurAngle => AzurConfigReadHelper.ReadSingle(_pointerOffset, 0);

	public float maxAngle => AzurConfigReadHelper.ReadSingle(_pointerOffset, 4);

	public float minAngle => AzurConfigReadHelper.ReadSingle(_pointerOffset, 8);

	public bool enable => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 12);

	public SpecialStateBehaviorData.BindBoneInfo ToBindBoneInfo()
	{
		return new SpecialStateBehaviorData.BindBoneInfo
		{
			eurAngle = eurAngle,
			maxAngle = maxAngle,
			minAngle = minAngle,
			enable = enable
		};
	}

	public static bool operator ==(ConfigBindBoneInfo a, ConfigBindBoneInfo b)
	{
		return a._pointerOffset == b._pointerOffset;
	}

	public static bool operator !=(ConfigBindBoneInfo a, ConfigBindBoneInfo b)
	{
		return !(a == b);
	}

	public static bool operator ==(ConfigBindBoneInfo? a, ConfigBindBoneInfo? b)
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

	public static bool operator !=(ConfigBindBoneInfo? a, ConfigBindBoneInfo? b)
	{
		return !(a == b);
	}
}
