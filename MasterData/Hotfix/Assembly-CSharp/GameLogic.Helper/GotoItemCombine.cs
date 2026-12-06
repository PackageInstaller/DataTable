using Framework.Data;
using Framework.Helper;
using GameLogic.Data;
using GameLogic.GameModules.PlayerModule;

namespace GameLogic.Helper;

public class GotoItemCombine : FuncGoto
{
	private string itemCsvId;

	public bool CheckOpen()
	{
		return HelperGotoUI.CheckSystemIsOpen(EnumSystemOpen.ItemCombine);
	}

	public GotoItemCombine(string path)
	{
		itemCsvId = path;
	}

	public void GotoPage()
	{
		if (int.TryParse(itemCsvId, out var result) && Singleton<DataHub>.Get().GetData<GameData_Item>(result) != null)
		{
			CommonUI.ShowItemCombine(CombineType.Item, result);
		}
	}

	public void Dispose()
	{
	}
}
