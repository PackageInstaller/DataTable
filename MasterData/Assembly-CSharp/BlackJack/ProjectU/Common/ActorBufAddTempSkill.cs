using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufAddTempSkill : ActorBufTriggerable
{
	public ActorBufAddTempSkill(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	protected override void _0024FlC()
	{
		m_owner._0024bIC(_0024VJ(), _0024wJ(), _0024WJ(), _0024XJ());
	}

	public override void _0024glC(BattleActorChar p1)
	{
		base._0024glC(p1);
		_0024QlC();
	}

	public override void _0024jlC()
	{
		base._0024jlC();
		if (_0024xJ())
		{
			m_owner._0024CIC(_0024WJ());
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
