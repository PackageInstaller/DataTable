using System;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;
using UnityEngine.EventSystems;

namespace IQIGame.Onigao.GamePlay;

public class UIN_TimeSetting : UIBaseNode
{
	private enum DayPeriod
	{
		AM,
		PM
	}

	protected class UIB_UIN_TimeSetting
	{
		public ExText textCurTime { get; protected set; }

		public ExText textTargetTime { get; protected set; }

		public ExImage imageDay { get; protected set; }

		public ExImage imageNight { get; protected set; }

		public RectTransform clockHourHand { get; protected set; }

		public ExButton btnConfirm { get; protected set; }

		public UIDragRelay dragRelay { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExText>("textCurTime", out var value);
			textCurTime = value;
			__binding.TryGetVariableValue<ExText>("textTargetTime", out var value2);
			textTargetTime = value2;
			__binding.TryGetVariableValue<ExImage>("imageDay", out var value3);
			imageDay = value3;
			__binding.TryGetVariableValue<ExImage>("imageNight", out var value4);
			imageNight = value4;
			__binding.TryGetVariableValue<RectTransform>("clockHourHand", out var value5);
			clockHourHand = value5;
			__binding.TryGetVariableValue<ExButton>("btnConfirm", out var value6);
			btnConfirm = value6;
			__binding.TryGetVariableValue<UIDragRelay>("dragRelay", out var value7);
			dragRelay = value7;
		}
	}

	private const int AnglePerHour = 30;

	private Vector2 _dragCenterScreenPos;

	private int _realHour24;

	private int _lastHour12;

	private DayPeriod _dayPeriod;

	private int _offsetHours;

	protected UIB_UIN_TimeSetting ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_TimeSetting();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
	}

	protected override void OnShow()
	{
		RefreshTime();
	}

	protected override void OnHide()
	{
	}

	protected override void AddUGUIListener()
	{
		UIDragRelay dragRelay = ui.dragRelay;
		dragRelay.onBeginDrag = (Action<PointerEventData>)Delegate.Combine(dragRelay.onBeginDrag, new Action<PointerEventData>(OnBeginDrag));
		UIDragRelay dragRelay2 = ui.dragRelay;
		dragRelay2.onDrag = (Action<PointerEventData>)Delegate.Combine(dragRelay2.onDrag, new Action<PointerEventData>(OnDrag));
		UIDragRelay dragRelay3 = ui.dragRelay;
		dragRelay3.onEndDrag = (Action<PointerEventData>)Delegate.Combine(dragRelay3.onEndDrag, new Action<PointerEventData>(OnEndDrag));
		ui.btnConfirm.onClick.AddListener(OnClickBtnConfirm);
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
	}

	private void RefreshTime()
	{
		_offsetHours = 0;
		int num = (_realHour24 = GameDataCenter.ClientDisplayTime.Hour);
		_lastHour12 = num % 12;
		_dayPeriod = ((num >= 12) ? DayPeriod.PM : DayPeriod.AM);
		string hourText = APIUISettings.GetHourText(_realHour24);
		ui.textCurTime.text = hourText;
		ui.textTargetTime.text = hourText;
		RefreshClock(num);
	}

	private void RefreshClock(int hour24)
	{
		int num = hour24 % 12;
		int num2 = 30 * num;
		Vector3 eulerAngles = ui.clockHourHand.transform.rotation.eulerAngles;
		eulerAngles.z = -num2;
		ui.clockHourHand.transform.rotation = Quaternion.Euler(eulerAngles);
		bool flag = GameScenePlayUtil.IsNight(hour24);
		ui.imageDay.SetActive(!flag);
		ui.imageNight.SetActive(flag);
	}

	private void OnBeginDrag(PointerEventData data)
	{
		_dragCenterScreenPos = RectTransformUtility.WorldToScreenPoint(ManagerCenter.UI.UICamera, ui.clockHourHand.transform.position);
		_offsetHours = 0;
		CalcClockAngle();
	}

	private void OnDrag(PointerEventData data)
	{
		CalcClockAngle();
	}

	private void OnEndDrag(PointerEventData data)
	{
	}

	private void CalcClockAngle()
	{
		Vector2 vector = Input.mousePosition;
		Vector2 vector2 = _dragCenterScreenPos - vector;
		float num = Mathf.Atan2(0f - vector2.x, 0f - vector2.y) * 57.29578f;
		if (num < 0f)
		{
			num += 360f;
		}
		int num2 = (int)Math.Round(num / 30f);
		int num3 = 0;
		if (_lastHour12 > 11 && num2 < 1)
		{
			num3 = 1;
		}
		else if (_lastHour12 < 1 && num2 > 11)
		{
			num3 = -1;
		}
		if (num3 != 0)
		{
			_dayPeriod = GetOtherPeriod();
		}
		_lastHour12 = num2;
		int num4 = ((_dayPeriod == DayPeriod.AM) ? num2 : (num2 + 12));
		RefreshClock(num4);
		ui.textTargetTime.text = APIUISettings.GetHourText(num4);
		_offsetHours = num4 - _realHour24;
		if (num3 > 0 && _dayPeriod == DayPeriod.AM)
		{
			_offsetHours += 24;
		}
		else if (num3 < 0 && _dayPeriod == DayPeriod.PM)
		{
			_offsetHours -= 24;
		}
	}

	private DayPeriod GetOtherPeriod()
	{
		if (_dayPeriod != DayPeriod.AM)
		{
			return DayPeriod.AM;
		}
		return DayPeriod.PM;
	}

	private void OnClickBtnConfirm()
	{
		if (Singleton<LevelPlayModule>.Instance.inLevelPlay)
		{
			NoticeModule.ShowNoticeNoCall(500017);
			return;
		}
		if (GameScenePlayUtil.IsQuestControllingTime())
		{
			NoticeModule.ShowNoticeNoCall(20113);
			return;
		}
		DateTime clientDisplayTime = GameDataCenter.ClientDisplayTime;
		int num = Singleton<GameplayAreaManager>.Instance.curSceneArea?.curDisplayTimeHour ?? clientDisplayTime.Hour;
		if (_offsetHours != 0 || num != clientDisplayTime.Hour)
		{
			DateTime dateTime = clientDisplayTime.AddHours(_offsetHours);
			dateTime = dateTime.AddMinutes(-dateTime.Minute);
			dateTime = dateTime.AddSeconds(-dateTime.Second);
			int hour = dateTime.Hour;
			MainCityModule.NetCore.CS_uploadMainCityHour(hour);
			GameDataCenter.SetClientTime(dateTime);
			_offsetHours = 0;
			RefreshTime();
			Singleton<GameplayAreaManager>.Instance.curSceneArea?.ChangeDisplayTime(num, hour).Forget();
			NoticeModule.ShowNotice(20140);
		}
	}
}
