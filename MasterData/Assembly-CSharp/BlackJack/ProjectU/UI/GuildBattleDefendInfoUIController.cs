using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class GuildBattleDefendInfoUIController : UIControllerBase
{
	public GuildBattleDefendLockItemUIController m_lockItemCtrl;

	public GuildBattleDefendUnlockItemUIController m_unlockItemCtrl;

	public GuildBattleFetterPreviewUIController m_fetterPreviewCtrl;

	public float m_lockItemHeight;

	public float m_unlockItemHeight;

	private bool m_isLock;

	private bool m_isBreak;

	private ulong m_guildId;

	private const string m_lockState = "Lock";

	private const string m_unlockState = "Unlock";

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_button;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollItemBaseUIController m_scrollItemCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public RectTransform m_selfObj;

	[AutoBind("./UnselectedPlayerInfoGroup", AutoBindAttribute.InitState.NotInit, false)]
	public RectTransform m_lockObj;

	[AutoBind("./PlayerInfoGroup", AutoBindAttribute.InitState.NotInit, false)]
	public RectTransform m_unlockObj;

	[AutoBind("./FetterGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_fetterObj;

	public int Index => m_scrollItemCtrl.ItemIndex;

	public bool Lock => m_isLock;

	public bool Broken => m_isBreak;

	public event Action<int> EventOnClick;

	public event Action EventOnPlayBackButtonClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_unlockItemCtrl = GameObjectUtility.AddControllerToGameObject<GuildBattleDefendUnlockItemUIController>(m_unlockObj.gameObject);
		m_lockItemCtrl = GameObjectUtility.AddControllerToGameObject<GuildBattleDefendLockItemUIController>(m_lockObj.gameObject);
		m_fetterPreviewCtrl = GameObjectUtility.AddControllerToGameObject<GuildBattleFetterPreviewUIController>(m_fetterObj);
		m_lockItemHeight = m_lockObj.rect.height;
		m_unlockItemHeight = m_unlockObj.rect.height;
	}

	public void Init()
	{
		m_scrollItemCtrl.Init(this, _1: false);
		m_unlockItemCtrl.Init();
		m_unlockItemCtrl.EventOnPlayBackButtonClick += OnPlayButtonClick;
		m_fetterPreviewCtrl.Init();
		EventOnClick = null;
		EventOnPlayBackButtonClick = null;
	}

	public void RegisterItemNeedFillEvent(Action<UIControllerBase> _1)
	{
		ScrollItemBaseUIController scrollItemCtrl = m_scrollItemCtrl;
		scrollItemCtrl.EventOnUIItemNeedFill = (Action<UIControllerBase>)Delegate.Combine(scrollItemCtrl.EventOnUIItemNeedFill, _1);
	}

	public void UpdateItem(int _1, ulong _1, GuildBattleDefFormationSimpleInfo _1, bool _1 = false)
	{
		GuildBattleAttackIndexInfo guildBattleAttackIndexInfo = GuildBattleUtil.GetGuildBattleAttackIndexInfo(_1);
		m_guildId = _1;
		m_isLock = guildBattleAttackIndexInfo == null || guildBattleAttackIndexInfo.AttackIdx < _1;
		m_isBreak = guildBattleAttackIndexInfo != null && guildBattleAttackIndexInfo.AttackIdx > _1;
		m_stateCtrl.SetToUIStateExtra(m_isLock ? "Lock" : "Unlock");
		if (m_isLock)
		{
			m_lockItemCtrl.UpdateItem(_1);
		}
		else
		{
			m_unlockItemCtrl.UpdateItem(_1, m_guildId, _1, _1);
			if (m_unlockItemCtrl.CanCheckFormation)
			{
				m_fetterPreviewCtrl.UpdateItem((_1 != null) ? _1.CharacterIds : new List<int>());
			}
			else
			{
				m_fetterPreviewCtrl.ShowOrHideItem(_1: false);
			}
		}
		Vector2 sizeDelta = m_selfObj.sizeDelta;
		sizeDelta.y = (m_isLock ? m_lockItemHeight : m_unlockItemHeight);
		m_selfObj.sizeDelta = sizeDelta;
	}

	public void ShowBreakAni()
	{
		if (!m_isLock && m_isBreak)
		{
			m_unlockItemCtrl.ShowBreakAni();
		}
	}

	private void OnPlayButtonClick()
	{
		if (!m_isBreak && !m_isLock && EventOnPlayBackButtonClick != null)
		{
			EventOnPlayBackButtonClick();
		}
	}
}
