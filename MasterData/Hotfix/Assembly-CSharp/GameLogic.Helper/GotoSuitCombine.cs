using Framework.Data;
using Framework.Helper;
using GameLogic.Data;
using GameLogic.GameModules.PlayerModule;

namespace GameLogic.Helper;

public class GotoSuitCombine : FuncGoto
{
	private string itemCsvId;

	public bool CheckOpen()
	{
		return HelperGotoUI.CheckSystemIsOpen(EnumSystemOpen.SuitCombine);
	}

	public GotoSuitCombine(string path)
	{
		itemCsvId = path;
	}

	public void GotoPage()
	{
		if (int.TryParse(itemCsvId, out var result) && Singleton<DataHub>.Get().GetData<GameData_Item>(result) != null)
		{
			CommonUI.ShowItemCombine(CombineType.Suit, result);
		}
	}

	public void Dispose()
	{
	}
}
