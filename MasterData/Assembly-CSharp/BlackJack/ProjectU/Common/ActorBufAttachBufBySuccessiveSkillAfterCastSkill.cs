using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufAttachBufBySuccessiveSkillAfterCastSkill : ActorBufTriggerable
{
	private int _0024EH;

	public ActorBufAttachBufBySuccessiveSkillAfterCastSkill(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	public override void _0024wFC(ActorBufBase _1)
	{
		base._0024wFC(_1);
		if (_1 is ActorBufAttachBufBySuccessiveSkillAfterCastSkill actorBufAttachBufBySuccessiveSkillAfterCastSkill)
		{
			_0024EH = actorBufAttachBufBySuccessiveSkillAfterCastSkill._0024EH;
		}
	}

	public override bool _0024WFC()
	{
		if (!_0024Qk(out var ))
		{
			return false;
		}
		if (_0024EH == 0)
		{
			if (!_0024ViC())
			{
				return false;
			}
			_0024EH = ._0024ahA();
			return false;
		}
		return base._0024WFC();
	}

	protected override bool _0024MFC()
	{
		ActorSkillBase ;
		return _0024Qk(out );
	}

	protected override void _0024LFC()
	{
		if (_0024Qk(out var ))
		{
			int num = ._0024ahA();
			int num2 = ((_0024EH == num) ? _0024rk() : _0024Rk());
			_0024EH = num;
			m_owner._0024bab();
			ActorBufTriggerHelper._0024yu(m_owner, num2, 1, -1, BufSrcType.BuffApply, m_owner, null, this);
			m_owner._0024bab();
		}
	}

	public int _0024qk()
	{
		return _0024EH;
	}

	private bool _0024Qk(out ActorSkillBase _1)
	{
		_1 = null;
		FightCtx fightCtx = _0024El()._0024SYC();
		if (fightCtx == null)
		{
			return false;
		}
		ActorSkillBase currentContextSkill = fightCtx.CurrentContextSkill;
		if (currentContextSkill == null || currentContextSkill != fightCtx.ActionInitiatorActiveSkill)
		{
			return false;
		}
		if (currentContextSkill._0024boC() != m_owner || currentContextSkill._0024OoC() || currentContextSkill._0024dCA() || currentContextSkill._0024ydA())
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
