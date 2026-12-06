using System.Collections.Generic;

public class HitEffectData : BattlePerformData
{
	private BaseUnitCtrl _attacker;

	private List<BaseUnitCtrl> _targets = new List<BaseUnitCtrl>();

	private bool _isRepair;

	private string _effectName = string.Empty;

	private bool _hitOnShield = true;

	public void Init(BaseUnitCtrl attacker, List<BaseUnitCtrl> targets, string timelineEvent, bool isRepair, bool hitOnShield = true)
	{
		_attacker = attacker;
		_targets.AddRange(targets);
		TimelineEvent = timelineEvent;
		_isRepair = isRepair;
		_hitOnShield = hitOnShield;
	}

	public void Init(BaseUnitCtrl attacker, BaseUnitCtrl target, string timelineEvent, bool isRepair, bool hitOnShield = true)
	{
		_attacker = attacker;
		_targets.Add(target);
		TimelineEvent = timelineEvent;
		_isRepair = isRepair;
		_hitOnShield = hitOnShield;
	}

	public void InitWitoutEvent(BaseUnitCtrl attacker, List<BaseUnitCtrl> targets, string effectName, bool isRepair, bool hitOnShield = true)
	{
		_attacker = attacker;
		_targets.AddRange(targets);
		_effectName = effectName;
		_isRepair = isRepair;
		_hitOnShield = hitOnShield;
	}

	public void InitWitoutEvent(BaseUnitCtrl attacker, BaseUnitCtrl target, string effectName, bool isRepair, bool hitOnShield = true)
	{
		_attacker = attacker;
		_targets.Add(target);
		_effectName = effectName;
		_isRepair = isRepair;
		_hitOnShield = hitOnShield;
	}

	public override void OnPerform()
	{
		ShowEffect(_effectName);
	}

	public override void OnPerformByEvent(string param)
	{
		ShowEffect(param);
	}

	private void ShowEffect(string param)
	{
		string[] array = param.Split(';');
		string text = array[0];
		for (int i = 0; i < _targets.Count; i++)
		{
			BaseUnitCtrl baseUnitCtrl = _targets.get_Item(i);
			if (_isRepair)
			{
				baseUnitCtrl.view.ShowEffectWithAudio(text, _attacker, null);
				continue;
			}
			if (array.Length >= 2)
			{
				float num = float.Parse(array[1]);
				if (num > 0f)
				{
					WMTimer.Delay(num, baseUnitCtrl.view.PlayHit);
				}
				else
				{
					baseUnitCtrl.view.PlayHit();
				}
			}
			else
			{
				baseUnitCtrl.view.PlayHit();
			}
			if (_hitOnShield)
			{
				baseUnitCtrl.view.ShowHitEffect(text, _attacker, null);
			}
			else
			{
				baseUnitCtrl.view.ShowOneEffect(text);
			}
		}
	}

	public override void Clear()
	{
		base.Clear();
		_attacker = null;
		_targets.Clear();
		_isRepair = false;
		_effectName = string.Empty;
		_hitOnShield = true;
	}

	public List<BaseUnitCtrl> GetTargets()
	{
		return _targets;
	}
}
