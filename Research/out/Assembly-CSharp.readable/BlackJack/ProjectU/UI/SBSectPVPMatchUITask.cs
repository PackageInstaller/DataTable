using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public sealed class SBSectPVPMatchUITask(string p1) : UITask(typeof(SBSectPVPMatchUITask).Name)
{
	private ulong m_matchInstanceId;

	private long m_matchEndTime;

	private SBSectMatchUserSummary m_matchedUserInfo;

	private SBSectPVPMatchUIController m_matchUICtrl;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "SBSectPVPMatchUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/SBVBeastPrefab_ABS/SBVBeastMatchBattlePrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "SBSectPVPMatchUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.SBSectPVPMatchUIController"),
			m_ctrlName = "SBSectPVPMatchUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static SBSectPVPMatchUITask StartUITask(ulong p1, long p2, SBSectMatchUserSummary p3, UIIntent p4 = null, Action p5 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p4, typeof(SBSectPVPMatchUITask).Name);
		uIIntentReturnable.SetParam("matchInstanceId", p1);
		uIIntentReturnable.SetParam("matchEndTime", p2);
		uIIntentReturnable.SetParam("matchedUserInfo", p3);
		return UIManager.Instance.StartUITask(uIIntentReturnable, p2: false, p3: false, p5) as SBSectPVPMatchUITask;
	}

	private void ExtractParam(UIIntent p1)
	{
		if (p1 is UIIntentCustom)
		{
			m_matchInstanceId = ((UIIntentCustom)p1).GetStructParam<ulong>("matchInstanceId");
			m_matchEndTime = ((UIIntentCustom)p1).GetStructParam<long>("matchEndTime");
			m_matchedUserInfo = ((UIIntentCustom)p1).GetClassParam<SBSectMatchUserSummary>("matchedUserInfo");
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
		return false;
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
		m_matchUICtrl = m_uiCtrlArray[0] as SBSectPVPMatchUIController;
		if (m_matchUICtrl != null)
		{
			m_matchUICtrl.ActionOnConfirm = OnConfirm;
			m_matchUICtrl.ActionOnTimeOut = OnTimeOut;
		}
	}

	protected override void UpdateView()
	{
		if (m_matchedUserInfo != null)
		{
			m_matchUICtrl.ShowUI(m_matchEndTime, m_matchedUserInfo);
		}
	}

	protected override void PostUpdateView()
	{
		base.PostUpdateView();
		if (m_matchedUserInfo == null)
		{
			Debug.LogError("m_matedChallengeInfo == null");
			TipWindowUITask.ShowTipWindow(int.MinValue, TipWindowUITask.TipType.Normal);
			ReturnPrevUITask();
			Stop();
		}
	}

	private void OnConfirm(bool p1)
	{
		int num = GameStaticVar.gamePlayer._0024ibD();
		if (num > 0 && !p1)
		{
			MessageBox.Show(string.Format(StringTableId.StringTableId_SBSectPVPMatchGiveUp.GetString(), UIUtility.TimeSpanToStringMS(new TimeSpan(0, 0, num))), () =>
			{
				StartPVPMatchConfirm(p1: false);
			}, null);
		}
		else
		{
			StartPVPMatchConfirm(p1);
		}
	}

	private void StartPVPMatchConfirm(bool p1)
	{
		SBSectPVPMatchConfirmNetTask sBSectPVPMatchConfirmNetTask = new SBSectPVPMatchConfirmNetTask(m_matchInstanceId, p1);
		sBSectPVPMatchConfirmNetTask.EventOnStop += (Task task) =>
		{
			SBSectPVPMatchConfirmNetTask sBSectPVPMatchConfirmNetTask2 = task as SBSectPVPMatchConfirmNetTask;
			if (!p1 || sBSectPVPMatchConfirmNetTask2 == null || sBSectPVPMatchConfirmNetTask2.Result != 0)
			{
				if (sBSectPVPMatchConfirmNetTask2 == null || sBSectPVPMatchConfirmNetTask2.Result != 0)
				{
					TipWindowUITask.ShowTipWindow(sBSectPVPMatchConfirmNetTask2?.Result ?? (-1), TipWindowUITask.TipType.Normal);
				}
				m_matchUICtrl.CloseUI(() =>
				{
					ReturnPrevUITask();
					Stop();
				});
			}
			else
			{
				UIIntent p2 = null;
				if (CurrentIntent is UIIntentReturnable)
				{
					p2 = ((UIIntentReturnable)CurrentIntent).PrevTaskIntent;
				}
				SBSectChallengeInfo p3 = GameStaticVar.gamePlayer._0024ife();
				SBSectPrepareDefenseAttackUITask.StartUITask(p1: false, p3, p2, Stop);
			}
		};
		sBSectPVPMatchConfirmNetTask.Start();
	}

	private void OnTimeOut()
	{
		MessageBox.Show(StringTableId.StringTableId_SBSectPVPMatchTimeOut.GetString(), () =>
		{
			ReturnPrevUITask();
			Stop();
		});
	}
}
