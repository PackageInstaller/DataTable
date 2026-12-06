using GameLogic.Data;
using GameLogic.GameModules.PlayerModule;

namespace GameLogic.Helper;

public class GotoSynthetic : FuncGoto
{
	private int targetType;

	public bool CheckOpen()
	{
		return HelperGotoUI.CheckSystemIsOpen(EnumSystemOpen.Synthetic);
	}

	public GotoSynthetic(string path)
	{
		string[] array = path.Split(";");
		for (int i = 0; i < array.Length; i++)
		{
			string s = array[i];
			if (i == 0)
			{
				int.TryParse(s, out targetType);
			}
		}
	}

	public void GotoPage()
	{
		CombineType combineType = CombineType.Item;
		if (targetType > 0)
		{
			combineType = (CombineType)targetType;
		}
		if (combineType == CombineType.Suit && !HelperGotoUI.CheckSystemIsOpen(EnumSystemOpen.SuitCombine))
		{
			combineType = CombineType.Item;
		}
		CommonUI.ShowSynthetic(combineType);
	}

	public void Dispose()
	{
	}
}
