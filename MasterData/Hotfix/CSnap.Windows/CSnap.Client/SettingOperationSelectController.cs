using CSnap.UIFramework;
using UnityEngine;
using cfg.common;

namespace CSnap.Client;

public class SettingOperationSelectController : AUIItemView
{
	public GameObject imgSelect1;

	public GameObject imgSelect2;

	private string targetScreenId = string.Empty;

	public void SetImage(string screenId)
	{
		targetScreenId = screenId;
		if (targetScreenId != null)
		{
			SettingCustomizeConfig settingCustomizeConfig = PbConfigManager.GetTables().TbSettingCustomizeConfig.Get(targetScreenId);
			if (settingCustomizeConfig != null)
			{
				imgSelect1.SetActive(settingCustomizeConfig.OutlineImage == 1);
				imgSelect2.SetActive(settingCustomizeConfig.OutlineImage == 2);
			}
		}
	}
}
