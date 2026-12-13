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
			UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_uiStateCtrl, "Show", false, true);
			return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
		}
		return UIProcessFactory.CreateExecutorProcess(UIProcess.ProcessExecMode.Serial, (Action<bool> action) =>
		{
			action(obj: true);
		});
	}

	public UIProcess CreateDrawUIProcess()
	{
		if (m_uiStateCtrl != null)
		{
			UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_uiStateCtrl, "ShowFaster", false, true);
			return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
		}
		return UIProcessFactory.CreateExecutorProcess(UIProcess.ProcessExecMode.Serial, (Action<bool> action) =>
		{
			action(obj: true);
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

	public void UpdateInfo(int _1)
	{
		mActivityID = _1;
		mCfg = null;
		ILBEnchantmentScrollSelectOperationalActivityBase iLBEnchantmentScrollSelectOperationalActivityBase = OperateActivityUIUtil.GetActivityInfo(_1) as ILBEnchantmentScrollSelectOperationalActivityBase;
		int num = iLBEnchantmentScrollSelectOperationalActivityBase?._0024Tce() ?? 0;
		m_btnStateCtrl.SetToUIStateExtra((num > 0) ? "Free" : "Normal");
		m_freeTxt.SetTextSafely(num.ToString());
		if (iLBEnchantmentScrollSelectOperationalActivityBase != null)
		{
			int p = iLBEnchantmentScrollSelectOperationalActivityBase._0024ECe().OperationalActivityParms.get_Item(0).P1;
			mCfg = ConfigDataLoader.Instance.GetConfigDataEnchantmentScrollSelectInfo(p);
			m_txtCurTimes.text = iLBEnchantmentScrollSelectOperationalActivityBase._0024uce().ToString();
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
			m_txtCurrency.text = PlayerContext.GamePlayer._0024MOd(mCfg.NeedItems.get_Item(0).ItemId, mCfg.NeedItems.get_Item(0).ItemType).ToString();
		}
		List<BagItem> _2 = new List<BagItem>(3);
		CommonLogicUtil.ConvertDropIdToBagItemBase(mCfg.Reward, out _2);
		for (int i = 0; i < 4; i++)
		{
			BagItem it = null;
			if (_2.Count > i)
			{
				it = _2.get_Item(i);
			}
			Image image = null;
			GameObject go = null;
			switch (i)
			{
			case 0:
				go = m_goItemUp1;
				image = m_imgItemUp1;
				break;
			case 1:
				go = m_goItemUp2;
				image = m_imgItemUp2;
				break;
			case 2:
				go = m_goItemUp3;
				image = m_imgItemUp3;
				break;
			case 3:
				go = m_goItemUp4;
				image = m_imgItemUp4;
				break;
			}
			if (it == null)
			{
				go.SetActiveSafely(_1: false);
				continue;
			}
			go.SetActiveSafely(_1: true);
			ConfigDataItemInfo itemConfig = it.ItemConfig;
			if (itemConfig == null)
			{
				continue;
			}
			image.SetSpriteSafely(AssetUtility.GetSprite(itemConfig.ItemIcon));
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
		bool _3 = false;
		for (int num2 = 0; num2 < mCfg.SelectTimesRewardInfos.Count; num2++)
		{
			int dropId = mCfg.SelectTimesRewardInfos.get_Item(num2).DropId;
			int selectTimes = mCfg.SelectTimesRewardInfos.get_Item(num2).SelectTimes;
			EnScrollDrawItemGet enScrollDrawItemGet = m_itemGetPool.Refresh(num2, out _3);
			enScrollDrawItemGet.m_count.text = selectTimes.ToString();
			int num3 = 2;
			enScrollDrawItemGet.OnGetAction = null;
			if (iLBEnchantmentScrollSelectOperationalActivityBase != null)
			{
				if (iLBEnchantmentScrollSelectOperationalActivityBase._0024vce(num2))
				{
					num3 = 1;
				}
				else if (iLBEnchantmentScrollSelectOperationalActivityBase._0024uce() >= selectTimes)
				{
					num3 = 0;
					int idx = num2;
					enScrollDrawItemGet.OnGetAction = () =>
					{
						OnGetAccRwd(idx);
					};
				}
			}
			enScrollDrawItemGet.Show(dropId, num3);
		}
		m_itemGetPool.DeactiveFrom(mCfg.SelectTimesRewardInfos.Count);
	}

	public void OnClickItemUP(BagItem _1, GameObject _1)
	{
		CommonUITask.Instance.ShowItemDescView(_1.m_type, _1.m_itemId, _1);
	}

	public void OnGetAccRwd(int _1)
	{
		int _2 = 0;
		if (!PlayerContext.GamePlayer._0024lTD(_1, out _2))
		{
			TipWindowUITask.ShowTipWindow(_2, TipWindowUITask.TipType.Normal);
			return;
		}
		EnScrollDrawAccRedNetTask enScrollDrawAccRedNetTask = new EnScrollDrawAccRedNetTask(_1);
		enScrollDrawAccRedNetTask.EventOnStop += (Task task) =>
		{
			EnScrollDrawAccRedNetTask enScrollDrawAccRedNetTask2 = task as EnScrollDrawAccRedNetTask;
			if (enScrollDrawAccRedNetTask2.Result == 0)
			{
				HideTrail(_1: true);
				ShowRewardUITask.StartUITask(enScrollDrawAccRedNetTask2.rewardItems, _1: false, () =>
				{
					HideTrail(_1: false);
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

	public void HideTrail(bool _1)
	{
		m_goTrail1.SetActiveSafely(!_1);
		m_goTrail2.SetActiveSafely(!_1);
	}
}
