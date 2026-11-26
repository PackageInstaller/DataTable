using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using UnityEngine;
using UnityEngine.Events;
using XLua;

namespace Lens.Gameplay.UI;

public class CellHeroTrialDetails : UIModule
{
	protected const string TXT_NAME = "txt_name";

	protected const string TXT_NAME_DECORATE = "txt_name_decorate";

	protected const string LIST_STAR = "list_star";

	protected const string ON_CLICK_DETAIL = "on_click_detail";

	protected const string IMG_PROFESSION_ICON_SUB_MAIN = "img_profession_iconSubMain";

	protected const string IMG_HERO_POS_ICON = "img_heroPosIcon";

	protected const string GO_ELEMENT_SUB = "go_elementSub";

	protected const string GO_ELEMENT_MAIN = "go_elementMain";

	protected const string IMG_PROFESSION_ICON_SUB = "img_profession_iconSub";

	protected const string IMG_PROFESSION_ICON_MAIN = "img_profession_iconMain";

	protected const string IMG_MARK = "img_mark";

	protected LTextMeshProUGUIBinderWrap<string> m_txtName;

	protected LTextMeshProUGUIBinderWrap<string> m_txtNameDecorate;

	protected LListBinderModuleWrap<cellStarContainer> m_listStar;

	protected LButtonBinderWrap<UnityAction> m_onClickDetail;

	protected LImageBinderWrap<string> m_imgProfessionIconSubMain;

	protected LImageBinderWrap<string> m_imgHeroPosIcon;

	protected GameObjectBinderWrapBool m_goElementSub;

	protected GameObjectBinderWrapBool m_goElementMain;

	protected LImageBinderWrap<string> m_imgProfessionIconSub;

	protected LImageBinderWrap<string> m_imgProfessionIconMain;

	protected LImageBinderWrap<string> m_imgMark;

	protected const string ANIM = "anim";

	protected Animation m_anim;

	private int m_heroId;

	private const string ANIM_FADE_IN = "anim_cellherotrialdetails_in";

	public override void BindComponent()
	{
		base.BindComponent();
		m_anim = bind.GetComponent<Animation>("anim");
		m_txtName = new LTextMeshProUGUIBinderWrap<string>("txt_name", bind);
		m_txtNameDecorate = new LTextMeshProUGUIBinderWrap<string>("txt_name_decorate", bind);
		m_listStar = new LListBinderModuleWrap<cellStarContainer>("list_star", bind, this);
		m_onClickDetail = new LButtonBinderWrap<UnityAction>("on_click_detail", bind);
		m_imgProfessionIconSubMain = new LImageBinderWrap<string>("img_profession_iconSubMain", bind);
		m_imgHeroPosIcon = new LImageBinderWrap<string>("img_heroPosIcon", bind);
		m_goElementSub = new GameObjectBinderWrapBool("go_elementSub", bind);
		m_goElementMain = new GameObjectBinderWrapBool("go_elementMain", bind);
		m_imgProfessionIconSub = new LImageBinderWrap<string>("img_profession_iconSub", bind);
		m_imgProfessionIconMain = new LImageBinderWrap<string>("img_profession_iconMain", bind);
		m_imgMark = new LImageBinderWrap<string>("img_mark", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_listStar.Dispose();
	}

	public override void Created()
	{
		m_listStar.SetOnAddAction(_OnListStarAddCell);
		m_onClickDetail.Add = _OnClickDetail;
	}

	public override void Destroy()
	{
		m_listStar.SetOnAddAction(null);
		m_onClickDetail.Remove = _OnClickDetail;
		base.Destroy();
	}

	public void SetHeroId(int heroId)
	{
		TDHero data = TDBaseTable<TDHeroTable, TDHero, int>.GetData(heroId);
		if (!(data == null))
		{
			m_heroId = heroId;
			m_txtName.Value = data.name.ToString();
			m_txtNameDecorate.Value = data.englishName;
			m_listStar.Count = data.rarity + 1;
			TDProfession data2 = TDBaseTable<TDProfessionTable, TDProfession, int>.GetData(data.position);
			if (data2 != null && data2.icon != null && data2.icon.Length > 5)
			{
				m_imgMark.Value = data2.icon[5];
			}
			SetElementData(heroId);
		}
	}

	public void SetElementData(int id, DataConst.ResType type = DataConst.ResType.hero)
	{
		int num = 0;
		bool flag = false;
		TDHero data = TDBaseTable<TDHeroTable, TDHero, int>.GetData(id);
		if (data != null)
		{
			int element = data.element;
			num = data.subElement;
			TDElementType data2 = TDBaseTable<TDElementTypeTable, TDElementType, int>.GetData(element);
			flag = num != 0;
			if (flag)
			{
				TDElementType data3 = TDBaseTable<TDElementTypeTable, TDElementType, int>.GetData(num);
				m_imgProfessionIconSubMain.Value = data2.teamElementIcon[0];
				m_imgProfessionIconSub.Value = data3.teamElementIcon[1];
			}
			else
			{
				m_imgProfessionIconMain.Value = data2.teamElementIcon[2];
			}
			m_goElementSub.Value = flag;
			m_goElementMain.Value = !flag;
		}
		else
		{
			MJLog.LogError("Hero not found: {0}", id);
		}
	}

	private void _OnListStarAddCell(GameObject go, int index, bool isAnim, cellStarContainer cell)
	{
		cell?.Refresh(1, bActive: true);
	}

	private void _OnClickDetail()
	{
		LuaUIOptions luaOptions = UIManager.luaMiddleware.GetLuaOptions();
		LuaTable luaTable = LuaManager.GetLuaEnv().NewTable();
		luaTable.Set(1, m_heroId);
		luaOptions.table.Set("heroIdList", luaTable);
		luaOptions.table.Set("pageType", 2);
		UIManager.Open("pageHero", luaOptions);
	}

	public void PlayFadeIn()
	{
		AnimationState animationState = m_anim.get_Item("anim_cellherotrialdetails_in");
		if (animationState != null)
		{
			m_anim.Stop("anim_cellherotrialdetails_in");
			animationState.time = 0f;
		}
		m_anim.Play("anim_cellherotrialdetails_in");
	}
}
