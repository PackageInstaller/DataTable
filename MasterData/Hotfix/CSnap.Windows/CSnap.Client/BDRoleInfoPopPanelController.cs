using System.Collections.Generic;
using CSnap.UIFramework;
using Model;
using cfg.common;

namespace CSnap.Client;

public class BDRoleInfoPopPanelController : APanelController
{
	private MonoBDRoleInfoPopPanelController monoData;

	private ModelBDComp _modelBDComp;

	private int _skillPassiveSetId;

	protected override void OnOpen()
	{
		if (_modelBDComp == null)
		{
			_modelBDComp = ModelFacade4Lobby.GetModel<ModelBDComp>();
		}
		if (Data != null)
		{
			BDRoleInfoPopData bDRoleInfoPopData = (BDRoleInfoPopData)Data;
			_skillPassiveSetId = bDRoleInfoPopData.skillPassiveSetId;
		}
		RefreshUI();
	}

	protected override void OnClose()
	{
	}

	private void RefreshUI()
	{
		SkillPassiveSet skillPassiveSet = PbConfigManager.GetTables().TbSkillPassiveSet.Get(_skillPassiveSetId);
		if (skillPassiveSet != null)
		{
			monoData.txtName.SetTBText(skillPassiveSet.Name);
			monoData.txtDes.SetTBText(skillPassiveSet.Des);
			SkillPassiveTag skillPassiveTag = PbConfigManager.GetTables().TbSkillPassiveTag.Get(skillPassiveSet.Icon);
			if (skillPassiveTag != null)
			{
				UIUtils.SetImageAsync(skillPassiveTag.Icon, monoData.imgIcon);
				UIUtils.SetColor(monoData.imgQualityBg, skillPassiveTag.Color);
			}
			List<int> roleIdByBDSetRecommend = _modelBDComp.GetRoleIdByBDSetRecommend(_skillPassiveSetId);
			monoData.scrollList.UpdateScrollView(roleIdByBDSetRecommend);
		}
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoBDRoleInfoPopPanelController>();
		}
	}

	protected override void AddListeners()
	{
	}

	protected override void RemoveListeners()
	{
	}
}
