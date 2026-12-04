using System.Collections.Generic;
using CSnap.Core;
using CSnap.UIFramework;
using Model;
using UnityEngine;
using UnityEngine.UI;
using cfg;
using cfg.common;

namespace CSnap.Client;

public class RoleGradeTipItemView : AUIItemView
{
	[SerializeField]
	public GameObject go_root;

	[SerializeField]
	public Image img_Icon;

	protected override void OnOpen()
	{
		Refresh();
	}

	public void Refresh()
	{
		ModelRole model = ModelFacade4All.GetModel<ModelRole>();
		List<RoleSort> listSort = CollectionPool<List<RoleSort>, RoleSort>.Get();
		model.GetRoleList(ref listSort);
		int num = 0;
		if (listSort.Count > 0)
		{
			foreach (RoleSort item in listSort)
			{
				if (model.TryGetRole(item.id, out var role) && role.IsOwned() && model.CheckRoleCanStageUp(role))
				{
					num = role.id;
					break;
				}
			}
		}
		if (go_root != null)
		{
			go_root.SetActive(listSort.Count > 0 && num != 0);
		}
		if (num != 0 && img_Icon != null)
		{
			Tables tables = PbConfigManager.GetTables();
			RoleBaseConfig roleBaseConfig = tables.TbRoleBase.Get(num);
			UIUtils.SetImageAsync(tables.TbRoleAvatar.Get(roleBaseConfig.AvatarId).SIcon, img_Icon);
		}
	}
}
