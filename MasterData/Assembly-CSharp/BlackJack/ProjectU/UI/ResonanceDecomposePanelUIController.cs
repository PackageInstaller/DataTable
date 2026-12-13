using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using MarchingBytes;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class ResonanceDecomposePanelUIController : UIControllerBase
{
	private List<BagItem> m_selectItemList = new List<BagItem>();

	private List<BagItem> m_itemList = new List<BagItem>();

	private const string PoolName = "HeroPiece";

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateCtrl;

	[AutoBind("./Detail/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backButton;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backBGButton;

	[AutoBind("./Detail/ExplainButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_descButton;

	[AutoBind("./Detail/ItemListScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public EasyObjectPool m_easyPool;

	[AutoBind("./Detail/ItemListScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public LoopVerticalScrollRect m_scrollView;

	[AutoBind("./Detail/ItemListScrollView/Viewport/Prefab/HeroPieceExchangeItem", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemObj;

	[AutoBind("./Detail/DecomposeButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_decomposeButton;

	[AutoBind("./Detail/DecomposeButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_decomposeButtonStateCtrl;

	[AutoBind("./Detail/AllChooseButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_allSelectButton;

	[AutoBind("./Detail/AllChooseButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_allSelectButtonStateCtrl;

	[AutoBind("./Detail/CountGorup/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_itemImage;

	[AutoBind("./Detail/CountGorup/CountText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_itemValueText;

	public event Action<BagItem> EventOnItemClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_itemObj.SetActiveSafely(_1: false);
		GameObjectUtility.AddControllerToGameObject<ScrollItemBaseUIController>(m_itemObj);
		GameObjectUtility.AddControllerToGameObject<ResonancePieceItemUIController>(m_itemObj);
		m_easyPool.EventOnPoolObjectCreated += OnPoolObjectCreated;
		m_easyPool.CreatePools();
	}

	private void OnPoolObjectCreated(string _1, GameObject _1)
	{
		if (!("HeroPiece" != _1))
		{
			ResonancePieceItemUIController component = _1.GetComponent<ResonancePieceItemUIController>();
			component.Init();
			component.RegisterItemNeedFillEvent(OnItemFill);
			component.EventOnButtonClick += OnItemClick;
		}
	}

	public UIProcess GetShowOrCloseUIProcess(bool _1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateCtrl, _1 ? "Show" : "Close", false, true));
	}

	public void UpdatePanel(List<BagItem> _1, List<BagItem> _1, int _1, int _1, bool _1)
	{
		m_itemList = _1;
		m_selectItemList = _1;
		m_scrollView.totalCount = m_itemList.Count;
		m_scrollView.RefillCells((!_1) ? m_scrollView.StartItemIndex : 0, _1);
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(_1);
		if (configDataItemInfo != null)
		{
			m_itemImage.sprite = AssetUtility.GetSprite(configDataItemInfo.ItemIcon);
		}
		m_itemValueText.SetTextSafely(_1);
		m_decomposeButtonStateCtrl.SetToUIStateExtra((m_selectItemList.Count > 0) ? "Normal" : "Grey");
		m_allSelectButtonStateCtrl.SetToUIStateExtra((m_selectItemList.Count != m_itemList.Count) ? "Normal" : "Grey");
	}

	private void OnItemFill(UIControllerBase _1)
	{
		ResonancePieceItemUIController resonancePieceItemUIController = _1 as ResonancePieceItemUIController;
		if (!(resonancePieceItemUIController == null) && resonancePieceItemUIController.GetIndex() < m_itemList.Count)
		{
			BagItem bagItem = m_itemList.get_Item(resonancePieceItemUIController.GetIndex());
			resonancePieceItemUIController.UpdateItem(bagItem, m_selectItemList.Contains(bagItem));
		}
	}

	private void OnItemClick(BagItem _1)
	{
		if (EventOnItemClick != null)
		{
			EventOnItemClick(_1);
		}
	}
}
