using System.Collections.Generic;
using Framework.Helper;
using GameLogic.Helper;

namespace GameLogic.GameModules.CombatModule;

public class DCombatBuffHitStrikeBeforeHit : DCombatBuff
{
	public int skillAction0;

	public int skillAction1;

	public int bullet1;

	public float range;

	public float bulletDelay;

	public List<int> bulletResults;

	protected List<CommonEffect> _hitBody = new List<CommonEffect>();

	protected override void Start()
	{
	}

	protected override void Update()
	{
		base.Update();
	}

	protected override void Trigger()
	{
		skillAction0 = _buffData.intParam[0];
		skillAction1 = _buffData.intParam[1];
		bullet1 = _buffData.intParam[2];
		range = ((_buffData.floatParam[0] == 0f) ? 360f : _buffData.floatParam[0]);
		bulletDelay = _buffData.floatParam[1];
		_core.hitStrikeBeforeHitBuffs.Add(this);
		string[] array = null;
		if (!_buffData.stringParam[0].IsNullOrEmpty())
		{
			array = _buffData.stringParam[0].Split('|');
		}
		for (int i = 0; i < array.Length; i++)
		{
			if (!string.IsNullOrEmpty(array[i]))
			{
				string text = "Prefab/HitBody/";
				string bindPoint = EnumEffectBindPoint.v_root.ToString();
				string text2 = "false";
				string[] array2 = array[i].Split(';');
				if (array2.Length > 1)
				{
					bindPoint = array2[1];
				}
				if (array2.Length > 2)
				{
					text2 = array2[2];
				}
				CommonModel activeModel = _core.BindChar.ActiveModel;
				CommonEffect commonEffect = activeModel?.PlayEffect(text + array2[0], bindPoint, text2 == "true");
				if (commonEffect != null)
				{
					_hitBody.Add(commonEffect);
					Misc.SetLayer(commonEffect.ArrNodeNeedChangelayer, activeModel.gameObject.layer);
				}
			}
		}
		if (!_buffData.stringParam[1].IsNullOrEmpty())
		{
			bulletResults = _buffData.stringParam[1].ParseIntFromStr_cache(';');
		}
	}

	public override void Cancel()
	{
		_core.hitStrikeBeforeHitBuffs.Remove(this);
		for (int i = 0; i < _hitBody.Count; i++)
		{
			if (_hitBody.get_Item(i) != null)
			{
				_hitBody.get_Item(i).Term();
			}
		}
	}
}
