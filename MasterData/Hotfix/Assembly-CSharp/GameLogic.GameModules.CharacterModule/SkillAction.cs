using Framework.Data;
using Framework.Helper;
using GameLogic.Data;
using GameLogic.Helper;

namespace GameLogic.GameModules.CharacterModule;

public class SkillAction
{
	private GameData_SkillAux _auxData;

	private int _priorityChange;

	private int _priority;

	public GameData_SkillAction Data { get; set; }

	public Skill Owner { get; set; }

	public GameData_SkillAux AuxData
	{
		get
		{
			if (_auxData == null)
			{
				GameData_SkillAux data = Singleton<DataHub>.Get().GetData<GameData_SkillAux>(Data.auxID);
				if (data == null)
				{
					return null;
				}
				GameData_SkillAux gameData_SkillAux = null;
				int idAddByLevelSource = GLMisc.GetIdAddByLevelSource(data.LevelSource, null, Owner);
				if (idAddByLevelSource > 0)
				{
					gameData_SkillAux = Singleton<DataHub>.Get().GetData<GameData_SkillAux>(Data.auxID + idAddByLevelSource);
				}
				_auxData = gameData_SkillAux ?? data;
			}
			return _auxData;
		}
	}

	public bool Entry => Owner.EntryAction == this;

	public int Priority
	{
		get
		{
			if (_priority <= 0)
			{
				if (Data != null)
				{
					return Data.priority + _priorityChange;
				}
				return 0;
			}
			return _priority;
		}
	}

	public void ChangePriority(int change)
	{
		_priorityChange = change;
	}

	public void SetPriority(int p)
	{
		_priority = p;
	}

	public void ResetPriority()
	{
		_priorityChange = 0;
		_priority = 0;
	}
}
