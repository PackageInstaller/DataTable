using System.Collections.Generic;
using Azur.Core.Collection;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Azur.Core.MMap;

public struct ConfigBuffElementEffect : IAzurConfig
{
	private static Dictionary<int, int> durationMap = new Dictionary<int, int>();

	private static Dictionary<int, int> overridePathMap = new Dictionary<int, int>();

	private int _pointerOffset;

	public int overrideDuration
	{
		get
		{
			if (durationMap.TryGetValue(_pointerOffset, out var value))
			{
				return value;
			}
			return duration;
		}
		set
		{
			durationMap.set_Item(pointerOffset, value);
		}
	}

	public VString overridePathVS
	{
		get
		{
			if (overridePathMap.TryGetValue(pointerOffset, out var value))
			{
				return new VString(value);
			}
			return pathVS;
		}
		set
		{
			overridePathMap.set_Item(pointerOffset, value.key);
		}
	}

	public string overridePath
	{
		get
		{
			return overridePathVS.value;
		}
		set
		{
			overridePathVS = value.ToVString();
		}
	}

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

	public int bodySize => 175;

	public Hash128Key fingerprint => new Hash128Key(3672688008113336193uL, 12538480047114727841uL);

	public MyVector3 boneOffsetPosition => AzurConfigReadHelper.Read<MyVector3>(_pointerOffset, 0);

	public MyVector3 offset => AzurConfigReadHelper.Read<MyVector3>(_pointerOffset, 24);

	public MyVector3 euler => AzurConfigReadHelper.Read<MyVector3>(_pointerOffset, 48);

	public MyVector3 scale => AzurConfigReadHelper.Read<MyVector3>(_pointerOffset, 72);

	public Quaternion boneOffsetRotation => AzurConfigReadHelper.Read<Quaternion>(_pointerOffset, 96);

	public VString pathVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 112);

	public string path => pathVS.value;

	public VString bindPointVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 116);

	public string bindPoint => bindPointVS.value;

	public VString audioPackNameVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 120);

	public string audioPackName => audioPackNameVS.value;

	public VString mediaPackNameVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 124);

	public string mediaPackName => mediaPackNameVS.value;

	public EEffectBindTarget effectBindTarget => (EEffectBindTarget)AzurConfigReadHelper.ReadInt32(_pointerOffset, 128);

	public EEffectRotateType rotateType => (EEffectRotateType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 132);

	public EffectHideFadeType hideFadeType => (EffectHideFadeType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 136);

	public TrackTargetExecutionEnvironment effectExecutionEnvironment => (TrackTargetExecutionEnvironment)AzurConfigReadHelper.ReadInt32(_pointerOffset, 140);

	public int unitId => AzurConfigReadHelper.ReadInt32(_pointerOffset, 144);

	public int layer => AzurConfigReadHelper.ReadInt32(_pointerOffset, 148);

	public int duration => AzurConfigReadHelper.ReadInt32(_pointerOffset, 152);

	public int effectScaleType => AzurConfigReadHelper.ReadInt32(_pointerOffset, 156);

	public int effectBindType => AzurConfigReadHelper.ReadInt32(_pointerOffset, 160);

	public float playSpeedRatio => AzurConfigReadHelper.ReadSingle(_pointerOffset, 164);

	public bool freezeRotZ => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 168);

	public bool isScaleByCfg => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 169);

	public bool isBindBones => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 170);

	public bool ownDeadRemove => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 171);

	public bool retrigger => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 172);

	public bool freezeRotY => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 173);

	public bool freezeRotX => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 174);

	public bool IsCurrentUnitEffect(AliveData aliveData)
	{
		if (unitId != 0)
		{
			return unitId == aliveData.unitConfig.id;
		}
		return true;
	}

	public string GetPath()
	{
		string vfxPrefab;
		if (string.IsNullOrEmpty(mediaPackName))
		{
			vfxPrefab = overridePath;
		}
		else
		{
			TDMediaPack mediaPack = TDMediaPackTable.GetMediaPack(mediaPackName);
			if (mediaPack == null || string.IsNullOrEmpty(mediaPack.GetVfxPrefab(0)))
			{
				vfxPrefab = overridePath;
			}
			else
			{
				vfxPrefab = mediaPack.GetVfxPrefab(0);
				if (mediaPack.vfxTime > 0)
				{
					overrideDuration = mediaPack.vfxTime;
				}
			}
		}
		string.IsNullOrEmpty(vfxPrefab);
		return vfxPrefab;
	}

	public static bool operator ==(ConfigBuffElementEffect a, ConfigBuffElementEffect b)
	{
		return a._pointerOffset == b._pointerOffset;
	}

	public static bool operator !=(ConfigBuffElementEffect a, ConfigBuffElementEffect b)
	{
		return !(a == b);
	}

	public static bool operator ==(ConfigBuffElementEffect? a, ConfigBuffElementEffect? b)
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

	public static bool operator !=(ConfigBuffElementEffect? a, ConfigBuffElementEffect? b)
	{
		return !(a == b);
	}
}
