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

	public static CampDialogueListTask Start(CampCharacter p1)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(CampDialogueListTask).Name);
		uIIntentCustom.SetParam("Chr", p1);
		return UIManager.Instance.StartUITask(uIIntentCustom) as CampDialogueListTask;
	}

	public static CampDialogueListTask Start(ActivityCampCharacter p1)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(CampDialogueListTask).Name);
		uIIntentCustom.SetParam("ActivityChr", p1);
		return UIManager.Instance.StartUITask(uIIntentCustom) as CampDialogueListTask;
	}

	public CampDialogueListTask(string p1)
		: base(p1)
	{
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		m_ctrl = m_uiCtrlArray[0] as CampDialogueListUICtrl;
		m_ctrl.SetButtonClickListener("m_btnQuit", OnDlgQuit);
		m_ctrl.SetButtonClickListener("m_Option1", (UIControllerBase p1) =>
		{
			OnOption(0);
		});
		m_ctrl.SetButtonClickListener("m_Option2", (UIControllerBase p1) =>
		{
			OnOption(1);
		});
		m_ctrl.SetButtonClickListener("m_Option3", (UIControllerBase p1) =>
		{
			OnOption(2);
		});
		m_ctrl.SetButtonClickListener("m_Option4", (UIControllerBase p1) =>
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

	private void PlayUIProcessSafe(UIProcess p1, Action<UIProcess, bool> p2 = null)
	{
		if (p1 != null)
		{
			PlayUIProcess(p1, p2: true, p2);
		}
	}

	private void OnDlgQuit(UIControllerBase p1)
	{
		PlayUIProcessSafe(m_ctrl.CreateCloseUIProcess(), (UIProcess uIProcess, bool flag) =>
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

	private void OnOption(int p1)
	{
		PlayUIProcessSafe(m_ctrl.CreateCloseUIProcess(), (UIProcess uIProcess, bool flag) =>
		{
			if (m_Chr != null)
			{
				CampMapTask.Instance.StopDlgListTask();
				m_Chr.OnDlgSelectRet(p1);
			}
			else if (m_ActivityChr != null)
			{
				ActivityCampMapTask.Instance.StopDlgListTask();
				m_ActivityChr.OnDlgSelectRet(p1);
			}
		});
	}
}
