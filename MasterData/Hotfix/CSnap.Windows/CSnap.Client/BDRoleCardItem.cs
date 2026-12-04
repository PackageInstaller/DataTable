#define LOG_PUBLISH
using System;
using CSnap.Core;
using CSnap.UIFramework;
using Model;
using UnityEngine;
using cfg.common;

namespace CSnap.Client;

public class BDRoleCardItem : AUIItemView
{
	private MonoBDRoleCardItem _monoData;

	public void BindUI()
	{
		if (_monoData == null)
		{
			_monoData = GetComponent<MonoBDRoleCardItem>();
			_monoData.listTag.DynPreLoadListItem(2);
		}
	}

	public void SetData(int bdId, int roleId, Func<int, bool> suitTagFunc = null)
	{
		PassiveSkillGroup passiveSkillGroup = PbConfigManager.GetTables().TbPassiveSkillGroup.Get(bdId);
		if (passiveSkillGroup == null)
		{
			CSnapLogInstance.Error("这个bdId 无法在配表中找到 id：" + bdId);
		}
		else
		{
			DrawBDInfo(passiveSkillGroup, roleId, suitTagFunc);
		}
	}

	public void SetPreorder(bool isActive)
	{
		UIUtils.SetActive(_monoData.goStateBuy, isActive);
	}

	private void DrawBDInfo(PassiveSkillGroup cfg, int roleBaseId, Func<int, bool> suitTagFunc = null)
	{
		BindUI();
		ulong text = (ulong)((!cfg.SkillGroupName.ContainsKey(roleBaseId)) ? cfg.SkillGroupName.get_Item(0) : cfg.SkillGroupName.get_Item(roleBaseId));
		_monoData.txtName.SetText(text);
		UIUtils.SetImageAsync(cfg.SkillGroupIconID, _monoData.imgIcon);
		EItemQuality gradeLevel = (EItemQuality)cfg.GradeLevel;
		Color32 qualityColor = UIUtils.GetQualityColor(gradeLevel, false);
		_monoData.imgQuality.color = qualityColor;
		_monoData.imgQuality3.color = qualityColor;
		if (_monoData.imgQuality2 != null)
		{
			qualityColor.a = 51;
			_monoData.imgQuality2.color = qualityColor;
		}
		UIUtils.SetBDQualityImg(_monoData.imgQualityDec, cfg.GradeLevel, isRole: true);
		UIUtils.SetActive(_monoData.FxQuality.gameObject, gradeLevel == EItemQuality.Golden);
		if (_monoData.listTag != null)
		{
			_monoData.listTag.IdleAll();
			for (int i = 0; i < cfg.ShowTag.Count; i++)
			{
				_monoData.listTag.AddListItem().GetComponent<InGameCommonBDTag>().ShowItemView(showSuit: suitTagFunc?.Invoke(cfg.ShowTag.get_Item(i)) ?? false, tagId: cfg.ShowTag.get_Item(i));
			}
			if (_monoData.listTag.layoutGrp != null)
			{
				_monoData.listTag.layoutGrp.RefreshLayout();
			}
		}
	}
}
