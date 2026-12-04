using System.Collections.Generic;
using CSnap.Core;
using CSnap.Gameplay;
using CSnap.UIFramework;
using Model;
using ProtoObject;
using cfg.common;

namespace CSnap.Client;

public class LobbyBattlePassItem : AUIItemView
{
	private MonoLobbyBattlePassItem _monoData;

	private ModelActivity _modelActivity;

	private ModelBP _modelBP;

	private UIButton _btnMain;

	private int _actId;

	private bool isInit;

	protected override void OnOpen()
	{
		base.OnOpen();
		if (_modelActivity == null)
		{
			_modelActivity = ModelFacade4Lobby.GetModel<ModelActivity>();
		}
		if (_modelBP == null)
		{
			_modelBP = ModelFacade4Lobby.GetModel<ModelBP>();
		}
		if (_monoData == null)
		{
			_monoData = GetComponent<MonoLobbyBattlePassItem>();
		}
		if (_btnMain == null)
		{
			_btnMain = GetComponent<UIButton>();
		}
		UIUtils.SetActive(_monoData.goMagnification, flag: false);
		RefreshActId();
		RefreshActItem();
		_btnMain.onClick.AddListener(OnClick);
		isInit = true;
		Signals.Get<BPInitComplete>().AddListener(OnBPInitComplete);
		Signals.Get<UpdateActivityInitSignal>().AddListener(OnUpdateActivityInitSignal);
		Signals.Get<LanguageSwitchSignal>().AddListener(OnLanguageSwitchSignal);
		Signals.Get<UpdateActivityStatusSignal>().AddListener(OnUpdateActivityStatusSignal);
	}

	protected override void OnClose()
	{
		base.OnClose();
		_btnMain.onClick.RemoveListener(OnClick);
		isInit = false;
		Signals.Get<BPInitComplete>().RemoveListener(OnBPInitComplete);
		Signals.Get<UpdateActivityInitSignal>().RemoveListener(OnUpdateActivityInitSignal);
		Signals.Get<LanguageSwitchSignal>().RemoveListener(OnLanguageSwitchSignal);
		Signals.Get<UpdateActivityStatusSignal>().RemoveListener(OnUpdateActivityStatusSignal);
	}

	private void RefreshActId()
	{
		List<int> list = CollectionPool<List<int>, int>.Get();
		_modelActivity.GetActListByEntranceType(ActivityEntranceType.BP, ref list);
		if (list.Count > 0)
		{
			_actId = list.get_Item(0);
		}
		CollectionPool<List<int>, int>.Release(list);
	}

	private void RefreshActItem()
	{
		if (_actId <= 0)
		{
			UIUtils.SetActive(gameObject, flag: false);
			return;
		}
		ACTIVITY_STATE actState = _modelActivity.GetActState(_actId);
		if (actState == ACTIVITY_STATE.Closed || actState == ACTIVITY_STATE.NotStart)
		{
			UIUtils.SetActive(gameObject, flag: false);
			return;
		}
		UIUtils.SetActive(gameObject, flag: true);
		ActivityTable actTableInfo = _modelActivity.GetActTableInfo(_actId);
		_monoData.txtTitle.SetTBText(actTableInfo.TitleId);
		BPLevel bPLevelConfig = _modelBP.GetBPLevelConfig(_actId);
		ActivityBpInfos bPData = _modelBP.GetBPData(_actId);
		if (bPLevelConfig != null && bPData != null)
		{
			_monoData.txtBPLv.text = IntToStringCache.ToStringCached(bPData.Level);
			if (bPData.Level >= bPLevelConfig.LevelUplimit)
			{
				_monoData.imgMainBPBar.fillAmount = 1f;
			}
			else
			{
				int needExp = bPLevelConfig.NeedExp;
				int exp = bPData.Exp;
				_monoData.imgMainBPBar.fillAmount = (float)exp / (float)needExp;
			}
		}
		RefreshRedDot();
	}

	private void OnClick()
	{
		_modelActivity.CheckNavigateUI(_actId);
	}

	private void RefreshRedDot()
	{
		if ((_modelActivity.GetActivityRedDot(_actId) & 4) > 0)
		{
			UIUtils.SetActive(_monoData.goComFrmRedDotItem, flag: false);
			UIUtils.SetActive(_monoData.goComFrmRedDotBoxItem, flag: true);
		}
		else if (_modelActivity.GetActivityNewDot(_actId) > 0)
		{
			UIUtils.SetActive(_monoData.goComFrmRedDotItem, flag: true);
			UIUtils.SetActive(_monoData.goComFrmRedDotBoxItem, flag: false);
		}
		else
		{
			UIUtils.SetActive(_monoData.goComFrmRedDotItem, flag: false);
			UIUtils.SetActive(_monoData.goComFrmRedDotBoxItem, flag: false);
		}
	}

	private void OnUpdateActivityInitSignal()
	{
		RefreshActId();
		RefreshActItem();
	}

	private void OnLanguageSwitchSignal()
	{
		if (_actId > 0)
		{
			RefreshActItem();
		}
	}

	private void OnBPInitComplete()
	{
		RefreshActId();
		RefreshActItem();
	}

	private void OnUpdateActivityStatusSignal(int actId)
	{
		if (_actId <= 0)
		{
			RefreshActId();
		}
		if (_actId == actId)
		{
			RefreshActItem();
		}
	}
}
