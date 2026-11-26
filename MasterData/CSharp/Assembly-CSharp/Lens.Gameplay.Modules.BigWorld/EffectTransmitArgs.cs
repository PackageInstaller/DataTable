using System;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class EffectTransmitArgs : BaseTransmitArgs
{
	public int id;

	public EntityHandle source;

	public Vector3 offset;

	public Vector3 euler;

	public EEffectBindType bindType;

	public EEffectScaleType bindScaleType;

	public EEffectRotateType rotateType;

	public string bindPoint;

	public int duration;

	public string path;

	public long resourceId;

	public int delayFrame;

	public bool freezeRotX;

	public bool freezeRotY;

	public bool freezeRotZ;

	public EffectType effectType;

	public bool isHitEffect;

	public bool isFollowModelLayer;

	public bool ignoreEntityVisible;

	public bool ignoreEntityFade;

	public bool ignoreAoiEffectCulling;

	public EffectTag effectTag;

	public int startFrame;

	public Vector3 scale;

	public bool noRemoveWithEntity;

	public int audioRemoveDelay;

	public EEffectBindTarget bindTarget;

	public bool timelineEffect;

	public string mediaPackName;

	public bool overrideAudio;

	public string audioPackName;

	public bool manualUpdate;

	public int skillId;

	public int curSkillFrame;

	public EffectSourceInfo effectSourceInfo;

	public EffectOwnerType overrideOwnerType;

	public EffectPool.EffectHandleRef effectHandleRef;

	public Action<IEffect> onEffectCreated;

	public EffectHideFadeType hideFadeType;

	public float playSpeedRatio = 1f;

	public void CopyFrom(EffectTransmitArgs rhs)
	{
		source = rhs.source;
		id = rhs.id;
		offset = rhs.offset;
		euler = rhs.euler;
		bindType = rhs.bindType;
		bindScaleType = rhs.bindScaleType;
		rotateType = rhs.rotateType;
		bindPoint = rhs.bindPoint;
		duration = rhs.duration;
		path = rhs.path;
		resourceId = rhs.resourceId;
		delayFrame = rhs.delayFrame;
		freezeRotX = rhs.freezeRotX;
		freezeRotY = rhs.freezeRotY;
		freezeRotZ = rhs.freezeRotZ;
		effectType = rhs.effectType;
		isHitEffect = rhs.isHitEffect;
		isFollowModelLayer = rhs.isFollowModelLayer;
		ignoreEntityVisible = rhs.ignoreEntityVisible;
		ignoreEntityFade = rhs.ignoreEntityFade;
		ignoreAoiEffectCulling = rhs.ignoreAoiEffectCulling;
		effectTag = rhs.effectTag;
		startFrame = rhs.startFrame;
		scale = rhs.scale;
		noRemoveWithEntity = rhs.noRemoveWithEntity;
		audioRemoveDelay = rhs.audioRemoveDelay;
		bindTarget = rhs.bindTarget;
		timelineEffect = rhs.timelineEffect;
		mediaPackName = rhs.mediaPackName;
		overrideAudio = rhs.overrideAudio;
		audioPackName = rhs.audioPackName;
		manualUpdate = rhs.manualUpdate;
		skillId = rhs.skillId;
		curSkillFrame = rhs.curSkillFrame;
		effectSourceInfo = rhs.effectSourceInfo;
		overrideOwnerType = rhs.overrideOwnerType;
		onEffectCreated = rhs.onEffectCreated;
		hideFadeType = rhs.hideFadeType;
		playSpeedRatio = rhs.playSpeedRatio;
	}

	public override void OnReset()
	{
		source = null;
		manualUpdate = false;
		skillId = 0;
		bindTarget = EEffectBindTarget.Self;
		bindScaleType = EEffectScaleType.World;
		bindPoint = string.Empty;
		id = 0;
		effectType = EffectType.Normal;
		startFrame = 0;
		freezeRotX = false;
		freezeRotY = false;
		freezeRotZ = false;
		offset = Vector3.zero;
		euler = Vector3.zero;
		scale = Vector3.one;
		timelineEffect = false;
		isHitEffect = false;
		ignoreEntityVisible = false;
		ignoreEntityFade = false;
		ignoreAoiEffectCulling = false;
		effectTag = EffectTag.None;
		noRemoveWithEntity = false;
		audioRemoveDelay = 0;
		overrideOwnerType = EffectOwnerType.None;
		effectHandleRef = default;
		onEffectCreated = null;
		hideFadeType = EffectHideFadeType.None;
		mediaPackName = string.Empty;
		overrideAudio = false;
		audioPackName = string.Empty;
		playSpeedRatio = 1f;
		effectSourceInfo = default;
		base.OnReset();
	}
}
