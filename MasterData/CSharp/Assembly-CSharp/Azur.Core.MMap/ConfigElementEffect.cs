using System.Collections.Generic;
using Azur.Core.Collection;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.Config;
using UnityEngine;

namespace Azur.Core.MMap;

public struct ConfigElementEffect : IAzurConfig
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

	public int bodySize => 171;

	public Hash128Key fingerprint => new Hash128Key(11076208857801616179uL, 2945177301469547291uL);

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

	public EEffectRotateType rotateType => (EEffectRotateType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 128);

	public EffectHideFadeType hideFadeType => (EffectHideFadeType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 132);

	public TrackTargetExecutionEnvironment effectExecutionEnvironment => (TrackTargetExecutionEnvironment)AzurConfigReadHelper.ReadInt32(_pointerOffset, 136);

	public int unitId => AzurConfigReadHelper.ReadInt32(_pointerOffset, 140);

	public int layer => AzurConfigReadHelper.ReadInt32(_pointerOffset, 144);

	public int duration => AzurConfigReadHelper.ReadInt32(_pointerOffset, 148);

	public int effectScaleType => AzurConfigReadHelper.ReadInt32(_pointerOffset, 152);

	public int effectBindType => AzurConfigReadHelper.ReadInt32(_pointerOffset, 156);

	public float playSpeedRatio => AzurConfigReadHelper.ReadSingle(_pointerOffset, 160);

	public bool freezeRotZ => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 164);

	public bool freezeRotX => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 165);

	public bool isScaleByCfg => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 166);

	public bool isBindBones => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 167);

	public bool ownDeadRemove => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 168);

	public bool retrigger => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 169);

	public bool freezeRotY => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 170);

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

	public bool IsCurrentUnitEffect(AliveData aliveData)
	{
		if (unitId != 0)
		{
			return unitId == aliveData.unitConfig.id;
		}
		return true;
	}

	public void CopyTo(ElementEffect e)
	{
		e.path = overridePath;
		e.effectBindType = effectBindType;
		e.effectScaleType = effectScaleType;
		e.bindPoint = bindPoint;
		e.isBindBones = isBindBones;
		e.boneOffsetPosition = boneOffsetPosition;
		e.boneOffsetRotation = boneOffsetRotation;
		e.offset = offset;
		e.euler = euler;
		e.duration = overrideDuration;
		e.layer = layer;
		e.freezeRotX = freezeRotX;
		e.freezeRotY = freezeRotY;
		e.freezeRotZ = freezeRotZ;
		e.scale = scale;
		e.rotateType = rotateType;
		e.isScaleByCfg = isScaleByCfg;
		e.mediaPackName = mediaPackName;
		e.audioPackName = audioPackName;
		e.ownDeadRemove = ownDeadRemove;
		e.retrigger = retrigger;
		e.hideFadeType = hideFadeType;
		e.effectExecutionEnvironment = effectExecutionEnvironment;
		e.playSpeedRatio = playSpeedRatio;
		e.unitId = unitId;
	}

	public static bool operator ==(ConfigElementEffect a, ConfigElementEffect b)
	{
		return a._pointerOffset == b._pointerOffset;
	}

	public static bool operator !=(ConfigElementEffect a, ConfigElementEffect b)
	{
		return !(a == b);
	}

	public static bool operator ==(ConfigElementEffect? a, ConfigElementEffect? b)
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

	public static bool operator !=(ConfigElementEffect? a, ConfigElementEffect? b)
	{
		return !(a == b);
	}
}
