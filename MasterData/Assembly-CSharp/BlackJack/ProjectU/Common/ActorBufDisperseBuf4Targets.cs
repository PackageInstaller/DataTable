using System.Collections.Generic;
using BlackJack.ConfigData;
using Google.Protobuf.Collections;

namespace BlackJack.ProjectU.Common;

public abstract class ActorBufDisperseBuf4Targets : ActorBufTriggerable
{
	protected IActorBufEffectTargetsCollector m_bufEffectTargetsCollector;

	protected ActorBufDisperseBuf4Targets(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	protected override void _0024KkC()
	{
		m_bufEffectTargetsCollector._0024RkC();
		m_bufEffectTargetsCollector._0024UlC();
	}

	protected override bool _0024jkC()
	{
		return _0024JkC().Count > 0;
	}

	protected override void _0024ikC()
	{
		ConfigDataBufCategorySetInfo configDataBufCategorySetInfo = ConfigDataLoader.Instance.GetConfigDataBufCategorySetInfo(_0024KlC());
		if (configDataBufCategorySetInfo == null)
		{
			DebugUtility._0024rdb($"UnValid BuffCategory:ID:{m_confInfo.ID} Cat:{_0024KlC()}");
			return;
		}
		RepeatedField<BufCategory> categories = configDataBufCategorySetInfo.Categories;
		m_owner._0024Cab();
		BattleActorChar battleActorChar = (_0024LlC() ? m_owner : null);
		_0024klC(_0024JkC(), categories, _0024llC(), _1: true, battleActorChar);
		m_owner._0024Cab();
	}

	protected virtual void _0024klC(IEnumerable<BattleActorBase> _1, IEnumerable<BufCategory> _1, int _1, bool _1, BattleActorChar _1)
	{
		if (_0024mlC())
		{
			_1 *= _0024xK();
		}
		ActorBufTriggerHelper._0024Yu(_1, _1, _1, _1, _1);
	}

	public override List<BattleActorBase> _0024JkC()
	{
		return m_bufEffectTargetsCollector._0024vlC();
	}

	protected override List<Grid2D> _0024kkC()
	{
		return m_bufEffectTargetsCollector._0024ZkC();
	}

	protected abstract int _0024KlC();

	protected abstract int _0024llC();

	protected virtual bool _0024LlC()
	{
		return false;
	}

	protected virtual bool _0024mlC()
	{
		return false;
	}
}
