using Framework.Data;
using Framework.Helper;
using GameLogic.Data;
using GameLogic.GameModules.CharacterModule;

namespace GameLogic.GameModules.CombatModule;

public class DCombatBuffAddAux : DCombatBuff
{
	private Skill _skill;

	protected override void Start()
	{
	}

	protected override void Trigger()
	{
		int id = _buffData.intParam[0];
		GameData_Skill data = Singleton<DataHub>.Get().GetData<GameData_Skill>(id);
		if (data != null && data.type == 6)
		{
			_skill = new Skill(data);
			_core.Self.AddSkill(_skill);
		}
	}

	public override void Cancel()
	{
		if (_skill != null)
		{
			_core.Self.RemoveSkill(_skill);
			_skill = null;
		}
	}
}
