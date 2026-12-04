#define LOG_PUBLISH
using System.Collections.Generic;
using CSnap.Core;
using CSnap.Gameplay;
using CSnap.Math;
using CSnap.UIFramework;
using Model;
using UnityEngine;
using cfg.common;

namespace CSnap.Client;

public class BDRoleInfoPanelController : APanelController
{
	public enum LanguageID
	{
		WinCountDesc = 13105
	}

	private MonoBDRoleInfoPanelController monoData;

	private ModelRole _modelRole;

	private ModelBDComp _modelBDComp;

	private int _roleId;

	private const int _coreSuitNum = 3;

	private bool _coreSuitExpand;

	protected override void OnOpen()
	{
		if (_modelRole == null)
		{
			_modelRole = ModelFacade4All.GetModel<ModelRole>();
		}
		if (_modelBDComp == null)
		{
			_modelBDComp = ModelFacade4Lobby.GetModel<ModelBDComp>();
		}
		_coreSuitExpand = false;
		monoData.scrollDes.GetComponent<ScrollView>().verticalNormalizedPosition = 1f;
		if (Data != null)
		{
			BDRoleInfoPanelData bDRoleInfoPanelData = (BDRoleInfoPanelData)Data;
			_roleId = bDRoleInfoPanelData.roleId;
		}
		Signals.Get<QueryRoleSeasonStatisticSignal>().AddListener(OnQueryRoleSeasonStatisticSignal);
	}

	protected override void OnClose()
	{
		Signals.Get<QueryRoleSeasonStatisticSignal>().RemoveListener(OnQueryRoleSeasonStatisticSignal);
	}

	protected override void OnReset()
	{
		RefreshUI();
	}

	private void RefreshUI()
	{
		RoleBaseConfig roleBaseConfig = PbConfigManager.GetTables().TbRoleBase.Get(_roleId);
		if (roleBaseConfig == null)
		{
			return;
		}
		monoData.txtRoleName.SetTBText(roleBaseConfig.Name);
		RefreshRoleSeasonStatistic();
		RoleAvatarConfig roleAvatarConfig = PbConfigManager.GetTables().TbRoleAvatar.Get(roleBaseConfig.AvatarId);
		if (roleAvatarConfig != null)
		{
			UIUtils.SetImageAsync(roleAvatarConfig.RoleCard, monoData.rawimgRole);
		}
		RefreshTagList();
		if (roleBaseConfig.DefaultAbility.Count > 0)
		{
			int roleMainSkillLevel = _modelRole.GetRoleMainSkillLevel(_roleId);
			int level = ((roleMainSkillLevel <= 0) ? 1 : roleMainSkillLevel);
			AbilityInformation abilityInformation = PbConfigManager.GetTables().TbAbilityInformation.Get(roleBaseConfig.DefaultAbility.get_Item(0), level);
			if (abilityInformation == null)
			{
				CSnapLogInstance.Error("TbAbilityInformation 查找不到，技能数据无法刷新    " + roleBaseConfig.DefaultAbility.get_Item(0) + "   v     " + level);
				return;
			}
			UIUtils.SetImageAsync(abilityInformation.Icon, monoData.imgSkillIcon);
			monoData.txtSkillName.SetTBText(abilityInformation.Name);
			monoData.txtSkillTag.SetTBText(837);
			LocalizationManager.Instance.TryGetLanguage((ulong)abilityInformation.Explain.Value, out var value);
			string format = string.Join(" ", value);
			List<string> list = abilityInformation.Param.ConvertAll((float x) => x.ToString());
			object[] args = list.ToArray();
			string text = string.Format(format, args);
			monoData.txtSkillDes.SetText(text);
			roleMainSkillLevel = math.max(1, roleMainSkillLevel);
			monoData.txtSkillLevel.SetText("Lv." + IntToStringCache.ToStringCached(roleMainSkillLevel));
		}
		else
		{
			CSnapLogInstance.Error("tbRoleBase.DefaultAbility.Count 小于 0 ，技能数据无法刷新");
		}
		RefreshCoreSuit();
	}

	private void RefreshTagList()
	{
		monoData.listRoleFeature.IdleAll();
		RoleBaseConfig roleBaseConfig = PbConfigManager.GetTables().TbRoleBase.Get(_roleId);
		if (roleBaseConfig == null || roleBaseConfig.RoleTag.Count <= 0)
		{
			return;
		}
		foreach (int key in roleBaseConfig.RoleTag.Keys)
		{
			int titleId = key;
			roleBaseConfig.RoleTag.get_Item(key);
			RefreshTagItem(monoData.listRoleFeature.AddListItem(), titleId);
		}
	}

	private void RefreshTagItem(GameObject tagItem, int titleId)
	{
		UITextMeshPro uITextMeshPro = tagItem.transform.GetChild(1)?.GetComponent<UITextMeshPro>();
		if (uITextMeshPro != null)
		{
			uITextMeshPro.SetTBText(titleId);
		}
	}

	private void RefreshCoreSuit()
	{
		RoleBaseConfig roleBaseConfig = PbConfigManager.GetTables().TbRoleBase.Get(_roleId);
		if (roleBaseConfig == null)
		{
			return;
		}
		int num = 0;
		if (roleBaseConfig.BdSetRecommend.Count <= 3)
		{
			_coreSuitExpand = false;
			UIUtils.SetActive(monoData.btnShow.gameObject, flag: false);
			num = roleBaseConfig.BdSetRecommend.Count;
		}
		else
		{
			num = (_coreSuitExpand ? roleBaseConfig.BdSetRecommend.Count : 3);
			UIUtils.SetActive(monoData.btnShow.gameObject, flag: true);
			if (_coreSuitExpand)
			{
				UIUtils.SetActive(monoData.goFold, flag: true);
				UIUtils.SetActive(monoData.txtExpandNum.gameObject, flag: false);
				UIUtils.SetActive(monoData.goCoreSuitBg, flag: true);
			}
			else
			{
				UIUtils.SetActive(monoData.goFold, flag: false);
				UIUtils.SetActive(monoData.txtExpandNum.gameObject, flag: true);
				UIUtils.SetActive(monoData.goCoreSuitBg, flag: false);
				monoData.txtExpandNum.SetText("+" + IntToStringCache.ToStringCached(roleBaseConfig.BdSetRecommend.Count - 3));
			}
		}
		monoData.listCoreSuit.IdleAll();
		for (int i = 0; i < num; i++)
		{
			monoData.listCoreSuit.AddListItem().GetComponent<BDRoleInfoCoreSuitTagItem>().SetData(roleBaseConfig.BdSetRecommend.get_Item(i));
		}
	}

	private void RefreshRoleSeasonStatistic()
	{
		if (_modelBDComp.TryGetRoleSeasonStatistic(_roleId, out var winCount))
		{
			UIUtils.SetActive(monoData.txtWinRate.gameObject, flag: true);
			monoData.txtWinRate.SetText(Util.EnumValue(LanguageID.WinCountDesc), winCount);
		}
		else
		{
			UIUtils.SetActive(monoData.txtWinRate.gameObject, flag: false);
		}
	}

	private void OnBtnCloseClick()
	{
		CloseUI();
	}

	private void OnBtnShowClick()
	{
		_coreSuitExpand = !_coreSuitExpand;
		if (_coreSuitExpand)
		{
			AudioManager.Instance.PostVFXEvent("play_ui_dropdownaudiotype_normal");
		}
		else
		{
			AudioManager.Instance.PostVFXEvent("play_ui_dropupaudiotype_normal");
		}
		RefreshCoreSuit();
	}

	private void OnQueryRoleSeasonStatisticSignal(int roleId)
	{
		if (roleId == _roleId)
		{
			RefreshRoleSeasonStatistic();
		}
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoBDRoleInfoPanelController>();
		}
	}

	protected override void AddListeners()
	{
		monoData.btnClose.onClick.AddListener(OnBtnCloseClick);
		monoData.btnShow.onClick.AddListener(OnBtnShowClick);
	}

	protected override void RemoveListeners()
	{
		monoData.btnClose.onClick.RemoveListener(OnBtnCloseClick);
		monoData.btnShow.onClick.RemoveListener(OnBtnShowClick);
	}
}
