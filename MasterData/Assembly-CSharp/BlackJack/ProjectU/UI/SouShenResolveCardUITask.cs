using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class SouShenResolveCardUITask(string _1) : UITask(typeof(SouShenResolveCardUITask).Name)
{
	private static string ParamKey_CardDic = "CardDic";

	private static string ParamKey_ActionOnClose = "ActionOnClose";

	private SouShenResolveCardUIController m_mainCtrl;

	private Dictionary<int, int> m_cardDic;

	private int m_fragmentCount;

	private int m_cardCount;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "SouShenResolveCardUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/SearchGodPrefab_ABS/SearchGodBreakDownUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "SouShenResolveCardUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.SouShenResolveCardUIController"),
			m_ctrlName = "SouShenResolveCardUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	private event Action EventOnClose;

	public static void StartUITask(UIIntent _1, Action<bool> _1 = null, Action _1 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(SouShenResolveCardUITask).Name);
		uIIntentReturnable.SetParam(ParamKey_ActionOnClose, _1);
		UIManager.Instance.StartUITaskWithPrepare(uIIntentReturnable, _1);
	}

	public static void StartUITask(UIIntent _1, Dictionary<int, int> _1, Action _1 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(SouShenResolveCardUITask).Name);
		uIIntentReturnable.SetParam(ParamKey_CardDic, _1);
		uIIntentReturnable.SetParam(ParamKey_ActionOnClose, _1);
		UIManager.Instance.StartUITask(uIIntentReturnable);
	}

	public override void PrepareForStartOrResume(UIIntent _1, Action<bool> _1)
	{
		if (_1 is UIIntentCustom && _1 != null)
		{
			SendGetInfoReq(_1, _1);
		}
	}

	private void SendGetInfoReq(UIIntent _1, Action<bool> _1 = null)
	{
		UIIntentCustom uIIntentCustom = _1 as UIIntentCustom;
		Action actionOnFinish = null;
		if (uIIntentCustom != null)
		{
			actionOnFinish = uIIntentCustom.GetClassParam<Action>(ParamKey_ActionOnClose);
		}
		Dictionary<int, int> overflowCardDic = SouShenUIUtility.GetOverflowCardDic();
		if (overflowCardDic.Count == 0)
		{
			if (_1 != null)
			{
				_1(obj: false);
			}
			if (actionOnFinish != null)
			{
				actionOnFinish();
			}
			return;
		}
		uIIntentCustom?.SetParam(ParamKey_CardDic, overflowCardDic);
		SouShenResloveCardNetTask souShenResloveCardNetTask = new SouShenResloveCardNetTask(overflowCardDic.Keys.ToList());
		souShenResloveCardNetTask.EventOnStop += (Task task) =>
		{
			SouShenResloveCardNetTask souShenResloveCardNetTask2 = task as SouShenResloveCardNetTask;
			if (souShenResloveCardNetTask2.Result != 0)
			{
				TipWindowUITask.ShowTipWindow(souShenResloveCardNetTask2.Result, TipWindowUITask.TipType.Normal);
				if (actionOnFinish != null)
				{
					actionOnFinish();
				}
			}
			Singleton<EventManager>.Instance._0024vNb(EventID.Bag_ItemChange);
			if (_1 != null)
			{
				_1(souShenResloveCardNetTask2.Result == 0);
			}
		};
		souShenResloveCardNetTask.Start();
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
			m_mainCtrl.SetButtonClickListener("m_backButton", null);
		}
		UnRegisterNetEvent();
		base.OnStop();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as SouShenResolveCardUIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", OnBackButtonClick);
		}
	}

	protected override bool IsNeedUpdateDataCache()
	{
		if (!m_currPipeLineCtx.m_isInitPipeLine)
		{
			return m_currPipeLineCtx.m_isTaskResume;
		}
		return true;
	}

	protected override void UpdateDataCache()
	{
		m_fragmentCount = 0;
		m_cardCount = 0;
		if (!m_currPipeLineCtx.m_isInitPipeLine && !m_currPipeLineCtx.m_isTaskResume)
		{
			return;
		}
		m_fragmentCount = 0;
		foreach (int key in m_cardDic.Keys)
		{
			ConfigDataSouShenCardInfo configDataSouShenCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenCardInfo(key);
			if (configDataSouShenCardInfo != null && configDataSouShenCardInfo.CardType != SouShenCardType.SouShenCardType_Character)
			{
				m_cardCount += m_cardDic.get_Item(key);
				if (configDataSouShenCardInfo.Rarity == Rarity.Rarity_SSR)
				{
					m_fragmentCount += m_cardDic.get_Item(key) * ConfigDataSouShenConstInfo.ConstValue.CardDecomposeSSR;
				}
				else if (configDataSouShenCardInfo.Rarity == Rarity.Rarity_SR)
				{
					m_fragmentCount += m_cardDic.get_Item(key) * ConfigDataSouShenConstInfo.ConstValue.CardDecomposeSR;
				}
				else if (configDataSouShenCardInfo.Rarity == Rarity.Rarity_R)
				{
					m_fragmentCount += m_cardDic.get_Item(key) * ConfigDataSouShenConstInfo.ConstValue.CardDecomposeR;
				}
			}
		}
	}

	protected override void UpdateView()
	{
		m_mainCtrl.UpdatePanel(m_cardDic, m_cardCount, m_fragmentCount);
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: true), _1: true, delegate
			{
				m_mainCtrl.ShowFragmentAni(null);
			});
		}
	}

	private void OnBackButtonClick(UIControllerBase _1)
	{
		Debug.Log("SouShenResolveCardUITask.OnBackButtonClick");
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: false), _1: true, delegate
		{
			ReturnPrevUITask();
			Pause();
			if (EventOnClose != null)
			{
				EventOnClose();
			}
		});
	}

	private void InitPipeLineCtx(UIIntent _1)
	{
		if (_1 is UIIntentCustom uIIntentCustom)
		{
			m_cardDic = uIIntentCustom.GetClassParam<Dictionary<int, int>>(ParamKey_CardDic);
			EventOnClose = null;
			EventOnClose = uIIntentCustom.GetClassParam<Action>(ParamKey_ActionOnClose);
		}
	}

	private void RegisterNetEvent()
	{
	}

	private void UnRegisterNetEvent()
	{
	}
}
