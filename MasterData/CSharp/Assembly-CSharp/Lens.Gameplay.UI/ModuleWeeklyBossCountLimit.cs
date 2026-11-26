using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework;
using Lens.Gameplay.Managers;

namespace Lens.Gameplay.UI;

public class ModuleWeeklyBossCountLimit : UIModule
{
	private const string TXT_COUNT_LIMIT = "txt_count_limit";

	private LTextMeshProUGUIBinderWrap<string> m_txtCountLimit;

	public override void BindComponent()
	{
		base.BindComponent();
		m_txtCountLimit = new LTextMeshProUGUIBinderWrap<string>("txt_count_limit", bind);
	}

	public override void Created()
	{
		RefreshNum();
		LuaShitManager.L_PlayerStore.DoStoreListenCallFunc("refreshAttr", RefreshNum);
	}

	public override void OnClose()
	{
		base.OnClose();
		LuaShitManager.L_PlayerStore.DoStoreUnListenCallFunc("refreshAttr", RefreshNum);
	}

	private void RefreshNum()
	{
		int num = LuaShitManager.GetTable("L_PlayerStore").DoFunc<int, int>("getCurrencyNum", 104);
		string arg = TDGameTable.QueryInt(ConstType.Weeklychallengetimes).ToString();
		m_txtCountLimit.Value = $"{num}/{arg}";
	}

	private void _OnClickAdd()
	{
		PageWeeklyBossAddCountParam pageWeeklyBossAddCountParam = ClassManager.Get<PageWeeklyBossAddCountParam>();
		pageWeeklyBossAddCountParam.OnReset();
		pageWeeklyBossAddCountParam.itemId = 3;
		pageWeeklyBossAddCountParam.itemType = 10;
		UIManager.Open<PageWeeklyBossAddCount>(pageWeeklyBossAddCountParam);
	}
}
