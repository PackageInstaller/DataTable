using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class HeroPieceExchangeUICtrl : UIControllerBase
{
	public struct HeroPieceExchangeInfo
	{
		public int m_iPieceID;

		public BagItem m_bagIt;

		public bool m_isLock;
	}

	private int eachrowcount = 5;

	private List<HeroPieceExchangeInfo> mListPiecesType = new List<HeroPieceExchangeInfo>();

	private List<int> mListExchange = new List<int>();

	private List<BagItem> mBagItemToExchange;

	private List<BagItem> mBagItemRwd = new List<BagItem>();

	public Action<HeroPieceItemUICtrl> ActionOnItemLongClick;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_commonUIState;

	[AutoBind("./Detail/ShiZhiChenState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_modState;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnBack;

	[AutoBind("./Detail/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnClose;

	[AutoBind("./Detail/ExplainButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnExplain;

	[AutoBind("./Detail/CountGorup/CountText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtCount;

	[AutoBind("./Detail/AllChooseButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnChooseAll;

	[AutoBind("./Detail/DecomposeButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnExchange;

	[AutoBind("./Detail/DecomposeButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateBtnDescompose;

	[AutoBind("./Detail/ItemListScrollView/NoneGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goemptyTip;

	[AutoBind("./Detail/ItemListScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goHeroPieceExItemRoot;

	[AutoBind("./Detail/ItemListScrollView/Viewport/Content/HeroPieceExchangeItem", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_goHeroPieceExItem;

	[AutoBind("./Detail/ItemListScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public LoopVerticalScrollRect m_scrollLoop;

	private ProjectUPlayerContext PlayerContext => GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>();

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_scrollLoop.prefabPool.EventOnPoolObjectCreated += OnPoolObjectCreated;
		m_scrollLoop.prefabPool.CreatePools();
		GridLayoutGroup component = m_scrollLoop.content.GetComponent<GridLayoutGroup>();
		if (component != null && component.constraint == GridLayoutGroup.Constraint.FixedColumnCount)
		{
			eachrowcount = component.constraintCount;
		}
		m_btnExchange.onClick.AddListener(OnExchange);
		m_btnChooseAll.onClick.AddListener(OnChooseAll);
	}

	public override void Clear()
	{
		base.Clear();
	}

	public UIProcess CreateShowUIProcess()
	{
		if (m_commonUIState != null)
		{
			UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_commonUIState, "Show", false, true);
			return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
		}
		return UIProcessFactory.CreateExecutorProcess(UIProcess.ProcessExecMode.Serial, (Action<bool> action) =>
		{
			gameObject.SetActive(value: true);
			action(obj: true);
		});
	}

	public UIProcess CreateHideUIProcess()
	{
		if (m_commonUIState != null)
		{
			UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_commonUIState, "Close", false, true);
			return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
		}
		return UIProcessFactory.CreateExecutorProcess(UIProcess.ProcessExecMode.Serial, (Action<bool> action) =>
		{
			gameObject.SetActive(value: false);
			action(obj: true);
		});
	}

	public void ShowUI()
	{
		mListPiecesType.Clear();
		mListExchange.Clear();
		IEnumerable<int> enumerable = PlayerContext.GamePlayer._0024ttd();
		HashSet<int> hashSet = new HashSet<int>(PlayerContext.GamePlayer._0024aTd());
		foreach (int item in enumerable)
		{
			BagItem bagItem = PlayerContext.GamePlayer._0024jhD<BagItem>(ItemType.ItemType_CharacterFragment, item);
			if (bagItem != null)
			{
				mListPiecesType.Add(new HeroPieceExchangeInfo
				{
					m_iPieceID = item,
					m_bagIt = bagItem,
					m_isLock = hashSet.Contains(item)
				});
			}
		}
		mListPiecesType = mListPiecesType.OrderByDescending((HeroPieceExchangeInfo heroPieceExchangeInfo) =>
		{
			int num = ConfigDataBagInfo.CharFragmentID2CharID.get_Item(heroPieceExchangeInfo.m_iPieceID);
			return ConfigDataLoader.Instance.GetConfigDataCharacterStarGrowInfo(num).ClipExchange;
		}).ThenByDescending((HeroPieceExchangeInfo heroPieceExchangeInfo) => heroPieceExchangeInfo.m_bagIt.m_count).ThenBy((HeroPieceExchangeInfo heroPieceExchangeInfo) => heroPieceExchangeInfo.m_iPieceID)
			.ToList();
		if (mListPiecesType.Count > 0)
		{
			m_scrollLoop.totalCount = Math.Max(mListPiecesType.Count, 20);
			m_scrollLoop.RefillCells();
		}
		else
		{
			m_scrollLoop.RefillCells();
		}
		UpdateExhcangeCount();
		m_goemptyTip.SetActiveSafely(enumerable.Count() <= 0);
		m_modState.SetToUIStateExtra("Normal", true);
		m_commonUIState.SetToUIStateExtra("Show");
	}

	public void CloseUI(Action _1 = null)
	{
		m_commonUIState.SetToUIStateExtra("Close", _1: false, _1: true, (bool flag) =>
		{
			if (flag)
			{
				_1?.Invoke();
			}
		});
	}

	public void UpdatePieceLockState(int _1, bool _1, HeroPieceItemUICtrl _1)
	{
		int num = mListPiecesType.FindIndex((HeroPieceExchangeInfo heroPieceExchangeInfo) => heroPieceExchangeInfo.m_iPieceID == _1);
		if (num >= 0)
		{
			mListPiecesType.set_Item(num, new HeroPieceExchangeInfo
			{
				m_bagIt = mListPiecesType.get_Item(num).m_bagIt,
				m_iPieceID = mListPiecesType.get_Item(num).m_iPieceID,
				m_isLock = _1
			});
		}
		mListExchange.Remove(_1);
		_1.SetLock(_1);
		UpdateExhcangeCount();
	}

	private void OnItemClick(UIControllerBase _1)
	{
		HeroPieceItemUICtrl heroPieceItemUICtrl = _1 as HeroPieceItemUICtrl;
		if (heroPieceItemUICtrl.miPieceID >= 0)
		{
			if (mListExchange.Contains(heroPieceItemUICtrl.miPieceID))
			{
				heroPieceItemUICtrl.SetSelect(_1: false);
				mListExchange.Remove(heroPieceItemUICtrl.miPieceID);
			}
			else if (!heroPieceItemUICtrl.mIsLocked)
			{
				heroPieceItemUICtrl.SetSelect(_1: true);
				mListExchange.Add(heroPieceItemUICtrl.miPieceID);
			}
			else
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_CharacterFragmentLockTip);
			}
			UpdateExhcangeCount();
		}
	}

	private void UpdateExhcangeCount()
	{
		if (PlayerContext.GamePlayer._0024yhD(mListExchange, out mBagItemToExchange, out var , out var _))
		{
			m_txtCount.text = .ToString();
			m_stateBtnDescompose.SetToUIStateExtra("Normal");
		}
		else
		{
			m_txtCount.text = "0";
			m_stateBtnDescompose.SetToUIStateExtra("Grey");
		}
	}

	private void OnItemNeedFill(UIControllerBase _1)
	{
		HeroPieceItemUICtrl heroPieceItemUICtrl = _1 as HeroPieceItemUICtrl;
		bool flag = heroPieceItemUICtrl.ItemIndex % eachrowcount == eachrowcount - 1;
		if (heroPieceItemUICtrl.ItemIndex < mListPiecesType.Count)
		{
			heroPieceItemUICtrl.ShowHeroPiece(mListPiecesType.get_Item(heroPieceItemUICtrl.ItemIndex).m_iPieceID, mListPiecesType.get_Item(heroPieceItemUICtrl.ItemIndex).m_bagIt.m_count, mListPiecesType.get_Item(heroPieceItemUICtrl.ItemIndex).m_isLock);
			if (mListExchange.Contains(mListPiecesType.get_Item(heroPieceItemUICtrl.ItemIndex).m_iPieceID))
			{
				if (mListPiecesType.get_Item(heroPieceItemUICtrl.ItemIndex).m_isLock)
				{
					mListExchange.Remove(mListPiecesType.get_Item(heroPieceItemUICtrl.ItemIndex).m_iPieceID);
					heroPieceItemUICtrl.SetSelect(_1: false);
				}
				else
				{
					heroPieceItemUICtrl.SetSelect(_1: true);
				}
			}
			else
			{
				heroPieceItemUICtrl.SetSelect(_1: false);
			}
			heroPieceItemUICtrl.ShowDot(!flag);
		}
		else
		{
			int num = mListPiecesType.Count / eachrowcount;
			int num2 = heroPieceItemUICtrl.ItemIndex / eachrowcount;
			if (num == num2)
			{
				heroPieceItemUICtrl.ShowEmpty();
				heroPieceItemUICtrl.ShowDot(!flag);
			}
			else
			{
				heroPieceItemUICtrl.ShowJustBk();
			}
		}
	}

	private void OnExchange()
	{
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_DustOfTimeItemID);
		bool flag = GameStaticVar.gamePlayer._0024Qtd(configDataConfigableConstInt, ItemType.ItemType_Item) > 0;
		bool flag2 = GameStaticVar.gamePlayer._0024AZD(4);
		if (mListExchange.Any((int num) => UIUtility.GetItemRarity(num, ItemType.ItemType_CharacterFragment) == Rarity.Rarity_SSR) && (flag | flag2) && MessageBox.NeedConfirm(ENMessageBoxConfirmMask.HeroPieceExchange))
		{
			MessageBox.Show(StringTableId.StringTableId_HeroPieceExchangeTip.GetString(), SendExchangeReq, () =>
			{
			}, (bool flag3) =>
			{
				MessageBox.SetConfirmMask(ENMessageBoxConfirmMask.HeroPieceExchange, !flag3);
			});
		}
		else
		{
			SendExchangeReq();
		}
	}

	private void SendExchangeReq()
	{
		if (PlayerContext.GamePlayer._0024yhD(mListExchange, out mBagItemToExchange, out var _, out var _2))
		{
			HeroPieceExchangeReqNetTask heroPieceExchangeReqNetTask = new HeroPieceExchangeReqNetTask(mListExchange);
			heroPieceExchangeReqNetTask.EventOnExchangeAck = OnExchangeAck;
			heroPieceExchangeReqNetTask.Start();
		}
		else
		{
			TipWindowUITask.ShowTipWindow(_2, TipWindowUITask.TipType.Normal);
		}
	}

	private void OnChooseAll()
	{
		mListExchange.Clear();
		for (int i = 0; i < mListPiecesType.Count; i++)
		{
			if (!mListPiecesType.get_Item(i).m_isLock)
			{
				mListExchange.Add(mListPiecesType.get_Item(i).m_iPieceID);
			}
		}
		m_scrollLoop.RefillCells(m_scrollLoop.StartItemIndex);
		UpdateExhcangeCount();
	}

	private void OnExchangeAck(int _1, long _1)
	{
		if (_1 != 0)
		{
			TipWindowUITask.ShowTipWindow(_1, TipWindowUITask.TipType.Normal);
			return;
		}
		if (_1 > 0)
		{
			mBagItemRwd.Clear();
			mBagItemRwd.Add(new BagItem
			{
				m_type = ItemType.ItemType_Currency,
				m_itemId = 8,
				m_count = (int)_1
			});
			ShowRewardUITask.StartUITask(mBagItemRwd);
		}
		ShowUI();
	}

	private void OnPoolObjectCreated(string _1, GameObject _1)
	{
		HeroPieceItemUICtrl heroPieceItemUICtrl = GameObjectUtility.AddControllerToGameObject<HeroPieceItemUICtrl>(_1);
		heroPieceItemUICtrl.EventOnUIItemNeedFill = (Action<UIControllerBase>)Delegate.Combine(heroPieceItemUICtrl.EventOnUIItemNeedFill, new Action<UIControllerBase>(OnItemNeedFill));
		heroPieceItemUICtrl.EventOnUIItemClick = (Action<UIControllerBase>)Delegate.Combine(heroPieceItemUICtrl.EventOnUIItemClick, new Action<UIControllerBase>(OnItemClick));
		heroPieceItemUICtrl.EventOnUIItemLongStartClick = (Action<UIControllerBase>)Delegate.Remove(heroPieceItemUICtrl.EventOnUIItemLongStartClick, new Action<UIControllerBase>(OnItemLongClick));
		heroPieceItemUICtrl.EventOnUIItemLongStartClick = (Action<UIControllerBase>)Delegate.Combine(heroPieceItemUICtrl.EventOnUIItemLongStartClick, new Action<UIControllerBase>(OnItemLongClick));
		heroPieceItemUICtrl.Init(heroPieceItemUICtrl);
		heroPieceItemUICtrl.EnableLongClick();
	}

	private void OnItemLongClick(UIControllerBase _1)
	{
		HeroPieceItemUICtrl heroPieceItemUICtrl = _1 as HeroPieceItemUICtrl;
		if (!(heroPieceItemUICtrl == null) && ActionOnItemLongClick != null)
		{
			ActionOnItemLongClick(heroPieceItemUICtrl);
		}
	}
}
