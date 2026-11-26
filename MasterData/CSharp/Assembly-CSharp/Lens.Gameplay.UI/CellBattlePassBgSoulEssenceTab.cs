using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using Lens.Gameplay.UI.BattlePass;

namespace Lens.Gameplay.UI;

public class CellBattlePassBgSoulEssenceTab : UIModule
{
	private const string TAB_ID = "tabId";

	private const string IMG_BG = "imgBg";

	private LTabItemBinderWrapInt m_tabId;

	private LImageBinderWrap<string> m_imgBg;

	private const string TAB_ITEM = "tabItem";

	private LTabItem m_tabItem;

	private int m_cacheSoulEssenceId;

	private BattlePassStore store => StoreManager.GetStore<BattlePassStore>();

	public override void BindComponent()
	{
		base.BindComponent();
		m_tabItem = bind.GetComponent<LTabItem>("tabItem");
		m_tabId = new LTabItemBinderWrapInt("tabId", bind);
		m_imgBg = new LImageBinderWrap<string>("imgBg", bind);
	}

	public override void Created()
	{
	}

	public void InitData(int index, int soulEssenceId)
	{
		m_tabId.Value = index;
		m_cacheSoulEssenceId = soulEssenceId;
		int resIdBySoulEssenceId = BattlePassStore.GetResIdBySoulEssenceId(m_cacheSoulEssenceId);
		if (resIdBySoulEssenceId != 0)
		{
			TDBattlePassResource data = TDBaseTable<TDBattlePassResourceTable, TDBattlePassResource, int>.GetData(resIdBySoulEssenceId);
			string[] optionPic = data.optionPic;
			if (optionPic != null && optionPic.Length != 0)
			{
				m_imgBg.Value = data.optionPic[0];
			}
		}
	}
}
