using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.UI;

public class YunShanPuzzleUITask(string p1) : UITask(typeof(YunShanPuzzleUITask).Name)
{
	private static string ParamKeyPuzzleId = "PuzzleId";

	private static string ParamKeyOnEndAction = "OnEndAction";

	private YunShanPuzzleUIController m_mainCtrl;

	private ConfigDataYunShanPuzzleInfo m_puzzleInfo;

	private Action<bool> m_onEndAction;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "YunShanPuzzleUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/XuanYuanJianPrefab_ABS/XYJDecryptSelectPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "YunShanPuzzleUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.YunShanPuzzleUIController"),
			m_ctrlName = "YunShanPuzzleUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static void StartUITask(int p1, Action<bool> p2)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(YunShanPuzzleUITask).Name);
		uIIntentCustom.SetParam(ParamKeyPuzzleId, p1);
		uIIntentCustom.SetParam(ParamKeyOnEndAction, p2);
		UIManager.Instance.StartUITask(uIIntentCustom, p2: true);
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		m_mainCtrl = m_uiCtrlArray[0] as YunShanPuzzleUIController;
		m_mainCtrl.SetButtonClickListener("m_closeButton", OnClickClose);
		m_mainCtrl.EventOnChooseOption += OnChooseOption;
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainCtrl.CreateUIProcess(p1: true), p2: true, (UIProcess p1, bool p2) =>
			{
				if (m_puzzleInfo.PreDialogId > 0)
				{
					DialogUITask.StartDialogUITask(m_puzzleInfo.PreDialogId);
				}
			});
		}
		m_mainCtrl.UpdateView(m_puzzleInfo);
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		InitFromIntent(p1);
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		InitFromIntent(p1);
		return base.OnResume(p1, p2);
	}

	private void InitFromIntent(UIIntent p1)
	{
		if (p1 is UIIntentCustom uIIntentCustom)
		{
			int structParam = uIIntentCustom.GetStructParam<int>(ParamKeyPuzzleId);
			m_puzzleInfo = ConfigDataLoader.Instance.GetConfigDataYunShanPuzzleInfo(structParam);
			m_onEndAction = uIIntentCustom.GetClassParam<Action<bool>>(ParamKeyOnEndAction);
		}
	}

	private void OnClickClose(UIControllerBase p1)
	{
		PlayUIProcess(m_mainCtrl.CreateUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			Pause();
			if (m_onEndAction != null)
			{
				m_onEndAction(obj: false);
			}
		});
	}

	private void OnChooseOption(bool p1)
	{
		if ((p1 && m_puzzleInfo.SuccessDialogId > 0) || (!p1 && m_puzzleInfo.FailDialogId > 0))
		{
			DialogUITask.StartDialogUITask(p1 ? m_puzzleInfo.SuccessDialogId : m_puzzleInfo.FailDialogId, DialogCallType.Normal, (int num) =>
			{
				OnClickClose(null);
				if (m_onEndAction != null)
				{
					m_onEndAction(p1);
				}
			});
		}
		else
		{
			OnClickClose(null);
			if (m_onEndAction != null)
			{
				m_onEndAction(p1);
			}
		}
	}
}
