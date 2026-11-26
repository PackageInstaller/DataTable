using System;
using System.Collections.Generic;
using Azur.Gameplay.Rogue;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class ModuleRoguePropertyPanel : UIModule
{
	private const string GROUP_LIST = "groupList";

	private const string BTN_MASK = "btn_mask";

	private const string GO_MASK = "go_mask";

	private LButtonBinderWrap<UnityAction> m_btnMask;

	private GameObjectBinderWrapBool m_goMask;

	private LList m_groupLst;

	private TableComponent<CellRoguePropertyGroup> m_rogueGroupData;

	private List<RogueItemBattleAttribute> m_rogueBattleAttrs;

	public override void BindComponent()
	{
		base.BindComponent();
		m_btnMask = new LButtonBinderWrap<UnityAction>("btn_mask", bind);
		m_goMask = new GameObjectBinderWrapBool("go_mask", bind);
	}

	public override void Created()
	{
		m_rogueGroupData = AddComponent<TableComponent<CellRoguePropertyGroup>>();
		m_groupLst = bind.GetComponent<LList>("groupList");
		LList groupLst = m_groupLst;
		groupLst.onAddHandler = (Action<GameObject, int, bool>)Delegate.Combine(groupLst.onAddHandler, new Action<GameObject, int, bool>(OnGroup));
		if (!AppConfigManager.IsPcPlatformForUI)
		{
			m_goMask.Value = true;
			m_btnMask.Add = OnBtnMask;
		}
		else
		{
			m_goMask.Value = false;
		}
	}

	public void RefreshToAttr(List<RogueItemBattleAttribute> rogueBattleAttrs)
	{
		m_rogueBattleAttrs = rogueBattleAttrs;
		m_groupLst.totalCount = 1;
		m_groupLst.ReloadData();
	}

	private void OnGroup(GameObject go, int index, bool isAnim)
	{
		m_rogueGroupData.Spawn(go, index).SetBattleAttr(m_rogueBattleAttrs);
	}

	public override void OnClose()
	{
		base.OnClose();
		if (!AppConfigManager.IsPcPlatformForUI)
		{
			m_btnMask.Remove = OnBtnMask;
		}
		LList groupLst = m_groupLst;
		groupLst.onAddHandler = (Action<GameObject, int, bool>)Delegate.Remove(groupLst.onAddHandler, new Action<GameObject, int, bool>(OnGroup));
	}

	private void OnBtnMask()
	{
		Emit(ERogueCheck.PropertyPanel);
	}
}
