using Azur.Core.Collection;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Azur.Core.MMap;

public struct ConfigActionPlayEffect : IAzurConfig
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

	public int bodySize => 65;

	public Hash128Key fingerprint => new Hash128Key(3200792258793735883uL, 7699197835614453216uL);

	public Vector3 offset => AzurConfigReadHelper.Read<Vector3>(_pointerOffset, 0);

	public Vector3 dir => AzurConfigReadHelper.Read<Vector3>(_pointerOffset, 12);

	public Vector3 effectScaleOfRoot => AzurConfigReadHelper.Read<Vector3>(_pointerOffset, 24);

	public VString effectMediaPackNameVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 36);

	public string effectMediaPackName => effectMediaPackNameVS.value;

	public VString effectAudioPackNameVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 40);

	public string effectAudioPackName => effectAudioPackNameVS.value;

	public EEffectBindType effectBindType => (EEffectBindType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 44);

	public int audioRemoveDelay => AzurConfigReadHelper.ReadInt32(_pointerOffset, 48);

	public int duration => AzurConfigReadHelper.ReadInt32(_pointerOffset, 52);

	public float playSpeedRatio => AzurConfigReadHelper.ReadSingle(_pointerOffset, 56);

	public bool noRemoveWithEntity => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 60);

	public bool freezeEffectRotX => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 61);

	public bool freezeEffectRotY => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 62);

	public bool freezeEffectRotZ => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 63);

	public bool onGround => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 64);

	public static bool operator ==(ConfigActionPlayEffect a, ConfigActionPlayEffect b)
	{
		return a._pointerOffset == b._pointerOffset;
	}

	public static bool operator !=(ConfigActionPlayEffect a, ConfigActionPlayEffect b)
	{
		return !(a == b);
	}

	public static bool operator ==(ConfigActionPlayEffect? a, ConfigActionPlayEffect? b)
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

	public static bool operator !=(ConfigActionPlayEffect? a, ConfigActionPlayEffect? b)
	{
		return !(a == b);
	}
}
