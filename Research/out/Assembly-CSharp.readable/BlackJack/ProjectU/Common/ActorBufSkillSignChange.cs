using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufSkillSignChange : ActorBufBase
{
	private readonly ActorSign _0024Gj;

	public ActorSign ChangedSign => _0024Gj;

	public ActorBufSkillSignChange(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
		_0024Gj = (ActorSign)p2.FuncParams.get_Item(0);
	}

	public override void _0024glC(BattleActorChar p1)
	{
		base._0024glC(p1);
		if (!_0024fs())
		{
			return;
		}
		foreach (ActorSkillBase item in m_owner._0024biC())
		{
			item._0024ldA(_0024Gj);
		}
	}

	public override void _0024jlC()
	{
		base._0024jlC();
		if (!_0024fs())
		{
			return;
		}
		foreach (ActorSkillBase item in m_owner._0024biC())
		{
			item._0024ldA(null);
		}
	}

	protected bool _0024fs()
	{
		if (m_confInfo.FuncParams.Count > 1)
		{
			return m_confInfo.FuncParams.get_Item(1) > 0;
		}
		return false;
	}

	public bool _0024Fs()
	{
		if (m_confInfo.FuncParams.Count > 2)
		{
			return m_confInfo.FuncParams.get_Item(2) > 0;
		}
		return false;
	}
}
