using System;
using CSnap.Gameplay;
using CSnap.UIFramework;
using Model;
using ProtoObject;

namespace CSnap.Client;

public class LobbyActivityBtnItem : AUIItemView
{
	public class CustomActData
	{
		public int iconId;

		public ulong lanId;

		public Action click_callback;

		public long endTime;

		public eRedDotType redDot_type;

		public int redDot_value;

		public void Clear()
		{
			iconId = 0;
			lanId = 0uL;
			click_callback = null;
			endTime = 0L;
			redDot_type = eRedDotType.NONE;
			redDot_value = 0;
		}
	}

	private const int CountDownBgId = 300025;

	private const int CountDownBgId_Reward = 300026;

	private MonoLobbyActivityBtnItem _monoData;

	private ModelActivity _modelActivity;

	private UIButton _btnMain;

	private int _actId;

	private bool isInit;

	private CustomActData custom_data;

	private long _endTime;

	protected override void OnOpen()
	{
		base.OnOpen();
		if (_modelActivity == null)
		{
			_modelActivity = ModelFacade4Lobby.GetModel<ModelActivity>();
		}
		if (_monoData == null)
		{
			_monoData = GetComponent<MonoLobbyActivityBtnItem>();
		}
		if (_btnMain == null)
		{
			_btnMain = GetComponent<UIButton>();
		}
		isInit = true;
		if (_actId > 0)
		{
			RefreshActItem();
		}
		else if (custom_data != null)
		{
			SetCustomData(custom_data);
		}
		_btnMain.onClick.AddListener(OnClick);
	}

	protected override void OnClose()
	{
		base.OnClose();
		_btnMain.onClick.RemoveListener(OnClick);
		_actId = 0;
		custom_data = null;
		isInit = false;
		RemoveLateUpdate();
	}

	public void SetActData(int actid)
	{
		_actId = actid;
		if (isInit)
		{
			RefreshActItem();
		}
	}

	public void SetCustomData(CustomActData actData)
	{
		custom_data = actData;
		if (isInit)
		{
			RefreshBaseData(custom_data.lanId, custom_data.iconId);
			bool flag = custom_data.endTime > 0;
			UIUtils.SetActive(_monoData.goCountdown, flag);
			if (flag)
			{
				_endTime = custom_data.endTime;
			}
			CheckAndStartUpdate(flag);
			RefreshRedDot(custom_data.redDot_type, custom_data.redDot_value);
		}
	}

	protected override void OnLateUpdate()
	{
		base.OnLateUpdate();
		long serverTimeStampMs = Util.GetServerTimeStampMs();
		if (custom_data != null)
		{
			if (custom_data.endTime > 0)
			{
				long remainTime = _endTime - serverTimeStampMs;
				RefreshCountDown(remainTime);
			}
			return;
		}
		long num = _endTime - serverTimeStampMs;
		bool flag = num < 43200000;
		UIUtils.SetActive(_monoData.goCountdown, flag);
		if (flag)
		{
			RefreshCountDown(num);
		}
	}

	private void RefreshActItem()
	{
		_monoData.goBox.SetActive(value: false);
		if (custom_data != null)
		{
			custom_data = null;
		}
		ActivityTable actTableInfo = _modelActivity.GetActTableInfo(_actId);
		if (actTableInfo == null)
		{
			UIUtils.SetActive(gameObject, flag: false);
			return;
		}
		RefreshBaseData((ulong)actTableInfo.TitleId, actTableInfo.Icon);
		_endTime = _modelActivity.GetActEndTime(_actId);
		long serverTimeStampMs = Util.GetServerTimeStampMs();
		long num = _endTime - serverTimeStampMs;
		bool flag = num < 43200000 && num > 0;
		UIUtils.SetActive(_monoData.goCountdown, flag);
		bool flag2 = false;
		for (int i = 0; i < actTableInfo.ActivityPlay.Count; i++)
		{
			if (actTableInfo.ActivityPlay.get_Item(i) == 3)
			{
				flag2 = true;
			}
		}
		if (flag2)
		{
			UIUtils.SetImageAsync(300026, _monoData.imgEventBg);
		}
		else
		{
			UIUtils.SetImageAsync(300025, _monoData.imgEventBg);
		}
		CheckAndStartUpdate(_endTime > 0);
		if (_modelActivity.GetActivityNewDot(_actId) > 0)
		{
			UIUtils.SetActive(_monoData.goReddot, flag: true);
		}
		else if (_modelActivity.GetActivityPlayNewDot(_actId) > 0 || _modelActivity.GetActivityRedDot(_actId) > 0)
		{
			UIUtils.SetActive(_monoData.goReddot, flag: true);
		}
		else
		{
			UIUtils.SetActive(_monoData.goReddot, flag: false);
		}
	}

	private void RefreshBaseData(ulong lanId, int iconId)
	{
		UIUtils.SetActive(gameObject, flag: true);
		_monoData.txtTitle.SetText(lanId);
		UIUtils.SetImageAsync(iconId, _monoData.imgIcon, small: true);
	}

	private void CheckAndStartUpdate(bool showEndTime)
	{
		if (!showEndTime)
		{
			RemoveLateUpdate();
		}
		else if (_lateUpdateId == 0)
		{
			AddLateUpdate(15);
		}
	}

	private void RefreshCountDown(long remainTime)
	{
		_monoData.txtCountdown.text = UIUtils.TimeSpan2StringNoUnit(TimeSpan.FromMilliseconds(remainTime));
	}

	private void RefreshRedDot(eRedDotType redDotType, int redDotValue)
	{
		if (redDotValue > 0)
		{
			if (redDotType == eRedDotType.NUMBER)
			{
				UIUtils.SetActive(_monoData.goReddot, flag: false);
				if (redDotValue > 1)
				{
					UIUtils.SetActive(_monoData.goBox, flag: true);
					_monoData.txtNum.SetText(IntToStringCache.ToStringCached(redDotValue));
				}
				else
				{
					UIUtils.SetActive(_monoData.goBox, flag: false);
				}
			}
			else
			{
				UIUtils.SetActive(_monoData.goBox, flag: false);
				UIUtils.SetActive(_monoData.goReddot, flag: true);
			}
		}
		else
		{
			UIUtils.SetActive(_monoData.goBox, flag: false);
			UIUtils.SetActive(_monoData.goReddot, flag: false);
		}
	}

	private void OnClick()
	{
		if (custom_data != null)
		{
			custom_data.click_callback?.Invoke();
		}
		else
		{
			_modelActivity.CheckNavigateUI(_actId);
		}
	}
}
