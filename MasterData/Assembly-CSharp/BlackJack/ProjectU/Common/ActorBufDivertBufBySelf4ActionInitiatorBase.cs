using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public abstract class ActorBufDivertBufBySelf4ActionInitiatorBase : ActorBufDivertBuf
{
	protected ActorBufDivertBufBySelf4ActionInitiatorBase(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	protected override void _0024HkC()
	{
		m_bufEffectTargetsCollector = new ActorBufEffectTargetsCollectorBySelf(this, _0024lo(), _0024MlC(), _0024nlC());
	}

	protected override bool _0024jkC()
	{
		BattleActorChar battleActorChar = _0024Ko();
		if (!m_owner._0024MFC() && battleActorChar != null && !battleActorChar._0024MFC())
		{
			return _0024Jo().Count > 0;
		}
		return false;
	}

	protected override void _0024ikC()
	{
		ConfigDataBufCategorySetInfo configDataBufCategorySetInfo = ConfigDataLoader.Instance.GetConfigDataBufCategorySetInfo(_0024NlC());
		if (configDataBufCategorySetInfo == null)
		{
			DebugUtility._0024rdb($"UnValid BuffCategory:ID:{m_confInfo.ID} Cat:{_0024NlC()}");
			return;
		}
		BattleActorChar battleActorChar = _0024Ko();
		if (m_owner._0024MFC() || battleActorChar == null || battleActorChar._0024MFC())
		{
			return;
		}
		int num = _0024olC();
		battleActorChar._0024Cab();
		foreach (BattleActorBase item in _0024Jo())
		{
			battleActorChar._0024sGC(item, configDataBufCategorySetInfo.Categories, num);
		}
		battleActorChar._0024Cab();
	}

	private BattleActorChar _0024Ko()
	{
		return _0024El()._0024Udd().ActionInitiator;
	}

	private int _0024lo()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	protected override int _0024MlC()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}

	protected override int _0024nlC()
	{
		return m_confInfo.FuncParams.get_Item(2);
	}

	protected override int _0024NlC()
	{
		return m_confInfo.FuncParams.get_Item(3);
	}

	protected override int _0024olC()
	{
		return m_confInfo.FuncParams.get_Item(4);
	}
}
