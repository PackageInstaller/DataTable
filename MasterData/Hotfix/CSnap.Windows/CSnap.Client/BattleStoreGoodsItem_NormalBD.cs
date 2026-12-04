using System;
using CSnap.Core;
using CSnap.UIFramework;
using CustomGamePlay;
using Entitas;
using Model;
using UnityEngine;
using cfg.client;

namespace CSnap.Client;

public class BattleStoreGoodsItem_NormalBD : AUIItemView
{
	private const string WearIconPath = "Assets/GameRes/UI/Battle/Atlas/Store/Icon_Com_Chip.png";

	private const string SwitchIconPath = "Assets/GameRes/UI/Battle/Atlas/Store/Icon_Com_Switch.png";

	private const string Ani_BDGoodsRefreshName = "Ani_NormalBDGoodsItem_Re";

	private const string Ani_BDGoodsPreorderName = "Ani_NormalBDGoodsItem_Yugou";

	private const string Ani_BtnBuyNormalName = "Ani_BattleStore_BtnBuyNormal";

	private const string Ani_BtnBuyGreyName = "Ani_BattleStore_BtnBuyGrey";

	private float BtnRespInterval = 0.5f;

	public MonoNormalBDGoodsItem monoData;

	private ModelBattleStore _modelStore;

	private bool isInit;

	private UIButton btn_self;

	private Animation ani_self;

	private BDNormalCardItem _bdNormalCardItem;

	private int m_index;

	private GoodsInfo m_data;

	private GameStore m_config;

	private bool isRef;

	private bool isPre;

	private bool _isDisable;

	private bool _isCurrencyEnough;

	private bool _isReplace;

	private bool _isPreorder;

	private bool _inPreAniStat;

	private uint _lastBtnRespFrame;

	private const float ClickThreshold = 0.3f;

	private int comboClickTimes = 5;

	private bool checkComboClick;

	private int clickCount;

	private float lastClickTime;

	private Color32 ff4343 = new Color32(byte.MaxValue, 67, 67, byte.MaxValue);

	protected override void OnInit()
	{
		base.OnInit();
		if (monoData == null)
		{
			monoData = GetComponent<MonoNormalBDGoodsItem>();
			ani_self = transform.GetComponent<Animation>();
			btn_self = monoData.btnGoods;
			_bdNormalCardItem = monoData.transBDNormalCardItem.GetComponent<BDNormalCardItem>();
			_bdNormalCardItem.BindUI();
		}
		if (!isInit)
		{
			isInit = true;
			btn_self.onClick.AddListener(OnClickBD);
			monoData.btnPurchase.onClick.AddListener(OnClickPurchase);
		}
	}

	protected override void OnClose()
	{
		base.OnClose();
		ResetAni();
	}

	protected override void OnClear()
	{
		base.OnClear();
		if (isInit)
		{
			isInit = false;
			btn_self.onClick.RemoveListener(OnClickBD);
			btn_self.doubleClickCb = null;
			monoData.btnPurchase.onClick.RemoveListener(OnClickPurchase);
		}
	}

	private void OnClickBD()
	{
		if (m_data.actuaId == 0)
		{
			return;
		}
		bool flag = ModelFacade4Battle.GetModel<ModelBattleStore>().SelectGoods(m_data.goodsType, m_index);
		Debug.LogFormat($"[InGame][Store] OnClickBD:{m_data.actuaId} --- weight:{m_data.weight}");
		if (!flag && MonoSingleton<GameSettingManager>.Instance.s_BDStoreDoubleClickEnabled == 1)
		{
			OnClickPurchase();
		}
		else
		{
			if (!checkComboClick)
			{
				return;
			}
			float time = Time.time;
			if (time - lastClickTime <= 0.3f)
			{
				clickCount++;
				if (clickCount >= comboClickTimes)
				{
					if (MonoSingleton<GameSettingManager>.Instance.s_BDStoreDoubleClickEnabled == 0)
					{
						MonoSingleton<GameSettingManager>.Instance.s_BDStoreDoubleClickEnabled = 1;
						OnClickPurchase();
					}
					_modelStore.SetComboClickDisable();
					checkComboClick = false;
				}
			}
			else
			{
				clickCount = 1;
			}
			lastClickTime = time;
		}
	}

	private void OnClickPurchase()
	{
		if (!_isDisable)
		{
			if (!((float)(MonoSingleton<UIViewManager>.Instance.GetWorld().CommandFrame - _lastBtnRespFrame) * MonoSingleton<UIViewManager>.Instance.GetWorld().ConstantCommandFrameInterval < BtnRespInterval))
			{
				if (_isPreorder)
				{
					SendCancelPreorderMsg();
				}
				else if (_isReplace)
				{
					Signals.Get<BattleStoreSwitchSignal>().Dispatch(m_index, m_data);
				}
				else
				{
					SendPurchaseMsg();
				}
			}
		}
		else
		{
			MonoSingleton<UIViewManager>.Instance.ShowMessageTips(12072uL);
		}
	}

	public void ShowEmpty()
	{
	}

	public void ShowItemView(int index, GoodsInfo goodsInfo, int roleBaseId, bool isReplace, bool isPreorder, Func<int, bool> suitTagFunc = null)
	{
		if (!isInit)
		{
			Init();
		}
		m_index = index;
		isRef = m_data.actuaId != goodsInfo.actuaId;
		isPre = false;
		m_data = goodsInfo;
		m_config = PbConfigManager.GetTables().TbGameStore.Get(goodsInfo.goodsId);
		_bdNormalCardItem.SetData(goodsInfo.actuaId, roleBaseId, suitTagFunc);
		UITextMeshPro txtCost = monoData.txtCost;
		int itemPrice = m_config.ItemPrice;
		txtCost.SetText(itemPrice.ToString());
		UITextMeshPro txtCostDisable = monoData.txtCostDisable;
		itemPrice = m_config.ItemPrice;
		txtCostDisable.SetText(itemPrice.ToString());
		SetBtnState(isReplace, isPreorder);
		SetSelected(isSelected: false);
		CheckCurrencyEnough(0, force: true);
		if (_modelStore == null)
		{
			_modelStore = ModelFacade4Battle.GetModel<ModelBattleStore>();
		}
		checkComboClick = false;
		if (_modelStore != null)
		{
			comboClickTimes = _modelStore.GetComboClickCheckTimes();
			if (comboClickTimes > 0)
			{
				checkComboClick = true;
			}
		}
		btn_self.isDoubleClick = MonoSingleton<GameSettingManager>.Instance.s_BDStoreDoubleClickEnabled > 0;
	}

	public bool CheckCurrencyEnough(int currency, bool force = false)
	{
		bool flag = false;
		if (m_data.goodsId > 0 && m_config.ItemPrice > 0)
		{
			flag = currency >= m_config.ItemPrice;
		}
		if (force || _isCurrencyEnough != flag)
		{
			_isCurrencyEnough = flag;
			RefreshBtnStat();
		}
		return _isCurrencyEnough;
	}

	private void RefreshBtnStat()
	{
		UIUtils.SetActive(monoData.goBgNormal, !_isDisable);
		UIUtils.SetActive(monoData.goBgDisable, _isDisable);
		if (_isDisable)
		{
			monoData.txtBuyDisable.SetText(12084uL);
			return;
		}
		UIUtils.SetActive(monoData.imgBgCancel.gameObject, _isPreorder);
		if (_isCurrencyEnough)
		{
			monoData.txtCost.color = Color.white;
		}
		else
		{
			monoData.txtCost.color = ff4343;
		}
		if (_isCurrencyEnough)
		{
			if (_isReplace)
			{
				monoData.txtBuy.SetText(12096uL);
			}
			else
			{
				monoData.txtBuy.SetText(12084uL);
			}
		}
		else if (_isPreorder)
		{
			monoData.txtBuy.SetText(12079uL);
		}
		else if (_isReplace)
		{
			monoData.txtBuy.SetText(12077uL);
		}
		else
		{
			monoData.txtBuy.SetText(12078uL);
		}
	}

	public void SetSelected(bool isSelected)
	{
		UIUtils.SetActive(monoData.goSelect, isSelected);
	}

	public void SetDisable(bool isDisable)
	{
		_isDisable = isDisable;
		RefreshBtnStat();
	}

	public void SetBtnState(bool isReplace, bool isPreorder)
	{
		_isReplace = isReplace;
		if (_isPreorder != isPreorder)
		{
			_isPreorder = isPreorder;
			isPre = _isPreorder;
			DoRefreshAni();
		}
		_bdNormalCardItem.SetPreorder(_isPreorder);
		RefreshBtnStat();
	}

	public void SetBtnState(bool isReplace)
	{
		_isReplace = isReplace;
		RefreshBtnStat();
	}

	public void SetTagState(Func<int, bool> suitTagFunc)
	{
		_bdNormalCardItem.RefreshTagStat(suitTagFunc);
	}

	public void DoRefreshAni(bool showAni = true)
	{
		if (!showAni)
		{
			ResetAni();
			return;
		}
		if (!_isPreorder && ani_self.IsPlaying("Ani_NormalBDGoodsItem_Yugou"))
		{
			ani_self.Stop();
			_inPreAniStat = false;
		}
		if (isRef)
		{
			isRef = false;
			ani_self.get_Item("Ani_NormalBDGoodsItem_Re").enabled = true;
			ani_self.get_Item("Ani_NormalBDGoodsItem_Re").time = 0f;
			ani_self.Sample();
			ani_self.Play("Ani_NormalBDGoodsItem_Re");
			_inPreAniStat = false;
		}
		else if (isPre)
		{
			isPre = false;
			ani_self.get_Item("Ani_NormalBDGoodsItem_Yugou").enabled = true;
			ani_self.get_Item("Ani_NormalBDGoodsItem_Yugou").time = 0f;
			ani_self.Sample();
			ani_self.Play("Ani_NormalBDGoodsItem_Yugou");
			_inPreAniStat = true;
		}
		_lastBtnRespFrame = MonoSingleton<UIViewManager>.Instance.GetWorld().CommandFrame;
	}

	private void ResetAni()
	{
		if (_inPreAniStat)
		{
			ani_self.get_Item("Ani_NormalBDGoodsItem_Yugou").enabled = true;
			ani_self.get_Item("Ani_NormalBDGoodsItem_Yugou").time = 1f;
			_inPreAniStat = false;
		}
		else
		{
			ani_self.get_Item("Ani_NormalBDGoodsItem_Re").enabled = true;
			ani_self.get_Item("Ani_NormalBDGoodsItem_Re").time = 1f;
		}
		ani_self.Sample();
	}

	private void SendPurchaseMsg()
	{
		World world = MonoSingleton<UIViewManager>.Instance.GetWorld();
		if (ReliableMsgManager.Alloc(ReliableEventIndex<ReqStorePurchaseC2SReliableMsg>.Index) is ReqStorePurchaseC2SReliableMsg reqStorePurchaseC2SReliableMsg)
		{
			Entity entity = PawnUtil.LocalPlayerEntity(world);
			if (entity != null)
			{
				_modelStore.InPurchase = true;
				reqStorePurchaseC2SReliableMsg.playerId = entity.ID;
				reqStorePurchaseC2SReliableMsg.goodsIndex = m_index;
				reqStorePurchaseC2SReliableMsg.goodsId = m_data.goodsId;
				reqStorePurchaseC2SReliableMsg.realId = m_data.actuaId;
				reqStorePurchaseC2SReliableMsg.purchaseType = ((!_isCurrencyEnough) ? ePurchaseType.Preorder : ePurchaseType.Normal);
				ReliableEventUtil.ClientSendReliableEvent(world, reqStorePurchaseC2SReliableMsg);
			}
		}
	}

	private void SendCancelPreorderMsg()
	{
		World world = MonoSingleton<UIViewManager>.Instance.GetWorld();
		if (ReliableMsgManager.Alloc(ReliableEventIndex<ReqStoreCancelPreorderC2SReliableMsg>.Index) is ReqStoreCancelPreorderC2SReliableMsg reqStoreCancelPreorderC2SReliableMsg)
		{
			Entity entity = PawnUtil.LocalPlayerEntity(world);
			if (entity != null)
			{
				reqStoreCancelPreorderC2SReliableMsg.playerId = entity.ID;
				reqStoreCancelPreorderC2SReliableMsg.isRole = false;
				reqStoreCancelPreorderC2SReliableMsg.paramA = m_data.actuaId;
				reqStoreCancelPreorderC2SReliableMsg.paramB = m_index;
				ReliableEventUtil.ClientSendReliableEvent(world, reqStoreCancelPreorderC2SReliableMsg);
			}
		}
	}
}
