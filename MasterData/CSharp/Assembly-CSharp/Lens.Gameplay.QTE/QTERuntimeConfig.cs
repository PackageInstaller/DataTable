using UnityEngine;

namespace Lens.Gameplay.QTE;

public sealed class QTERuntimeConfig
{
	public AnimationClip positionClip;

	public QTERuntimeOperationMode operationMode;

	public QTERuntimeProgressBarLayout progressBarLayout = QTERuntimeProgressBarLayout.ButtonEmbedded;

	public float clickIncreaseValue = 0.1f;

	public float autoDecreasePerSecond = 0.2f;

	public float targetProgress = 1f;

	public bool showProgressFill = true;

	public bool dispatchResultBeforePresentation;
}
