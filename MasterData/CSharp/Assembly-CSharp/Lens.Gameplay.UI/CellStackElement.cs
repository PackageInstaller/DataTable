using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Gameplay.Modules.BigWorld;

namespace Lens.Gameplay.UI;

public class CellStackElement : UIModule
{
	protected class Const
	{
		public static string img_icon = "img_icon";

		public static string img_bgNormal = "img_bgNormal";
	}

	private string[] BgBattleElement = new string[9] { "UI/Page/BattleHpBar/tex_battle_icon_echobg_2_fire.png", "UI/Page/BattleHpBar/tex_battle_icon_echobg_2_wind.png", "UI/Page/BattleHpBar/tex_battle_icon_echobg_2_earth.png", "UI/Page/BattleHpBar/tex_battle_icon_echobg_2_wood.png", "UI/Page/BattleHpBar/tex_battle_icon_echobg_2_ice.png", "UI/Page/BattleHpBar/tex_battle_icon_echobg_2_water.png", "UI/Page/BattleHpBar/tex_battle_icon_echobg_2_thunder.png", "UI/Page/BattleHpBar/tex_battle_icon_echobg_2_light.png", "UI/Page/BattleHpBar/tex_battle_icon_echobg_2_dark.png" };

	private StackElement _element;

	public override void Created()
	{
	}

	public void SetSameElement(StackElement element)
	{
		_element = element;
		Refresh();
	}

	private void Refresh()
	{
		if (_element == null || _element.free)
		{
			return;
		}
		TDBattleDamagetext data = TDBaseTable<TDBattleDamagetextTable, TDBattleDamagetext, int>.GetData(_element.elementId);
		if (!(data == null))
		{
			TDElementType data2 = TDBaseTable<TDElementTypeTable, TDElementType, int>.GetData(data.element);
			if (!(data2 == null))
			{
				bind.SetString(Const.img_icon, data2.petPuzzleIcon[0]);
				bind.SetString(Const.img_bgNormal, BgBattleElement[data.element - 1]);
			}
		}
	}
}
