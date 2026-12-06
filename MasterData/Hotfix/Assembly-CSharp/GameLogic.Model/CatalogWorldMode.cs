using GameLogic.Data;
using GameLogic.GameModules.MessageModule;

namespace GameLogic.Model;

public class CatalogWorldMode : IDataModel
{
	public GameData_CatalogHistory History { get; set; }

	public GameData_CatalogInfluence Influence { get; set; }

	public GameData_CatalogMap Map { get; set; }

	public void Reset()
	{
	}

	public void Dispose()
	{
		History = null;
		Influence = null;
		Map = null;
	}
}
