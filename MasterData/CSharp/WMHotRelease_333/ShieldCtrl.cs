using UnityEngine;

public class ShieldCtrl
{
	private BaseUnitModel _model;

	private BaseUnitView _unitView;

	private Transform _spineTs;

	private string _originHitEff;

	private string _originBrokenEff;

	private string _originRepairEff;

	private string _changeHitEff;

	private string _changeBrokenEff;

	private string _changeRepairEff;

	private bool _change;

	private EffectShieldCtrl _effectShieldCtrl;

	private Transform _originParent;

	public ShieldCtrl(BaseUnitView view)
	{
		_unitView = view;
		_model = view.model;
		_spineTs = view.spine.transform;
	}

	public void ShowShieldEffect(bool attackerOnTheRight, bool attackerOnTheTop, string hitEffectOnShield, string hitEffectName, string attackerCardId)
	{
		if (_effectShieldCtrl == null)
		{
			string text = GetShieldEff(EffectDefine.EffectType.Shiled);
			if (string.IsNullOrEmpty(text))
			{
				text = "VFX_Shield00";
			}
			Transform effectAnchor = EffectAnchorUtils.GetEffectAnchor(text, _spineTs);
			_effectShieldCtrl = EffectShieldCtrl.Create(effectAnchor, text);
			Transform transform = _effectShieldCtrl.gameObject.transform;
			transform.localScale = Vector3.one;
		}
		FaceTo virtualFaceTo = _unitView.GetVirtualFaceTo();
		bool flag = (attackerOnTheRight && virtualFaceTo == FaceTo.Left) || (!attackerOnTheRight && virtualFaceTo == FaceTo.Right);
		_effectShieldCtrl.gameObject.transform.localScale = ((!flag) ? Vector3.one : Define.LEFT_SCALE);
		_effectShieldCtrl.AddHit(attackerOnTheTop, hitEffectOnShield, hitEffectName, attackerCardId);
	}

	public void ShowShieldBrokenEffect()
	{
		Vector3 zero = Vector3.zero;
		bool flag = true;
		if (_effectShieldCtrl != null)
		{
			flag = _effectShieldCtrl.isNormal;
			zero = _effectShieldCtrl.Broken();
			_effectShieldCtrl = null;
		}
		string text = GetShieldEff(EffectDefine.EffectType.ShiledCrack);
		if (string.IsNullOrEmpty(text))
		{
			text = "VFX_Shield_crack";
		}
		GameObject gameObject = _unitView.ShowOneEffect(text, 3f);
		if ((bool)gameObject)
		{
			gameObject.transform.SetParent(_spineTs);
		}
	}

	public void ShowShieldRepairEffect()
	{
		string text = GetShieldEff(EffectDefine.EffectType.ShiledRepair);
		if (string.IsNullOrEmpty(text))
		{
			text = "VFX_Shield_Repair_new";
		}
		GameObject gameObject = _unitView.ShowOneEffect(text, 3f);
	}

	private string GetShieldEff(EffectDefine.EffectType shieldType)
	{
		switch (shieldType)
		{
		case EffectDefine.EffectType.Shiled:
			if (_change)
			{
				return _changeHitEff;
			}
			if (!string.IsNullOrEmpty(_originHitEff))
			{
				return _originHitEff;
			}
			return _unitView.GetEffectNameByType(EffectDefine.EffectType.Shiled);
		case EffectDefine.EffectType.ShiledCrack:
			if (_change)
			{
				return _changeBrokenEff;
			}
			if (!string.IsNullOrEmpty(_originBrokenEff))
			{
				return _originBrokenEff;
			}
			return _unitView.GetEffectNameByType(EffectDefine.EffectType.ShiledCrack);
		default:
			if (_change)
			{
				return _changeRepairEff;
			}
			if (!string.IsNullOrEmpty(_originRepairEff))
			{
				return _originRepairEff;
			}
			return _unitView.GetEffectNameByType(EffectDefine.EffectType.ShiledRepair);
		}
	}

	public void ChangeShieldEffect(string hitEff, string brokenEff, string repairEff)
	{
		_changeHitEff = hitEff;
		_changeBrokenEff = brokenEff;
		_changeRepairEff = repairEff;
		_change = true;
	}

	public void RevertShieldEffect()
	{
		_change = false;
	}

	public void MoveOut()
	{
		if (_effectShieldCtrl != null)
		{
			_originParent = _effectShieldCtrl.transform.parent;
			_effectShieldCtrl.transform.SetParent(_unitView.transform);
		}
	}

	public void MoveIn()
	{
		if (_effectShieldCtrl != null && _originParent != null)
		{
			_effectShieldCtrl.transform.SetParent(_originParent);
			_effectShieldCtrl.transform.localPosition = Vector3.zero;
		}
	}
}
