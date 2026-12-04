using Entitas;
using UnityEngine;

namespace CSnap.Client;

public class UTCARectPosOperator : IUTCAMonoOperator<UTCACenterPointPositionParam>, IUTCAMonoOperatorBase, IResetable
{
	public RectTransform Rect;

	public void Init()
	{
	}

	public void OperateMono(UTCACenterPointPositionParam param)
	{
		if (param.isReset)
		{
			Rect.localPosition = Vector3.zero;
		}
		else
		{
			Rect.localPosition = param.uiPosition;
		}
	}

	public void Dispose()
	{
		Rect.localPosition = Vector3.zero;
		Rect = null;
	}

	public void Reset()
	{
	}
}
