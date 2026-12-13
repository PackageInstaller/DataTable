using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;

namespace BlackJack.ProjectU.UI;

public class XuanYuanSelectDifficultyUITask(string _1) : UITask("XuanYuanSelectDifficultyUITask")
{
	private XuanYuanSelectDifficultyUIController m_mainCtrl;

	private LayerDesc[] m_layers = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_isUILayer = true,
			m_layerName = "XuanYuanSelectDifficultyUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/LinkagePrefab/XuanYuanSword_ABS/XuanYuanJianDifficultPrefab.prefab"
		}
	};

	private UIControllerDesc[] m_ctrls = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "XuanYuanSelectDifficultyUILayer",
			m_attachPath = "./",
			m_ctrlName = "XuanYuanSelectDifficultyUIController",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.XuanYuanSelectDifficultyUIController")
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layers;

	protected override UIControllerDesc[] UICtrlDescArray => m_ctrls;

	public static void StartTask(UIIntent _1 = null)
	{
		XuanYuanSwordTowerClimbData.Instance.ResetSelectDatas();
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, "XuanYuanSelectDifficultyUITask");
		UIManager.Instance.StartUITask(uIIntentReturnable, true);
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		m_mainCtrl = m_uiCtrlArray[0] as XuanYuanSelectDifficultyUIController;
		m_mainCtrl.SetButtonClickListener("m_backBtn", OnCloseBtnClick);
		m_mainCtrl.SetButtonClickListener("m_closeBtn", OnCloseBtnClick);
		m_mainCtrl.SetButtonClickListener("m_confirmBtn", OnConfirmBtnClick);
		m_mainCtrl.SetButtonClickListener("m_skillBtn1", OnSkillBtn1Click);
		m_mainCtrl.SetButtonClickListener("m_skillBtn2", OnSkillBtn2Click);
		m_mainCtrl.SetButtonClickListener("m_skillBtn3", OnSkillBtn3Click);
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			m_mainCtrl.m_stateCtrl.SetToUIStateExtra("Show");
		}
		UIIntentCustom uIIntentCustom = m_currIntent as UIIntentCustom;
		m_mainCtrl.UpdateView(uIIntentCustom.GetStructParam<int>("difficulty"));
	}

	private void OnCloseBtnClick(UIControllerBase _1)
	{
		CloseTask();
	}

	private void OnConfirmBtnClick(UIControllerBase _1)
	{
		int result = 0;
		int.TryParse(m_mainCtrl.m_difficultyTxt.text, out result);
		CloseTask();
		XuanYuanSwordTowerEvents.OnSelectDifficultyConfirm(result, m_mainCtrl.IsRestrictOpen);
	}

	private void OnSkillBtn1Click(UIControllerBase _1)
	{
		OnSkillBtnClick(0);
	}

	private void OnSkillBtn2Click(UIControllerBase _1)
	{
		OnSkillBtnClick(1);
	}

	private void OnSkillBtn3Click(UIControllerBase _1)
	{
		OnSkillBtnClick(2);
	}

	private void OnSkillBtnClick(int _1)
	{
		int result = 0;
		int.TryParse(m_mainCtrl.m_difficultyTxt.text, out result);
		(m_currIntent as UIIntentCustom).SetParam("difficulty", result);
		UIProcess uIProcess = m_mainCtrl.CreateUIProcess("Close");
		PlayUIProcess(uIProcess, _1: true, (UIProcess uIProcess2, bool flag) =>
		{
			if (flag)
			{
				Pause();
			}
		});
		List<int> selectRestrictIds = XuanYuanSwordTowerClimbData.Instance.SelectRestrictIds;
		int num = 0;
		if (selectRestrictIds != null && selectRestrictIds.Count > _1)
		{
			num = selectRestrictIds.get_Item(_1);
		}
		XuanYuanSelectRestrictUITask.StartTask(m_currIntent, num);
	}

	private void CloseTask()
	{
		UIProcess uIProcess = m_mainCtrl.CreateUIProcess("Close");
		PlayUIProcess(uIProcess, _1: true, (UIProcess uIProcess2, bool flag) =>
		{
			if (flag)
			{
				Pause();
			}
		});
	}
}
