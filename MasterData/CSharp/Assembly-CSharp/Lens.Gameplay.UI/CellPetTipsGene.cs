using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Protocal.Cs;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class CellPetTipsGene : UIModule
{
	private const string BIND_SHOW_RARITY = "show_rarity";

	private const string BIND_LOCK_COLOR = "lock_color";

	private const string BIND_COLOR_LINE = "color_line";

	private const string BIND_GENE_NAME_TEXT = "geneNameText";

	private const string BIND_GENE_DESC_TEXT = "geneDescText";

	private const string BIND_DNA_TYPE_IMG = "dnaTypeImg";

	private const string BIND_DNA_TYPE_COLOR = "dnaTypeColor";

	private const string BIND_DNA_TYPE_BG_COLOR = "dnaTypeBgColor";

	private const string BIND_SHOW_LOCK_INFO = "showLockInfo";

	private const string BIND_LOCK_INFO = "lockInfo";

	private const string BIND_ACTIVE_LINE = "active_line";

	private const string BIND_ACTIVE_DEBUFF_LINE = "active_debuffLine";

	private const string BIND_ACTIVE_LEVEL_LIST = "active_levelList";

	private const string BIND_ACTIVE_SPECIAL_LEVEL = "active_specialLevel";

	private static readonly string[] GeneColor = new string[6] { "#768797", "#a48976", "#7498b5", "#8f80b5", "#B182E3", "#FE5A4A" };

	private static readonly string[] LineColor = new string[6] { "#7B95AF", "#D7AB95", "#8CBFFF", "#BBA3F5", "#E4C2FF", "#FF6E5F" };

	private static readonly string[] GeneBgColor = new string[6] { "#262D34", "#37312D", "#1F2A35", "#2A253A", "#342641", "#421D28" };

	private static readonly string[] SpecialGeneColor = new string[6] { "#ffffff", "#F2BD8E", "#D99854", "#E58A61", "#FA644D", "#FA4D4D" };

	private static readonly string[] SpecialGeneBgColor = new string[6] { "#3E3E3E", "#3D2B2C", "#3D2B2C", "#3D2B2C", "#3D2B2C", "#3D2B2C" };

	public override void Created()
	{
	}

	public void SetData(NewGeneInfo geneInfo)
	{
		if (geneInfo != null)
		{
			int geneId = (int)geneInfo.geneId;
			int geneLv = (int)geneInfo.geneLv;
			bool flag = geneLv != 0;
			TDPetDna data = TDBaseTable<TDPetDnaTable, TDPetDna, int>.GetData(geneId);
			int num = Mathf.Clamp(data.rarity, 1, 6);
			bool flag2 = geneId >= 190000 && geneId < 200000;
			string[] array = (flag2 ? SpecialGeneColor : GeneColor);
			string[] array2 = (flag2 ? SpecialGeneBgColor : GeneBgColor);
			string text = array[num - 1];
			string htmlString = array2[num - 1];
			string htmlString2 = LineColor[num - 1];
			bool val = flag;
			bind.SetBool("show_rarity", val);
			if (ColorUtility.TryParseHtmlString(flag ? "#ffffff" : text, out var color))
			{
				bind.SetColor("lock_color", color);
			}
			if (ColorUtility.TryParseHtmlString(htmlString2, out var color2))
			{
				bind.SetColor("color_line", color2);
			}
			string val2 = ((data != null) ? data.name.value : string.Empty);
			bind.SetString("geneNameText", val2);
			TDSkillLevel skillLevel = TDSkillLevelTable.GetSkillLevel(geneId, Mathf.Max(1, geneLv));
			string val3 = ((skillLevel != null) ? skillLevel.skillDescribe.value : string.Empty);
			bind.SetString("geneDescText", val3);
			TDPetDnaType data2 = TDBaseTable<TDPetDnaTypeTable, TDPetDnaType, int>.GetData(data.type);
			string val4 = ((data2 != null && data2.icon != null && data2.icon.Length != 0) ? data2.icon[0] : string.Empty);
			bind.SetString("dnaTypeImg", val4);
			if (ColorUtility.TryParseHtmlString(text, out var color3))
			{
				bind.SetColor("dnaTypeColor", color3);
			}
			if (ColorUtility.TryParseHtmlString(htmlString, out var color4))
			{
				bind.SetColor("dnaTypeBgColor", color4);
			}
			bool flag3 = !flag && geneId != 0 && geneLv == 0;
			bind.SetBool("showLockInfo", flag3);
			if (flag3)
			{
				string val5 = ((skillLevel != null && skillLevel.name != null && skillLevel.name.Count > 0) ? skillLevel.name.get_Item(0).value : string.Empty);
				bind.SetString("lockInfo", val5);
			}
			bind.SetBool("active_line", flag && !flag2 && num <= 4);
			bind.SetBool("active_debuffLine", !flag && !flag2 && num <= 4);
			bind.SetBool("active_levelList", val: false);
			bind.SetBool("active_specialLevel", geneLv > 6);
		}
	}
}
