using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using Google.Protobuf.Collections;

namespace BlackJack.ProjectU.UI;

public class XuanYuanSelectRestrictUITask(string _1) : UITask("XuanYuanSelectRestrictUITask")
{
	private List<int> m_originRestrictLst = new List<int>();

	private XuanYuanSelectRestrictUIController m_mainCtrl;

	private LayerDesc[] m_layers = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_isUILayer = true,
			m_layerName = "XuanYuanSelectRestrictUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/LinkagePrefab/XuanYuanSword_ABS/XuanYuanJianRestrictionPrefab.prefab"
		}
	};

	private UIControllerDesc[] m_ctrls = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "XuanYuanSelectRestrictUILayer",
			m_attachPath = "./",
			m_ctrlName = "XuanYuanSelectRestrictUIController",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.XuanYuanSelectRestrictUIController")
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layers;

	protected override UIControllerDesc[] UICtrlDescArray => m_ctrls;

	public static void StartTask(UIIntent _1 = null, int _1 = 0)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, "XuanYuanSelectRestrictUITask");
		uIIntentReturnable.SetParam("selectrestrict", _1);
		UIManager.Instance.StartUITask(uIIntentReturnable);
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		m_mainCtrl = m_uiCtrlArray[0] as XuanYuanSelectRestrictUIController;
		m_mainCtrl.SetButtonClickListener("m_backBtn", OnCloseBtnClick);
		m_mainCtrl.SetButtonClickListener("m_closeBtn", OnCloseBtnClick);
		m_mainCtrl.SetButtonClickListener("m_close2Btn", OnCloseBtnClick);
		m_mainCtrl.SetButtonClickListener("m_confirmBtn", OnConfirmBtnClick);
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			m_mainCtrl.m_stateCtrl.SetToUIStateExtra("Show");
			List<int> selectRestrictIds = XuanYuanSwordTowerClimbData.Instance.SelectRestrictIds;
			m_originRestrictLst.Clear();
			if (selectRestrictIds != null)
			{
				m_originRestrictLst.AddRange(selectRestrictIds);
			}
		}
		int structParam = (m_currIntent as UIIntentCustom).GetStructParam<int>("selectrestrict");
		RepeatedField<int> repeatedField = ConfigDataLoader.Instance.GetConfigDataClimbTowerGameInfo(XuanYuanSwordTowerClimbData.Instance.TowerId)?.Limitators;
		structParam = ((structParam == 0 && repeatedField != null && repeatedField.Count > 0) ? repeatedField.ElementAt(0) : structParam);
		m_mainCtrl.UpdateView(repeatedField, structParam);
	}

	private void OnCloseBtnClick(UIControllerBase _1)
	{
		XuanYuanSwordTowerClimbData.Instance.SetRestrictIds(m_originRestrictLst);
		CloseTask();
	}

	private void OnConfirmBtnClick(UIControllerBase _1)
	{
		CloseTask();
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
		ReturnPrevUITask();
	}
}
