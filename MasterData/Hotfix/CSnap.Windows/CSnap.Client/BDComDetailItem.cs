#define LOG_PUBLISH
using CSnap.Core;
using CSnap.Gameplay;
using CSnap.UIFramework;
using Model;
using UnityEngine;
using UnityEngine.UI;
using cfg.common;

namespace CSnap.Client;

public class BDComDetailItem : AUIItemView
{
	private enum LanguageID
	{
		RoleBD = 110244,
		NormalBD = 110243,
		CDTips = 12058,
		BDQuality = 87,
		BDType = 88,
		BDTag = 89,
		Attack = 90,
		Defense = 91,
		Command = 110170,
		ReducesDamage = 29801,
		Burning = 29910,
		Electrified = 29904
	}

	private MonoBDComDetailItem _monoData;

	private int _id;

	public void SetData(int bdId)
	{
		_id = bdId;
		if (_monoData == null)
		{
			_monoData = GetComponent<MonoBDComDetailItem>();
		}
		PassiveSkillGroup passiveSkillGroup = PbConfigManager.GetTables().TbPassiveSkillGroup.Get(_id);
		if (passiveSkillGroup == null)
		{
			CSnapLogInstance.Error($"[Store] PassiveSkillGroup not fount, id = {_id}.");
			return;
		}
		UIUtils.SetActive(_monoData.goModeSkil, passiveSkillGroup.BdType == 0);
		UIUtils.SetActive(_monoData.goRoleSkil, passiveSkillGroup.BdType == 1);
		switch (passiveSkillGroup.BdType)
		{
		case 0:
			RefreshModeBDStyle();
			break;
		case 1:
			RefreshRoleBDStyle();
			break;
		}
		if (string.IsNullOrEmpty(passiveSkillGroup.BdTypeColor))
		{
			_monoData.imgTypeBg.color = Color.black;
			UIUtils.SetTextColor(_monoData.txtType, "e0e0e0");
		}
		else
		{
			UIUtils.SetColor(_monoData.imgTypeBg, passiveSkillGroup.BdTypeColor);
			_monoData.txtType.color = Color.black;
		}
		_monoData.txtType.SetTBText(passiveSkillGroup.BdTypeDesc);
		bool flag = passiveSkillGroup.CdTime > 0;
		UIUtils.SetActive(_monoData.goState, flag);
		if (flag)
		{
			float num = (float)passiveSkillGroup.CdTime / 1000f;
			if (num == Mathf.Floor(num))
			{
				_monoData.txtState.SetText(12058uL, IntToStringCache.ToStringCached((int)num));
			}
			else
			{
				_monoData.txtState.SetText(12058uL, num.ToString("F1"));
			}
		}
		_monoData.listBDTags.IdleAll();
		for (int i = 0; i < passiveSkillGroup.ShowTag.Count; i++)
		{
			_monoData.listBDTags.AddListItem().GetComponent<InGameCommonBDTag>().ShowItemView(passiveSkillGroup.ShowTag.get_Item(i));
		}
		ulong text = (ulong)passiveSkillGroup.SkillGroupName.get_Item(0);
		_monoData.txtName.SetText(text);
		ulong text2 = (ulong)((!passiveSkillGroup.SkillGroupDetailedDescribe.ContainsKey(passiveSkillGroup.RoleBaseID)) ? passiveSkillGroup.SkillGroupDetailedDescribe.get_Item(0) : passiveSkillGroup.SkillGroupDetailedDescribe.get_Item(passiveSkillGroup.RoleBaseID));
		_monoData.txtDesc.SetText(text2);
	}

	private void RefreshRoleBDStyle()
	{
		PassiveSkillGroup passiveSkillGroup = PbConfigManager.GetTables().TbPassiveSkillGroup.Get(_id);
		if (passiveSkillGroup == null)
		{
			CSnapLogInstance.Error($"[Store] PassiveSkillGroup not fount, id = {_id}.");
			return;
		}
		Color32 qualityColor = UIUtils.GetQualityColor((EItemQuality)passiveSkillGroup.GradeLevel, false);
		_monoData.imgRoleQuality.color = qualityColor;
		_monoData.imgRoleIconBg.color = qualityColor;
		UIUtils.SetImageAsync(passiveSkillGroup.SkillGroupIconID, _monoData.imgRoleIcon);
	}

	private void RefreshModeBDStyle()
	{
		PassiveSkillGroup passiveSkillGroup = PbConfigManager.GetTables().TbPassiveSkillGroup.Get(_id);
		if (passiveSkillGroup == null)
		{
			CSnapLogInstance.Error($"[Store] PassiveSkillGroup not fount, id = {_id}.");
			return;
		}
		SetQualityImg(_monoData.imgModeIconBg, passiveSkillGroup.GradeLevel);
		UIUtils.SetImageAsync(passiveSkillGroup.SkillGroupIconID, _monoData.imgModeIcon);
	}

	private void SetQualityImg(Image padd, int quality)
	{
		Sprite sprite = AssetFacadeAdapter.LoadSprite(quality switch
		{
			5 => "Assets/GameRes/UI/Battle/Atlas/Store/IconStoreBD/" + "Icon_StoreBD_Item5.png", 
			4 => "Assets/GameRes/UI/Battle/Atlas/Store/IconStoreBD/" + "Icon_StoreBD_Item4.png", 
			3 => "Assets/GameRes/UI/Battle/Atlas/Store/IconStoreBD/" + "Icon_StoreBD_Item3.png", 
			_ => "Assets/GameRes/UI/Battle/Atlas/Store/IconStoreBD/" + "Icon_StoreBD_Item2.png", 
		});
		if (sprite != null)
		{
			padd.sprite = sprite;
		}
	}
}
