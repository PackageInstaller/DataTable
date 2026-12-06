using System;
using System.Collections.Generic;
using UnityEngine;

public class BFTipDisplayCtrl : HotBehaviour
{
	private const float INTERVAL = 0.2f;

	private const float WAIT_IMG_TIP_INTERVAL = 0.5f;

	private const float NEED_RANDOM_INTERVAL = 0.5f;

	private float _tick;

	private Transform _unitTransform;

	private BaseUnitView _unitView;

	private bool _lastIsImgTip;

	private List<DamageValueCtrl> _prepareTips = new List<DamageValueCtrl>();

	private Transform _tempTLCenter;

	private Transform _lastTLTs;

	private Vector2 _lastPos = Vector2.zero;

	public override void Update()
	{
		if (_prepareTips.Count != 0)
		{
			_tick -= Time.deltaTime;
			if (_tick <= 0f)
			{
				TryDisplayOne();
			}
		}
	}

	public void Init(Transform unit, BaseUnitView view)
	{
		_unitTransform = unit;
		_unitView = view;
	}

	private Transform GetCurrentAnchor()
	{
		try
		{
			return _unitView.headAnchor;
		}
		catch (Exception ex)
		{
			Debug.LogError("tip错误:" + ex.ToString());
			return _unitTransform;
		}
	}

	public void Show(ImgTipType imgTipType)
	{
		DamageValueCtrl valueTip = BFTipValuePool.inst.GetValueTip();
		valueTip.ShowImgTip(GetCurrentAnchor(), imgTipType, SkillStatusInfo.NormalColor);
		AddToPrepare(valueTip);
	}

	public void ShowTip(string tip, Color color)
	{
		DamageValueCtrl valueTip = BFTipValuePool.inst.GetValueTip();
		valueTip.ShowImgTip(GetCurrentAnchor(), tip, color);
		AddToPrepare(valueTip);
	}

	public void Show(int val, bool isCombo = false, DamageValueAnimType damageValueAnimType = DamageValueAnimType.DamageNum, DamageType damageType = DamageType.None, bool isImmune = false, DamageFireCtrlType damageFireCtrlType = DamageFireCtrlType.None)
	{
		DamageValueCtrl valueTip = BFTipValuePool.inst.GetValueTip();
		valueTip.Show(_unitView.model, GetCurrentAnchor(), val, isCombo, damageValueAnimType, damageType, isImmune, damageFireCtrlType);
		AddToPrepare(valueTip);
	}

	public void ShowGreenNum(int val, DamageValueAnimType damageValueAnimType = DamageValueAnimType.HealthNum)
	{
		DamageValueCtrl valueTip = BFTipValuePool.inst.GetValueTip();
		valueTip.ShowGreenNum(GetCurrentAnchor(), val, damageValueAnimType);
		AddToPrepare(valueTip);
	}

	private void AddToPrepare(DamageValueCtrl tip)
	{
		_prepareTips.Add(tip);
	}

	private void TryDisplayOne()
	{
		if (_prepareTips.Count > 0)
		{
			bool nextIsImgTip = false;
			DamageValueCtrl nextTip = GetNextTip(ref nextIsImgTip);
			_lastPos = nextTip.BeginShow(_lastPos);
			_tick = 0.2f + ((!nextIsImgTip || _lastIsImgTip) ? 0f : 0.5f);
			_lastIsImgTip = nextIsImgTip;
		}
	}

	private DamageValueCtrl GetNextTip(ref bool nextIsImgTip)
	{
		int count = _prepareTips.Count;
		DamageValueCtrl damageValueCtrl;
		for (int i = 0; i < count; i++)
		{
			damageValueCtrl = _prepareTips.get_Item(i);
			if (!damageValueCtrl.isImgTip)
			{
				if (i < count - 1)
				{
					nextIsImgTip = _prepareTips.get_Item(i + 1).isImgTip;
				}
				_prepareTips.RemoveAt(i);
				return damageValueCtrl;
			}
		}
		nextIsImgTip = true;
		damageValueCtrl = _prepareTips.get_Item(0);
		_prepareTips.RemoveAt(0);
		return damageValueCtrl;
	}
}
