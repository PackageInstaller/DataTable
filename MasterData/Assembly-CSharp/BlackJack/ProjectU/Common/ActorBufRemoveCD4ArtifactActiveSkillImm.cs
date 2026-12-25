using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufRemoveCD4ArtifactActiveSkillImm : ActorBufTriggerable
{
	public ActorBufRemoveCD4ArtifactActiveSkillImm(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	protected override void _0024FlC()
	{
		BattleTeamBase battleTeamBase = m_owner._0024cGC();
		int num = battleTeamBase._0024SvC();
		int num2 = _0024Kr();
		if (num2 == 3)
		{
			battleTeamBase._0024bIA(num - _0024Jr());
			return;
		}
		List<ActorSkillBase> list = null;
		foreach (ActorSkillBase item in battleTeamBase._0024wvC())
		{
			if (!item._0024vCA(_0024kr()))
			{
				continue;
			}
			switch (num2)
			{
			case 0:
				if (item._0024xtC() <= 0)
				{
					continue;
				}
				break;
			case 1:
				if (!item._0024vtC())
				{
					continue;
				}
				break;
			case 2:
				if (item._0024xtC() > 0)
				{
					continue;
				}
				break;
			}
			if (list == null)
			{
				list = new List<ActorSkillBase>();
			}
			list.Add(item);
		}
		if (list == null)
		{
			if (num <= 0)
			{
				DebugUtility._0024VDb("Buf id:{0} OnTriggerAction, no validSkills", _0024wK());
			}
			else
			{
				battleTeamBase._0024bIA(num - _0024Jr());
			}
			return;
		}
		int num3 = _0024lr();
		if (num3 > 0 && list.Count > num3)
		{
			int sortType = _0024Lr();
			if (sortType == 1 || sortType == 2)
			{
				list.Sort((ActorSkillBase p1, ActorSkillBase p2) =>
				{
					int num4 = p1._0024JCA();
					int num5 = p2._0024JCA();
					return (sortType == 1) ? (num4 - num5) : (num5 - num4);
				});
			}
		}
		foreach (ActorSkillBase item2 in list)
		{
			if (num3 == 0)
			{
				break;
			}
			item2._0024ytC(_0024Jr());
			num3--;
		}
	}

	public override void _0024glC(BattleActorChar p1)
	{
		base._0024glC(p1);
		_0024QlC();
	}

	private int _0024Jr()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	private SkillGroup _0024kr()
	{
		return (SkillGroup)m_confInfo.FuncParams.get_Item(1);
	}

	private int _0024Kr()
	{
		return m_confInfo.FuncParams.get_Item(2);
	}

	private int _0024lr()
	{
		return m_confInfo.FuncParams.get_Item(3);
	}

	private int _0024Lr()
	{
		return m_confInfo.FuncParams.get_Item(4);
	}
}
