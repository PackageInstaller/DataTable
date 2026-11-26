using System;
using Azur.Gameplay.Core;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI.PetDuel;
using Lens.Gameplay.Utility;
using UnityEngine;

namespace Lens.Gameplay.UI.PopperParty;

public class PopperPartySkillComp
{
	public LTextMeshProUGUIBinderWrap<string> m_txtSkillCd;

	public LImageBinderWrapFloat m_fillMaskSkill;

	public GameObjectBinderWrapBool m_goSkillCd;

	public LTextMeshProUGUIBinderWrap<string> m_limitText;

	public LListBinderModuleWrap<CellKiboDuelPoint> m_listPoint;

	public LImageBinderWrap<string> m_imgSkill;

	public Animation m_skillAnimator;

	public GameObjectBinderWrapBool m_goBan;

	public GameObjectBinderWrapBool m_goMask;

	public GameObjectBinderWrapBool m_goBg;

	public LImageBinderWrap<string> m_imgMask;

	public GameObjectBinderWrapBool m_bgDec;

	public LImage m_maskIcon;

	private bool isFirstUse;

	private int skillType;

	private bool isPetDuel;

	private AliveEntity curControlEntity;

	private int lastCurrentCharge;

	private bool canUseSkill;

	private CoolDown curCoolDonw;

	private bool hasInit;

	private TimerComponent m_timer;

	private Action m_updateSkillCall;

	private UIModule m_main;

	public int ShowSkillId;

	private bool m_isUnActive;

	private int ExecuteChargeCount;

	private bool goSkillCd;

	public bool IsUnActive
	{
		get
		{
			return m_isUnActive;
		}
		set
		{
			m_isUnActive = value;
			m_goBan.Value = m_isUnActive;
		}
	}

	public void Created(UIModule main)
	{
		m_main = main;
		AzurWorld.playerMgr.RegisterEvent(EPlayerEvent.ESetMainControl, OnSetMainControl);
		m_listPoint.SetOnAddAction(AddCell);
		m_timer = main.AddComponent<TimerComponent>();
		m_goSkillCd.Value = false;
		m_goBan.Value = false;
		OnSkillStateChange();
	}

	private void AddCell(GameObject obj, int index, bool ani, CellKiboDuelPoint cell)
	{
		if (cell != null)
		{
			cell.index = index;
			cell.SetUsed(b: false);
			cell.RefreshToggle(toggle: true);
		}
	}

	public void OnClose()
	{
		curControlEntity = null;
		AzurWorld.playerMgr.UnregisterEvent(EPlayerEvent.ESetMainControl, OnSetMainControl);
		m_timer?.ClearTimer();
	}

	private void OnSetMainControl(EPlayerEvent eventType, VarList varList)
	{
		RefreshSkillIcon();
	}

	public void InitSkillType(int skillType, Action updateSkillCall = null)
	{
		isFirstUse = true;
		this.skillType = skillType;
		m_updateSkillCall = updateSkillCall;
		RefreshSkillIcon();
		hasInit = true;
	}

	public AliveEntity GetaliveEntity()
	{
		EntityHandle playerMainControl = AzurWorld.playerMgr.myPlayerData.GetPlayerMainControl();
		if (playerMainControl == null || !playerMainControl.IsValid())
		{
			return null;
		}
		return playerMainControl.GetEntity<AliveEntity>();
	}

	public SkillProperty.Skill GetSkill()
	{
		AliveEntity aliveEntity = GetaliveEntity();
		if (aliveEntity == null || aliveEntity.data == null || aliveEntity.data.skillProperty == null)
		{
			return null;
		}
		return aliveEntity.data.skillProperty.GetSkillBySlot(skillType);
	}

	private void RefreshSkillIcon()
	{
		curControlEntity = GetaliveEntity();
		if (curControlEntity == null)
		{
			return;
		}
		m_listPoint.Count = 3;
		int num = 0;
		if (m_listPoint.ModuleTable != null)
		{
			foreach (CellKiboDuelPoint item in m_listPoint.ModuleTable)
			{
				item.index = num;
				item.RefreshToggle(toggle: true);
				item.SetUsed(b: false);
				num++;
			}
		}
		SkillProperty.Skill skill = GetSkill();
		if (skill != null)
		{
			int id = skill.id;
			string value = "";
			if (skillType != 901)
			{
				value = TDBaseTable<TDSkillTable, TDSkill, int>.GetData(id).battleSkillIcon[0];
			}
			m_imgSkill.Value = value;
			m_imgMask.Value = value;
		}
	}

	public void OnUpdate(float time)
	{
		_ = hasInit;
		if (skillType == 0)
		{
			return;
		}
		goSkillCd = false;
		SkillProperty.Skill skill = GetSkill();
		int num = skill?.id ?? 0;
		int num2 = skill?.coolDown.currentChargeCount ?? 0;
		if (num2 != ExecuteChargeCount || ShowSkillId != num)
		{
			ExecuteChargeCount = num2;
			m_updateSkillCall?.Invoke();
		}
		if (ShowSkillId != num)
		{
			ShowSkillId = num;
			RefreshSkillIcon();
		}
		if (skill != null)
		{
			CoolDown coolDown = skill.coolDown;
			int currentChargeCount = coolDown.currentChargeCount;
			bool flag = coolDown.Ready();
			if (lastCurrentCharge > currentChargeCount)
			{
				OnKiBoSkillClicked(skillType);
			}
			if (!flag && currentChargeCount > 0)
			{
				canUseSkill = false;
				goSkillCd = true;
				OnSkillStateChange();
				float num3 = MyFloatUtility.GetFloat(coolDown.coolTime);
				float num4 = MyFloatUtility.GetFloat(coolDown.coolDown);
				m_txtSkillCd.Value = Math.Round(num3).ToString();
				m_fillMaskSkill.Value = num3 / num4;
			}
			else if (flag && currentChargeCount > 0 && !canUseSkill)
			{
				canUseSkill = true;
			}
			if (coolDown.coolDownType == ECoolDownType.FixedUseCount)
			{
				foreach (CellKiboDuelPoint item in m_listPoint.ModuleTable)
				{
					if (item.index > currentChargeCount - 1 && !item.used)
					{
						item.SetUsed(b: true);
						item.RefreshToggle(toggle: false);
					}
				}
				m_limitText.Value = $"<color=#ED77B0>{currentChargeCount}</color>/<color=#7B96C0>{coolDown.chargeMaxCount}</color>";
			}
			if (currentChargeCount <= 0)
			{
				goSkillCd = true;
				OnSkillStateChange();
				m_txtSkillCd.Value = string.Empty;
				m_fillMaskSkill.Value = 1f;
				canUseSkill = false;
			}
			curCoolDonw = coolDown;
			lastCurrentCharge = currentChargeCount;
		}
		m_goSkillCd.Value = goSkillCd;
	}

	private void OnKiBoSkillClicked(int skillType)
	{
		if (this.skillType != 0 && isFirstUse)
		{
			canUseSkill = true;
			isFirstUse = false;
		}
	}

	private void OnSkillStateChange()
	{
		bool flag = goSkillCd;
		m_goMask.Value = flag;
		m_goBg.Value = !flag;
		m_maskIcon.gameObject.SetActive(flag);
		m_bgDec.Value = !flag;
	}
}
