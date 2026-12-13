using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorSkillNonNormalAttachBuf2TargetWithLinerChangeLevel : ActorSkillNonNormalWithLinerChange
{
	[CompilerGenerated]
	private int _0024PO;

	public int Buff2TargetBeforeHit
	{
		[CompilerGenerated]
		get
		{
			return _0024PO;
		}
		[CompilerGenerated]
		private set
		{
			_0024PO = value;
		}
	}

	public ActorSkillNonNormalAttachBuf2TargetWithLinerChangeLevel(ConfigDataSkillInfo _1, ISkillEnv _1)
		: base(_1, _1)
	{
		Buff2TargetBeforeHit = m_conf.FuncParams.get_Item(0);
	}

	protected override void _0024aTC(AttackInfo _1)
	{
		if (_0024pCA())
		{
			foreach (BattleActorBase skillPipeTarget in m_skillPipeTargetList)
			{
				int value = 0;
				if (m_actorId2Mult.TryGetValue(skillPipeTarget._0024AFC(), out value) && value > 0)
				{
					skillPipeTarget._0024EGC(Buff2TargetBeforeHit, value, -1, BufSrcType.SkillAttach, m_charOwner, this, null, null);
				}
			}
		}
		base._0024aTC(_1);
	}
}
