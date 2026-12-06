using Framework.Helper;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.GameModules.CombatModule;

public class DCombatBuffBulletParamChangeByBulletAlias : DCombatBuff
{
	protected override void Start()
	{
	}

	protected override void Update()
	{
		base.Update();
	}

	protected override void Trigger()
	{
	}

	public Vector2Int GetParamChange(string in_bulletAlias, BulletParam in_key, string in_skillAlias)
	{
		int num = _buffData.intParam[0];
		string text = _buffData.stringParam[0];
		string text2 = _buffData.stringParam[1];
		if (in_key != (BulletParam)num)
		{
			return Vector2Int.zero;
		}
		if (!text.IsNullOrEmpty() && !in_bulletAlias.LineSpliteContain_and(text))
		{
			return Vector2Int.zero;
		}
		if (!text2.IsNullOrEmpty() && !in_skillAlias.LineSpliteContain_and(text2))
		{
			return Vector2Int.zero;
		}
		return new Vector2Int(_buffData.intParam[1].Multi(GetCountBonus), (int)(_buffData.floatParam[0] * GetCountBonus));
	}
}
