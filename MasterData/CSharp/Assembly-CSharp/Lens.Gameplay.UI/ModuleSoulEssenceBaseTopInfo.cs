using System.Collections.Generic;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;
using XLua;

namespace Lens.Gameplay.UI;

public class ModuleSoulEssenceBaseTopInfo : UIModule
{
	protected const string TXT_LEVEL = "txt_level";

	protected const string TXT_MAX_LEVEL = "txt_max_level";

	protected const string TXT_EXP = "txt_exp";

	protected const string TXT_EXP_MAX = "txt_exp_max";

	protected const string IMG_EXP_SLIDER = "img_exp_slider";

	protected const string IMG_OWNER = "img_owner";

	protected const string LIST_STAR = "list_star";

	protected const string ACTIVE_OWNER = "active_owner";

	protected const string ACTIVE_TXT_EXP = "active_txt_exp";

	protected const string ACTIVE_TXT_MAX = "active_txt_max";

	protected LTextMeshProUGUIBinderWrap<string> m_txtLevel;

	protected LTextMeshProUGUIBinderWrap<string> m_txtMaxLevel;

	protected LTextMeshProUGUIBinderWrap<string> m_txtExp;

	protected LTextMeshProUGUIBinderWrap<string> m_txtExpMax;

	protected LImageBinderWrapFloat m_imgExpSlider;

	protected LImageBinderWrap<string> m_imgOwner;

	protected LListBinderModuleWrap<cellStarContainer> m_listStar;

	protected GameObjectBinderWrapBool m_activeOwner;

	protected GameObjectBinderWrapBool m_activeTxtExp;

	protected GameObjectBinderWrapBool m_activeTxtMax;

	protected const string RECT_IMG_OWNER = "rect_img_owner";

	protected RectTransform m_rectImgOwner;

	private int m_itemId;

	private int m_guid;

	public override void BindComponent()
	{
		base.BindComponent();
		m_rectImgOwner = bind.GetComponent<RectTransform>("rect_img_owner");
		m_txtLevel = new LTextMeshProUGUIBinderWrap<string>("txt_level", bind);
		m_txtMaxLevel = new LTextMeshProUGUIBinderWrap<string>("txt_max_level", bind);
		m_txtExp = new LTextMeshProUGUIBinderWrap<string>("txt_exp", bind);
		m_txtExpMax = new LTextMeshProUGUIBinderWrap<string>("txt_exp_max", bind);
		m_imgExpSlider = new LImageBinderWrapFloat("img_exp_slider", bind);
		m_imgOwner = new LImageBinderWrap<string>("img_owner", bind);
		m_listStar = new LListBinderModuleWrap<cellStarContainer>("list_star", bind, this);
		m_activeOwner = new GameObjectBinderWrapBool("active_owner", bind);
		m_activeTxtExp = new GameObjectBinderWrapBool("active_txt_exp", bind);
		m_activeTxtMax = new GameObjectBinderWrapBool("active_txt_max", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_listStar.Dispose();
	}

	public override void Created()
	{
		m_listStar.SetOnAddAction(_OnListStarAddCell);
	}

	public override void OnShow()
	{
		base.OnShow();
		if (m_itemId > 0 && m_guid > 0)
		{
			_RefreshModule();
		}
	}

	public override void OnClose()
	{
		base.OnClose();
		m_listStar.SetOnAddAction(null);
	}

	public void InitData(int itemId, int guid)
	{
		m_itemId = itemId;
		m_guid = guid;
		_RefreshModule();
	}

	private void _RefreshModule()
	{
		TDSoulessence data = TDBaseTable<TDSoulessenceTable, TDSoulessence, int>.GetData(m_itemId);
		SoulEssenceManager.SoulessenceItem soulessenceItem = AzurWorld.SoulEssenceMgr.getsoulessenceItem(m_guid);
		if (!(data == null) && soulessenceItem != null)
		{
			_RefreshOwner(soulessenceItem.wearHero);
			m_listStar.Count = TDGameTable.GetData("SOULESSENCE_MAX_GRADE").intVal - 1;
			int maxLevelByUnlockedRank = AzurWorld.SoulEssenceMgr.getMaxLevelByUnlockedRank(soulessenceItem.soulEssenceId);
			m_txtLevel.Value = soulessenceItem.level.ToString();
			m_txtMaxLevel.Value = maxLevelByUnlockedRank.ToString();
			int expMax = AzurWorld.SoulEssenceMgr.getExpMax(soulessenceItem.soulEssenceId, soulessenceItem.level);
			float value = ((expMax > 0) ? Mathf.Clamp01((float)soulessenceItem.exp / (float)expMax) : 0f);
			bool flag = soulessenceItem.level >= AzurWorld.SoulEssenceMgr.getMaxLevelByRank(m_itemId, soulessenceItem.rank);
			m_activeTxtMax.Value = !flag;
			if (flag)
			{
				value = 1f;
				m_txtExp.Value = "MAX";
			}
			else
			{
				m_txtExp.Value = soulessenceItem.exp.ToString();
				m_txtExpMax.Value = $"/{expMax}";
			}
			m_imgExpSlider.Value = value;
		}
	}

	private void _RefreshOwner(ulong heroGuid)
	{
		if (heroGuid != 0)
		{
			Azur.Gameplay.PlayerModule.HeroData hero = AzurWorld.heroMgr.GetHero(heroGuid);
			LuaTable luaTable = LuaTableExtension.DoFunc<int, LuaTable>(t1: hero.configId, tab: LuaShitManager.GetTable("L_ItemTplManager"), key: "getHeroItem");
			m_activeOwner.Value = true;
			string text = luaTable.Get<string>("icon_small");
			int num = 1;
			LuaTable table = LuaShitManager.GetTable("L_PhotoManager");
			if (hero.type == num)
			{
				LuaShitManager.PhotoManager.DoAction<object, GameObject, object, int>("fillMainHead", this, m_rectImgOwner.gameObject, null, 3);
				return;
			}
			table.DoAction("releaseHead", (object)this, LuaCallMode.Self);
			m_imgOwner.Value = text ?? "";
		}
		else
		{
			m_activeOwner.Value = false;
		}
	}

	private static int _GetRankLevelLimit(int soulEssenceId, int rank)
	{
		List<TDSoulessenceRank> children = TDSoulessenceRankTable.GetChildren(soulEssenceId);
		if (children == null || children.Count == 0)
		{
			return 0;
		}
		for (int i = 0; i < children.Count; i++)
		{
			if (children.get_Item(i).rank == rank)
			{
				return children.get_Item(i).rankLevelLimit;
			}
		}
		return children.get_Item(children.Count - 1).rankLevelLimit;
	}

	private void _OnListStarAddCell(GameObject go, int index, bool isAnim, cellStarContainer cell)
	{
		if (cell != null)
		{
			SoulEssenceManager.SoulessenceItem soulessenceItem = AzurWorld.SoulEssenceMgr.getsoulessenceItem(m_guid);
			cell.Refresh(2, soulessenceItem.star > index + 1);
		}
	}
}
