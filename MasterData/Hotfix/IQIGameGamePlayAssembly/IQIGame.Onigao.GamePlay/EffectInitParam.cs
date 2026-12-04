using System;
using IQIGame.Onigao.Logic;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public struct EffectInitParam
{
	public string effectPath;

	public Transform parent;

	public EVFXSpace vfxSpace;

	public EWorldDirection direction;

	public Vector3 pos;

	public Quaternion rotation;

	public float scale;

	public bool isLoop;

	public Action<Effect> onDestroy;

	public bool playByManager;

	public Vector3 targetPos;

	public BattleViewBindPointComponent bindComp;

	public EffectInitParam(string effectPath, Transform parent, Vector3 pos, Quaternion rotation, BattleViewBindPointComponent bindComp = null, float scale = 1f, bool isLoop = false, EVFXSpace vfxSpace = EVFXSpace.Local, Action<Effect> onDestroy = null, bool playBySelf = true)
		: this(effectPath, parent, pos, rotation, Vector3.zero, bindComp, scale, isLoop, vfxSpace, onDestroy, playBySelf)
	{
	}

	public EffectInitParam(string effectPath, Transform parent, Vector3 pos, Quaternion rotation, Vector3 targetPos, BattleViewBindPointComponent bindComp, float scale, bool isLoop, EVFXSpace vfxSpace, Action<Effect> onDestroy, bool playByManager, EWorldDirection direction = EWorldDirection.None)
	{
		this.effectPath = effectPath;
		this.parent = parent;
		this.pos = pos;
		this.rotation = rotation;
		this.scale = scale;
		this.isLoop = isLoop;
		this.vfxSpace = vfxSpace;
		this.onDestroy = onDestroy;
		this.targetPos = targetPos;
		this.playByManager = playByManager;
		this.bindComp = bindComp;
		this.direction = direction;
	}

	public static bool operator ==(EffectInitParam param, EffectInitParam param0)
	{
		return param.Equals(param0);
	}

	public static bool operator !=(EffectInitParam param1, EffectInitParam param2)
	{
		return !(param1 == param2);
	}

	public override bool Equals(object obj)
	{
		if (obj is EffectInitParam effectInitParam && object.Equals(effectInitParam.effectPath, effectPath) && object.Equals(effectInitParam.parent, parent) && object.Equals(effectInitParam.vfxSpace, vfxSpace) && object.Equals(effectInitParam.direction, direction) && object.Equals(effectInitParam.pos, pos) && object.Equals(effectInitParam.rotation, rotation) && object.Equals(effectInitParam.scale, scale) && object.Equals(effectInitParam.isLoop, isLoop) && object.Equals(effectInitParam.onDestroy, onDestroy) && object.Equals(effectInitParam.playByManager, playByManager))
		{
			return object.Equals(effectInitParam.bindComp, bindComp);
		}
		return false;
	}

	public override int GetHashCode()
	{
		int hashCode = base.GetHashCode();
		hashCode = hashCode | (effectPath?.GetHashCode() ?? 0) | vfxSpace.GetHashCode() | direction.GetHashCode() | pos.GetHashCode() | rotation.GetHashCode() | scale.GetHashCode() | isLoop.GetHashCode() | (onDestroy?.GetHashCode() ?? 0) | playByManager.GetHashCode();
		if ((bool)parent)
		{
			hashCode |= parent.GetHashCode();
		}
		if (bindComp != null)
		{
			hashCode |= bindComp.GetHashCode();
		}
		return hashCode;
	}
}
