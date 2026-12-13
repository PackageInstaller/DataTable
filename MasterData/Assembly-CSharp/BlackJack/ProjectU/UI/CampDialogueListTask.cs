using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.ActivityCamp;
using BlackJack.ProjectU.Camp;

namespace BlackJack.ProjectU.UI;

public class CampDialogueListTask : UITask
{
	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "DialogueListLayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/CampPrefab_ABS/CampMultiEventSelectPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "DialogueListLayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.CampDialogueListUICtrl"),
			m_ctrlName = "CampDialogueListUICtrl"
		}
	};

	public CampDialogueListUICtrl m_ctrl;

	public CampCharacter m_Chr;

	public ActivityCampCharacter m_ActivityChr;

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static CampDialogueListTask Start(CampCharacter _1)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(CampDialogueListTask).Name);
		uIIntentCustom.SetParam("Chr", _1);
		return UIManager.Instance.StartUITask(uIIntentCustom) as CampDialogueListTask;
	}

	public static CampDialogueListTask Start(ActivityCampCharacter _1)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(CampDialogueListTask).Name);
		uIIntentCustom.SetParam("ActivityChr", _1);
		return UIManager.Instance.StartUITask(uIIntentCustom) as CampDialogueListTask;
	}

	public CampDialogueListTask(string _1)
		: base(_1)
	{
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		m_ctrl = m_uiCtrlArray[0] as CampDialogueListUICtrl;
		m_ctrl.SetButtonClickListener("m_btnQuit", OnDlgQuit);
		m_ctrl.SetButtonClickListener("m_Option1", delegate
		{
			OnOption(0);
		});
		m_ctrl.SetButtonClickListener("m_Option2", delegate
		{
			OnOption(1);
		});
		m_ctrl.SetButtonClickListener("m_Option3", delegate
		{
			OnOption(2);
		});
		m_ctrl.SetButtonClickListener("m_Option4", delegate
		{
			OnOption(3);
		});
	}

	protected override void OnLoadAllResCompleted()
	{
		m_Chr = (m_currIntent as UIIntentCustom).GetClassParam<CampCharacter>("Chr");
		m_ActivityChr = (m_currIntent as UIIntentCustom).GetClassParam<ActivityCampCharacter>("ActivityChr");
		base.OnLoadAllResCompleted();
	}

	protected override void UpdateView()
	{
		if (m_Chr != null)
		{
			m_ctrl.Show(m_Chr);
		}
		else if (m_ActivityChr != null)
		{
			m_ctrl.ShowActivity(m_ActivityChr);
		}
	}

	private void PlayUIProcessSafe(UIProcess _1, Action<UIProcess, bool> _1 = null)
	{
		if (_1 != null)
		{
			PlayUIProcess(_1, _1: true, _1);
		}
	}

	private void OnDlgQuit(UIControllerBase _1)
	{
		PlayUIProcessSafe(m_ctrl.CreateCloseUIProcess(), delegate
		{
			if (m_Chr != null)
			{
				CampMapTask.Instance.StopDlgListTask();
				m_Chr.OnDlgSelectRet(-1);
			}
			else if (m_ActivityChr != null)
			{
				ActivityCampMapTask.Instance.StopDlgListTask();
				m_ActivityChr.OnDlgSelectRet(-1);
			}
		});
	}

	private void OnOption(int _1)
	{
		PlayUIProcessSafe(m_ctrl.CreateCloseUIProcess(), delegate
		{
			if (m_Chr != null)
			{
				CampMapTask.Instance.StopDlgListTask();
				m_Chr.OnDlgSelectRet(_1);
			}
			else if (m_ActivityChr != null)
			{
				ActivityCampMapTask.Instance.StopDlgListTask();
				m_ActivityChr.OnDlgSelectRet(_1);
			}
		});
	}
}
