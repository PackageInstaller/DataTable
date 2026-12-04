#define LOG_PUBLISH
using System.Collections;
using System.Collections.Generic;
using CSnap.Core;
using Model;
using UnityEngine;
using cfg.common;

namespace CSnap.Client;

public class BDCompCellItem : AUISelectLoopCell
{
	private readonly List<string> BattleStoreBDAtlasPath = new List<string>
	{
		string.Empty,
		string.Empty,
		"Assets/GameRes/UI/Lobby/Atlas/BDEncyclopedia/BDIcon/Icon_BDEncyclopedia_Bg1.png",
		"Assets/GameRes/UI/Lobby/Atlas/BDEncyclopedia/BDIcon/Icon_BDEncyclopedia_Bg2.png",
		"Assets/GameRes/UI/Lobby/Atlas/BDEncyclopedia/BDIcon/Icon_BDEncyclopedia_Bg3.png",
		"Assets/GameRes/UI/Lobby/Atlas/BDEncyclopedia/BDIcon/Icon_BDEncyclopedia_Bg4.png"
	};

	private MonoBDCompCellItem _monoData;

	private ModelBDComp _modelBDComp;

	private uint _lockLanguageId = 13101u;

	public override void OnInitCell()
	{
		base.OnInitCell();
		if (_modelBDComp == null)
		{
			_modelBDComp = ModelFacade4Lobby.GetModel<ModelBDComp>();
		}
		if (_monoData == null)
		{
			_monoData = GetComponent<MonoBDCompCellItem>();
		}
	}

	public override void OnUpdateCell(IList dataList, int index)
	{
		base.OnUpdateCell(dataList, index);
		int num = (int)dataList.get_Item(index);
		PassiveSkillGroup passiveSkillGroup = PbConfigManager.GetTables().TbPassiveSkillGroup.Get(num);
		if (passiveSkillGroup == null)
		{
			CSnapLogInstance.Error("这个bdId 无法在配表中找到 id：" + num);
			return;
		}
		UIUtils.SetActive(_monoData.goModeSkil, passiveSkillGroup.BdType == 0);
		UIUtils.SetActive(_monoData.goRoleSkil, passiveSkillGroup.BdType == 1);
		switch (passiveSkillGroup.BdType)
		{
		case 0:
			RefrshModeBD(num);
			break;
		case 1:
			RefrshRoleBD(num);
			break;
		}
		if (_monoData.listBDTag != null)
		{
			_monoData.listBDTag.IdleAll();
			for (int i = 0; i < passiveSkillGroup.ShowTag.Count; i++)
			{
				if (PbConfigManager.GetTables().TbSkillPassiveTag.Get(passiveSkillGroup.ShowTag.get_Item(i)) != null)
				{
					_monoData.listBDTag.AddListItem().GetComponent<InGameCommonBDTag>().ShowItemView(passiveSkillGroup.ShowTag.get_Item(i));
				}
			}
		}
		RefrshQualityLevelLine(passiveSkillGroup.GradeLevel - 1);
		_ = passiveSkillGroup.GradeLevel;
		UIUtils.SetImageAsync(BattleStoreBDAtlasPath.get_Item(passiveSkillGroup.GradeLevel), _monoData.imgBg);
		RefrshLockInfo(num);
		OnSelected(IsSelect);
	}

	public override void OnSelected(bool isSelect)
	{
		base.OnSelected(isSelect);
		UIUtils.SetActive(_monoData.goSelect, isSelect);
	}

	private void RefrshModeBD(int bdId)
	{
		PassiveSkillGroup passiveSkillGroup = PbConfigManager.GetTables().TbPassiveSkillGroup.Get(bdId);
		ulong text = (ulong)passiveSkillGroup.SkillGroupName.get_Item(0);
		_monoData.txtName.SetText(text);
		UIUtils.SetImageAsync(passiveSkillGroup.SkillGroupIconID, _monoData.imgModeIcon);
	}

	private void RefrshRoleBD(int bdId)
	{
		PassiveSkillGroup passiveSkillGroup = PbConfigManager.GetTables().TbPassiveSkillGroup.Get(bdId);
		List<BDBelongInfo> bDBelongInfo = _modelBDComp.GetBDBelongInfo(bdId);
		int key = 0;
		if (bDBelongInfo.Count > 0 && bDBelongInfo.get_Item(0).belongType == EBDBelongType.Role)
		{
			key = bDBelongInfo.get_Item(0).belongId;
		}
		ulong text = (ulong)((!passiveSkillGroup.SkillGroupName.ContainsKey(key)) ? passiveSkillGroup.SkillGroupName.get_Item(0) : passiveSkillGroup.SkillGroupName.get_Item(key));
		_monoData.txtName.SetText(text);
		UIUtils.SetImageAsync(passiveSkillGroup.SkillGroupIconID, _monoData.imgRoleIcon);
		Color32 qualityColor = UIUtils.GetQualityColor((EItemQuality)passiveSkillGroup.GradeLevel, false);
		_monoData.imgRoleQuality.color = qualityColor;
		_monoData.imgRoleIconBg.color = qualityColor;
	}

	private void RefrshQualityLevelLine(int quality)
	{
		_monoData.listQualityLevel.IdleAll();
		for (int i = 0; i < quality; i++)
		{
			_monoData.listQualityLevel.AddListItem();
		}
	}

	private void RefrshLockInfo(int cellId)
	{
		bool flag = _modelBDComp.IsBdUnlock(cellId, out var unlockLv);
		UIUtils.SetActive(_monoData.goLock, !flag);
		if (!flag && LocalizationManager.Instance.TryGetLanguage(_lockLanguageId, out var value))
		{
			_monoData.txtLevel.SetText(string.Format(value, unlockLv));
		}
	}
}
