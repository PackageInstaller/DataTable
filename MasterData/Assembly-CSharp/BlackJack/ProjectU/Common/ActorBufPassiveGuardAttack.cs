using System.Collections.Generic;
using BlackJack.ConfigData;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public class ActorBufPassiveGuardAttack(int _1, ConfigDataActorBufInfo _1, int _1, int _1) : ActorBufCanGuardAttack(_1, _1, _1, _1)
{
	private int _0024oH;

	protected readonly List<BattleActorBase> m_targets = new List<BattleActorBase>();

	protected override void _0024lFC()
	{
		m_bufEffectTargetsCollector = new ActorBufEffectTargetCollectorSpecificActionInitActor(this);
		m_hitCount = 0;
	}

	public override List<BattleGrid> _0024vgC()
	{
		List<BattleGrid> list = new List<BattleGrid>();
		BattleGrid battleGrid = _0024al()._0024WbC();
		ListUsePool<BattleGrid> listUsePool = SkillFormHelper._0024By(_0024El(), battleGrid, _0024SL());
		list.AddRange(listUsePool);
		listUsePool._0024Hf();
		return list;
	}

	public override List<BattleActorBase> _0024nFC()
	{
		m_targets.Clear();
		foreach (BattleActorBase item in base._0024nFC())
		{
			if (!item._0024MbC())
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

	public override void _0024VgC()
	{
	}

	protected override int _0024wgC()
	{
		if (_0024fl() != _0024oH)
		{
			m_hitCount = 0;
			_0024oH = _0024fl();
		}
		return m_hitCount;
	}
}
