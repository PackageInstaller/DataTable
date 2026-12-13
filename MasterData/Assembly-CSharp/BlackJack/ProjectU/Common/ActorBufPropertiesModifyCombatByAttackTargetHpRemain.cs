using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using FixMath.NET;

namespace BlackJack.ProjectU.Common;

public class ActorBufPropertiesModifyCombatByAttackTargetHpRemain : ActorBufPropertiesModifyCombatSingle
{
	private int _0024RI;

	private int _0024sI;

	private Fix64 _0024SI;

	public ActorBufPropertiesModifyCombatByAttackTargetHpRemain(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
		_0024RI = m_confInfo.FuncParams.get_Item(0);
		_0024sI = m_confInfo.FuncParams.get_Item(1);
		_0024SI = new Fix64(m_confInfo.FuncParams.get_Item(3));
	}

	protected override PropertiesId _0024DLC()
	{
		PropertiesId propertiesId = (PropertiesId)m_confInfo.FuncParams.get_Item(2);
		if (PropertiesHelper.Instance.GetPropertiesInfoById(propertiesId).Algorithm != PropertiesALG.PropertiesALG_Add)
		{
			DebugUtility._0024rdb("ActorBufPropertiesModifyCombatByAttackTargetHpRemain bufId:{0} propId {1} is not match PropertiesALG.PropertiesALG_Add", _0024wK(), propertiesId);
		}
		return (PropertiesId)m_confInfo.FuncParams.get_Item(2);
	}

	protected override Fix64 _0024eLC()
	{
		ActorSkillBase activeSkill = _0024El()._0024Udd().ActiveSkill;
		if (activeSkill == null)
		{
			return Fix64.Zero;
		}
		if (activeSkill._0024ysC() == m_owner)
		{
			List<BattleActorBase> list = activeSkill._0024XeA();
			if (list.Count == 0)
			{
				return Fix64.Zero;
			}
			BattleActorBase battleActorBase = list.First();
			if (battleActorBase.GetHpPercent() <= _0024RI)
			{
				return Fix64.Zero;
			}
			if (battleActorBase.GetHpPercent() >= _0024sI)
			{
				return _0024SI;
			}
			return _0024SI * (new Fix64(battleActorBase.GetHpPercent() - _0024RI) / new Fix64(_0024sI - _0024RI));
		}
		return Fix64.Zero;
	}
}
