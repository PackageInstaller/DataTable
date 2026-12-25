using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Camp;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class ChangeCampUITask : UITask
{
	private ChangeCampUIController m_mainCtrl;

	private CampMusicUIController m_campMusicCtrl;

	private bool m_autoClose;

	public const string m_autoCloseParam = "p1";

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "ChangeCampUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/CampPrefab_ABS/DIYCampSelectPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[2]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "ChangeCampUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.ChangeCampUIController"),
			m_ctrlName = "ChangeCampUIController"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "ChangeCampUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.CampMusicUIController"),
			m_ctrlName = "CampMusicUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static ChangeCampUITask StartTask(UIIntent p1, bool p2 = false, Action p3 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1, typeof(ChangeCampUITask).Name);
		uIIntentReturnable.SetParam("p1", p2);
		if (!(UIManager.Instance.StartUITask(uIIntentReturnable, p2: true, p3: false, p3) is ChangeCampUITask result))
		{
			Debug.LogError("start ChangeCampUITask error! ");
			return null;
		}
		return result;
	}

	public ChangeCampUITask(string p1)
		: base(typeof(ChangeCampUITask).Name)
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
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_confirmButton", null);
			m_mainCtrl.SetButtonClickListener("m_closeButton", null);
			m_mainCtrl.SetButtonClickListener("m_changeCampTabBtn", null);
			m_mainCtrl.SetButtonClickListener("m_campMusicTabBtn", null);
		}
		if (m_campMusicCtrl != null)
		{
			m_campMusicCtrl.EventOnItemClick -= OnCampMusicItemClick;
		}
		if (CampMapTask.IsActive)
		{
			CampMapTask.Instance.PlayCampMusic();
		}
		base.OnStop();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length >= 1)
		{
			m_mainCtrl = m_uiCtrlArray[0] as ChangeCampUIController;
		}
		if (m_uiCtrlArray.Length >= 2)
		{
			m_campMusicCtrl = m_uiCtrlArray[1] as CampMusicUIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_confirmButton", OnConfirmButtonClick);
			m_mainCtrl.SetButtonClickListener("m_closeButton", OnCoveredButtonClick);
			m_mainCtrl.SetButtonClickListener("m_changeCampTabBtn", OnChangeCampTabClick);
			m_mainCtrl.SetButtonClickListener("m_campMusicTabBtn", OnCampMusicTabClick);
		}
		if (m_campMusicCtrl != null)
		{
			m_campMusicCtrl.EventOnItemClick += OnCampMusicItemClick;
		}
		UIUtility.SetLayerProperty(MainLayer, 99);
	}

	protected override void UpdateView()
	{
		bool flag = m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume;
		if (flag)
		{
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: true));
		}
		m_mainCtrl.UpdatePanel(flag);
		if (m_campMusicCtrl != null && m_mainCtrl.m_curTabType == ChangeCampUIController.eTabType.CampMusic)
		{
			m_campMusicCtrl.InitPanel();
		}
	}

	private void OnConfirmButtonClick(UIControllerBase p1)
	{
		if (m_mainCtrl.m_curTabType == ChangeCampUIController.eTabType.CampMusic)
		{
			OnCampMusicConfirmClick(p1);
		}
		else
		{
			if (m_mainCtrl.m_itemCtrl == null)
			{
				return;
			}
			ChangeCampNetTask changeCampNetTask = new ChangeCampNetTask(m_mainCtrl.m_itemCtrl.m_config.ID);
			changeCampNetTask.EventOnStop += (Task task) =>
			{
				if (task is ChangeCampNetTask { IsNetworkError: false } changeCampNetTask2)
				{
					if (changeCampNetTask2.Result == 0)
					{
						if (CampMapTask.IsActive)
						{
							CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
							{
								CampMapTask.Instance.HideUI();
								CampMapTask.Instance.RefreshCampId(CommonLogicUtil.GetCurCampId(), () =>
								{
									Singleton<UICameraManager>.Instance._0024iQb();
									CommonUITask.Instance.StartUnLoadUnUseAsset();
									CommonUITask.Instance.HideFadeOutLoadingFadeIn();
									CampMapTask.Instance.ShowUI();
									Singleton<EventManager>.Instance._0024bOb(EventID.Common_Change_Camp);
								});
							});
						}
						else
						{
							Singleton<EventManager>.Instance._0024bOb(EventID.Common_Change_Camp);
						}
						TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_DiyCampSuccess);
						if (m_autoClose)
						{
							OnCoveredButtonClick(null);
						}
						else
						{
							StartUpdatePipeLine();
						}
					}
					else
					{
						CommonUtility.ShowErrorCodeStringInfo(changeCampNetTask2.Result);
					}
				}
				else
				{
					Debug.LogError("ComposeItemNetTask is null or error !");
				}
			};
			changeCampNetTask.Start();
		}
	}

	private void OnCoveredButtonClick(UIControllerBase p1)
	{
		if (m_mainCtrl.m_curTabType == ChangeCampUIController.eTabType.CampMusic && m_campMusicCtrl != null)
		{
			m_campMusicCtrl.ResetSelection();
		}
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			Pause();
		});
	}

	private void OnChangeCampTabClick(UIControllerBase p1)
	{
		if (m_mainCtrl.m_curTabType != ChangeCampUIController.eTabType.ChangeCamp)
		{
			m_mainCtrl.SwitchTab(ChangeCampUIController.eTabType.ChangeCamp);
			m_campMusicCtrl?.ResetSelection();
			m_campMusicCtrl?.UpdatePanel();
		}
	}

	private void OnCampMusicTabClick(UIControllerBase p1)
	{
		if (m_mainCtrl.m_curTabType != ChangeCampUIController.eTabType.CampMusic)
		{
			m_mainCtrl.SwitchTab(ChangeCampUIController.eTabType.CampMusic);
			m_campMusicCtrl?.InitPanel();
		}
	}

	private void OnCampMusicItemClick(CampMusicUIItemController p1)
	{
		if (p1.m_config != null)
		{
			CampMusicHelper.PlayCampMusic(p1.m_config.ID);
		}
	}

	private void OnCampMusicConfirmClick(UIControllerBase p1)
	{
		if (m_campMusicCtrl == null)
		{
			return;
		}
		int selectedMusicId = m_campMusicCtrl.GetSelectedMusicId();
		if (selectedMusicId < 0)
		{
			return;
		}
		if (!m_campMusicCtrl.IsSelectedMusicUnlock())
		{
			TipWindowUITask.ShowTipWindow(ConfigDataLoader.Instance.GetConfigDataCampMusicInfo(selectedMusicId).UnlockError);
			return;
		}
		ChangeCampNetTask changeCampNetTask = new ChangeCampNetTask(selectedMusicId, p2: true);
		changeCampNetTask.EventOnStop += (Task task) =>
		{
			if (task is ChangeCampNetTask { IsNetworkError: false } changeCampNetTask2)
			{
				if (changeCampNetTask2.Result == 0)
				{
					TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_CampMusicSetSuccess);
					if (CampMapTask.IsActive)
					{
						CampMapTask.Instance.PlayCampMusic();
					}
					m_campMusicCtrl?.UpdatePanel();
					if (m_autoClose)
					{
						OnCoveredButtonClick(null);
					}
					else
					{
						StartUpdatePipeLine();
					}
				}
				else
				{
					CommonUtility.ShowErrorCodeStringInfo(changeCampNetTask2.Result);
				}
			}
			else
			{
				Debug.LogError("ChangeCampNetTask music is null or error !");
			}
		};
		changeCampNetTask.Start();
	}

	private void InitPipeLineCtx(UIIntent p1)
	{
		if (p1 is UIIntentCustom uIIntentCustom)
		{
			m_autoClose = uIIntentCustom.GetStructParam<bool>("p1");
		}
	}
}
