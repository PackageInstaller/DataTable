using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.UI;

namespace Lens.Gameplay.UI;

public class CellBattlePassSoulEssencePreivewTab : UIModule
{
	private const string TAB_ID = "tabId";

	private const string IMG_CARD = "imgCard";

	private const string ACTIVE_IMG_SELECT = "activeImgSelect";

	private const string COLOR_BG = "colorBg";

	private LTabItemBinderWrapInt m_tabId;

	private LImageBinderWrap<string> m_imgCard;

	private GameObjectBinderWrapBool m_activeImgSelect;

	private LImageBinderWrapColor m_colorBg;

	private const string TAB_ITEM = "tabItem";

	private LTabItem m_tabItem;

	private int m_cacheSoulEssenceId;

	public override void BindComponent()
	{
		base.BindComponent();
		m_tabItem = bind.GetComponent<LTabItem>("tabItem");
		m_tabId = new LTabItemBinderWrapInt("tabId", bind);
		m_imgCard = new LImageBinderWrap<string>("imgCard", bind);
		m_activeImgSelect = new GameObjectBinderWrapBool("activeImgSelect", bind);
		m_colorBg = new LImageBinderWrapColor("colorBg", bind);
	}

	public override void Created()
	{
		m_tabItem.onViewUpdate += OnTabUpdate;
	}

	public override void Destroy()
	{
		m_tabItem.onViewUpdate -= OnTabUpdate;
		base.Destroy();
	}

	public void InitData(int index, int soulEssenceId)
	{
		m_tabId.Value = index;
		m_cacheSoulEssenceId = soulEssenceId;
		TDSoulessence tpl = TDBaseTable<TDSoulessenceTable, TDSoulessence, int>.GetData(soulEssenceId);
		string avatarTexture = TDSoulessenceTable.GetAvatarTexture(ref tpl, 0);
		m_imgCard.Value = avatarTexture;
		OnTabUpdate(m_tabItem.isOn);
	}

	private void OnTabUpdate(bool bIsOn)
	{
		m_activeImgSelect.Value = bIsOn;
		m_tabItem.interactable = !bIsOn;
	}
}
