using System;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using Lens.Framework.Utility;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class ModuleExCultSkillIcon : UIModule
{
	private const string STATE_CTRL = "stateCtrl";

	private const string BTN_CLICK = "btn_click";

	private const string IMG_SKILL = "img_skill";

	private LUIStateController m_stateCtrl;

	private LButtonBinderWrap<UnityAction> m_btnClick;

	private LPhotoImageBinderWrap<string> m_imgIcon;

	private const string RECT_TIP_ROOT = "rect_tipRoot";

	private const string ANIM = "animation";

	private RectTransform m_rectTipRoot;

	private Animation m_anim;

	private const int UNLOCKED_STATE = 0;

	private const int LOCKED_STATE = 1;

	private int m_skillId;

	private int m_index;

	private Action<int> m_onClickAction;

	private int m_activityId;

	private int m_type;

	public override void BindComponent()
	{
		base.BindComponent();
		m_rectTipRoot = bind.GetComponent<RectTransform>("rect_tipRoot");
		m_stateCtrl = bind.GetComponent<LUIStateController>("stateCtrl");
		m_anim = bind.GetComponent<Animation>("animation");
		m_btnClick = new LButtonBinderWrap<UnityAction>("btn_click", bind);
		m_imgIcon = new LPhotoImageBinderWrap<string>("img_skill", bind);
	}

	public override void Created()
	{
		m_btnClick.Add = OnClick;
		m_stateCtrl.ChangeStatus(1);
	}

	public override void Destroy()
	{
		m_btnClick.Remove = OnClick;
		base.Destroy();
	}

	public void InitData(int index, int skillId, bool isLocked = true)
	{
		m_skillId = skillId;
		m_index = index;
		SetLockState(isLocked);
		TDGameEventsCulExcultivation data = TDBaseTable<TDGameEventsCulExcultivationTable, TDGameEventsCulExcultivation, int>.GetData(skillId);
		if (!(data == null))
		{
			m_activityId = data.eventsid;
			m_type = data.type;
			if (data.icon != null && data.icon.Length != 0)
			{
				m_imgIcon.Value = data.icon[0];
			}
		}
	}

	public bool IsUnlockAnimShown()
	{
		uint myPlayerId = AzurWorld.playerMgr.myPlayerId;
		return PlayerPrefsUtility.GetBool($"{myPlayerId}_Scenario_Excultivation_Unlock_{m_activityId}_{m_type}");
	}

	private void SetUnlockAnimShown()
	{
		uint myPlayerId = AzurWorld.playerMgr.myPlayerId;
		PlayerPrefsUtility.SetBool($"{myPlayerId}_Scenario_Excultivation_Unlock_{m_activityId}_{m_type}", state: true);
	}

	public bool ShowUnlockAnim(bool isLocked)
	{
		bool result = false;
		if (!isLocked && !IsUnlockAnimShown())
		{
			m_anim?.Play("anim_OutCultivation_skill_unlock");
			SetUnlockAnimShown();
			result = true;
		}
		SetLockState(isLocked);
		return result;
	}

	private void SetLockState(bool isLocked)
	{
		m_stateCtrl.ChangeStatus(isLocked ? 1 : 0);
	}

	public void SetAction(Action<int> onClickAction)
	{
		m_onClickAction = onClickAction;
	}

	public int GetIndex()
	{
		return m_index;
	}

	public RectTransform GetTipRect()
	{
		return m_rectTipRoot;
	}

	public void ResetState()
	{
	}

	private void OnClick()
	{
		m_onClickAction?.Invoke(m_index);
	}
}
