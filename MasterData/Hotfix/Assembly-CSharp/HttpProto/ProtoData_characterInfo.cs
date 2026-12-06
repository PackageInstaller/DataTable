using System;

namespace HttpProto;

[Serializable]
public class ProtoData_characterInfo
{
	public int id;

	public int skin_id;

	public int exp;

	public int lvl;

	public int lvl_break;

	public int awaken;

	public long weapon;

	public long core1;

	public long core2;

	public long suit1;

	public long suit2;

	public long suit3;

	public long suit4;

	public long suit5;

	public long suit6;

	public long suit7;

	public long suit8;

	public int[] talents;

	public int like_lvl;

	public int like_exp;

	public long created_at;

	public int[] like_gifts;

	public int like_add_at;

	public int like_daily_exp;

	public ProtoData_characterInfoCharSkillData[] skills;

	private int[] _sel_skill;

	public ProtoData_characterInfoCharSkillData[] _skills
	{
		get
		{
			return skills ?? new ProtoData_characterInfoCharSkillData[0];
		}
		set
		{
			skills = value;
		}
	}

	public int[] sel_skill
	{
		get
		{
			if (_sel_skill == null)
			{
				_sel_skill = new int[_skills.Length];
				for (int i = 0; i < _sel_skill.Length; i++)
				{
					if (i < _skills.Length && _skills[i] != null)
					{
						_sel_skill[i] = _skills[i].id;
					}
					else
					{
						_sel_skill[i] = 0;
					}
				}
			}
			return _sel_skill;
		}
		set
		{
			_sel_skill = value;
		}
	}
}
