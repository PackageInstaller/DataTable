using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorSkillNonNormalAttachBuf2TargetWithLinerChangeLevel : ActorSkillNonNormalWithLinerChange
{
	[CompilerGenerated]
	private int _0024vO;

	public int Buff2TargetBeforeHit
	{
		[CompilerGenerated]
		get
		{
			return _0024vO;
		}
		[CompilerGenerated]
		private set
		{
			_0024vO = value;
		}
	}

	public ActorSkillNonNormalAttachBuf2TargetWithLinerChangeLevel(ConfigDataSkillInfo _1, ISkillEnv _1)
		: base(_1, _1)
	{
		Buff2TargetBeforeHit = m_conf.FuncParams.get_Item(0);
	}

	protected override void _0024DpC(AttackInfo _1)
	{
		if (_0024RCA())
		{
			foreach (BattleActorBase skillPipeTarget in m_skillPipeTargetList)
			{
				int value = 0;
				if (m_actorId2Mult.TryGetValue(skillPipeTarget._0024EbC(), out value) && value > 0)
				{
					skillPipeTarget._0024jcC(Buff2TargetBeforeHit, value, -1, BufSrcType.SkillAttach, m_charOwner, this, null, null);
				}
			}
		}
		base._0024DpC(_1);
	}
}
