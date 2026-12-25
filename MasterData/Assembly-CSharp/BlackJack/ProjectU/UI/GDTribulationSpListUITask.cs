using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class GDTribulationSpListUITask(string p1) : UITask(p1)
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

	public static void StartUITask(int p1, UIIntent p2, Action<bool> p3 = null)
	{
		if (GDTribulationMainUtil.IsFuncOpen(p1, p2: true))
		{
			UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p2, typeof(GDTribulationSpListUITask).Name);
			uIIntentReturnable.SetParam(ParamKey_EntryId, p1);
			UIManager.Instance.StartUITask(uIIntentReturnable, p2: true, p3: false, null, p3);
		}
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		InitPipeLineCtx(p1);
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		InitPipeLineCtx(p1);
		return base.OnResume(p1, p2);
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
					}, p2: false, null, p4: true, p5: true, "ItemReturn");
					GDTribulationSpUtil.UpdateSpCharacterSpPoint(m_entryId);
				}
			}
			PlayUIProcess(m_mainCtrl.GetShowUIProcess(p1: true));
		}
		if (configDataGDTribulationEntryInfo != null)
		{
			m_mainCtrl.UpdatePanel(m_entryId, flag);
		}
	}

	private void OnBackButtonClick(UIControllerBase p1)
	{
		m_mainCtrl.DestroyPainting();
		ReturnPrevUITask();
		Singleton<EventManager>.Instance._0024bOb(EventID.GDTribulation_RefreshSpInfo);
		PlayUIProcess(m_mainCtrl.GetCloseUIProcess(), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			Pause();
		});
	}

	private void OnCharItemClick(int p1)
	{
		if (p1 > 0 && GDTribulationMainUtil.IsFuncOpen(m_entryId, p2: true))
		{
			StaticActor staticActor = EquipSeparatorWrapper.GetStaticActor(p1);
			if (staticActor == null)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_GDTSpCharacterNull.GetString());
			}
			else if (GDTribulationSPCharacterUITask.StartUITask(m_currIntent, m_entryId, p1) != null)
			{
				Pause();
			}
		}
	}

	private void OnGetPath(ItemType p1, int p2)
	{
		ItemGetApproachUITask.StartUITask(p1, p2, m_currIntent);
	}

	private void OnFunctionClick(UIControllerBase p1)
	{
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_GDTribulationSPChar);
	}

	private void InitPipeLineCtx(UIIntent p1)
	{
		if (p1 is UIIntentCustom uIIntentCustom)
		{
			m_entryId = uIIntentCustom.GetStructParam<int>(ParamKey_EntryId);
		}
	}
}
