using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class DialogSkipBoxUITask(string p1) : UITask(p1)
{
	private DialogSkipBoxUIController m_mainController;

	private Action m_actionOnCancel;

	private Action m_actionOnConfirm;

	private string m_titleText;

	private string m_contentText;

	private string m_confirmButtonText;

	private string m_cancelButtonText;

	private bool m_originalSkipState;

	private static string ActionOnCancelParam = "ActionOnCancelParam";

	private static string ActionOnConfirmParam = "ActionOnConfirmParam";

	private static string TitleTextParam = "TitleTextParam";

	private static string ContentTextParam = "ContentTextParam";

	private static string ComfirmButtonTextParam = "ComfirmButtonTextParam";

	private static string CancelButtonTextParam = "CancelButtonTextParam";

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "DialogSkipBoxUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/CommonPrefab_ABS/DialogSkipUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "DialogSkipBoxUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.DialogSkipBoxUIController"),
			m_ctrlName = "DialogSkipBoxUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static DialogSkipBoxUITask ShowDialogSkipBox(int p1, string p2, string p3, Action p4, Action p5)
	{
		ConfigDataSkipMessageInfo configDataSkipMessageInfo = ConfigDataLoader.Instance.GetConfigDataSkipMessageInfo(p1);
		string p6;
		string p7;
		if (configDataSkipMessageInfo == null)
		{
			p6 = ConfigDataUtils._0024thb(StringTableId.StringTableId_Error);
			p7 = "SkipMessageInfo cannot find skip message id = " + p1;
		}
		else
		{
			p6 = ConfigDataUtils._0024Shb(configDataSkipMessageInfo.TitleStrKey);
			p7 = ConfigDataUtils._0024Shb(configDataSkipMessageInfo.ContentStrKey);
		}
		return ShowDialogSkipBox(p6, p7, p2, p3, p4, p5);
	}

	private static DialogSkipBoxUITask ShowDialogSkipBox(string p1, string p2, string p3, string p4, Action p5, Action p6)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(DialogSkipBoxUITask).Name);
		uIIntentCustom.SetParam(TitleTextParam, p1);
		uIIntentCustom.SetParam(ContentTextParam, p2);
		uIIntentCustom.SetParam(ComfirmButtonTextParam, p3);
		uIIntentCustom.SetParam(CancelButtonTextParam, p4);
		uIIntentCustom.SetParam(ActionOnConfirmParam, p5);
		uIIntentCustom.SetParam(ActionOnCancelParam, p6);
		return UIManager.Instance.StartUITask(uIIntentCustom) as DialogSkipBoxUITask;
	}

	public static void CloseDialogueSkipBox()
	{
		if (UIManager.Instance.FindUITaskWithName(typeof(DialogSkipBoxUITask).Name) is DialogSkipBoxUITask dialogSkipBoxUITask)
		{
			dialogSkipBoxUITask.Pause();
		}
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		GetParamFormIntent(p1 as UIIntentCustom);
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		GetParamFormIntent(p1 as UIIntentCustom);
		return base.OnResume(p1, p2);
	}

	protected override void OnPause()
	{
		base.OnPause();
		ClearEvent();
	}

	protected override void OnStop()
	{
		base.OnStop();
		ClearEvent();
	}

	private void GetParamFormIntent(UIIntentCustom p1)
	{
		if (p1 != null)
		{
			m_actionOnCancel = p1.GetClassParam<Action>(ActionOnCancelParam);
			m_actionOnConfirm = p1.GetClassParam<Action>(ActionOnConfirmParam);
			m_titleText = p1.GetClassParam<string>(TitleTextParam);
			m_contentText = p1.GetClassParam<string>(ContentTextParam);
			m_confirmButtonText = p1.GetClassParam<string>(ComfirmButtonTextParam);
			m_cancelButtonText = p1.GetClassParam<string>(CancelButtonTextParam);
		}
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		m_mainController = m_uiCtrlArray[0] as DialogSkipBoxUIController;
		if (m_mainController != null)
		{
			m_mainController.SetButtonClickListener("m_cancelButton", OnCancelButtonClick);
			m_mainController.SetButtonClickListener("m_confirmButton", OnConfirmButtonClick);
		}
	}

	protected override void InitLayerStateOnLoadAllResCompleted()
	{
		base.InitLayerStateOnLoadAllResCompleted();
		UIUtility.SetLayerProperty(MainLayer, 149);
	}

	protected override void UpdateView()
	{
		if (MessageBox.NeedConfirm(ENMessageBoxConfirmMask.SkipDialogue))
		{
			m_mainController.UpdateInfo(m_titleText, m_contentText, m_confirmButtonText, m_cancelButtonText);
			PlayUIProcess(m_mainController.PanelShowHideUIProcessGet(p1: true));
			return;
		}
		if (m_actionOnConfirm != null)
		{
			m_actionOnConfirm();
		}
		Pause();
	}

	private void OnCancelButtonClick(UIControllerBase p1)
	{
		if (m_actionOnCancel != null)
		{
			m_actionOnCancel();
		}
		MessageBox.SetConfirmMask(ENMessageBoxConfirmMask.SkipDialogue, p2: true);
		PlayUIProcess(m_mainController.PanelShowHideUIProcessGet(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			Pause();
		});
	}

	private void OnConfirmButtonClick(UIControllerBase p1)
	{
		if (m_actionOnConfirm != null)
		{
			m_actionOnConfirm();
		}
		PlayUIProcess(m_mainController.PanelShowHideUIProcessGet(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			Pause();
		});
	}

	private void ClearEvent()
	{
		m_actionOnCancel = null;
		m_actionOnConfirm = null;
	}
}
