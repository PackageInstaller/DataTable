using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class EnScrollDrawUIController : UIControllerBase
{
	public Action<ItemType, int> EventItemApproachClick;

	private ConfigDataEnchantmentScrollSelectInfo mCfg;

	private int mActivityID;

	private GameObjectPool<EnScrollDrawItemGet> m_itemGetPool = new GameObjectPool<EnScrollDrawItemGet>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_uiStateCtrl;

	[AutoBind("./Detail/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnClose;

	[AutoBind("./Detail/Detail/ButtonGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_btnStateCtrl;

	[AutoBind("./Detail/Detail/ButtonGroup/FreeButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnDrawFree;

	[AutoBind("./Detail/Detail/ButtonGroup/FreeButton/TextGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_freeTxt;

	[AutoBind("./Detail/Detail/ButtonGroup/TenTimesButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnDraw;

	[AutoBind("./Detail/Detail/ButtonGroup/TenTimesButton/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_imgCost;

	[AutoBind("./Detail/Detail/ButtonGroup/TenTimesButton/IconImage/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtCost;

	[AutoBind("./Detail/Detail/Crystal/CoinIcon", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_imgCurrency;

	[AutoBind("./Detail/Detail/Crystal/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtCurrency;

	[AutoBind("./Detail/Detail/Crystal", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnCurrency;

	[AutoBind("./Detail/Detail/BG/NowPoint/ValuText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtCurTimes;

	[AutoBind("./Detail/Detail/ScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemParentTrans;

	[AutoBind("./Detail/Detail/ScrollView/Viewport/Content/Item1", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_itemGet;

	[AutoBind("./Detail/TurnAround", AutoBindAttribute.InitState.NotInit, false)]
	public Animator mAnimator;

	[AutoBind("./Detail/BG/Rotate/Image", AutoBindAttribute.InitState.NotInit, false)]
	public TweenRot mRotTween;

	[AutoBind("./Detail/TurnAround/ItemDummy1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goItemUp1;

	[AutoBind("./Detail/TurnAround/ItemDummy2", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goItemUp2;

	[AutoBind("./Detail/TurnAround/ItemDummy3", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goItemUp3;

	[AutoBind("./Detail/TurnAround/ItemDummy4", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goItemUp4;

	[AutoBind("./Detail/TurnAround/ItemDummy1/ItemSSR/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_imgItemUp1;

	[AutoBind("./Detail/TurnAround/ItemDummy2/ItemSR/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_imgItemUp2;

	[AutoBind("./Detail/TurnAround/ItemDummy3/ItemSSR/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_imgItemUp3;

	[AutoBind("./Detail/TurnAround/ItemDummy4/ItemSR/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_imgItemUp4;

	[AutoBind("./Detail/TurnAround/Trail1", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_goTrail1;

	[AutoBind("./Detail/TurnAround/Trail2", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_goTrail2;

	public ProjectUPlayerContext PlayerContext => GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>();

	public UIProcess CreateShowUIProcess()
	{
		if (m_uiStateCtrl != null)
		{
			UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_uiStateCtrl, "Show", p3: false, p4: true);
			return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
		}
		return UIProcessFactory.CreateExecutorProcess(UIProcess.ProcessExecMode.Serial, (Action<bool> p1) =>
		{
			p1(obj: true);
		});
	}

	public UIProcess CreateDrawUIProcess()
	{
		if (m_uiStateCtrl != null)
		{
			UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_uiStateCtrl, "ShowFaster", p3: false, p4: true);
			return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
		}
		return UIProcessFactory.CreateExecutorProcess(UIProcess.ProcessExecMode.Serial, (Action<bool> p1) =>
		{
			p1(obj: true);
		});
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_itemGetPool.Setup(m_itemGet, m_itemParentTrans);
		m_btnCurrency.AddClickListener(OnClickCurrency);
	}

	public void OnClickCurrency()
	{
		if (mCfg != null && mCfg.NeedItems.Count > 0)
		{
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(mCfg.NeedItems.get_Item(0).ItemId);
			if (configDataItemInfo != null && EventItemApproachClick != null)
			{
				EventItemApproachClick(configDataItemInfo.ItemType, configDataItemInfo.ID);
			}
		}
	}

	public void UpdateInfo(int p1)
	{
		mActivityID = p1;
		mCfg = null;
		ILBEnchantmentScrollSelectOperationalActivityBase iLBEnchantmentScrollSelectOperationalActivityBase = OperateActivityUIUtil.GetActivityInfo(p1) as ILBEnchantmentScrollSelectOperationalActivityBase;
		int num = iLBEnchantmentScrollSelectOperationalActivityBase?._0024UJe() ?? 0;
		m_btnStateCtrl.SetToUIStateExtra((num > 0) ? "Free" : "Normal");
		m_freeTxt.SetTextSafely(num.ToString());
		if (iLBEnchantmentScrollSelectOperationalActivityBase != null)
		{
			int p2 = iLBEnchantmentScrollSelectOperationalActivityBase._0024Fke().OperationalActivityParms.get_Item(0).P1;
			mCfg = ConfigDataLoader.Instance.GetConfigDataEnchantmentScrollSelectInfo(p2);
			m_txtCurTimes.text = iLBEnchantmentScrollSelectOperationalActivityBase._0024vJe().ToString();
		}
		if (mCfg == null)
		{
			return;
		}
		if (mCfg.NeedItems.Count > 0)
		{
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(mCfg.NeedItems.get_Item(0).ItemId);
			if (configDataItemInfo != null)
			{
				m_imgCost.SetSpriteSafely(AssetUtility.GetSprite(configDataItemInfo.ItemIcon));
			}
			m_txtCost.text = mCfg.NeedItems.get_Item(0).Count.ToString();
			m_imgCurrency.SetSpriteSafely(AssetUtility.GetSprite(configDataItemInfo.ItemIcon));
			m_txtCurrency.text = PlayerContext.GamePlayer._0024Sud(mCfg.NeedItems.get_Item(0).ItemId, mCfg.NeedItems.get_Item(0).ItemType).ToString();
		}
		List<BagItem> p3 = new List<BagItem>(3);
		CommonLogicUtil.ConvertDropIdToBagItemBase(mCfg.Reward, out p3);
		for (int i = 0; i < 4; i++)
		{
			BagItem it = null;
			if (p3.Count > i)
			{
				it = p3.get_Item(i);
			}
			Image p4 = null;
			GameObject go = null;
			switch (i)
			{
			case 0:
				go = m_goItemUp1;
				p4 = m_imgItemUp1;
				break;
			case 1:
				go = m_goItemUp2;
				p4 = m_imgItemUp2;
				break;
			case 2:
				go = m_goItemUp3;
				p4 = m_imgItemUp3;
				break;
			case 3:
				go = m_goItemUp4;
				p4 = m_imgItemUp4;
				break;
			}
			if (it == null)
			{
				go.SetActiveSafely(p2: false);
				continue;
			}
			go.SetActiveSafely(p2: true);
			ConfigDataItemInfo itemConfig = it.ItemConfig;
			if (itemConfig == null)
			{
				continue;
			}
			p4.SetSpriteSafely(AssetUtility.GetSprite(itemConfig.ItemIcon));
			ButtonEx componentInChildren = go.GetComponentInChildren<ButtonEx>(go);
			if (componentInChildren != null)
			{
				componentInChildren.onClick.RemoveAllListeners();
				componentInChildren.AddClickListener(() =>
				{
					OnClickItemUP(it, go);
				});
			}
		}
		bool p5 = false;
		for (int num2 = 0; num2 < mCfg.SelectTimesRewardInfos.Count; num2++)
		{
			int dropId = mCfg.SelectTimesRewardInfos.get_Item(num2).DropId;
			int selectTimes = mCfg.SelectTimesRewardInfos.get_Item(num2).SelectTimes;
			EnScrollDrawItemGet enScrollDrawItemGet = m_itemGetPool.Refresh(num2, out p5);
			enScrollDrawItemGet.m_count.text = selectTimes.ToString();
			int p6 = 2;
			enScrollDrawItemGet.OnGetAction = null;
			if (iLBEnchantmentScrollSelectOperationalActivityBase != null)
			{
				if (iLBEnchantmentScrollSelectOperationalActivityBase._0024wJe(num2))
				{
					p6 = 1;
				}
				else if (iLBEnchantmentScrollSelectOperationalActivityBase._0024vJe() >= selectTimes)
				{
					p6 = 0;
					int idx = num2;
					enScrollDrawItemGet.OnGetAction = () =>
					{
						OnGetAccRwd(idx);
					};
				}
			}
			enScrollDrawItemGet.Show(dropId, p6);
		}
		m_itemGetPool.DeactiveFrom(mCfg.SelectTimesRewardInfos.Count);
	}

	public void OnClickItemUP(BagItem p1, GameObject p2)
	{
		CommonUITask.Instance.ShowItemDescView(p1.m_type, p1.m_itemId, p2);
	}

	public void OnGetAccRwd(int p1)
	{
		int p2 = 0;
		if (!PlayerContext.GamePlayer._0024Eae(p1, out p2))
		{
			TipWindowUITask.ShowTipWindow(p2, TipWindowUITask.TipType.Normal);
			return;
		}
		EnScrollDrawAccRedNetTask enScrollDrawAccRedNetTask = new EnScrollDrawAccRedNetTask(p1);
		enScrollDrawAccRedNetTask.EventOnStop += (Task task) =>
		{
			EnScrollDrawAccRedNetTask enScrollDrawAccRedNetTask2 = task as EnScrollDrawAccRedNetTask;
			if (enScrollDrawAccRedNetTask2.Result == 0)
			{
				HideTrail(p1: true);
				ShowRewardUITask.StartUITask(enScrollDrawAccRedNetTask2.rewardItems, p2: false, () =>
				{
					HideTrail(p1: false);
				});
				UpdateInfo(mActivityID);
			}
			else
			{
				CommonUtility.ShowErrorCodeStringInfo(enScrollDrawAccRedNetTask2.Result);
			}
		};
		enScrollDrawAccRedNetTask.Start();
	}

	public void HideTrail(bool p1)
	{
		m_goTrail1.SetActiveSafely(!p1);
		m_goTrail2.SetActiveSafely(!p1);
	}
}
