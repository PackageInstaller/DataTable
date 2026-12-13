using System.Collections.Generic;
using BlackJack.ConfigData;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public class ActorBufEffectTargetsCollectorBySelfOnlyGrids : IActorBufEffectTargetsCollector
{
	private readonly int _0024Pi;

	protected readonly ActorBufBase m_buf;

	private readonly List<Grid2D> _0024qi = new List<Grid2D>();

	public ActorBufEffectTargetsCollectorBySelfOnlyGrids(ActorBufBase _1, int _1)
	{
		m_buf = _1;
		_0024Pi = _1;
	}

	public void _0024yGC()
	{
		_0024qi.Clear();
		ConfigDataBufRangeToForm configDataBufRangeToForm = ConfigDataLoader.Instance.GetConfigDataBufRangeToForm(_0024Pi);
		if (configDataBufRangeToForm == null)
		{
			return;
		}
		if (configDataBufRangeToForm.FormType == SkillFormType.SkillFormType_All)
		{
			m_buf._0024El()._0024Rad((BattleGrid battleGrid2) =>
			{
				if (battleGrid2 != null)
				{
					_0024qi.Add(battleGrid2._0024dH());
				}
			});
			return;
		}
		BattleGrid battleGrid = m_buf._0024al()._0024WbC();
		ListUsePool<BattleGrid> listUsePool = ((IBattleActorCharCompOwner)m_buf._0024al())._0024qNC()._0024EPC(battleGrid, configDataBufRangeToForm.FormType, m_buf._0024al()._0024PbC());
		foreach (BattleGrid item in listUsePool)
		{
			if (item != null)
			{
				_0024qi.Add(item._0024dH());
			}
		}
		listUsePool._0024Hf();
	}

	public List<BattleActorBase> _0024YGC()
	{
		return EnumerableEmptyRefs.EmptyActorList;
	}

	public List<Grid2D> _0024dgC()
	{
		return _0024qi;
	}

	public void _0024vFC()
	{
	}
}
