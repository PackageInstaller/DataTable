using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufAddTempSkill : ActorBufTriggerable
{
	public ActorBufAddTempSkill(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	protected override void _0024ikC()
	{
		m_owner._0024fHC(_0024VJ(), _0024wJ(), _0024WJ(), _0024XJ());
	}

	public override void _0024IkC(BattleActorChar _1)
	{
		base._0024IkC(_1);
		_0024tkC();
	}

	public override void _0024LkC()
	{
		base._0024LkC();
		if (_0024xJ())
		{
			m_owner._0024GHC(_0024WJ());
		}
	}

	protected int _0024VJ()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	protected int _0024wJ()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}

	protected bool _0024WJ()
	{
		if (m_confInfo.FuncParams.Count > 2)
		{
			return m_confInfo.FuncParams.get_Item(2) > 0;
		}
		return false;
	}

	protected bool _0024xJ()
	{
		if (m_confInfo.FuncParams.Count > 3)
		{
			return m_confInfo.FuncParams.get_Item(3) > 0;
		}
		return false;
	}

	protected bool _0024XJ()
	{
		if (m_confInfo.FuncParams.Count > 4)
		{
			return m_confInfo.FuncParams.get_Item(4) > 0;
		}
		return false;
	}
}
