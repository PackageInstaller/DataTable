using Assets.Scripts.Gameplay.UI;
using Assets.Scripts.Gameplay.UI.Page.PopperParty;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using Protocal.Cs;
using UnityEngine;
using XLua;

namespace Lens.Gameplay.UI;

public class RoleListSmallItem : UIModule, IRoleListItem
{
	private const string IMG_HEAD = "img_head";

	private const string GB_MAIN_PLAYERBG = "gb_MainPlayerbg";

	private const string GO_STATE_ELIMINATED = "goState_eliminated";

	private const string GO_STATE_ICON = "goState_icon";

	private const string IMG_HEAD_MASK = "img_headMask";

	private GameObjectBinderWrapBool m_gbMainPlayerbg;

	private GameObjectBinderWrapBool m_goStateEliminated;

	private GameObjectBinderWrapBool m_goStateIcon;

	private GameObjectBinderWrapBool m_imgHeadMask;

	private LPhotoImage m_img_head;

	private LuaTable m_photoEntity;

	private PopperPartyStore store = StoreManager.GetStore<PopperPartyStore>();

	private PopperPartyPlayerInfo m_info;

	public override void BindComponent()
	{
		base.BindComponent();
		m_gbMainPlayerbg = new GameObjectBinderWrapBool("gb_MainPlayerbg", bind);
		m_goStateEliminated = new GameObjectBinderWrapBool("goState_eliminated", bind);
		m_goStateIcon = new GameObjectBinderWrapBool("goState_icon", bind);
		m_imgHeadMask = new GameObjectBinderWrapBool("img_headMask", bind);
	}

	public override void Created()
	{
		m_img_head = bind.Get<RectTransform>("img_head").GetComponent<LPhotoImage>();
		store = StoreManager.GetStore<PopperPartyStore>();
	}

	public bool IsActiveing()
	{
		return gameObject.activeSelf;
	}

	public void RefreshState()
	{
		PopperPartyPlayerStateInfo roleStateInfo = store.GetRoleStateInfo(m_info.playerId);
		bool flag = false;
		m_imgHeadMask.Value = false;
		if (roleStateInfo.state == PopperPartyPlayerState.CcpsQuit || AzurWorld.popperPartyMgr.IsDead(m_info.playerId))
		{
			flag = true;
			m_imgHeadMask.Value = true;
		}
		m_goStateEliminated.Value = flag;
		m_goStateIcon.Value = !flag;
	}

	public void SetDatta(PopperPartyPlayerInfo info)
	{
		m_info = info;
		PopperPartyStore popperPartyStore = StoreManager.GetStore<PopperPartyStore>();
		popperPartyStore.GetRoleStateInfo(info.playerId);
		UIUtils.SetRoleHead(m_img_head, info.controlHero, info.wardrobe);
		if (popperPartyStore.IsSelf(info.playerId))
		{
			m_gbMainPlayerbg.Value = true;
		}
		else
		{
			m_gbMainPlayerbg.Value = false;
		}
		RefreshState();
	}
}
