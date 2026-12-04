using System;
using System.Collections.Generic;
using CfgTable;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using NetProtocol.POD;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIDating : UIBaseWindow
{
	protected class UIB_UIDating
	{
		public GameObject topLeftBack { get; protected set; }

		public ExRawImage image_Icon { get; protected set; }

		public ExText text_DatingTimes { get; protected set; }

		public ExButton btn_Dating { get; protected set; }

		public GameObject mould { get; protected set; }

		public GameObject emptyNode { get; protected set; }

		public GameObject panel_Info { get; protected set; }

		public RectTransform heroSkinNode { get; protected set; }

		public GameObject commonItem { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<GameObject>("topLeftBack", out var value);
			topLeftBack = value;
			__binding.TryGetVariableValue<ExRawImage>("image_Icon", out var value2);
			image_Icon = value2;
			__binding.TryGetVariableValue<ExText>("text_DatingTimes", out var value3);
			text_DatingTimes = value3;
			__binding.TryGetVariableValue<ExButton>("btn_Dating", out var value4);
			btn_Dating = value4;
			__binding.TryGetVariableValue<GameObject>("mould", out var value5);
			mould = value5;
			__binding.TryGetVariableValue<GameObject>("emptyNode", out var value6);
			emptyNode = value6;
			__binding.TryGetVariableValue<GameObject>("panel_Info", out var value7);
			panel_Info = value7;
			__binding.TryGetVariableValue<RectTransform>("heroSkinNode", out var value8);
			heroSkinNode = value8;
			__binding.TryGetVariableValue<GameObject>("commonItem", out var value9);
			commonItem = value9;
		}
	}

	private static UICreateConfig _createConfig = new UICreateConfig
	{
		prefabName = "UIDating",
		layer = EUILayer.Normal,
		isFullScreen = true
	};

	private UIEntityViewHelper _heroSkinHelper;

	private List<int> _datingPlaces;

	private ListScrollAdapter<UIN_DatingPlace> _placeList;

	private UIN_OneItem _rewardItem;

	private int _soulCid;

	private bool _isDating;

	private int _selectIndex;

	public override IUICreateConfig createConfig => _createConfig;

	protected UIB_UIDating ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIDating();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		InitChildNode<UIN_TopLeftBack>(ui.topLeftBack, showFollowParent: true);
		_placeList = InitListScroll<UIN_DatingPlace>(ui.mould, OnPlaceChanged);
		_placeList.InitSelector(UnitSelectType.ByExToggle, OnTabSelected);
		_rewardItem = InitChildNode<UIN_OneItem>(ui.commonItem);
	}

	protected override void OnShow(UIBaseData data)
	{
		_isDating = false;
		_soulCid = ((data as UD_Dating)?.soulCid).Value;
		RefreshView();
	}

	protected override void OnHide()
	{
		_isDating = false;
		_datingPlaces.Clear();
		_rewardItem.Hide();
		ClearHeroSkin();
	}

	protected override void AddUGUIListener()
	{
		ui.btn_Dating.onClick.AddListener(OnBtnDatingClicked);
	}

	protected override void AddMsgListeners()
	{
		uiMsgDispatcher.AddListener<DailyResetPOD>(MsgEventType.DailyReset, OnDailyReset);
	}

	protected override void OnDispose()
	{
		ClearHeroSkin();
	}

	private void RefreshView()
	{
		RefreshPlaces();
		RefreshDatingTimes();
	}

	private void RefreshPlaces()
	{
		_datingPlaces = Singleton<DatingModule>.Instance.GetDatingPlaces(_soulCid);
		_datingPlaces.Sort((int x, int y) => x.CompareTo(y));
		_selectIndex = ((_selectIndex < _datingPlaces.Count) ? _selectIndex : 0);
		_placeList.RefillCells(_datingPlaces.Count, _selectIndex);
		ui.emptyNode.SetActive(_datingPlaces.Count == 0);
		ui.panel_Info.SetActive(_datingPlaces.Count > 0);
	}

	private void OnPlaceChanged(UIN_DatingPlace item, int index)
	{
		int datingPlaceID = _datingPlaces.get_Item(index);
		int placeNewDatingCount = Singleton<DatingModule>.Instance.GetPlaceNewDatingCount(_soulCid, datingPlaceID);
		item.Show(datingPlaceID, placeNewDatingCount);
	}

	private void OnTabSelected(int index, UIN_DatingPlace node, bool isOn)
	{
		if (isOn)
		{
			_selectIndex = index;
			RefreshSelectedPlace();
		}
	}

	private void RefreshDatingTimes()
	{
		int count = Math.Max(0, Singleton<DatingModule>.Instance.GetDatingRemainCount());
		ui.text_DatingTimes.text = APIUIDating.GetDatingTimes(count, TableCenter.global.DailyDatingMaxCount);
	}

	private void RefreshSelectedPlace()
	{
		if (_selectIndex < _datingPlaces.Count)
		{
			CfgDatingPlace cfgDatingPlace = TableCenter.datingPlace.Get(_datingPlaces.get_Item(_selectIndex));
			if (cfgDatingPlace != null && !string.IsNullOrEmpty(cfgDatingPlace.BigImage))
			{
				SetRawImageTexture(ui.image_Icon, cfgDatingPlace.BigImage_fullPath);
			}
			else
			{
				SetRawImageTexture(ui.image_Icon, null);
			}
			if (_soulCid > 0)
			{
				CfgSoul cfgSoul = TableCenter.soul.Get(_soulCid);
				_rewardItem.Show(cfgSoul.FavorabilityItem, 0);
				_rewardItem.SetActiveCount(isActive: false);
			}
			else
			{
				_rewardItem.Hide();
			}
			RefreshHeroSkin();
		}
	}

	private void RefreshHeroSkin()
	{
		if (_soulCid <= 0 || !GameDataCenter.PlayerData.soul.TryGetSoul(_soulCid, out var soulData) || soulData == null)
		{
			ClearHeroSkin();
			ui.heroSkinNode.gameObject.SetActive(value: false);
			return;
		}
		int num = soulData.skinCid;
		if (num == 0)
		{
			num = soulData.cfgSoul.DefaultSkin;
		}
		CfgSkin cfgSkin = TableCenter.skin.Get(Singleton<SkinModule>.Instance.GetSkinIdByGender(num));
		if (cfgSkin == null)
		{
			LogGame.LogError($"UIGirl皮肤配置不存在 soulId={_soulCid}, skinId={num}");
			return;
		}
		ui.heroSkinNode.gameObject.SetActive(value: true);
		if (_heroSkinHelper == null)
		{
			_heroSkinHelper = UIEntityViewHelper.NewFromPool();
		}
		_heroSkinHelper.ShowModel(cfgSkin.MiniL2D_fullPath, ui.heroSkinNode);
	}

	private bool HasAvailableDatingEvent(int placeId)
	{
		List<CfgDatingEvents> list = ListPool<CfgDatingEvents>.Get();
		Singleton<DatingModule>.Instance.GetAvailableDatingEvents(_soulCid, placeId, list);
		bool result = list.Count > 0;
		ListPool<CfgDatingEvents>.Put(list);
		return result;
	}

	private void OnBtnDatingClicked()
	{
		StartDatingAsync().Forget();
	}

	private async UniTaskVoid StartDatingAsync()
	{
		if (_isDating || _selectIndex >= _datingPlaces.Count)
		{
			return;
		}
		int placeId = _datingPlaces.get_Item(_selectIndex);
		if (Singleton<DatingModule>.Instance.GetDatingRemainCount() <= 0)
		{
			NoticeModule.ShowNotice(20145).Forget();
			return;
		}
		if (!HasAvailableDatingEvent(placeId))
		{
			LogGame.LogError("当前地点暂无可触发剧情");
			return;
		}
		_isDating = true;
		try
		{
			await Singleton<DatingModule>.Instance.StartDating(_soulCid, placeId);
		}
		catch (Exception e)
		{
			LogGame.LogException(e);
		}
		finally
		{
			_isDating = false;
		}
		if (!isDisposed && isActive)
		{
			RefreshView();
		}
	}

	private void OnDailyReset(DailyResetPOD pod)
	{
		RefreshView();
	}

	private void ClearHeroSkin()
	{
		_heroSkinHelper?.Put2Pool();
		_heroSkinHelper = null;
	}
}
