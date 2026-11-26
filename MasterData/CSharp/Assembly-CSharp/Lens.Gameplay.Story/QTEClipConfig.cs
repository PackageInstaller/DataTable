using System;
using System.Collections.Generic;
using Lens.Framework.Managers;
using Lens.Gameplay.QTE;
using UnityEngine;

namespace Lens.Gameplay.Story;

[Serializable]
public class QTEClipConfig
{
	public AnimationClip positionClip;

	public QTEInputKeyType qteKeyType = QTEInputKeyType.F;

	public EInputKeyType keyType = EInputKeyType.EDialogConfirmKeyF;

	public QTEOperationMode operationMode;

	[Tooltip("同 PlayableDirector 下同数字为同一组；组内均成功才跑成功逻辑，任意失败立即跑该条失败逻辑。")]
	public int qteGroup;

	public List<QTELogicItem> onSuccessLogicItems = new List<QTELogicItem>();

	public List<QTELogicItem> onFailureLogicItems = new List<QTELogicItem>();

	public float clickIncreaseValue = 0.1f;

	public float autoDecreasePerSecond = 0.2f;

	public float targetProgress = 1f;

	public QTEProgressBarLayout progressBarLayout = QTEProgressBarLayout.ButtonEmbedded;

	public EInputKeyType GetRuntimeKeyType()
	{
		return ToInputKeyType(qteKeyType);
	}

	public void SetRuntimeKeyType(QTEInputKeyType stableKeyType)
	{
		qteKeyType = stableKeyType;
		keyType = ToInputKeyType(stableKeyType);
	}

	public static EInputKeyType ToInputKeyType(QTEInputKeyType stableKeyType)
	{
		return stableKeyType switch
		{
			QTEInputKeyType.F => EInputKeyType.EDialogConfirmKeyF, 
			QTEInputKeyType.Space => EInputKeyType.EDialogSelectConfirmSpace, 
			QTEInputKeyType.MouseLeft => EInputKeyType.EDialogConfirmMouseLeft, 
			_ => EInputKeyType.None, 
		};
	}

	public QTERuntimeConfig ToRuntimeConfig()
	{
		return new QTERuntimeConfig
		{
			positionClip = positionClip,
			operationMode = ToRuntimeOperationMode(operationMode),
			progressBarLayout = ToRuntimeProgressBarLayout(progressBarLayout),
			clickIncreaseValue = clickIncreaseValue,
			autoDecreasePerSecond = autoDecreasePerSecond,
			targetProgress = targetProgress,
			showProgressFill = (Application.isPlaying || operationMode != QTEOperationMode.RapidTap)
		};
	}

	private static QTERuntimeOperationMode ToRuntimeOperationMode(QTEOperationMode mode)
	{
		return mode switch
		{
			QTEOperationMode.RapidTap => QTERuntimeOperationMode.RapidTap, 
			QTEOperationMode.SingleTap => QTERuntimeOperationMode.SingleTap, 
			_ => QTERuntimeOperationMode.None, 
		};
	}

	private static QTERuntimeProgressBarLayout ToRuntimeProgressBarLayout(QTEProgressBarLayout layout)
	{
		if (layout == QTEProgressBarLayout.TopHUD)
		{
			return QTERuntimeProgressBarLayout.TopHUD;
		}
		return QTERuntimeProgressBarLayout.ButtonEmbedded;
	}
}
