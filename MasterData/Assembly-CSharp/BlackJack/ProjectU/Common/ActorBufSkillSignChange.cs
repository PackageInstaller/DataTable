using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufSkillSignChange : ActorBufBase
{
	private readonly ActorSign _0024gj;

	public ActorSign ChangedSign => _0024gj;

	public ActorBufSkillSignChange(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
		_0024gj = (ActorSign)_1.FuncParams.get_Item(0);
	}

	public override void _0024IkC(BattleActorChar _1)
	{
		base._0024IkC(_1);
		if (!_0024es())
		{
			return;
		}
		foreach (ActorSkillBase item in m_owner._0024fhC())
		{
			item._0024gdA(_0024gj);
		}
	}

	public override void _0024LkC()
	{
		base._0024LkC();
		if (!_0024es())
		{
			return;
		}
		foreach (ActorSkillBase item in m_owner._0024fhC())
		{
			item._0024gdA(null);
		}
	}

	protected bool _0024es()
	{
		if (m_confInfo.FuncParams.Count > 1)
		{
			return m_confInfo.FuncParams.get_Item(1) > 0;
		}
		return false;
	}

	public bool _0024Es()
	{
		if (m_confInfo.FuncParams.Count > 2)
		{
			return m_confInfo.FuncParams.get_Item(2) > 0;
		}
		return false;
	}
}
