using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufRemoveCD4ArtifactActiveSkillImm : ActorBufTriggerable
{
	public ActorBufRemoveCD4ArtifactActiveSkillImm(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	protected override void _0024ikC()
	{
		BattleTeamBase battleTeamBase = m_owner._0024GFC();
		int num = battleTeamBase._0024suC();
		int num2 = _0024Jr();
		if (num2 == 3)
		{
			battleTeamBase._0024miA(num - _0024Ir());
			return;
		}
		List<ActorSkillBase> list = null;
		foreach (ActorSkillBase item in battleTeamBase._0024VuC())
		{
			if (!item._0024qCA(_0024jr()))
			{
				continue;
			}
			switch (num2)
			{
			case 0:
				if (item._0024YsC() <= 0)
				{
					continue;
				}
				break;
			case 1:
				if (!item._0024WsC())
				{
					continue;
				}
				break;
			case 2:
				if (item._0024YsC() > 0)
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
				DebugUtility._0024qdb("Buf id:{0} OnTriggerAction, no validSkills", _0024wK());
			}
			else
			{
				battleTeamBase._0024miA(num - _0024Ir());
			}
			return;
		}
		int num3 = _0024kr();
		if (num3 > 0 && list.Count > num3)
		{
			int sortType = _0024Kr();
			if (sortType == 1 || sortType == 2)
			{
				list.Sort((ActorSkillBase actorSkillBase, ActorSkillBase actorSkillBase2) =>
				{
					int num4 = actorSkillBase._0024ECA();
					int num5 = actorSkillBase2._0024ECA();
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
			item2._0024ZsC(_0024Ir());
			num3--;
		}
	}

	public override void _0024IkC(BattleActorChar _1)
	{
		base._0024IkC(_1);
		_0024tkC();
	}

	private int _0024Ir()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	private SkillGroup _0024jr()
	{
		return (SkillGroup)m_confInfo.FuncParams.get_Item(1);
	}

	private int _0024Jr()
	{
		return m_confInfo.FuncParams.get_Item(2);
	}

	private int _0024kr()
	{
		return m_confInfo.FuncParams.get_Item(3);
	}

	private int _0024Kr()
	{
		return m_confInfo.FuncParams.get_Item(4);
	}
}
