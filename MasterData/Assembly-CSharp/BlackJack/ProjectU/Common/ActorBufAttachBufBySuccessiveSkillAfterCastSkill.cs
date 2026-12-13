using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufAttachBufBySuccessiveSkillAfterCastSkill : ActorBufTriggerable
{
	private int _0024EH;

	public ActorBufAttachBufBySuccessiveSkillAfterCastSkill(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	public override void _0024SkC(ActorBufBase _1)
	{
		base._0024SkC(_1);
		if (_1 is ActorBufAttachBufBySuccessiveSkillAfterCastSkill actorBufAttachBufBySuccessiveSkillAfterCastSkill)
		{
			_0024EH = actorBufAttachBufBySuccessiveSkillAfterCastSkill._0024EH;
		}
	}

	public override bool _0024tkC()
	{
		if (!_0024Qk(out var ))
		{
			return false;
		}
		if (_0024EH == 0)
		{
			if (!_0024sMC())
			{
				return false;
			}
			_0024EH = ._0024xGA();
			return false;
		}
		return base._0024tkC();
	}

	protected override bool _0024jkC()
	{
		ActorSkillBase ;
		return _0024Qk(out );
	}

	protected override void _0024ikC()
	{
		if (_0024Qk(out var ))
		{
			int num = ._0024xGA();
			int num2 = ((_0024EH == num) ? _0024rk() : _0024Rk());
			_0024EH = num;
			m_owner._0024Cab();
			ActorBufTriggerHelper._0024Xu(m_owner, num2, 1, -1, BufSrcType.BuffApply, m_owner, null, this);
			m_owner._0024Cab();
		}
	}

	public int _0024qk()
	{
		return _0024EH;
	}

	private bool _0024Qk(out ActorSkillBase _1)
	{
		_1 = null;
		FightCtx fightCtx = _0024El()._0024Udd();
		if (fightCtx == null)
		{
			return false;
		}
		ActorSkillBase currentContextSkill = fightCtx.CurrentContextSkill;
		if (currentContextSkill == null || currentContextSkill != fightCtx.ActionInitiatorActiveSkill)
		{
			return false;
		}
		if (currentContextSkill._0024ysC() != m_owner || currentContextSkill._0024LSC() || currentContextSkill._0024ACA() || currentContextSkill._0024VdA())
		{
			return false;
		}
		_1 = currentContextSkill;
		return true;
	}

	private int _0024rk()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	private int _0024Rk()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}
}
