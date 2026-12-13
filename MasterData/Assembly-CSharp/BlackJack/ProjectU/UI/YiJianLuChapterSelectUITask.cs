using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.UI;

public class YiJianLuChapterSelectUITask(string _1) : UITask(typeof(YiJianLuChapterSelectUITask).Name)
{
	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "YiJianLuChapterSelectUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/YiJianLu_ABS/YiJianLuChapterSelectUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "YiJianLuChapterSelectUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.YiJianLuChapterSelectUICtrl"),
			m_ctrlName = "YiJianLuChapterSelectUICtrl"
		}
	};

	private YiJianLuChapterSelectUICtrl m_uiCtrl;

	private YiJianLuChapterSelectUIParam m_uiParam;

	private List<ConfigDataSwordCompetitionChapterInfo> m_chapterDataList;

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static bool StartTask(YiJianLuChapterSelectUIParam _1, Action _1 = null)
	{
		string name = typeof(YiJianLuChapterSelectUITask).Name;
		UIIntentCustom uIIntentCustom = new UIIntentCustom(name);
		uIIntentCustom.SetParam("data", _1);
		if (!(UIManager.Instance.StartUITask(uIIntentCustom, _1: true, _1: false, _1) is YiJianLuChapterSelectUITask))
		{
			Debug.LogError($"start {name} error!");
			return false;
		}
		return true;
	}

	public static void Log(string _1, bool _1 = false)
	{
		if (_1)
		{
			Debug.Log($"[YiJianLuChapterSelectUITask] <color=#FF3535>{_1}</color>");
		}
		else
		{
			Debug.Log($"[YiJianLuChapterSelectUITask] {_1}");
		}
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		InitData(_1);
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		return base.OnResume(_1, _1);
	}

	protected override void OnStop()
	{
		base.OnStop();
	}

	protected override void OnPause()
	{
		base.OnPause();
	}

	protected override bool IsNeedLoadDynamicRes()
	{
		return false;
	}

	protected override List<string> CollectAllDynamicResForLoad()
	{
		return null;
	}

	protected override void InitLayerStateOnLoadAllResCompleted()
	{
		base.InitLayerStateOnLoadAllResCompleted();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		AutomationInitUIControllers();
	}

	private void AutomationInitUIControllers()
	{
		m_uiCtrl = m_uiCtrlArray[0] as YiJianLuChapterSelectUICtrl;
		if ((bool)m_uiCtrl)
		{
			m_uiCtrl.SetButtonClickListener("m_btnClose", OnCloseBtnClick);
		}
	}

	protected override void ClearAllContextAndRes()
	{
		base.ClearAllContextAndRes();
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isTaskResume || m_currPipeLineCtx.m_isInitPipeLine)
		{
			PlayUIProcess(m_uiCtrl.CreateUIProcess(_1: true));
		}
		RefreshViews();
	}

	public void OnCloseBtnClick(UIControllerBase _1)
	{
		Quit();
	}

	public void OnCardClick(UIControllerBase _1)
	{
		ConfigDataSwordCompetitionChapterInfo data = (_1 as YiJianLuChapterCard).Data;
		Debug.Log($"Click chapter {data.ID} {data.Name}");
		if (YiJianLuHelper.IsChapterUnlock(data) && m_uiParam.OnChapterSelect != null)
		{
			m_uiParam.OnChapterSelect(data.ID);
			Quit();
		}
	}

	public void InitData(UIIntent _1)
	{
		m_uiParam = (_1 as UIIntentCustom).GetClassParam<YiJianLuChapterSelectUIParam>("data");
		m_chapterDataList = YiJianLuHelper.GetDisplayChapterInfos();
	}

	public void Quit()
	{
		PlayUIProcess(m_uiCtrl.CreateUIProcess(_1: false), _1: true, delegate
		{
			Stop();
			ReturnPrevUITask();
		});
	}

	public void RefreshViews()
	{
		m_uiCtrl.ShowCards(m_chapterDataList, OnCardClick);
	}
}
