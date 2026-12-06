using System;
using UnityEngine;

namespace Utage;

public class AdvGraphicOperationArg
{
	public AdvGraphicInfo ParentGraphic { get; private set; }

	private float FadeTime { get; set; }

	public float Delay { get; private set; }

	private AdvCommand Command { get; set; }

	public AdvGraphicInfo Graphic { get; private set; }

	public Action OnComplete { get; private set; }

	public EaseType EaseType { get; private set; }

	public Vector2 TargetPosition { get; private set; }

	internal AdvGraphicOperationArg(AdvCommand command, AdvGraphicInfo graphic, AdvGraphicInfo parentGraphic, float fadeTime, float delay, Action onComplete, EaseType easeType, Vector2 targetPosition)
	{
		Command = command;
		Graphic = graphic;
		ParentGraphic = parentGraphic;
		FadeTime = fadeTime;
		Delay = delay;
		OnComplete = onComplete;
		EaseType = easeType;
		TargetPosition = targetPosition;
	}

	public float GetSkippedFadeTime(AdvEngine engine)
	{
		return engine.Page.ToSkippedTime(FadeTime);
	}

	internal AdvGraphicOperationArg(AdvCommand command, AdvGraphicInfo graphic, float fadeTime, float delay, Action onComplete, EaseType easeType)
	{
		Command = command;
		Graphic = graphic;
		FadeTime = fadeTime;
		Delay = delay;
		OnComplete = onComplete;
		EaseType = easeType;
		TargetPosition = Vector2.zero;
	}

	internal AdvGraphicOperationArg(AdvCommand command, AdvGraphicInfo graphic, float fadeTime, float delay, Action onComplete, EaseType easeType, Vector2 targetPosition)
	{
		Command = command;
		Graphic = graphic;
		FadeTime = fadeTime;
		Delay = delay;
		OnComplete = onComplete;
		EaseType = easeType;
		TargetPosition = targetPosition;
	}
}
