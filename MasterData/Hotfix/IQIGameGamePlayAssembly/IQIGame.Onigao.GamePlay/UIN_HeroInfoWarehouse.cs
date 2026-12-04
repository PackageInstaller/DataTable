using System;
using System.Collections.Generic;
using CfgTable;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;
using UnityEngine.UI;

namespace IQIGame.Onigao.GamePlay;

public class UIN_HeroInfoWarehouse : UIBaseNode
{
	protected class UIB_UIN_HeroInfoWarehouse
	{
		public ExLoopVerticalScrollRect loopChooseScroll { get; protected set; }

		public GameObject listEmpty { get; protected set; }

		public GameObject heroSortComponent { get; protected set; }

		public ExButton btnFilter { get; protected set; }

		public ExButtonBack warehouseBg { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExLoopVerticalScrollRect>("loopChooseScroll", out var value);
			loopChooseScroll = value;
			__binding.TryGetVariableValue<GameObject>("listEmpty", out var value2);
			listEmpty = value2;
			__binding.TryGetVariableValue<GameObject>("heroSortComponent", out var value3);
			heroSortComponent = value3;
			__binding.TryGetVariableValue<ExButton>("btnFilter", out var value4);
			btnFilter = value4;
			__binding.TryGetVariableValue<ExButtonBack>("warehouseBg", out var value5);
			warehouseBg = value5;
		}
	}

	private LoopScrollAdapter<UIN_CommonHeroBustCell> _loopCells;

	private UIN_HeroSortComponent _heroSortComponent;

	private readonly List<HeroData> _filteredHeroList = new List<HeroData>();

	private HeroFilterData _filterData;

	private HeroData _heroData;

	private int _heroSelectIndex = -1;

	protected UIB_UIN_HeroInfoWarehouse ui { get; set; }

	private UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_HeroInfoWarehouse();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		_heroSortComponent = InitChildNode<UIN_HeroSortComponent>(ui.heroSortComponent, showFollowParent: true);
		_heroSortComponent.onValueChanged += OnHeroSortComponentValueChanged;
		_loopCells = InitLoopScroll<UIN_CommonHeroBustCell>(ui.loopChooseScroll, OnHeroChanged);
		_loopCells.InitSelector(OnHeroSelected);
		ui.listEmpty.SetActive(value: false);
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
		_heroData = null;
		_heroSelectIndex = -1;
	}

	protected override void AddUGUIListener()
	{
		ui.btnFilter.onClick.AddListener(OnClickBtnFilter);
		ui.warehouseBg.onClick.AddListener(OnClickHide);
	}

	protected override void AddMsgListeners()
	{
		uiMsgDispatcher.AddListener<int>(MsgEventType.OneHeroChanged, OnHeroDataChanged);
		uiMsgDispatcher.AddListener<int>(MsgEventType.Hero_SkinChanged, OnHeroDataChanged);
	}

	protected override void OnDispose()
	{
		if (_heroSortComponent != null)
		{
			_heroSortComponent.onValueChanged -= OnHeroSortComponentValueChanged;
		}
		SetFilterData2Null();
	}

	public void Show(HeroData data, int heroTypeTab)
	{
		Show();
		_heroData = data;
		ApplyInitialClassFilter(heroTypeTab);
		RefreshHeroList();
	}

	private void ApplyInitialClassFilter(int heroTypeTab)
	{
		SetFilterData2Null();
		if (heroTypeTab > 0 && Enum.IsDefined(typeof(HeroClassType), heroTypeTab))
		{
			_filterData = ClassPool<HeroFilterData>.Get();
			_filterData.classTypes.Add((HeroClassType)heroTypeTab);
		}
	}

	private void RefreshHeroList()
	{
		List<HeroData> list = ListPool<HeroData>.Get();
		Singleton<HeroModule>.Instance.GetOwnHeros(HeroClassType.None, list);
		_filteredHeroList.Clear();
		HeroListUtil.Filter(list, _filterData, _filteredHeroList);
		ListPool<HeroData>.Put(list);
		FormationData defaultFormationData = GameDataCenter.PlayerData.formation.defaultFormationData;
		HeroListUtil.Sort(_filteredHeroList, _heroSortComponent.sortType, !_heroSortComponent.isAsc, defaultFormationData);
		int defaultSelect = (_heroSelectIndex = GetSelectHeroIndex());
		_loopCells.RefillCells(_filteredHeroList.Count, defaultSelect);
		ui.listEmpty.SetActive(_filteredHeroList.Count == 0);
	}

	private int GetSelectHeroIndex()
	{
		if (_heroData == null)
		{
			return -1;
		}
		for (int i = 0; i < _filteredHeroList.Count; i++)
		{
			if (_filteredHeroList.get_Item(i).cid == _heroData.cid)
			{
				return i;
			}
		}
		return -1;
	}

	private void OnHeroChanged(UIN_CommonHeroBustCell item, int index)
	{
		HeroData heroData = _filteredHeroList.get_Item(index);
		FormationData defaultFormationData = GameDataCenter.PlayerData.formation.defaultFormationData;
		FormationPositionType posType = ((defaultFormationData != null && defaultFormationData.GetFormationHeroPosByHeroCid(heroData.cid) >= 0) ? FormationPositionType.InFormation : FormationPositionType.None);
		item.Show(heroData, posType);
	}

	private void OnHeroSelected(int index, UIN_CommonHeroBustCell item, bool isOn)
	{
		if (isOn && index >= 0 && index < _filteredHeroList.Count)
		{
			_heroSelectIndex = index;
			HeroData heroData = _filteredHeroList.get_Item(index);
			if (_heroData == null || _heroData.cid != heroData.cid)
			{
				_heroData = heroData;
				MsgDispatcher.Broadcast(MsgEventType.HeroInfoRefreshByChangeHero, _heroData);
			}
		}
	}

	private void OnHeroSortComponentValueChanged(HeroSortType sortType, bool isAsc)
	{
		RefreshHeroList();
	}

	private void OnHeroDataChanged(int heroCid)
	{
		_loopCells?.RefreshCells();
	}

	private void OnClickBtnFilter()
	{
		HandleFilter().Forget();
	}

	private async UniTaskVoid HandleFilter()
	{
		await OpenUIAsync<UIHeroListFilter>(UD_HeroListFilter.Create(_filterData));
		UIHeroListFilter interactTaskUI = ManagerCenter.UI.GetInteractTaskUI<UIHeroListFilter>();
		try
		{
			IQIGame.Onigao.Game.UIInteractResult<HeroFilterData> uIInteractResult = await interactTaskUI.AwaitOperation();
			if (uIInteractResult.type == IQIGame.Onigao.Game.UIInteractResultType.Success)
			{
				SetFilterData2Null();
				_filterData = uIInteractResult.value;
				RefreshHeroList();
			}
		}
		catch (OperationCanceledException)
		{
		}
		catch (Exception e)
		{
			LogGame.LogException(e);
		}
	}

	private void SetFilterData2Null()
	{
		if (_filterData != null)
		{
			ClassPool<HeroFilterData>.Put(_filterData);
			_filterData = null;
		}
	}

	private void OnClickHide()
	{
		Hide();
	}
}
