using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class BotGameAssistLogUITask : UITask
{
	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "BotGameAssistLogUITaskLayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/XiaZhuPrefab_ABS/KuiXingThanksUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "BotGameAssistLogUITaskLayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.BotGameAssistLogUICtrl"),
			m_ctrlName = ""
		}
	};

	private BotGameAssistLogUICtrl m_mainCtrl;

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static BotGameAssistLogUITask StartTask(UIIntent _1 = null, Action<bool> _1 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, "BotGameAssistLogUITask");
		return UIManager.Instance.StartUITask(uIIntentReturnable, _1: false, _1: false, null, _1) as BotGameAssistLogUITask;
	}

	public BotGameAssistLogUITask(string _1)
		: base("BotGameAssistLogUITask")
	{
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		m_mainCtrl = m_uiCtrlArray[0] as BotGameAssistLogUICtrl;
		m_mainCtrl.SetButtonClickListener("m_closeButton", OnCloseClick);
	}

	protected override void ClearAllContextAndRes()
	{
		base.ClearAllContextAndRes();
	}

	protected override void UpdateView()
	{
		PlayUIProcess(m_mainCtrl.CreateUIProcess(_1: true));
		m_mainCtrl.UpdateView();
	}

	private void OnCloseClick(UIControllerBase _1)
	{
		List<BotGameAidLogInfo> list = GameStaticVar.gamePlayer._0024aKD();
		if (!list.IsNullOrEmpty())
		{
			LocalUserConfigData data = LocalUserConfig.Instance.Data;
			ulong num = list.get_Item(0).Id + 1;
			if (data.BotGameAssistLogRecord.lastId != num)
			{
				data.BotGameAssistLogRecord.lastId = num;
				LocalUserConfig.Instance.Save();
			}
		}
		PlayUIProcess(m_mainCtrl.CreateUIProcess(_1: false), _1: true, delegate
		{
			Pause();
		});
	}
}
