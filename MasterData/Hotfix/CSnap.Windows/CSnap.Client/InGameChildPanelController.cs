using System.Collections.Generic;
using CSnap.UIFramework;
using UnityEngine;
using cfg.common;

namespace CSnap.Client;

public class InGameChildPanelController : APanelController
{
	public Transform content;

	protected override void OnInit()
	{
		customSortingOrder = true;
		SetChildPanelTransForce(content);
	}

	public override void AddChildPanel(IUIScreenController childCtl)
	{
		base.AddChildPanel(childCtl);
		SortPanel(childCtl);
	}

	protected override void OnOpen()
	{
	}

	protected override void OnClose()
	{
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
	}

	private void SortPanel(IUIScreenController childCtl)
	{
		int siblingIndex = ChildPanels?.Count ?? 0;
		if (ChildPanels == null)
		{
			return;
		}
		SettingCustomizeConfig settingCustomizeConfig = PbConfigManager.GetTables().TbSettingCustomizeConfig.Get(childCtl.ScreenId);
		if (settingCustomizeConfig != null)
		{
			for (int i = 0; i < ChildPanels.Count; i++)
			{
				SettingCustomizeConfig settingCustomizeConfig2 = PbConfigManager.GetTables().TbSettingCustomizeConfig.Get(ChildPanels.get_Item(i).name);
				if (settingCustomizeConfig2 != null && settingCustomizeConfig2.Layer > settingCustomizeConfig.Layer)
				{
					siblingIndex = i;
					break;
				}
			}
			List<APanelController> list = ChildPanels;
			list.get_Item(list.Count - 1).transform.SetSiblingIndex(siblingIndex);
		}
		else
		{
			List<APanelController> list2 = ChildPanels;
			list2.get_Item(list2.Count - 1).transform.SetAsLastSibling();
		}
	}
}
