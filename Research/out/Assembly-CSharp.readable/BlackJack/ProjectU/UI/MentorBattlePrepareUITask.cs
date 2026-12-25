using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.UI;

public sealed class MentorBattlePrepareUITask(string p1) : UITask(typeof(MentorBattlePrepareUITask).Name)
{
	private int m_hallMentorId;

	private MentorBattlePrepareUIController m_mentorBattlePrepareUICtrl;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "MentorBattlePrepareUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/SearchGodPrefab_ABS/SearchGodMasterChallengeUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "MentorBattlePrepareUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.MentorBattlePrepareUIController"),
			m_ctrlName = "MentorBattlePrepareUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static MentorBattlePrepareUITask StartUITask(int p1, UIIntent p2, Action<bool> p3 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p2, typeof(MentorBattlePrepareUITask).Name);
		uIIntentReturnable.SetParam("hallMentorId", p1);
		return UIManager.Instance.StartUITask(uIIntentReturnable, p2: false, p3: false, null, p3) as MentorBattlePrepareUITask;
	}

	private void ExtractParam(UIIntent p1)
	{
		if (p1 is UIIntentCustom)
		{
			m_hallMentorId = ((UIIntentCustom)p1).GetStructParam<int>("hallMentorId");
		}
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		ExtractParam(p1);
		return base.OnStart(p1, p2);
	}

	protected override void OnStop()
	{
		base.OnStop();
	}

	protected override void OnPause()
	{
		base.OnPause();
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		ExtractParam(p1);
		return base.OnResume(p1, p2);
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
	}

	protected override bool IsNeedLoadDynamicRes()
	{
		return false;
	}

	protected override List<string> CollectAllDynamicResForLoad()
	{
		return null;
	}

	protected override void InitLayerStateOnLoadAllResCompleted()
	{
		base.InitLayerStateOnLoadAllResCompleted();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		AutomationInitUIControllers();
	}

	private void AutomationInitUIControllers()
	{
		m_mentorBattlePrepareUICtrl = m_uiCtrlArray[0] as MentorBattlePrepareUIController;
		if (m_mentorBattlePrepareUICtrl != null)
		{
			m_mentorBattlePrepareUICtrl.ActionOnCloseBtnClick = OnCloseBtnClick;
			m_mentorBattlePrepareUICtrl.ActionOnAttackBtnClick = OnAttackBtnClick;
			m_mentorBattlePrepareUICtrl.ActionOnCardDetailBtnClick = OnCardDetailBtnClick;
		}
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			m_mentorBattlePrepareUICtrl.ShowUI(m_hallMentorId);
		}
	}

	protected override void PostUpdateView()
	{
	}

	private void OnCloseBtnClick()
	{
		Debug.Log("MentorBattlePrepareUITask.OnCloseBtnClick");
		m_mentorBattlePrepareUICtrl.CloseUI(() =>
		{
			ReturnPrevUITask();
			Pause();
		});
	}

	private void OnAttackBtnClick(int p1)
	{
		Debug.Log("MentorBattlePrepareUITask.OnAttackBtnClick");
		MentorBattleStartNetTask mentorBattleStartNetTask = new MentorBattleStartNetTask(p1);
		mentorBattleStartNetTask.EventOnStop += (Task task) =>
		{
			if (task is MentorBattleStartNetTask mentorBattleStartNetTask2)
			{
				if (mentorBattleStartNetTask2.Result != 0)
				{
					TipWindowUITask.ShowTipWindow(mentorBattleStartNetTask2.Result, TipWindowUITask.TipType.Normal);
				}
				else
				{
					ConfigDataSouShenGuildHallMonsterRefinerInfo configDataSouShenGuildHallMonsterRefinerInfo = ConfigDataLoader.Instance.GetConfigDataSouShenGuildHallMonsterRefinerInfo(p1);
					if (configDataSouShenGuildHallMonsterRefinerInfo == null)
					{
						Debug.LogError("hallMonsterRefinerCfg == null:" + p1);
					}
					else
					{
						SouShenUIUtility.StartSouShenBattle(configDataSouShenGuildHallMonsterRefinerInfo.BattleSceneId, SouShenUIUtility.CancelBattle);
					}
				}
			}
		};
		mentorBattleStartNetTask.Start();
	}

	private void OnCardDetailBtnClick(int p1)
	{
		Debug.Log("MentorBattlePrepareUITask.OnCardDetailBtnClick");
		SouShenCardDetailUITask.StartUITask(CurrentIntent, 0, p1);
	}
}
