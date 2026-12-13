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

	public JiuRuTowerLevelDescBaseUITask(string _1)
		: base(_1)
	{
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
			PlayUIProcess(m_baseCtrl.GetShowOrCloseUIProcess(_1: true));
		}
	}

	private void OnAffixTabDescButtonClick(int _1)
	{
		Debug.Log("JiuRuTowerLevelDescBaseUITask.OnAffixTabDescButtonClick");
		m_baseCtrl.ShowOrCloseAffixDescPanel(_1: true);
	}

	private void OnBackButtonClick(UIControllerBase _1)
	{
		Debug.Log("JiuRuTowerLevelDescBaseUITask.OnBackButtonClick");
		PlayUIProcess(m_baseCtrl.GetShowOrCloseUIProcess(_1: false), _1: true, delegate
		{
			Pause();
		});
	}

	protected virtual void OnBattleButtonClick(UIControllerBase _1)
	{
		Debug.Log("JiuRuTowerLevelDescBaseUITask.OnBattleButtonClick");
	}

	protected virtual void OnWeakenButtonClick(GameObject _1)
	{
		Debug.Log("JiuRuTowerLevelDescBaseUITask.OnWeakenButtonClick");
		ConfigDataJiuruTowerLevelInfo configDataJiuruTowerLevelInfo = ConfigDataLoader.Instance.GetConfigDataJiuruTowerLevelInfo(m_curLevelId);
		if (configDataJiuruTowerLevelInfo.IsShowWeakenBuff)
		{
			JiuRuTowerBuffDescUITask.StartUITask(configDataJiuruTowerLevelInfo.WeakenAffixId, _1);
		}
	}

	protected virtual void InitPipeLineCtx(UIIntent _1)
	{
		if (_1 is UIIntentCustom uIIntentCustom)
		{
			m_curLevelId = uIIntentCustom.GetStructParam<int>("LevelId");
			m_towerType = uIIntentCustom.GetStructParam<JiuruTowerType>("TowerType");
		}
	}

	protected void SendBattleStartNetTask(JiuruTowerType _1, int _1, int _1, int _1)
	{
		JiuRuTowerUtil.SendBattleStartNetTask(_1, _1, _1, _1);
	}
}
