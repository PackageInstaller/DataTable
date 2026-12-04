using System;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIHeroInfo : UIBaseWindow
{
	protected class UIB_UIHeroInfo
	{
		public ExButton buttonHeroList { get; protected set; }

		public GameObject topLeftBack { get; protected set; }

		public GameObject overview { get; protected set; }

		public GameObject heroWarehouse { get; protected set; }

		public GameObject attrDetailPanel { get; protected set; }

		public RectTransform panel { get; protected set; }

		public GameObject heroSkin { get; protected set; }

		public GameObject assetBar { get; protected set; }

		public GameObject bGEffect { get; protected set; }

		public GameObject mask { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExButton>("buttonHeroList", out var value);
			buttonHeroList = value;
			__binding.TryGetVariableValue<GameObject>("topLeftBack", out var value2);
			topLeftBack = value2;
			__binding.TryGetVariableValue<GameObject>("overview", out var value3);
			overview = value3;
			__binding.TryGetVariableValue<GameObject>("heroWarehouse", out var value4);
			heroWarehouse = value4;
			__binding.TryGetVariableValue<GameObject>("attrDetailPanel", out var value5);
			attrDetailPanel = value5;
			__binding.TryGetVariableValue<RectTransform>("panel", out var value6);
			panel = value6;
			__binding.TryGetVariableValue<GameObject>("heroSkin", out var value7);
			heroSkin = value7;
			__binding.TryGetVariableValue<GameObject>("assetBar", out var value8);
			assetBar = value8;
			__binding.TryGetVariableValue<GameObject>("bGEffect", out var value9);
			bGEffect = value9;
			__binding.TryGetVariableValue<GameObject>("mask", out var value10);
			mask = value10;
		}
	}

	private static UICreateConfig _createConfig = new UICreateConfig
	{
		prefabName = "UIHeroInfo",
		layer = EUILayer.Normal,
		isFullScreen = true
	};

	private UIN_HeroInfoOverview heroInfoOverview;

	private UIN_HeroInfoWarehouse heroInfoWarehouse;

	private UIN_HeroInfoAttrDetail heroInfoAttrDetail;

	private UIN_HeroSkin _heroSkin;

	private UIN_HeroInfoBGEffect _heroInfoBGEffect;

	private UIN_HeroUpdate _upLvNode;

	private UIN_HeroSkill _skillNode;

	private UIN_HeroEquip _equipNode;

	private UIN_HeroEvolution _upStarNode;

	private UIN_HeroFateTrajectory _fateNode;

	private readonly bool[] _childLoading = new bool[6];

	private int _navigationVersion;

	private bool _isNavigating;

	private UIBaseNode currRight;

	public bool isShowSkin;

	private UIHeroInfoTabType _curInfoType;

	private HeroData heroData;

	private bool showHeroList;

	private int heroTypeTab;

	private int indexTab;

	public override IUICreateConfig createConfig => _createConfig;

	protected UIB_UIHeroInfo ui { get; set; }

	private UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIHeroInfo();
		ui.InitBinding(csObjBind);
	}

	protected override void OnShow(UIBaseData data)
	{
		UD_HeroInfo uD_HeroInfo = data as UD_HeroInfo;
		HeroData heroData = uD_HeroInfo?.heroData ?? heroInfoOverview.GetFirstSoulHero();
		if (heroData != null)
		{
			showHeroList = uD_HeroInfo?.isShowList ?? true;
			heroTypeTab = uD_HeroInfo?.heroTypeTab ?? 0;
			indexTab = uD_HeroInfo?.indexTab ?? 0;
			isShowSkin = false;
			_curInfoType = UIHeroInfoTabType.Overview;
			Refresh(heroData);
			NavigateTo(GetInitialPage(heroData, indexTab));
		}
	}

	protected override void OnHide()
	{
		CancelNavigation();
		currRight = null;
		heroData = null;
	}

	protected override void AddMsgListeners()
	{
		uiMsgDispatcher.AddListener<HeroData>(MsgEventType.HeroInfoRefreshByChangeHero, OnMsgRefreshOnChangeHero);
		uiMsgDispatcher.AddListener(MsgEventType.HeroInfoShowAttrDetails, OnMsgShowHeroAttrDetails);
		uiMsgDispatcher.AddListener<int>(MsgEventType.Hero_SkinChanged, OnHeroSkinChanaged);
	}

	private void OnMsgRefreshOnChangeHero(HeroData heroData)
	{
		Refresh(heroData);
		RefreshCurrentPage();
	}

	private void OnMsgShowHeroAttrDetails()
	{
		heroInfoAttrDetail.Show(heroData);
	}

	private void OnHeroSkinChanaged(int heroCid)
	{
		if (heroData != null && heroData.cid == heroCid)
		{
			RefreshCurrentPage();
		}
	}

	protected override void OnDispose()
	{
		CancelNavigation();
		_upLvNode = null;
		_skillNode = null;
		_equipNode = null;
		_upStarNode = null;
		_fateNode = null;
		heroInfoOverview = null;
		heroInfoWarehouse = null;
	}

	protected override void OnInit()
	{
		heroInfoOverview = InitChildNode<UIN_HeroInfoOverview>(ui.overview);
		heroInfoWarehouse = InitChildNode<UIN_HeroInfoWarehouse>(ui.heroWarehouse);
		heroInfoAttrDetail = InitChildNode<UIN_HeroInfoAttrDetail>(ui.attrDetailPanel);
		_heroSkin = InitChildNode<UIN_HeroSkin>(ui.heroSkin);
		UIN_TopLeftBack uIN_TopLeftBack = InitChildNode<UIN_TopLeftBack>(ui.topLeftBack, showFollowParent: true);
		uIN_TopLeftBack.btnBack.onClick.RemoveAllListeners();
		uIN_TopLeftBack.btnBack.onClick.AddListener(OnClickBack);
		heroInfoOverview.RegisterOnNavigateRequested(NavigateTo);
		InitChildNode<UIN_AssetBar>(ui.assetBar, showFollowParent: true).Show(APIUIHeroInfo.assetBarItems);
		_heroInfoBGEffect = InitChildNode<UIN_HeroInfoBGEffect>(ui.bGEffect, showFollowParent: true);
		isUpdate = true;
		isLateUpdate = true;
	}

	protected override void AddUGUIListener()
	{
		base.AddUGUIListener();
		ui.buttonHeroList.onClick.AddListener(OnClickHeroWarehouse);
	}

	protected override UIBaseData OnGetLeaveData()
	{
		return UD_HeroInfo.NewFromPool().Sync(heroData, showHeroList, heroTypeTab, indexTab);
	}

	private void Refresh(HeroData data)
	{
		if (data == null)
		{
			LogGame.LogError("heroData不能为空。");
			return;
		}
		heroData = data;
		ui.buttonHeroList.SetActive(showHeroList);
	}

	private UIHeroInfoTabType GetInitialPage(HeroData data, int initialIndexTab)
	{
		if (!data.isGeted || initialIndexTab < 0 || initialIndexTab >= 6)
		{
			return UIHeroInfoTabType.Overview;
		}
		return (UIHeroInfoTabType)initialIndexTab;
	}

	private void OnClickHeroWarehouse()
	{
		heroInfoWarehouse.Show(heroData, heroTypeTab);
	}

	public void NavigateTo(UIHeroInfoTabType page)
	{
		if (heroData == null)
		{
			return;
		}
		if (!heroData.isGeted)
		{
			page = UIHeroInfoTabType.Overview;
		}
		else if (page != UIHeroInfoTabType.Overview)
		{
			int functionCid = FunctionConverts.ConvertByUIHeroInfoType(page);
			if (!Singleton<FunctionModule>.Instance.CheckIsOpenAndTip(functionCid))
			{
				return;
			}
		}
		bool flag = heroInfoOverview.isActive && (_curInfoType != page || isShowSkin || _isNavigating);
		CancelNavigation();
		int navigationVersion = _navigationVersion;
		isShowSkin = false;
		_curInfoType = page;
		indexTab = (int)page;
		_isNavigating = true;
		ui.mask.SetActive(value: true);
		if (flag)
		{
			currRight?.Hide();
			currRight = null;
			heroInfoOverview.BeginModelTransition(heroData);
		}
		NavigateToAsync(page, navigationVersion, flag).Forget();
	}

	private bool IsNavigationCurrent(int version)
	{
		if (isActive)
		{
			return version == _navigationVersion;
		}
		return false;
	}

	private void CancelNavigation()
	{
		_navigationVersion++;
		_isNavigating = false;
		heroInfoOverview?.CancelModelLayout();
	}

	private async UniTask NavigateToAsync(UIHeroInfoTabType page, int version, bool animate)
	{
		_ = 1;
		try
		{
			if (animate)
			{
				await UniTask.WhenAll(heroInfoOverview.MoveModelLayoutAsync(page), ShowPageAsync(page, version));
			}
			else
			{
				heroInfoOverview.SetModelLayout(page);
				await ShowPageAsync(page, version);
			}
		}
		catch (Exception e)
		{
			LogGame.LogException(e);
			if (IsNavigationCurrent(version))
			{
				_curInfoType = UIHeroInfoTabType.Overview;
				indexTab = (int)_curInfoType;
				heroInfoOverview.SetModelLayout(_curInfoType);
				_heroInfoBGEffect.ShowBg(APIUIHeroInfo.GetHeroInfoBgType(_curInfoType));
				ViewOverview();
			}
		}
		finally
		{
			if (IsNavigationCurrent(version))
			{
				_isNavigating = false;
				ui.mask.SetActive(value: false);
			}
		}
	}

	private async UniTask ShowPageAsync(UIHeroInfoTabType page, int version)
	{
		if (!IsNavigationCurrent(version))
		{
			return;
		}
		if (_childLoading[(int)page])
		{
			await UniTask.WaitUntil(() => !_childLoading[(int)page] || !IsNavigationCurrent(version));
		}
		if (IsNavigationCurrent(version))
		{
			_heroInfoBGEffect.ShowBg(APIUIHeroInfo.GetHeroInfoBgType(page));
			switch (page)
			{
			case UIHeroInfoTabType.Overview:
				ViewOverview();
				break;
			case UIHeroInfoTabType.Equip:
				await ViewEquip(version);
				break;
			case UIHeroInfoTabType.UpLevel:
				await ViewUpLv(version);
				break;
			case UIHeroInfoTabType.UpStar:
				await ViewUpStar(version);
				break;
			case UIHeroInfoTabType.Skill:
				await ViewUpSkill(version);
				break;
			case UIHeroInfoTabType.FateTrajectory:
				await ViewFateTrajectory(version);
				break;
			}
			if (IsNavigationCurrent(version) && page != UIHeroInfoTabType.Overview && currRight == null)
			{
				throw new InvalidOperationException($"灵迹子界面加载失败：{page}");
			}
		}
	}

	public void OpenSkin()
	{
		CancelNavigation();
		isShowSkin = true;
		ui.mask.SetActive(value: true);
		ViewSkin();
	}

	public void ViewRightList(int index)
	{
		if (isShowSkin)
		{
			ViewSkin();
		}
		else
		{
			NavigateTo((index >= 0) ? ((UIHeroInfoTabType)index) : _curInfoType);
		}
	}

	private void RefreshCurrentPage()
	{
		if (isShowSkin)
		{
			ViewSkin();
		}
		else
		{
			NavigateTo(_curInfoType);
		}
	}

	private void ShowChildPage(UIBaseNode page, bool showFullLeft, bool showModel = false)
	{
		ui.topLeftBack.SetActive(page != _heroSkin);
		ui.assetBar.SetActive(page != _heroSkin);
		heroInfoOverview.SetDisplayMode(showOverview: false, showFullLeft, showModel);
		heroInfoOverview.SetChooseSoulVisible(page != _heroSkin);
		heroInfoOverview.Show(heroData);
		if (currRight != null && currRight != page)
		{
			currRight.Hide();
		}
		PlaceAboveSharedControls(page);
		currRight = page;
	}

	private void PlaceAboveSharedControls(UIBaseNode page)
	{
		Transform transform = page.gameObject.transform;
		int siblingIndex = ui.topLeftBack.transform.parent.parent.GetSiblingIndex();
		int siblingIndex2 = transform.GetSiblingIndex();
		int num = ((siblingIndex2 < siblingIndex) ? siblingIndex : (siblingIndex + 1));
		if (siblingIndex2 != num)
		{
			transform.SetSiblingIndex(num);
		}
	}

	private void OnClickBack()
	{
		if (!TryHandleBack())
		{
			MsgDispatcher.Broadcast(MsgEventType.UILeftBack, GetType(), createConfig.prefabName);
			Close();
		}
	}

	private bool TryHandleBack()
	{
		if (heroInfoAttrDetail.isActive)
		{
			heroInfoAttrDetail.Hide();
			return true;
		}
		if (heroInfoWarehouse.isActive)
		{
			heroInfoWarehouse.Hide();
			return true;
		}
		return false;
	}

	private void ViewOverview()
	{
		if (currRight != null)
		{
			currRight.Hide();
			currRight = null;
		}
		ui.topLeftBack.SetActive(value: true);
		ui.assetBar.SetActive(value: true);
		heroInfoOverview.SetDisplayMode(showOverview: true, showFullLeft: true, showModel: true);
		heroInfoOverview.SetChooseSoulVisible(visible: true);
		heroInfoOverview.Show(heroData);
	}

	private async UniTask ViewUpLv(int version)
	{
		if (_upLvNode == null)
		{
			string tabPrefabAssetPath = APIUIHeroInfo.GetTabPrefabAssetPath(2);
			if (string.IsNullOrEmpty(tabPrefabAssetPath))
			{
				return;
			}
			try
			{
				_childLoading[2] = true;
				_upLvNode = await InitChildNodeAsync<UIN_HeroUpdate>(tabPrefabAssetPath, ui.panel);
			}
			finally
			{
				_childLoading[2] = false;
			}
		}
		if (IsNavigationCurrent(version) && _upLvNode != null)
		{
			ShowChildPage(_upLvNode, showFullLeft: true, showModel: true);
			_upLvNode.Show(heroData);
		}
	}

	private async UniTask ViewUpSkill(int version)
	{
		if (_skillNode == null)
		{
			string tabPrefabAssetPath = APIUIHeroInfo.GetTabPrefabAssetPath(4);
			if (string.IsNullOrEmpty(tabPrefabAssetPath))
			{
				return;
			}
			try
			{
				_childLoading[4] = true;
				_skillNode = await InitChildNodeAsync<UIN_HeroSkill>(tabPrefabAssetPath, ui.panel);
			}
			finally
			{
				_childLoading[4] = false;
			}
		}
		if (IsNavigationCurrent(version) && _skillNode != null)
		{
			ShowChildPage(_skillNode, showFullLeft: false, showModel: true);
			_skillNode.Show(heroData);
		}
	}

	private async UniTask ViewEquip(int version)
	{
		if (_equipNode == null)
		{
			string tabPrefabAssetPath = APIUIHeroInfo.GetTabPrefabAssetPath(1);
			if (string.IsNullOrEmpty(tabPrefabAssetPath))
			{
				return;
			}
			try
			{
				_childLoading[1] = true;
				_equipNode = await InitChildNodeAsync<UIN_HeroEquip>(tabPrefabAssetPath, ui.panel);
			}
			finally
			{
				_childLoading[1] = false;
			}
		}
		if (IsNavigationCurrent(version) && _equipNode != null)
		{
			ShowChildPage(_equipNode, showFullLeft: false, showModel: true);
			_equipNode.Show(heroData, 0);
		}
	}

	private async UniTask ViewUpStar(int version)
	{
		if (_upStarNode == null)
		{
			string tabPrefabAssetPath = APIUIHeroInfo.GetTabPrefabAssetPath(3);
			if (string.IsNullOrEmpty(tabPrefabAssetPath))
			{
				return;
			}
			try
			{
				_childLoading[3] = true;
				_upStarNode = await InitChildNodeAsync<UIN_HeroEvolution>(tabPrefabAssetPath, ui.panel);
			}
			finally
			{
				_childLoading[3] = false;
			}
		}
		if (IsNavigationCurrent(version) && _upStarNode != null)
		{
			ShowChildPage(_upStarNode, showFullLeft: false);
			_upStarNode.Show(heroData);
		}
	}

	private async UniTask ViewFateTrajectory(int version)
	{
		if (_fateNode == null)
		{
			string tabPrefabAssetPath = APIUIHeroInfo.GetTabPrefabAssetPath(5);
			if (string.IsNullOrEmpty(tabPrefabAssetPath))
			{
				return;
			}
			try
			{
				_childLoading[5] = true;
				_fateNode = await InitChildNodeAsync<UIN_HeroFateTrajectory>(tabPrefabAssetPath, ui.panel);
			}
			finally
			{
				_childLoading[5] = false;
			}
		}
		if (IsNavigationCurrent(version) && _fateNode != null)
		{
			ShowChildPage(_fateNode, showFullLeft: false, showModel: true);
			_fateNode.Show(heroData);
		}
	}

	private void ViewSkin()
	{
		ShowChildPage(_heroSkin, showFullLeft: false);
		_heroSkin.Refresh(heroData);
		ui.mask.SetActive(value: false);
	}
}
