using System.Collections.Generic;
using BlackJack.ConfigData;
using Google.Protobuf.Collections;

namespace BlackJack.ProjectU.Common;

public abstract class ActorBufStealBufFromMultipleTarget : ActorBufTriggerable
{
	private readonly List<BattleActorBase> _0024hj = new List<BattleActorBase>();

	protected IActorBufEffectTargetsCollector m_bufEffectTargetsCollector;

	public ActorBufStealBufFromMultipleTarget(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	protected override void _0024flC()
	{
		m_bufEffectTargetsCollector = new ActorBufEffectTargetsCollector(this, _0024unC(), _0024UnC());
	}

	protected override void _0024ilC()
	{
		m_bufEffectTargetsCollector._0024plC();
		m_bufEffectTargetsCollector._0024smC();
	}

	protected override bool _0024GlC()
	{
		return _0024QnC().Count >= 1;
	}

	protected override void _0024FlC()
	{
		if (_0024snC() > 0 || _0024tnC() > 0)
		{
			RepeatedField<BufCategory> categories = ConfigDataLoader.Instance.GetConfigDataBufCategorySetInfo(_0024rnC()).Categories;
			m_owner._0024hAb();
			foreach (BattleActorBase item in _0024QnC())
			{
				int num = m_owner._0024nHC(item, categories, _0024RnC());
				if (num >= _0024RnC() && _0024snC() > 0)
				{
					m_owner._0024AHC(_0024snC(), _0024SnC(), -1, BufSrcType.BuffApply, m_owner, null, null, null);
				}
				if (num >= _0024RnC() && _0024tnC() > 0)
				{
					item._0024AHC(_0024tnC(), _0024TnC(), -1, BufSrcType.BuffApply, m_owner, null, null, null);
				}
			}
			m_owner._0024hAb();
		}
		else
		{
			RepeatedField<BufCategory> categories2 = ConfigDataLoader.Instance.GetConfigDataBufCategorySetInfo(_0024rnC()).Categories;
			m_owner._0024hAb();
			ActorBufTriggerHelper._0024dU(m_owner, _0024QnC(), categories2, _0024RnC());
			m_owner._0024hAb();
		}
	}

	public virtual List<BattleActorBase> _0024QnC()
	{
		return m_bufEffectTargetsCollector._0024SmC();
	}

	public virtual int _0024rnC()
	{
		return 0;
	}

	public virtual int _0024RnC()
	{
		return 1;
	}

	public virtual int _0024snC()
	{
		return 0;
	}

	public virtual int _0024SnC()
	{
		return 0;
	}

	public virtual int _0024tnC()
	{
		return 0;
	}

	public virtual int _0024TnC()
	{
		return 0;
	}

	public virtual int _0024unC()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	public virtual int _0024UnC()
	{
		return -1;
	}
}
