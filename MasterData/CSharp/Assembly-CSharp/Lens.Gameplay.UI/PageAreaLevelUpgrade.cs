using Azur.Gameplay;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

[CSPage("pageAreaLevelUpgrade")]
public class PageAreaLevelUpgrade : Page
{
	private const string BTN_CLOSE = "btnClose";

	private const string TXT_AREA_NAME = "txtAreaName";

	private const string IMG_CUR_LVL = "imgCurLvl";

	private const string IMG_NEW_LVL = "imgNewLvl";

	private const string CLOSE_BTN = "closeBtn";

	private const string IMG_AREA_ICON = "imgAreaIcon";

	private const string TXT_AREA_LEVEL_NAME = "txtAreaLevelName";

	private const string IMG_AREA_ICON1 = "imgAreaIcon1";

	private GameObjectBinderWrapBool m_btnClose;

	private LTextMeshProUGUIBinderWrap<string> m_txtAreaName;

	private LImageBinderWrap<string> m_imgCurLvl;

	private LImageBinderWrap<string> m_imgNewLvl;

	private LButtonBinderWrap<UnityAction> m_closeBtn;

	private LImageBinderWrap<string> m_imgAreaIcon;

	private LTextMeshProUGUIBinderWrap<string> m_txtAreaLevelName;

	private LImageBinderWrap<string> m_imgAreaIcon1;

	private const string IMG_NEW_LV = "imgNewLv";

	private const string IMG_CUR_LV = "imgCurLv";

	private LImage m_imgNewLv;

	private LImage m_imgCurLv;

	private int m_areaType;

	private int m_fromLv;

	private int m_toLv;

	public override void BindComponent()
	{
		base.BindComponent();
		m_imgNewLv = bind.GetComponent<LImage>("imgNewLv");
		m_imgCurLv = bind.GetComponent<LImage>("imgCurLv");
		m_btnClose = new GameObjectBinderWrapBool("btnClose", bind);
		m_txtAreaName = new LTextMeshProUGUIBinderWrap<string>("txtAreaName", bind);
		m_imgCurLvl = new LImageBinderWrap<string>("imgCurLvl", bind);
		m_imgNewLvl = new LImageBinderWrap<string>("imgNewLvl", bind);
		m_closeBtn = new LButtonBinderWrap<UnityAction>("closeBtn", bind);
		m_imgAreaIcon = new LImageBinderWrap<string>("imgAreaIcon", bind);
		m_txtAreaLevelName = new LTextMeshProUGUIBinderWrap<string>("txtAreaLevelName", bind);
		m_imgAreaIcon1 = new LImageBinderWrap<string>("imgAreaIcon1", bind);
	}

	public override void Created()
	{
		m_closeBtn.Add = OnClickClosePage;
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		InitPageData();
		RefreshPage();
	}

	private void InitPageData()
	{
		if (options is PageAreaLevelUpgradeParams pageAreaLevelUpgradeParams)
		{
			m_areaType = pageAreaLevelUpgradeParams.areaType;
			m_fromLv = pageAreaLevelUpgradeParams.fromLv;
			m_toLv = pageAreaLevelUpgradeParams.toLv;
		}
		else if (options is LuaUIOptions luaUIOptions)
		{
			m_areaType = luaUIOptions.Get<int>("areaType");
			m_fromLv = luaUIOptions.Get<int>("fromLv");
			m_toLv = luaUIOptions.Get<int>("toLv");
		}
	}

	private void RefreshPage()
	{
		if (m_areaType > 0 && m_toLv > 0 && m_fromLv > 0)
		{
			KiBoDuelStore store = StoreManager.GetStore<KiBoDuelStore>();
			int areaType = m_areaType;
			int fromLv = m_fromLv;
			int toLv = m_toLv;
			TDKiboDuelAreaType data = TDBaseTable<TDKiboDuelAreaTypeTable, TDKiboDuelAreaType, int>.GetData(areaType);
			TDKiboDuelAreaLevel kiboDuelArealLevelConfigByAreaTypeAndLevel = store.GetKiboDuelArealLevelConfigByAreaTypeAndLevel(areaType, fromLv);
			TDKiboDuelAreaLevel kiboDuelArealLevelConfigByAreaTypeAndLevel2 = store.GetKiboDuelArealLevelConfigByAreaTypeAndLevel(areaType, toLv);
			string value = string.Empty;
			if (kiboDuelArealLevelConfigByAreaTypeAndLevel.level_num != null && kiboDuelArealLevelConfigByAreaTypeAndLevel.level_num.Length != 0)
			{
				value = kiboDuelArealLevelConfigByAreaTypeAndLevel.level_num[0];
			}
			string value2 = string.Empty;
			if (kiboDuelArealLevelConfigByAreaTypeAndLevel2.level_num != null && kiboDuelArealLevelConfigByAreaTypeAndLevel2.level_num.Length != 0)
			{
				value2 = kiboDuelArealLevelConfigByAreaTypeAndLevel2.level_num[0];
			}
			string value3 = string.Empty;
			if (data.uiIcon != null && data.uiIcon.Length != 0)
			{
				value3 = data.uiIcon[0];
			}
			string arg = data.name.ToString();
			string value4 = $"{arg}{DataConst.Number2Roma.get_Item(toLv)}";
			m_txtAreaName.Value = value4;
			m_txtAreaLevelName.Value = value4;
			m_imgAreaIcon.Value = value3;
			m_imgAreaIcon1.Value = value3;
			m_imgCurLvl.Value = value;
			m_imgNewLvl.Value = value2;
			m_btnClose.Value = true;
			m_imgNewLv.SetNativeSize();
			m_imgCurLv.SetNativeSize();
		}
	}

	private void OnClickClosePage()
	{
		UIManager.Close(name);
		StoreManager.GetStore<KiBoDuelStore>()?.ToNextAreaLevelUp();
	}
}
