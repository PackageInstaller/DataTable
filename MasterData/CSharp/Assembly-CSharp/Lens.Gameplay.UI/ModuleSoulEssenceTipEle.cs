using System.Collections.Generic;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class ModuleSoulEssenceTipEle : UIModule
{
	protected const string ACTIVE_SKILL = "active_Skill";

	protected const string SKILL_LIST = "Skill_list";

	protected const string MODULE_SOULESSENCE_ATT = "module_soulessenceAtt";

	protected GameObjectBinderWrapBool m_activeSkill;

	protected LListBinderModuleWrap<CellSoulEssenceSkillItem> m_skillList;

	protected UIBindingBinderWrap<ModuleSoulEssenceAttr> m_moduleSoulessenceAtt;

	private readonly List<CellSoulEssenceSkillItemParams> m_SkillData = new List<CellSoulEssenceSkillItemParams>();

	public override void BindComponent()
	{
		base.BindComponent();
		m_activeSkill = new GameObjectBinderWrapBool("active_Skill", bind);
		m_skillList = new LListBinderModuleWrap<CellSoulEssenceSkillItem>("Skill_list", bind, this);
		m_moduleSoulessenceAtt = new UIBindingBinderWrap<ModuleSoulEssenceAttr>("module_soulessenceAtt", bind, this);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_skillList.Dispose();
		m_moduleSoulessenceAtt.Dispose();
	}

	public override void Created()
	{
		m_skillList.SetOnAddAction(OnAddSkillCell);
	}

	public override void OnClose()
	{
		m_SkillData.Clear();
		base.OnClose();
	}

	public void InitModule(int itemType, int itemId, int guid, ulong heroGuid)
	{
		SoulEssenceManager.SoulessenceItem soulessenceItem = null;
		soulessenceItem = ((guid != 0) ? AzurWorld.SoulEssenceMgr.getsoulessenceItem(guid) : AzurWorld.SoulEssenceMgr.getPreviewSoulEssenceItem(itemId));
		m_moduleSoulessenceAtt.Value.InitModule(soulessenceItem.soulEssenceId, soulessenceItem.level, soulessenceItem.star);
		m_SkillData.Clear();
		AccessoryManager.SkillEntry exclusiveSkill = AzurWorld.SoulEssenceMgr.getExclusiveSkill(soulessenceItem.soulEssenceId, soulessenceItem.star - 1);
		if (exclusiveSkill != null)
		{
			m_SkillData.Add(new CellSoulEssenceSkillItemParams
			{
				name = (exclusiveSkill.skillName ?? string.Empty),
				skillLv = exclusiveSkill.skillLv,
				id = exclusiveSkill.id,
				skillEntryId = exclusiveSkill.skillEntryId,
				locked = false,
				bExclusive = true,
				Profession = TDBaseTable<TDSoulessenceTable, TDSoulessence, int>.GetData(itemId).validProfession,
				heroGuid = heroGuid,
				skillDesc = exclusiveSkill.skillDesc
			});
		}
		List<AccessoryManager.SkillEntry> skillEntry = AzurWorld.SoulEssenceMgr.getSkillEntry(soulessenceItem.soulEssenceId, soulessenceItem.star - 1, ignoreLock: false, includeDescription: false);
		if (skillEntry.Count > 0)
		{
			for (int i = 0; i < skillEntry.Count; i++)
			{
				m_SkillData.Add(new CellSoulEssenceSkillItemParams
				{
					name = (skillEntry.get_Item(i).skillName ?? string.Empty),
					skillLv = skillEntry.get_Item(i).skillLv,
					id = skillEntry.get_Item(i).id,
					skillEntryId = skillEntry.get_Item(i).skillEntryId,
					locked = false,
					bExclusive = false
				});
			}
		}
		m_skillList.Count = m_SkillData.Count;
	}

	private void OnAddSkillCell(GameObject go, int index, bool isAnim, CellSoulEssenceSkillItem cell)
	{
		cell.Refresh(m_SkillData.get_Item(index));
	}
}
