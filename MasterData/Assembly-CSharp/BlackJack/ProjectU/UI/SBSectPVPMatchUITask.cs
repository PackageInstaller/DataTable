using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public sealed class SBSectPVPMatchUITask(string _1) : UITask(typeof(SBSectPVPMatchUITask).Name)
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

	public static SBSectPVPMatchUITask StartUITask(ulong _1, long _1, SBSectMatchUserSummary _1, UIIntent _1 = null, Action _1 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(SBSectPVPMatchUITask).Name);
		uIIntentReturnable.SetParam("matchInstanceId", _1);
		uIIntentReturnable.SetParam("matchEndTime", _1);
		uIIntentReturnable.SetParam("matchedUserInfo", _1);
		return UIManager.Instance.StartUITask(uIIntentReturnable, _1: false, _1: false, _1) as SBSectPVPMatchUITask;
	}

	private void ExtractParam(UIIntent _1)
	{
		if (_1 is UIIntentCustom)
		{
			m_matchInstanceId = ((UIIntentCustom)_1).GetStructParam<ulong>("matchInstanceId");
			m_matchEndTime = ((UIIntentCustom)_1).GetStructParam<long>("matchEndTime");
			m_matchedUserInfo = ((UIIntentCustom)_1).GetClassParam<SBSectMatchUserSummary>("matchedUserInfo");
		}
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		ExtractParam(_1);
		return base.OnStart(_1, _1);
	}

	protected override void OnStop()
	{
		base.OnStop();
	}

	protected override void OnPause()
	{
		base.OnPause();
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		ExtractParam(_1);
		return base.OnResume(_1, _1);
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

	private void OnConfirm(bool _1)
	{
		int num = GameStaticVar.gamePlayer._0024gaD();
		if (num > 0 && !_1)
		{
			MessageBox.Show(string.Format(StringTableId.StringTableId_SBSectPVPMatchGiveUp.GetString(), UIUtility.TimeSpanToStringMS(new TimeSpan(0, 0, num))), () =>
			{
				StartPVPMatchConfirm(_1: false);
			}, null);
		}
		else
		{
			StartPVPMatchConfirm(_1);
		}
	}

	private void StartPVPMatchConfirm(bool _1)
	{
		SBSectPVPMatchConfirmNetTask sBSectPVPMatchConfirmNetTask = new SBSectPVPMatchConfirmNetTask(m_matchInstanceId, _1);
		sBSectPVPMatchConfirmNetTask.EventOnStop += (Task task) =>
		{
			SBSectPVPMatchConfirmNetTask sBSectPVPMatchConfirmNetTask2 = task as SBSectPVPMatchConfirmNetTask;
			if (!_1 || sBSectPVPMatchConfirmNetTask2 == null || sBSectPVPMatchConfirmNetTask2.Result != 0)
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
				UIIntent uIIntent = null;
				if (CurrentIntent is UIIntentReturnable)
				{
					uIIntent = ((UIIntentReturnable)CurrentIntent).PrevTaskIntent;
				}
				SBSectChallengeInfo sBSectChallengeInfo = GameStaticVar.gamePlayer._0024ZDe();
				SBSectPrepareDefenseAttackUITask.StartUITask(_1: false, sBSectChallengeInfo, uIIntent, Stop);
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
