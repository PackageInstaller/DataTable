using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;

namespace BlackJack.ProjectU.UI;

public class XuanYuanSelectDifficultyUITask(string p1) : UITask("XuanYuanSelectDifficultyUITask")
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

	public static void StartTask(UIIntent p1 = null)
	{
		XuanYuanSwordTowerClimbData.Instance.ResetSelectDatas();
		UIIntentReturnable p2 = new UIIntentReturnable(p1, "XuanYuanSelectDifficultyUITask");
		UIManager.Instance.StartUITask(p2, p2: true);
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

	private void OnCloseBtnClick(UIControllerBase p1)
	{
		CloseTask();
	}

	private void OnConfirmBtnClick(UIControllerBase p1)
	{
		int result = 0;
		int.TryParse(m_mainCtrl.m_difficultyTxt.text, out result);
		CloseTask();
		XuanYuanSwordTowerEvents.OnSelectDifficultyConfirm(result, m_mainCtrl.IsRestrictOpen);
	}

	private void OnSkillBtn1Click(UIControllerBase p1)
	{
		OnSkillBtnClick(0);
	}

	private void OnSkillBtn2Click(UIControllerBase p1)
	{
		OnSkillBtnClick(1);
	}

	private void OnSkillBtn3Click(UIControllerBase p1)
	{
		OnSkillBtnClick(2);
	}

	private void OnSkillBtnClick(int p1)
	{
		int result = 0;
		int.TryParse(m_mainCtrl.m_difficultyTxt.text, out result);
		(m_currIntent as UIIntentCustom).SetParam("difficulty", result);
		UIProcess p2 = m_mainCtrl.CreateUIProcess("Close");
		PlayUIProcess(p2, p2: true, (UIProcess uIProcess, bool flag) =>
		{
			if (flag)
			{
				Pause();
			}
		});
		List<int> selectRestrictIds = XuanYuanSwordTowerClimbData.Instance.SelectRestrictIds;
		int p3 = 0;
		if (selectRestrictIds != null && selectRestrictIds.Count > p1)
		{
			p3 = selectRestrictIds.get_Item(p1);
		}
		XuanYuanSelectRestrictUITask.StartTask(m_currIntent, p3);
	}

	private void CloseTask()
	{
		UIProcess p = m_mainCtrl.CreateUIProcess("Close");
		PlayUIProcess(p, p2: true, (UIProcess uIProcess, bool flag) =>
		{
			if (flag)
			{
				Pause();
			}
		});
	}
}
