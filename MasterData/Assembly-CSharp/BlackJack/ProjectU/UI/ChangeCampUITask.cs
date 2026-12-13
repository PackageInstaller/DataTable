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

	public static ChangeCampUITask StartTask(UIIntent _1, bool _1 = false, Action _1 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(ChangeCampUITask).Name);
		uIIntentReturnable.SetParam("p1", _1);
		if (!(UIManager.Instance.StartUITask(uIIntentReturnable, _1: true, _1: false, _1) is ChangeCampUITask result))
		{
			Debug.LogError("start ChangeCampUITask error! ");
			return null;
		}
		return result;
	}

	public ChangeCampUITask(string _1)
		: base(typeof(ChangeCampUITask).Name)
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
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: true));
		}
		m_mainCtrl.UpdatePanel(flag);
		if (m_campMusicCtrl != null && m_mainCtrl.m_curTabType == ChangeCampUIController.eTabType.CampMusic)
		{
			m_campMusicCtrl.InitPanel();
		}
	}

	private void OnConfirmButtonClick(UIControllerBase _1)
	{
		if (m_mainCtrl.m_curTabType == ChangeCampUIController.eTabType.CampMusic)
		{
			OnCampMusicConfirmClick(_1);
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
									Singleton<UICameraManager>.Instance._0024xPb();
									CommonUITask.Instance.StartUnLoadUnUseAsset();
									CommonUITask.Instance.HideFadeOutLoadingFadeIn();
									CampMapTask.Instance.ShowUI();
									Singleton<EventManager>.Instance._0024RNb(EventID.Common_Change_Camp);
								});
							});
						}
						else
						{
							Singleton<EventManager>.Instance._0024RNb(EventID.Common_Change_Camp);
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

	private void OnCoveredButtonClick(UIControllerBase _1)
	{
		if (m_mainCtrl.m_curTabType == ChangeCampUIController.eTabType.CampMusic && m_campMusicCtrl != null)
		{
			m_campMusicCtrl.ResetSelection();
		}
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: false), _1: true, delegate
		{
			Pause();
		});
	}

	private void OnChangeCampTabClick(UIControllerBase _1)
	{
		if (m_mainCtrl.m_curTabType != ChangeCampUIController.eTabType.ChangeCamp)
		{
			m_mainCtrl.SwitchTab(ChangeCampUIController.eTabType.ChangeCamp);
			m_campMusicCtrl?.ResetSelection();
			m_campMusicCtrl?.UpdatePanel();
		}
	}

	private void OnCampMusicTabClick(UIControllerBase _1)
	{
		if (m_mainCtrl.m_curTabType != ChangeCampUIController.eTabType.CampMusic)
		{
			m_mainCtrl.SwitchTab(ChangeCampUIController.eTabType.CampMusic);
			m_campMusicCtrl?.InitPanel();
		}
	}

	private void OnCampMusicItemClick(CampMusicUIItemController _1)
	{
		if (_1.m_config != null)
		{
			CampMusicHelper.PlayCampMusic(_1.m_config.ID);
		}
	}

	private void OnCampMusicConfirmClick(UIControllerBase _1)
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
		ChangeCampNetTask changeCampNetTask = new ChangeCampNetTask(selectedMusicId, _1: true);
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

	private void InitPipeLineCtx(UIIntent _1)
	{
		if (_1 is UIIntentCustom uIIntentCustom)
		{
			m_autoClose = uIIntentCustom.GetStructParam<bool>("p1");
		}
	}
}
