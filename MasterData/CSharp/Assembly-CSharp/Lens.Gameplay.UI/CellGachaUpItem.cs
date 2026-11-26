using System.Collections.Generic;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using UnityEngine.Events;
using XLua;

namespace Lens.Gameplay.UI;

public class CellGachaUpItem : UIModule
{
	protected const string IMG_PREVIEW = "img_preview";

	protected const string BTN_PREVIEW = "btn_preview";

	protected const string GO_HERO = "go_hero";

	protected const string GO_SOUL_ESSENCE = "go_soulEssence";

	protected const string IMG_SOUL_ESSENCE = "img_soulEssence";

	protected LImageBinderWrap<string> m_imgPreview;

	protected LButtonBinderWrap<UnityAction> m_btnPreview;

	protected GameObjectBinderWrapBool m_goHero;

	protected GameObjectBinderWrapBool m_goSoulEssence;

	protected LImageBinderWrap<string> m_imgSoulEssence;

	private int itemType;

	private int itemId;

	public override void BindComponent()
	{
		base.BindComponent();
		m_imgPreview = new LImageBinderWrap<string>("img_preview", bind);
		m_btnPreview = new LButtonBinderWrap<UnityAction>("btn_preview", bind);
		m_goHero = new GameObjectBinderWrapBool("go_hero", bind);
		m_goSoulEssence = new GameObjectBinderWrapBool("go_soulEssence", bind);
		m_imgSoulEssence = new LImageBinderWrap<string>("img_soulEssence", bind);
	}

	public override void Created()
	{
		m_btnPreview.Add = OnClick;
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_btnPreview.Remove = OnClick;
	}

	public void SetData(List<int> item, TDGacha tDGacha)
	{
		itemId = item.get_Item(1);
		m_goHero.Value = tDGacha.gachaType == 1;
		m_goSoulEssence.Value = tDGacha.gachaType == 2;
		if (tDGacha.gachaType == 1)
		{
			itemType = 1;
			m_imgPreview.Value = $"HeroM/tex_icon_hero_m_{itemId}.png";
		}
		else if (tDGacha.gachaType == 2)
		{
			itemType = 9;
			TDSoulessence data = TDBaseTable<TDSoulessenceTable, TDSoulessence, int>.GetData(itemId);
			m_imgSoulEssence.Value = data.icon[0];
		}
	}

	private void OnClick()
	{
		if (itemType == 1)
		{
			LuaUIOptions luaOptions = UIManager.luaMiddleware.GetLuaOptions();
			LuaTable luaTable = LuaManager.GetLuaEnv().NewTable();
			luaTable.Set(1, itemId);
			luaOptions.table.Set("heroIdList", luaTable);
			luaOptions.table.Set("pageType", 2);
			UIManager.Open("pageHero", luaOptions);
		}
		else if (itemType == 9)
		{
			LuaUIOptions luaOptions2 = UIManager.luaMiddleware.GetLuaOptions();
			luaOptions2.table.Set("heroGuid", itemId);
			luaOptions2.table.Set("soulEssenceGuid", itemId);
			luaOptions2.table.Set("pageType", 4);
			UIManager.Open("pageSoulEssencePreview", luaOptions2);
		}
	}

	public override void Destroy()
	{
		base.Destroy();
	}

	public override void OnClose()
	{
	}
}
