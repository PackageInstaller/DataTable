using System.Collections.Generic;
using System.Linq;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class ModuleAccessorySoulEssenceSkillCompareInfo : UIModule
{
	protected const string LIST_SOULESSENCE_SKILL = "list_soulessence_skill";

	protected const string LIST_ACCESSORY_SKILL = "list_accessory_skill";

	protected LListBinderModuleWrap<CellSoulEssenceSkillItem> m_listSoulessenceSkill;

	protected LListBinderModuleWrap<CellAccessorySubAtt> m_listAccessorySkill;

	private ModuleAccessorySoulEssenceTipsNewParams m_param;

	private List<CellSoulEssenceSkillItemParams> m_soulEssenceData = new List<CellSoulEssenceSkillItemParams>();

	private List<CellAccessorySubAttParams> m_accessoryData = new List<CellAccessorySubAttParams>();

	public override void BindComponent()
	{
		base.BindComponent();
		m_listSoulessenceSkill = new LListBinderModuleWrap<CellSoulEssenceSkillItem>("list_soulessence_skill", bind, this);
		m_listAccessorySkill = new LListBinderModuleWrap<CellAccessorySubAtt>("list_accessory_skill", bind, this);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_listSoulessenceSkill.Dispose();
		m_listAccessorySkill.Dispose();
	}

	public override void Created()
	{
		m_listSoulessenceSkill.SetOnAddAction(_OnListSoulessenceSkillAdd);
		m_listAccessorySkill.SetOnAddAction(_OnListAccessorySkillAdd);
	}

	public override void OnClose()
	{
		m_listSoulessenceSkill.SetOnAddAction(null);
		m_listAccessorySkill.SetOnAddAction(null);
	}

	public void InitData(ModuleAccessorySoulEssenceTipsNewParams param)
	{
		m_param = param;
		_RefreshModule();
	}

	private void _RefreshModule()
	{
		m_soulEssenceData.Clear();
		int equipGuid = GetEquipGuid(9);
		SoulEssenceManager.SoulessenceItem oldItem = AzurWorld.SoulEssenceMgr.getsoulessenceItem(equipGuid);
		int guid = ((m_param.itemType == 9) ? m_param.guid : equipGuid);
		SoulEssenceManager.SoulessenceItem newItem = AzurWorld.SoulEssenceMgr.getsoulessenceItem(guid);
		m_soulEssenceData = GetSoulEssenceMergeAttData(AzurWorld.SoulEssenceMgr.getExclusiveSkillEntryWithCompare(oldItem, newItem));
		m_accessoryData = GetMergeAttData(AzurWorld.SoulEssenceMgr.getSkillEntryWithCompare(oldItem, newItem), AzurWorld.AccessoryMgr.getHeroSubSkillEntry(m_param.selectHero, (m_param.itemType == 15) ? m_param.guid : 0, ignoreLock: true));
		m_listSoulessenceSkill.Count = m_soulEssenceData.Count;
		m_listAccessorySkill.Count = m_accessoryData.Count;
	}

	private int GetEquipGuid(int itemtype)
	{
		switch (itemtype)
		{
		case 15:
		{
			List<int> accessoryGuidList = AzurWorld.playerMgr.myPlayerData.heroData.GetHero(m_param.selectHero).accessoryGuidList;
			int num = TDBaseTable<TDAccessoryTable, TDAccessory, int>.GetData(m_param.itemId).type - 1;
			if (num >= 0 && num < accessoryGuidList.Count)
			{
				return accessoryGuidList.get_Item(num);
			}
			break;
		}
		case 9:
			return AzurWorld.playerMgr.myPlayerData.heroData.GetHero(m_param.selectHero).soulEssenceGuid;
		}
		return 0;
	}

	private List<CellSoulEssenceSkillItemParams> GetSoulEssenceMergeAttData(List<AccessoryManager.SkillEntry> accessoryEntry)
	{
		List<CellSoulEssenceSkillItemParams> list = new List<CellSoulEssenceSkillItemParams>(accessoryEntry.Count);
		foreach (AccessoryManager.SkillEntry item in accessoryEntry)
		{
			list.Add(new CellSoulEssenceSkillItemParams
			{
				id = item.id,
				skillEntryId = item.skillEntryId,
				name = (item.skillName ?? string.Empty),
				locked = false,
				skillLv = item.skillLv,
				bExclusive = true,
				Profession = item.profession,
				heroGuid = m_param.selectHero,
				skillDesc = item.skillDesc,
				bNeedCompare = true,
				nextSkillLv = item.previewSkillLv
			});
		}
		return list;
	}

	private List<CellAccessorySubAttParams> GetMergeAttData(List<AccessoryManager.SkillEntry> accessoryEntry, List<AccessoryManager.SkillEntry> skillEntry = null)
	{
		Dictionary<int, CellAccessorySubAttParams> dict = new Dictionary<int, CellAccessorySubAttParams>((accessoryEntry?.Count ?? 0) + (skillEntry?.Count ?? 0));
		Merge(accessoryEntry);
		Merge(skillEntry);
		return (from x in new List<CellAccessorySubAttParams>(dict.Values)
			orderby x.previewSkillLv descending, x.id
			select x).ToList();
		void Merge(List<AccessoryManager.SkillEntry> list)
		{
			if (list != null)
			{
				for (int i = 0; i < list.Count; i++)
				{
					AccessoryManager.SkillEntry skillEntry2 = list.get_Item(i);
					if (skillEntry2 != null)
					{
						if (dict.TryGetValue(skillEntry2.skillEntryId, out var value))
						{
							value.level += skillEntry2.skillLv;
							value.previewSkillLv += skillEntry2.previewSkillLv;
							value.id = TDSkillEntryTable.GetTplBySkillEntryIdAndLv(value.skillEntryId, value.previewSkillLv).id;
							dict.set_Item(skillEntry2.skillEntryId, value);
						}
						else
						{
							dict.Add(skillEntry2.skillEntryId, new CellAccessorySubAttParams
							{
								id = skillEntry2.id,
								skillEntryId = skillEntry2.skillEntryId,
								name = (skillEntry2.skillName ?? string.Empty),
								skillIconPath = skillEntry2.iconPath,
								level = skillEntry2.skillLv,
								needCompare = true,
								star = skillEntry2.star,
								previewSkillLv = skillEntry2.previewSkillLv
							});
						}
					}
				}
			}
		}
	}

	private void _OnListSoulessenceSkillAdd(GameObject go, int index, bool isAnim, CellSoulEssenceSkillItem cell)
	{
		if (index >= 0 && index < m_soulEssenceData.Count)
		{
			cell.Refresh(m_soulEssenceData.get_Item(index));
		}
	}

	private void _OnListAccessorySkillAdd(GameObject go, int index, bool isAnim, CellAccessorySubAtt cell)
	{
		if (index >= 0 && index < m_accessoryData.Count)
		{
			cell.InitCell(m_accessoryData.get_Item(index));
		}
	}
}
