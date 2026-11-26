using Azur.Core.Collection;
using UnityEngine;

namespace Azur.Core.MMap;

public struct ConfigLinkElementEffect : IAzurConfig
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

	public int bodySize => 46;

	public Hash128Key fingerprint => new Hash128Key(13576839393585270448uL, 3017426381106911451uL);

	public Vector3 scale => AzurConfigReadHelper.Read<Vector3>(_pointerOffset, 0);

	public VString mediaPackNameVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 12);

	public string mediaPackName => mediaPackNameVS.value;

	public VString audioPackNameVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 16);

	public string audioPackName => audioPackNameVS.value;

	public ConfigLinkEffectTransformInfo start => new ConfigLinkEffectTransformInfo
	{
		pointerOffset = AzurConfigReadHelper.ReadPointer(_pointerOffset, 20)
	};

	public ConfigLinkEffectTransformInfo end => new ConfigLinkEffectTransformInfo
	{
		pointerOffset = AzurConfigReadHelper.ReadPointer(_pointerOffset, 24)
	};

	public int effectScaleType => AzurConfigReadHelper.ReadInt32(_pointerOffset, 28);

	public int duration => AzurConfigReadHelper.ReadInt32(_pointerOffset, 32);

	public int unitId => AzurConfigReadHelper.ReadInt32(_pointerOffset, 36);

	public float playSpeedRatio => AzurConfigReadHelper.ReadSingle(_pointerOffset, 40);

	public bool adGround => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 44);

	public bool isScaleByCfg => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 45);

	public static bool operator ==(ConfigLinkElementEffect a, ConfigLinkElementEffect b)
	{
		return a._pointerOffset == b._pointerOffset;
	}

	public static bool operator !=(ConfigLinkElementEffect a, ConfigLinkElementEffect b)
	{
		return !(a == b);
	}

	public static bool operator ==(ConfigLinkElementEffect? a, ConfigLinkElementEffect? b)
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

	public static bool operator !=(ConfigLinkElementEffect? a, ConfigLinkElementEffect? b)
	{
		return !(a == b);
	}
}
