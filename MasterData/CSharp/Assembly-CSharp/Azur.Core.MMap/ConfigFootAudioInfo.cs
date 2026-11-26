using Azur.Core.Collection;

namespace Azur.Core.MMap;

public struct ConfigFootAudioInfo : IAzurConfig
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

	public int bodySize => 22;

	public Hash128Key fingerprint => new Hash128Key(17473998273838013926uL, 14407308145023421356uL);

	public VString boneKeyVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 0);

	public string boneKey => boneKeyVS.value;

	public VString audioEventNameVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 4);

	public string audioEventName => audioEventNameVS.value;

	public VString audioEventName_3PVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 8);

	public string audioEventName_3P => audioEventName_3PVS.value;

	public int fadeOutDuration => AzurConfigReadHelper.ReadInt32(_pointerOffset, 12);

	public float maxDistance => AzurConfigReadHelper.ReadSingle(_pointerOffset, 16);

	public bool withTimeline => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 20);

	public bool fadeOut => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 21);

	public static bool operator ==(ConfigFootAudioInfo a, ConfigFootAudioInfo b)
	{
		return a._pointerOffset == b._pointerOffset;
	}

	public static bool operator !=(ConfigFootAudioInfo a, ConfigFootAudioInfo b)
	{
		return !(a == b);
	}

	public static bool operator ==(ConfigFootAudioInfo? a, ConfigFootAudioInfo? b)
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

	public static bool operator !=(ConfigFootAudioInfo? a, ConfigFootAudioInfo? b)
	{
		return !(a == b);
	}
}
