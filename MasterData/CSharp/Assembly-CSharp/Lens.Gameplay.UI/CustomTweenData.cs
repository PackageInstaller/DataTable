using System;
using DG.Tweening;
using UnityEngine;

namespace Lens.Gameplay.UI;

public struct CustomTweenData
{
	public Ease EaseType;

	public float Duration;

	public CustomTweenType TweenType;

	public Action FinishAction;

	public Vector3 StartVector3;

	public Vector3 EndVector3;

	public float StartValue;

	public float EndValue;

	public Behaviour TargetBehaviour;
}
