using CustomGamePlay;
using Entitas;
using UnityEngine;

namespace CSnap.Client;

public class UTCAAutoFireOperator : IUTCAMonoOperator<UTCAShowAutoFireParam>, IUTCAMonoOperatorBase, IResetable
{
	public RectTransform Rect;

	public void Init()
	{
	}

	public void OperateMono(UTCAShowAutoFireParam param)
	{
		Rect.gameObject.SetActive(param.isAutoFire == EAutoFireType.Enable);
	}

	public void Dispose()
	{
		Rect.gameObject.SetActive(value: true);
		Rect = null;
	}

	public void Reset()
	{
	}
}
