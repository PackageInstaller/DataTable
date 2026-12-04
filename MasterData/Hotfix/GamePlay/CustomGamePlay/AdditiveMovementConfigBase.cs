using System;
using CSnap.Math;
using UnityEngine;

namespace CustomGamePlay;

[Serializable]
public abstract class AdditiveMovementConfigBase : MovementConfigBase
{
	[Header("退出时是否将速度继承到基础移速上")]
	public bool inheritAdditiveVelocityOnExit;

	[SerializeField]
	[Header("是否覆盖基础移动的XYZ轴速度")]
	public bool3 overrideSetting;

	public override bool isAdditiveMove => true;

	public AdditiveMovementConfigBase()
	{
	}
}
