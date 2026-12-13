using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public sealed class SummonGiftUITask(string _1) : UITask(typeof(SummonGiftUITask).Name)
{
	private int m_cardPoolId;

	private List<SummonDropItem> m_dropItems;

	private SummonGiftUIController m_mainCtrl;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "SummonGiftLayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/SelectCardPrefab_ABS/SummonGiftPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "SummonGiftLayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.SummonGiftUIController"),
			m_ctrlName = "SummonGiftUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static SummonGiftUITask StartUITask(int _1)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(SummonGiftUITask).Name);
		uIIntentCustom.SetParam("cardPoolId", _1);
		return UIManager.Instance.StartUITask(uIIntentCustom) as SummonGiftUITask;
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
		if (!(CurrentIntent is UIIntentCustom uIIntentCustom))
		{
			Debug.LogError("CurrentIntent is not UIIntentCustom");
			return;
		}
		m_cardPoolId = uIIntentCustom.GetStructParam<int>("cardPoolId");
		m_dropItems = GetSummonDropRewards(m_cardPoolId);
	}

	protected override bool IsNeedLoadDynamicRes()
	{
		return true;
	}

	protected override List<string> CollectAllDynamicResForLoad()
	{
		List<string> list = new List<string>();
		foreach (SummonDropItem dropItem in m_dropItems)
		{
			list.Add(dropItem.bagItem.ItemConfig.ItemIcon);
		}
		return list;
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		m_mainCtrl = m_uiCtrlArray[0] as SummonGiftUIController;
		if (m_mainCtrl != null)
		{
			m_mainCtrl.ActionOnClose = OnClose;
		}
	}

	protected override void UpdateView()
	{
		CardPoolInfo cardPoolInfo = GameStaticVar.gamePlayer._0024axD(m_cardPoolId);
		List<SummonDropItem> summonDropRewards = GetSummonDropRewards(m_cardPoolId);
		m_mainCtrl.Show(summonDropRewards, SelectCardUIUtil.GetAllSelectedCountWithShare(m_cardPoolId), cardPoolInfo.Config.PresentShareGroupId);
	}

	protected override void PostUpdateView()
	{
		if (m_dropItems == null)
		{
			Debug.LogWarning("m_dropItems is null");
			Stop();
		}
	}

	public static List<SummonDropItem> GetSummonDropRewards(int _1)
	{
		List<SummonDropItem> list = new List<SummonDropItem>();
		CardPoolInfo cardPoolInfo = GameStaticVar.gamePlayer._0024axD(_1);
		if (cardPoolInfo == null)
		{
			return list;
		}
		ConfigDataPresentFormInfo configDataPresentFormInfo = ConfigDataLoader.Instance.GetConfigDataPresentFormInfo(cardPoolInfo.Config.PresentDropId);
		if (configDataPresentFormInfo == null)
		{
			return list;
		}
		int allSelectedCountWithShare = SelectCardUIUtil.GetAllSelectedCountWithShare(_1);
		foreach (PresentFormRewardInfo item in configDataPresentFormInfo.SelectTimes2RewardDropId)
		{
			int rewardDropId = item.RewardDropId;
			ConfigDataDropGroupInfo configDataDropGroupInfo = ConfigDataLoader.Instance.GetConfigDataDropGroupInfo(rewardDropId);
			List<BagItem> _2 = null;
			if (configDataDropGroupInfo != null)
			{
				CommonLogicUtil.ConvertDropIdToBagItemBase(rewardDropId, out _2);
			}
			if (_2 == null || _2.Count < 1)
			{
				Debug.LogError("rewardItems count < 1, dropId: ", rewardDropId);
			}
			else
			{
				bool flag = item.SelectCount <= allSelectedCountWithShare;
				list.Add(new SummonDropItem(item.SelectCount, _2.get_Item(0), flag));
			}
		}
		return list;
	}

	private void OnClose()
	{
		m_mainCtrl.Close(Pause);
	}
}
