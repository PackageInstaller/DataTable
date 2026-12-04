using System.Collections.Generic;
using CSnap.UIFramework;
using Model;
using UnityEngine;
using cfg.common;

namespace CSnap.Client;

public class BuildWindowController : AWindowController
{
	private List<Vector3Int> listSkill = new List<Vector3Int>();

	private int m_roleId;

	private MonoBuildWindowController monoData;

	protected override void OnOpen()
	{
		Signals.Get<RefreshRoleBuildSignal>().AddListener(Refresh);
	}

	protected override void OnClose()
	{
		Signals.Get<RefreshRoleBuildSignal>().RemoveListener(Refresh);
		ModelFacade4All.GetModel<ModelRole>().On_CS_RefreshRoleSkill(m_roleId);
	}

	private void Refresh(int roleId)
	{
		m_roleId = roleId;
		ModelRole model = ModelFacade4All.GetModel<ModelRole>();
		listSkill.Clear();
		if (model.TryGetRole(roleId, out var role))
		{
			foreach (int item in role.listPassiveSkill)
			{
				listSkill.Add(new Vector3Int(item, 1, role.IsSkillRed(item) ? 1 : 0));
			}
			RoleBaseConfig roleBaseConfig = PbConfigManager.GetTables().TbRoleBase.Get(roleId);
			foreach (int key in PbConfigManager.GetTables().TbPassiveSkillGrouping.Get(roleBaseConfig.BdGroup).BdMap.Keys)
			{
				if (!listSkill.Contains(new Vector3Int(key, 1, 0)) && !listSkill.Contains(new Vector3Int(key, 1, 1)))
				{
					listSkill.Add(new Vector3Int(key, 0, 0));
				}
			}
		}
		monoData.scrollBuff.Clear();
		monoData.scrollBuff.SetUpdateFunc(UpdateCell);
		monoData.scrollBuff.UpdateScrollView(listSkill);
	}

	private void UpdateCell(int index, AUILoopCell cell)
	{
		Vector3Int vector3Int = listSkill.get_Item(index);
		PassiveSkillGroup passiveSkillGroup = PbConfigManager.GetTables().TbPassiveSkillGroup.Get(vector3Int.x);
		BuildLoopCell buildLoopCell = cell as BuildLoopCell;
		buildLoopCell.group_new.SetActive(value: false);
		buildLoopCell.text_name.SetText((ulong)passiveSkillGroup.SkillGroupName.get_Item(0));
		buildLoopCell.text_describe.SetText((ulong)passiveSkillGroup.SkillGroupDescribe.get_Item(0));
		UIUtils.SetImageAsync(passiveSkillGroup.SkillGroupIconID, buildLoopCell.image_icon);
		buildLoopCell.button_lock.gameObject.SetActive(vector3Int.y == 0);
		buildLoopCell.group_new.SetActive(vector3Int.z == 1);
	}

	protected override void AddMonoData()
	{
		base.AddMonoData();
		monoData = GetComponent<MonoBuildWindowController>();
	}

	protected override void AddListeners()
	{
	}

	protected override void RemoveListeners()
	{
	}
}
