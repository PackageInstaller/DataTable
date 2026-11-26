using System.Collections.Generic;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class ModuleAccessoryAttGroup : UIModule
{
	private const string LIST_MAIN_ATT = "list_mainAtt";

	private const string LIST_SUB_ATT = "list_subAtt";

	private const string LIST_ELEM_ATT = "list_elemAtt";

	private LListBinderModuleWrap<CellMainAtt> m_listElemAtt;

	private LListBinderModuleWrap<CellMainAtt> m_listMainAtt;

	private LListBinderModuleWrap<CellAccessorySubAtt> m_listSubAtt;

	private readonly List<CellMainAttParams> m_elemDataList = new List<CellMainAttParams>();

	private readonly List<CellMainAttParams> m_mainDataList = new List<CellMainAttParams>();

	private readonly List<CellAccessorySubAttParams> m_subDataList = new List<CellAccessorySubAttParams>();

	public override void BindComponent()
	{
		base.BindComponent();
		m_listMainAtt = new LListBinderModuleWrap<CellMainAtt>("list_mainAtt", bind, this);
		m_listElemAtt = new LListBinderModuleWrap<CellMainAtt>("list_elemAtt", bind, this);
		m_listSubAtt = new LListBinderModuleWrap<CellAccessorySubAtt>("list_subAtt", bind, this);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_listMainAtt.Dispose();
		m_listSubAtt.Dispose();
		m_listElemAtt.Dispose();
	}

	public override void Created()
	{
		m_listElemAtt.SetOnAddAction(OnElemAttCellAdd);
		m_listMainAtt.SetOnAddAction(OnMainAttCellAdd);
		m_listSubAtt.SetOnAddAction(OnSubAttCellAdd);
	}

	public override void OnClose()
	{
		m_listElemAtt.SetOnAddAction(null);
		m_listMainAtt.SetOnAddAction(null);
		m_listSubAtt.SetOnAddAction(null);
		base.OnClose();
	}

	private void OnElemAttCellAdd(GameObject go, int index, bool isAnim, CellMainAtt cell)
	{
		if (cell != null && index >= 0 && index < m_elemDataList.Count)
		{
			cell.InitCell(m_elemDataList.get_Item(index));
		}
	}

	private void OnMainAttCellAdd(GameObject go, int index, bool isAnim, CellMainAtt cell)
	{
		if (cell != null && index >= 0 && index < m_mainDataList.Count)
		{
			cell.InitCell(m_mainDataList.get_Item(index));
		}
	}

	private void OnSubAttCellAdd(GameObject go, int index, bool isAnim, CellAccessorySubAtt cell)
	{
		if (cell != null && index >= 0 && index < m_subDataList.Count)
		{
			cell.InitCell(m_subDataList.get_Item(index));
		}
	}

	private static CellMainAttParams BuildMainRow(AccessoryManager.AccessoryAtt item, bool showEle, bool isMatch)
	{
		TDGame data = TDGameTable.GetData("ACCESSORY_POSITION_MATCH");
		if (isMatch)
		{
			item.value += item.value * ((float)data.intVal / 10000f);
		}
		return new CellMainAttParams
		{
			mainAttName = (item.showName ?? string.Empty),
			elementType = item.elemType,
			mainValue = FormatBattleAttNumber(item.attId, item.value),
			showEle = showEle,
			isMatch = isMatch
		};
	}

	private static string FormatBattleAttNumber(int attId, float value)
	{
		string showTxt = TDBattleInfoTable.getShowTxt(attId, value);
		return "+" + showTxt;
	}

	public void InitModule(int itemType, int itemId, int guid, bool isMatch)
	{
		AccessoryManager.AccessoryAttPack accessoryAttPack;
		if (guid == 0)
		{
			accessoryAttPack = AzurWorld.AccessoryMgr.getPreviewPackAttByConfigId(itemId, includeSkillDescription: false);
		}
		else
		{
			AccessoryManager.AccessoryItem accessory = AzurWorld.AccessoryMgr.getAccessory(guid);
			accessoryAttPack = AzurWorld.AccessoryMgr.getPackAtt(accessory, includeSkillDescription: false);
		}
		m_elemDataList.Clear();
		if (accessoryAttPack.elemAtt != null && accessoryAttPack.elemAtt.groupId != 0)
		{
			m_elemDataList.Add(BuildMainRow(accessoryAttPack.elemAtt, showEle: true, isMatch));
		}
		m_mainDataList.Clear();
		if (accessoryAttPack.mainAtt != null)
		{
			List<AccessoryManager.AccessoryAtt> list = new List<AccessoryManager.AccessoryAtt>(accessoryAttPack.mainAtt);
			list.Sort((AccessoryManager.AccessoryAtt a, AccessoryManager.AccessoryAtt b) => a.index.CompareTo(b.index));
			for (int num = 0; num < list.Count; num++)
			{
				m_mainDataList.Add(BuildMainRow(list.get_Item(num), showEle: false, isMatch));
			}
		}
		m_subDataList.Clear();
		if (accessoryAttPack.subAtt != null)
		{
			for (int num2 = 0; num2 < accessoryAttPack.subAtt.Count; num2++)
			{
				AccessoryManager.SkillEntry skillEntry = accessoryAttPack.subAtt.get_Item(num2);
				m_subDataList.Add(new CellAccessorySubAttParams
				{
					name = (skillEntry.skillName ?? string.Empty),
					isLock = skillEntry.bLock,
					id = skillEntry.id,
					skillEntryId = skillEntry.skillEntryId,
					level = skillEntry.skillLv,
					star = skillEntry.star,
					skillIconPath = skillEntry.iconPath
				});
			}
		}
		m_listElemAtt.Count = m_elemDataList.Count;
		m_listMainAtt.Count = m_mainDataList.Count;
		m_listSubAtt.Count = m_subDataList.Count;
	}
}
