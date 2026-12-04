using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class ExRegionBase : MonoBehaviour
{
	[SerializeField]
	protected Transform targetPointTrans;

	[SerializeField]
	protected Transform indicatorTrans;

	[HideInInspector]
	public Vector3 inputTarget;

	private bool _showTargetPoint;

	protected Vector3 linePointLookAt => ManagerCenter.UI?.MainCamera.transform.position ?? Vector3.zero;

	private void OnEnable()
	{
		ShowTargetPoint(isShow: false);
		ShowIndicator(isShow: true);
	}

	private void LateUpdate()
	{
		OnLateUpdate();
	}

	protected virtual void OnLateUpdate()
	{
		if ((bool)targetPointTrans && _showTargetPoint)
		{
			targetPointTrans.position = inputTarget;
			targetPointTrans.LookAt(linePointLookAt);
		}
	}

	public void ShowTargetPoint(bool isShow)
	{
		if ((bool)targetPointTrans)
		{
			targetPointTrans.gameObject.SetActive(isShow);
			_showTargetPoint = isShow;
		}
	}

	public void ShowIndicator(bool isShow)
	{
		if ((bool)indicatorTrans)
		{
			indicatorTrans.gameObject.SetActive(isShow);
		}
	}
}
