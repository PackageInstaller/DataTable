using System.Collections.Generic;
using CSnap.Core;
using Model;
using cfg.common;

namespace CSnap.Client;

public class BDCompModePanelController : BDCompPanelBase
{
	private enum BDCompModeFilter
	{
		Quality = 1,
		Type,
		Tag
	}

	private enum BDCompTypeFilter
	{
		Attack = 3,
		Defense,
		Command
	}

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

	private MonoBDCompModePanelController monoData;

	private ModelBDComp _modelBDComp;

	private List<CommonTabData> _tabInfo = new List<CommonTabData>();

	private List<int> _bdList = new List<int>();

	private int _selBdId;

	private int _selId;

	private const int BDRoleInfoNum = 4;

	private ComFilterController _comFilterData;

	protected override void OnOpen()
	{
		base.OnOpen();
		Signals.Get<ScreenLeftTabChangeSignal>().AddListener(OnScreenLeftTabChangeSignal);
		if (_modelBDComp == null)
		{
			_modelBDComp = ModelFacade4Lobby.GetModel<ModelBDComp>();
		}
		if (_comFilterData == null)
		{
			InitFilterData();
		}
		if (Data != null)
		{
			ResetFilterData();
			OpenBDCompData openBDCompData = (OpenBDCompData)Data;
			_selId = openBDCompData.param;
		}
		else
		{
			_selId = 0;
		}
		RefreshLeftTab();
	}

	protected override void OnClose()
	{
		base.OnOpen();
		Signals.Get<ScreenLeftTabChangeSignal>().RemoveListener(OnScreenLeftTabChangeSignal);
	}

	protected override void __RefreshUI(int arg1, int arg2)
	{
		_selId = arg2;
		RefreshLeftTab();
	}

	private void RefreshLeftTab()
	{
		_tabInfo.Clear();
		List<SkillPassiveSet> dataList = PbConfigManager.GetTables().TbSkillPassiveSet.DataList;
		int num = 0;
		for (int i = 0; i < dataList.Count; i++)
		{
			SkillPassiveSet skillPassiveSet = dataList.get_Item(i);
			_tabInfo.Add(new CommonTabData(skillPassiveSet.Id, (ulong)skillPassiveSet.Name.Value, skillPassiveSet.Icon));
			if (_selId == skillPassiveSet.Id)
			{
				num = i;
			}
		}
		monoData.scrollList.UpdateScrollView(_tabInfo, num);
		monoData.scrollList.SetSelectChangeCallback(OnClickTab);
		monoData.scrollList.SetScrollTo(num);
		OnClickTab(-1, num);
	}

	private void OnClickTab(int oldIndex, int newIndex)
	{
		if (newIndex >= 0)
		{
			_selId = _tabInfo.get_Item(newIndex).index;
			RefreshBDList();
			RefreshBDRoleInfo();
		}
	}

	private void RefreshBDList()
	{
		_bdList.Clear();
		SkillPassiveSet skillPassiveSet = PbConfigManager.GetTables().TbSkillPassiveSet.Get(_selId);
		UIUtils.SetActive(monoData.goSuitCore, skillPassiveSet.IsSet);
		AddFilterCell(skillPassiveSet.BdGroupList);
		_bdList = _comFilterData.GetFilterList();
		_bdList.Sort(_modelBDComp.BDCompShowSort);
		monoData.scrollDetails.Clear();
		if (_bdList.Count > 0)
		{
			monoData.scrollDetails.UpdateScrollView(_bdList, 0);
			monoData.scrollDetails.ScrollToBegin();
			monoData.scrollDetails.SetSelectChangeCallback(OnBDSelectChangeCallback);
			OnBDSelectChangeCallback(-1, 0);
		}
	}

	private void OnBDSelectChangeCallback(int oldIndex, int newIndex)
	{
		if (newIndex >= 0)
		{
			_selBdId = _bdList.get_Item(newIndex);
			RefreshBDDetail();
		}
	}

	private void RefreshBDDetail()
	{
		BDComDetailItem component = monoData.transSelectDetail.GetComponent<BDComDetailItem>();
		if (!(component == null))
		{
			component.SetData(_selBdId);
		}
	}

	private void RefreshBDRoleInfo()
	{
		List<int> roleIdByBDSetRecommend = _modelBDComp.GetRoleIdByBDSetRecommend(_selId);
		monoData.listRoleSuit.IdleAll();
		int num = ((roleIdByBDSetRecommend.Count < 4) ? roleIdByBDSetRecommend.Count : 4);
		for (int i = 0; i < num; i++)
		{
			MonoRoleSuitHeadItem component = monoData.listRoleSuit.AddListItem().GetComponent<MonoRoleSuitHeadItem>();
			RoleBaseConfig roleBaseConfig = PbConfigManager.GetTables().TbRoleBase.Get(roleIdByBDSetRecommend.get_Item(i));
			UIUtils.SetImageAsync(PbConfigManager.GetTables().TbRoleAvatar.Get(roleBaseConfig.AvatarId).SIcon, component.imgRole);
		}
	}

	private void InitFilterData()
	{
		_comFilterData = new ComFilterController();
		_comFilterData.AddFilterL1Data(1, Util.EnumValue(LanguageID.BDQuality));
		_comFilterData.AddFilterL1Data(2, Util.EnumValue(LanguageID.BDType));
		_comFilterData.AddFilterL2Data(5, 1, Util.EnumValue(LocalizationConst.LANGUAGE_ID_ITEM_QUALITY.Epic));
		_comFilterData.AddFilterL2Data(4, 1, Util.EnumValue(LocalizationConst.LANGUAGE_ID_ITEM_QUALITY.Legendary));
		_comFilterData.AddFilterL2Data(3, 1, Util.EnumValue(LocalizationConst.LANGUAGE_ID_ITEM_QUALITY.Rare));
		_comFilterData.AddFilterL2Data(2, 1, Util.EnumValue(LocalizationConst.LANGUAGE_ID_ITEM_QUALITY.Common));
		_comFilterData.AddFilterL2Data(3, 2, Util.EnumValue(LanguageID.Attack));
		_comFilterData.AddFilterL2Data(4, 2, Util.EnumValue(LanguageID.Defense));
		_comFilterData.AddFilterL2Data(5, 2, Util.EnumValue(LanguageID.Command));
	}

	private void AddFilterCell(List<int> list)
	{
		_comFilterData.ClearCell();
		for (int i = 0; i < list.Count; i++)
		{
			int num = list.get_Item(i);
			ComFilterCellData comFilterCellData = new ComFilterCellData(num);
			PassiveSkillGroup passiveSkillGroup = PbConfigManager.GetTables().TbPassiveSkillGroup.Get(num);
			if (passiveSkillGroup != null)
			{
				comFilterCellData.AddFilterProperty(1, passiveSkillGroup.GradeLevel);
				comFilterCellData.AddFilterProperty(2, passiveSkillGroup.MainTypeTag);
				_comFilterData.AddCell(comFilterCellData);
			}
		}
	}

	private void ResetFilterData()
	{
		_comFilterData.ResetFilter();
	}

	private void OnBtnSuitPlanClick()
	{
		MonoSingleton<UIViewManager>.Instance.OpenScreen("BDRoleInfoPopPanelController", new BDRoleInfoPopData(_selId));
	}

	private void OnBtnDetailClick()
	{
		MonoSingleton<UIViewManager>.Instance.OpenScreen("BDRoleInfoPopPanelController", new BDRoleInfoPopData(_selId));
	}

	private void OnBtnFilterClick()
	{
		ComFilterParamData comFilterParamData = new ComFilterParamData();
		comFilterParamData.Data = _comFilterData;
		comFilterParamData.FilterEndCallBack = RefreshBDList;
		MonoSingleton<UIViewManager>.Instance.OpenScreen("ComFilterPanelController", comFilterParamData);
	}

	private void OnScreenLeftTabChangeSignal(string screenId, int tabIndex)
	{
		if (screenId == ScreenId)
		{
			monoData.scrollList.SetSelect(tabIndex);
		}
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoBDCompModePanelController>();
		}
	}

	protected override void AddListeners()
	{
		monoData.btnDetail.onClick.AddListener(OnBtnDetailClick);
		monoData.btnSuitPlan.onClick.AddListener(OnBtnSuitPlanClick);
		monoData.btnFilter.onClick.AddListener(OnBtnFilterClick);
	}

	protected override void RemoveListeners()
	{
		monoData.btnDetail.onClick.RemoveListener(OnBtnDetailClick);
		monoData.btnSuitPlan.onClick.RemoveListener(OnBtnSuitPlanClick);
		monoData.btnFilter.onClick.RemoveListener(OnBtnFilterClick);
	}
}
