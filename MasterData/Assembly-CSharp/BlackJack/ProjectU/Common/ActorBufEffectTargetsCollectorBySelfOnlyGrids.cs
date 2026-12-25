using System.Collections.Generic;
using BlackJack.ConfigData;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public class ActorBufEffectTargetsCollectorBySelfOnlyGrids : IActorBufEffectTargetsCollector
{
	private readonly int _0024qi;

	protected readonly ActorBufBase m_buf;

	private readonly List<Grid2D> _0024Qi = new List<Grid2D>();

	public ActorBufEffectTargetsCollectorBySelfOnlyGrids(ActorBufBase p1, int p2)
	{
		m_buf = p1;
		_0024qi = p2;
	}

	public void _0024smC()
	{
		_0024Qi.Clear();
		ConfigDataBufRangeToForm configDataBufRangeToForm = ConfigDataLoader.Instance.GetConfigDataBufRangeToForm(_0024qi);
		if (configDataBufRangeToForm == null)
		{
			return;
		}
		if (configDataBufRangeToForm.FormType == SkillFormType.SkillFormType_All)
		{
			m_buf._0024El()._0024VFd((BattleGrid battleGrid) =>
			{
				if (battleGrid != null)
				{
					_0024Qi.Add(battleGrid._0024DH());
				}
			});
			return;
		}
		BattleGrid p = m_buf._0024al()._0024oGC();
		ListUsePool<BattleGrid> listUsePool = ((IBattleActorCharCompOwner)m_buf._0024al())._0024LtC()._0024BvC(p, configDataBufRangeToForm.FormType, m_buf._0024al()._0024hGC());
		foreach (BattleGrid item in listUsePool)
		{
			if (item != null)
			{
				_0024Qi.Add(item._0024DH());
			}
		}
		listUsePool._0024if();
	}

	public List<BattleActorBase> _0024SmC()
	{
		return EnumerableEmptyRefs.EmptyActorList;
	}

	public List<Grid2D> _0024xlC()
	{
		return _0024Qi;
	}

	public void _0024plC()
	{
	}
}
