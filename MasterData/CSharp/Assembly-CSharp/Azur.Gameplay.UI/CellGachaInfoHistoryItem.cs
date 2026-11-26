using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Azur.Gameplay.UI;

public class CellGachaInfoHistoryItem : UIModule
{
	private const string TXT_ROLE = "txt_role";

	private const string TXT_GRATE = "txt_grate";

	private const string TXT_GACHA_NAME = "txt_gachaName";

	private const string TXT_TIME = "txt_time";

	private const string GO_BG_NORMAL = "go_bgNormal";

	private const string GO_BG_LAST = "go_bgLast";

	private const string IMG_BG_NORMAL_COL = "img_bgNormalCol";

	private const string IMG_BG_LAST_COL = "img_bgLastCol";

	private const string TXT_GRATE_COL = "txt_grateCol";

	private LTextMeshProUGUIBinderWrap<string> m_txtRole;

	private LTextMeshProUGUIBinderWrap<string> m_txtGrate;

	private LTextMeshProUGUIBinderWrap<string> m_txtGachaName;

	private LTextMeshProUGUIBinderWrap<string> m_txtTime;

	private GameObjectBinderWrapBool m_goBgNormal;

	private GameObjectBinderWrapBool m_goBgLast;

	private LImageBinderWrapColor m_imgBgNormalCol;

	private LImageBinderWrapColor m_imgBgLastCol;

	private LTextMeshProUGUIBinderWrapColor m_txtGrateCol;

	public override void BindComponent()
	{
		base.BindComponent();
		m_txtRole = new LTextMeshProUGUIBinderWrap<string>("txt_role", bind);
		m_txtGrate = new LTextMeshProUGUIBinderWrap<string>("txt_grate", bind);
		m_txtGachaName = new LTextMeshProUGUIBinderWrap<string>("txt_gachaName", bind);
		m_txtTime = new LTextMeshProUGUIBinderWrap<string>("txt_time", bind);
		m_goBgNormal = new GameObjectBinderWrapBool("go_bgNormal", bind);
		m_goBgLast = new GameObjectBinderWrapBool("go_bgLast", bind);
		m_imgBgNormalCol = new LImageBinderWrapColor("img_bgNormalCol", bind);
		m_imgBgLastCol = new LImageBinderWrapColor("img_bgLastCol", bind);
		m_txtGrateCol = new LTextMeshProUGUIBinderWrapColor("txt_grateCol", bind);
	}

	public override void Created()
	{
	}

	public override void Destroy()
	{
		base.Destroy();
	}

	public void SetData(GachaManager.GachaHistory data, int index, bool isLast)
	{
		m_goBgNormal.Value = !isLast;
		m_goBgLast.Value = isLast;
		string htmlString = "#b2b2b2";
		string htmlString2 = "#6D6D6D";
		float a = ((index % 2 == 0) ? 0.1f : 0f);
		if (data == null)
		{
			m_txtGachaName.Value = "";
			m_txtGrate.Value = "";
			m_txtRole.Value = "";
			m_txtTime.Value = "";
		}
		else
		{
			if ((long)data.itemType == 1)
			{
				m_txtRole.Value = TDWordsTable.GetData("ui_character").words.value;
			}
			else if ((long)data.itemType == 9)
			{
				m_txtRole.Value = TDWordsTable.GetData("ui_hero_soulessence").words.value;
			}
			int num = 0;
			if ((long)data.itemType == 1)
			{
				num = TDBaseTable<TDHeroTable, TDHero, int>.GetData(data.itemId).rarity;
			}
			else if ((long)data.itemType == 9)
			{
				num = TDBaseTable<TDSoulessenceTable, TDSoulessence, int>.GetData(data.itemId).rarity;
			}
			switch (num)
			{
			case 3:
				htmlString = "#9281c5";
				htmlString2 = "#8761F4";
				a = 0.2f;
				break;
			case 4:
				htmlString = "#efda91";
				htmlString2 = "#E98900";
				a = 0.5f;
				break;
			}
			ItemManager.ItemConfigData itemConfig = AzurWorld.ItemMgr.getItemConfig(data.itemType, data.itemId);
			m_txtGrate.Value = itemConfig.name + "(" + string.Format(TDWordsTable.GetValue("ui_gacha_details_level"), num + 1) + ")";
			TDGacha data2 = TDBaseTable<TDGachaTable, TDGacha, int>.GetData(data.poolId);
			if (data2 != null)
			{
				m_txtGachaName.Value = data2.gachaName.value;
			}
			m_txtTime.Value = TimeUtility.GetTimeStringWithFormat(data.gachaTime, "yyyy-MM-dd HH:mm");
		}
		ColorUtility.TryParseHtmlString(htmlString, out var color);
		ColorUtility.TryParseHtmlString(htmlString2, out var color2);
		m_txtGrateCol.Value = color2;
		color.a = a;
		m_imgBgNormalCol.Value = color;
		m_imgBgLastCol.Value = color;
	}
}
