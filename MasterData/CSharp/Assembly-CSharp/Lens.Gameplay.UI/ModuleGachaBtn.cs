using System;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using Lens.Gameplay.Managers;
using UnityEngine;
using XLua;

namespace Lens.Gameplay.UI;

public class ModuleGachaBtn : UIModule
{
	private const string GO_DISCOUNT = "go_discount";

	private const string TXT_DISCOUNT = "txt_discount";

	private GameObjectBinderWrapBool m_goDiscount;

	private LTextMeshProUGUIBinderWrap<string> m_txtDiscount;

	private const string MODULE_COST_BTN_LARGE = "moduleCostBtnLarge";

	private RectTransform m_moduleCostBtnLarge;

	private ModuleBtn m_moduleBtn = new ModuleBtn();

	public override void BindComponent()
	{
		base.BindComponent();
		m_moduleCostBtnLarge = bind.GetComponent<RectTransform>("moduleCostBtnLarge");
		m_goDiscount = new GameObjectBinderWrapBool("go_discount", bind);
		m_txtDiscount = new LTextMeshProUGUIBinderWrap<string>("txt_discount", bind);
	}

	public override void Created()
	{
		InitStaticModule();
	}

	public override void Destroy()
	{
		if (m_moduleBtn != null)
		{
			UIEntityRegistry.ReleaseAndRemoveEntity(m_moduleBtn);
		}
		base.Destroy();
	}

	public void Init(string name, int itemType, int itemId, int itemNum, TDGacha tDGacha, Action clickAction)
	{
		LuaTable luaTable = LuaManager.GetLuaEnv().NewTable();
		luaTable.Set("txtName", name);
		luaTable.Set("itemType", itemType);
		luaTable.Set("itemId", itemId);
		luaTable.Set("itemNum", itemNum);
		luaTable.Set("callback", clickAction);
		ModuleBtn moduleBtn = m_moduleBtn;
		if (moduleBtn != null)
		{
			moduleBtn.scriptObject.DoAction("setData", luaTable);
		}
		m_goDiscount.Value = tDGacha.tenPullDiscount > 0;
		m_txtDiscount.Value = "-" + (float)(10 - tDGacha.tenPullDiscount) / 10f * 100f + "%";
	}

	private void InitStaticModule()
	{
		m_moduleBtn = UIEntityRegistry.CreateAndAddEntity<ModuleBtn, GameObject>(m_moduleCostBtnLarge.gameObject, this);
		if (m_moduleBtn == null)
		{
			MJLog.LogError("抽卡，ModuleBtn is null obj name: {0}", gameObject?.name);
		}
	}
}
