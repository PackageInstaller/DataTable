using Assets.Scripts.Gameplay.UI;
using Assets.Scripts.Gameplay.UI.Page.PopperParty;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using Protocal.Cs;
using UnityEngine;
using UnityEngine.UI;
using XLua;

namespace Lens.Gameplay.UI;

public class RoleListItem : UIModule, IRoleListItem
{
	private const string TXT_DES = "txt_des";

	private const string IMG_HEAD = "img_head";

	private const string GB_LOADING = "gb_loading";

	private const string GB_LOADED = "gb_loaded";

	private const string GB_EXIT = "gb_exit";

	private const string GB_DEAD = "gb_dead";

	private const string GB_MAIN_PLAYERBG = "gb_MainPlayerbg";

	private const string GB_EXPAND = "gb_expand";

	private const string GB_BG = "gb_bg";

	private const string GO_TXT_DES = "go_txtDes";

	private const string GB_ICON = "gb_icon";

	private const string IMG_HEAD_MASK = "img_headMask";

	private const string GO_STATE_ELIMINATED = "goState_eliminated";

	private GameObjectBinderWrapBool m_gbLoading;

	private GameObjectBinderWrapBool m_gbLoaded;

	private GameObjectBinderWrapBool m_gbExit;

	private GameObjectBinderWrapBool m_gbDead;

	private GameObjectBinderWrapBool m_gbMainPlayerbg;

	private GameObjectBinderWrapBool m_gbExpand;

	private GameObjectBinderWrapBool m_goTxtDes;

	private GameObjectBinderWrapBool m_gbIcon;

	private GameObjectBinderWrapBool m_imgHeadMask;

	private GameObjectBinderWrapBool m_goStateEliminated;

	private LTextMeshProUGUI m_text_des;

	private LPhotoImage m_img_head;

	private LuaTable m_photoEntity;

	private PopperPartyStore store = StoreManager.GetStore<PopperPartyStore>();

	private RectTransform m_gb_bg;

	private LayoutElement m_itemLayout;

	private HorizontalLayoutGroup m_itemHoriLayout;

	private int[] m_itemLayoutValueArr = new int[2] { 360, 200 };

	private int[] m_itemHoriLayoutValueArr = new int[2] { 0, 17 };

	private PopperPartyPlayerInfo m_info;

	public override void BindComponent()
	{
		base.BindComponent();
		m_gbLoading = new GameObjectBinderWrapBool("gb_loading", bind);
		m_gbLoaded = new GameObjectBinderWrapBool("gb_loaded", bind);
		m_gbExit = new GameObjectBinderWrapBool("gb_exit", bind);
		m_gbDead = new GameObjectBinderWrapBool("gb_dead", bind);
		m_gbMainPlayerbg = new GameObjectBinderWrapBool("gb_MainPlayerbg", bind);
		m_gbExpand = new GameObjectBinderWrapBool("gb_expand", bind);
		m_goTxtDes = new GameObjectBinderWrapBool("go_txtDes", bind);
		m_gbIcon = new GameObjectBinderWrapBool("gb_icon", bind);
		m_imgHeadMask = new GameObjectBinderWrapBool("img_headMask", bind);
		m_goStateEliminated = new GameObjectBinderWrapBool("goState_eliminated", bind);
	}

	public override void Created()
	{
		m_text_des = bind.Get<RectTransform>("txt_des").GetComponent<LTextMeshProUGUI>();
		m_img_head = bind.Get<RectTransform>("img_head").GetComponent<LPhotoImage>();
		m_gb_bg = bind.Get<RectTransform>("gb_bg");
		store = StoreManager.GetStore<PopperPartyStore>();
		m_itemLayout = gameObject.GetComponent<LayoutElement>();
		m_itemHoriLayout = gameObject.GetComponent<HorizontalLayoutGroup>();
	}

	public bool IsActiveing()
	{
		return gameObject.activeSelf;
	}

	public void RefreshState()
	{
		m_gbExit.Value = false;
		m_gbLoaded.Value = false;
		m_gbLoading.Value = false;
		m_gbDead.Value = false;
		m_gbIcon.Value = true;
		m_imgHeadMask.Value = false;
		m_goStateEliminated.Value = false;
		bool flag = store.IsReadying();
		if (flag)
		{
			if (store.IsShowing)
			{
				m_goTxtDes.Value = true;
				m_gb_bg.gameObject.SetActive(value: true);
				m_itemLayout.preferredWidth = m_itemLayoutValueArr[0];
				m_itemHoriLayout.padding.left = m_itemHoriLayoutValueArr[0];
			}
			else
			{
				m_goTxtDes.Value = false;
				m_gb_bg.gameObject.SetActive(value: false);
				m_itemLayout.preferredWidth = m_itemLayoutValueArr[1];
				m_itemHoriLayout.padding.left = m_itemHoriLayoutValueArr[1];
			}
		}
		else
		{
			m_goTxtDes.Value = true;
			m_gb_bg.gameObject.SetActive(value: true);
			m_itemLayout.preferredWidth = m_itemLayoutValueArr[0];
			m_itemHoriLayout.padding.left = m_itemHoriLayoutValueArr[0];
		}
		PopperPartyPlayerStateInfo roleStateInfo = StoreManager.GetStore<PopperPartyStore>().GetRoleStateInfo(m_info.playerId);
		if (roleStateInfo.state == PopperPartyPlayerState.CcpsQuit || AzurWorld.popperPartyMgr.IsDead(m_info.playerId))
		{
			m_gbIcon.Value = flag;
			if (flag)
			{
				m_gbExit.Value = true;
			}
			else
			{
				m_goStateEliminated.Value = true;
			}
			m_text_des.alpha = 0.7f;
			m_imgHeadMask.Value = true;
		}
		else if (roleStateInfo.state == PopperPartyPlayerState.CcpsLoad || roleStateInfo.state == PopperPartyPlayerState.CcpsNone)
		{
			m_gbLoading.Value = true;
		}
		else if (roleStateInfo.state == PopperPartyPlayerState.CcpsReady && !IsStart())
		{
			m_gbLoaded.Value = true;
		}
	}

	public void SetDatta(PopperPartyPlayerInfo info)
	{
		m_info = info;
		m_text_des.text = info.playerName;
		if (store.IsSelf(info.playerId))
		{
			m_gbMainPlayerbg.Value = true;
			ColorUtility.TryParseHtmlString("#fff3bb", out var color);
			m_text_des.color = color;
		}
		else
		{
			m_gbMainPlayerbg.Value = false;
			ColorUtility.TryParseHtmlString("#ffffff", out var color2);
			m_text_des.color = color2;
		}
		UIUtils.SetRoleHead(m_img_head, info.controlHero, info.wardrobe);
		RefreshState();
	}

	private bool IsStart()
	{
		if (store.StateInfo != null && (store.StateInfo.state == PopperPartyState.PpcsStart || store.StateInfo.state == PopperPartyState.PpcsEnd))
		{
			return true;
		}
		return false;
	}
}
