using System.Collections.Generic;
using BlackJack.ConfigData;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public class ActorBufEffectTargetsCollectorByTarget : ActorBufEffectTargetsCollector
{
	private readonly List<BattleActorBase> _0024ii = new List<BattleActorBase>();

	private readonly List<Grid2D> _0024Ii = new List<Grid2D>();

	private readonly int _0024ji;

	private readonly bool _0024Ji;

	public ActorBufEffectTargetsCollectorByTarget(ActorBufBase p1, int p2, int p3 = 0, int p4 = 0, bool p5 = false)
		: base(p1, p3, p4)
	{
		_0024ji = p2;
		_0024Ji = p5;
	}

	public override void _0024plC()
	{
		_0024ii.Clear();
		_0024Ii.Clear();
		IBattleActorEnv battleActorEnv = m_buf._0024El();
		ActorSkillBase activeSkill = battleActorEnv._0024Wed().ActiveSkill;
		if (activeSkill == null)
		{
			return;
		}
		BattleGrid battleGrid;
		if (activeSkill._0024WtC() != m_buf._0024al())
		{
			battleGrid = activeSkill._0024WtC()._0024oGC();
		}
		else
		{
			if (activeSkill._0024cEA().Count == 0)
			{
				return;
			}
			battleGrid = activeSkill._0024cEA().get_Item(0)._0024oGC();
		}
		ConfigDataBufRangeToForm configDataBufRangeToForm = ConfigDataLoader.Instance.GetConfigDataBufRangeToForm(_0024ji);
		if (configDataBufRangeToForm != null)
		{
			if (configDataBufRangeToForm.FormType == SkillFormType.SkillFormType_All)
			{
				foreach (BattleActorChar item in battleActorEnv._0024QVC())
				{
					if (item != null && !_0024ii.Contains(item))
					{
						_0024ii.Add(item);
						_0024Ii.Add(item._0024GGC());
					}
				}
			}
			else
			{
				BattleDir value = m_buf._0024al()._0024HGC(battleGrid._0024DH());
				SkillFormType formType = configDataBufRangeToForm.FormType;
				if (_0024Ji)
				{
					battleGrid._0024JH()?._0024LI();
				}
				ListUsePool<BattleGrid> listUsePool = ((IBattleActorCharCompOwner)m_buf._0024al())._0024LtC()._0024BvC(battleGrid, formType, value);
				foreach (BattleGrid item2 in listUsePool)
				{
					if (item2 != null)
					{
						BattleActorChar battleActorChar = item2._0024JH();
						if (battleActorChar != null && !_0024ii.Contains(battleActorChar))
						{
							_0024ii.Add(battleActorChar);
						}
						_0024Ii.Add(item2._0024DH());
					}
				}
				listUsePool._0024if();
			}
		}
		_0024zo(_0024ii);
	}

	public override List<Grid2D> _0024xlC()
	{
		return _0024Ii;
	}
}
