using Azur.Core.Collection;

namespace Azur.Core.MMap;

public struct ConfigSkillPlayerData : IAzurConfig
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

	public int bodySize => 20;

	public Hash128Key fingerprint => new Hash128Key(17439506393140386440uL, 2576947740404103807uL);

	public ConfigArray<ConfigFrameCountData> frameCountDict => AzurConfigReadHelper.ReadArray<ConfigFrameCountData>(_pointerOffset, 0);

	public ConfigArray<VString> skillTrackDataPaths => AzurConfigReadHelper.ReadArray<VString>(_pointerOffset, 4);

	public ConfigArray<UObjectId> skillTrackDatas => AzurConfigReadHelper.ReadArray<UObjectId>(_pointerOffset, 8);

	public ConfigTrackGroupHideData TrackGroupHideData => new ConfigTrackGroupHideData
	{
		pointerOffset = AzurConfigReadHelper.ReadPointer(_pointerOffset, 12)
	};

	public int skillId => AzurConfigReadHelper.ReadInt32(_pointerOffset, 16);

	public static bool operator ==(ConfigSkillPlayerData a, ConfigSkillPlayerData b)
	{
		return a._pointerOffset == b._pointerOffset;
	}

	public static bool operator !=(ConfigSkillPlayerData a, ConfigSkillPlayerData b)
	{
		return !(a == b);
	}

	public static bool operator ==(ConfigSkillPlayerData? a, ConfigSkillPlayerData? b)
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

	public static bool operator !=(ConfigSkillPlayerData? a, ConfigSkillPlayerData? b)
	{
		return !(a == b);
	}
}
