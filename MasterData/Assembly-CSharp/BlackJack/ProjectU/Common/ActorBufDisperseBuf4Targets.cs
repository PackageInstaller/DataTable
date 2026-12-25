using System.Collections.Generic;
using BlackJack.ConfigData;
using Google.Protobuf.Collections;

namespace BlackJack.ProjectU.Common;

public abstract class ActorBufDisperseBuf4Targets : ActorBufTriggerable
{
	protected IActorBufEffectTargetsCollector m_bufEffectTargetsCollector;

	protected ActorBufDisperseBuf4Targets(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	protected override void _0024ilC()
	{
		m_bufEffectTargetsCollector._0024plC();
		m_bufEffectTargetsCollector._0024smC();
	}

	protected override bool _0024GlC()
	{
		return _0024hlC().Count > 0;
	}

	protected override void _0024FlC()
	{
		ConfigDataBufCategorySetInfo configDataBufCategorySetInfo = ConfigDataLoader.Instance.GetConfigDataBufCategorySetInfo(_0024imC());
		if (configDataBufCategorySetInfo == null)
		{
			DebugUtility._0024WDb($"UnValid BuffCategory:ID:{m_confInfo.ID} Cat:{_0024imC()}");
			return;
		}
		RepeatedField<BufCategory> categories = configDataBufCategorySetInfo.Categories;
		m_owner._0024hAb();
		BattleActorChar p = (_0024jmC() ? m_owner : null);
		_0024HmC(_0024hlC(), categories, _0024ImC(), p4: true, p);
		m_owner._0024hAb();
	}

	protected virtual void _0024HmC(IEnumerable<BattleActorBase> p1, IEnumerable<BufCategory> p2, int p3, bool p4, BattleActorChar p5)
	{
		if (_0024JmC())
		{
			p3 *= _0024xK();
		}
		ActorBufTriggerHelper._0024aU(p1, p2, p3, p4, p5);
	}

	public override List<BattleActorBase> _0024hlC()
	{
		return m_bufEffectTargetsCollector._0024SmC();
	}

	protected override List<Grid2D> _0024HlC()
	{
		return m_bufEffectTargetsCollector._0024xlC();
	}

	protected abstract int _0024imC();

	protected abstract int _0024ImC();

	protected virtual bool _0024jmC()
	{
		return false;
	}

	protected virtual bool _0024JmC()
	{
		return false;
	}
}
