using Framework.Helper;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;

namespace GameLogic.Model;

public class CharacterAwakeModel : IDataModel
{
	private int _selectStageLevel;

	public int SelectStageLevel => _selectStageLevel;

	public Buddy CurrentBuddy => Singleton<DataModelManager>.Get().ReferModel<GrowupModel>().CurrentBuddy;

	public void UpdateStageLevel(int level)
	{
		_selectStageLevel = level;
	}

	public void Reset()
	{
		_selectStageLevel = 0;
	}

	public void Dispose()
	{
		_selectStageLevel = 0;
	}
}
