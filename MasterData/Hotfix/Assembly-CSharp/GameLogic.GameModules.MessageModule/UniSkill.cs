using Framework.Data;
using Framework.Helper;
using GameLogic.Data;
using GameLogic.GameModules.CharacterModule;

namespace GameLogic.GameModules.MessageModule;

public class UniSkill
{
	private Skill _skill;

	private GameData_Character _skillCharData;

	private bool _active;

	public Skill Skill => _skill;

	public GameData_Character CharData => _skillCharData;

	public bool Active => _active;

	public void SetData(int skillId, int skillLevel, int charId, bool active)
	{
		GameData_Skill data = Singleton<DataHub>.Get().GetData<GameData_Skill>(skillId);
		if (data != null)
		{
			_skill = new Skill(data);
			_skill.SetRawLevel(skillLevel);
		}
		_skillCharData = Singleton<DataHub>.Get().GetData<GameData_Character>(charId);
		_active = active;
	}

	public void Dispose()
	{
		_skill = null;
		_skillCharData = null;
	}
}
