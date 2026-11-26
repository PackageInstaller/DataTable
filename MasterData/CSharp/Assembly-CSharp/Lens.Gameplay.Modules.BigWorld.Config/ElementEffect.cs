using System;
using Azur.Gameplay.Table;
using Lens.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.Config;

[Serializable]
public class ElementEffect : IClass
{
	public string path;

	public int effectBindType;

	public int effectScaleType;

	public string bindPoint;

	public bool isBindBones;

	public MyVector3 boneOffsetPosition;

	public Quaternion boneOffsetRotation;

	public MyVector3 offset;

	public MyVector3 euler;

	public int duration;

	public int layer;

	public bool freezeRotX;

	public bool freezeRotY;

	public bool freezeRotZ;

	public MyVector3 scale = MyVector3.one;

	public EEffectRotateType rotateType;

	public bool isScaleByCfg;

	public string mediaPackName;

	public string audioPackName;

	public bool ownDeadRemove;

	public bool retrigger = true;

	public EffectHideFadeType hideFadeType;

	public TrackTargetExecutionEnvironment effectExecutionEnvironment = TrackTargetExecutionEnvironment.AllClient;

	public float playSpeedRatio;

	public int unitId;

	public uint objIndex { get; set; }

	public int version { get; set; }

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
			vfxPrefab = path;
		}
		else
		{
			TDMediaPack mediaPack = TDMediaPackTable.GetMediaPack(mediaPackName);
			if (mediaPack == null || string.IsNullOrEmpty(mediaPack.GetVfxPrefab(0)))
			{
				vfxPrefab = path;
			}
			else
			{
				vfxPrefab = mediaPack.GetVfxPrefab(0);
				if (mediaPack.vfxTime > 0)
				{
					duration = mediaPack.vfxTime;
				}
			}
		}
		string.IsNullOrEmpty(vfxPrefab);
		return vfxPrefab;
	}

	public void OnReset()
	{
	}
}
