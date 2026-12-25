using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using Sirenix.Utilities;

namespace BlackJack.ProjectU.UI;

public sealed class RecCombineUITask(string p1) : UITask(typeof(RecCombineUITask).Name)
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

	public static RecCombineUITask StartRecCombineUITask(int p1, UIIntent p2 = null, Action p3 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p2, typeof(RecCombineUITask).Name);
		uIIntentReturnable.SetParam("CardPoolId", p1);
		if (!(UIManager.Instance.StartUITask(uIIntentReturnable, p2: true, p3: false, p3) is RecCombineUITask result))
		{
			Debug.LogError("start RecCombineUITask error! ");
			return null;
		}
		return result;
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		if (p1 is UIIntentReturnable uIIntentReturnable && uIIntentReturnable.TryGetParam("CardPoolId", out var p3))
		{
			m_cardPoolId = (int)p3;
			Debug.Log("RecCombineUITask GetParam: " + m_cardPoolId);
		}
		return base.OnStart(p1, p2);
	}

	protected override void OnStop()
	{
		base.OnStop();
	}

	protected override void OnPause()
	{
		base.OnPause();
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		if (p1 is UIIntentReturnable uIIntentReturnable && uIIntentReturnable.TryGetParam("CardPoolId", out var p3))
		{
			m_cardPoolId = (int)p3;
			Debug.Log("RecCombineUITask GetParam: " + m_cardPoolId);
		}
		return base.OnResume(p1, p2);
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

	private void OnInfoClick(int p1)
	{
		CharacterAssistInfoUITask.StartTask(null, p1);
	}

	public static IEnumerable<int> GetOrderedRecCombIds(int p1)
	{
		HashSet<int> cardPoolCharIds = new HashSet<int>();
		CardPoolInfo cardPoolInfo = GameStaticVar.gamePlayer._0024cyD(p1);
		if (cardPoolInfo._0024vlb())
		{
			foreach (int item in cardPoolInfo._0024Vlb())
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
