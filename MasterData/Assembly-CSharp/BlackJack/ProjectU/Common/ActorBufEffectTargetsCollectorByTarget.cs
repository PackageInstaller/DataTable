using System.Collections.Generic;
using BlackJack.ConfigData;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public class ActorBufEffectTargetsCollectorByTarget : ActorBufEffectTargetsCollector
{
	private readonly List<BattleActorBase> _0024Hi = new List<BattleActorBase>();

	private readonly List<Grid2D> _0024ii = new List<Grid2D>();

	private readonly int _0024Ii;

	private readonly bool _0024ji;

	public ActorBufEffectTargetsCollectorByTarget(ActorBufBase _1, int _1, int _1 = 0, int _1 = 0, bool _1 = false)
		: base(_1, _1, _1)
	{
		_0024Ii = _1;
		_0024ji = _1;
	}

	public override void _0024vFC()
	{
		_0024Hi.Clear();
		_0024ii.Clear();
		IBattleActorEnv battleActorEnv = m_buf._0024El();
		ActorSkillBase activeSkill = battleActorEnv._0024SYC().ActiveSkill;
		if (activeSkill == null)
		{
			return;
		}
		BattleGrid battleGrid;
		if (activeSkill._0024boC() != m_buf._0024al())
		{
			battleGrid = activeSkill._0024boC()._0024WbC();
		}
		else
		{
			if (activeSkill._0024ZeA().Count == 0)
			{
				return;
			}
			battleGrid = activeSkill._0024ZeA().get_Item(0)._0024WbC();
		}
		ConfigDataBufRangeToForm configDataBufRangeToForm = ConfigDataLoader.Instance.GetConfigDataBufRangeToForm(_0024Ii);
		if (configDataBufRangeToForm != null)
		{
			if (configDataBufRangeToForm.FormType == SkillFormType.SkillFormType_All)
			{
				foreach (BattleActorChar item in battleActorEnv._0024NqC())
				{
					if (item != null && !_0024Hi.Contains(item))
					{
						_0024Hi.Add(item);
						_0024ii.Add(item._0024pbC());
					}
				}
			}
			else
			{
				BattleDir value = m_buf._0024al()._0024qbC(battleGrid._0024dH());
				SkillFormType formType = configDataBufRangeToForm.FormType;
				if (_0024ji)
				{
					battleGrid._0024jH()?._0024LI();
				}
				ListUsePool<BattleGrid> listUsePool = ((IBattleActorCharCompOwner)m_buf._0024al())._0024qNC()._0024EPC(battleGrid, formType, value);
				foreach (BattleGrid item2 in listUsePool)
				{
					if (item2 != null)
					{
						BattleActorChar battleActorChar = item2._0024jH();
						if (battleActorChar != null && !_0024Hi.Contains(battleActorChar))
						{
							_0024Hi.Add(battleActorChar);
						}
						_0024ii.Add(item2._0024dH());
					}
				}
				listUsePool._0024Hf();
			}
		}
		_0024zo(_0024Hi);
	}

	public override List<Grid2D> _0024dgC()
	{
		return _0024ii;
	}
}
