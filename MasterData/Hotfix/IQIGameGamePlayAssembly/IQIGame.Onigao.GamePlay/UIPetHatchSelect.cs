using System.Collections.Generic;
using CfgTable;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using NetProtocol.Client;
using NetProtocol.POD;
using UnityEngine;
using UnityEngine.UI;

namespace IQIGame.Onigao.GamePlay;

public class UIPetHatchSelect : UIBaseWindow
{
	protected class UIB_UIPetHatchSelect
	{
		public GameObject topLeftBack { get; protected set; }

		public GameObject emptyScroll { get; protected set; }

		public ExLoopVerticalScrollRect eggWarehouse { get; protected set; }

		public GameObject petInfo { get; protected set; }

		public ExImage petImage { get; protected set; }

		public GameObject hatch { get; protected set; }

		public GameObject discard { get; protected set; }

		public ExText textHatchNum { get; protected set; }

		public ExText textDiscardNum { get; protected set; }

		public ExButton btnHatch { get; protected set; }

		public ExButton btnHatchAdd { get; protected set; }

		public ExButton btnHatchMax { get; protected set; }

		public ExButton btnHatchReduce { get; protected set; }

		public ExButton btnOpenDiscard { get; protected set; }

		public GameObject costMoney { get; protected set; }

		public ExButton btnDiscard { get; protected set; }

		public ExButton btnDiscardAdd { get; protected set; }

		public ExButton btnDiscardMax { get; protected set; }

		public ExButton btnDiscardReduce { get; protected set; }

		public ExButton btnDiscardClear { get; protected set; }

		public ExButton btnDiscardBack { get; protected set; }

		public ExText textRemainHatchCount { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<GameObject>("topLeftBack", out var value);
			topLeftBack = value;
			__binding.TryGetVariableValue<GameObject>("emptyScroll", out var value2);
			emptyScroll = value2;
			__binding.TryGetVariableValue<ExLoopVerticalScrollRect>("eggWarehouse", out var value3);
			eggWarehouse = value3;
			__binding.TryGetVariableValue<GameObject>("petInfo", out var value4);
			petInfo = value4;
			__binding.TryGetVariableValue<ExImage>("petImage", out var value5);
			petImage = value5;
			__binding.TryGetVariableValue<GameObject>("hatch", out var value6);
			hatch = value6;
			__binding.TryGetVariableValue<GameObject>("discard", out var value7);
			discard = value7;
			__binding.TryGetVariableValue<ExText>("textHatchNum", out var value8);
			textHatchNum = value8;
			__binding.TryGetVariableValue<ExText>("textDiscardNum", out var value9);
			textDiscardNum = value9;
			__binding.TryGetVariableValue<ExButton>("btnHatch", out var value10);
			btnHatch = value10;
			__binding.TryGetVariableValue<ExButton>("btnHatchAdd", out var value11);
			btnHatchAdd = value11;
			__binding.TryGetVariableValue<ExButton>("btnHatchMax", out var value12);
			btnHatchMax = value12;
			__binding.TryGetVariableValue<ExButton>("btnHatchReduce", out var value13);
			btnHatchReduce = value13;
			__binding.TryGetVariableValue<ExButton>("btnOpenDiscard", out var value14);
			btnOpenDiscard = value14;
			__binding.TryGetVariableValue<GameObject>("costMoney", out var value15);
			costMoney = value15;
			__binding.TryGetVariableValue<ExButton>("btnDiscard", out var value16);
			btnDiscard = value16;
			__binding.TryGetVariableValue<ExButton>("btnDiscardAdd", out var value17);
			btnDiscardAdd = value17;
			__binding.TryGetVariableValue<ExButton>("btnDiscardMax", out var value18);
			btnDiscardMax = value18;
			__binding.TryGetVariableValue<ExButton>("btnDiscardReduce", out var value19);
			btnDiscardReduce = value19;
			__binding.TryGetVariableValue<ExButton>("btnDiscardClear", out var value20);
			btnDiscardClear = value20;
			__binding.TryGetVariableValue<ExButton>("btnDiscardBack", out var value21);
			btnDiscardBack = value21;
			__binding.TryGetVariableValue<ExText>("textRemainHatchCount", out var value22);
			textRemainHatchCount = value22;
		}
	}

	private static UICreateConfig _createConfig = new UICreateConfig
	{
		prefabName = "UIPetHatchSelect",
		layer = EUILayer.Normal
	};

	private LoopScrollAdapter<UIN_HatchingEggCell> _eggs;

	private UIN_CostMoney _costMoney;

	private readonly List<ItemData> _items = new List<ItemData>(16);

	private int _currentEggCid;

	private int _hatchCount = 1;

	private int _discardCount = 1;

	private bool _isRequesting;

	public override IUICreateConfig createConfig => _createConfig;

	protected UIB_UIPetHatchSelect ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIPetHatchSelect();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		_eggs = InitLoopScroll<UIN_HatchingEggCell>(ui.eggWarehouse, OnEggChanged);
		_eggs.InitSelector(UnitSelectType.ByExToggle, OnEggSelected);
		_costMoney = InitChildNode<UIN_CostMoney>(ui.costMoney);
		InitChildNode<UIN_TopLeftBack>(ui.topLeftBack, showFollowParent: true);
	}

	protected override void OnShow(UIBaseData data)
	{
		RefreshEggList();
		RefreshRemainHatchCount();
	}

	protected override void OnHide()
	{
		_isRequesting = false;
	}

	protected override UIBaseData OnGetLeaveData()
	{
		return null;
	}

	protected override void AddUGUIListener()
	{
		ui.btnHatch.onClick.AddListener(OnClickHatch);
		ui.btnHatchAdd.onClick.AddListener(OnClickHatchAdd);
		ui.btnHatchMax.onClick.AddListener(OnClickHatchMax);
		ui.btnHatchReduce.onClick.AddListener(OnClickHatchReduce);
		ui.btnOpenDiscard.onClick.AddListener(OnClickOpenDiscard);
		ui.btnDiscard.onClick.AddListener(OnClickDiscard);
		ui.btnDiscardAdd.onClick.AddListener(OnClickDiscardAdd);
		ui.btnDiscardMax.onClick.AddListener(OnClickDiscardMax);
		ui.btnDiscardReduce.onClick.AddListener(OnClickDiscardReduce);
		ui.btnDiscardClear.onClick.AddListener(OnClickDiscardClear);
		ui.btnDiscardBack.onClick.AddListener(ShowHatchMode);
	}

	protected override void AddMsgListeners()
	{
		uiMsgDispatcher.AddListener<ItemData, ItemChangeType>(MsgEventType.OneItemChanged, OnOneItemChanged);
		uiMsgDispatcher.AddListener<DailyResetPOD>(MsgEventType.DailyReset, DailyRefreshRemainHatchCount);
	}

	protected override void OnDispose()
	{
		ClearData();
	}

	private void ClearData()
	{
		_currentEggCid = 0;
		_hatchCount = 1;
		_discardCount = 1;
		_isRequesting = false;
		_items.Clear();
	}

	private void OnOneItemChanged(ItemData itemData, ItemChangeType itemChangeType)
	{
		if (itemData != null && IsHatchingEgg(itemData.cid))
		{
			RefreshEggList();
		}
	}

	private static bool IsHatchingEgg(int itemCid)
	{
		foreach (CfgPetIncubateRandomPool data in TableCenter.petIncubateRandomPool.DataList)
		{
			if (data.Cost == itemCid)
			{
				return true;
			}
		}
		return false;
	}

	private void RefreshEggList()
	{
		int currentEggCid = _currentEggCid;
		_items.Clear();
		HashSet<int> hashSet = new HashSet<int>();
		foreach (CfgPetIncubateRandomPool data in TableCenter.petIncubateRandomPool.DataList)
		{
			int cost = data.Cost;
			if (cost > 0 && hashSet.Add(cost))
			{
				ItemData itemOneByCid = Singleton<ItemModule>.Instance.GetItemOneByCid(cost);
				if (itemOneByCid != null && itemOneByCid.num > 0)
				{
					_items.Add(itemOneByCid);
				}
			}
		}
		_items.Sort((ItemData a, ItemData b) => a.cfgData.Quality.CompareTo(b.cfgData.Quality));
		int defaultSelect = 0;
		for (int num = 0; num < _items.Count; num++)
		{
			if (_items.get_Item(num).cid == currentEggCid)
			{
				defaultSelect = num;
				break;
			}
		}
		bool flag = _items.Count == 0;
		ui.emptyScroll.SetActive(flag);
		ui.petInfo.SetActive(!flag);
		_eggs.RefillCells(_items.Count, defaultSelect);
		if (flag)
		{
			_currentEggCid = 0;
		}
	}

	private void OnEggChanged(UIN_HatchingEggCell eggCell, int index)
	{
		eggCell.Show(_items.get_Item(index));
	}

	private void OnEggSelected(int index, UIN_HatchingEggCell eggCell, bool isOn)
	{
		if (isOn)
		{
			ItemData itemData = _items.get_Item(index);
			bool flag = _currentEggCid == itemData.cid;
			_currentEggCid = itemData.cid;
			SetImageSprite(ui.petImage, itemData.cfgData.Icon_fullPath);
			if (!flag)
			{
				_hatchCount = 1;
				_discardCount = 1;
				ShowHatchMode();
			}
		}
	}

	private ItemData GetCurrentItem()
	{
		if (_currentEggCid <= 0)
		{
			return null;
		}
		return Singleton<ItemModule>.Instance.GetItemOneByCid(_currentEggCid);
	}

	private int GetCurrentIncubateFatigueValue()
	{
		if (TableCenter.petIncubateRandomPool.DataMap.TryGetValue(_currentEggCid, out var value))
		{
			return value.FatigueValue;
		}
		return 1;
	}

	private int GetCurrentRemainHatchCount()
	{
		int currentIncubateFatigueValue = GetCurrentIncubateFatigueValue();
		if (currentIncubateFatigueValue <= 0)
		{
			return 0;
		}
		return Singleton<PetModule>.Instance.GetIncubateRemainCount(currentIncubateFatigueValue);
	}

	private int GetMaxHatchCount()
	{
		ItemData currentItem = GetCurrentItem();
		if (currentItem == null)
		{
			return 0;
		}
		PetModuleData pet = GameDataCenter.PlayerData.pet;
		int b = pet.bagCapacity - pet.petCount;
		int currentRemainHatchCount = GetCurrentRemainHatchCount();
		return Mathf.Min(currentItem.num, Mathf.Max(0, b), currentRemainHatchCount);
	}

	private void DailyRefreshRemainHatchCount(DailyResetPOD dailyResetPod)
	{
		RefreshRemainHatchCount();
	}

	private void RefreshRemainHatchCount()
	{
		ui.textRemainHatchCount.text = Singleton<PetModule>.Instance.GetIncubateRemainFatigue().ToString();
	}

	private void ShowHatchMode()
	{
		ui.hatch.SetActive(value: true);
		ui.discard.SetActive(value: false);
		int maxHatchCount = GetMaxHatchCount();
		_hatchCount = ((maxHatchCount > 0) ? Mathf.Clamp(_hatchCount, 1, maxHatchCount) : 0);
		RefreshHatchCount();
		RefreshRemainHatchCount();
	}

	private void ShowDiscardMode()
	{
		ui.hatch.SetActive(value: false);
		ui.discard.SetActive(value: true);
		int num = GetCurrentItem()?.num ?? 0;
		_discardCount = ((num > 0) ? Mathf.Clamp(_discardCount, 1, num) : 0);
		RefreshDiscardCount();
	}

	private void RefreshHatchCount()
	{
		ui.textHatchNum.text = _hatchCount.ToString();
		ui.btnHatchReduce.SetActive(_hatchCount > 1);
		if (_currentEggCid > 0)
		{
			_costMoney.Show(_currentEggCid, _hatchCount);
		}
	}

	private void RefreshDiscardCount()
	{
		ui.textDiscardNum.text = _discardCount.ToString();
	}

	private void OnClickHatchAdd()
	{
		if (CheckPetIncubateFatigue())
		{
			_hatchCount = Mathf.Min(_hatchCount + 1, GetMaxHatchCount());
			RefreshHatchCount();
		}
	}

	private void OnClickHatchMax()
	{
		if (CheckPetIncubateFatigue())
		{
			_hatchCount = GetMaxHatchCount();
			RefreshHatchCount();
		}
	}

	private bool CheckPetIncubateFatigue()
	{
		if (GetCurrentRemainHatchCount() > 0)
		{
			return true;
		}
		NoticeModule.ShowNotice(APIUIPet.NoticeCid_PetIncubateError);
		return false;
	}

	private void OnClickHatchReduce()
	{
		int maxHatchCount = GetMaxHatchCount();
		_hatchCount = ((maxHatchCount > 0) ? Mathf.Clamp(_hatchCount - 1, 1, maxHatchCount) : 0);
		RefreshHatchCount();
	}

	private void OnClickOpenDiscard()
	{
		ShowDiscardMode();
	}

	private void OnClickDiscardAdd()
	{
		ItemData currentItem = GetCurrentItem();
		_discardCount = Mathf.Min(_discardCount + 1, currentItem?.num ?? 0);
		RefreshDiscardCount();
	}

	private void OnClickDiscardMax()
	{
		_discardCount = GetCurrentItem()?.num ?? 0;
		RefreshDiscardCount();
	}

	private void OnClickDiscardReduce()
	{
		_discardCount = Mathf.Max(0, _discardCount - 1);
		RefreshDiscardCount();
	}

	private void OnClickDiscardClear()
	{
		_discardCount = 0;
		RefreshDiscardCount();
	}

	private void OnClickHatch()
	{
		NoticeModule.ShowNotice(APIUIPet.NoticeCid_PetIncurbate, () =>
		{
			IncubatePet().Forget();
		}, null, null, new List<string> { (GetCurrentIncubateFatigueValue() * _hatchCount).ToString() });
	}

	private async UniTaskVoid IncubatePet()
	{
		if (_isRequesting)
		{
			return;
		}
		int maxHatchCount = GetMaxHatchCount();
		if (!CheckPetIncubateFatigue())
		{
			return;
		}
		if (maxHatchCount <= 0)
		{
			NoticeModule.ShowNotice(APIUIPet.NoticeCid_PetBagFull).Forget();
		}
		else
		{
			if (_hatchCount <= 0)
			{
				return;
			}
			int currentEggCid = _currentEggCid;
			int count = Mathf.Min(_hatchCount, maxHatchCount);
			_isRequesting = true;
			CNetPet.IncubateResultData incubateResultData = await PetModule.NetCore.CS_incubate(currentEggCid, count);
			if (!incubateResultData.IsSuccess || !isActive)
			{
				_isRequesting = false;
				return;
			}
			Singleton<PetModule>.Instance.UpdateIncubateFatigue(incubateResultData.petIncubateFatigue);
			RefreshRemainHatchCount();
			_isRequesting = false;
			RefreshEggList();
			if (incubateResultData.petId != null && incubateResultData.petId.Count > 0)
			{
				OpenUI<UIPetHatchEnd>(UD_PetHatchEnd.GetFromPool(incubateResultData.petId));
			}
		}
	}

	private void OnClickDiscard()
	{
		if (_discardCount <= 0)
		{
			NoticeModule.ShowNotice(APIUIPet.NoticeCid_PetDiscard2);
			return;
		}
		NoticeModule.ShowNotice(APIUIPet.NoticeCid_PetDiscard, () =>
		{
			DiscardEgg().Forget();
		});
	}

	private async UniTaskVoid DiscardEgg()
	{
		if (_isRequesting || _currentEggCid <= 0 || _discardCount <= 0)
		{
			return;
		}
		_isRequesting = true;
		List<long> itemIds = new List<long>();
		Dictionary<int, int> basicItems = new Dictionary<int, int> { { _currentEggCid, _discardCount } };
		CNetItem.SellItemResultData sellItemResultData = await ItemModule.NetCore.CS_sellItem(itemIds, basicItems);
		_isRequesting = false;
		if (sellItemResultData.IsSuccess && isActive)
		{
			RefreshEggList();
			if (_items.Count > 0)
			{
				ShowHatchMode();
			}
		}
	}
}
