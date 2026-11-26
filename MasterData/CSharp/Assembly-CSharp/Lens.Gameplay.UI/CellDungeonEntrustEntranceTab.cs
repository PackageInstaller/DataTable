using Azur.Gameplay.Condition;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class CellDungeonEntrustEntranceTab : UIModule
{
	private const string TXT_NAME_UNSELECT = "txt_name_unselect";

	private const string TXT_NAME_SELECT = "txt_name_select";

	private const string ACTIVE_LOCK = "active_lock";

	private const string ON_CLICK_LOCK = "on_click_lock";

	private const string IMG_UNSELECT = "img_unselect";

	private const string IMG_SELECT = "img_select";

	private LTextMeshProUGUIBinderWrap<string> m_txtNameUnselect;

	private LTextMeshProUGUIBinderWrap<string> m_txtNameSelect;

	private GameObjectBinderWrapBool m_activeLock;

	private LButtonBinderWrap<UnityAction> m_onClickLock;

	private LImageBinderWrap<string> m_imgUnselect;

	private LImageBinderWrap<string> m_imgSelect;

	private const string REDDOT = "reddot";

	private const string CTRL_STATE = "ctrl_state";

	private RectTransform m_reddot;

	private LUIStateController m_ctrlState;

	private TDDungeonEntrustToggle m_config;

	private int m_lockedCondId;

	public override void BindComponent()
	{
		base.BindComponent();
		m_reddot = bind.GetComponent<RectTransform>("reddot");
		m_ctrlState = bind.GetComponent<LUIStateController>("ctrl_state");
		m_txtNameUnselect = new LTextMeshProUGUIBinderWrap<string>("txt_name_unselect", bind);
		m_txtNameSelect = new LTextMeshProUGUIBinderWrap<string>("txt_name_select", bind);
		m_activeLock = new GameObjectBinderWrapBool("active_lock", bind);
		m_onClickLock = new LButtonBinderWrap<UnityAction>("on_click_lock", bind);
		m_imgUnselect = new LImageBinderWrap<string>("img_unselect", bind);
		m_imgSelect = new LImageBinderWrap<string>("img_select", bind);
	}

	public override void Created()
	{
		m_onClickLock.Add = _OnClickLock;
	}

	public override void OnShow()
	{
		base.OnShow();
		_RefreshLockState();
	}

	public override void OnClose()
	{
		m_onClickLock.Remove = _OnClickLock;
		if (m_lockedCondId > 0)
		{
			AzurWorld.ConditionMgr.Free(m_lockedCondId);
			m_lockedCondId = 0;
		}
		AzurWorld.RedDotMgr.UnBindRedDotRenderer(AzurWorld.DungeonEntrustManager.GetTabRedDotName(m_config.id));
		base.OnClose();
	}

	public void SetConfigId(int configId)
	{
		m_config = TDBaseTable<TDDungeonEntrustToggleTable, TDDungeonEntrustToggle, int>.GetData(configId);
		if (!(m_config == null))
		{
			_RefreshAll();
		}
	}

	private void _RefreshAll()
	{
		_RefreshLockState();
		_RefreshConfigContent();
	}

	private void _RefreshLockState()
	{
		if (m_config == null)
		{
			return;
		}
		for (int i = 0; i < m_config.showCondition.Count; i++)
		{
			if (!AzurWorld.ConditionMgr.CheckCond(m_config.showCondition.get_Item(i)))
			{
				m_lockedCondId = AzurWorld.ConditionMgr.CreateCond(m_config.showCondition.get_Item(i), null);
				m_activeLock.Value = true;
				m_ctrlState.SetToUIState("lock");
				return;
			}
		}
		if (m_lockedCondId > 0)
		{
			AzurWorld.ConditionMgr.Free(m_lockedCondId);
			m_lockedCondId = 0;
		}
		m_activeLock.Value = false;
		m_ctrlState.SetToUIState("normal");
		_BindRedDot();
	}

	private void _RefreshConfigContent()
	{
		m_txtNameUnselect.Value = m_config.name.value;
		m_txtNameSelect.Value = m_config.name.value;
		string[] dungeonEntrustTypeIcon = m_config.dungeonEntrustTypeIcon;
		if (dungeonEntrustTypeIcon != null && dungeonEntrustTypeIcon.Length > 0)
		{
			m_imgUnselect.Value = m_config.dungeonEntrustTypeIcon[0];
			m_imgSelect.Value = m_config.dungeonEntrustTypeIcon[0];
		}
	}

	private void _BindRedDot()
	{
		AzurWorld.RedDotMgr.BindRedDotRenderer(AzurWorld.DungeonEntrustManager.GetTabRedDotName(m_config.id), m_reddot.gameObject);
	}

	private void _OnClickLock()
	{
		if (!(m_config == null) && m_lockedCondId > 0)
		{
			IWorldCond cond = AzurWorld.ConditionMgr.GetCond(m_lockedCondId);
			if (cond != null)
			{
				AzurWorld.FlymsgManager.Enqueue("normalMsg_flyMsg", cond.ShowMsg(), isChangeSceneClear: true);
			}
		}
	}
}
