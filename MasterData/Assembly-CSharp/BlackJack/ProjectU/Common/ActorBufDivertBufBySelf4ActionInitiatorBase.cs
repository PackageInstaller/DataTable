using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public abstract class ActorBufDivertBufBySelf4ActionInitiatorBase : ActorBufDivertBuf
{
	protected ActorBufDivertBufBySelf4ActionInitiatorBase(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	protected override void _0024flC()
	{
		m_bufEffectTargetsCollector = new ActorBufEffectTargetsCollectorBySelf(this, _0024lo(), _0024kmC(), _0024KmC());
	}

	protected override bool _0024GlC()
	{
		BattleActorChar battleActorChar = _0024Ko();
		if (!m_owner._0024iGC() && battleActorChar != null && !battleActorChar._0024iGC())
		{
			return _0024Jo().Count > 0;
		}
		return false;
	}

	protected override void _0024FlC()
	{
		ConfigDataBufCategorySetInfo configDataBufCategorySetInfo = ConfigDataLoader.Instance.GetConfigDataBufCategorySetInfo(_0024lmC());
		if (configDataBufCategorySetInfo == null)
		{
			DebugUtility._0024WDb($"UnValid BuffCategory:ID:{m_confInfo.ID} Cat:{_0024lmC()}");
			return;
		}
		BattleActorChar battleActorChar = _0024Ko();
		if (m_owner._0024iGC() || battleActorChar == null || battleActorChar._0024iGC())
		{
			return;
		}
		int p = _0024LmC();
		battleActorChar._0024hAb();
		foreach (BattleActorBase item in _0024Jo())
		{
			battleActorChar._0024cIe(item, configDataBufCategorySetInfo.Categories, p);
		}
		battleActorChar._0024hAb();
	}

	private BattleActorChar _0024Ko()
	{
		return _0024El()._0024Wed().ActionInitiator;
	}

	private int _0024lo()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	protected override int _0024kmC()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}

	protected override int _0024KmC()
	{
		return m_confInfo.FuncParams.get_Item(2);
	}

	protected override int _0024lmC()
	{
		return m_confInfo.FuncParams.get_Item(3);
	}

	protected override int _0024LmC()
	{
		return m_confInfo.FuncParams.get_Item(4);
	}
}
