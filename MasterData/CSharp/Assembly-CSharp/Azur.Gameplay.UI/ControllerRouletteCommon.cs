using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.UI;

public class ControllerRouletteCommon
{
	private const string SAVE_KEY_PREFIX = "ControllerRouletteCell";

	public const string TITLE_SELECT = "ui_controller_roulette_title_select";

	public const string TITLE_CONFIRM = "ui_controller_roulette_title_confirm";

	public const int ROULETTE_POS_START = 1;

	public const int ROULETTE_POS_END = 8;

	public static string GetSaveKey(int pos)
	{
		return string.Format("{0}_{1}_{2}", "ControllerRouletteCell", AzurWorld.playerMgr.myDisplayPlayerId, pos);
	}

	public static bool IsInRouletteRange(int pos)
	{
		if (pos >= 1)
		{
			return pos <= 8;
		}
		return false;
	}

	public static string GetText(string textKey)
	{
		TDWords data = TDWordsTable.GetData(textKey);
		if (!(data != null))
		{
			return textKey;
		}
		return data.words?.value;
	}

	public static bool IsControllerRouletteEditable()
	{
		TDBaseTable<TDControllerRouletteTable, TDControllerRoulette, int>.TableKeyEnumerator keysEnumerator = TDBaseTable<TDControllerRouletteTable, TDControllerRoulette, int>.GetInstance().GetKeysEnumerator();
		while (keysEnumerator.MoveNext())
		{
			TDControllerRoulette data = TDBaseTable<TDControllerRouletteTable, TDControllerRoulette, int>.GetData(keysEnumerator.Current);
			if (data.owner_roulette == 1 && data.type == 1 && IsInRouletteRange(data.default_wheel_slot) && !AzurWorld.IntegrateMgr.SystemUnlockModule.getSystemIsOpen(data.system_enum))
			{
				return false;
			}
		}
		return true;
	}
}
