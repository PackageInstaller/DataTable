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

	public override void _0024mFC(BattleActorChar _1)
	{
		base._0024mFC(_1);
		if (!_0024Es())
		{
			return;
		}
		foreach (ActorSkillBase item in m_owner._0024JCC())
		{
			item._0024IdA(_0024gj);
		}
	}

	public override void _0024pFC()
	{
		base._0024pFC();
		if (!_0024Es())
		{
			return;
		}
		foreach (ActorSkillBase item in m_owner._0024JCC())
		{
			item._0024IdA(null);
		}
	}

	protected bool _0024Es()
	{
		if (m_confInfo.FuncParams.Count > 1)
		{
			return m_confInfo.FuncParams.get_Item(1) > 0;
		}
		return false;
	}

	public bool _0024fs()
	{
		if (m_confInfo.FuncParams.Count > 2)
		{
			return m_confInfo.FuncParams.get_Item(2) > 0;
		}
		return false;
	}
}
