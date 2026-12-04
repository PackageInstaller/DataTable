using IQIGame.Onigao.Game;
using IQIGame.Onigao.Logic;
using LFloatMath.Math;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class ExLineToUnitRegion : ExLineRegionBase
{
	[SerializeField]
	private Transform _lockTrans;

	[SerializeField]
	private Transform _lockBodyTrans;

	[SerializeField]
	private ExCircleRegion _rangeRegion;

	private Transform from;

	private Transform target;

	public float maxLength;

	protected override void OnLateUpdate()
	{
		base.OnLateUpdate();
		if (!(_lockBodyTrans == null) && !(_lockTrans == null))
		{
			if ((bool)target)
			{
				Vector3 position = target.position;
				_lockTrans.position = position;
				_lockTrans.LookAt(ManagerCenter.UI.MainCamera.transform.position);
			}
			Vector3 position2 = from.position;
			Vector3 vector = inputTarget - position2;
			if (vector != Vector3.zero)
			{
				_lockBodyTrans.rotation = Quaternion.LookRotation(vector);
			}
			_lockBodyTrans.position = (position2 + inputTarget) / 2f;
			_lockBodyTrans.localScale = new Vector3(1f, _lockBodyTrans.localScale.y, Mathf.Max(Length, 0f));
		}
	}

	public void Initialize(Transform rFrom, TargetSelect_InputUnit_ConfigData config)
	{
		from = rFrom;
		maxLength = new LFloat(isUseRawVal: true, config.range).ToFloat();
		if ((bool)_rangeRegion)
		{
			_rangeRegion.Radius = maxLength;
		}
		ShowTargetPoint(isShow: true);
	}

	public void LineTarget(Vector3 dir)
	{
		Vector3 position = from.position;
		inputTarget = position + dir * maxLength;
		Length = Vector3.Distance(inputTarget, position);
	}

	public void LockTarget(Transform rTo)
	{
		if (target != rTo && (bool)_lockTrans)
		{
			_lockTrans.gameObject.SetActive(value: false);
		}
		target = rTo;
		if ((bool)_lockTrans)
		{
			_lockTrans.gameObject.SetActive(target);
			if ((bool)target)
			{
				Vector3 position = target.position;
				Length = Vector3.Distance(position, from.position);
			}
		}
	}
}
