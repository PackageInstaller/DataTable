using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using FixMath.NET;

namespace BlackJack.ProjectU.Common;

public class ActorBufPropertiesModifyCombatByAttackTargetHpRemain : ActorBufPropertiesModifyCombatSingle
{
	private int _0024sI;

	private int _0024SI;

	private Fix64 _0024tI;

	public ActorBufPropertiesModifyCombatByAttackTargetHpRemain(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
		_0024sI = m_confInfo.FuncParams.get_Item(0);
		_0024SI = m_confInfo.FuncParams.get_Item(1);
		_0024tI = new Fix64(m_confInfo.FuncParams.get_Item(3));
	}

	protected override PropertiesId _0024bMC()
	{
		PropertiesId propertiesId = (PropertiesId)m_confInfo.FuncParams.get_Item(2);
		if (PropertiesHelper.Instance.GetPropertiesInfoById(propertiesId).Algorithm != PropertiesALG.PropertiesALG_Add)
		{
			DebugUtility._0024WDb("ActorBufPropertiesModifyCombatByAttackTargetHpRemain bufId:{0} propId {1} is not match PropertiesALG.PropertiesALG_Add", _0024wK(), propertiesId);
		}
		return (PropertiesId)m_confInfo.FuncParams.get_Item(2);
	}

	protected override Fix64 _0024BMC()
	{
		ActorSkillBase activeSkill = _0024El()._0024Wed().ActiveSkill;
		if (activeSkill == null)
		{
			return Fix64.Zero;
		}
		if (activeSkill._0024WtC() == m_owner)
		{
			List<BattleActorBase> list = activeSkill._0024cEA();
			if (list.Count == 0)
			{
				return Fix64.Zero;
			}
			BattleActorBase battleActorBase = list.First();
			if (battleActorBase.GetHpPercent() <= _0024sI)
			{
				return Fix64.Zero;
			}
			if (battleActorBase.GetHpPercent() >= _0024SI)
			{
				return _0024tI;
			}
			return _0024tI * (new Fix64(battleActorBase.GetHpPercent() - _0024sI) / new Fix64(_0024SI - _0024sI));
		}
		return Fix64.Zero;
	}
}
