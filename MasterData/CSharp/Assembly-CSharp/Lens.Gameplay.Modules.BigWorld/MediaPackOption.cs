using System;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public struct MediaPackOption
{
	public string packName;

	public EntityHandle entity;

	public float duration;

	public EEffectBindType bindType;

	public EEffectBindTarget bindTarget;

	public string bindPoint;

	public Vector3 posOffset;

	public Vector3 rotEuler;

	public Action<IEffect> createCallback;

	public bool isUseWorldEffectScale;

	public EffectTag effectTag;

	public void Reset()
	{
		packName = string.Empty;
		entity = null;
		bindType = EEffectBindType.World;
		bindTarget = EEffectBindTarget.Self;
		bindPoint = string.Empty;
		posOffset = Vector3.zero;
		rotEuler = Vector3.zero;
		duration = -1f;
		createCallback = null;
		isUseWorldEffectScale = false;
		effectTag = EffectTag.None;
	}
}
