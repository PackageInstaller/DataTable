using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class BotGameFormationSortUITask(string _1) : UITask(typeof(BotGameFormationSortUITask).Name)
{
	private static string ParamKey_PosInfoDic = "PosInfoDic";

	private BotGameFormationSortUIController m_mainCtrl;

	private List<int> m_charList = new List<int>();

	private Dictionary<int, int> m_charIndexDic = new Dictionary<int, int>();

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "BotGameFormationSortUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/XiaZhuPrefab_ABS/XiaZhuPlayerSelectUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "BotGameFormationSortUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.BotGameFormationSortUIController"),
			m_ctrlName = "BotGameFormationSortUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static BotGameFormationSortUITask StartUITask(UIIntent _1, Dictionary<int, int> _1)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(BotGameFormationSortUITask).Name);
		uIIntentReturnable.SetParam(ParamKey_PosInfoDic, _1);
		BotGameFormationSortUITask obj = UIManager.Instance.StartUITask(uIIntentReturnable) as BotGameFormationSortUITask;
		if (obj == null)
		{
			Debug.LogError("start BotGameFormationSortUITask failed.");
		}
		return obj;
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		RegisterNetEvent();
		InitPipeLineCtx(_1);
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		InitPipeLineCtx(_1);
		return base.OnResume(_1, _1);
	}

	public override bool OnNewIntent(UIIntent _1, Action<bool> _1)
	{
		return base.OnNewIntent(_1, _1);
	}

	protected override void OnStop()
	{
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backBgButton", null);
			m_mainCtrl.SetButtonClickListener("m_confirmButton", null);
			m_mainCtrl.EventOnHeroItemClick -= OnHeroItemClick;
		}
		UnRegisterNetEvent();
		base.OnStop();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as BotGameFormationSortUIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backBgButton", OnBackButtonClick);
			m_mainCtrl.SetButtonClickListener("m_confirmButton", OnConfirmButtonClick);
			m_mainCtrl.EventOnHeroItemClick += OnHeroItemClick;
		}
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
		if (!m_currPipeLineCtx.m_isInitPipeLine && !m_currPipeLineCtx.m_isTaskResume)
		{
			return;
		}
		m_charList.Clear();
		foreach (KeyValuePair<int, int> item in m_charIndexDic)
		{
			if (item.Value != 0 && !m_charList.Contains(item.Value))
			{
				m_charList.Add(item.Value);
			}
		}
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			m_mainCtrl.InitPanel(m_charList);
		}
		m_mainCtrl.UpdatePanel(m_charIndexDic);
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: true));
		}
	}

	private void OnBackButtonClick(UIControllerBase _1)
	{
		Debug.Log("BotGameFormationSortUITask.OnBackButtonClick");
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: false), _1: true, delegate
		{
			ReturnPrevUITask();
			Pause();
		});
	}

	private void OnConfirmButtonClick(UIControllerBase _1)
	{
		Debug.Log("BotGameFormationSortUITask.OnConfirmButtonClick");
		List<int> list = new List<int>();
		list.AddRange(m_charList);
		for (int i = 0; i < m_charIndexDic.Count; i++)
		{
			if (m_charIndexDic.get_Item(i) != 0)
			{
				list.Remove(m_charIndexDic.get_Item(i));
			}
		}
		if (list.Count > 0)
		{
			for (int j = 0; j < m_charIndexDic.Count; j++)
			{
				if (list.Count == 0)
				{
					break;
				}
				if (m_charIndexDic.get_Item(j) == 0)
				{
					m_charIndexDic.set_Item(j, list.get_Item(0));
					list.RemoveAt(0);
				}
			}
		}
		Singleton<EventManager>.Instance._0024VNb(EventID.BotGame_SorFormation, m_charIndexDic);
		OnBackButtonClick(null);
	}

	private void OnHeroItemClick(int _1)
	{
		Debug.Log("BotGameFormationSortUITask.OnHeroItemClick");
		if (!m_charList.Contains(_1))
		{
			return;
		}
		bool flag = false;
		for (int i = 0; i < m_charIndexDic.Count; i++)
		{
			if (m_charIndexDic.get_Item(i) == _1)
			{
				flag = true;
				m_charIndexDic.set_Item(i, 0);
			}
		}
		if (!flag)
		{
			for (int j = 0; j < m_charIndexDic.Count; j++)
			{
				if (m_charIndexDic.get_Item(j) == 0)
				{
					m_charIndexDic.set_Item(j, _1);
					break;
				}
			}
		}
		StartUpdatePipeLine();
	}

	private void InitPipeLineCtx(UIIntent _1)
	{
		if (_1 is UIIntentCustom uIIntentCustom)
		{
			m_charIndexDic = uIIntentCustom.GetClassParam<Dictionary<int, int>>(ParamKey_PosInfoDic);
		}
	}

	private void RegisterNetEvent()
	{
	}

	private void UnRegisterNetEvent()
	{
	}
}
