using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class SkillWrap
{
	[CompilerGenerated]
	private int _0024hcb;

	[CompilerGenerated]
	private ISkill _0024Hcb;

	[CompilerGenerated]
	private PlayerTeamBattleFormationInfo.ReInforceItem _0024icb;

	[CompilerGenerated]
	private int _0024Icb;

	[CompilerGenerated]
	private int _0024jcb;

	[CompilerGenerated]
	private List<SkillWrap> _0024Jcb;

	public int SkillId
	{
		[CompilerGenerated]
		get
		{
			return _0024hcb;
		}
		[CompilerGenerated]
		private set
		{
			_0024hcb = value;
		}
	}

	public ISkill Skill
	{
		[CompilerGenerated]
		get
		{
			return _0024Hcb;
		}
		[CompilerGenerated]
		private set
		{
			_0024Hcb = value;
		}
	}

	public PlayerTeamBattleFormationInfo.ReInforceItem ReinforceItem
	{
		[CompilerGenerated]
		get
		{
			return _0024icb;
		}
		[CompilerGenerated]
		private set
		{
			_0024icb = value;
		}
	}

	public int SkillCd
	{
		get
		{
			if (Skill != null)
			{
				return Skill._0024xtC();
			}
			if (ChildSkillList.Count > 0)
			{
				return ChildSkillList.get_Item(0).SkillCd;
			}
			return 0;
		}
	}

	public int AngerPoint
	{
		[CompilerGenerated]
		get
		{
			return _0024Icb;
		}
		[CompilerGenerated]
		private set
		{
			_0024Icb = value;
		}
	}

	public int MaxAngerPoint
	{
		[CompilerGenerated]
		get
		{
			return _0024jcb;
		}
		[CompilerGenerated]
		private set
		{
			_0024jcb = value;
		}
	}

	public SkillTypeEnum SkillType
	{
		get
		{
			if (Skill != null)
			{
				return Skill._0024UtC();
			}
			if (ChildSkillList.Count > 0)
			{
				return ChildSkillList.get_Item(0).SkillType;
			}
			Debug.LogError("[BattleActorInfo] 复合技能错误， Id: " + SkillId);
			return SkillTypeEnum.PassiveSkill;
		}
	}

	public List<SkillWrap> ChildSkillList
	{
		[CompilerGenerated]
		get
		{
			return _0024Jcb;
		}
		[CompilerGenerated]
		set
		{
			_0024Jcb = value;
		}
	}

	public SkillWrap(int p1, ISkill p2 = null, PlayerTeamBattleFormationInfo.ReInforceItem p3 = null)
	{
		SkillId = p1;
		Skill = p2;
		ReinforceItem = p3;
		if (p2 == null && ChildSkillList == null)
		{
			ChildSkillList = new List<SkillWrap>();
		}
	}

	public void _0024nUb(int p1, ISkill p2)
	{
		SkillId = p1;
		Skill = p2;
		if (p2 == null && ChildSkillList == null)
		{
			ChildSkillList = new List<SkillWrap>();
		}
		if (ChildSkillList != null)
		{
			ChildSkillList.Clear();
		}
	}

	public bool _0024NUb(out int p1)
	{
		p1 = 0;
		if (Skill != null)
		{
			return Skill._0024bTC(out p1);
		}
		if (ChildSkillList.Count > 0)
		{
			return ChildSkillList.get_Item(0)._0024NUb(out p1);
		}
		return true;
	}

	public bool _0024oUb(out int p1)
	{
		p1 = 0;
		if (Skill != null)
		{
			return Skill._0024bTC(out p1);
		}
		return true;
	}

	public ISkill _0024OUb(int p1)
	{
		if (SkillId == p1)
		{
			return Skill;
		}
		if (ChildSkillList != null)
		{
			foreach (SkillWrap childSkill in ChildSkillList)
			{
				ISkill skill = childSkill._0024OUb(p1);
				if (skill != null)
				{
					return skill;
				}
			}
		}
		return null;
	}

	public bool _0024pUb()
	{
		if (Skill != null && Skill._0024aTC())
		{
			AngerPoint = Skill._0024khA();
			MaxAngerPoint = Skill._0024KhA();
			return true;
		}
		return false;
	}
}
