using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class SkillWrap
{
	[CompilerGenerated]
	private int _0024JBb;

	[CompilerGenerated]
	private ISkill _0024kBb;

	[CompilerGenerated]
	private PlayerTeamBattleFormationInfo.ReInforceItem _0024KBb;

	[CompilerGenerated]
	private int _0024lBb;

	[CompilerGenerated]
	private int _0024LBb;

	[CompilerGenerated]
	private List<SkillWrap> _0024mBb;

	public int SkillId
	{
		[CompilerGenerated]
		get
		{
			return _0024JBb;
		}
		[CompilerGenerated]
		private set
		{
			_0024JBb = value;
		}
	}

	public ISkill Skill
	{
		[CompilerGenerated]
		get
		{
			return _0024kBb;
		}
		[CompilerGenerated]
		private set
		{
			_0024kBb = value;
		}
	}

	public PlayerTeamBattleFormationInfo.ReInforceItem ReinforceItem
	{
		[CompilerGenerated]
		get
		{
			return _0024KBb;
		}
		[CompilerGenerated]
		private set
		{
			_0024KBb = value;
		}
	}

	public int SkillCd
	{
		get
		{
			if (Skill != null)
			{
				return Skill._0024YsC();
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
			return _0024lBb;
		}
		[CompilerGenerated]
		private set
		{
			_0024lBb = value;
		}
	}

	public int MaxAngerPoint
	{
		[CompilerGenerated]
		get
		{
			return _0024LBb;
		}
		[CompilerGenerated]
		private set
		{
			_0024LBb = value;
		}
	}

	public SkillTypeEnum SkillType
	{
		get
		{
			if (Skill != null)
			{
				return Skill._0024wsC();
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
			return _0024mBb;
		}
		[CompilerGenerated]
		set
		{
			_0024mBb = value;
		}
	}

	public SkillWrap(int _1, ISkill _1 = null, PlayerTeamBattleFormationInfo.ReInforceItem _1 = null)
	{
		SkillId = _1;
		Skill = _1;
		ReinforceItem = _1;
		if (_1 == null && ChildSkillList == null)
		{
			ChildSkillList = new List<SkillWrap>();
		}
	}

	public void _0024Fub(int _1, ISkill _1)
	{
		SkillId = _1;
		Skill = _1;
		if (_1 == null && ChildSkillList == null)
		{
			ChildSkillList = new List<SkillWrap>();
		}
		if (ChildSkillList != null)
		{
			ChildSkillList.Clear();
		}
	}

	public bool _0024gub(out int _1)
	{
		_1 = 0;
		if (Skill != null)
		{
			return Skill._0024CSC(out _1);
		}
		if (ChildSkillList.Count > 0)
		{
			return ChildSkillList.get_Item(0)._0024gub(out _1);
		}
		return true;
	}

	public bool _0024Gub(out int _1)
	{
		_1 = 0;
		if (Skill != null)
		{
			return Skill._0024CSC(out _1);
		}
		return true;
	}

	public ISkill _0024hub(int _1)
	{
		if (SkillId == _1)
		{
			return Skill;
		}
		if (ChildSkillList != null)
		{
			foreach (SkillWrap childSkill in ChildSkillList)
			{
				ISkill skill = childSkill._0024hub(_1);
				if (skill != null)
				{
					return skill;
				}
			}
		}
		return null;
	}

	public bool _0024Hub()
	{
		if (Skill != null && Skill._0024BSC())
		{
			AngerPoint = Skill._0024VGA();
			MaxAngerPoint = Skill._0024wGA();
			return true;
		}
		return false;
	}
}
