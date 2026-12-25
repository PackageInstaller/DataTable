using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public sealed class MajorBattleFieldLevelDetailUITask(string p1) : UITask(p1)
{
	private int m_entryId;

	private int m_teamId;

	private int m_gridId;

	private bool m_previewOnly;

	private int m_sceneId;

	private readonly List<int> m_characterIds = new List<int>(3);

	private List<int> m_path;

	private MajorBattleFieldLevelDetailUIController m_ctrl;

	private readonly LayerDesc[] m_layers = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "MajorBattleFieldLevelDetail",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/OB75SanGuoPrefab_ABS/OB75EventDetailUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_controllers = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "MajorBattleFieldLevelDetail",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.MajorBattleFieldLevelDetailUIController"),
			m_ctrlName = "MajorBattleFieldLevelDetailUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layers;

	protected override UIControllerDesc[] UICtrlDescArray => m_controllers;

	public static void Open(int p1, int p2, List<int> p3, UIIntent p4)
	{
		MajorBattleFieldLogUtil.LogRelease("[大战场] MajorBattleFieldLevelDetailUITask.Open EntryId:" + p1 + " TeamId:" + p2);
		if (p3 == null || p3.Count == 0)
		{
			MajorBattleFieldLogUtil.LogRelease("[大战场] 关卡详情路径为空 EntryId:" + p1, LogType.Error);
			return;
		}
		UIIntentCustom uIIntentCustom = new UIIntentCustom("MajorBattleFieldLevelDetailUITask");
		uIIntentCustom.SetParam("EntryId", p1);
		uIIntentCustom.SetParam("TeamId", p2);
		uIIntentCustom.SetParam("GridId", p3.get_Item(p3.Count - 1));
		uIIntentCustom.SetParam("PreviewOnly", false);
		uIIntentCustom.SetParam("Path", new List<int>(p3));
		uIIntentCustom.SetParam("MapIntent", p4);
		UIManager.Instance.StartUITask(uIIntentCustom);
	}

	public static void OpenPreview(int p1, int p2)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom("MajorBattleFieldLevelDetailUITask");
		uIIntentCustom.SetParam("EntryId", p1);
		uIIntentCustom.SetParam("GridId", p2);
		uIIntentCustom.SetParam("TeamId", 0);
		uIIntentCustom.SetParam("PreviewOnly", true);
		UIManager.Instance.StartUITask(uIIntentCustom);
	}

	public void March(int p1, int p2, List<int> p3, UIIntent p4)
	{
		if (m_previewOnly)
		{
			return;
		}
		if (!m_playerContext.GamePlayer._0024IDe(p1, p2, p3, out var scene, out var p5))
		{
			CommonUtility.ShowErroCodesStringInfoAndSpecial(p5);
			return;
		}
		int enemyId = 0;
		foreach (MajorBattleFieldEnemyInfo value in m_playerContext.GamePlayer._0024pDe(p1).Enemies.Values)
		{
			if (!value.IsDefeated && value.GridId == p3.get_Item(p3.Count - 1))
			{
				enemyId = value.EnemyId;
				break;
			}
		}
		MajorBattleFieldMapUITask mapTask = UIManager.Instance.FindUITaskWithName("MajorBattleFieldMapUITask", p2: false) as MajorBattleFieldMapUITask;
		if (mapTask == null || mapTask.State != TaskState.Running)
		{
			MajorBattleFieldLogUtil.LogRelease("[大战场战前] 地图任务不可用 EntryId:" + p1, LogType.Error);
			return;
		}
		new MajorBattleFieldBattleStartReqNetTask(p1, p2, p3).Send((MajorBattleFieldBattleStartReqNetTask majorBattleFieldBattleStartReqNetTask) =>
		{
			if (majorBattleFieldBattleStartReqNetTask.Result == 0)
			{
				Stop();
				mapTask.PresentBeforeBattle(p1, p2, enemyId, scene, p4);
			}
		});
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		m_ctrl = (MajorBattleFieldLevelDetailUIController)m_uiCtrlArray[0];
		m_ctrl.SetButtonClickListener("m_close", OnClose);
		m_ctrl.SetButtonClickListener("m_background", OnClose);
		m_ctrl.SetButtonClickListener("m_cancel", OnClose);
		m_ctrl.SetButtonClickListener("m_march", OnMarch);
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
		UIIntentCustom uIIntentCustom = (UIIntentCustom)m_currIntent;
		m_entryId = uIIntentCustom.GetStructParam<int>("EntryId");
		m_teamId = uIIntentCustom.GetStructParam<int>("TeamId");
		m_previewOnly = uIIntentCustom.GetStructParam<bool>("PreviewOnly");
		m_gridId = uIIntentCustom.GetStructParam<int>("GridId");
		m_path = (m_previewOnly ? null : uIIntentCustom.GetClassParam<List<int>>("Path"));
		m_sceneId = 0;
		m_characterIds.Clear();
		if (!m_previewOnly && (m_path == null || m_path.Count == 0))
		{
			return;
		}
		if (!(m_previewOnly ? m_playerContext.GamePlayer._0024QDe(m_entryId, m_gridId, out m_sceneId, out var p) : m_playerContext.GamePlayer._0024IDe(m_entryId, m_teamId, m_path, out m_sceneId, out p)))
		{
			m_sceneId = 0;
			CommonUtility.ShowErroCodesStringInfoAndSpecial(p);
			return;
		}
		if (!m_playerContext.GamePlayer._0024rDe(m_entryId, m_gridId, out var p2, out p))
		{
			m_sceneId = 0;
			CommonUtility.ShowErroCodesStringInfoAndSpecial(p);
			return;
		}
		foreach (BattleNpcInitInfo item in p2)
		{
			if (m_characterIds.Count == 3)
			{
				break;
			}
			m_characterIds.Add(item.CharId);
		}
		foreach (BattleSceneActorSetupInfo charActorSetup in ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(m_sceneId).CharActorSetups)
		{
			if (m_characterIds.Count == 3)
			{
				break;
			}
			if (charActorSetup.TeamType == 3 || charActorSetup.TeamType == 4 || charActorSetup.TeamType == 5 || charActorSetup.TeamType == 6)
			{
				m_characterIds.Add(charActorSetup.CharacterId);
			}
		}
	}

	protected override void UpdateView()
	{
		int gridId = m_gridId;
		m_ctrl.Refresh(m_sceneId, m_characterIds, gridId, m_previewOnly);
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_ctrl.CreateShowPanelState(p1: true));
		}
	}

	protected override void OnReconnectInitEnd()
	{
		StartUpdatePipeLine();
	}

	private void OnMarch(UIControllerBase p1)
	{
		if (!m_previewOnly && m_path != null && m_path.Count != 0)
		{
			March(m_entryId, m_teamId, m_path, ((UIIntentCustom)m_currIntent).GetClassParam<UIIntent>("MapIntent"));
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
