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

	protected override void _0024oFC()
	{
		m_bufEffectTargetsCollector._0024vFC();
		m_bufEffectTargetsCollector._0024yGC();
	}

	protected override bool _0024MFC()
	{
		return _0024nFC().Count > 0;
	}

	protected override void _0024LFC()
	{
		ConfigDataBufCategorySetInfo configDataBufCategorySetInfo = ConfigDataLoader.Instance.GetConfigDataBufCategorySetInfo(_0024oGC());
		if (configDataBufCategorySetInfo == null)
		{
			DebugUtility._0024Pdb($"UnValid BuffCategory:ID:{m_confInfo.ID} Cat:{_0024oGC()}");
			return;
		}
		RepeatedField<BufCategory> categories = configDataBufCategorySetInfo.Categories;
		m_owner._0024bab();
		BattleActorChar battleActorChar = (_0024pGC() ? m_owner : null);
		_0024NGC(_0024nFC(), categories, _0024OGC(), _1: true, battleActorChar);
		m_owner._0024bab();
	}

	protected virtual void _0024NGC(IEnumerable<BattleActorBase> _1, IEnumerable<BufCategory> _1, int _1, bool _1, BattleActorChar _1)
	{
		if (_0024PGC())
		{
			_1 *= _0024xK();
		}
		ActorBufTriggerHelper._0024zu(_1, _1, _1, _1, _1);
	}

	public override List<BattleActorBase> _0024nFC()
	{
		return m_bufEffectTargetsCollector._0024YGC();
	}

	protected override List<Grid2D> _0024NFC()
	{
		return m_bufEffectTargetsCollector._0024dgC();
	}

	protected abstract int _0024oGC();

	protected abstract int _0024OGC();

	protected virtual bool _0024pGC()
	{
		return false;
	}

	protected virtual bool _0024PGC()
	{
		return false;
	}
}
