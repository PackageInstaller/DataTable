using System;
using Azur.Gameplay.Core;
using Azur.Gameplay.Log;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Utility;
using TMPro;
using UnityEngine;

namespace Lens.Gameplay.UI.PetDuel;

public class ModuleKiboDuelSkill : UIModule, IUpdateSystem
{
	private const string TXT_SKILL_CD = "txt_skillCd";

	private const string FILL_MASK_SKILL = "fill_maskSkill";

	private const string GO_SKILL_CD = "go_skillCd";

	private const string LIMIT_TEXT = "limitText";

	private const string LIST_POINT = "list_point";

	private const string IMG_SKILL = "img_skill";

	private LTextMeshProUGUIBinderWrap<string> m_txtSkillCd;

	private LImageBinderWrapFloat m_fillMaskSkill;

	private GameObjectBinderWrapBool m_goSkillCd;

	private LTextMeshProUGUIBinderWrap<string> m_limitText;

	private LListBinderModuleWrap<CellKiboDuelPoint> m_listPoint;

	private LImageBinderWrap<string> m_imgSkill;

	private const string SKILL_ANIMATOR = "skillAnimator";

	private Animation m_skillAnimator;

	private bool isFirstUse;

	private int skillType;

	private bool isPetDuel;

	private AliveEntity curControlEntity;

	private int lastCurrentCharge;

	private bool canUseSkill;

	private CoolDown curCoolDonw;

	private bool hasInit;

	private TimerComponent m_timer;

	public override void BindComponent()
	{
		base.BindComponent();
		m_skillAnimator = bind.GetComponent<Animation>("skillAnimator");
		m_txtSkillCd = new LTextMeshProUGUIBinderWrap<string>("txt_skillCd", bind);
		m_fillMaskSkill = new LImageBinderWrapFloat("fill_maskSkill", bind);
		m_goSkillCd = new GameObjectBinderWrapBool("go_skillCd", bind);
		m_limitText = new LTextMeshProUGUIBinderWrap<string>("limitText", bind);
		m_listPoint = new LListBinderModuleWrap<CellKiboDuelPoint>("list_point", bind, this);
		m_imgSkill = new LImageBinderWrap<string>("img_skill", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_listPoint.Dispose();
	}

	public override void Created()
	{
		AzurWorld.playerMgr.RegisterEvent(EPlayerEvent.ESetMainControl, OnSetMainControl);
		m_listPoint.SetOnAddAction(AddCell);
		m_timer = AddComponent<TimerComponent>();
		m_goSkillCd.Value = false;
	}

	public void SetKey(string key)
	{
		Transform transform = gameObject.transform.Find("BgKey/key");
		if (transform != null)
		{
			transform.GetComponent<TextMeshProUGUI>().text = key;
		}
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

	public override void OnClose()
	{
		base.OnClose();
		curControlEntity = null;
		AzurWorld.playerMgr.UnregisterEvent(EPlayerEvent.ESetMainControl, OnSetMainControl);
		m_timer?.ClearTimer();
	}

	private void OnSetMainControl(EPlayerEvent eventType, VarList varList)
	{
		RefreshSkillIcon();
	}

	public void InitSkillType(int skillType)
	{
		isFirstUse = true;
		this.skillType = skillType;
		RefreshSkillIcon();
		hasInit = true;
	}

	private void RefreshSkillIcon()
	{
		EntityHandle playerMainControl = AzurWorld.playerMgr.myPlayerData.GetPlayerMainControl();
		if (playerMainControl == null || !playerMainControl.IsValid())
		{
			return;
		}
		AliveEntity aliveEntity = (curControlEntity = playerMainControl.GetEntity<AliveEntity>());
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
		SkillProperty.Skill skillBySlot = aliveEntity.data.skillProperty.GetSkillBySlot(skillType);
		if (skillBySlot != null)
		{
			int id = skillBySlot.id;
			string value = "";
			if (skillType != 901)
			{
				value = TDBaseTable<TDSkillTable, TDSkill, int>.GetData(id).battleSkillIcon[0];
			}
			m_imgSkill.Value = value;
		}
		else
		{
			MJLog.LogError("主控身上没有技能 slot:{0}", skillType, ELogModule.KiboDuel);
		}
	}

	public void OnUpdate(float time)
	{
		_ = hasInit;
		if (skillType == 0)
		{
			return;
		}
		if (curControlEntity == null || !curControlEntity.IsValid())
		{
			EntityHandle playerMainControl = AzurWorld.playerMgr.myPlayerData.GetPlayerMainControl();
			if (playerMainControl == null || !playerMainControl.IsValid())
			{
				return;
			}
			curControlEntity = playerMainControl.GetEntity<AliveEntity>();
		}
		SkillProperty skillProperty = curControlEntity.data.skillProperty;
		bool value = false;
		SkillProperty.Skill skillBySlot = skillProperty.GetSkillBySlot(skillType);
		if (skillBySlot != null)
		{
			CoolDown coolDown = skillBySlot.coolDown;
			int currentChargeCount = coolDown.currentChargeCount;
			bool flag = coolDown.Ready();
			if (lastCurrentCharge > currentChargeCount)
			{
				OnKiBoSkillClicked(skillType);
			}
			if (!flag && currentChargeCount > 0)
			{
				canUseSkill = false;
				value = true;
				float num = MyFloatUtility.GetFloat(coolDown.coolTime);
				float num2 = MyFloatUtility.GetFloat(coolDown.coolDown);
				m_txtSkillCd.Value = Math.Round(num).ToString();
				m_fillMaskSkill.Value = num / num2;
			}
			else if (flag && currentChargeCount > 0 && !canUseSkill)
			{
				canUseSkill = true;
				m_skillAnimator.Play("anim_petduel_skill_cd");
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
				m_limitText.Value = $"{currentChargeCount}/{coolDown.chargeMaxCount}";
			}
			if (currentChargeCount <= 0)
			{
				value = true;
				m_txtSkillCd.Value = string.Empty;
				m_fillMaskSkill.Value = 1f;
				canUseSkill = false;
			}
			curCoolDonw = coolDown;
			lastCurrentCharge = currentChargeCount;
		}
		m_goSkillCd.Value = value;
	}

	private void OnKiBoSkillClicked(int skillType)
	{
		if (this.skillType == 0)
		{
			return;
		}
		if (isFirstUse)
		{
			canUseSkill = true;
			isFirstUse = false;
		}
		if (skillType != this.skillType || curCoolDonw == null)
		{
			return;
		}
		if (curCoolDonw.currentChargeCount > 0 && canUseSkill)
		{
			m_timer.AddTimerOnce((float f) =>
			{
				m_skillAnimator.Play("anim_petduel_skill_use");
				canUseSkill = false;
			}, 0.015f);
		}
		else if (curCoolDonw.currentChargeCount <= 0)
		{
			AzurWorld.PriorityQueueManager.AddNormalMsg(TDWordsTable.GetValue("notice_kibo_duel_in_battle_03"));
		}
		else if (!curCoolDonw.Ready())
		{
			AzurWorld.PriorityQueueManager.AddNormalMsg(TDWordsTable.GetValue("notice_kibo_duel_in_battle_02"));
		}
	}
}
