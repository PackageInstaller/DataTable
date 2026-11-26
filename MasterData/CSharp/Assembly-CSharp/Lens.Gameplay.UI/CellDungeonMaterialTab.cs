using System;
using Azur.Gameplay.Core;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using Lens.Gameplay.Managers.DungeonEntrust;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class CellDungeonMaterialTab : UIModule
{
	private const string ON_CLICK = "on_click";

	private const string TXT_NAME = "txt_name";

	private const string ACTIVE_SELECT = "active_select";

	private const string ON_CLICK_LOCK = "on_click_lock";

	private const string ACTIVE_LOCK = "active_lock";

	private const string ACTIVE_LOCK_ICON = "active_lock_icon";

	private const string ACTIVE_LAST_DECO = "active_lastDeco";

	private const string COLOR_NAME = "color_name";

	private const string COLOR_NAME_EN = "color_nameEn";

	private LButtonBinderWrap<UnityAction> m_onClick;

	private LTextMeshProUGUIBinderWrap<string> m_txtName;

	private GameObjectBinderWrapBool m_activeSelect;

	private LButtonBinderWrap<UnityAction> m_onClickLock;

	private GameObjectBinderWrapBool m_activeLock;

	private GameObjectBinderWrapBool m_activeLockIcon;

	private GameObjectBinderWrapBool m_activeLastDeco;

	private LTextMeshProUGUIBinderWrapColor m_colorName;

	private LTextMeshProUGUIBinderWrapColor m_colorNameEn;

	private const string BTN_ITEM = "btnItem";

	private const string BTN_LOCK = "btnLock";

	private const string REDDOT = "reddot";

	private const string REWARD_UP = "rewardUp";

	private LButton m_btnItem;

	private LButton m_btnLock;

	private RectTransform m_reddot;

	private RectTransform m_rewardUp;

	private TDDungeonMaterialTag m_tagConfig;

	private int m_index;

	private bool m_select;

	private Action<int> m_onSelect;

	private bool m_unlockStateDirty;

	private bool m_hasInit;

	private ModuleRewardUp m_rewardUpModule;

	private readonly Color UnlockColor = new Color(78f / 255f, 98f / 255f, 100f / 255f);

	private readonly Color LockedColor = new Color(163f / 255f, 163f / 255f, 163f / 255f);

	private readonly Color UnlockEnColor = new Color(55f / 255f, 56f / 255f, 46f / 255f);

	private readonly Color LockedEnColor = new Color(163f / 255f, 163f / 255f, 163f / 255f);

	public override void BindComponent()
	{
		base.BindComponent();
		m_btnItem = bind.GetComponent<LButton>("btnItem");
		m_btnLock = bind.GetComponent<LButton>("btnLock");
		m_reddot = bind.GetComponent<RectTransform>("reddot");
		m_rewardUp = bind.GetComponent<RectTransform>("rewardUp");
		m_onClick = new LButtonBinderWrap<UnityAction>("on_click", bind);
		m_txtName = new LTextMeshProUGUIBinderWrap<string>("txt_name", bind);
		m_activeSelect = new GameObjectBinderWrapBool("active_select", bind);
		m_onClickLock = new LButtonBinderWrap<UnityAction>("on_click_lock", bind);
		m_activeLock = new GameObjectBinderWrapBool("active_lock", bind);
		m_activeLockIcon = new GameObjectBinderWrapBool("active_lock_icon", bind);
		m_activeLastDeco = new GameObjectBinderWrapBool("active_lastDeco", bind);
		m_colorName = new LTextMeshProUGUIBinderWrapColor("color_name", bind);
		m_colorNameEn = new LTextMeshProUGUIBinderWrapColor("color_nameEn", bind);
	}

	public override void Created()
	{
		m_rewardUpModule = AddModule<ModuleRewardUp, GameObject>(this, m_rewardUp.gameObject);
		m_onClick.Add = _OnClick;
		m_onClickLock.Add = _OnClickLock;
		AzurWorld.DungeonEntrustManager.RegisterEvent(EDungeonEntrustEvents.DungeonMaterialTagUnlock, _OnTagUnlock);
		AzurWorld.DungeonEntrustManager.RegisterEvent(EDungeonEntrustEvents.DungeonMaterialCheck, _OnDungeonMaterialCheck);
	}

	public override void OnClose()
	{
		m_onClick.Remove = _OnClick;
		m_onClickLock.Remove = _OnClickLock;
		AzurWorld.DungeonEntrustManager.UnregisterEvent(EDungeonEntrustEvents.DungeonMaterialTagUnlock, _OnTagUnlock);
		AzurWorld.DungeonEntrustManager.UnregisterEvent(EDungeonEntrustEvents.DungeonMaterialCheck, _OnDungeonMaterialCheck);
		_UnbindRedDot();
		base.OnClose();
	}

	public override void OnShow()
	{
		base.OnShow();
		if (m_unlockStateDirty)
		{
			_RefreshLockState();
		}
	}

	public void SetData(int tagId, int index, Action<int> onSelect)
	{
		if (!m_hasInit)
		{
			m_tagConfig = TDBaseTable<TDDungeonMaterialTagTable, TDDungeonMaterialTag, int>.GetData(tagId);
			if (!(m_tagConfig == null))
			{
				m_index = index;
				m_onSelect = onSelect;
				m_txtName.Value = m_tagConfig.name.value;
				_RefreshLockState();
				_BindRedDot();
				_RefreshRewardUp();
				m_hasInit = true;
			}
		}
	}

	public void SetLastDecoActive(bool isLast)
	{
		m_activeLastDeco.Value = !isLast;
	}

	public void Select(bool select)
	{
		m_select = select;
		m_activeSelect.Value = select;
	}

	public void PerformClick()
	{
		if (m_activeLock.Value)
		{
			m_btnLock?.PerformClick();
		}
		else
		{
			m_btnItem?.PerformClick();
		}
	}

	private void _RefreshLockState()
	{
		m_unlockStateDirty = false;
		if (!(m_tagConfig == null))
		{
			bool flag = AzurWorld.DungeonEntrustManager.IsDungeonMaterialCondComplete(m_tagConfig.id, EDungeonMaterialConditionType.TagUnlock);
			m_activeLock.Value = !flag;
			m_activeLockIcon.Value = !flag;
			m_colorName.Value = (flag ? UnlockColor : LockedColor);
			m_colorNameEn.Value = (flag ? UnlockEnColor : LockedEnColor);
		}
	}

	private void _RefreshRewardUp()
	{
		bool redDotState = AzurWorld.RedDotMgr.GetRedDotState(AzurWorld.DungeonEntrustManager.GetDungeonMaterialTagRedDotKey(m_tagConfig.id));
		bool flag = AzurWorld.DungeonEntrustManager.IsDungeonMaterialCondComplete(m_tagConfig.id, EDungeonMaterialConditionType.TagUnlock);
		m_rewardUp.gameObject.SetActive(!redDotState & flag);
		if (!redDotState & flag)
		{
			m_rewardUpModule.SetMaterialTag(EGameEvent.DoubleDrop, m_tagConfig.id);
		}
	}

	private void _OnClick()
	{
		if (!m_select)
		{
			m_onSelect?.Invoke(m_index);
		}
	}

	private void _OnClickLock()
	{
		if (!(m_tagConfig == null))
		{
			AzurWorld.DungeonEntrustManager.ShowDungeonMaterialConditionMsg(m_tagConfig.id, EDungeonMaterialConditionType.TagUnlock);
		}
	}

	private void _OnTagUnlock(EDungeonEntrustEvents type, VarList unlockTag)
	{
		if (!(m_tagConfig == null) && m_tagConfig.id == unlockTag.GetInt(0))
		{
			if (bShow)
			{
				_RefreshLockState();
			}
			else
			{
				m_unlockStateDirty = true;
			}
		}
	}

	private void _OnDungeonMaterialCheck(EDungeonEntrustEvents type, VarList args)
	{
		_RefreshRewardUp();
	}

	private void _BindRedDot()
	{
		AzurWorld.RedDotMgr.BindRedDotRenderer(AzurWorld.DungeonEntrustManager.GetDungeonMaterialTagRedDotKey(m_tagConfig.id), m_reddot.gameObject);
	}

	private void _UnbindRedDot()
	{
		AzurWorld.RedDotMgr.UnBindRedDotRenderer(AzurWorld.DungeonEntrustManager.GetDungeonMaterialTagRedDotKey(m_tagConfig.id));
	}
}
