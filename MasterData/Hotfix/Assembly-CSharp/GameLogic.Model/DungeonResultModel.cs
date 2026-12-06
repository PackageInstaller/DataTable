using Framework.Helper;
using GameLogic.GameModules.MessageModule;
using GameLogic.WorldModule;

namespace GameLogic.Model;

public class DungeonResultModel : IDataModel
{
	public DungeonContext Context => MonoSingleton<DungeonSwitchMgr>.Get().GetDungeonContext();

	public void Dispose()
	{
	}

	public void Reset()
	{
	}
}
