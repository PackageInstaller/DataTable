using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public abstract class ActorBufDivertBufBySelf4ActionInitiatorBase : ActorBufDivertBuf
{
	protected ActorBufDivertBufBySelf4ActionInitiatorBase(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	protected override void _0024lFC()
	{
		m_bufEffectTargetsCollector = new ActorBufEffectTargetsCollectorBySelf(this, _0024lo(), _0024qGC(), _0024QGC());
	}

	protected override bool _0024MFC()
	{
		BattleActorChar battleActorChar = _0024Ko();
		if (!m_owner._0024QbC() && battleActorChar != null && !battleActorChar._0024QbC())
		{
			return _0024Jo().Count > 0;
		}
		return false;
	}

	protected override void _0024LFC()
	{
		ConfigDataBufCategorySetInfo configDataBufCategorySetInfo = ConfigDataLoader.Instance.GetConfigDataBufCategorySetInfo(_0024rGC());
		if (configDataBufCategorySetInfo == null)
		{
			DebugUtility._0024Pdb($"UnValid BuffCategory:ID:{m_confInfo.ID} Cat:{_0024rGC()}");
			return;
		}
		BattleActorChar battleActorChar = _0024Ko();
		if (m_owner._0024QbC() || battleActorChar == null || battleActorChar._0024QbC())
		{
			return;
		}
		int num = _0024RGC();
		battleActorChar._0024bab();
		foreach (BattleActorBase item in _0024Jo())
		{
			battleActorChar._0024WcC(item, configDataBufCategorySetInfo.Categories, num);
		}
		battleActorChar._0024bab();
	}

	private BattleActorChar _0024Ko()
	{
		return _0024El()._0024SYC().ActionInitiator;
	}

	private int _0024lo()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	protected override int _0024qGC()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}

	protected override int _0024QGC()
	{
		return m_confInfo.FuncParams.get_Item(2);
	}

	protected override int _0024rGC()
	{
		return m_confInfo.FuncParams.get_Item(3);
	}

	protected override int _0024RGC()
	{
		return m_confInfo.FuncParams.get_Item(4);
	}
}
