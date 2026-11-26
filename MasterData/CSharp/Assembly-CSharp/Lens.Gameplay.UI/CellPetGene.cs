using System.Collections.Generic;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class CellPetGene : UIModule
{
	public class Const
	{
		public static string conditionIconColor = "conditionIconColor";

		public static string icon = "icon";

		public static string bg = "bg";

		public static string selected = "selected";

		public static string empty = "empty";

		public static string emptyColor = "emptyColor";

		public static string show_slot = "show_slot";

		public static string labelOnAcitve = "labelOnAcitve";

		public static string labelOffActive = "labelOffActive";

		public static string iconCodition = "iconCodition";

		public static string blueEffectActive = "blueEffectActive";

		public static string geneNameText = "geneNameText";

		public static string offGaneNameText = "offGaneNameText";

		public static string show_lockBg = "show_lockBg";

		public static string onClick_Choose = "onClick_Choose";
	}

	private List<string> geneColor = new List<string> { "#c3535d", "#ef8787", "#619ed4", "#b261d4", "#e19b56" };

	public override void Created()
	{
		bind.SetString(Const.icon, string.Empty);
		bind.SetString(Const.bg, string.Empty);
		bind.SetString(Const.iconCodition, string.Empty);
		bind.SetString(Const.geneNameText, string.Empty);
		bind.SetString(Const.offGaneNameText, string.Empty);
		bind.SetBool(Const.show_lockBg, val: false);
		bind.SetBool(Const.selected, val: false);
		bind.SetBool(Const.show_slot, val: false);
		bind.SetBool(Const.empty, val: false);
		bind.SetBool(Const.blueEffectActive, val: false);
		bind.SetBool(Const.labelOffActive, val: false);
		bind.SetBool(Const.labelOnAcitve, val: false);
		bind.SetColor(Const.conditionIconColor, Color.white);
		bind.SetColor(Const.emptyColor, Color.white);
		bind.SetAction(Const.onClick_Choose, OnClick_Choose);
	}

	public void Refresh(int petDnaId)
	{
		if (petDnaId == 0)
		{
			bind.SetBool(Const.show_slot, val: false);
			bind.SetBool(Const.empty, val: true);
			return;
		}
		bind.SetBool(Const.show_slot, val: true);
		bind.SetBool(Const.empty, val: false);
		TDPetDna data = TDBaseTable<TDPetDnaTable, TDPetDna, int>.GetData(petDnaId, showErrorTips: false);
		int rarity = data.rarity;
		string val = ((data.iconEffect != null && data.iconEffect.Length != 0) ? data.iconEffect[0] : string.Empty);
		string val2 = ((data.iconCondition != null && data.iconCondition.Length != 0) ? data.iconCondition[0] : string.Empty);
		bind.SetString(Const.icon, val);
		bind.SetString(Const.iconCodition, val2);
		int num = ((!data.isRarity) ? 1 : 2);
		string val3 = $"UI/Atlas/PetDna/tex_icon_petdna_bg_quality_{rarity}_{num}.png";
		bind.SetString(Const.bg, val3);
		ColorUtility.TryParseHtmlString(geneColor.get_Item(rarity - 1), out var color);
		bind.SetColor(Const.conditionIconColor, color);
	}

	public void OnClick_Choose()
	{
	}
}
