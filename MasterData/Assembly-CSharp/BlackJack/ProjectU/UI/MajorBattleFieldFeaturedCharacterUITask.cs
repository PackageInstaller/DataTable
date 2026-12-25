using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public sealed class MajorBattleFieldFeaturedCharacterUITask(string p1) : UITask(p1)
{
	private MajorBattleFieldFeaturedCharacterUIController m_ctrl;

	private readonly List<ConfigDataMajorBattleFieldFeaturedCharacterInfo> m_infos = new List<ConfigDataMajorBattleFieldFeaturedCharacterInfo>();

	private readonly LayerDesc[] m_layers = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "MajorBattleFieldFeaturedCharacterUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/OB75SanGuoPrefab_ABS/OB75VersionHeroUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_controllers = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "MajorBattleFieldFeaturedCharacterUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.MajorBattleFieldFeaturedCharacterUIController"),
			m_ctrlName = "MajorBattleFieldFeaturedCharacterUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layers;

	protected override UIControllerDesc[] UICtrlDescArray => m_controllers;

	public static void StartUITask(int p1)
	{
		MajorBattleFieldLogUtil.LogRelease("[大战场] MajorBattleFieldFeaturedCharacterUITask.StartUITask EntryId:" + p1);
		UIIntentCustom uIIntentCustom = new UIIntentCustom("MajorBattleFieldFeaturedCharacterUITask");
		uIIntentCustom.SetParam("EntryId", p1);
		UIManager.Instance.StartUITask(uIIntentCustom);
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		m_ctrl = (MajorBattleFieldFeaturedCharacterUIController)m_uiCtrlArray[0];
		m_ctrl.SetButtonClickListener("m_closeButton", OnClose);
		m_ctrl.SetButtonClickListener("m_backgroundButton", OnClose);
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
		m_infos.Clear();
		int structParam = ((UIIntentCustom)m_currIntent).GetStructParam<int>("EntryId");
		ConfigDataMajorBattleFieldEntryInfo configDataMajorBattleFieldEntryInfo = ConfigDataLoader.Instance.GetConfigDataMajorBattleFieldEntryInfo(structParam);
		if (configDataMajorBattleFieldEntryInfo == null)
		{
			MajorBattleFieldLogUtil.LogRelease("[大战场] MajorBattleFieldFeaturedCharacter: entry config missing EntryId:" + structParam, LogType.Error);
		}
		else
		{
			if (configDataMajorBattleFieldEntryInfo.FeaturedCharacterGroupId == 0)
			{
				return;
			}
			foreach (ConfigDataMajorBattleFieldFeaturedCharacterInfo value in ConfigDataLoader.Instance.GetAllConfigDataMajorBattleFieldFeaturedCharacterInfo().Values)
			{
				if (value.GroupId == configDataMajorBattleFieldEntryInfo.FeaturedCharacterGroupId)
				{
					m_infos.Add(value);
				}
			}
			m_infos.Sort(CompareConfigs);
		}
	}

	private static int CompareConfigs(ConfigDataMajorBattleFieldFeaturedCharacterInfo p1, ConfigDataMajorBattleFieldFeaturedCharacterInfo p2)
	{
		return p1.ID.CompareTo(p2.ID);
	}

	protected override void UpdateView()
	{
		m_ctrl.Refresh(m_infos);
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_ctrl.CreateShowPanelState(p1: true));
		}
	}

	private void OnClose(UIControllerBase p1)
	{
		PlayUIProcess(m_ctrl.CreateShowPanelState(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			if (flag)
			{
				Stop();
			}
		});
	}
}
