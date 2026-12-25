using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorSkillAttachBufWithDir : ActorSkillNonNormalAttackBase
{
	public ActorSkillAttachBufWithDir(ConfigDataSkillInfo p1, ISkillEnv p2)
		: base(p1, p2)
	{
	}

	protected override void _0024eTC(BattleGrid p1, bool p2 = false, List<int> p3 = null)
	{
		m_owner._0024hAb();
		ActionProcessAttackBase actionProcessAttackBase = _0024TuC();
		List<int> list = m_conf.FuncParams.ToList();
		if (list.Count < 2)
		{
			return;
		}
		foreach (BattleActorBase skillPipeTarget in m_skillPipeTargetList)
		{
			actionProcessAttackBase._0024Qab(skillPipeTarget._0024wgC());
		}
		int num = list.get_Item(0);
		BattleDir battleDir = m_charOwner._0024HGC(p1._0024DH());
		int num2 = (int)(battleDir + 1);
		int num3 = ((num2 < list.Count) ? list.get_Item(num2) : list.get_Item(1));
		ConfigDataActorBufInfo configDataActorBufInfo = ConfigDataLoader.Instance.GetConfigDataActorBufInfo(num3);
		List<int> list2 = new List<int>();
		if (configDataActorBufInfo != null)
		{
			if (configDataActorBufInfo.FuncType == BufFuncType.BufFuncType_Batch)
			{
				list2.AddRange(configDataActorBufInfo.FuncParams);
			}
			else
			{
				list2.Add(num3);
			}
		}
		foreach (BattleActorBase skillPipeTarget2 in m_skillPipeTargetList)
		{
			skillPipeTarget2._0024AHC(num3, 1, -1, BufSrcType.SkillAttach, m_charOwner, this, null, null);
			foreach (int item in list2)
			{
				if (skillPipeTarget2._0024IhC(item, m_charOwner) is IActorBufWithDir actorBufWithDir)
				{
					actorBufWithDir._0024UlC(battleDir);
				}
			}
			if (num > 0 && --num == 0)
			{
				break;
			}
		}
		m_owner._0024hAb();
	}
}
