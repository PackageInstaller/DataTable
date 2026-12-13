using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SouShenSelectCardUIController : UIControllerBase
{
	public Action ActionOnCloseBtnClick;

	public Action<int, int> ActionOnDrawCard;

	public Action<int> ActionOnCardPackPreview;

	private GameObjectPool<SouShenCardPackItemUICtrl> m_cardPackPool = new GameObjectPool<SouShenCardPackItemUICtrl>();

	private CommonCurrencyItemsUIController m_currencyCtrl;

	private Dictionary<int, ILBOperationalActivityBase> m_activityCardPoolMap = new Dictionary<int, ILBOperationalActivityBase>();

	private const int m_batchDrawCount = 5;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainState;

	[AutoBind("./Root/BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_closeBtn;

	[AutoBind("./Root/ExplainButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_explainBtn;

	[AutoBind("./Root/MiddleGroup/RightGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_rightGroupState;

	[AutoBind("./Root/MiddleGroup/RightGroup/AniState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_drawAniState;

	[AutoBind("./Root/MiddleGroup/RightGroup/TitleGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_cardPackName;

	[AutoBind("./Root/MiddleGroup/RightGroup/CardDummy", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_cardPackImg;

	[AutoBind("./Root/MiddleGroup/RightGroup/BuyOnceButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_drawOnce;

	[AutoBind("./Root/MiddleGroup/RightGroup/BuyOnceButton/ValueGroup/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_drawOnceTicketIcon;

	[AutoBind("./Root/MiddleGroup/RightGroup/BuyOnceButton/ValueGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_drawOnceTicketCount;

	[AutoBind("./Root/MiddleGroup/RightGroup/BuyFiveButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_drawBatch;

	[AutoBind("./Root/MiddleGroup/RightGroup/BuyFiveButton/ValueGroup/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_drawBatchTicketIcon;

	[AutoBind("./Root/MiddleGroup/RightGroup/BuyFiveButton/ValueGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_drawBatchTicketCount;

	[AutoBind("./Root/MiddleGroup/RightGroup/TitleGroup/ButtonGroup", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_cardPreview;

	[AutoBind("./Root/MiddleGroup/LeftScrollView/PrefabGroup/CardItem", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_cardPackProto;

	[AutoBind("./Root/MiddleGroup/LeftScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_cardPackRoot;

	[AutoBind("./Root/CurrencyRoot", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_currencyRoot;

	[AutoBind("./Root/Infogroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_openTimeRoot;

	[AutoBind("./Root/Infogroup/Text1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_openTimeText;

	public int SelectedCardPoolId { get; private set; }

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_cardPackPool.Setup(m_cardPackProto, m_cardPackRoot);
		m_currencyCtrl = GameObjectUtility.AddControllerToGameObject<CommonCurrencyItemsUIController>(m_currencyRoot);
		m_currencyCtrl.Init(2, new List<int>
		{
			ConfigDataUtils._0024mGb(ConfigableConstId.ConfigableConstId_SouShenCardCurrency),
			ConfigDataUtils._0024mGb(ConfigableConstId.ConfigableConstId_SouShenDustCurrency)
		});
		m_closeBtn.AddClickListener(() =>
		{
			if (ActionOnCloseBtnClick != null)
			{
				ActionOnCloseBtnClick();
			}
		});
		m_cardPreview.AddClickListener(OnCardPackPreview);
		m_drawOnce.AddClickListener(() =>
		{
			OnDraw(1);
		});
		m_drawBatch.AddClickListener(() =>
		{
			OnDraw(5);
		});
		m_explainBtn.AddClickListener(() =>
		{
			FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_SouShenSelectCard);
		});
	}

	public void ShowUI(List<ConfigDataSouShenSelectCardPoolInfo> _1, bool _1)
	{
		UpdateActivityCardPool(_1);
		m_cardPackPool.Deactive();
		for (int i = 0; i < _1.Count; i++)
		{
			ConfigDataSouShenSelectCardPoolInfo configDataSouShenSelectCardPoolInfo = _1.get_Item(i);
			SouShenCardPackItemUICtrl souShenCardPackItemUICtrl = m_cardPackPool.Allocate();
			ILBOperationalActivityBase iLBOperationalActivityBase = (m_activityCardPoolMap.ContainsKey(configDataSouShenSelectCardPoolInfo.ID) ? m_activityCardPoolMap.get_Item(configDataSouShenSelectCardPoolInfo.ID) : null);
			souShenCardPackItemUICtrl.FillInfo(configDataSouShenSelectCardPoolInfo, _1: false, iLBOperationalActivityBase);
			souShenCardPackItemUICtrl.ActionOnCardPackClick = OnChangeCardPool;
		}
		ConfigDataSouShenSelectCardPoolInfo configDataSouShenSelectCardPoolInfo2 = _1.FirstOrDefault();
		if (configDataSouShenSelectCardPoolInfo2 != null)
		{
			OnChangeCardPool(configDataSouShenSelectCardPoolInfo2.ID);
		}
		m_currencyCtrl.Refresh();
		if (_1)
		{
			m_mainState.SetToUIStateExtra("Show");
		}
	}

	public void CloseUI(Action _1 = null)
	{
		m_mainState.SetToUIStateExtra("Close", _1: false, _1: true, (bool flag) =>
		{
			if (flag && _1 != null)
			{
				_1();
			}
		});
	}

	private void OnChangeCardPool(int _1)
	{
		SelectedCardPoolId = _1;
		foreach (SouShenCardPackItemUICtrl item in m_cardPackPool.GetList())
		{
			item.Select = item.CardPoolId == _1;
		}
		UpdateRightGroup(_1);
	}

	public void UpdateRightGroup(int _1)
	{
		ConfigDataSouShenSelectCardPoolInfo configDataSouShenSelectCardPoolInfo = ConfigDataLoader.Instance.GetConfigDataSouShenSelectCardPoolInfo(_1);
		m_cardPackName.SetTextSafely(configDataSouShenSelectCardPoolInfo.Name);
		if (!string.IsNullOrEmpty(configDataSouShenSelectCardPoolInfo.CardPoolIcon))
		{
			m_cardPackImg.SetSpriteSafely(AssetUtility.GetSprite(configDataSouShenSelectCardPoolInfo.CardPoolIcon));
		}
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(configDataSouShenSelectCardPoolInfo.Ticket);
		m_drawOnceTicketIcon.SetSpriteSafely(AssetUtility.GetSprite(configDataItemInfo.ItemIcon));
		m_drawOnceTicketCount.SetTextSafely("x" + configDataSouShenSelectCardPoolInfo.TicketNum);
		m_drawBatchTicketIcon.SetSpriteSafely(AssetUtility.GetSprite(configDataItemInfo.ItemIcon));
		m_drawBatchTicketCount.SetTextSafely("x" + configDataSouShenSelectCardPoolInfo.TicketNum * 5);
		bool flag = m_activityCardPoolMap.ContainsKey(_1);
		m_openTimeRoot.SetActiveSafely(flag);
		if (flag)
		{
			ILBOperationalActivityBase iLBOperationalActivityBase = m_activityCardPoolMap.get_Item(_1);
			string text = UIUtility.DateTimeToStringNoYear(iLBOperationalActivityBase._0024FCe());
			string text2 = UIUtility.DateTimeToStringNoYear(iLBOperationalActivityBase._0024gCe());
			string text3 = string.Format(StringTableId.StringTableId_SouShenCardPoolOpenTimeTip.GetString(), text + " - " + text2, configDataSouShenSelectCardPoolInfo.Name);
			m_openTimeText.SetTextSafely(text3);
		}
		m_drawAniState.SetToUIStateExtra("Normal");
		m_rightGroupState.SetToUIStateExtra("Show");
	}

	public void RefreshCurrency()
	{
		m_currencyCtrl.Refresh();
	}

	public void ShowDrawAnim(Action _1)
	{
		m_drawAniState.SetToUIStateExtra("Show", _1: false, _1: true, (bool flag) =>
		{
			if (flag && _1 != null)
			{
				_1();
			}
		});
	}

	private void UpdateActivityCardPool(List<ConfigDataSouShenSelectCardPoolInfo> _1)
	{
		HashSet<int> hashSet = new HashSet<int>(_1.Select((ConfigDataSouShenSelectCardPoolInfo configDataSouShenSelectCardPoolInfo) => configDataSouShenSelectCardPoolInfo.ID));
		foreach (ILBOperationalActivityBase item in GameStaticVar.gamePlayer._0024cTD(OperationalActivityType.OperationalActivityType_SouShenSelectCard))
		{
			ConfigDataOperationalActivityInfo configDataOperationalActivityInfo = item._0024ECe();
			if (configDataOperationalActivityInfo != null && configDataOperationalActivityInfo.OperationalActivityParms.Count != 0 && hashSet.Contains(configDataOperationalActivityInfo.OperationalActivityParms.get_Item(0).P1))
			{
				int p = configDataOperationalActivityInfo.OperationalActivityParms.get_Item(0).P1;
				m_activityCardPoolMap.set_Item(p, item);
			}
		}
	}

	private void OnDraw(int _1)
	{
		if (ActionOnDrawCard != null)
		{
			ActionOnDrawCard(SelectedCardPoolId, _1);
		}
	}

	private void OnCardPackPreview()
	{
		if (ActionOnCardPackPreview != null)
		{
			ActionOnCardPackPreview(SelectedCardPoolId);
		}
	}
}
