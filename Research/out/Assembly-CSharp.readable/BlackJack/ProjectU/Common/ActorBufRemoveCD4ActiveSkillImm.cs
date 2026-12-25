using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufRemoveCD4ActiveSkillImm : ActorBufBase, IActorBufRemoveCD
{
	public ActorBufRemoveCD4ActiveSkillImm(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	public override bool _0024OlC()
	{
		if (!base._0024OlC())
		{
			return false;
		}
		if (_0024IlC() == 0)
		{
			return false;
		}
		foreach (ActorSkillBase item in m_owner._0024biC())
		{
			if (item._0024UCA().ContainsForSkillGroup((SkillGroup)_0024jr()) && item._0024xtC() > 0)
			{
				return true;
			}
		}
		return false;
	}

	public override void _0024glC(BattleActorChar p1)
	{
		base._0024glC(p1);
		if (!this._0024gU())
		{
			return;
		}
		foreach (ActorSkillBase item in m_owner._0024biC())
		{
			if (item._0024UCA().ContainsForSkillGroup((SkillGroup)_0024jr()) && item._0024xtC() > 0)
			{
				item._0024ytC(_0024IlC());
			}
		}
	}

	public int _0024IlC()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	protected int _0024jr()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}
}
