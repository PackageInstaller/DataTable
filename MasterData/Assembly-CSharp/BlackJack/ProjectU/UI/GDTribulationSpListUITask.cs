using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class GDTribulationSpListUITask(string _1) : UITask(_1)
{
	private static string ParamKey_EntryId = "EntryId";

	private GDTribulationSpListUIController m_mainCtrl;

	private int m_entryId;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "GDTribulationSpListUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/ShenMoJieQiPrefab_ABS/ShenMoJieQiHeroListUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "GDTribulationSpListUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.GDTribulationSpListUIController"),
			m_ctrlName = "GDTribulationSpListUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static void StartUITask(int _1, UIIntent _1, Action<bool> _1 = null)
	{
		if (GDTribulationMainUtil.IsFuncOpen(_1, _1: true))
		{
			UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(GDTribulationSpListUITask).Name);
			uIIntentReturnable.SetParam(ParamKey_EntryId, _1);
			UIManager.Instance.StartUITask(uIIntentReturnable, _1: true, _1: false, null, _1);
		}
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		InitPipeLineCtx(_1);
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		InitPipeLineCtx(_1);
		return base.OnResume(_1, _1);
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as GDTribulationSpListUIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", OnBackButtonClick);
			m_mainCtrl.SetButtonClickListener("m_confirmButton", OnBackButtonClick);
			m_mainCtrl.SetButtonClickListener("m_explainButton", OnFunctionClick);
			m_mainCtrl.EventOnCharClick += OnCharItemClick;
			m_mainCtrl.EventOnOpenItemGetPathTask += OnGetPath;
		}
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return false;
	}

	protected override void UpdateDataCache()
	{
		if (!m_currPipeLineCtx.m_isInitPipeLine)
		{
			_ = m_currPipeLineCtx.m_isTaskResume;
		}
	}

	protected override void UpdateView()
	{
		bool flag = m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume;
		ConfigDataGDTribulationEntryInfo configDataGDTribulationEntryInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationEntryInfo(m_entryId);
		if (flag)
		{
			if (configDataGDTribulationEntryInfo != null)
			{
				EquipSeparatorWrapper.EnterEquipSeparator(Name, configDataGDTribulationEntryInfo.ESType);
				int sPCharsReturnSpPoint = GDTribulationSpUtil.GetSPCharsReturnSpPoint(m_entryId);
				if (sPCharsReturnSpPoint > 0)
				{
					ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(configDataGDTribulationEntryInfo.SPItemID);
					ShowRewardUITask.StartUITask(new List<BagItem>
					{
						new BagItem(configDataItemInfo.ItemType, configDataItemInfo.ID, sPCharsReturnSpPoint)
					}, _1: false, null, _1: true, _1: true, "ItemReturn");
					GDTribulationSpUtil.UpdateSpCharacterSpPoint(m_entryId);
				}
			}
			PlayUIProcess(m_mainCtrl.GetShowUIProcess(_1: true));
		}
		if (configDataGDTribulationEntryInfo != null)
		{
			m_mainCtrl.UpdatePanel(m_entryId, flag);
		}
	}

	private void OnBackButtonClick(UIControllerBase _1)
	{
		m_mainCtrl.DestroyPainting();
		ReturnPrevUITask();
		Singleton<EventManager>.Instance._0024RNb(EventID.GDTribulation_RefreshSpInfo);
		PlayUIProcess(m_mainCtrl.GetCloseUIProcess(), _1: true, delegate
		{
			Pause();
		});
	}

	private void OnCharItemClick(int _1)
	{
		if (_1 > 0 && GDTribulationMainUtil.IsFuncOpen(m_entryId, _1: true))
		{
			StaticActor staticActor = EquipSeparatorWrapper.GetStaticActor(_1);
			if (staticActor == null)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_GDTSpCharacterNull.GetString());
			}
			else if (GDTribulationSPCharacterUITask.StartUITask(m_currIntent, m_entryId, _1) != null)
			{
				Pause();
			}
		}
	}

	private void OnGetPath(ItemType _1, int _1)
	{
		ItemGetApproachUITask.StartUITask(_1, _1, m_currIntent);
	}

	private void OnFunctionClick(UIControllerBase _1)
	{
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_GDTribulationSPChar);
	}

	private void InitPipeLineCtx(UIIntent _1)
	{
		if (_1 is UIIntentCustom uIIntentCustom)
		{
			m_entryId = uIIntentCustom.GetStructParam<int>(ParamKey_EntryId);
		}
	}
}
