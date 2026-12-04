using System;
using System.Collections.Generic;
using CfgTable;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GameAOT;
using NetProtocol.POD;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UILottery : UIBaseWindow
{
	public enum LotteryType
	{
		None,
		Hero,
		Equip
	}

	public class ReopenUILotteryParam : IReusableClass
	{
		public bool recoverUIMain2D;

		public uint MaxStore => 1u;

		public void OnReset()
		{
			recoverUIMain2D = false;
		}
	}

	protected class UIB_UILottery
	{
		public GameObject topLeftBack { get; protected set; }

		public GameObject tgGroupHeroAndEquipBase { get; protected set; }

		public ExButton btnOne { get; protected set; }

		public ExButton btnTen { get; protected set; }

		public ExButton btnRecord { get; protected set; }

		public ExButton btnDetail { get; protected set; }

		public RectTransform advertisingBoardNode { get; protected set; }

		public GameObject togglePoolItem { get; protected set; }

		public ExToggleGroup poolItemToggleGroup { get; protected set; }

		public ExText textEnsureCount { get; protected set; }

		public GameObject assetBar { get; protected set; }

		public GameObject costOfBtn1 { get; protected set; }

		public GameObject costOfBtn10 { get; protected set; }

		public ExText txtDailyCount { get; protected set; }

		public GameObject block { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<GameObject>("topLeftBack", out var value);
			topLeftBack = value;
			__binding.TryGetVariableValue<GameObject>("tgGroupHeroAndEquipBase", out var value2);
			tgGroupHeroAndEquipBase = value2;
			__binding.TryGetVariableValue<ExButton>("btnOne", out var value3);
			btnOne = value3;
			__binding.TryGetVariableValue<ExButton>("btnTen", out var value4);
			btnTen = value4;
			__binding.TryGetVariableValue<ExButton>("btnRecord", out var value5);
			btnRecord = value5;
			__binding.TryGetVariableValue<ExButton>("btnDetail", out var value6);
			btnDetail = value6;
			__binding.TryGetVariableValue<RectTransform>("advertisingBoardNode", out var value7);
			advertisingBoardNode = value7;
			__binding.TryGetVariableValue<GameObject>("togglePoolItem", out var value8);
			togglePoolItem = value8;
			__binding.TryGetVariableValue<ExToggleGroup>("poolItemToggleGroup", out var value9);
			poolItemToggleGroup = value9;
			__binding.TryGetVariableValue<ExText>("textEnsureCount", out var value10);
			textEnsureCount = value10;
			__binding.TryGetVariableValue<GameObject>("assetBar", out var value11);
			assetBar = value11;
			__binding.TryGetVariableValue<GameObject>("costOfBtn1", out var value12);
			costOfBtn1 = value12;
			__binding.TryGetVariableValue<GameObject>("costOfBtn10", out var value13);
			costOfBtn10 = value13;
			__binding.TryGetVariableValue<ExText>("txtDailyCount", out var value14);
			txtDailyCount = value14;
			__binding.TryGetVariableValue<GameObject>("block", out var value15);
			block = value15;
		}
	}

	private static UICreateConfig _createConfig = new UICreateConfig
	{
		prefabName = "UILottery",
		layer = EUILayer.Normal,
		isFullScreen = true
	};

	private RectTransform[] _poolItemToggleNodes = new RectTransform[3];

	private UIN_LotteryPoolGroup _group1;

	private UIN_LotteryPoolGroup _group2;

	private UIItemPool<UIN_LotteryPoolItemToggle> _poolItemTgPool;

	private ResLoader _adBoardResLoader;

	private GameObject _advertisingBoardGo;

	private List<CfgLottery> _avalablePoolCfgList = new List<CfgLottery>();

	private CfgLottery _selectedCfgLottery;

	private UIN_CostMoney _costOfBtn1;

	private UIN_CostMoney _costOfBtn10;

	private int _blockVersion;

	public override IUICreateConfig createConfig => _createConfig;

	protected UIB_UILottery ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UILottery();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		InitChildNode<UIN_TopLeftBack>(ui.topLeftBack, showFollowParent: true);
		ui.togglePoolItem.transform.SetParent(ui.poolItemToggleGroup.transform, worldPositionStays: false);
		_group1 = InitChildNode<UIN_LotteryPoolGroup>(ui.tgGroupHeroAndEquipBase, showFollowParent: true);
		_poolItemToggleNodes[1] = _group1.toggleNode;
		_group1.SetType(1);
		GameObject gameObject = UnityExtension.Instantiate(ui.tgGroupHeroAndEquipBase, ui.tgGroupHeroAndEquipBase.transform.parent);
		_group2 = InitChildNode<UIN_LotteryPoolGroup>(gameObject, showFollowParent: true);
		_poolItemToggleNodes[2] = _group2.toggleNode;
		_group2.SetType(2);
		_poolItemTgPool = InitPool<UIN_LotteryPoolItemToggle>(ui.togglePoolItem);
		InitChildNode<UIN_AssetBar>(ui.assetBar, showFollowParent: true).Show(APIUILottery.assetBarItems);
		_costOfBtn1 = InitChildNode<UIN_CostMoney>(ui.costOfBtn1, showFollowParent: true);
		_costOfBtn10 = InitChildNode<UIN_CostMoney>(ui.costOfBtn10, showFollowParent: true);
	}

	protected override void OnShow(UIBaseData data)
	{
		if (!Singleton<LotteryModule>.Instance.isPlayingDrawProcess)
		{
			ManagerCenter.Audio.AddBgm(103);
		}
		int tabIndex = 0;
		int selectLotteryCid = 0;
		int num = 0;
		if (data is UD_Lottery uD_Lottery)
		{
			tabIndex = uD_Lottery.tabIndex;
			selectLotteryCid = uD_Lottery.defaultSelectLotteryCid;
			num = uD_Lottery.autoDrawCount;
		}
		Refresh(tabIndex, selectLotteryCid);
		if (num > 0)
		{
			Lottery(num).Forget();
		}
	}

	protected override void OnHide()
	{
		_blockVersion++;
		ui.block.SetActive(value: false);
		DestroyCurAdBoard();
		if (!Singleton<LotteryModule>.Instance.isPlayingDrawProcess)
		{
			ManagerCenter.Audio.RemoveBgm(103);
		}
		_avalablePoolCfgList.Clear();
	}

	protected override void AddUGUIListener()
	{
		ui.btnOne.onClick.AddListener(OnClickBtnOne);
		ui.btnTen.onClick.AddListener(OnClickBtnTen);
		ui.btnRecord.onClick.AddListener(OnClickBtnRecord);
		ui.btnDetail.onClick.AddListener(OnClickBtnDetail);
	}

	protected override void AddMsgListeners()
	{
		uiMsgDispatcher.AddListener<int>(MsgEventType.LotteryDataChanged, OnLotteryDataChanged);
	}

	protected override void OnDispose()
	{
	}

	private void Refresh(int tabIndex, int selectLotteryCid)
	{
		Singleton<LotteryModule>.Instance.GetAvailablePoolCfgList(_avalablePoolCfgList);
		_poolItemTgPool.HideAll();
		List<UIN_LotteryPoolItemToggle> list = ListPool<UIN_LotteryPoolItemToggle>.Get();
		for (int i = 0; i < _avalablePoolCfgList.Count; i++)
		{
			CfgLottery cfgLottery = _avalablePoolCfgList.get_Item(i);
			if (tabIndex == 0 && selectLotteryCid != 0 && cfgLottery.Id == selectLotteryCid)
			{
				tabIndex = i;
			}
			UIN_LotteryPoolItemToggle one = _poolItemTgPool.GetOne();
			one.transform.SetParent(_poolItemToggleNodes[cfgLottery.Type], worldPositionStays: false);
			one.Show(cfgLottery, i);
			list.Add(one);
		}
		foreach (UIN_LotteryPoolItemToggle item in list)
		{
			item.onSelectPool = OnSelectPool;
		}
		if (tabIndex < 0 || tabIndex >= list.Count)
		{
			tabIndex = 0;
		}
		UIN_LotteryPoolItemToggle uIN_LotteryPoolItemToggle = list.get_Item(tabIndex);
		if (!uIN_LotteryPoolItemToggle.toggle.isOn)
		{
			uIN_LotteryPoolItemToggle.toggle.isOn = true;
		}
		else
		{
			OnSelectPool(uIN_LotteryPoolItemToggle.cfgLottery, uIN_LotteryPoolItemToggle.index);
		}
		ListPool<UIN_LotteryPoolItemToggle>.Put(list);
	}

	private void OnSelectPool(CfgLottery cfgLottery, int tabIndex)
	{
		_selectedCfgLottery = cfgLottery;
		int itemCid = cfgLottery.Cost.get_Item(0);
		int num = cfgLottery.Cost.get_Item(1);
		_costOfBtn1.Show(itemCid, num);
		_costOfBtn10.Show(itemCid, num * 10);
		ReloadAdvertisingBoard(cfgLottery).Forget();
		RefreshCount();
	}

	private void RefreshCount()
	{
		LotteryData curLotteryData = GetCurLotteryData(_selectedCfgLottery.Id);
		int num = CollectionExtensions.GetValueOrDefault(key: TableCenter.lottery.Get(_selectedCfgLottery.Id).InsureId, dictionary: GameDataCenter.PlayerData.lotteryInsureCount);
		CfgLotteryPool cfgLotteryPool = TableCenter.lotteryPool.Get(_selectedCfgLottery.PoolId);
		ui.textEnsureCount.text = $"{cfgLotteryPool.InsureTimes - num}/{cfgLotteryPool.InsureTimes}";
		int todayCount = curLotteryData?.todayCount ?? 0;
		ui.txtDailyCount.text = APIUILottery.GetDailyCountText(todayCount, _selectedCfgLottery.DailyCount);
	}

	private void OnLotteryDataChanged(int lotteryCid)
	{
		if (_selectedCfgLottery.Id == lotteryCid)
		{
			RefreshCount();
		}
	}

	private LotteryData GetCurLotteryData(int lotteryCid)
	{
		List<LotteryData> lotterys = GameDataCenter.PlayerData.lotterys;
		LotteryData result = null;
		foreach (LotteryData item in lotterys)
		{
			if (item.lotteryCid == lotteryCid)
			{
				result = item;
				break;
			}
		}
		return result;
	}

	private async UniTaskVoid ReloadAdvertisingBoard(CfgLottery cfgLottery)
	{
		DestroyCurAdBoard();
		_adBoardResLoader = ResLoader.Create();
		GameObject go = await _adBoardResLoader.LoadABAssetAwait<GameObject>(cfgLottery.AdvertisingBoard_fullPath);
		if (_adBoardResLoader != null)
		{
			_advertisingBoardGo = UnityExtension.Instantiate(go, ui.advertisingBoardNode);
		}
	}

	private void DestroyCurAdBoard()
	{
		if (_advertisingBoardGo != null)
		{
			UnityEngine.Object.Destroy(_advertisingBoardGo);
		}
		if (_adBoardResLoader != null)
		{
			ResLoader adBoardResLoader = _adBoardResLoader;
			_adBoardResLoader = null;
			adBoardResLoader.Put2Pool();
		}
	}

	private void OnClickBtnOne()
	{
		Lottery(1).Forget();
	}

	private void OnClickBtnTen()
	{
		Lottery(10).Forget();
	}

	private async UniTaskVoid Lottery(int count)
	{
		Singleton<LotteryModule>.Instance.isPlayingDrawProcess = true;
		await ProceedLottery(count);
		Singleton<LotteryModule>.Instance.isPlayingDrawProcess = false;
		if (!ManagerCenter.UI.IsWindowShowing<UILottery>() && _avalablePoolCfgList.Count > 0)
		{
			ManagerCenter.Audio.RemoveBgm(103);
		}
	}

	private async UniTask ProceedLottery(int count)
	{
		if (GetTodayCountOfSelectedPool() < count)
		{
			if (count == 1)
			{
				NoticeModule.ShowNotice(20124).Forget();
			}
			else
			{
				NoticeModule.ShowNotice(20125).Forget();
			}
			return;
		}
		int lotteryCid = _selectedCfgLottery.Id;
		List<LotteryCardPOD> list = await Singleton<LotteryModule>.Instance.Draw(lotteryCid, count);
		if (!isActive || list == null || list.Count <= 0)
		{
			return;
		}
		int blockVersion = ++_blockVersion;
		ui.block.SetActive(value: true);
		try
		{
			await Singleton<LotterySceneModule>.Instance.PlayPresentationAsync(list, lotteryCid);
		}
		finally
		{
			if (!isDisposed && isActive && blockVersion == _blockVersion)
			{
				ui.block.SetActive(value: false);
			}
		}
	}

	private int GetTodayCountOfSelectedPool()
	{
		int num = GetCurLotteryData(_selectedCfgLottery.Id)?.todayCount ?? 0;
		return Math.Max(_selectedCfgLottery.DailyCount - num, 0);
	}

	private int GetTopQualityInResults(List<LotteryCardPOD> results)
	{
		int num = 0;
		foreach (LotteryCardPOD result in results)
		{
			CfgLotteryCard cfgLotteryCard = TableCenter.lotteryCard.Get(result.cardId);
			if (cfgLotteryCard.HeroId != 0)
			{
				num = Mathf.Max(TableCenter.hero.Get(cfgLotteryCard.HeroId).GetEquivalentQuality(), num);
			}
			else if (cfgLotteryCard.ItemId != 0)
			{
				num = Mathf.Max(TableCenter.item.Get(cfgLotteryCard.ItemId).Quality, num);
			}
		}
		return num;
	}

	private void OnClickBtnRecord()
	{
		OpenUI<UILotteryHistory>(UD_LotteryHistory.Create(_selectedCfgLottery.Id));
	}

	private void OnClickBtnDetail()
	{
		OpenUI<UILotteryTips>(UD_LotteryTips.Create(_selectedCfgLottery.Id));
	}
}
