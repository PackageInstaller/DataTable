using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using MarchingBytes;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class HuanShouCrystalCiTiaoLibraryUIController : UIControllerBase
{
	public Action EventOnEvolve;

	private SBSectHuanShouCrystalTermGroupType m_group;

	private HuanShouCiTiaoLibraryUIType m_uiType;

	private ISBSectHuanShouCrystalInstance m_forCrystal;

	private ConfigDataSBSectHuanShouCrystalEvolutionInfo m_evolveCfg;

	private List<ConfigDataSBSectHuanShouCrystalTermInfo> m_removeList = new List<ConfigDataSBSectHuanShouCrystalTermInfo>();

	private List<ConfigDataSBSectHuanShouCrystalTermInfo> m_showCiTiaos = new List<ConfigDataSBSectHuanShouCrystalTermInfo>();

	[AutoBind(".", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_rootStateCtrl;

	[AutoBind("./TotalGroup/MiddleGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_middleGroupStateCtrl;

	[AutoBind("./TotalGroup/MiddleGroup/ButtonGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_btnGroupStateCtrl;

	[AutoBind("./BJImage", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_closeBtn;

	[AutoBind("./TotalGroup/MiddleGroup/ButtonGroup/Button", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_evolveBtn;

	[AutoBind("./TotalGroup/MiddleGroup/ButtonGroup/Remove", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_removeRoot;

	[AutoBind("./TotalGroup/MiddleGroup/ButtonGroup/Remove/Text02", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_removeTxt;

	[AutoBind("./TotalGroup/TitleGroup/Title/Text01", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_titleTip1;

	[AutoBind("./TotalGroup/MiddleGroup/ContentGroup/ItemsGroup/Items", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_basicTabBtn;

	[AutoBind("./TotalGroup/MiddleGroup/ContentGroup/ItemsGroup/Items01", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_betterTabBtn;

	[AutoBind("./TotalGroup/MiddleGroup/ContentGroup/ItemsGroup/Items02", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_advanceTabBtn;

	[AutoBind("./TotalGroup/MiddleGroup/ContentGroup/ItemsGroup/Items03", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_peakTabBtn;

	[AutoBind("./TotalGroup/MiddleGroup/ContentGroup/ItemsGroup/Items", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_basicTabBtnStateCtrl;

	[AutoBind("./TotalGroup/MiddleGroup/ContentGroup/ItemsGroup/Items01", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_betterTabBtnStateCtrl;

	[AutoBind("./TotalGroup/MiddleGroup/ContentGroup/ItemsGroup/Items02", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_advanceTabBtnStateCtrl;

	[AutoBind("./TotalGroup/MiddleGroup/ContentGroup/ItemsGroup/Items03", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_peakTabBtnStateCtrl;

	[AutoBind("./TotalGroup/MiddleGroup/ContentGroup/ItemsGroup/Items/RedMarkImage", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_basicTabRadPoint;

	[AutoBind("./TotalGroup/MiddleGroup/ContentGroup/ItemsGroup/Items01/RedMarkImage", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_betterTabRadPoint;

	[AutoBind("./TotalGroup/MiddleGroup/ContentGroup/ItemsGroup/Items02/RedMarkImage", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_advanceTabRadPoint;

	[AutoBind("./TotalGroup/MiddleGroup/ContentGroup/ItemsGroup/Items03/RedMarkImage", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_peakTabRadPoint;

	[AutoBind("./Prefabs", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_prefabs;

	[AutoBind("./TotalGroup/MiddleGroup/RankGroup/ScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public LoopVerticalScrollRect m_basicScrollView;

	[AutoBind("./TotalGroup/MiddleGroup/RankGroup/ScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public EasyObjectPool m_basicObjectPool;

	[AutoBind("./TotalGroup/MiddleGroup/PeakGroup/ScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public LoopVerticalScrollRect m_peakScrollView;

	[AutoBind("./TotalGroup/MiddleGroup/PeakGroup/ScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public EasyObjectPool m_peakObjectPool;

	public List<ConfigDataSBSectHuanShouCrystalTermInfo> removeList => m_removeList;

	public SBSectHuanShouCrystalTermGroupType currGroup => m_group;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		SetButtonClickListener("m_evolveBtn", OnEvolveBtnClick);
		SetButtonClickListener("m_basicTabBtn", OnBasicTabClick);
		SetButtonClickListener("m_betterTabBtn", OnBetterTabClick);
		SetButtonClickListener("m_advanceTabBtn", OnAdvanceTabClick);
		SetButtonClickListener("m_peakTabBtn", OnPeakTabClick);
		m_basicObjectPool.EventOnPoolObjectCreated += OnEventBasicItemCreate;
		m_basicObjectPool.CreatePools();
		m_peakObjectPool.EventOnPoolObjectCreated += OnEventPeakItemCreate;
		m_peakObjectPool.CreatePools();
		m_prefabs.SetActiveSafely(_1: false);
	}

	public override void Clear()
	{
		base.Clear();
	}

	public UIProcess CreateUIProcess(bool _1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_rootStateCtrl, _1 ? "Show" : "Close", false, true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, uIPlayingEffectInfo);
	}

	public void RefreshView(HuanShouCiTiaoLibraryUIType _1, SBSectHuanShouCrystalTermGroupType _1, long _1)
	{
		m_uiType = _1;
		m_group = _1;
		m_forCrystal = GameStaticVar.gamePlayer._0024Pde(_1);
		m_evolveCfg = HuanShouUtils.GetEvolveInfoCfg(m_forCrystal);
		m_removeList.Clear();
		UpdateShowCitiaos();
		RefreshUI(_1: true);
	}

	private void RefreshUI(bool _1)
	{
		RefreshTabs();
		RefreshListView(_1);
		RefreshBtnGroup();
	}

	private void RefreshTabs()
	{
		m_titleTip1.SetActiveSafely(m_uiType == HuanShouCiTiaoLibraryUIType.Optional);
		m_basicTabBtnStateCtrl.SetToUIStateExtra((m_group == SBSectHuanShouCrystalTermGroupType.SBSectHuanShouCrystalTermGroupType_Basic) ? "Select" : "Unselect", true);
		m_betterTabBtnStateCtrl.SetToUIStateExtra((m_group == SBSectHuanShouCrystalTermGroupType.SBSectHuanShouCrystalTermGroupType_Better) ? "Select" : "Unselect", true);
		m_advanceTabBtnStateCtrl.SetToUIStateExtra((m_group == SBSectHuanShouCrystalTermGroupType.SBSectHuanShouCrystalTermGroupType_Advanced) ? "Select" : "Unselect", true);
		m_peakTabBtnStateCtrl.SetToUIStateExtra((m_group == SBSectHuanShouCrystalTermGroupType.SBSectHuanShouCrystalTermGroupType_Top) ? "Select" : "Unselect", true);
		if (m_uiType == HuanShouCiTiaoLibraryUIType.Optional)
		{
			m_basicTabRadPoint.SetActiveSafely(GetRemoveCount(SBSectHuanShouCrystalTermGroupType.SBSectHuanShouCrystalTermGroupType_Basic) < GetNeedRemoveCount(SBSectHuanShouCrystalTermGroupType.SBSectHuanShouCrystalTermGroupType_Basic));
			m_betterTabRadPoint.SetActiveSafely(GetRemoveCount(SBSectHuanShouCrystalTermGroupType.SBSectHuanShouCrystalTermGroupType_Better) < GetNeedRemoveCount(SBSectHuanShouCrystalTermGroupType.SBSectHuanShouCrystalTermGroupType_Better));
			m_advanceTabRadPoint.SetActiveSafely(GetRemoveCount(SBSectHuanShouCrystalTermGroupType.SBSectHuanShouCrystalTermGroupType_Advanced) < GetNeedRemoveCount(SBSectHuanShouCrystalTermGroupType.SBSectHuanShouCrystalTermGroupType_Advanced));
			m_peakTabRadPoint.SetActiveSafely(GetRemoveCount(SBSectHuanShouCrystalTermGroupType.SBSectHuanShouCrystalTermGroupType_Top) < GetNeedRemoveCount(SBSectHuanShouCrystalTermGroupType.SBSectHuanShouCrystalTermGroupType_Top));
		}
		else
		{
			m_basicTabRadPoint.SetActiveSafely(_1: false);
			m_betterTabRadPoint.SetActiveSafely(_1: false);
			m_advanceTabRadPoint.SetActiveSafely(_1: false);
			m_peakTabRadPoint.SetActiveSafely(_1: false);
		}
	}

	private void RefreshListView(bool _1)
	{
		if (m_group == SBSectHuanShouCrystalTermGroupType.SBSectHuanShouCrystalTermGroupType_Top)
		{
			m_middleGroupStateCtrl.SetToUIStateExtra("Peak", true);
			m_peakScrollView.totalCount = m_showCiTiaos.Count;
			m_peakScrollView.RefillCells((!_1) ? m_peakScrollView.StartItemIndex : 0, _1);
		}
		else
		{
			m_middleGroupStateCtrl.SetToUIStateExtra("Basis", true);
			m_basicScrollView.totalCount = m_showCiTiaos.Count;
			m_basicScrollView.RefillCells((!_1) ? m_basicScrollView.StartItemIndex : 0, _1);
		}
	}

	private void RefreshBtnGroup()
	{
		if (m_uiType == HuanShouCiTiaoLibraryUIType.OnlyView)
		{
			m_btnGroupStateCtrl.SetActiveSafely(_1: false);
		}
		else if (m_uiType == HuanShouCiTiaoLibraryUIType.Optional)
		{
			int num = ((m_removeList != null) ? m_removeList.Count : 0);
			m_btnGroupStateCtrl.SetActiveSafely(_1: true);
			m_btnGroupStateCtrl.SetToUIStateExtra((num >= GetNeedRemoveTotalCount()) ? "Select" : "Unselect", true);
			int needRemoveCount = GetNeedRemoveCount(m_group);
			m_removeRoot.SetActiveSafely(needRemoveCount > 0);
			if (needRemoveCount > 0)
			{
				m_removeTxt.text = GetRemoveCount(m_group) + "/" + needRemoveCount;
			}
		}
	}

	private void OnEvolveBtnClick(UIControllerBase _1)
	{
		if (GetNeedRemoveTotalCount() <= m_removeList.Count && EventOnEvolve != null)
		{
			EventOnEvolve();
		}
	}

	private void OnBasicTabClick(UIControllerBase _1)
	{
		m_group = SBSectHuanShouCrystalTermGroupType.SBSectHuanShouCrystalTermGroupType_Basic;
		UpdateShowCitiaos();
		RefreshUI(_1: true);
	}

	private void OnBetterTabClick(UIControllerBase _1)
	{
		m_group = SBSectHuanShouCrystalTermGroupType.SBSectHuanShouCrystalTermGroupType_Better;
		UpdateShowCitiaos();
		RefreshUI(_1: true);
	}

	private void OnAdvanceTabClick(UIControllerBase _1)
	{
		m_group = SBSectHuanShouCrystalTermGroupType.SBSectHuanShouCrystalTermGroupType_Advanced;
		UpdateShowCitiaos();
		RefreshUI(_1: true);
	}

	private void OnPeakTabClick(UIControllerBase _1)
	{
		m_group = SBSectHuanShouCrystalTermGroupType.SBSectHuanShouCrystalTermGroupType_Top;
		UpdateShowCitiaos();
		RefreshUI(_1: true);
	}

	private void OnEventBasicItemCreate(string _1, GameObject _1)
	{
		HuanShouCrystalCiTiaoLibraryBasicItemUIController huanShouCrystalCiTiaoLibraryBasicItemUIController = GameObjectUtility.AddControllerToGameObject<HuanShouCrystalCiTiaoLibraryBasicItemUIController>(_1);
		huanShouCrystalCiTiaoLibraryBasicItemUIController.EventOnItemUpdate += OnBasicItemUpdate;
		huanShouCrystalCiTiaoLibraryBasicItemUIController.EventOnItemClick += OnBasicItemClick;
	}

	private void OnBasicItemUpdate(HuanShouCrystalCiTiaoLibraryBasicItemUIController _1)
	{
		if (!(_1 == null))
		{
			ConfigDataSBSectHuanShouCrystalTermInfo valueSafely = m_showCiTiaos.GetValueSafely(_1.ItemIndex);
			bool flag = valueSafely != null && m_removeList.Contains(valueSafely);
			bool flag2 = HasGot(valueSafely.ID);
			bool flag3 = HasDelete(valueSafely.ID);
			bool flag4 = GetNeedRemoveCount(m_group) > 0;
			ConfigDataSBSectHuanShouCrystalEvolutionCommonInfo commonConfByEvolveTimes = ConfigDataSBSectHuanShouCrystalEvolutionCommonInfo.GetCommonConfByEvolveTimes(m_forCrystal._0024hme() + 1);
			bool flag5 = false;
			if (commonConfByEvolveTimes != null)
			{
				flag5 = m_forCrystal._0024Jme().Count < commonConfByEvolveTimes.UnLockAbilityIndex;
			}
			_1.RefreshView(m_uiType, valueSafely, flag, flag2, flag3, flag4, flag5);
		}
	}

	private void OnBasicItemClick(HuanShouCrystalCiTiaoLibraryBasicItemUIController _1)
	{
		if (_1 == null || m_uiType != HuanShouCiTiaoLibraryUIType.Optional)
		{
			return;
		}
		ConfigDataSBSectHuanShouCrystalTermInfo valueSafely = m_showCiTiaos.GetValueSafely(_1.ItemIndex);
		if (valueSafely == null)
		{
			return;
		}
		ConfigDataSBSectHuanShouCrystalEvolutionCommonInfo commonConfByEvolveTimes = ConfigDataSBSectHuanShouCrystalEvolutionCommonInfo.GetCommonConfByEvolveTimes(m_forCrystal._0024hme() + 1);
		bool flag = false;
		if (commonConfByEvolveTimes != null)
		{
			flag = m_forCrystal._0024Jme().Count < commonConfByEvolveTimes.UnLockAbilityIndex;
		}
		if (!flag)
		{
			TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024nGb(StringTableId.StringTableId_SBSectMsg12));
			return;
		}
		if (m_removeList.Contains(valueSafely))
		{
			m_removeList.Remove(valueSafely);
		}
		else
		{
			if (GetRemoveCount(valueSafely.TermGroup) >= GetNeedRemoveCount(valueSafely.TermGroup) || HasDelete(valueSafely.ID))
			{
				if (GetNeedRemoveTotalCount() > m_removeList.Count)
				{
					TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024nGb(StringTableId.StringTableId_SBSectMsg12));
				}
				return;
			}
			m_removeList.Add(valueSafely);
		}
		RefreshUI(_1: false);
	}

	private void OnEventPeakItemCreate(string _1, GameObject _1)
	{
		HuanShouCrystalCiTiaoLibraryPeakItemUIController huanShouCrystalCiTiaoLibraryPeakItemUIController = GameObjectUtility.AddControllerToGameObject<HuanShouCrystalCiTiaoLibraryPeakItemUIController>(_1);
		huanShouCrystalCiTiaoLibraryPeakItemUIController.EventOnItemUpdate += OnPeakItemUpdate;
		huanShouCrystalCiTiaoLibraryPeakItemUIController.EventOnItemClick += OnPeakItemClick;
	}

	private void OnPeakItemUpdate(HuanShouCrystalCiTiaoLibraryPeakItemUIController _1)
	{
		if (!(_1 == null))
		{
			ConfigDataSBSectHuanShouCrystalTermInfo valueSafely = m_showCiTiaos.GetValueSafely(_1.ItemIndex);
			bool flag = valueSafely != null && m_removeList.Contains(valueSafely);
			bool flag2 = HasGot(valueSafely.ID);
			bool flag3 = HasDelete(valueSafely.ID);
			bool flag4 = GetNeedRemoveCount(m_group) > 0;
			ConfigDataSBSectHuanShouCrystalEvolutionCommonInfo commonConfByEvolveTimes = ConfigDataSBSectHuanShouCrystalEvolutionCommonInfo.GetCommonConfByEvolveTimes(m_forCrystal._0024hme() + 1);
			bool flag5 = false;
			if (commonConfByEvolveTimes != null)
			{
				flag5 = m_forCrystal._0024Jme().Count < commonConfByEvolveTimes.UnLockAbilityIndex;
			}
			_1.RefreshView(m_uiType, valueSafely, flag, flag2, flag3, flag4, flag5);
		}
	}

	private void OnPeakItemClick(HuanShouCrystalCiTiaoLibraryPeakItemUIController _1)
	{
		if (_1 == null || m_uiType != HuanShouCiTiaoLibraryUIType.Optional)
		{
			return;
		}
		ConfigDataSBSectHuanShouCrystalTermInfo valueSafely = m_showCiTiaos.GetValueSafely(_1.ItemIndex);
		if (valueSafely == null)
		{
			return;
		}
		ConfigDataSBSectHuanShouCrystalEvolutionCommonInfo commonConfByEvolveTimes = ConfigDataSBSectHuanShouCrystalEvolutionCommonInfo.GetCommonConfByEvolveTimes(m_forCrystal._0024hme() + 1);
		bool flag = false;
		if (commonConfByEvolveTimes != null)
		{
			flag = m_forCrystal._0024Jme().Count < commonConfByEvolveTimes.UnLockAbilityIndex;
		}
		if (!flag)
		{
			TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024nGb(StringTableId.StringTableId_SBSectMsg12));
			return;
		}
		if (m_removeList.Contains(valueSafely))
		{
			m_removeList.Remove(valueSafely);
		}
		else
		{
			if (GetRemoveCount(valueSafely.TermGroup) >= GetNeedRemoveCount(valueSafely.TermGroup) || HasDelete(valueSafely.ID))
			{
				if (GetNeedRemoveTotalCount() > m_removeList.Count)
				{
					TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024nGb(StringTableId.StringTableId_SBSectMsg12));
				}
				return;
			}
			m_removeList.Add(valueSafely);
		}
		RefreshUI(_1: false);
	}

	private void UpdateShowCitiaos()
	{
		SBSectHuanShouCrystalType sBSectHuanShouCrystalType = SBSectHuanShouCrystalType.SBSectHuanShouCrystalType_None;
		if (m_forCrystal != null && m_forCrystal._0024Fme() != null)
		{
			sBSectHuanShouCrystalType = m_forCrystal._0024Fme().Type;
		}
		m_showCiTiaos.Clear();
		foreach (KeyValuePair<int, ConfigDataSBSectHuanShouCrystalTermInfo> item in ConfigDataLoader.Instance.GetAllConfigDataSBSectHuanShouCrystalTermInfo())
		{
			if (item.Value.TermGroup == m_group && (sBSectHuanShouCrystalType == SBSectHuanShouCrystalType.SBSectHuanShouCrystalType_None || item.Value.SpecificCrystalType == sBSectHuanShouCrystalType))
			{
				m_showCiTiaos.Add(item.Value);
			}
		}
	}

	private int GetNeedRemoveTotalCount()
	{
		if (m_evolveCfg == null)
		{
			return 0;
		}
		ConfigDataSBSectHuanShouCrystalEvolutionCommonInfo commonConfByEvolveTimes = ConfigDataSBSectHuanShouCrystalEvolutionCommonInfo.GetCommonConfByEvolveTimes(m_forCrystal._0024hme() + 1);
		bool flag = false;
		if (commonConfByEvolveTimes != null)
		{
			flag = m_forCrystal._0024Jme().Count < commonConfByEvolveTimes.UnLockAbilityIndex;
		}
		if (!flag)
		{
			return 0;
		}
		int num = 0;
		for (int i = 0; i < m_evolveCfg.RemoveAbility.Count; i++)
		{
			num += m_evolveCfg.RemoveAbility.get_Item(i).Count;
		}
		return num;
	}

	private int GetNeedRemoveCount(SBSectHuanShouCrystalTermGroupType _1)
	{
		if (m_evolveCfg == null)
		{
			return 0;
		}
		bool flag = false;
		ConfigDataSBSectHuanShouCrystalEvolutionCommonInfo commonConfByEvolveTimes = ConfigDataSBSectHuanShouCrystalEvolutionCommonInfo.GetCommonConfByEvolveTimes(m_forCrystal._0024hme() + 1);
		if (commonConfByEvolveTimes != null)
		{
			flag = m_forCrystal._0024Jme().Count < commonConfByEvolveTimes.UnLockAbilityIndex;
		}
		if (!flag)
		{
			return 0;
		}
		for (int i = 0; i < m_evolveCfg.RemoveAbility.Count; i++)
		{
			if (_1 == m_evolveCfg.RemoveAbility.get_Item(i).TermGroup)
			{
				return m_evolveCfg.RemoveAbility.get_Item(i).Count;
			}
		}
		return 0;
	}

	private int GetRemoveCount(SBSectHuanShouCrystalTermGroupType _1)
	{
		int num = 0;
		for (int i = 0; i < m_removeList.Count; i++)
		{
			if (m_removeList.get_Item(i).TermGroup == _1)
			{
				num++;
			}
		}
		return num;
	}

	private bool HasGot(int _1)
	{
		if (m_forCrystal == null)
		{
			return false;
		}
		List<SBSectHuanShouCrystalTermInfo> list = m_forCrystal._0024Jme();
		if (list == null || list.Count < 1)
		{
			return false;
		}
		for (int i = 0; i < list.Count; i++)
		{
			if (list.get_Item(i).TermType == _1)
			{
				return true;
			}
		}
		return false;
	}

	private bool HasDelete(int _1)
	{
		if (m_forCrystal == null)
		{
			return false;
		}
		List<int> list = m_forCrystal._0024Ime();
		if (list == null || list.Count < 1)
		{
			return false;
		}
		return list.Contains(_1);
	}
}
