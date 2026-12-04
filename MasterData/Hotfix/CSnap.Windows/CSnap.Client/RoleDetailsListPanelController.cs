using System;
using System.Collections.Generic;
using System.Linq;
using CSnap.Core;
using CSnap.Gameplay;
using CSnap.UIFramework;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using Model;
using UnityEngine;
using UnityEngine.UI;
using cfg.common;

namespace CSnap.Client;

public class RoleDetailsListPanelController : APanelController
{
	private enum LanguageId
	{
		RewardContent = 5073,
		BuyFromShop = 7005,
		GotoObtain = 190,
		Upgrade = 189,
		MaxGrade = 191,
		UpgradSuccess = 192,
		ObtainRole = 555
	}

	private MonoRoleDetailsListPanelController monoData;

	private ModelRole modelRole;

	private ModelItem modelItem;

	private int m_roleId;

	private Dictionary<int, int> m_maxAttrDic;

	private int m_TweenFromStart;

	private Dictionary<int, TweenerCore<float, float, FloatOptions>> _attrDoTweenDic;

	private List<KeyValuePair<int, int>> attrList;

	private uint _trialTimer;

	protected override void OnOpen()
	{
		InitData();
		InitGO();
		InitListeners();
	}

	protected override void OnReset()
	{
		if (m_roleId != modelRole.UI_RoleData.roleId)
		{
			RoleDetailsGoController.Instance.ChangeRoleSkin(modelRole.UI_RoleData.roleId);
			RefreshRoleInfo(modelRole.UI_RoleData.roleId);
		}
		else
		{
			m_TweenFromStart = 2;
			RefreshRoleSubInfo(m_roleId);
			RefreshLvUpBtn(m_roleId);
		}
		monoData.toggleAttrExpand.SetIsOnWithoutNotify(isOn: false);
		InitCamera();
	}

	protected override void OnClose()
	{
		DestroyTrialTimer();
		ClearListeners();
		ClearData();
	}

	private void OnBtnPromoteGradeClick()
	{
		modelRole.GetRoleGradeStatus(m_roleId);
		new UI_RoleGradeTipData
		{
			roleId = m_roleId,
			type = EUIRoleLvPanelType.LvUp
		};
	}

	private void OnBtnGoToObtainClick()
	{
		modelRole.GoToBuyRole(m_roleId, monoData.btnGoToObtain.transform);
	}

	private void OnBtnWeaponClick()
	{
		modelRole.ShowWeaponTypeInfoWindow(m_roleId);
	}

	private void OnBtnCheckClick()
	{
		new UI_RoleGradeTipData
		{
			roleId = m_roleId,
			type = EUIRoleLvPanelType.Preview
		};
	}

	private void OnBtnCardClick()
	{
		NavigateController.Instance.DoNavigateByCustom(ENavigate.BDComp, 1, modelRole.UI_RoleData.roleId);
	}

	private void OnRoleSkinClick()
	{
		RoleSelectData param = new RoleSelectData(m_roleId, modelRole.UI_RoleData.sortType, modelRole.UI_RoleData.sortOrder, modelRole.UI_RoleData.filter, EUIRoleOpenWindowType.RoleSkin);
		MonoSingleton<UIViewManager>.Instance.OpenScreen("RoleDetailsWindowController", param);
	}

	private void OnWeaponSkinClick()
	{
		RoleSelectData param = new RoleSelectData(m_roleId, modelRole.UI_RoleData.sortType, modelRole.UI_RoleData.sortOrder, modelRole.UI_RoleData.filter, EUIRoleOpenWindowType.RoleWeapon);
		MonoSingleton<UIViewManager>.Instance.OpenScreen("RoleDetailsWindowController", param);
	}

	private void OnDecoClick()
	{
	}

	private void OnAttrExpandClick(bool isOn)
	{
		UIUtils.SetActive(monoData.scrollAttr.gameObject, isOn);
	}

	private void OnRewardClick()
	{
		(bool, int) nextGradeRewardStatus = modelRole.GetNextGradeRewardStatus(modelRole.UI_RoleData.roleId);
		if (nextGradeRewardStatus.Item1)
		{
			List<int> list = new List<int>();
			list.Add(nextGradeRewardStatus.Item2);
			modelRole.On_CS_GetGrageReward(modelRole.UI_RoleData.roleId, list);
		}
	}

	private void OnSendTroopClick()
	{
		ModelTroop model = ModelFacade4All.GetModel<ModelTroop>();
		if (model.CanEditTeam())
		{
			model.On_CS_ReplaceTroop(0, 0, modelRole.UI_RoleData.roleId);
		}
	}

	private void InitData()
	{
		modelRole = ModelFacade4All.GetModel<ModelRole>();
		modelItem = ModelFacade4All.GetModel<ModelItem>();
		m_maxAttrDic = modelRole.GetMaxAttrDicFromRoles();
		m_TweenFromStart = 0;
		_attrDoTweenDic = CollectionPool<Dictionary<int, TweenerCore<float, float, FloatOptions>>, KeyValuePair<int, TweenerCore<float, float, FloatOptions>>>.Get();
	}

	private void InitGO()
	{
		UIUtils.SetActive(monoData.scrollAttr.gameObject, flag: false);
	}

	private void InitListeners()
	{
		Signals.Get<RoleGradeUpSignal>().AddListener(OnRoleGradeUp);
		Signals.Get<RoleTrialExpiredSignal>().AddListener(OnRoleExpired);
		Signals.Get<RoleSelectRoleChanged>().AddListener(OnRoleSelectChanged);
		Signals.Get<SkillDescInfoSignal>().AddListener(OnSkillClicked);
		Signals.Get<RoleGetUpgradeRewardSignal>().AddListener(OnUpgradeRewardUpdate);
		Signals.Get<RefreshLobbyTroopMemberSignal>().AddListener(OnTroopDataChanged);
		Signals.Get<RoleUITransparentChanged>().AddListener(SetCanvasGroup);
		Signals.Get<RoleDetailsFunctionClose>().AddListener(OnRoleDetailsFuncClose);
	}

	private void InitCamera()
	{
		FormationCamera roleDetailCameraData = TbFormationCamera.Instance.GetRoleDetailCameraData();
		RoleDetailsGoController.Instance.SetCameraPos(roleDetailCameraData, 0f);
		FormationCamera roleDetailCameraScaleEndData = TbFormationCamera.Instance.GetRoleDetailCameraScaleEndData();
		RoleDetailsGoController.Instance.SetCameraScale(isOpen: true, roleDetailCameraData, roleDetailCameraScaleEndData);
		FormationCamera roleDetaiAvatarlData = TbFormationCamera.Instance.GetRoleDetaiAvatarlData();
		RoleDetailsGoController.Instance.UpdateRolePos(roleDetaiAvatarlData);
	}

	private void ClearListeners()
	{
		Signals.Get<RoleGradeUpSignal>().RemoveListener(OnRoleGradeUp);
		Signals.Get<RoleTrialExpiredSignal>().RemoveListener(OnRoleExpired);
		Signals.Get<RoleSelectRoleChanged>().RemoveListener(OnRoleSelectChanged);
		Signals.Get<SkillDescInfoSignal>().RemoveListener(OnSkillClicked);
		Signals.Get<RoleGetUpgradeRewardSignal>().RemoveListener(OnUpgradeRewardUpdate);
		Signals.Get<RefreshLobbyTroopMemberSignal>().RemoveListener(OnTroopDataChanged);
		Signals.Get<RoleUITransparentChanged>().RemoveListener(SetCanvasGroup);
		Signals.Get<RoleDetailsFunctionClose>().RemoveListener(OnRoleDetailsFuncClose);
	}

	private void OnRoleDetailsFuncClose(int index)
	{
		if (index == 0)
		{
			m_roleId = 0;
		}
	}

	private void ClearData()
	{
		DestroyTrialTimer();
		if (m_maxAttrDic != null)
		{
			CollectionPool<Dictionary<int, int>, KeyValuePair<int, int>>.Release(m_maxAttrDic);
			m_maxAttrDic = null;
		}
		if (_attrDoTweenDic != null)
		{
			foreach (KeyValuePair<int, TweenerCore<float, float, FloatOptions>> item in _attrDoTweenDic)
			{
				item.Value.Kill();
			}
			CollectionPool<Dictionary<int, TweenerCore<float, float, FloatOptions>>, KeyValuePair<int, TweenerCore<float, float, FloatOptions>>>.Release(_attrDoTweenDic);
			_attrDoTweenDic = null;
		}
		modelRole.UI_RoleData.ClearFilterSortData();
	}

	private void OnRoleExpired(RoleExpiredData roleExpiredData)
	{
		if (roleExpiredData.weaponSkinId == 0 && roleExpiredData.skinId == 0 && m_roleId == roleExpiredData.roleId)
		{
			RefreshRoleInfo(m_roleId);
		}
		if (m_roleId == roleExpiredData.roleId)
		{
			RoleDetailsGoController.Instance.ChangeRoleSkin(m_roleId);
			if (roleExpiredData.weaponSkinId != 0)
			{
				RefreshWeaponSkinEntrance(m_roleId);
			}
			if (roleExpiredData.skinId != 0)
			{
				RefreshRoleSkinEntrance(m_roleId);
			}
		}
	}

	private void OnRoleSelectChanged(int roleId)
	{
		RoleDetailsGoController.Instance.ChangeRoleSkin(roleId);
		SetRoleId(roleId);
		RefreshRoleInfo(m_roleId);
	}

	private void OnSkillClicked(SkillItemInfo skillInfo)
	{
		UIUtils.SetActive(monoData.scrollAttr.gameObject, flag: false);
		monoData.toggleAttrExpand.SetIsOnWithoutNotify(isOn: false);
	}

	private void OnUpgradeRewardUpdate(int roleId)
	{
		if (roleId == m_roleId)
		{
			RefreshRewardInfo(roleId);
		}
	}

	private void OnTroopDataChanged()
	{
		RefreshTroopBtn(modelRole.UI_RoleData.roleId);
	}

	private void RefreshRoleInfo(int roleId)
	{
		if (roleId == 0)
		{
			return;
		}
		SetRoleId(roleId);
		RoleBaseConfig roleBaseConfig = PbConfigManager.GetTables().TbRoleBase.Get(roleId);
		RoleType roleType = PbConfigManager.GetTables().TbRoleType.Get(roleBaseConfig.CareerName);
		PbConfigManager.GetTables().TbWeaponBase.Get(roleBaseConfig.InitEquip.get_Item(0));
		if (roleBaseConfig.RoleTag.Count > 0)
		{
			string text = "";
			for (int i = 0; i < roleBaseConfig.RoleTag.Count; i++)
			{
				LocalizationManager.Instance.TryGetLanguage((ulong)roleBaseConfig.RoleTag.get_Item(i), out var value);
				text += value;
				if (i != roleBaseConfig.RoleTag.Count - 1)
				{
					text += "/";
				}
			}
		}
		bool flag = modelRole.TryGetRole(roleId, out var role);
		if (flag && role.isNew)
		{
			modelRole.On_CS_LookUserRole(roleId);
		}
		monoData.txtRoleName.SetText((ulong)roleBaseConfig.Name.Value);
		UIUtils.SetImageAsync(roleType.TypeIcon, monoData.imgIcon);
		monoData.txtWeaponType.SetText((uint)roleType.Type);
		string text2 = (flag ? IntToStringCache.ToStringCached(role.grade) : "0");
		RoleGrade roleGrade = (from cfg in PbConfigManager.GetTables().TbRoleGrade.DataList
			where cfg.RoleId == roleId
			orderby cfg.Grade descending
			select cfg).FirstOrDefault();
		string text3 = ((roleGrade == null) ? "0" : IntToStringCache.ToStringCached(roleGrade.Grade));
		monoData.txtLv.SetText(text2 + "<color=#b1b1b1>/" + text3 + "</color>");
		UIUtils.SetActive(monoData.btnCheck.gameObject, (flag ? role.grade : 0) < (roleGrade?.Grade ?? 0));
		RefreshLvUpBtn(roleId);
		RefreshRoleSubInfo(roleId);
		monoData.imgBdRedPoint.gameObject.GetComponent<RedDotItem>()?.BindRedDot("MAIN_BDCOMPENDIUM/ROLE_MUL", m_roleId);
	}

	private void OnRoleGradeUp(RoleGradeData roleGradeData)
	{
		if (PbConfigManager.GetTables().TbRoleGrade.Get(m_roleId, roleGradeData.afterGrade) != null)
		{
			modelRole.ShowRoleLvUpSuccessWindow(roleGradeData);
		}
	}

	private void SetRoleId(int roleId)
	{
		m_roleId = roleId;
	}

	private void RefreshLvUpBtn(int roleId)
	{
		DestroyTrialTimer();
		PbConfigManager.GetTables().TbRoleBase.Get(roleId);
		(ERoleUpgradeStatus, List<RoleUpgradeItem>) roleGradeStatus = modelRole.GetRoleGradeStatus(roleId);
		monoData.contentGoToObtain.gameObject.SetActive(roleGradeStatus.Item1 == ERoleUpgradeStatus.RoleLocked || roleGradeStatus.Item1 == ERoleUpgradeStatus.InTrial);
		monoData.contentPromoteGrade.gameObject.SetActive(roleGradeStatus.Item1 == ERoleUpgradeStatus.Available || roleGradeStatus.Item1 == ERoleUpgradeStatus.ItemLack);
		monoData.transFullGrade.gameObject.SetActive(roleGradeStatus.Item1 == ERoleUpgradeStatus.Max);
		monoData.transCondition.gameObject.SetActive(roleGradeStatus.Item1 == ERoleUpgradeStatus.CondLocked);
		monoData.goComFrmRedDotItem.gameObject.SetActive(roleGradeStatus.Item1 == ERoleUpgradeStatus.Available);
		modelRole.TryGetRole(roleId, out var _);
		if (roleGradeStatus.Item1 == ERoleUpgradeStatus.RoleLocked)
		{
			UIUtils.SetActive(monoData.goObtainWay, flag: false);
			monoData.txtEnterObtain.SetTBText(190);
			UIUtils.SetActive(monoData.goObtainImg, flag: false);
		}
		else if (roleGradeStatus.Item1 == ERoleUpgradeStatus.Available || roleGradeStatus.Item1 == ERoleUpgradeStatus.ItemLack)
		{
			monoData.txtEnterGrade.SetTBText(189);
		}
		else if (roleGradeStatus.Item1 == ERoleUpgradeStatus.Max)
		{
			monoData.txtFull.SetTBText(191);
		}
		else if (roleGradeStatus.Item1 == ERoleUpgradeStatus.CondLocked)
		{
			foreach (RoleUpgradeItem item in roleGradeStatus.Item2)
			{
				int cond = item.cond;
				Condition condition = PbConfigManager.GetTables().TbCondition.Get(cond);
				LocalizationManager.Instance.TryGetLanguage((ulong)condition.Explain, out var value);
				value = string.Format(value, item.targetParam[0]);
				monoData.txtCondition.SetText(value);
			}
		}
		else if (roleGradeStatus.Item1 == ERoleUpgradeStatus.InTrial)
		{
			UIUtils.SetActive(monoData.goObtainImg, flag: true);
			monoData.txtEnterObtain.SetTBText(555);
			_trialTimer = MonoSingleton<TimerManager>.Instance.AddTimer(RefreshTrialTime, 0f, -1, 0.2f);
		}
		if (roleGradeStatus.Item1 != ERoleUpgradeStatus.RoleLocked && roleGradeStatus.Item1 != ERoleUpgradeStatus.InTrial)
		{
			RefreshRewardInfo(roleId);
		}
		else
		{
			UIUtils.SetActive(monoData.btnRewardInfo.gameObject, flag: false);
		}
	}

	private void RefreshRewardInfo(int roleId)
	{
		var (flag, num) = modelRole.GetNextGradeRewardStatus(roleId);
		if (num == -1)
		{
			UIUtils.SetActive(monoData.btnRewardInfo.gameObject, flag: false);
			return;
		}
		RoleGrade roleGrade = PbConfigManager.GetTables().TbRoleGrade.Get(roleId, num);
		UIUtils.SetActive(monoData.btnRewardInfo.gameObject, roleGrade != null);
		if (roleGrade == null)
		{
			return;
		}
		LocalizationManager.Instance.TryGetLanguage(5073uL, out var value);
		monoData.txtRewardContent.SetText(string.Format(value, num));
		int num2 = 0;
		int num3 = 0;
		using (Dictionary<int, int>.Enumerator enumerator = roleGrade.GradeReward.GetEnumerator())
		{
			if (enumerator.MoveNext())
			{
				KeyValuePair<int, int> current = enumerator.Current;
				num2 = current.Key;
				num3 = current.Value;
			}
		}
		PbConfigManager.GetTables().TbItemsBase.Get(num2);
		ComItem component = monoData.goComItem.GetComponent<ComItem>();
		component.ShowItemView(num2, num3);
		component.SetState(flag ? ComItem.ItemState.CanReceive : ComItem.ItemState.Normal);
	}

	private void RefreshRoleSubInfo(int roleId)
	{
		RefreshTagList(roleId);
		RefreshSkill(roleId);
		RefreshRoleAttr(roleId);
		RefreshFunctions(roleId);
		RefreshTroopBtn(roleId);
		m_TweenFromStart = 1;
	}

	private void RefreshTagList(int roleId)
	{
		monoData.listRoleTag.Clear();
		RoleBaseConfig roleBaseConfig = PbConfigManager.GetTables().TbRoleBase.Get(m_roleId);
		if (roleBaseConfig == null || roleBaseConfig.RoleTag.Count <= 0)
		{
			return;
		}
		for (int i = 0; i < roleBaseConfig.RoleTag.Count; i++)
		{
			UITextMeshPro uITextMeshPro = monoData.listRoleTag.AddListItem().transform.GetChild(1)?.GetComponent<UITextMeshPro>();
			if (uITextMeshPro != null)
			{
				uITextMeshPro.SetText((ulong)roleBaseConfig.RoleTag.get_Item(i));
			}
		}
	}

	private void RefreshSkill(int roleId)
	{
		bool owend = modelRole.TryGetRole(roleId, out var _);
		RoleBaseConfig roleBaseConfig = PbConfigManager.GetTables().TbRoleBase.Get(roleId);
		monoData.listSkillIcon.IdleAll();
		if (roleBaseConfig.DefaultAbility.Count > 0)
		{
			GameObject skillGO = monoData.listSkillIcon.AddListItem();
			int roleMainSkillLevel = modelRole.GetRoleMainSkillLevel(roleId);
			CreateSkillIcon(roleBaseConfig.DefaultAbility.get_Item(0), roleMainSkillLevel, skillGO, owend, isDefault: true);
		}
		if (roleBaseConfig.ShowAbility != 0)
		{
			GameObject skillGO2 = monoData.listSkillIcon.AddListItem();
			CreateSkillIcon(roleBaseConfig.ShowAbility, 1, skillGO2, owend);
		}
	}

	private void CreateSkillIcon(int skillId, int skillLevel, GameObject skillGO, bool owend, bool isDefault = false)
	{
		BaseSkillView component = skillGO.GetComponent<BaseSkillView>();
		SkillItemInfo skillItemInfo = new SkillItemInfo();
		skillItemInfo.isLock = skillLevel <= 0;
		int level = ((skillLevel <= 0) ? 1 : skillLevel);
		skillItemInfo.skillItemBase = PbConfigManager.GetTables().TbAbilityInformation.Get(skillId, level);
		if (skillItemInfo.skillItemBase == null)
		{
			monoData.listSkillIcon.Clear();
		}
		else if (skillGO != null && component != null)
		{
			component.ShowItemView(skillItemInfo, owend, bHistory: true, bLock: false, isDefault);
		}
	}

	private void RefreshRoleAttr(int roleId)
	{
		if (attrList == null)
		{
			attrList = CollectionPool<List<KeyValuePair<int, int>>, KeyValuePair<int, int>>.Get();
		}
		attrList.Clear();
		int grade = (modelRole.TryGetRole(m_roleId, out var role) ? role.grade : 0);
		Dictionary<int, int> dic = CollectionPool<Dictionary<int, int>, KeyValuePair<int, int>>.Get();
		UIUtils.GetRoleGradeAttributeDic(m_roleId, grade, ref dic);
		Dictionary<int, int> dic2 = CollectionPool<Dictionary<int, int>, KeyValuePair<int, int>>.Get();
		RoleBaseConfig roleBaseConfig = PbConfigManager.GetTables().TbRoleBase.Get(m_roleId);
		PbConfigManager.GetTables().TbWeaponBase.Get(roleBaseConfig.InitEquip.get_Item(0));
		UIUtils.GetWeaponAttrWithGrad(m_roleId, grade, ref dic2);
		foreach (KeyValuePair<int, int> item in dic)
		{
			attrList.Add(new KeyValuePair<int, int>(item.Key, item.Value));
		}
		foreach (KeyValuePair<int, int> item2 in dic2)
		{
			attrList.Add(new KeyValuePair<int, int>(item2.Key, item2.Value));
		}
		monoData.scrollAttr.SetUpdateFunc(UpdateAttrElse);
		if (attrList.Count >= 7)
		{
			monoData.scrollAttr.UpdateScrollView(attrList.GetRange(3, 4));
		}
		monoData.scrollAttrShort.SetUpdateFunc(UpdateAttrShort);
		if (attrList.Count >= 3)
		{
			monoData.scrollAttrShort.UpdateScrollView(attrList.GetRange(0, 3));
		}
		CollectionPool<Dictionary<int, int>, KeyValuePair<int, int>>.Release(dic2);
	}

	private void UpdateAttr(KeyValuePair<int, int> attr, AUILoopCell cell)
	{
		MonoRoleDetailsAttr comp = cell?.GetComponent<MonoRoleDetailsAttr>();
		if (comp == null)
		{
			return;
		}
		cfg.common.Attribute attribute = PbConfigManager.GetTables().TbAttribute.Get(attr.Key);
		UIUtils.SetImageAsync(attribute.Icon, comp.imgAttriIcon, small: true);
		if (m_roleId == 2001004001 && attr.Key == 1005)
		{
			comp.txtAttribute.SetText("∞");
		}
		else
		{
			comp.txtAttribute.SetText(attribute.GetTbAttrUIText(attr.Value));
		}
		comp.txtAttributeName.SetText((uint)attribute.Alias);
		if (m_maxAttrDic.ContainsKey(attr.Key))
		{
			float num = 0f;
			if (m_roleId == 2001004001 && attr.Key == 1005)
			{
				num = 1f;
			}
			else
			{
				num = ((m_roleId != 2001004001 || attr.Key != 1009) ? CalculateAttrSliderValue(attr.Value, m_maxAttrDic.get_Item(attr.Key), attr.Key) : 0f);
			}
			if (_attrDoTweenDic.ContainsKey(attr.Key))
			{
				_attrDoTweenDic.get_Item(attr.Key).Kill();
				_attrDoTweenDic.set_Item(attr.Key, (TweenerCore<float, float, FloatOptions>)null);
			}
			if (m_TweenFromStart == 0)
			{
				comp.sliderAttr.value = 0f;
			}
			_attrDoTweenDic.set_Item(attr.Key, DOTween.To(() => comp.sliderAttr.value, (float value) =>
			{
				comp.sliderAttr.value = value;
			}, num, (m_TweenFromStart == 2) ? 0f : 0.5f).SetEase(Ease.InOutSine));
		}
	}

	private void UpdateAttrShort(int index, AUILoopCell cell)
	{
		KeyValuePair<int, int> attr = attrList.get_Item(index);
		UpdateAttr(attr, cell);
	}

	private void UpdateAttrElse(int index, AUILoopCell cell)
	{
		KeyValuePair<int, int> attr = attrList.get_Item(index + 3);
		UpdateAttr(attr, cell);
	}

	private float CalculateAttrSliderValue(int curAttr, int maxAttr, int attrKey)
	{
		if (attrKey == 1009)
		{
			return 1f - (float)System.Math.Log((double)((float)curAttr / (float)maxAttr) * 1.6 + 1.0);
		}
		return (float)System.Math.Log((double)((float)curAttr / (float)maxAttr) * 1.6 + 1.0);
	}

	private void RefreshTrialTime()
	{
		if (modelRole.TryGetRole(m_roleId, out var role) && role.IsInTrial())
		{
			UIUtils.SetActive(monoData.goObtainWay, flag: true);
			monoData.txtMeans.SetText(UIUtils.GetLanguageText(553) + role.GetTrialTime());
		}
		else
		{
			DestroyTrialTimer();
		}
	}

	private void DestroyTrialTimer()
	{
		if (_trialTimer != 0)
		{
			MonoSingleton<TimerManager>.Instance.RemoveTimer(_trialTimer);
			_trialTimer = 0u;
		}
	}

	private void RefreshFunctions(int roleId)
	{
		RefreshDecosEntrance(roleId);
		RefreshWeaponSkinEntrance(roleId);
		RefreshRoleSkinEntrance(roleId);
	}

	private void RefreshTroopBtn(int roleId)
	{
		bool flag = ModelFacade4All.GetModel<ModelTroop>().IsRoleInTroop(roleId);
		bool flag2 = modelRole.TryGetRole(roleId, out var _);
		UIUtils.SetActive(monoData.goIsTroop, flag2 & flag);
		UIUtils.SetActive(monoData.btnSendTroop.gameObject, flag2 && !flag);
	}

	private void RefreshDecosEntrance(int roleId)
	{
		monoData.listDeco.Clear();
		TbAvatarDecoration tbAvatarDecoration = PbConfigManager.GetTables().TbAvatarDecoration;
		for (int i = 0; i < 3; i++)
		{
			GameObject gameObject = monoData.listDeco.AddListItem();
			int partId = -1;
			switch (i)
			{
			case 0:
				partId = 1;
				break;
			case 1:
				partId = 2;
				break;
			case 2:
				partId = 3;
				break;
			}
			int aDWearId = modelRole.GetADWearId(roleId, partId);
			UIButton component = gameObject.GetComponent<UIButton>();
			Transform child = gameObject.transform.GetChild(0).GetChild(0);
			Image component2 = gameObject.transform.GetChild(0).GetChild(1).GetComponent<Image>();
			RedDotItem component3 = gameObject.transform.GetChild(0).GetChild(2).GetComponent<RedDotItem>();
			component.onClick.RemoveAllListeners();
			component.onClick.AddListener(() =>
			{
				RoleSelectData param = new RoleSelectData(m_roleId, modelRole.UI_RoleData.sortType, modelRole.UI_RoleData.sortOrder, modelRole.UI_RoleData.filter, EUIRoleOpenWindowType.RoleDeco);
				modelRole.UI_RoleData.partId = partId;
				MonoSingleton<UIViewManager>.Instance.OpenScreen("RoleDetailsWindowController", param);
			});
			component3.BindRedDot("MAIN_ROLE/DECORATION/AVATARDECORATION/MUL_AVADECOR", partId);
			bool flag = aDWearId != 0;
			UIUtils.SetActive(child.gameObject, !flag);
			UIUtils.SetActive(component2.gameObject, flag);
			if (flag)
			{
				int num = 0;
				if (aDWearId == 0)
				{
					num = 0;
				}
				else
				{
					AvatarDecoration avatarDecoration = tbAvatarDecoration.Get(aDWearId);
					num = ((avatarDecoration != null && avatarDecoration.ListIcon != 0) ? avatarDecoration.ListIcon : 0);
				}
				if (num != 0)
				{
					UIUtils.SetImageAsync(num, component2);
				}
			}
		}
	}

	private void RefreshWeaponSkinEntrance(int roleId)
	{
		RoleBaseConfig roleBaseConfig = PbConfigManager.GetTables().TbRoleBase.Get(roleId);
		UIUtils.SetImageAsync(PbConfigManager.GetTables().TbRoleType.Get(roleBaseConfig.CareerName).TypeIcon, monoData.imgWeaponSkinIcon);
		UIUtils.SetActive(monoData.imgRedWeaponSkin.gameObject, ModelFacade4All.GetModel<ModelSkin>().CheckWeaponSkinHasNew(roleId));
	}

	private void RefreshRoleSkinEntrance(int roleId)
	{
		RoleBaseConfig roleBaseConfig = PbConfigManager.GetTables().TbRoleBase.Get(roleId);
		UIUtils.SetImageAsync(PbConfigManager.GetTables().TbRoleAvatar.Get(roleBaseConfig.AvatarId).RoleCard, monoData.rawImgRoleSkinIcon);
		UIUtils.SetActive(monoData.imgRedRoleSkin.gameObject, ModelFacade4All.GetModel<ModelSkin>().CheckRoleSkinHasNew(roleId));
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoRoleDetailsListPanelController>();
		}
	}

	protected override void AddListeners()
	{
		monoData.btnPromoteGrade.onClick.AddListener(OnBtnPromoteGradeClick);
		monoData.btnWeaponIcon.onClick.AddListener(OnBtnWeaponClick);
		monoData.btnGoToObtain.onClick.AddListener(OnBtnGoToObtainClick);
		monoData.btnCheck.onClick.AddListener(OnBtnCheckClick);
		monoData.btnCard.onClick.AddListener(OnBtnCardClick);
		monoData.btnRoleSkin.onClick.AddListener(OnRoleSkinClick);
		monoData.btnWeaponSkin.onClick.AddListener(OnWeaponSkinClick);
		monoData.btnDeco.onClick.AddListener(OnDecoClick);
		monoData.toggleAttrExpand.onValueChanged.AddListener(OnAttrExpandClick);
		monoData.btnRewardInfo.onClick.AddListener(OnRewardClick);
		monoData.btnSendTroop.onClick.AddListener(OnSendTroopClick);
	}

	protected override void RemoveListeners()
	{
		monoData.btnPromoteGrade.onClick.RemoveListener(OnBtnPromoteGradeClick);
		monoData.btnWeaponIcon.onClick.RemoveListener(OnBtnWeaponClick);
		monoData.btnGoToObtain.onClick.RemoveListener(OnBtnGoToObtainClick);
		monoData.btnCheck.onClick.RemoveListener(OnBtnCheckClick);
		monoData.btnCard.onClick.RemoveListener(OnBtnCardClick);
		monoData.btnRoleSkin.onClick.RemoveListener(OnRoleSkinClick);
		monoData.btnWeaponSkin.onClick.RemoveListener(OnWeaponSkinClick);
		monoData.btnDeco.onClick.RemoveListener(OnDecoClick);
		monoData.toggleAttrExpand.onValueChanged.RemoveListener(OnAttrExpandClick);
		monoData.btnRewardInfo.onClick.RemoveListener(OnRewardClick);
		monoData.btnSendTroop.onClick.RemoveListener(OnSendTroopClick);
	}
}
