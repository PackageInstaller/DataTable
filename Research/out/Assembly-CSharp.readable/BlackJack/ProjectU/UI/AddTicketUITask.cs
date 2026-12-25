using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class AddTicketUITask : UITask
{
	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "AddTicketUILayer",
			m_layerResPath = ConstDefine.m_addTicketUIResPath,
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "AddTicketUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.AddTicketUIController"),
			m_ctrlName = "AddTicketUIController"
		}
	};

	private AddTicketUIController m_mainCtrl;

	private AddTicketContext m_context;

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static AddTicketUITask StartTask(AddTicketContext p1)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(AddTicketUITask).Name);
		uIIntentCustom.SetParam("context", p1);
		if (!(UIManager.Instance.StartUITask(uIIntentCustom, p2: true) is AddTicketUITask result))
		{
			Debug.LogError("start AddTicketUITask error! ");
			return null;
		}
		return result;
	}

	public AddTicketUITask(string p1)
		: base(p1)
	{
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		AnalyzeIntent(p1 as UIIntentCustom);
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		AnalyzeIntent(p1 as UIIntentCustom);
		return base.OnResume(p1, p2);
	}

	private void AnalyzeIntent(UIIntentCustom p1)
	{
		m_context = p1.GetClassParam<AddTicketContext>("context");
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		m_mainCtrl = m_uiCtrlArray[0] as AddTicketUIController;
		if (m_mainCtrl != null)
		{
			m_mainCtrl.actionOnCloseBtnClicked = OnCloseBtnClicked;
			m_mainCtrl.actionOnAddBtnClicked = OnAddBtnClicked;
		}
	}

	protected override void ClearAllContextAndRes()
	{
		base.ClearAllContextAndRes();
		if (m_mainCtrl != null)
		{
			m_mainCtrl.actionOnCloseBtnClicked = null;
			m_mainCtrl.actionOnAddBtnClicked = null;
		}
	}

	protected override void InitLayerStateOnLoadAllResCompleted()
	{
		base.InitLayerStateOnLoadAllResCompleted();
		UIUtility.SetLayerProperty(MainLayer, 100);
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			m_mainCtrl.PlayShow();
		}
		m_mainCtrl.UpdateView(m_context);
	}

	private void OnAddBtnClicked()
	{
		ItemUseNetTask netTask = new ItemUseNetTask(m_context.itemId, ItemType.ItemType_Item, m_context.needItemCount);
		netTask.EventOnStop += (Task p1) =>
		{
			if (!netTask.IsNetworkError && netTask.Result == 0)
			{
				Singleton<EventManager>.Instance._0024BOb(EventID.UnchartedSweepComplete, (int)m_context.secretsType);
				m_mainCtrl.PlayClose(Pause);
			}
			else
			{
				CommonUtility.ShowErrorCodeStringInfo(netTask.Result);
				m_mainCtrl.ResetClickState();
			}
		};
		netTask.Start();
	}

	private void OnCloseBtnClicked()
	{
		m_mainCtrl.PlayClose(Pause);
	}
}
