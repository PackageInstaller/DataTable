using System.Collections.Generic;
using System.Linq;
using CSnap.Core;
using CSnap.Gameplay;
using CSnap.Math;
using CSnap.UIFramework;
using Model;
using UnityEngine;
using UnityEngine.UI;
using cfg.common;

namespace CSnap.Client;

public class RoleDetailsMainWindowController : AWindowController
{
	private class AttrToggleInfo
	{
		public int id;

		public int attrValue;

		public bool isShowDesc;

		public AttrToggleInfo(int _id, bool _isShowDesc, int _value = 0)
		{
			id = _id;
			attrValue = _value;
			isShowDesc = _isShowDesc;
		}
	}

	[SerializeField]
	protected ComStorePriceItem comStorePriceItem;

	[SerializeField]
	private RoleGradeInfo _roleGradeInfo;

	public ComTitleBar _comTitleBar;

	private RoleDetailsScrollListItem _roleScrollListItem;

	private MonoRoleDetailsMainWindowController monoData;

	private ModelRole modelRole;

	private int m_roleId;

	private List<AttrToggleInfo> _tagToggleList;

	private List<AttrToggleInfo> _attrToggleList;

	private List<MonoRoleDetailsAttributeItem> _attrMonoList;

	private List<MonoRoleDetailsTagItem> _tagMonoList;

	public Animation _rootAnim;

	private uint _trialTimer;

	private const int _coreSuitNum = 3;

	private bool _coreSuitExpand;

	protected override void OnOpen()
	{
		modelRole = ModelFacade4All.GetModel<ModelRole>();
		_tagToggleList = CollectionPool<List<AttrToggleInfo>, AttrToggleInfo>.Get();
		_attrToggleList = CollectionPool<List<AttrToggleInfo>, AttrToggleInfo>.Get();
		_attrMonoList = CollectionPool<List<MonoRoleDetailsAttributeItem>, MonoRoleDetailsAttributeItem>.Get();
		_tagMonoList = CollectionPool<List<MonoRoleDetailsTagItem>, MonoRoleDetailsTagItem>.Get();
		_roleScrollListItem = monoData.transRoleDetailsScrollListItem.GetComponent<RoleDetailsScrollListItem>();
		_comTitleBar = monoData.transComTitleBar.GetComponent<ComTitleBar>();
		_comTitleBar.SetReturnCallBack(OnReturnBtnClick);
		_comTitleBar.SetFuncDesId(30);
		_comTitleBar.SetTitle(1);
		_comTitleBar.SetResourceBarId(1);
		Signals.Get<SceneLightChange>().Dispatch(eLightMode.RoleDetails);
		UIUtils.SetActive(monoData.btnTipsClose.gameObject, flag: false);
		SetCanvasGroup();
	}

	protected override void OnReset()
	{
		_roleScrollListItem.OnReset();
		Refresh(modelRole.UI_RoleData.roleId);
		InitCamera();
		OnRoleSelectChanged(modelRole.UI_RoleData.roleId);
		ChangeShowInfo(showRole: true);
		InitListeners();
	}

	protected override void OnClose()
	{
		DestroyTrialTimer();
		ClearListeners();
		ClearData();
	}

	private void InitListeners()
	{
		Signals.Get<RoleTrialExpiredSignal>().AddListener(OnRoleExpired);
		Signals.Get<RoleSelectRoleChanged>().AddListener(OnRoleSelectChanged);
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
		Signals.Get<RoleTrialExpiredSignal>().RemoveListener(OnRoleExpired);
		Signals.Get<RoleSelectRoleChanged>().RemoveListener(OnRoleSelectChanged);
		Signals.Get<RefreshLobbyTroopMemberSignal>().RemoveListener(OnTroopDataChanged);
		Signals.Get<RoleUITransparentChanged>().RemoveListener(SetCanvasGroup);
		Signals.Get<RoleDetailsFunctionClose>().RemoveListener(OnRoleDetailsFuncClose);
	}

	private void ClearData()
	{
		DestroyTrialTimer();
		CollectionPool<List<AttrToggleInfo>, AttrToggleInfo>.Release(_tagToggleList);
		CollectionPool<List<AttrToggleInfo>, AttrToggleInfo>.Release(_attrToggleList);
		CollectionPool<List<MonoRoleDetailsAttributeItem>, MonoRoleDetailsAttributeItem>.Release(_attrMonoList);
		CollectionPool<List<MonoRoleDetailsTagItem>, MonoRoleDetailsTagItem>.Release(_tagMonoList);
	}

	private void OnRoleDetailsFuncClose(int index)
	{
		if (index == 0)
		{
			m_roleId = 0;
		}
	}

	private void OnRoleExpired(RoleExpiredData roleExpiredData)
	{
		if (roleExpiredData.weaponSkinId == 0 && roleExpiredData.skinId == 0)
		{
			if (m_roleId == roleExpiredData.roleId)
			{
				RefreshRoleInfo(m_roleId);
			}
			_roleScrollListItem.RefreshRoleListUI(m_roleId, refreshRole: false);
		}
		if (m_roleId == roleExpiredData.roleId)
		{
			RoleDetailsGoController.Instance.ChangeRoleSkinWithoutSubpackage(m_roleId);
		}
	}

	private void OnRoleSelectChanged(int roleId)
	{
		_rootAnim?.Play();
		RoleDetailsGoController.Instance.ChangeRoleSkinWithoutSubpackage(roleId);
		SetRoleId(roleId);
		RefreshRoleInfo(roleId);
	}

	private void Refresh(int roleId)
	{
		_roleScrollListItem.Refresh(roleId);
	}

	private void OnTroopDataChanged()
	{
		RefreshTroopBtn(modelRole.UI_RoleData.roleId);
		monoData.goIsTroop.GetComponent<Animation>()?.Play("Ani_Role_Btn_RoleSkin_Btn_Troop_In");
		if (RoleDetailsGoController.Instance.GObjInfo != null && RoleDetailsGoController.Instance.GObjInfo.IsRoleLoaded())
		{
			RoleDetailsGoController.Instance.GObjInfo.role.PostVOByType(RoleVoiceType.TroopOut);
		}
	}

	private void ChangeShowInfo(bool showRole)
	{
		UIUtils.SetActive(monoData.goRoleDetail, showRole);
		UIUtils.SetActive(monoData.goAttrDetail, !showRole);
		monoData.toggleShowDetails.SetIsOnWithoutNotify(!showRole);
		ResetAttrDetail();
	}

	private void ResetAttrDetail()
	{
		for (int i = 0; i < _attrToggleList.Count; i++)
		{
			if (_attrMonoList.Count > i)
			{
				MonoRoleDetailsAttributeItem monoRoleDetailsAttributeItem = _attrMonoList.get_Item(i);
				if (monoRoleDetailsAttributeItem.toggleAttr.GetIsOn())
				{
					monoRoleDetailsAttributeItem.toggleAttr.SetIsOn(isOn: false);
				}
				UIUtils.SetActive(monoRoleDetailsAttributeItem.transRoleDetailsItem.gameObject, flag: false);
			}
		}
		for (int j = 0; j < _tagToggleList.Count; j++)
		{
			if (_tagMonoList.Count > j)
			{
				MonoRoleDetailsTagItem monoRoleDetailsTagItem = _tagMonoList.get_Item(j);
				if (monoRoleDetailsTagItem.toggleTag.GetIsOn())
				{
					monoRoleDetailsTagItem.toggleTag.SetIsOn(isOn: false);
				}
				UIUtils.SetActive(monoRoleDetailsTagItem.transRoleDetailsItem.gameObject, flag: false);
			}
		}
	}

	private void RefreshRoleInfo(int roleId)
	{
		if (roleId != 0)
		{
			SetRoleId(roleId);
			RefreshRoleDetail(roleId);
			RefreshAttrDetail(roleId);
			RefreshTagList(roleId);
			RefreshBDList(roleId);
			RefreshSkinCollectInfo(roleId);
			RefreshEntranceRed(roleId);
			RefreshLvUpBtn(roleId);
			RefreshTroopBtn(roleId);
			_roleGradeInfo.RefreshCurGradeInfo(roleId);
			UIUtils.SetActive(monoData.imgGradeRedPoint.gameObject, modelRole.IsStrategyUpgradeHasRed(roleId));
			monoData.imgCardRedPoint.gameObject.GetComponent<RedDotItem>()?.BindRedDot("MAIN_BDCOMPENDIUM/ROLE_MUL", m_roleId);
		}
	}

	private void RefreshRoleDetail(int roleId)
	{
		RoleBaseConfig roleBaseConfig = PbConfigManager.GetTables().TbRoleBase.Get(roleId);
		if (roleBaseConfig == null)
		{
			return;
		}
		RoleType roleType = PbConfigManager.GetTables().TbRoleType.Get(roleBaseConfig.CareerName);
		if (roleType != null && PbConfigManager.GetTables().TbWeaponBase.Get(roleBaseConfig.InitEquip.get_Item(0)) != null)
		{
			bool flag = modelRole.TryGetRole(roleId, out var role);
			monoData.txtRoleName.SetText((ulong)roleBaseConfig.Name.Value);
			UIUtils.SetImageAsync(roleType.TypeIcon, monoData.imgGunIcon);
			string value = "";
			LocalizationManager.Instance.TryGetLanguage((ulong)roleType.Type, out value);
			monoData.txtGunType.SetText(value);
			monoData.txtName.SetText((uint)roleType.Type);
			if (flag)
			{
				IntToStringCache.ToStringCached(role.grade);
			}
			RoleGrade roleGrade = (from cfg in PbConfigManager.GetTables().TbRoleGrade.DataList
				where cfg.RoleId == roleId
				orderby cfg.Grade descending
				select cfg).FirstOrDefault();
			if (roleGrade != null)
			{
				IntToStringCache.ToStringCached(roleGrade.Grade);
			}
			RefreshSkill(roleId);
		}
	}

	private void RefreshAttrDetail(int roleId)
	{
		RefreshRoleAttr(roleId);
	}

	private void SetRoleId(int roleId)
	{
		m_roleId = roleId;
	}

	private void RefreshLvUpBtn(int roleId)
	{
		DestroyTrialTimer();
		RoleBaseConfig roleBaseConfig = PbConfigManager.GetTables().TbRoleBase.Get(roleId);
		if (roleBaseConfig == null)
		{
			return;
		}
		(ERoleUpgradeStatus, List<RoleUpgradeItem>) roleGradeStatus = modelRole.GetRoleGradeStatus(roleId);
		monoData.contentGoToObtain.gameObject.SetActive(roleGradeStatus.Item1 == ERoleUpgradeStatus.RoleLocked || roleGradeStatus.Item1 == ERoleUpgradeStatus.InTrial);
		UIUtils.SetActive(monoData.transCondition.gameObject, roleGradeStatus.Item1 == ERoleUpgradeStatus.CondLocked);
		modelRole.TryGetRole(roleId, out var _);
		UIUtils.SetActive(monoData.goObtainWay, flag: false);
		if (roleGradeStatus.Item1 == ERoleUpgradeStatus.RoleLocked || roleGradeStatus.Item1 == ERoleUpgradeStatus.InTrial)
		{
			bool flag = roleBaseConfig.ProductId != 0;
			_ = roleBaseConfig.ObtainNavigate;
			UIUtils.SetActive(monoData.goProductPrice, flag);
			if (flag && comStorePriceItem != null)
			{
				comStorePriceItem.SetData(roleBaseConfig.ProductId, isShowDiscount: false, isForceShowPrice: true);
			}
			monoData.txtEnterObtain.SetTBText(190);
			LayoutRebuilder.ForceRebuildLayoutImmediate(monoData.contentGoToObtain.GetComponent<RectTransform>());
		}
		else if (roleGradeStatus.Item1 == ERoleUpgradeStatus.CondLocked)
		{
			foreach (RoleUpgradeItem item in roleGradeStatus.Item2)
			{
				int cond = item.cond;
				Condition condition = PbConfigManager.GetTables().TbCondition.Get(cond);
				LocalizationManager.Instance.TryGetLanguage((ulong)condition.Explain, out var value);
				value = string.Format(value, item.targetParam[0]);
			}
		}
		if (roleGradeStatus.Item1 == ERoleUpgradeStatus.InTrial)
		{
			UIUtils.SetActive(monoData.goObtainWay, flag: true);
			UIUtils.SetActive(monoData.goObtainImg, flag: true);
			monoData.txtEnterObtain.SetTBText(555);
			_trialTimer = MonoSingleton<TimerManager>.Instance.AddTimer(RefreshTrialTime, 0f, -1, 0.2f);
		}
	}

	private void RefreshTagList(int roleId)
	{
		monoData.listTagList.IdleAll();
		monoData.listTagDetailList.IdleAll();
		_tagMonoList.Clear();
		RoleBaseConfig roleBaseConfig = PbConfigManager.GetTables().TbRoleBase.Get(m_roleId);
		if (roleBaseConfig == null || roleBaseConfig.RoleTag.Count <= 0)
		{
			return;
		}
		int num = 0;
		foreach (int key in roleBaseConfig.RoleTag.Keys)
		{
			int titleId = key;
			int descId = roleBaseConfig.RoleTag.get_Item(key);
			RefreshTagItem(monoData.listTagList.AddListItem(), titleId);
			RefreshTagDetailItem(monoData.listTagDetailList.AddListItem(), titleId, num, descId);
			num++;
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

	private void RefreshTagDetailItem(GameObject detailItem, int titleId, int index, int descId = 0)
	{
		MonoRoleDetailsTagItem component = detailItem.GetComponent<MonoRoleDetailsTagItem>();
		_tagMonoList.Add(component);
		if (_tagToggleList.Count <= index)
		{
			_tagToggleList.Add(new AttrToggleInfo(index, _isShowDesc: false));
		}
		if (!(component == null))
		{
			component.txtTitle.SetTBText(titleId);
			if (descId != 0)
			{
				component.txtDesc.SetTBText(descId);
			}
			else
			{
				component.txtDesc.SetText("");
			}
			component.toggleTag.onValueChanged.RemoveAllListeners();
			int i = index;
			component.toggleTag.onValueChanged.AddListener((bool isOn) =>
			{
				OnTagToggleValueChanged(i, isOn);
			});
			component.toggleTag.SetIsOn(_tagToggleList.get_Item(index).isShowDesc);
			UIUtils.SetActive(component.transRoleDetailsItem.gameObject, _tagToggleList.get_Item(index).isShowDesc);
		}
	}

	private void OnTagToggleValueChanged(int index, bool isOn)
	{
		if (_tagMonoList.Count > index && _tagToggleList.Count > index)
		{
			_tagToggleList.get_Item(index).isShowDesc = isOn;
			UIUtils.SetActive(_tagMonoList.get_Item(index).transRoleDetailsItem.gameObject, isOn);
			LayoutRebuilder.ForceRebuildLayoutImmediate(monoData.transScrollContent.GetComponent<RectTransform>());
		}
	}

	private void RefreshSkill(int roleId)
	{
		modelRole.TryGetRole(roleId, out var _);
		RoleBaseConfig roleBaseConfig = PbConfigManager.GetTables().TbRoleBase.Get(roleId);
		if (roleBaseConfig.DefaultAbility.Count > 0)
		{
			UIUtils.SetActive(monoData.grpSkill.gameObject, flag: true);
			int roleMainSkillLevel = modelRole.GetRoleMainSkillLevel(roleId);
			int level = ((roleMainSkillLevel <= 0) ? 1 : roleMainSkillLevel);
			AbilityInformation abilityInformation = PbConfigManager.GetTables().TbAbilityInformation.Get(roleBaseConfig.DefaultAbility.get_Item(0), level);
			if (abilityInformation == null)
			{
				UIUtils.SetActive(monoData.grpSkill.gameObject, flag: false);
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
			monoData.txtSkillDesc.SetText(text);
			LayoutRebuilder.ForceRebuildLayoutImmediate(monoData.txtSkillTag.transform.parent.GetComponent<RectTransform>());
			roleMainSkillLevel = math.max(1, roleMainSkillLevel);
			monoData.txtSkillLv.SetText("Lv." + IntToStringCache.ToStringCached(roleMainSkillLevel));
		}
		else
		{
			UIUtils.SetActive(monoData.grpSkill.gameObject, flag: false);
		}
	}

	private void RefreshRoleAttr(int roleId)
	{
		int grade = (modelRole.TryGetRole(m_roleId, out var role) ? role.grade : 0);
		Dictionary<int, int> dic = CollectionPool<Dictionary<int, int>, KeyValuePair<int, int>>.Get();
		UIUtils.GetRoleGradeAttributeDic(m_roleId, grade, ref dic);
		Dictionary<int, int> dic2 = CollectionPool<Dictionary<int, int>, KeyValuePair<int, int>>.Get();
		RoleBaseConfig roleBaseConfig = PbConfigManager.GetTables().TbRoleBase.Get(m_roleId);
		PbConfigManager.GetTables().TbWeaponBase.Get(roleBaseConfig.InitEquip.get_Item(0));
		UIUtils.GetWeaponAttrWithGrad(m_roleId, grade, ref dic2);
		if (_attrToggleList.Count > 0)
		{
			for (int i = 0; i < _attrToggleList.Count; i++)
			{
				if (dic.ContainsKey(_attrToggleList.get_Item(i).id))
				{
					_attrToggleList.get_Item(i).attrValue = dic.get_Item(_attrToggleList.get_Item(i).id);
				}
				if (dic2.ContainsKey(_attrToggleList.get_Item(i).id))
				{
					_attrToggleList.get_Item(i).attrValue = dic2.get_Item(_attrToggleList.get_Item(i).id);
				}
			}
		}
		else
		{
			foreach (KeyValuePair<int, int> item in dic)
			{
				_attrToggleList.Add(new AttrToggleInfo(item.Key, _isShowDesc: false, item.Value));
			}
			foreach (KeyValuePair<int, int> item2 in dic2)
			{
				_attrToggleList.Add(new AttrToggleInfo(item2.Key, _isShowDesc: false, item2.Value));
			}
		}
		monoData.listAttrDetailList.IdleAll();
		_attrMonoList.Clear();
		for (int j = 0; j < _attrToggleList.Count; j++)
		{
			GameObject cell = monoData.listAttrDetailList.AddListItem();
			UpdateAttr(j, cell);
		}
		CollectionPool<Dictionary<int, int>, KeyValuePair<int, int>>.Release(dic2);
	}

	private void UpdateAttr(int index, GameObject cell)
	{
		AttrToggleInfo attrToggleInfo = _attrToggleList.get_Item(index);
		MonoRoleDetailsAttributeItem monoRoleDetailsAttributeItem = cell?.GetComponent<MonoRoleDetailsAttributeItem>();
		if (!(monoRoleDetailsAttributeItem == null))
		{
			_attrMonoList.Add(monoRoleDetailsAttributeItem);
			Attribute attribute = PbConfigManager.GetTables().TbAttribute.Get(attrToggleInfo.id);
			UIUtils.SetImageAsync(attribute.Icon, monoRoleDetailsAttributeItem.imgAttrIcon, small: true);
			if (m_roleId == 2001004001 && attrToggleInfo.id == 1005)
			{
				monoRoleDetailsAttributeItem.txtSkillLvBefore.SetText("∞");
			}
			else
			{
				monoRoleDetailsAttributeItem.txtSkillLvBefore.SetText(attribute.GetTbAttrUIText(attrToggleInfo.attrValue));
			}
			monoRoleDetailsAttributeItem.txtAttributeName.SetText((uint)attribute.Alias);
			monoRoleDetailsAttributeItem.txtDesc.SetTBText(attribute.Description);
			monoRoleDetailsAttributeItem.toggleAttr.onValueChanged.RemoveAllListeners();
			int i = index;
			monoRoleDetailsAttributeItem.toggleAttr.onValueChanged.AddListener((bool isOn) =>
			{
				OnAttrToggleValueChanged(i, isOn);
			});
			monoRoleDetailsAttributeItem.toggleAttr.SetIsOn(attrToggleInfo.isShowDesc);
		}
	}

	private void OnAttrToggleValueChanged(int index, bool isOn)
	{
		if (_attrToggleList.Count > index && _attrMonoList.Count > index)
		{
			_attrToggleList.get_Item(index).isShowDesc = isOn;
			UIUtils.SetActive(_attrMonoList.get_Item(index).transRoleDetailsItem.gameObject, isOn);
			LayoutRebuilder.ForceRebuildLayoutImmediate(monoData.transScrollContent.GetComponent<RectTransform>());
		}
	}

	private void RefreshTrialTime()
	{
		if (modelRole.TryGetRole(m_roleId, out var role) && role.IsInTrial())
		{
			UIUtils.SetActive(monoData.goObtainWay, flag: true);
			monoData.txtMeans.SetText(role.GetTrialTime() ?? "");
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

	private void RefreshTroopBtn(int roleId)
	{
		bool flag = ModelFacade4All.GetModel<ModelTroop>().IsRoleInTroop(roleId);
		bool flag2 = modelRole.TryGetRole(roleId, out var _);
		UIUtils.SetActive(monoData.goTroop, flag2);
		UIUtils.SetActive(monoData.goIsTroop, flag2 & flag);
		UIUtils.SetActive(monoData.btnSendTroop.gameObject, flag2 && !flag);
		monoData.goObtainWay.transform.parent = (flag ? monoData.goIsTroop.transform : monoData.transSendTroop.transform);
	}

	private void RefreshBDList(int roleId)
	{
		RoleBaseConfig roleBaseConfig = PbConfigManager.GetTables().TbRoleBase.Get(roleId);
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
			}
			else
			{
				UIUtils.SetActive(monoData.goFold, flag: false);
				UIUtils.SetActive(monoData.txtExpandNum.gameObject, flag: true);
				monoData.txtExpandNum.SetText("+" + IntToStringCache.ToStringCached(roleBaseConfig.BdSetRecommend.Count - 3));
			}
		}
		monoData.listCoreSuit.IdleAll();
		for (int i = 0; i < num; i++)
		{
			monoData.listCoreSuit.AddListItem().GetComponent<BDRoleInfoCoreSuitTagItem>().SetData(roleBaseConfig.BdSetRecommend.get_Item(i));
		}
		UIUtils.SetActive(monoData.goBDTitle, !_coreSuitExpand);
		UIUtils.SetActive(monoData.goBDBg, _coreSuitExpand);
		if (_coreSuitExpand)
		{
			LayoutRebuilder.ForceRebuildLayoutImmediate(monoData.listCoreSuit.RectTrans);
		}
	}

	private void RefreshSkinCollectInfo(int roleId)
	{
		monoData.txtItemName.SetTBText(290);
		ModelSkin model = ModelFacade4All.GetModel<ModelSkin>();
		Dictionary<int, List<int>> roleSkinCollectInfo = model.GetRoleSkinCollectInfo(roleId);
		Dictionary<int, List<int>> weaponSkinCollectInfo = model.GetWeaponSkinCollectInfo(roleId);
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		monoData.listSkinInfo.Clear();
		for (int num5 = 5; num5 > 0; num5--)
		{
			if (num5 != 2)
			{
				int num6 = 0;
				int num7 = 0;
				if (roleSkinCollectInfo.ContainsKey(num5))
				{
					num += roleSkinCollectInfo.get_Item(num5).get_Item(0);
					num2 += roleSkinCollectInfo.get_Item(num5).get_Item(1);
					num6 += roleSkinCollectInfo.get_Item(num5).get_Item(0);
					num7 += roleSkinCollectInfo.get_Item(num5).get_Item(1);
				}
				if (weaponSkinCollectInfo.ContainsKey(num5))
				{
					num3 += weaponSkinCollectInfo.get_Item(num5).get_Item(0);
					num4 += weaponSkinCollectInfo.get_Item(num5).get_Item(1);
					num6 += weaponSkinCollectInfo.get_Item(num5).get_Item(0);
					num7 += weaponSkinCollectInfo.get_Item(num5).get_Item(1);
				}
				GameObject gameObject = monoData.listSkinInfo.AddListItem();
				UITextMeshPro component = gameObject.transform.GetChild(0).GetComponent<UITextMeshPro>();
				UITextMeshPro component2 = gameObject.transform.GetChild(1).GetComponent<UITextMeshPro>();
				ulong qualityName = UIUtils.GetQualityName((EItemQuality)num5);
				component.SetTBText((int)qualityName);
				if (num7 == 0)
				{
					component2?.SetText("0%");
				}
				else
				{
					int value = num6 * 100 / num7;
					component2?.SetText(IntToStringCache.ToStringCached(value) + "%");
				}
			}
		}
		int num8 = num * 100 / num2;
		monoData.sliderRoleSkinSlider.Value = (float)num8 * 0.01f;
		monoData.txtRoleSkinPercent.SetText(IntToStringCache.ToStringCached(num8) + "%");
		int num9 = num3 * 100 / num4;
		monoData.sliderWeaponSkinSlider.Value = (float)num9 * 0.01f;
		monoData.txtWeaponSkinPercent.SetText(IntToStringCache.ToStringCached(num9) + "%");
	}

	private void RefreshEntranceRed(int roleId)
	{
		ModelSkin model = ModelFacade4All.GetModel<ModelSkin>();
		ModelAvatarDecoration model2 = ModelFacade4Lobby.GetModel<ModelAvatarDecoration>();
		bool flag = model.CheckRoleSkinHasNew(roleId) || model.CheckWeaponSkinHasNew(roleId) || model2.CheckIsNew() || model2.CheckTrailingIsNew();
		UIUtils.SetActive(monoData.imgEntranceRedPoint.gameObject, flag);
	}

	private void SetCanvasGroup()
	{
		Canvas component = _roleScrollListItem.GetComponent<Canvas>();
		Canvas component2 = gameObject.GetComponent<Canvas>();
		component.sortingLayerID = component2.sortingLayerID;
		component.sortingOrder = component2.sortingOrder + 1;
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
		RefreshBDList(m_roleId);
	}

	private void OnReturnBtnClick()
	{
		modelRole.UI_RoleData.Clear();
		CloseUI();
	}

	private void OnBtnGunViewClick()
	{
		modelRole.ShowWeaponTypeInfoWindow(m_roleId);
	}

	private void OnBtnCardClick()
	{
		NavigateController.Instance.DoNavigateByCustom(ENavigate.BDComp, 1, modelRole.UI_RoleData.roleId);
	}

	private void OnBtnSendTroopClick()
	{
		ModelFacade4All.GetModel<ModelTroop>().On_CS_ReplaceTroop(0, 0, modelRole.UI_RoleData.roleId);
	}

	private void OnBtnGoToObtainClick()
	{
		modelRole.GoToBuyRoleDirectly(m_roleId, monoData.btnGoToObtain.transform);
	}

	private void OnToggleShowDetailsClick(bool isOn)
	{
		ChangeShowInfo(!isOn);
	}

	private void OnBtnTipsCloseClick()
	{
		UIUtils.SetActive(monoData.btnTipsClose.gameObject, flag: false);
	}

	private void OnBtnEntranceClick()
	{
		modelRole.ShowRoleListWindow(m_roleId, 1, resetRoleData: false);
	}

	private void OnBtnSkinInfoClick()
	{
		UIUtils.SetActive(monoData.btnTipsClose.gameObject, flag: true);
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoRoleDetailsMainWindowController>();
		}
	}

	protected override void AddListeners()
	{
		monoData.btnGunView.onClick.AddListener(OnBtnGunViewClick);
		monoData.btnCard.onClick.AddListener(OnBtnCardClick);
		monoData.btnSendTroop.onClick.AddListener(OnBtnSendTroopClick);
		monoData.btnGoToObtain.onClick.AddListener(OnBtnGoToObtainClick);
		monoData.toggleShowDetails.onValueChanged.AddListener(OnToggleShowDetailsClick);
		monoData.btnShow.onClick.AddListener(OnBtnShowClick);
		monoData.btnTipsClose.onClick.AddListener(OnBtnTipsCloseClick);
		monoData.btnEntrance.onClick.AddListener(OnBtnEntranceClick);
		monoData.btnSkinInfo.onClick.AddListener(OnBtnSkinInfoClick);
	}

	protected override void RemoveListeners()
	{
		monoData.btnGunView.onClick.RemoveListener(OnBtnGunViewClick);
		monoData.btnCard.onClick.RemoveListener(OnBtnCardClick);
		monoData.btnSendTroop.onClick.RemoveListener(OnBtnSendTroopClick);
		monoData.btnGoToObtain.onClick.RemoveListener(OnBtnGoToObtainClick);
		monoData.toggleShowDetails.onValueChanged.RemoveListener(OnToggleShowDetailsClick);
		monoData.btnShow.onClick.RemoveListener(OnBtnShowClick);
		monoData.btnTipsClose.onClick.RemoveListener(OnBtnTipsCloseClick);
		monoData.btnEntrance.onClick.RemoveListener(OnBtnEntranceClick);
		monoData.btnSkinInfo.onClick.RemoveListener(OnBtnSkinInfoClick);
	}
}
