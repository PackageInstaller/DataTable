using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufAttachBufBySuccessiveSkillAfterCastSkill : ActorBufTriggerable
{
	private int _0024fH;

	public ActorBufAttachBufBySuccessiveSkillAfterCastSkill(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	public override void _0024qlC(ActorBufBase p1)
	{
		base._0024qlC(p1);
		if (p1 is ActorBufAttachBufBySuccessiveSkillAfterCastSkill actorBufAttachBufBySuccessiveSkillAfterCastSkill)
		{
			_0024fH = actorBufAttachBufBySuccessiveSkillAfterCastSkill._0024fH;
		}
	}

	public override bool _0024QlC()
	{
		if (!_0024Qk(out var p))
		{
			return false;
		}
		if (_0024fH == 0)
		{
			if (!_0024QNC())
			{
				return false;
			}
			_0024fH = p._0024LhA();
			return false;
		}
		return base._0024QlC();
	}

	protected override bool _0024GlC()
	{
		ActorSkillBase p;
		return _0024Qk(out p);
	}

	protected override void _0024FlC()
	{
		if (_0024Qk(out var p))
		{
			int num = p._0024LhA();
			int p2 = ((_0024fH == num) ? _0024rk() : _0024Rk());
			_0024fH = num;
			m_owner._0024hAb();
			ActorBufTriggerHelper._0024zu(m_owner, p2, 1, -1, BufSrcType.BuffApply, m_owner, null, this);
			m_owner._0024hAb();
		}
	}

	public int _0024qk()
	{
		return _0024fH;
	}

	private bool _0024Qk(out ActorSkillBase p1)
	{
		p1 = null;
		FightCtx fightCtx = _0024El()._0024Wed();
		if (fightCtx == null)
		{
			return false;
		}
		ActorSkillBase currentContextSkill = fightCtx.CurrentContextSkill;
		if (currentContextSkill == null || currentContextSkill != fightCtx.ActionInitiatorActiveSkill)
		{
			return false;
		}
		if (currentContextSkill._0024WtC() != m_owner || currentContextSkill._0024kTC() || currentContextSkill._0024FCA() || currentContextSkill._0024ADA())
		{
			return false;
		}
		p1 = currentContextSkill;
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
