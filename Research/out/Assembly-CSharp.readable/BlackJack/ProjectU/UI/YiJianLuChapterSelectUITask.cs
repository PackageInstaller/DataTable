using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.UI;

public class YiJianLuChapterSelectUITask(string p1) : UITask(typeof(YiJianLuChapterSelectUITask).Name)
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

	public static bool StartTask(YiJianLuChapterSelectUIParam p1, Action p2 = null)
	{
		string name = typeof(YiJianLuChapterSelectUITask).Name;
		UIIntentCustom uIIntentCustom = new UIIntentCustom(name);
		uIIntentCustom.SetParam("data", p1);
		if (!(UIManager.Instance.StartUITask(uIIntentCustom, p2: true, p3: false, p2) is YiJianLuChapterSelectUITask))
		{
			Debug.LogError($"start {name} error!");
			return false;
		}
		return true;
	}

	public static void Log(string p1, bool p2 = false)
	{
		if (p2)
		{
			Debug.Log($"[YiJianLuChapterSelectUITask] <color=#FF3535>{p1}</color>");
		}
		else
		{
			Debug.Log($"[YiJianLuChapterSelectUITask] {p1}");
		}
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		InitData(p1);
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		return base.OnResume(p1, p2);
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
			PlayUIProcess(m_uiCtrl.CreateUIProcess(p1: true));
		}
		RefreshViews();
	}

	public void OnCloseBtnClick(UIControllerBase p1)
	{
		Quit();
	}

	public void OnCardClick(UIControllerBase p1)
	{
		ConfigDataSwordCompetitionChapterInfo data = (p1 as YiJianLuChapterCard).Data;
		Debug.Log($"Click chapter {data.ID} {data.Name}");
		if (YiJianLuHelper.IsChapterUnlock(data) && m_uiParam.OnChapterSelect != null)
		{
			m_uiParam.OnChapterSelect(data.ID);
			Quit();
		}
	}

	public void InitData(UIIntent p1)
	{
		m_uiParam = (p1 as UIIntentCustom).GetClassParam<YiJianLuChapterSelectUIParam>("data");
		m_chapterDataList = YiJianLuHelper.GetDisplayChapterInfos();
	}

	public void Quit()
	{
		PlayUIProcess(m_uiCtrl.CreateUIProcess(p1: false), p2: true, (UIProcess p1, bool p2) =>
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
