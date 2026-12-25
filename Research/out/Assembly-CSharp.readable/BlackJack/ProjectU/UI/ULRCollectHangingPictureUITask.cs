using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;

namespace BlackJack.ProjectU.UI;

public class ULRCollectHangingPictureUITask : UITask
{
	public const string TaskName = "ULRCollectHangingPictureUITask";

	public const string ParamKey4BoxID = "BoxID";

	private ULRCollectHangingPictureUIController m_mainUICtrl;

	private int m_boxID;

	protected override LayerDesc[] LayerDescArray => new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "ULRCollectHangingPictureUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/CollectionPrefab_ABS/CollectionPaintingExbitionUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	protected override UIControllerDesc[] UICtrlDescArray => new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_ctrlName = "ULRCollectHangingPictureUIController",
			m_attachLayerName = "ULRCollectHangingPictureUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.ULRCollectHangingPictureUIController")
		}
	};

	public ULRCollectHangingPictureUITask(string p1)
		: base("ULRCollectHangingPictureUITask")
	{
	}

	public static ULRCollectHangingPictureUITask StartUITask(int p1, UIIntent p2 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p2, "ULRCollectHangingPictureUITask");
		uIIntentReturnable.SetParam("BoxID", p1);
		if (!(UIManager.Instance.StartUITask(uIIntentReturnable, p2: true) is ULRCollectHangingPictureUITask result))
		{
			Debug.LogError("start ULRCollectHangingPictureUITask failure");
			return null;
		}
		return result;
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		InitPipeLineCtx(p1);
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		InitPipeLineCtx(p1);
		return base.OnResume(p1, p2);
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainUICtrl = m_uiCtrlArray[0] as ULRCollectHangingPictureUIController;
			m_mainUICtrl.SetButtonClickListener("m_closeButton", OnCloseBtnClicked);
		}
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainUICtrl.CreateUIProcess());
		}
		m_mainUICtrl.UpdateView(m_boxID);
	}

	private void InitPipeLineCtx(UIIntent p1)
	{
		if (p1 is UIIntentCustom uIIntentCustom)
		{
			m_boxID = uIIntentCustom.GetStructParam<int>("BoxID");
		}
	}

	private void OnCloseBtnClicked(UIControllerBase p1)
	{
		PlayUIProcess(m_mainUICtrl.CreateUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			if (m_currIntent is UIIntentReturnable { PrevTaskIntent: not null })
			{
				Pause();
				ReturnPrevUITask();
			}
			else
			{
				Stop();
			}
		});
	}
}
