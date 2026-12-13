using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;

namespace BlackJack.ProjectU.UI;

public class ULRCollectCharacterDesignCollectionUITask : UITask
{
	public const string TaskName = "ULRCollectCharacterDesignCollectionUITask";

	public const string ParamKey4BoxID = "BoxID";

	private ULRCollectCharacterDesignCollectionUIController m_mainUICtrl;

	private int m_boxID;

	protected override LayerDesc[] LayerDescArray => new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "ULRCollectCharacterDesignCollectionUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/CollectionPrefab_ABS/CollectionIllustrationExbitionUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	protected override UIControllerDesc[] UICtrlDescArray => new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_ctrlName = "ULRCollectCharacterDesignCollectionUIController",
			m_attachLayerName = "ULRCollectCharacterDesignCollectionUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.ULRCollectCharacterDesignCollectionUIController")
		}
	};

	public ULRCollectCharacterDesignCollectionUITask(string _1)
		: base("ULRCollectCharacterDesignCollectionUITask")
	{
	}

	public static ULRCollectCharacterDesignCollectionUITask StartUITask(int _1, UIIntent _1 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, "ULRCollectCharacterDesignCollectionUITask");
		uIIntentReturnable.SetParam("BoxID", _1);
		if (!(UIManager.Instance.StartUITask(uIIntentReturnable, true) is ULRCollectCharacterDesignCollectionUITask result))
		{
			Debug.LogError("start ULRCollectCharacterDesignCollectionUITask failure");
			return null;
		}
		return result;
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		InitPipeLineCtx(_1);
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		InitPipeLineCtx(_1);
		return base.OnResume(_1, _1);
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainUICtrl = m_uiCtrlArray[0] as ULRCollectCharacterDesignCollectionUIController;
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

	private void InitPipeLineCtx(UIIntent _1)
	{
		if (_1 is UIIntentCustom uIIntentCustom)
		{
			m_boxID = uIIntentCustom.GetStructParam<int>("BoxID");
		}
	}

	private void OnCloseBtnClicked(UIControllerBase _1)
	{
		PlayUIProcess(m_mainUICtrl.CreateUIProcess(_1: false), _1: true, delegate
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
