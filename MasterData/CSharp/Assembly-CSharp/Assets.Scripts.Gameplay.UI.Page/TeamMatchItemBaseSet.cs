using System;
using Assets.Scripts.Gameplay.UI.Page.TeamMatch;
using Assets.Scripts.Gameplay.UI.Page.TeamMatch.Material;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using Lens.Gameplay.UI;
using UnityEngine;

namespace Assets.Scripts.Gameplay.UI.Page;

public abstract class TeamMatchItemBaseSet
{
	public LTextMeshProUGUI m_txtLevel;

	public LTextMeshProUGUI m_txtName;

	public LImage m_ImgHero;

	public LImage m_ImgHeroMask;

	public LRawImage m_img_RT;

	public RectTransform m_gb_readyed;

	public RectTransform m_gb_notReady;

	public LButton m_btn_deleteRole;

	public LImage m_imgPos;

	public LTextMeshProUGUI m_txtPos;

	public RectTransform m_stateLeader;

	public LListBinderModuleWrap<TeamMatchMaterialHeroICardItem> m_listHero;

	public LButton m_btnChange;

	public LButton m_btnChangeHero;

	public LButton m_btnDetail;

	public LImage m_img_gender;

	public RectTransform m_gb_rotroot;

	public TeamMatchDataBeh.SlotInfo Info;

	public UIModule Item;

	private Action<TeamMatchItemBaseSet> m_clickCall;

	public TeamMatchStore Store;

	public RenderTextureList slotSpList;

	public LButton m_btnInvite;

	public LButton m_btnGamepadSubmit;

	public virtual void Init(UIModule item)
	{
		Item = item;
		Store = StoreManager.GetStore<TeamMatchStore>();
		slotSpList = Item.gameObject.GetComponent<RenderTextureList>();
	}

	public bool IsActiveing()
	{
		return Item.gameObject.activeSelf;
	}

	public virtual void SetData(TeamMatchDataBeh.SlotInfo info, Action<TeamMatchItemBaseSet> clickCall, int index, Texture texture = null)
	{
		Info = info;
		m_clickCall = clickCall;
	}

	public virtual void TryUpdateState(TeamMatchDataBeh.SlotUpdateState stateType)
	{
		UpdateState(stateType);
	}

	public void UpdateStep()
	{
		UpdateState(TeamMatchDataBeh.SlotUpdateState.Equal);
	}

	protected virtual void UpdateState(TeamMatchDataBeh.SlotUpdateState stateType)
	{
	}
}
