using Azur.Core.Collection;

namespace Azur.Core.MMap;

public struct ConfigAnimatorTimelineAudioGroupInfo : IAzurConfig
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

	public int bodySize => 28;

	public Hash128Key fingerprint => new Hash128Key(1266082804135205057uL, 9354751171954175545uL);

	public VString idVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 0);

	public string id => idVS.value;

	public VString nameVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 4);

	public string name => nameVS.value;

	public VString enterAudioEventVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 8);

	public string enterAudioEvent => enterAudioEventVS.value;

	public VString exitAudioEventVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 12);

	public string exitAudioEvent => exitAudioEventVS.value;

	public int groupCD => AzurConfigReadHelper.ReadInt32(_pointerOffset, 16);

	public int enterCD => AzurConfigReadHelper.ReadInt32(_pointerOffset, 20);

	public int exitCD => AzurConfigReadHelper.ReadInt32(_pointerOffset, 24);

	public static bool operator ==(ConfigAnimatorTimelineAudioGroupInfo a, ConfigAnimatorTimelineAudioGroupInfo b)
	{
		return a._pointerOffset == b._pointerOffset;
	}

	public static bool operator !=(ConfigAnimatorTimelineAudioGroupInfo a, ConfigAnimatorTimelineAudioGroupInfo b)
	{
		return !(a == b);
	}

	public static bool operator ==(ConfigAnimatorTimelineAudioGroupInfo? a, ConfigAnimatorTimelineAudioGroupInfo? b)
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

	public static bool operator !=(ConfigAnimatorTimelineAudioGroupInfo? a, ConfigAnimatorTimelineAudioGroupInfo? b)
	{
		return !(a == b);
	}
}
