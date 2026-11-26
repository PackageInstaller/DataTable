using Azur.Gameplay;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Gameplay.Modules.Integrate;
using Lens.Framework.UI;
using Lens.Framework.Utility;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.Util;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Lens.Gameplay.UI;

[CSPage("pageHeroGradePic")]
public class PageHeroGradePic : Page, ITopBarRefreshable
{
	protected const string GO_POINT1 = "go_point1";

	protected const string GO_POINT3 = "go_point3";

	protected const string GO_POINT5 = "go_point5";

	protected const string GO_POINT_BG = "go_pointBg";

	protected const string BTN_EXIT = "btn_exit";

	protected const string IMG_POINT1_2 = "img_point1_2";

	protected const string IMG_POINT3_2 = "img_point3_2";

	protected const string IMG_POINT5_2 = "img_point5_2";

	protected const string TXT_POINT_BG_TITLE = "txt_pointBgTitle";

	protected const string TXT_POINT_BG_DESC = "txt_pointBgDesc";

	protected const string TXT_POINT1_1 = "txt_point1_1";

	protected const string TXT_POINT1_2 = "txt_point1_2";

	protected const string TXT_POINT1_3 = "txt_point1_3";

	protected const string TXT_POINT3_1 = "txt_point3_1";

	protected const string TXT_POINT3_2 = "txt_point3_2";

	protected const string TXT_POINT3_3 = "txt_point3_3";

	protected const string TXT_POINT5_1 = "txt_point5_1";

	protected const string TXT_POINT5_2 = "txt_point5_2";

	protected const string TXT_POINT5_3 = "txt_point5_3";

	protected const string TXT_POINT5_4 = "txt_point5_4";

	protected const string TXT_BG1 = "txt_bg1";

	protected const string TXT_BG2 = "txt_bg2";

	protected const string TXT_TITLE5 = "txt_title5";

	protected const string TXT_TITLE3 = "txt_title3";

	protected const string TXT_TITLE1 = "txt_title1";

	protected const string GO_EXIT_TIPS = "go_exitTips";

	protected const string GO_EXIT = "go_exit";

	protected const string GO_IMG_BG = "go_imgBg";

	protected GameObjectBinderWrapBool m_goPoint1;

	protected GameObjectBinderWrapBool m_goPoint3;

	protected GameObjectBinderWrapBool m_goPoint5;

	protected GameObjectBinderWrapBool m_goPointBg;

	protected LButtonBinderWrap<UnityAction> m_btnExit;

	protected LImageBinderWrap<string> m_imgPoint12;

	protected LImageBinderWrap<string> m_imgPoint32;

	protected LImageBinderWrap<string> m_imgPoint52;

	protected LTextMeshProUGUIBinderWrap<string> m_txtPointBgTitle;

	protected LTextMeshProUGUIBinderWrap<string> m_txtPointBgDesc;

	protected LTextMeshProUGUIBinderWrap<string> m_txtPoint11;

	protected LTextMeshProUGUIBinderWrap<string> m_txtPoint12;

	protected LTextMeshProUGUIBinderWrap<string> m_txtPoint13;

	protected LTextMeshProUGUIBinderWrap<string> m_txtPoint31;

	protected LTextMeshProUGUIBinderWrap<string> m_txtPoint32;

	protected LTextMeshProUGUIBinderWrap<string> m_txtPoint33;

	protected LTextMeshProUGUIBinderWrap<string> m_txtPoint51;

	protected LTextMeshProUGUIBinderWrap<string> m_txtPoint52;

	protected LTextMeshProUGUIBinderWrap<string> m_txtPoint53;

	protected LTextMeshProUGUIBinderWrap<string> m_txtPoint54;

	protected LTextMeshProUGUIBinderWrap<string> m_txtBg1;

	protected LTextMeshProUGUIBinderWrap<string> m_txtBg2;

	protected LTextMeshProUGUIBinderWrap<string> m_txtTitle5;

	protected LTextMeshProUGUIBinderWrap<string> m_txtTitle3;

	protected LTextMeshProUGUIBinderWrap<string> m_txtTitle1;

	protected GameObjectBinderWrapBool m_goExitTips;

	protected GameObjectBinderWrapBool m_goExit;

	protected GameObjectBinderWrapBool m_goImgBg;

	protected const string IMG_POINT1_1 = "img_point1_1";

	protected const string IMG_POINT3_1 = "img_point3_1";

	protected const string IMG_POINT5_1 = "img_point5_1";

	protected const string IMG_POINT_BG = "img_pointBg";

	protected const string HORIZONTAL1 = "horizontal1";

	protected const string HORIZONTAL3 = "horizontal3";

	protected const string HORIZONTAL5 = "horizontal5";

	protected const string IMG_BG = "img_bg";

	protected const string ANIM = "anim";

	protected LImage m_imgPoint11;

	protected LImage m_imgPoint31;

	protected LImage m_imgPoint51;

	protected LImage m_imgPointBg;

	protected RectTransform m_horizontal1;

	protected RectTransform m_horizontal3;

	protected RectTransform m_horizontal5;

	protected LImage m_imgBg;

	protected Animation m_anim;

	private TimerComponent m_TimerComponent;

	private int index;

	public override void BindComponent()
	{
		base.BindComponent();
		m_imgPoint11 = bind.GetComponent<LImage>("img_point1_1");
		m_imgPoint31 = bind.GetComponent<LImage>("img_point3_1");
		m_imgPoint51 = bind.GetComponent<LImage>("img_point5_1");
		m_imgPointBg = bind.GetComponent<LImage>("img_pointBg");
		m_horizontal1 = bind.GetComponent<RectTransform>("horizontal1");
		m_horizontal3 = bind.GetComponent<RectTransform>("horizontal3");
		m_horizontal5 = bind.GetComponent<RectTransform>("horizontal5");
		m_imgBg = bind.GetComponent<LImage>("img_bg");
		m_anim = bind.GetComponent<Animation>("anim");
		m_goPoint1 = new GameObjectBinderWrapBool("go_point1", bind);
		m_goPoint3 = new GameObjectBinderWrapBool("go_point3", bind);
		m_goPoint5 = new GameObjectBinderWrapBool("go_point5", bind);
		m_goPointBg = new GameObjectBinderWrapBool("go_pointBg", bind);
		m_btnExit = new LButtonBinderWrap<UnityAction>("btn_exit", bind);
		m_imgPoint12 = new LImageBinderWrap<string>("img_point1_2", bind);
		m_imgPoint32 = new LImageBinderWrap<string>("img_point3_2", bind);
		m_imgPoint52 = new LImageBinderWrap<string>("img_point5_2", bind);
		m_txtPointBgTitle = new LTextMeshProUGUIBinderWrap<string>("txt_pointBgTitle", bind);
		m_txtPointBgDesc = new LTextMeshProUGUIBinderWrap<string>("txt_pointBgDesc", bind);
		m_txtPoint11 = new LTextMeshProUGUIBinderWrap<string>("txt_point1_1", bind);
		m_txtPoint12 = new LTextMeshProUGUIBinderWrap<string>("txt_point1_2", bind);
		m_txtPoint13 = new LTextMeshProUGUIBinderWrap<string>("txt_point1_3", bind);
		m_txtPoint31 = new LTextMeshProUGUIBinderWrap<string>("txt_point3_1", bind);
		m_txtPoint32 = new LTextMeshProUGUIBinderWrap<string>("txt_point3_2", bind);
		m_txtPoint33 = new LTextMeshProUGUIBinderWrap<string>("txt_point3_3", bind);
		m_txtPoint51 = new LTextMeshProUGUIBinderWrap<string>("txt_point5_1", bind);
		m_txtPoint52 = new LTextMeshProUGUIBinderWrap<string>("txt_point5_2", bind);
		m_txtPoint53 = new LTextMeshProUGUIBinderWrap<string>("txt_point5_3", bind);
		m_txtPoint54 = new LTextMeshProUGUIBinderWrap<string>("txt_point5_4", bind);
		m_txtBg1 = new LTextMeshProUGUIBinderWrap<string>("txt_bg1", bind);
		m_txtBg2 = new LTextMeshProUGUIBinderWrap<string>("txt_bg2", bind);
		m_txtTitle5 = new LTextMeshProUGUIBinderWrap<string>("txt_title5", bind);
		m_txtTitle3 = new LTextMeshProUGUIBinderWrap<string>("txt_title3", bind);
		m_txtTitle1 = new LTextMeshProUGUIBinderWrap<string>("txt_title1", bind);
		m_goExitTips = new GameObjectBinderWrapBool("go_exitTips", bind);
		m_goExit = new GameObjectBinderWrapBool("go_exit", bind);
		m_goImgBg = new GameObjectBinderWrapBool("go_imgBg", bind);
	}

	public override void Created()
	{
		m_TimerComponent = AddComponent<TimerComponent>();
		m_btnExit.Add = OnClickClose;
	}

	public void OnRefreshTopBar()
	{
		AzurWorld.IntegrateMgr.TopBarModule.SetIgnoreParentLayer(bIgnore: true);
		AzurWorld.IntegrateMgr.TopBarModule.SetTopBarLayer("UI_TopLayer");
		AzurWorld.IntegrateMgr.TopBarModule.SetTopBarCanvasSortOrderOffset(10);
		AzurWorld.IntegrateMgr.TopBarModule.SetTopBarVisible(index == 6);
	}

	public override void Destroy()
	{
		AzurWorld.IntegrateMgr.TopBarModule.SetIgnoreParentLayer(bIgnore: false);
		AzurWorld.IntegrateMgr.TopBarModule.SetTopBarCanvasSortOrderOffset(9);
		base.Destroy();
		m_btnExit.Remove = OnClickClose;
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		if (options is LuaUIOptions luaUIOptions)
		{
			int heroId = luaUIOptions.Get<int>("heroId");
			int num = luaUIOptions.Get<int>("index");
			SetData(heroId, num);
		}
	}

	public override void OnShow()
	{
		base.OnShow();
	}

	public override void OnClose()
	{
		AzurWorld.IntegrateMgr.TopBarModule.SetIgnoreParentLayer(bIgnore: false);
		AzurWorld.IntegrateMgr.TopBarModule.SetTopBarCanvasSortOrderOffset(9);
		base.OnClose();
	}

	private void SetData(int heroId, int index)
	{
		this.index = index;
		TDHeroGrade dataByHero = TDHeroGradeTable.GetDataByHero(heroId, index);
		TDHero data = TDBaseTable<TDHeroTable, TDHero, int>.GetData(heroId);
		m_goPoint1.Value = index == 1;
		m_goPoint3.Value = index == 3;
		m_goPoint5.Value = index == 5;
		m_goPointBg.Value = index == 6;
		m_goImgBg.Value = index == 6;
		m_goExit.Value = index != 6;
		string folderIllustration = "Assets/ResourcesAssets/UI/Texture/HeroGrade/";
		string folderTexture = "Assets/Arts/UI/Page/HeroGradeTips/";
		string pathFormat = "tex_hero_grade_{0}_illustration_0{1}_unlock.png";
		string texturePath = "tex_hero_grade_{0}_illustration_pic_0{1}.png";
		m_goExitTips.Value = index != 6;
		string value = (GameUtil.IsMainHero(data.id) ? TDWordsTable.Get("ui_hero_grade_main_hero_name") : data.name.value);
		switch (index)
		{
		case 6:
		{
			string path = GetIllustrationResourcePath("tex_hero_grade_{0}_bg_unlock.png", index);
			m_imgPointBg.LoadSprite(path, isAtlas: false);
			m_imgBg.LoadSprite(path, isAtlas: false);
			m_txtBg1.Value = dataByHero.picText1.value;
			m_txtBg2.Value = dataByHero.picText2.value;
			break;
		}
		case 1:
			m_imgPoint11.LoadSprite(GetIllustrationResourcePath(pathFormat, index), isAtlas: false);
			m_imgPoint12.Value = GetTextureResourcePath(index);
			m_txtPoint11.Value = dataByHero.picText1.value;
			m_txtPoint12.Value = dataByHero.picText2.value;
			m_txtPoint13.Value = dataByHero.picText3.value;
			m_txtTitle1.Value = value;
			break;
		case 3:
			m_imgPoint31.LoadSprite(GetIllustrationResourcePath(pathFormat, index), isAtlas: false);
			m_imgPoint32.Value = GetTextureResourcePath(index);
			m_txtPoint31.Value = dataByHero.picText1.value;
			m_txtPoint32.Value = dataByHero.picText2.value;
			m_txtPoint33.Value = dataByHero.picText3.value;
			m_txtTitle3.Value = value;
			break;
		case 5:
			m_imgPoint51.LoadSprite(GetIllustrationResourcePath(pathFormat, index), isAtlas: false);
			m_imgPoint52.Value = GetTextureResourcePath(index);
			m_txtPoint51.Value = dataByHero.picText1.value;
			m_txtPoint52.Value = dataByHero.picText2.value;
			m_txtPoint53.Value = dataByHero.picText3.value;
			m_txtPoint54.Value = dataByHero.picText4.value;
			m_txtTitle5.Value = value;
			break;
		}
		LayoutRebuilder.ForceRebuildLayoutImmediate(m_horizontal1);
		LayoutRebuilder.ForceRebuildLayoutImmediate(m_horizontal3);
		LayoutRebuilder.ForceRebuildLayoutImmediate(m_horizontal5);
		string GetIllustrationResourcePath(string format, int picIndex)
		{
			string text = folderIllustration + string.Format(format, heroId, picIndex);
			if (LuaUtility.ExistsAsset(text))
			{
				return text;
			}
			return folderIllustration + string.Format(format, 108003, picIndex);
		}
		string GetTextureResourcePath(int picIndex)
		{
			string text = folderTexture + string.Format(texturePath, heroId, picIndex);
			if (LuaUtility.ExistsAsset(text))
			{
				return text;
			}
			return folderTexture + string.Format(texturePath, 108003, picIndex);
		}
	}

	private void OnClickClose()
	{
		UIManager.Close("pageHeroGradePic");
	}
}
