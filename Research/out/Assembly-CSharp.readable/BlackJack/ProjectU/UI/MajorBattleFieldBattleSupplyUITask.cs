using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public sealed class MajorBattleFieldBattleSupplyUITask(string p1) : UITask(p1)
{
	private MajorBattleFieldBattleSupplyUIController m_ctrl;

	private readonly LayerDesc[] m_layers = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "MajorBattleFieldBattleSupplyUI",
			m_isUILayer = true,
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/OB75SanGuoPrefab_ABS/OB75SanGuoPopUpUIPrefab.prefab"
		}
	};

	private readonly UIControllerDesc[] m_controllers = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "MajorBattleFieldBattleSupplyUI",
			m_attachPath = "./",
			m_ctrlName = "MajorBattleFieldBattleSupplyUIController",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.MajorBattleFieldBattleSupplyUIController")
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layers;

	protected override UIControllerDesc[] UICtrlDescArray => m_controllers;

	public static void Show()
	{
		BattleRecord battleRecord = Singleton<BattleManager>.Instance.mainBattle?._0024HWA();
		BattleRecordMajorBattleFieldExtraInfo battleRecordMajorBattleFieldExtraInfo = ((battleRecord == null) ? null : (battleRecord.m_extraInfo as BattleRecordMajorBattleFieldExtraInfo));
		if (battleRecordMajorBattleFieldExtraInfo == null)
		{
			DebugUtility._0024WDb("[大战场] 粮草说明缺少战场战报入口");
		}
		else
		{
			Show(battleRecordMajorBattleFieldExtraInfo.m_entryId);
		}
	}

	public static void Show(int p1)
	{
		if (ConfigDataLoader.Instance.GetConfigDataMajorBattleFieldEntryInfo(p1) == null)
		{
			DebugUtility._0024WDb("[大战场] 粮草说明入口配置不存在 EntryId:" + p1);
			return;
		}
		UnityEngine.Debug.Log("MajorBattleFieldBattleSupplyUITask.Show EntryId:" + p1);
		UIIntentCustom uIIntentCustom = new UIIntentCustom("MajorBattleFieldBattleSupplyUITask");
		uIIntentCustom.SetParam("EntryId", p1);
		UIManager.Instance.StartUITask(uIIntentCustom);
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		m_ctrl = (MajorBattleFieldBattleSupplyUIController)m_uiCtrlArray[0];
		m_ctrl.SetButtonClickListener("m_closeButton", OnClose);
	}

	protected override void InitLayerStateOnLoadAllResCompleted()
	{
		UIUtility.SetLayerProperty(MainLayer, 100);
		base.InitLayerStateOnLoadAllResCompleted();
	}

	protected override void UpdateView()
	{
		int structParam = ((UIIntentCustom)m_currIntent).GetStructParam<int>("EntryId");
		Dictionary<int, ConfigDataMajorBattleFieldSupplyBattleEffectInfo> allConfigDataMajorBattleFieldSupplyBattleEffectInfo = ConfigDataLoader.Instance.GetAllConfigDataMajorBattleFieldSupplyBattleEffectInfo();
		int p = GameStaticVar.gamePlayer._0024pDe(structParam)?.MaxSupply ?? ConfigDataLoader.Instance.GetConfigDataMajorBattleFieldEntryInfo(structParam).MaxSupply;
		m_ctrl.Refresh(allConfigDataMajorBattleFieldSupplyBattleEffectInfo, p);
		PlayUIProcess(m_ctrl.CreateShowPanelState(p1: true));
	}

	private void OnClose(UIControllerBase p1)
	{
		PlayUIProcess(m_ctrl.CreateShowPanelState(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			if (flag)
			{
				Pause();
			}
		});
	}
}
