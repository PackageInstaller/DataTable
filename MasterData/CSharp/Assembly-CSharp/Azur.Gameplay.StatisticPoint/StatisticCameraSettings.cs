using Azur.Gameplay.Core;

namespace Azur.Gameplay.StatisticPoint;

public class StatisticCameraSettings : IStatistic
{
	public int set_type;

	public int sensitivity;

	public int soft;

	public int battle_auto_return;

	public int role_skill;

	public int pet_skill;

	public int pet_summon;

	public int pet_combo_attack;

	public string custom_data;

	public int SetType
	{
		set
		{
			set_type = value;
		}
	}

	public int Sensitivity
	{
		set
		{
			sensitivity = value;
		}
	}

	public int Soft
	{
		set
		{
			soft = value;
		}
	}

	public int BattleAutoReturn
	{
		set
		{
			battle_auto_return = value;
		}
	}

	public int RoleSkill
	{
		set
		{
			role_skill = value;
		}
	}

	public int PetSkill
	{
		set
		{
			pet_skill = value;
		}
	}

	public int PetSummon
	{
		set
		{
			pet_summon = value;
		}
	}

	public int PetComboAttack
	{
		set
		{
			pet_combo_attack = value;
		}
	}

	public string CustomData
	{
		set
		{
			custom_data = value;
		}
	}

	public void SetVarData(VarList vars)
	{
		set_type = vars.GetInt(0);
		sensitivity = vars.GetInt(1);
		soft = vars.GetInt(2);
		battle_auto_return = vars.GetInt(3);
		role_skill = vars.GetInt(4);
		pet_skill = vars.GetInt(5);
		pet_summon = vars.GetInt(6);
		pet_combo_attack = vars.GetInt(7);
		custom_data = vars.GetString(8);
	}

	public void Clear()
	{
		set_type = 0;
		sensitivity = 0;
		soft = 0;
		battle_auto_return = 0;
		role_skill = 0;
		pet_skill = 0;
		pet_summon = 0;
		pet_combo_attack = 0;
		custom_data = null;
	}
}
