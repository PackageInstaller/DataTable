using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class SkillWrap
{
	[CompilerGenerated]
	private int _0024oZA;

	[CompilerGenerated]
	private ISkill _0024OZA;

	[CompilerGenerated]
	private PlayerTeamBattleFormationInfo.ReInforceItem _0024pZA;

	[CompilerGenerated]
	private int _0024PZA;

	[CompilerGenerated]
	private int _0024qZA;

	[CompilerGenerated]
	private List<SkillWrap> _0024QZA;

	public int SkillId
	{
		[CompilerGenerated]
		get
		{
			return _0024oZA;
		}
		[CompilerGenerated]
		private set
		{
			_0024oZA = value;
		}
	}

	public ISkill Skill
	{
		[CompilerGenerated]
		get
		{
			return _0024OZA;
		}
		[CompilerGenerated]
		private set
		{
			_0024OZA = value;
		}
	}

	public PlayerTeamBattleFormationInfo.ReInforceItem ReinforceItem
	{
		[CompilerGenerated]
		get
		{
			return _0024pZA;
		}
		[CompilerGenerated]
		private set
		{
			_0024pZA = value;
		}
	}

	public int SkillCd
	{
		get
		{
			if (Skill != null)
			{
				return Skill._0024BoC();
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
			return _0024PZA;
		}
		[CompilerGenerated]
		private set
		{
			_0024PZA = value;
		}
	}

	public int MaxAngerPoint
	{
		[CompilerGenerated]
		get
		{
			return _0024qZA;
		}
		[CompilerGenerated]
		private set
		{
			_0024qZA = value;
		}
	}

	public SkillTypeEnum SkillType
	{
		get
		{
			if (Skill != null)
			{
				return Skill._0024zNC();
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
			return _0024QZA;
		}
		[CompilerGenerated]
		set
		{
			_0024QZA = value;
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

	public void _0024bub(int _1, ISkill _1)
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

	public bool _0024Bub(out int _1)
	{
		_1 = 0;
		if (Skill != null)
		{
			return Skill._0024FoC(out _1);
		}
		if (ChildSkillList.Count > 0)
		{
			return ChildSkillList.get_Item(0)._0024Bub(out _1);
		}
		return true;
	}

	public bool _0024cub(out int _1)
	{
		_1 = 0;
		if (Skill != null)
		{
			return Skill._0024FoC(out _1);
		}
		return true;
	}

	public ISkill _0024Cub(int _1)
	{
		if (SkillId == _1)
		{
			return Skill;
		}
		if (ChildSkillList != null)
		{
			foreach (SkillWrap childSkill in ChildSkillList)
			{
				ISkill skill = childSkill._0024Cub(_1);
				if (skill != null)
				{
					return skill;
				}
			}
		}
		return null;
	}

	public bool _0024dub()
	{
		if (Skill != null && Skill._0024EoC())
		{
			AngerPoint = Skill._0024YGA();
			MaxAngerPoint = Skill._0024zGA();
			return true;
		}
		return false;
	}
}
