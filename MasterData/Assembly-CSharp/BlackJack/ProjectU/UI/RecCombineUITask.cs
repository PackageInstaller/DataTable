using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using Sirenix.Utilities;

namespace BlackJack.ProjectU.UI;

public sealed class RecCombineUITask(string _1) : UITask(typeof(RecCombineUITask).Name)
{
	private const string CardPoolId = "CardPoolId";

	private int m_cardPoolId;

	private List<int> m_recCombineGroup = new List<int>();

	private RecCombineUIController m_mainCtrl;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "SelectCardRecCombine",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/SelectCardPrefab_ABS/BannerPrefab/Wish_TuijianPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "SelectCardRecCombine",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.RecCombineUIController"),
			m_ctrlName = "RecCombineUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static RecCombineUITask StartRecCombineUITask(int _1, UIIntent _1 = null, Action _1 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(RecCombineUITask).Name);
		uIIntentReturnable.SetParam("CardPoolId", _1);
		if (!(UIManager.Instance.StartUITask(uIIntentReturnable, _1: true, _1: false, _1) is RecCombineUITask result))
		{
			Debug.LogError("start RecCombineUITask error! ");
			return null;
		}
		return result;
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		if (_1 is UIIntentReturnable uIIntentReturnable && uIIntentReturnable.TryGetParam("CardPoolId", out var _2))
		{
			m_cardPoolId = (int)_2;
			Debug.Log("RecCombineUITask GetParam: " + m_cardPoolId);
		}
		return base.OnStart(_1, _1);
	}

	protected override void OnStop()
	{
		base.OnStop();
	}

	protected override void OnPause()
	{
		base.OnPause();
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		if (_1 is UIIntentReturnable uIIntentReturnable && uIIntentReturnable.TryGetParam("CardPoolId", out var _2))
		{
			m_cardPoolId = (int)_2;
			Debug.Log("RecCombineUITask GetParam: " + m_cardPoolId);
		}
		return base.OnResume(_1, _1);
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
		m_recCombineGroup = GetOrderedRecCombIds(m_cardPoolId).ToList();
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
		m_mainCtrl = m_uiCtrlArray[0] as RecCombineUIController;
		if (m_mainCtrl != null)
		{
			m_mainCtrl.actionOnClose = OnCloseClick;
			m_mainCtrl.actionOnInfo = OnInfoClick;
		}
	}

	protected override void UpdateView()
	{
		m_mainCtrl.ShowRecGroups(m_recCombineGroup);
	}

	protected override void PostUpdateView()
	{
	}

	private void OnCloseClick()
	{
		m_mainCtrl.Close(Pause);
	}

	private void OnInfoClick(int _1)
	{
		CharacterAssistInfoUITask.StartTask(null, _1);
	}

	public static IEnumerable<int> GetOrderedRecCombIds(int _1)
	{
		HashSet<int> cardPoolCharIds = new HashSet<int>();
		CardPoolInfo cardPoolInfo = GameStaticVar.gamePlayer._0024axD(_1);
		if (cardPoolInfo._0024pKb())
		{
			foreach (int item in cardPoolInfo._0024PKb())
			{
				ConfigDataCardItemsInfo configDataCardItemsInfo = ConfigDataLoader.Instance.GetConfigDataCardItemsInfo(item);
				if (configDataCardItemsInfo != null && configDataCardItemsInfo.CardItems.Count != 0)
				{
					cardPoolCharIds.Add(configDataCardItemsInfo.CardItems.get_Item(0).ItemId);
				}
			}
		}
		else
		{
			cardPoolCharIds.AddRange(cardPoolInfo.Config.HeroPreview);
		}
		return from keyValuePair in ConfigDataLoader.Instance.GetAllConfigDataRecommendCombineInfo()
			where keyValuePair.Value.RecHeroList.Intersect(cardPoolCharIds).Count() >= keyValuePair.Value.ContainHeroMinCount
			select keyValuePair.Key;
	}
}
