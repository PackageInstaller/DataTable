#define LOG_PUBLISH
using System;
using System.Collections.Generic;
using CSnap.Core;
using CSnap.UIFramework;
using UnityEngine;
using UnityEngine.UI;
using cfg.common;

namespace CSnap.Client;

public class BDNormalCardItem : AUIItemView
{
	private MonoBDNormalCardItem _monoData;

	public void BindUI()
	{
		if (_monoData == null)
		{
			_monoData = GetComponent<MonoBDNormalCardItem>();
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

	public void RefreshTagStat(Func<int, bool> suitTagFunc = null)
	{
		List<GameObject> childList = _monoData.listTag.GetChildList();
		for (int i = 0; i < childList.Count; i++)
		{
			InGameCommonBDTag component = childList.get_Item(i).GetComponent<InGameCommonBDTag>();
			bool highlight = suitTagFunc?.Invoke(component.BDId) ?? false;
			component.SetHighlight(highlight);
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
		_ = cfg.GradeLevel;
		SetQualityImg(_monoData.imgQualityBg, _monoData.imgIconBg, cfg.GradeLevel);
		UIUtils.SetBDQualityImg(_monoData.imgQualityDec, cfg.GradeLevel);
		if (!(_monoData.listTag != null))
		{
			return;
		}
		_monoData.listTag.IdleAll();
		for (int i = 0; i < cfg.ShowTag.Count; i++)
		{
			if (PbConfigManager.GetTables().TbSkillPassiveTag.Get(cfg.ShowTag.get_Item(i)) != null)
			{
				_monoData.listTag.AddListItem().GetComponent<InGameCommonBDTag>().ShowItemView(showSuit: suitTagFunc?.Invoke(cfg.ShowTag.get_Item(i)) ?? false, tagId: cfg.ShowTag.get_Item(i));
			}
		}
		if (_monoData.listTag.layoutGrp != null)
		{
			_monoData.listTag.layoutGrp.RefreshLayout();
		}
	}

	private void SetQualityImg(Image bg, Image padd, int quality)
	{
		string path;
		string path2;
		switch (quality)
		{
		case 5:
			path = "Assets/GameRes/UI/Battle/Atlas/Store/IconStoreBD/" + "Icon_StoreBD_Bg5.png";
			path2 = "Assets/GameRes/UI/Battle/Atlas/Store/IconStoreBD/" + "Icon_StoreBD_Item5.png";
			break;
		case 4:
			path = "Assets/GameRes/UI/Battle/Atlas/Store/IconStoreBD/" + "Icon_StoreBD_Bg4.png";
			path2 = "Assets/GameRes/UI/Battle/Atlas/Store/IconStoreBD/" + "Icon_StoreBD_Item4.png";
			break;
		case 3:
			path = "Assets/GameRes/UI/Battle/Atlas/Store/IconStoreBD/" + "Icon_StoreBD_Bg3.png";
			path2 = "Assets/GameRes/UI/Battle/Atlas/Store/IconStoreBD/" + "Icon_StoreBD_Item3.png";
			break;
		default:
			path = "Assets/GameRes/UI/Battle/Atlas/Store/IconStoreBD/" + "Icon_StoreBD_Bg2.png";
			path2 = "Assets/GameRes/UI/Battle/Atlas/Store/IconStoreBD/" + "Icon_StoreBD_Item2.png";
			break;
		}
		Sprite sprite = AssetFacadeAdapter.LoadSprite(path);
		if (sprite != null)
		{
			bg.sprite = sprite;
		}
		Sprite sprite2 = AssetFacadeAdapter.LoadSprite(path2);
		if (sprite2 != null)
		{
			padd.sprite = sprite2;
		}
	}
}
