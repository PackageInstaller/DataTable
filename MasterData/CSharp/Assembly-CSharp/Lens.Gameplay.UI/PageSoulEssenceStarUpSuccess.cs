using System.Collections.Generic;
using Azur.Gameplay;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Lens.Gameplay.UI;

[CSPage("PageSoulEssenceStarUpSuccess")]
public class PageSoulEssenceStarUpSuccess : Page
{
	protected const string LAST_STAR_LIST = "lastStarList";

	protected const string CUR_STAR_LIST = "curStarList";

	protected const string LAST_SKILL_LIST = "lastSkillList";

	protected const string CUR_SKILL_LIST = "curSkillList";

	protected const string MODULE_UPGRATE_BASE = "module_UpgrateBase";

	protected LListBinderModuleWrap<cellStarContainer> m_lastStarList;

	protected LListBinderModuleWrap<cellStarContainer> m_curStarList;

	protected LListBinderModuleWrap<CellSoulEssenceSkillItem> m_lastSkillList;

	protected LListBinderModuleWrap<CellSoulEssenceSkillItem> m_curSkillList;

	protected UIBindingBinderWrap<ModuleUpgrateBase> m_moduleUpgrateBase;

	private readonly int m_maxStar = TDGameTable.GetData("SOULESSENCE_MAX_GRADE").intVal;

	public int m_soulEssenceConfigId;

	public int m_lastStarLv;

	public int m_curStarLv;

	private readonly List<CellSoulEssenceSkillItemParams> m_lastSkillListData = new List<CellSoulEssenceSkillItemParams>();

	private readonly List<CellSoulEssenceSkillItemParams> m_curSkillListData = new List<CellSoulEssenceSkillItemParams>();

	public override void BindComponent()
	{
		base.BindComponent();
		m_lastStarList = new LListBinderModuleWrap<cellStarContainer>("lastStarList", bind, this);
		m_curStarList = new LListBinderModuleWrap<cellStarContainer>("curStarList", bind, this);
		m_lastSkillList = new LListBinderModuleWrap<CellSoulEssenceSkillItem>("lastSkillList", bind, this);
		m_curSkillList = new LListBinderModuleWrap<CellSoulEssenceSkillItem>("curSkillList", bind, this);
		m_moduleUpgrateBase = new UIBindingBinderWrap<ModuleUpgrateBase>("module_UpgrateBase", bind, this);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_lastStarList.Dispose();
		m_curStarList.Dispose();
		m_lastSkillList.Dispose();
		m_curSkillList.Dispose();
		m_moduleUpgrateBase.Dispose();
	}

	public override void Created()
	{
		m_lastStarList.SetOnAddAction(OnLastStarItemAdd);
		m_curStarList.SetOnAddAction(OnCurStarItemAdd);
		m_lastSkillList.SetOnAddAction(OnLastSkillItemAdd);
		m_curSkillList.SetOnAddAction(OnCurSkillItemAdd);
	}

	public override void OnClose()
	{
		base.OnClose();
		m_lastStarList.SetOnAddAction(null);
		m_curStarList.SetOnAddAction(null);
		m_lastSkillList.SetOnAddAction(null);
		m_curSkillList.SetOnAddAction(null);
		m_lastSkillListData.Clear();
		m_curSkillListData.Clear();
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		if (options is PageSoulEssenceStarUpSuccessOptions pageSoulEssenceStarUpSuccessOptions)
		{
			m_soulEssenceConfigId = pageSoulEssenceStarUpSuccessOptions.soulEssenceConfigId;
			m_lastStarLv = pageSoulEssenceStarUpSuccessOptions.lastStarLv;
			m_curStarLv = pageSoulEssenceStarUpSuccessOptions.curStarLv;
			RefreshPage();
		}
	}

	public void RefreshPage()
	{
		m_moduleUpgrateBase.Value.InitModule(new ModuleUpgrateBaseParams(TDWordsTable.Get("upgrade_feedback_soul_essence_star_up"), string.Empty, TDWordsTable.Get("upgrade_feedback_soul_essence_attribute_up"), () =>
		{
			UIManager.Close(name);
		}));
		m_lastSkillListData.Clear();
		m_curSkillListData.Clear();
		TDSoulessence data = TDBaseTable<TDSoulessenceTable, TDSoulessence, int>.GetData(m_soulEssenceConfigId);
		if (data == null || m_lastStarLv <= 0 || m_curStarLv <= 0)
		{
			m_lastStarList.Count = 0;
			m_curStarList.Count = 0;
			m_lastSkillList.Count = 0;
			m_curSkillList.Count = 0;
			return;
		}
		int grade = m_lastStarLv - 1;
		int grade2 = m_curStarLv - 1;
		m_lastStarList.Count = m_maxStar - 1;
		m_curStarList.Count = m_maxStar - 1;
		AccessoryManager.SkillEntry exclusiveSkill = AzurWorld.SoulEssenceMgr.getExclusiveSkill(m_soulEssenceConfigId, grade);
		AccessoryManager.SkillEntry exclusiveSkill2 = AzurWorld.SoulEssenceMgr.getExclusiveSkill(m_soulEssenceConfigId, grade2);
		if (exclusiveSkill != null)
		{
			m_lastSkillListData.Add(new CellSoulEssenceSkillItemParams
			{
				name = (exclusiveSkill.skillName ?? string.Empty),
				skillLv = exclusiveSkill.skillLv,
				id = exclusiveSkill.id,
				skillEntryId = exclusiveSkill.skillEntryId,
				locked = false,
				bExclusive = true,
				Profession = data.validProfession,
				skillDesc = exclusiveSkill.skillDesc,
				bNeedCompare = false
			});
		}
		if (exclusiveSkill2 != null)
		{
			m_curSkillListData.Add(new CellSoulEssenceSkillItemParams
			{
				name = (exclusiveSkill2.skillName ?? string.Empty),
				skillLv = exclusiveSkill2.skillLv,
				id = exclusiveSkill2.id,
				skillEntryId = exclusiveSkill2.skillEntryId,
				locked = false,
				bExclusive = true,
				Profession = data.validProfession,
				skillDesc = exclusiveSkill2.skillDesc,
				bNeedCompare = false
			});
		}
		List<AccessoryManager.SkillEntry> skillEntry = AzurWorld.SoulEssenceMgr.getSkillEntry(m_soulEssenceConfigId, grade);
		List<AccessoryManager.SkillEntry> skillEntry2 = AzurWorld.SoulEssenceMgr.getSkillEntry(m_soulEssenceConfigId, grade2);
		if (skillEntry != null)
		{
			for (int num = 0; num < skillEntry.Count; num++)
			{
				AccessoryManager.SkillEntry skillEntry3 = skillEntry.get_Item(num);
				m_lastSkillListData.Add(new CellSoulEssenceSkillItemParams
				{
					name = (skillEntry3.skillName ?? string.Empty),
					skillLv = skillEntry3.skillLv,
					id = skillEntry3.id,
					skillEntryId = skillEntry3.skillEntryId,
					locked = skillEntry3.bLock,
					bExclusive = false,
					bNeedCompare = false
				});
			}
		}
		if (skillEntry2 != null)
		{
			for (int num2 = 0; num2 < skillEntry2.Count; num2++)
			{
				AccessoryManager.SkillEntry skillEntry4 = skillEntry2.get_Item(num2);
				_ = skillEntry4.skillLv;
				if (skillEntry != null)
				{
					for (int num3 = 0; num3 < skillEntry.Count; num3++)
					{
						if (skillEntry.get_Item(num3).skillEntryId == skillEntry4.skillEntryId)
						{
							_ = skillEntry.get_Item(num3).skillLv;
							break;
						}
					}
				}
				m_curSkillListData.Add(new CellSoulEssenceSkillItemParams
				{
					name = (skillEntry4.skillName ?? string.Empty),
					skillLv = skillEntry4.skillLv,
					id = skillEntry4.id,
					skillEntryId = skillEntry4.skillEntryId,
					locked = skillEntry4.bLock,
					bExclusive = false,
					bNeedCompare = false
				});
			}
		}
		m_lastSkillList.Count = m_lastSkillListData.Count;
		m_curSkillList.Count = m_curSkillListData.Count;
	}

	private void OnLastStarItemAdd(GameObject go, int index, bool isAnim, cellStarContainer cell)
	{
		cell?.Refresh(2, index < m_lastStarLv);
	}

	private void OnCurStarItemAdd(GameObject go, int index, bool isAnim, cellStarContainer cell)
	{
		cell?.Refresh(2, index < m_curStarLv);
	}

	private void OnLastSkillItemAdd(GameObject go, int index, bool isAnim, CellSoulEssenceSkillItem cell)
	{
		if (cell != null && index >= 0 && index < m_lastSkillListData.Count)
		{
			cell.Refresh(m_lastSkillListData.get_Item(index));
		}
	}

	private void OnCurSkillItemAdd(GameObject go, int index, bool isAnim, CellSoulEssenceSkillItem cell)
	{
		if (cell != null && index >= 0 && index < m_curSkillListData.Count)
		{
			cell.Refresh(m_curSkillListData.get_Item(index));
		}
	}
}
