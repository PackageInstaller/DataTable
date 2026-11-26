using Azur.Core.Collection;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Azur.Core.MMap;

public struct ConfigLinkEffectTransformInfo : IAzurConfig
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

	public int bodySize => 94;

	public Hash128Key fingerprint => new Hash128Key(1889418905403532547uL, 7465628409021919474uL);

	public ConfigEndPosInfo endPosInfo
	{
		get
		{
			if (_pointerOffset > 0)
			{
				return new ConfigEndPosInfo
				{
					pointerOffset = _pointerOffset
				};
			}
			return default;
		}
	}

	public Quaternion boneOffsetRotation => AzurConfigReadHelper.Read<Quaternion>(_pointerOffset, 26);

	public Vector3 boneOffsetPosition => AzurConfigReadHelper.Read<Vector3>(_pointerOffset, 42);

	public Vector3 offset => AzurConfigReadHelper.Read<Vector3>(_pointerOffset, 54);

	public Vector3 euler => AzurConfigReadHelper.Read<Vector3>(_pointerOffset, 66);

	public VString bindPointVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 78);

	public string bindPoint => bindPointVS.value;

	public EEffectRotateType rotateType => (EEffectRotateType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 82);

	public int effectBindType => AzurConfigReadHelper.ReadInt32(_pointerOffset, 86);

	public bool isBindBones => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 90);

	public bool freezeRotX => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 91);

	public bool freezeRotY => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 92);

	public bool freezeRotZ => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 93);

	public static bool operator ==(ConfigLinkEffectTransformInfo a, ConfigLinkEffectTransformInfo b)
	{
		return a._pointerOffset == b._pointerOffset;
	}

	public static bool operator !=(ConfigLinkEffectTransformInfo a, ConfigLinkEffectTransformInfo b)
	{
		return !(a == b);
	}

	public static bool operator ==(ConfigLinkEffectTransformInfo? a, ConfigLinkEffectTransformInfo? b)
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

	public static bool operator !=(ConfigLinkEffectTransformInfo? a, ConfigLinkEffectTransformInfo? b)
	{
		return !(a == b);
	}
}
