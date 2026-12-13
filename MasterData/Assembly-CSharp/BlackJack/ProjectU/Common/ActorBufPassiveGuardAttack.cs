using System.Collections.Generic;
using BlackJack.ConfigData;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public class ActorBufPassiveGuardAttack(int _1, ConfigDataActorBufInfo _1, int _1, int _1) : ActorBufCanGuardAttack(_1, _1, _1, _1)
{
	private int _0024oH;

	protected readonly List<BattleActorBase> m_targets = new List<BattleActorBase>();

	protected override void _0024HkC()
	{
		m_bufEffectTargetsCollector = new ActorBufEffectTargetCollectorSpecificActionInitActor(this);
		m_hitCount = 0;
	}

	public override List<BattleGrid> _0024RKC()
	{
		List<BattleGrid> list = new List<BattleGrid>();
		BattleGrid battleGrid = _0024al()._0024SFC();
		ListUsePool<BattleGrid> listUsePool = SkillFormHelper._0024by(_0024El(), battleGrid, _0024SL());
		list.AddRange(listUsePool);
		listUsePool._0024if();
		return list;
	}

	public override List<BattleActorBase> _0024JkC()
	{
		m_targets.Clear();
		foreach (BattleActorBase item in base._0024JkC())
		{
			if (!item._0024IFC())
			{
				m_targets.Add(item);
			}
		}
		return m_targets;
	}

	public SkillFormType _0024SL()
	{
		return ConfigDataLoader.Instance.GetConfigDataBufRangeToForm(m_confInfo.FuncParams.get_Item(4))?.FormType ?? SkillFormType.SkillFormType_None;
	}

	public override void _0024sKC()
	{
	}

	protected override int _0024SKC()
	{
		if (_0024fl() != _0024oH)
		{
			m_hitCount = 0;
			_0024oH = _0024fl();
		}
		return m_hitCount;
	}
}
