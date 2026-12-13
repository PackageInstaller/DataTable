using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufRemoveCD4ActiveSkillImm : ActorBufBase, IActorBufRemoveCD
{
	public ActorBufRemoveCD4ActiveSkillImm(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	public override bool _0024UFC()
	{
		if (!base._0024UFC())
		{
			return false;
		}
		if (_0024OFC() == 0)
		{
			return false;
		}
		foreach (ActorSkillBase item in m_owner._0024JCC())
		{
			if (item._0024sCA().ContainsForSkillGroup((SkillGroup)_0024Ir()) && item._0024BoC() > 0)
			{
				return true;
			}
		}
		return false;
	}

	public override void _0024mFC(BattleActorChar _1)
	{
		base._0024mFC(_1);
		if (!this._0024fU())
		{
			return;
		}
		foreach (ActorSkillBase item in m_owner._0024JCC())
		{
			if (item._0024sCA().ContainsForSkillGroup((SkillGroup)_0024Ir()) && item._0024BoC() > 0)
			{
				item._0024CoC(_0024OFC());
			}
		}
	}

	public int _0024OFC()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	protected int _0024Ir()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}
}
