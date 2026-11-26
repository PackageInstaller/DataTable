using System.Collections.Generic;
using Azur.Gameplay.Log;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.Guide;
using Protocal.Cs;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class CellDungeonMultipleSettlementHead : UIModule
{
	protected const string ACTIVE_HEAD = "active_head";

	protected const string IMG_HEAD = "img_head";

	protected const string ACTIVE_MVP = "active_mvp";

	protected const string TEXT_LV = "text_lv";

	protected const string TEXT_NAME = "text_name";

	protected const string TEXT_RANK = "text_rank";

	protected const string ACTIVE_STAY = "active_stay";

	protected const string ACTIVE_QUIT = "active_quit";

	protected const string ACTIVE_WAIT = "active_wait";

	protected const string ACTIVE_RANK = "active_rank";

	protected const string ON_CLICK_HEAD = "on_click_head";

	protected GameObjectBinderWrapBool m_activeHead;

	protected LImageBinderWrap<string> m_imgHead;

	protected GameObjectBinderWrapBool m_activeMvp;

	protected LTextMeshProUGUIBinderWrap<string> m_textLv;

	protected LTextMeshProUGUIBinderWrap<string> m_textName;

	protected LTextMeshProUGUIBinderWrap<string> m_textRank;

	protected GameObjectBinderWrapBool m_activeStay;

	protected GameObjectBinderWrapBool m_activeQuit;

	protected GameObjectBinderWrapBool m_activeWait;

	protected GameObjectBinderWrapBool m_activeRank;

	protected LButtonBinderWrap<UnityAction> m_onClickHead;

	protected const string TOGGLE_LIKE = "toggle_like";

	protected const string CTRL_STATE = "ctrl_state";

	protected const string IMAGE_HEAD = "image_head";

	protected RectTransform m_toggleLike;

	protected LStatusCtrl m_ctrlState;

	protected LImage m_imageHead;

	private SettlementTeamMember m_member;

	private Texture2D m_headTexCache;

	protected bool m_isDestroy;

	private EInputKeyType m_ToggleLikeGamepadKey;

	public override void BindComponent()
	{
		base.BindComponent();
		m_toggleLike = bind.GetComponent<RectTransform>("toggle_like");
		m_ctrlState = bind.GetComponent<LStatusCtrl>("ctrl_state");
		m_imageHead = bind.GetComponent<LImage>("image_head");
		m_activeHead = new GameObjectBinderWrapBool("active_head", bind);
		m_imgHead = new LImageBinderWrap<string>("img_head", bind);
		m_activeMvp = new GameObjectBinderWrapBool("active_mvp", bind);
		m_textLv = new LTextMeshProUGUIBinderWrap<string>("text_lv", bind);
		m_textName = new LTextMeshProUGUIBinderWrap<string>("text_name", bind);
		m_textRank = new LTextMeshProUGUIBinderWrap<string>("text_rank", bind);
		m_activeStay = new GameObjectBinderWrapBool("active_stay", bind);
		m_activeQuit = new GameObjectBinderWrapBool("active_quit", bind);
		m_activeWait = new GameObjectBinderWrapBool("active_wait", bind);
		m_activeRank = new GameObjectBinderWrapBool("active_rank", bind);
		m_onClickHead = new LButtonBinderWrap<UnityAction>("on_click_head", bind);
	}

	public override void Created()
	{
		m_ctrlState.Bind(bind);
		m_onClickHead.Add = _OnClickHead;
		m_isDestroy = false;
	}

	public override void OnClose()
	{
		InputManager.RemoveKeyListener(m_ToggleLikeGamepadKey, TriggerLike);
		LuaShitManager.ShortCutManager.DoAction("clearShortKeyFlag", (object)this, LuaCallMode.Self);
		m_onClickHead.Remove = _OnClickHead;
		base.OnClose();
	}

	public override void Destroy()
	{
		if (m_headTexCache != null)
		{
			PhotoManager.ReleaseTexture(m_headTexCache);
			m_headTexCache = null;
		}
		base.Destroy();
		m_isDestroy = true;
	}

	public void SetData(SettlementTeamMember member)
	{
		if (member == null)
		{
			return;
		}
		m_member = member;
		m_ctrlState.ChangeStatus(0);
		bool flag = AzurWorld.playerMgr?.myPlayerId == member.teamMember.pid;
		m_activeHead.Value = !flag;
		m_activeMvp.Value = false;
		m_activeRank.Value = false;
		m_textLv.Value = member.teamMember.data.lv.ToString();
		m_textName.Value = member.teamMember.data.name;
		RefreshState();
		if (flag)
		{
			return;
		}
		uint controlHero = member.teamMember.data.group.controlHero;
		int clothingId = (int)controlHero;
		foreach (TeamV2Hero heroList in member.teamMember.data.group.heroLists)
		{
			if (heroList.heroId == controlHero && heroList.heroSkinId != 0)
			{
				clothingId = (int)heroList.heroSkinId;
				break;
			}
		}
		_RefreshHead((int)controlHero, member.teamMember.pid, clothingId);
	}

	public void RefreshState()
	{
		m_ctrlState.ChangeStatus((int)m_member.stayState);
	}

	private void _RefreshHead(int heroId, ulong playerId, int clothingId)
	{
		int num = TDGameExtend.intVal(TDGameTable.GetData("AVATAR_HERO_ID"));
		int num2 = TDGameExtend.intVal(TDGameTable.GetData("AVATAR_HERO_ID_MALE"));
		if (heroId == num || heroId == num2)
		{
			StoreManager.GetStore<MultiTeamStore>().GetPlayerIcon(playerId, 2, (Texture2D texture) =>
			{
				if (texture == null)
				{
					MJLog.LogError("测试 Texture is null {0}", playerId, ELogModule.MultiTeam);
				}
				else if (m_isDestroy || m_imageHead == null)
				{
					PhotoManager.ReleaseTexture(texture);
				}
				else
				{
					if (m_headTexCache != null && m_headTexCache != texture)
					{
						PhotoManager.ReleaseTexture(m_headTexCache);
					}
					m_headTexCache = texture;
					Sprite sprite = Sprite.Create(texture, new Rect(0f, 0f, texture.width, texture.height), new Vector2(0.5f, 0.5f));
					m_imageHead.SetSprite(sprite);
				}
			}, heroId);
		}
		else
		{
			TDHeroClothing data = TDBaseTable<TDHeroClothingTable, TDHeroClothing, int>.GetData(clothingId);
			string[] avatarTexture = data.avatarTexture;
			if (avatarTexture != null && avatarTexture.Length > 3)
			{
				m_imgHead.Value = data.avatarTexture[3];
			}
		}
	}

	private void _OnClickHead()
	{
		Transform transform = gameObject.transform;
		Vector3 vector = UIManager.root.InverseTransformPoint(transform.position);
		Vector2 pos = (AppConfigManager.IsPcPlatformForUI ? new Vector2(vector.x + 150f, vector.y + 200f) : ((Vector2)vector));
		AzurWorld.FriendManager.OpenPlayerDetailInfo(m_member.teamMember.pid, EFriendTeamType.MultiPlayer, pos, null, new List<int> { 1, 5, 6, 8 });
	}

	public void TriggerLike(bool isPressed)
	{
		GuideConst.InputKey2ActionMap.TryGetValue(m_ToggleLikeGamepadKey, out var _);
	}

	public void RegisterToggleLikeGamepadKey(EInputKeyType keyType)
	{
		if (!(m_toggleLike == null))
		{
			InputManager.RemoveKeyListener(m_ToggleLikeGamepadKey, TriggerLike);
			InputManager.AddKeyListener(keyType, TriggerLike);
			m_ToggleLikeGamepadKey = keyType;
			LuaShitManager.ShortCutManager.DoAction("clearShortKeyFlag", (object)this, LuaCallMode.Self);
			if (GuideConst.InputKey2ActionMap.TryGetValue(keyType, out var value))
			{
				LuaShitManager.ShortCutManager.DoAction("addShortKeyFlag", (object)this, value, 5, m_toggleLike, new Vector3(-60f, 0f, 0f), 1f, LuaCallMode.Self);
			}
		}
	}
}
