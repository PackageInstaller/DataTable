using System;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class JiuRuTowerLevelDescBaseUITask : UITask
{
	protected JiuRuTowerLevelDescBaseUIController m_baseCtrl;

	protected int m_curLevelId;

	protected JiuruTowerType m_towerType;

	protected ConfigDataJiuruTowerLevelInfo m_curLevelInfo;

	protected const string ParamKey_LevelId = "LevelId";

	protected const string ParamKey_TowerType = "TowerType";

	public JiuRuTowerLevelDescBaseUITask(string p1)
		: base(p1)
	{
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

	protected override void OnStop()
	{
		if (m_baseCtrl != null)
		{
			m_baseCtrl.SetButtonClickListener("m_backButton", null);
			m_baseCtrl.SetButtonClickListener("m_battleButton", null);
			m_baseCtrl.EventOnAffixTabDescButtonClick -= OnAffixTabDescButtonClick;
			m_baseCtrl.EventOnWeakenButtonClick -= OnWeakenButtonClick;
		}
		base.OnStop();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_baseCtrl = m_uiCtrlArray[0] as JiuRuTowerLevelDescBaseUIController;
		}
		if (m_baseCtrl != null)
		{
			m_baseCtrl.SetButtonClickListener("m_backButton", OnBackButtonClick);
			m_baseCtrl.SetButtonClickListener("m_battleButton", OnBattleButtonClick);
			m_baseCtrl.EventOnAffixTabDescButtonClick += OnAffixTabDescButtonClick;
			m_baseCtrl.EventOnWeakenButtonClick += OnWeakenButtonClick;
		}
	}

	protected override bool IsNeedUpdateDataCache()
	{
		if (!m_currPipeLineCtx.m_isInitPipeLine)
		{
			return m_currPipeLineCtx.m_isTaskResume;
		}
		return true;
	}

	protected override void UpdateDataCache()
	{
		m_curLevelInfo = ConfigDataLoader.Instance.GetConfigDataJiuruTowerLevelInfo(m_curLevelId);
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_baseCtrl.GetShowOrCloseUIProcess(p1: true));
		}
	}

	private void OnAffixTabDescButtonClick(int p1)
	{
		Debug.Log("JiuRuTowerLevelDescBaseUITask.OnAffixTabDescButtonClick");
		m_baseCtrl.ShowOrCloseAffixDescPanel(p1: true);
	}

	private void OnBackButtonClick(UIControllerBase p1)
	{
		Debug.Log("JiuRuTowerLevelDescBaseUITask.OnBackButtonClick");
		PlayUIProcess(m_baseCtrl.GetShowOrCloseUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			Pause();
		});
	}

	protected virtual void OnBattleButtonClick(UIControllerBase p1)
	{
		Debug.Log("JiuRuTowerLevelDescBaseUITask.OnBattleButtonClick");
	}

	protected virtual void OnWeakenButtonClick(GameObject p1)
	{
		Debug.Log("JiuRuTowerLevelDescBaseUITask.OnWeakenButtonClick");
		ConfigDataJiuruTowerLevelInfo configDataJiuruTowerLevelInfo = ConfigDataLoader.Instance.GetConfigDataJiuruTowerLevelInfo(m_curLevelId);
		if (configDataJiuruTowerLevelInfo.IsShowWeakenBuff)
		{
			JiuRuTowerBuffDescUITask.StartUITask(configDataJiuruTowerLevelInfo.WeakenAffixId, p1);
		}
	}

	protected virtual void InitPipeLineCtx(UIIntent p1)
	{
		if (p1 is UIIntentCustom uIIntentCustom)
		{
			m_curLevelId = uIIntentCustom.GetStructParam<int>("LevelId");
			m_towerType = uIIntentCustom.GetStructParam<JiuruTowerType>("TowerType");
		}
	}

	protected void SendBattleStartNetTask(JiuruTowerType p1, int p2, int p3, int p4)
	{
		JiuRuTowerUtil.SendBattleStartNetTask(p1, p2, p3, p4);
	}
}
