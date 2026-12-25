using System.Collections.Generic;
using BlackJack.ConfigData;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public class ActorBufPassiveGuardAttack(int p1, ConfigDataActorBufInfo p2, int p3, int p4) : ActorBufCanGuardAttack(p1, p2, p3, p4)
{
	private int _0024OH;

	protected readonly List<BattleActorBase> m_targets = new List<BattleActorBase>();

	protected override void _0024flC()
	{
		m_bufEffectTargetsCollector = new ActorBufEffectTargetCollectorSpecificActionInitActor(this);
		m_hitCount = 0;
	}

	public override List<BattleGrid> _0024pLC()
	{
		List<BattleGrid> list = new List<BattleGrid>();
		ListUsePool<BattleGrid> listUsePool = SkillFormHelper._0024Dy(p2: _0024al()._0024oGC(), p1: _0024El(), p3: _0024SL());
		list.AddRange(listUsePool);
		listUsePool._0024if();
		return list;
	}

	public override List<BattleActorBase> _0024hlC()
	{
		m_targets.Clear();
		foreach (BattleActorBase item in base._0024hlC())
		{
			if (!item._0024eGC())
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

	public override void _0024PLC()
	{
	}

	protected override int _0024qLC()
	{
		if (_0024fl() != _0024OH)
		{
			m_hitCount = 0;
			_0024OH = _0024fl();
		}
		return m_hitCount;
	}
}
