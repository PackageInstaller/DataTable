using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class DialogSkipBoxUITask(string _1) : UITask(_1)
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

	public static DialogSkipBoxUITask ShowDialogSkipBox(int _1, string _1, string _1, Action _1, Action _1)
	{
		ConfigDataSkipMessageInfo configDataSkipMessageInfo = ConfigDataLoader.Instance.GetConfigDataSkipMessageInfo(_1);
		string text;
		string text2;
		if (configDataSkipMessageInfo == null)
		{
			text = ConfigDataUtils._0024KGb(StringTableId.StringTableId_Error);
			text2 = "SkipMessageInfo cannot find skip message id = " + _1;
		}
		else
		{
			text = ConfigDataUtils._0024kGb(configDataSkipMessageInfo.TitleStrKey);
			text2 = ConfigDataUtils._0024kGb(configDataSkipMessageInfo.ContentStrKey);
		}
		return ShowDialogSkipBox(text, text2, _1, _1, _1, _1);
	}

	private static DialogSkipBoxUITask ShowDialogSkipBox(string _1, string _1, string _1, string _1, Action _1, Action _1)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(DialogSkipBoxUITask).Name);
		uIIntentCustom.SetParam(TitleTextParam, _1);
		uIIntentCustom.SetParam(ContentTextParam, _1);
		uIIntentCustom.SetParam(ComfirmButtonTextParam, _1);
		uIIntentCustom.SetParam(CancelButtonTextParam, _1);
		uIIntentCustom.SetParam(ActionOnConfirmParam, _1);
		uIIntentCustom.SetParam(ActionOnCancelParam, _1);
		return UIManager.Instance.StartUITask(uIIntentCustom) as DialogSkipBoxUITask;
	}

	public static void CloseDialogueSkipBox()
	{
		if (UIManager.Instance.FindUITaskWithName(typeof(DialogSkipBoxUITask).Name) is DialogSkipBoxUITask dialogSkipBoxUITask)
		{
			dialogSkipBoxUITask.Pause();
		}
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		GetParamFormIntent(_1 as UIIntentCustom);
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		GetParamFormIntent(_1 as UIIntentCustom);
		return base.OnResume(_1, _1);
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

	private void GetParamFormIntent(UIIntentCustom _1)
	{
		if (_1 != null)
		{
			m_actionOnCancel = _1.GetClassParam<Action>(ActionOnCancelParam);
			m_actionOnConfirm = _1.GetClassParam<Action>(ActionOnConfirmParam);
			m_titleText = _1.GetClassParam<string>(TitleTextParam);
			m_contentText = _1.GetClassParam<string>(ContentTextParam);
			m_confirmButtonText = _1.GetClassParam<string>(ComfirmButtonTextParam);
			m_cancelButtonText = _1.GetClassParam<string>(CancelButtonTextParam);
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
			PlayUIProcess(m_mainController.PanelShowHideUIProcessGet(_1: true));
			return;
		}
		if (m_actionOnConfirm != null)
		{
			m_actionOnConfirm();
		}
		Pause();
	}

	private void OnCancelButtonClick(UIControllerBase _1)
	{
		if (m_actionOnCancel != null)
		{
			m_actionOnCancel();
		}
		MessageBox.SetConfirmMask(ENMessageBoxConfirmMask.SkipDialogue, _1: true);
		PlayUIProcess(m_mainController.PanelShowHideUIProcessGet(_1: false), _1: true, delegate
		{
			Pause();
		});
	}

	private void OnConfirmButtonClick(UIControllerBase _1)
	{
		if (m_actionOnConfirm != null)
		{
			m_actionOnConfirm();
		}
		PlayUIProcess(m_mainController.PanelShowHideUIProcessGet(_1: false), _1: true, delegate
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
