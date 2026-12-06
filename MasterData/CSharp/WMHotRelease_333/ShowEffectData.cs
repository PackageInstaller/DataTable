using System.Collections.Generic;

public class ShowEffectData : BattlePerformData
{
	private BaseUnitCtrl _attacker;

	private List<BaseUnitCtrl> _targets = new List<BaseUnitCtrl>();

	private string _effectName = string.Empty;

	private string _anchorName = string.Empty;

	private bool _isHit;

	private bool _isRepair;

	private bool _coverEffect;

	public void Init(BaseUnitCtrl attacker, BaseUnitCtrl target, string effectName, string timelineEvent, bool isRepair, bool isHit)
	{
		_attacker = attacker;
		_targets.Add(target);
		_effectName = effectName;
		TimelineEvent = timelineEvent;
		_isHit = isHit;
		_isRepair = isRepair;
	}

	public void Init(BaseUnitCtrl attacker, List<BaseUnitCtrl> targets, string effectName, string timelineEvent, bool isRepair, bool isHit)
	{
		_attacker = attacker;
		_targets.AddRange(targets);
		_effectName = effectName;
		TimelineEvent = timelineEvent;
		_isHit = isHit;
		_isRepair = isRepair;
	}

	public void Init(BaseUnitCtrl target)
	{
		_targets.Add(target);
		_coverEffect = true;
	}

	public override void OnPerform()
	{
		ShowEffect(_effectName);
	}

	public override void OnPerformByEvent(string param)
	{
		ShowEffect(param);
	}

	private void ShowEffect(string paramStr)
	{
		string[] array = paramStr.Split(';');
		string text = array[0];
		for (int i = 0; i < _targets.Count; i++)
		{
			BaseUnitCtrl baseUnitCtrl = _targets.get_Item(i);
			if (_coverEffect)
			{
				baseUnitCtrl.view.ShowCoverEff();
			}
			else
			{
				if (string.IsNullOrEmpty(text))
				{
					continue;
				}
				if (_isHit)
				{
					if (!_isRepair)
					{
						baseUnitCtrl.view.PlayHit();
					}
					baseUnitCtrl.view.ShowHitEffect(text, _attacker, null);
				}
				else
				{
					baseUnitCtrl.view.ShowEffectWithAudio(text, _attacker, null);
				}
			}
		}
	}

	public override void Clear()
	{
		base.Clear();
		_attacker = null;
		_targets.Clear();
		_effectName = string.Empty;
		_isHit = true;
		_isRepair = false;
		_coverEffect = false;
	}
}
