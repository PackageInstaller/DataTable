using Azur.Gameplay.Table;
using Lens.Framework.UI;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI.Scenario;

public class CellScenarioSkillNode : CellScenarioSkillNodeBase
{
	protected const string ON_SELECTION = "OnSelection";

	protected const string ACTIVE_LOCK = "active_lock";

	protected const string ACTIVE_ATTR = "active_attr";

	protected const string ACTIVE_SKILL = "active_skill";

	protected const string POS_SKILL_ICON = "pos_skillIcon";

	protected const string POS_LOCK_IMG = "pos_lockImg";

	protected const string ACTIVE_BG_LOCK_ATTR = "active_bgLockAttr";

	protected const string ACTIVE_BG_LOCK_SKILL = "active_bgLockSkill";

	protected const string ACTIVE_BG_NML_ATTR = "active_bgNmlAttr";

	protected const string ACTIVE_BG_NML_SKILL = "active_bgNmlSkill";

	protected const string TOGGLE_IS_ON = "toggle_is_on";

	protected const string GO_FX = "go_fx";

	protected const string IMG_ICON = "img_icon";

	protected const string TOGGLE_INTERACTABLE = "toggle_interactable";

	protected LToggleBinderWrap<UnityAction> m_onSelection;

	protected GameObjectBinderWrapBool m_activeLock;

	protected GameObjectBinderWrapBool m_activeAttr;

	protected GameObjectBinderWrapBool m_activeSkill;

	protected RectTransformBinderWrapVector3 m_posSkillIcon;

	protected RectTransformBinderWrapVector3 m_posLockImg;

	protected GameObjectBinderWrapBool m_activeBgLockAttr;

	protected GameObjectBinderWrapBool m_activeBgLockSkill;

	protected GameObjectBinderWrapBool m_activeBgNmlAttr;

	protected GameObjectBinderWrapBool m_activeBgNmlSkill;

	protected LToggleBinderWrapBool m_toggleIsOn;

	protected GameObjectBinderWrapBool m_goFx;

	protected LImageBinderWrap<string> m_imgIcon;

	protected LToggleBinderWrapBool m_toggleInteractable;

	protected const string STYLE_CTRL = "styleCtrl";

	protected const string UNLOCK_CTRL = "unlockCtrl";

	protected const string ANIAMTION = "aniamtion";

	protected LStatusCtrl m_styleCtrl;

	protected LStatusCtrl m_unlockCtrl;

	protected RectTransform m_aniamtion;

	public int Style
	{
		get
		{
			return m_styleCtrl.CurSelected;
		}
		set
		{
			m_styleCtrl.ChangeStatus(value);
		}
	}

	public override bool Select
	{
		get
		{
			return m_toggleIsOn.Value;
		}
		set
		{
			m_toggleIsOn.Value = value;
		}
	}

	public override void BindComponent()
	{
		base.BindComponent();
		m_styleCtrl = bind.GetComponent<LStatusCtrl>("styleCtrl");
		m_unlockCtrl = bind.GetComponent<LStatusCtrl>("unlockCtrl");
		m_aniamtion = bind.GetComponent<RectTransform>("aniamtion");
		m_onSelection = new LToggleBinderWrap<UnityAction>("OnSelection", bind);
		m_activeLock = new GameObjectBinderWrapBool("active_lock", bind);
		m_activeAttr = new GameObjectBinderWrapBool("active_attr", bind);
		m_activeSkill = new GameObjectBinderWrapBool("active_skill", bind);
		m_posSkillIcon = new RectTransformBinderWrapVector3("pos_skillIcon", bind);
		m_posLockImg = new RectTransformBinderWrapVector3("pos_lockImg", bind);
		m_activeBgLockAttr = new GameObjectBinderWrapBool("active_bgLockAttr", bind);
		m_activeBgLockSkill = new GameObjectBinderWrapBool("active_bgLockSkill", bind);
		m_activeBgNmlAttr = new GameObjectBinderWrapBool("active_bgNmlAttr", bind);
		m_activeBgNmlSkill = new GameObjectBinderWrapBool("active_bgNmlSkill", bind);
		m_toggleIsOn = new LToggleBinderWrapBool("toggle_is_on", bind);
		if (bind.uiBinding.BindComponentMap.ContainsKey("go_fx"))
		{
			m_goFx = new GameObjectBinderWrapBool("go_fx", bind);
		}
		m_imgIcon = new LImageBinderWrap<string>("img_icon", bind);
		if (bind.Get<LToggle>("toggle_interactable") != null)
		{
			m_toggleInteractable = new LToggleBinderWrapBool("toggle_interactable", bind);
		}
	}

	public override void Created()
	{
		m_styleCtrl.Bind(bind);
		m_unlockCtrl.Bind(bind);
		m_onSelection.Add = OnSelection;
		base.Created();
	}

	public override void SetToggleInteractable(bool isInteractable = true)
	{
		if (m_toggleInteractable.bindData.obj != null)
		{
			m_toggleInteractable.Value = isInteractable;
		}
	}

	private void OnSelection()
	{
		onSelection?.Invoke(this);
	}

	public override void RefreshSkillVisual(bool obtained, bool unlocked)
	{
		if (unlocked)
		{
			TDGameEventsCulSkillTree data = TDBaseTable<TDGameEventsCulSkillTreeTable, TDGameEventsCulSkillTree, int>.GetData(SkillID);
			if (data != null && data.icon.Length > 1)
			{
				m_imgIcon.Value = (obtained ? data.icon[0] : data.icon[1]);
			}
			m_unlockCtrl.ChangeStatus((!obtained) ? 1 : 0);
		}
		else
		{
			TDGameEventsCulSkillTree data2 = TDBaseTable<TDGameEventsCulSkillTreeTable, TDGameEventsCulSkillTree, int>.GetData(SkillID);
			if (data2 != null && data2.icon.Length > 1)
			{
				m_imgIcon.Value = data2.icon[1];
			}
			m_unlockCtrl.ChangeStatus(2);
		}
	}

	public override void CopyFrom(CellScenarioSkillNodeBase other)
	{
		SetSkill(other.SkillID, other.ActivityId, other.SaveId);
		if (other is CellScenarioSkillNode cellScenarioSkillNode)
		{
			Style = cellScenarioSkillNode.Style;
		}
	}
}
