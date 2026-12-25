using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorSkillNonNormalAttachBuf2TargetWithLinerChangeLevel : ActorSkillNonNormalWithLinerChange
{
	[CompilerGenerated]
	private int _0024yO;

	public int Buff2TargetBeforeHit
	{
		[CompilerGenerated]
		get
		{
			return _0024yO;
		}
		[CompilerGenerated]
		private set
		{
			_0024yO = value;
		}
	}

	public ActorSkillNonNormalAttachBuf2TargetWithLinerChangeLevel(ConfigDataSkillInfo p1, ISkillEnv p2)
		: base(p1, p2)
	{
		Buff2TargetBeforeHit = m_conf.FuncParams.get_Item(0);
	}

	protected override void _0024aUC(AttackInfo p1)
	{
		if (_0024uCA())
		{
			foreach (BattleActorBase skillPipeTarget in m_skillPipeTargetList)
			{
				int value = 0;
				if (m_actorId2Mult.TryGetValue(skillPipeTarget._0024wgC(), out value) && value > 0)
				{
					skillPipeTarget._0024AHC(Buff2TargetBeforeHit, value, -1, BufSrcType.SkillAttach, m_charOwner, this, null, null);
				}
			}
		}
		base._0024aUC(p1);
	}
}
