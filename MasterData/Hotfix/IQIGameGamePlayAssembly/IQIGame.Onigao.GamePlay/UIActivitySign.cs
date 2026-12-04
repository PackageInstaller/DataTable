using System;
using System.Collections.Generic;
using CfgTable;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using NetProtocol.Client;
using UnityEngine;
using UnityEngine.UI;

namespace IQIGame.Onigao.GamePlay;

public class UIActivitySign : UIInteractTaskWindow<bool>
{
	protected class UIB_UIActivitySign
	{
		public ExText text_Info { get; protected set; }

		public ExImage image_Icon { get; protected set; }

		public ExText text_Num { get; protected set; }

		public GameObject panel_7DaySign { get; protected set; }

		public ExText text_SignDay { get; protected set; }

		public ExButton button_SignIn { get; protected set; }

		public ExButton button_RetroactiveSignIn { get; protected set; }

		public ExButtonBack button_Close { get; protected set; }

		public GameObject slot_signIn_mould { get; protected set; }

		public GameObject dayToggle { get; protected set; }

		public ExLoopVerticalScrollRect loopVerticalScrollRect { get; protected set; }

		public RectTransform root_Prefab { get; protected set; }

		public GameObject tag { get; protected set; }

		public GameObject activitySign_PlayerBirth { get; protected set; }

		public GameObject onlySoulBirth { get; protected set; }

		public GameObject onlyFestival { get; protected set; }

		public GameObject festivalAndSoulBirth { get; protected set; }

		public GameObject playerBirthAndSoulBirth { get; protected set; }

		public GameObject onlyPlayerBirth { get; protected set; }

		public GameObject assetBar { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExText>("text_Info", out var value);
			text_Info = value;
			__binding.TryGetVariableValue<ExImage>("image_Icon", out var value2);
			image_Icon = value2;
			__binding.TryGetVariableValue<ExText>("text_Num", out var value3);
			text_Num = value3;
			__binding.TryGetVariableValue<GameObject>("panel_7DaySign", out var value4);
			panel_7DaySign = value4;
			__binding.TryGetVariableValue<ExText>("text_SignDay", out var value5);
			text_SignDay = value5;
			__binding.TryGetVariableValue<ExButton>("button_SignIn", out var value6);
			button_SignIn = value6;
			__binding.TryGetVariableValue<ExButton>("button_RetroactiveSignIn", out var value7);
			button_RetroactiveSignIn = value7;
			__binding.TryGetVariableValue<ExButtonBack>("button_Close", out var value8);
			button_Close = value8;
			__binding.TryGetVariableValue<GameObject>("slot_signIn_mould", out var value9);
			slot_signIn_mould = value9;
			__binding.TryGetVariableValue<GameObject>("dayToggle", out var value10);
			dayToggle = value10;
			__binding.TryGetVariableValue<ExLoopVerticalScrollRect>("loopVerticalScrollRect", out var value11);
			loopVerticalScrollRect = value11;
			__binding.TryGetVariableValue<RectTransform>("root_Prefab", out var value12);
			root_Prefab = value12;
			__binding.TryGetVariableValue<GameObject>("tag", out var value13);
			tag = value13;
			__binding.TryGetVariableValue<GameObject>("activitySign_PlayerBirth", out var value14);
			activitySign_PlayerBirth = value14;
			__binding.TryGetVariableValue<GameObject>("onlySoulBirth", out var value15);
			onlySoulBirth = value15;
			__binding.TryGetVariableValue<GameObject>("onlyFestival", out var value16);
			onlyFestival = value16;
			__binding.TryGetVariableValue<GameObject>("festivalAndSoulBirth", out var value17);
			festivalAndSoulBirth = value17;
			__binding.TryGetVariableValue<GameObject>("playerBirthAndSoulBirth", out var value18);
			playerBirthAndSoulBirth = value18;
			__binding.TryGetVariableValue<GameObject>("onlyPlayerBirth", out var value19);
			onlyPlayerBirth = value19;
			__binding.TryGetVariableValue<GameObject>("assetBar", out var value20);
			assetBar = value20;
		}
	}

	private static UICreateConfig _createConfig = new UICreateConfig
	{
		prefabName = "UIActivitySign",
		layer = EUILayer.Normal,
		blurType = UIBlurType.All,
		blurDownSampling = 4
	};

	private UIN_Continuously_7DaySign _continuously_7DaySign;

	private ListScrollAdapter<UIN_DayToggle> _dayToggles;

	private LoopScrollAdapter<UIN_SignInItem> _signInItems;

	private int _selectIndex;

	private UIN_ActivitySign_PlayerBirth _playerBirthBg;

	private UIN_OnlySoulBirth _onlySoulBirth;

	private UIN_OnlyFestival _onlyFestival;

	private UIN_FestivalAndSoulBirth _festivalAndSoulBirth;

	private UIN_PlayerBirthAndSoulBirth _playerBirthAndSoulBirth;

	private UIN_OnlyPlayerBirth _onlyPlayerBirth;

	private UIN_ActivitySignBg _activitySignBg;

	private string _activitySignBgPath;

	private int _backgroundRequestVersion;

	private List<DayOfWeek> _weeks = APIUIActivitySign.GetDayOfWeekList();

	public override IUICreateConfig createConfig => _createConfig;

	private List<SignInDayData> _signInDataOfMonth => GameDataCenter.PlayerData.signIn.signInDataOfMonth;

	protected UIB_UIActivitySign ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIActivitySign();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		InitChildNode<UIN_AssetBar>(ui.assetBar, showFollowParent: true).Show(APIUIActivitySign.assetBarItems);
		_continuously_7DaySign = InitChildNode<UIN_Continuously_7DaySign>(ui.panel_7DaySign);
		_playerBirthBg = InitChildNode<UIN_ActivitySign_PlayerBirth>(ui.activitySign_PlayerBirth);
		_onlySoulBirth = InitChildNode<UIN_OnlySoulBirth>(ui.onlySoulBirth);
		_onlyFestival = InitChildNode<UIN_OnlyFestival>(ui.onlyFestival);
		_festivalAndSoulBirth = InitChildNode<UIN_FestivalAndSoulBirth>(ui.festivalAndSoulBirth);
		_playerBirthAndSoulBirth = InitChildNode<UIN_PlayerBirthAndSoulBirth>(ui.playerBirthAndSoulBirth);
		_onlyPlayerBirth = InitChildNode<UIN_OnlyPlayerBirth>(ui.onlyPlayerBirth);
		_dayToggles = InitListScroll<UIN_DayToggle>(ui.dayToggle, OnDayToggleChanged);
		_signInItems = InitLoopScroll<UIN_SignInItem>(ui.loopVerticalScrollRect, SignInItemChange);
		_signInItems.InitSelector(UnitSelectType.ByExToggle, OnSignInItemSelected);
	}

	protected override void OnShow(UIBaseData data)
	{
		Singleton<SignInModule>.Instance.isAutoOpen = true;
		Singleton<SignInModule>.Instance.RefreshSignInDataByServerTime();
		_selectIndex = 0;
		RefreshUI();
	}

	protected override void OnHide()
	{
		_backgroundRequestVersion++;
	}

	protected override UIBaseData OnGetLeaveData()
	{
		return null;
	}

	protected override void AddUGUIListener()
	{
		ui.button_Close.onClick.AddListener(OnCloseBtnClick);
		ui.button_RetroactiveSignIn.onClick.AddListener(() =>
		{
			OnRetroactiveSignInBtnClick().Forget();
		});
		ui.button_SignIn.onClick.AddListener(() =>
		{
			OnSignInBtnClick().Forget();
		});
	}

	protected override void AddMsgListeners()
	{
		uiMsgDispatcher.AddListener(MsgEventType.UpdateSignInfoEvent, OnUpdateSignIn);
	}

	protected override void OnDispose()
	{
		_backgroundRequestVersion++;
		_activitySignBg = null;
		_activitySignBgPath = null;
	}

	private void OnCloseBtnClick()
	{
		CallTaskComplete(isOK: true, value: true, muteErr: true);
	}

	private void OnUpdateSignIn()
	{
		_selectIndex = 0;
		RefreshUI();
	}

	private bool CheckReSignInIsEnough()
	{
		IReadOnlyList<int> retroactivelySignInCostItems = TableCenter.global.RetroactivelySignInCostItems;
		int num = retroactivelySignInCostItems.get_Item(0);
		int num2 = retroactivelySignInCostItems.get_Item(1);
		if (num <= 0)
		{
			return true;
		}
		if (Singleton<ItemModule>.Instance.GetNum(num) < num2)
		{
			CfgItem cfgItem = TableCenter.item.Get(num);
			NoticeModule.ShowNoticeNoCall(20010, cfgItem.Name);
			return false;
		}
		return true;
	}

	private async UniTaskVoid OnSignInBtnClick()
	{
		if (Singleton<SignInModule>.Instance.GetTodaySignInStatus() == EnumSignInState.CanSignIn)
		{
			CNetActivity.SignInResultData signInResultData = await ActivityModule.NetCore.CS_signIn();
			if (signInResultData.IsSuccess)
			{
				Singleton<SignInModule>.Instance.UpdateSignInResult(signInResultData.signInfo, signInResultData.signInTotalCount);
				NoticeModule.ShowUIItemGet(signInResultData.shows);
				RefreshUI();
			}
		}
	}

	private async UniTaskVoid OnRetroactiveSignInBtnClick()
	{
		SignInDayData signInDayData = _signInDataOfMonth.get_Item(_selectIndex);
		if (signInDayData.GetSignInState() != EnumSignInState.CanRetroactivelySigned)
		{
			return;
		}
		int num = signInDayData.DayOfCurrentMonth() - 1;
		if (num >= 0 && num < Singleton<SignInModule>.Instance.GetTotalDaysInMonth() && CheckReSignInIsEnough())
		{
			CNetActivity.ReSignInResultData reSignInResultData = await ActivityModule.NetCore.CS_reSignIn(num);
			if (reSignInResultData.IsSuccess)
			{
				Singleton<SignInModule>.Instance.UpdateSignInResult(reSignInResultData.signInfo, reSignInResultData.signInTotalCount);
				NoticeModule.ShowUIItemGet(reSignInResultData.shows);
				RefreshUI();
			}
		}
	}

	private void OnDayToggleChanged(UIN_DayToggle cell, int index)
	{
		cell.Show(_weeks.get_Item(index));
	}

	private void RefreshUI()
	{
		_dayToggles.RefillCells(_weeks.Count);
		RefreshSignInItems();
		ui.text_SignDay.text = APIUIActivitySign.GetShowSignInTotalDays(Singleton<SignInModule>.Instance.signInTotalCount);
		_continuously_7DaySign.Show();
	}

	private void RefreshSignInItems()
	{
		int count = _signInDataOfMonth.Count;
		if (_selectIndex == 0)
		{
			int selectIndex = 0;
			for (int i = 0; i < count; i++)
			{
				SignInDayData signInDayData = _signInDataOfMonth.get_Item(i);
				if (signInDayData.signInTime.Date == signInDayData.curServerSignInTime.Date)
				{
					selectIndex = i;
					break;
				}
			}
			_selectIndex = selectIndex;
		}
		_signInItems.RefillCells(count, _selectIndex);
	}

	private void OnSignInItemSelected(int index, UIN_SignInItem node, bool isOn)
	{
		if (isOn)
		{
			_selectIndex = index;
			ShowSelectSignItem();
		}
	}

	private void SignInItemChange(UIN_SignInItem cell, int index)
	{
		cell.Show(_signInDataOfMonth.get_Item(index));
	}

	private void ShowSelectSignItem()
	{
		int requestVersion = ++_backgroundRequestVersion;
		HideSignInEventNodes();
		if (_selectIndex < 0 || _selectIndex >= _signInDataOfMonth.Count)
		{
			ClearSelectedSignItem();
			return;
		}
		SignInDayData signInDayData = _signInDataOfMonth.get_Item(_selectIndex);
		if (signInDayData == null || signInDayData.cfgSignIn == null)
		{
			ClearSelectedSignItem();
			return;
		}
		EnumSignInState signInState = signInDayData.GetSignInState();
		ui.button_RetroactiveSignIn.SetActive(signInState == EnumSignInState.CanRetroactivelySigned);
		ui.button_SignIn.SetActive(signInState == EnumSignInState.CanSignIn);
		ui.tag.SetActive(signInState == EnumSignInState.SignedIn);
		ShowSignInEventNode(signInDayData);
		RefreshBackgroundAsync(signInDayData, requestVersion).Forget();
		int key = signInDayData.cfgSignIn.Reward.get_Item(0);
		int num = signInDayData.cfgSignIn.Reward.get_Item(1);
		CfgItem cfgItem = TableCenter.item.Get(key);
		SetImageSprite(ui.image_Icon, cfgItem.Icon_fullPath);
		ui.text_Num.text = APIUIActivitySign.GetRewardNum(num);
		ui.text_Info.text = cfgItem.Name;
	}

	private void HideSignInEventNodes()
	{
		_onlySoulBirth.Hide();
		_onlyFestival.Hide();
		_festivalAndSoulBirth.Hide();
		_playerBirthAndSoulBirth.Hide();
		_onlyPlayerBirth.Hide();
	}

	private void ShowSignInEventNode(SignInDayData signInData)
	{
		if (signInData.isPlayerBirthday)
		{
			if (signInData.hasSoulBirthday)
			{
				_playerBirthAndSoulBirth.Show(signInData);
			}
			else
			{
				_onlyPlayerBirth.Show(signInData);
			}
		}
		else if (signInData.hasFestival)
		{
			if (signInData.hasSoulBirthday)
			{
				_festivalAndSoulBirth.Show(signInData);
			}
			else
			{
				_onlyFestival.Show(signInData);
			}
		}
		else if (signInData.hasSoulBirthday)
		{
			_onlySoulBirth.Show(signInData);
		}
	}

	private async UniTask RefreshBackgroundAsync(SignInDayData signInData, int requestVersion)
	{
		if (signInData.isPlayerBirthday)
		{
			ui.root_Prefab.gameObject.SetActive(value: false);
			_playerBirthBg.Show(signInData.signInTime);
			return;
		}
		_playerBirthBg.Hide();
		ui.root_Prefab.gameObject.SetActive(value: true);
		if (string.IsNullOrEmpty(signInData.cfgSignIn.BackGroundPrefab))
		{
			DestroyActivitySignBg();
			LogGame.LogError($"[UIActivitySign] BackGroundPrefab is empty, signInId={signInData.cfgSignIn.Id}");
			return;
		}
		string assetPath = signInData.cfgSignIn.BackGroundPrefab_fullPath;
		if (_activitySignBg != null && _activitySignBgPath == assetPath)
		{
			if (_activitySignBg.gameObject != null)
			{
				_activitySignBg.Show(signInData.signInTime);
				return;
			}
			_activitySignBg = null;
			_activitySignBgPath = null;
		}
		DestroyActivitySignBg();
		UIN_ActivitySignBg activitySignBg = null;
		GameObject backgroundGameObject = null;
		try
		{
			GameObject gameObject = await resLoader.LoadABAssetAwait<GameObject>(assetPath);
			if (requestVersion != _backgroundRequestVersion || base.gameObject == null || ui.root_Prefab == null)
			{
				return;
			}
			if (gameObject == null)
			{
				LogGame.LogError("[UIActivitySign] Failed to load background: " + assetPath);
				return;
			}
			backgroundGameObject = UnityEngine.Object.Instantiate(gameObject, ui.root_Prefab);
			backgroundGameObject.ResetRectTransform();
			activitySignBg = InitChildNode<UIN_ActivitySignBg>(backgroundGameObject);
		}
		catch (Exception e)
		{
			if (activitySignBg != null)
			{
				DestroyChildNode(activitySignBg);
			}
			else if (backgroundGameObject != null)
			{
				UnityEngine.Object.Destroy(backgroundGameObject);
			}
			if (requestVersion == _backgroundRequestVersion)
			{
				LogGame.LogException(e);
			}
			return;
		}
		if (requestVersion != _backgroundRequestVersion)
		{
			if (activitySignBg != null)
			{
				DestroyChildNode(activitySignBg);
			}
		}
		else if (activitySignBg == null || activitySignBg.gameObject == null)
		{
			LogGame.LogError("[UIActivitySign] Failed to load background: " + assetPath);
		}
		else
		{
			_activitySignBg = activitySignBg;
			_activitySignBgPath = assetPath;
			_activitySignBg.Show(signInData.signInTime);
		}
	}

	private void DestroyActivitySignBg()
	{
		if (_activitySignBg != null)
		{
			DestroyChildNode(_activitySignBg);
			_activitySignBg = null;
		}
		_activitySignBgPath = null;
	}

	private void ClearSelectedSignItem()
	{
		ui.button_RetroactiveSignIn.SetActive(isActive: false);
		ui.button_SignIn.SetActive(isActive: false);
		ui.text_Num.text = string.Empty;
		ui.text_Info.text = string.Empty;
		_playerBirthBg.Hide();
		ui.root_Prefab.gameObject.SetActive(value: false);
	}
}
