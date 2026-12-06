using System.Collections.Generic;
using Framework.Helper;

namespace GameLogic.GameModules.CombatModule;

public class DCombatBuffHitStrike : DCombatBuff
{
	public int skillAction0;

	public int skillAction1;

	public int bullet1;

	public float range;

	public float bulletDelay;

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
		_core.hitStrikeBuffs.Add(this);
		for (int i = 0; i < _buffData.stringParam.Length; i++)
		{
			if (!string.IsNullOrEmpty(_buffData.stringParam[i]))
			{
				string text = "Prefab/HitBody/";
				string bindPoint = EnumEffectBindPoint.v_root.ToString();
				string text2 = "false";
				string[] array = _buffData.stringParam[i].Split(';');
				if (array.Length > 1)
				{
					bindPoint = array[1];
				}
				if (array.Length > 2)
				{
					text2 = array[2];
				}
				CommonModel activeModel = _core.BindChar.ActiveModel;
				CommonEffect commonEffect = activeModel?.PlayEffect(text + array[0], bindPoint, text2 == "true");
				if (commonEffect != null)
				{
					_hitBody.Add(commonEffect);
					Misc.SetLayer(commonEffect.ArrNodeNeedChangelayer, activeModel.gameObject.layer);
				}
			}
		}
	}

	public override void Cancel()
	{
		_core.hitStrikeBuffs.Remove(this);
		for (int i = 0; i < _hitBody.Count; i++)
		{
			if (_hitBody.get_Item(i) != null)
			{
				_hitBody.get_Item(i).Term();
			}
		}
	}
}
